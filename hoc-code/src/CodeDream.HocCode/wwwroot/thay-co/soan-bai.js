// Trang soạn bài của thầy cô, quản trị: duyệt nhóm → chương → bài, sửa đủ mọi trường của bài (đề, code khởi đầu,
// test công khai và test ẩn, gợi ý soạn sẵn, lời giải mẫu), chạy thử lời giải với các test bằng bộ chấm của máy chủ,
// thêm bài mới vào chương. Lưu vào thư mục dữ liệu của máy chủ (không sửa file trong repo), có hiệu lực ngay.
import { escapeHtml, markdown, layJson, layToi, hienNguoiDung, thoiGian, icon } from "../app.js";
import { docDauVaoSql, bangHtml } from "../sql-xem.js";
import { taoTrinhSoan } from "../trinh-soan.js";

const $ = id => document.getElementById(id);
const toi = await layToi();
if (!toi.dangNhap) location.href = `/dang-nhap.html?tiep=${encodeURIComponent(location.pathname + location.search + location.hash)}`;
hienNguoiDung($("nguoi-dung"));
if (toi.dangNhap && toi.vaiTro === "hoc-sinh") {
  document.querySelector("main").innerHTML = `<div class="trang"><p class="trong-giua">Trang này dành cho thầy cô. <a href="/">Về trang học bài</a></p></div>`;
  throw new Error("học sinh");
}

// ?de=<mã đề>: soạn bài riêng của một đề thi (trang Đề thi mở sang). Cùng giao diện, API cùng dạng ở /api/quan-ly-de-thi/<đề>/bai-rieng;
// bài riêng chỉ nằm trong đề, không vào kho bài nên không hiện ở danh sách bài thường.
const deThi = new URLSearchParams(location.search).get("de");
const API = deThi ? `/api/quan-ly-de-thi/${encodeURIComponent(deThi)}/bai-rieng` : "/api/soan-bai";
// Trang sửa đề, mở sẵn tab Bài (baiId: tô sáng bài vừa lưu).
const veDe = baiId => `/thay-co/de-thi.html?tab=bai${baiId ? "&bai=" + encodeURIComponent(baiId) : ""}#${encodeURIComponent(deThi)}`;
if (deThi) {
  document.querySelector(".chu-logo").textContent = "Soạn bài riêng của đề thi";
  document.querySelector(".logo").href = veDe();
  $("tim").placeholder = "Tìm bài riêng của đề…";
}

const dsNgonNgu = await layJson("/api/ngon-ngu");
const tenNgonNgu = id => dsNgonNgu.find(n => n.id === id)?.ten ?? id;
const TEN_SO_SANH = {
  "token": "Từng từ (bỏ khoảng trắng thừa)", "so-thuc": "Số thực (lệch ≤ 1e-6 vẫn đúng)", "dong": "Từng dòng (bài vẽ hình)",
  "bang": "Bảng SQL, thứ tự dòng tuỳ ý", "bang-thu-tu": "Bảng SQL, đúng thứ tự dòng", "kiem-tra": "Chương trình kiểm tra riêng (nhiều đáp án)",
};
const TEN_NHOM_TUOI = { "": "Theo chương", cap1: "Cấp 1", cap2: "Cấp 2", cap3: "Cấp 3", daihoc: "Đại học" };
const TEN_LOAI = { AC: "Đúng", WA: "Sai đáp án", TLE: "Quá thời gian", RE: "Lỗi khi chạy", CE: "Lỗi biên dịch" };

let cay = [];                 // chương (kèm bài) từ /api/soan-bai/cay
let chuongThat = [];          // chương của kho bài để chọn (chế độ đề thi: cây chỉ có một "chương" là đề)
let dang = null;             // bài đang soạn: { laMoi, bai, chuong, testAn, ... }
let daSua = false;            // có thay đổi chưa lưu
let tabChon = "de";
let trinhLoiGiai = null;

addEventListener("beforeunload", e => { if (daSua) { e.preventDefault(); e.returnValue = ""; } });

// ---------- Cây bài ----------
async function taiCay() {
  try {
    const d = await layJson(`${API}/cay`);
    cay = d.chuong;
    chuongThat = d.chuongThat ?? cay;
    if (d.de) document.title = `Bài riêng · ${d.de.ten} · ${window.THUONG_HIEU?.ten ?? "CodeDream"}`;
  }
  catch (e) { $("cay").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  veCay();
}

const boDau = s => String(s ?? "").normalize("NFD").replace(/\p{Mn}/gu, "").replace(/đ/g, "d").replace(/Đ/g, "D").toLowerCase();

function veCay() {
  const q = boDau($("tim").value.trim());
  const khop = b => !q || boDau(b.tieuDe).includes(q) || b.id.includes(q) || boDau(b.maGoc).includes(q);
  const nhom = [];
  for (const c of cay) {
    const cuoi = nhom[nhom.length - 1];
    cuoi && cuoi.ten === c.nhom ? cuoi.chuong.push(c) : nhom.push({ ten: c.nhom, chuong: [c] });
  }
  const dangId = dang?.bai.id;
  // Kéo thả, nút lên/xuống: chỉ ở kho bài và khi không lọc (đang lọc thì vị trí thả không rõ).
  const keo = !deThi && !q;
  // Giữ nhóm, chương thầy cô đang mở khi vẽ lại (sau mỗi lần kéo thả); lần vẽ trước đang lọc (mở hết) thì không giữ.
  const giuMo = !$("cay").dataset.loc;
  $("cay").dataset.loc = q ? "1" : "";
  const moNhom = new Set(!giuMo ? [] : [...$("cay").querySelectorAll("details.nhom-sb[open]")].map(d => d.dataset.nhom));
  const moChuong = new Set(!giuMo ? [] : [...$("cay").querySelectorAll("details.chuong-sb[open]")].map(d => d.dataset.chuong));
  $("cay").innerHTML = nhom.map(n => {
    const chuong = n.chuong.map(c => ({ c, bai: c.bai.filter(khop) })).filter(x => !q || x.bai.length);
    if (!chuong.length) return "";
    return `<details class="nhom-sb" data-nhom="${escapeHtml(n.ten)}" ${q || deThi || moNhom.has(n.ten) || n.chuong.some(c => c.id === dang?.bai.chuong) ? "open" : ""}><summary>${icon("book-open", 16)}<b>${escapeHtml(n.ten)}</b><small>${n.chuong.length} chương</small></summary>` +
      chuong.map(({ c, bai }) => `<details class="chuong-sb" data-chuong="${escapeHtml(c.id)}" ${q || deThi || moChuong.has(c.id) || c.id === dang?.bai.chuong ? "open" : ""}>
        <summary>${icon("folder", 15)}<span>${escapeHtml(c.tenNgan)}</span><small>${c.bai.length}</small></summary>
        <button class="nut phu nho them-bai" data-chuong="${escapeHtml(c.id)}">＋ Thêm bài</button>
        ${bai.map(b => `<div class="hang-bai" data-id="${escapeHtml(b.id)}" ${keo ? `draggable="true" title="Kéo để đổi thứ tự (sang chương khác cùng khoá cũng được)"` : ""}>
          <a class="bai-sb ${b.id === dangId ? "chon" : ""}" href="#${encodeURIComponent(b.id)}" data-id="${escapeHtml(b.id)}" draggable="false">
          <span class="so">${b.soHienThi || b.thuTu}.</span><span class="ten">${escapeHtml(b.tieuDe)}</span>
          ${b.laBaiMoi ? `<span class="nhan-sb moi" title="Bài thêm trên trang này">mới</span>` : b.daSoan ? `<span class="nhan-sb sua" title="Đã sửa${b.nguoiSua ? " bởi " + escapeHtml(b.nguoiSua) : ""}">đã sửa</span>` : ""}
          </a>${keo ? `<span class="nut-tt"><button type="button" data-len="${escapeHtml(b.id)}" title="Lên một bậc" aria-label="Lên">▲</button><button type="button" data-xuong="${escapeHtml(b.id)}" title="Xuống một bậc" aria-label="Xuống">▼</button></span>` : ""}
        </div>`).join("")}</details>`).join("") + `</details>`;
  }).join("") || `<p class="trong">Không có bài nào khớp.</p>`;
  $("cay").querySelectorAll(".them-bai").forEach(n => n.onclick = () => { location.hash = "moi:" + n.dataset.chuong; });
}
$("tim").oninput = veCay;

// ---------- Sắp xếp bài: kéo thả, nút lên/xuống ----------
// Chuyển bài trong cả khoá (một nhóm chương), sang chương khác cũng được. Gửi đủ danh sách bài của các chương bị đổi;
// máy chủ kiểm tra đúng là các bài đang có (người khác vừa thêm/xoá thì báo tải lại). Mã bài giữ nguyên, tiến độ học sinh không mất.
let keoId = null;
let dangSapXep = false;
const chuongCua = id => cay.find(c => c.bai.some(b => b.id === id));

// Thứ tự mới khi đưa bài id vào chương chuongDich ở vị trí viTri (tính sau khi đã nhấc bài ra). Trả các chương bị đổi.
function thuTuMoi(id, chuongDich, viTri) {
  const ds = cay.map(c => ({ chuong: c.id, bai: c.bai.map(b => b.id) }));
  const nguon = ds.find(x => x.bai.includes(id)), dich = ds.find(x => x.chuong === chuongDich);
  if (!nguon || !dich) return null;
  const cu = nguon.bai.indexOf(id);
  nguon.bai.splice(cu, 1);
  viTri = Math.max(0, Math.min(viTri, dich.bai.length));
  if (nguon === dich && viTri === cu) return null;   // không đổi gì
  dich.bai.splice(viTri, 0, id);
  return nguon === dich ? [nguon] : [nguon, dich];
}

async function luuThuTu(ds) {
  if (!ds || dangSapXep) return;
  dangSapXep = true;
  $("cay").classList.add("dang-luu");
  try {
    const d = await layJson(`${API}/thu-tu`, {
      method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ chuong: ds }),
    });
    cay = d.chuong;
    chuongThat = d.chuongThat ?? cay;
    capNhatViTriDang();
    veCay();
  } catch (e) {
    await taiCay();
    thongBao(e.message);
  } finally {
    dangSapXep = false;
    $("cay").classList.remove("dang-luu");
  }
}

// Bài đang mở bị chuyển chỗ: cập nhật chương, thứ tự trên form (không tính là thay đổi chưa lưu).
function capNhatViTriDang() {
  if (!dang || dang.laMoi) return;
  const c = chuongCua(dang.bai.id), b = c?.bai.find(x => x.id === dang.bai.id);
  if (!b || (b.thuTu === dang.bai.thuTu && c.id === dang.bai.chuong)) return;
  dang.bai.thuTu = b.thuTu;
  if (c.id !== dang.bai.chuong) {
    dang.bai.chuong = c.id;
    const m = c.macDinh;
    dang.chuong = m ? { ...m, codeMau: m.codeMau ?? {}, khaiNiemChuaDay: m.khaiNiemChuaDay ?? [] } : null;
  }
  if (tabChon === "de") veKhung();
}

// Nút ▲ ▼: lên/xuống một bậc; ở đầu/cuối chương thì sang cuối chương trước / đầu chương sau cùng khoá.
function lenXuong(id, huong) {
  const i = cay.findIndex(c => c.bai.some(b => b.id === id));
  if (i < 0) return null;
  const c = cay[i], j = c.bai.findIndex(b => b.id === id);
  if (huong < 0) {
    if (j > 0) return thuTuMoi(id, c.id, j - 1);
    const truoc = cay[i - 1];
    return truoc && truoc.nhom === c.nhom ? thuTuMoi(id, truoc.id, truoc.bai.length) : null;
  }
  if (j < c.bai.length - 1) return thuTuMoi(id, c.id, j + 1);
  const sau = cay[i + 1];
  return sau && sau.nhom === c.nhom ? thuTuMoi(id, sau.id, 0) : null;
}

$("cay").addEventListener("click", e => {
  const n = e.target.closest("[data-len], [data-xuong]");
  if (!n) return;
  e.preventDefault(); e.stopPropagation();
  luuThuTu(lenXuong(n.dataset.len ?? n.dataset.xuong, n.dataset.len ? -1 : 1));
});

// Vị trí thả dưới con trỏ: trên/dưới một dòng bài, hoặc cuối một chương (thả vào tên chương). Chỉ trong cùng khoá.
function viTriTha(e) {
  if (!keoId) return null;
  const nhomNguon = chuongCua(keoId)?.nhom;
  const hang = e.target.closest(".hang-bai");
  if (hang) {
    if (hang.dataset.id === keoId) return null;
    const c = chuongCua(hang.dataset.id);
    if (!c || c.nhom !== nhomNguon) return null;
    const r = hang.getBoundingClientRect(), duoi = e.clientY > r.top + r.height / 2;
    return { el: hang, lop: duoi ? "tha-duoi" : "tha-tren", chuong: c.id, truoc: hang.dataset.id, duoi };
  }
  const ch = e.target.closest("details.chuong-sb");
  const c = ch && cay.find(x => x.id === ch.dataset.chuong);
  if (!c || c.nhom !== nhomNguon) return null;
  return { el: ch, lop: "tha-vao", chuong: c.id, truoc: null };
}
const boDanhDauTha = () => $("cay").querySelectorAll(".tha-tren, .tha-duoi, .tha-vao").forEach(x => x.classList.remove("tha-tren", "tha-duoi", "tha-vao"));

$("cay").addEventListener("dragstart", e => {
  const hang = e.target.closest?.(".hang-bai[draggable='true']");
  if (!hang || dangSapXep) { e.preventDefault(); return; }
  keoId = hang.dataset.id;
  e.dataTransfer.effectAllowed = "move";
  e.dataTransfer.setData("text/plain", keoId);
  hang.classList.add("dang-keo");
});
$("cay").addEventListener("dragover", e => {
  const vt = viTriTha(e);
  boDanhDauTha();
  if (!vt) return;
  e.preventDefault();
  e.dataTransfer.dropEffect = "move";
  vt.el.classList.add(vt.lop);
});
$("cay").addEventListener("drop", e => {
  const vt = viTriTha(e);
  boDanhDauTha();
  if (!vt) return;
  e.preventDefault();
  const id = keoId;
  let viTri;
  if (vt.truoc) {
    // Vị trí tính sau khi nhấc bài đang kéo ra khỏi danh sách.
    const ds = cay.find(c => c.id === vt.chuong).bai.map(b => b.id).filter(x => x !== id);
    viTri = ds.indexOf(vt.truoc) + (vt.duoi ? 1 : 0);
  } else viTri = cay.find(c => c.id === vt.chuong).bai.filter(b => b.id !== id).length;
  luuThuTu(thuTuMoi(id, vt.chuong, viTri));
});
$("cay").addEventListener("dragend", () => {
  keoId = null;
  boDanhDauTha();
  $("cay").querySelectorAll(".dang-keo").forEach(x => x.classList.remove("dang-keo"));
});

// ---------- Mở bài ----------
async function moTheoHash() {
  const h = decodeURIComponent(location.hash.slice(1));
  if (!h) return;
  if (dang && (h === dang.bai.id || h === dang.hashMoi && dang.laMoi)) return;
  if (daSua && !(await xacNhan("Bài đang sửa chưa lưu. Bỏ các thay đổi?"))) {
    history.replaceState(null, "", dang.laMoi ? "#" + dang.hashMoi : "#" + encodeURIComponent(dang.bai.id));
    return;
  }
  $("khung-soan").innerHTML = `<div class="noi-dung"><p class="trong-giua">Đang tải…</p></div>`;
  try {
    if (h.startsWith("moi:")) {
      const g = await layJson(`${API}/bai-moi?chuong=${encodeURIComponent(h.slice(4))}`);
      // Bài riêng của đề chưa theo chương nào (g.chuong = null): thầy cô chọn chương hoặc tự điền code khởi đầu.
      moBai({
        laMoi: true, hashMoi: h, chuong: g.chuong, testAn: [], loiGiaiMau: "", ngonNguLoiGiai: g.chuong?.codeMau?.sql ? "sql" : "python",
        coKiemTra: false, coBanGoc: false, daSoan: false, phienBan: 0, lichSu: [],
        bai: { id: g.id, tieuDe: "", moTaNgan: "", nhomTuoi: "", deBai: "", codeMau: {}, tests: [{ dauVao: "", mongDoi: "" }], bacGoiYToiDa: 0,
          khaiNiemChuaDay: [], goiYSoanSan: [], chuong: g.chuong?.id ?? "", thuTu: g.thuTu, doKho: 1, maGoc: "", soSanh: g.chuong?.codeMau?.sql ? "bang" : "token" },
      });
    } else moBai(await layJson(`${API}/bai/${encodeURIComponent(h)}`));
  } catch (e) {
    $("khung-soan").innerHTML = `<div class="noi-dung"><p class="tin he-thong">${escapeHtml(e.message)}</p></div>`;
  }
}
addEventListener("hashchange", moTheoHash);

function moBai(d) {
  dang = d;
  dang.bai.tests = (d.bai.tests ?? []).map(t => ({ ...t }));
  dang.testAn = (d.testAn ?? []).map(t => ({ ...t }));
  dang.bai.goiYSoanSan = (d.bai.goiYSoanSan ?? []).map(g => ({ ...g }));
  dang.bai.codeMau = { ...(d.bai.codeMau ?? {}) };
  dang.loiGiaiMau ??= "";
  dang.ngonNguLoiGiai ??= d.chuong?.codeMau?.sql ? "sql" : "python";
  daSua = false;
  trinhLoiGiai = null;
  veKhung();
  veCay();
}

const datSua = () => { daSua = true; $("trang-thai-luu").textContent = "Có thay đổi chưa lưu"; $("trang-thai-luu").className = "tt-luu chua"; };

function veKhung() {
  const b = dang.bai;
  // Vẽ lại khung thì trình soạn lời giải cũ mất chỗ: huỷ để không rò bộ nhớ (nội dung đã nằm trong dang.loiGiaiMau).
  trinhLoiGiai?.ed?.dispose?.();
  trinhLoiGiai = null;
  $("khung-soan").innerHTML = `
    <div class="dau-sb">
      <div class="tieu-de-sb"><b>${dang.laMoi ? "Bài mới" : escapeHtml(b.tieuDe || b.id)}</b>
        <small>${escapeHtml(dang.chuong?.ten ?? b.chuong ?? "")} · mã <code>${escapeHtml(b.id)}</code>
        ${deThi ? ` · <span class="nhan-sb moi">bài riêng của đề</span>` : dang.laBaiMoi ? ` · <span class="nhan-sb moi">bài thêm mới</span>` : dang.daSoan ? ` · <span class="nhan-sb sua">đã sửa</span>` : ""}
        ${dang.nguoiSua ? ` · ${escapeHtml(dang.nguoiSua)} sửa ${thoiGian(dang.lucSua)}` : ""}</small></div>
        ${deThi && dang.laMoi ? `<small class="goi-y-de">Bài mới chỉ nằm trong đề này (không vào ngân hàng bài). Soạn xong bấm <b>Lưu vào đề</b>: bài vào cuối đề với 10 điểm rồi quay về trang đề.</small>` : ""}
      <span id="trang-thai-luu" class="tt-luu"></span>
      ${deThi ? `<a class="nut phu nho" href="${veDe(dang.laMoi ? null : b.id)}" title="Về trang sửa đề (điểm từng bài, lớp được giao)">← Về đề thi</a>` : ""}
      ${deThi && !dang.laMoi ? `<a class="nut phu nho" href="/bai.html?de=${encodeURIComponent(deThi)}&id=${encodeURIComponent(b.id)}" target="_blank" title="Mở trang làm bài như học sinh (xem thử, không nộp)">Xem thử ↗</a>` : ""}
      ${!deThi && !dang.laMoi && !dang.laBaiMoi ? `<a class="nut phu nho" href="/bai.html?id=${encodeURIComponent(b.id)}" target="_blank" title="Mở trang làm bài như học sinh">Mở trang học sinh ↗</a>` : ""}
      ${!deThi && !dang.laMoi ? `<button class="nut phu nho" id="nut-nhan-ban" title="Tạo bản sao ngay sau bài này (đủ đề, test, gợi ý, code khởi đầu, lời giải mẫu)">Nhân bản</button>` : ""}
      ${dang.daSoan ? `<button class="nut phu nho" id="nut-bo">${deThi ? "Xoá khỏi đề" : dang.coBanGoc ? "Về bản gốc" : "Xoá bài mới"}</button>` : ""}
      <button class="nut" id="nut-luu">${dang.laMoi ? (deThi ? "Lưu vào đề" : "Thêm bài") : "Lưu"}</button>
    </div>
    <div class="the-tab" id="tab-sb">
      ${[["de", "Đề bài"], ["test", `Test (${b.tests.length} + ${dang.testAn.length} ẩn)`], ["goi-y", `Gợi ý soạn sẵn (${b.goiYSoanSan.length})`],
         ["code", "Code khởi đầu"], ["loi-giai", "Lời giải & chạy thử"], ["lich-su", "Lịch sử"]]
        .map(([k, t]) => `<button class="tab ${k === tabChon ? "chon" : ""}" data-tab="${k}">${t}</button>`).join("")}
    </div>
    <div class="loi-sb" id="loi-sb" hidden></div>
    <div class="noi-dung" id="noi-tab"></div>`;
  $("tab-sb").querySelectorAll("[data-tab]").forEach(n => n.onclick = () => { tabChon = n.dataset.tab; veKhung(); });
  $("nut-luu").onclick = luu;
  if ($("nut-bo")) $("nut-bo").onclick = boBanSoan;
  if ($("nut-nhan-ban")) $("nut-nhan-ban").onclick = nhanBan;
  if (daSua) datSua();
  ({ de: veTabDe, test: veTabTest, "goi-y": veTabGoiY, code: veTabCode, "loi-giai": veTabLoiGiai, "lich-su": veTabLichSu })[tabChon]();
}

// Ô nhập gắn thẳng vào một thuộc tính của đối tượng; đổi giá trị thì đánh dấu chưa lưu.
function gan(el, obj, khoa, doi = v => v, sau) {
  el.addEventListener("input", () => { obj[khoa] = doi(el.type === "checkbox" ? el.checked : el.value); datSua(); sau?.(); });
}
const tuyChon = (ds, chon) => ds.map(([v, t]) => `<option value="${escapeHtml(v)}" ${String(v) === String(chon) ? "selected" : ""}>${escapeHtml(t)}</option>`).join("");

// ---------- Tab Đề bài ----------
function veTabDe() {
  const b = dang.bai, ch = dang.chuong;
  const dsChuong = [...(deThi ? [["", "Không theo chương (tự điền code khởi đầu)"]] : []), ...chuongThat.map(c => [c.id, `${c.nhom} · ${c.tenNgan}`])];
  $("noi-tab").innerHTML = `<div class="hai-cot-de">
    <div class="form-sb">
      <label class="o-sb rong">Tiêu đề<input class="o-nhap" id="f-tieuDe" value="${escapeHtml(b.tieuDe)}" maxlength="200"></label>
      <label class="o-sb">Mã bài${dang.laMoi ? "" : " (không đổi được)"}<input class="o-nhap" id="f-id" value="${escapeHtml(b.id)}" ${dang.laMoi ? "" : "disabled"} pattern="[a-z0-9][a-z0-9_\\-]*"></label>
      <label class="o-sb">Mã gốc (oj)<input class="o-nhap" id="f-maGoc" value="${escapeHtml(b.maGoc ?? "")}"></label>
      <label class="o-sb">${deThi ? "Chương (lấy code khởi đầu, nhóm tuổi chung)" : "Chương"}<select class="o-nhap" id="f-chuong">${tuyChon(dsChuong, b.chuong)}</select></label>
      <label class="o-sb">Thứ tự trong chương<input class="o-nhap" id="f-thuTu" type="number" min="1" value="${b.thuTu}"></label>
      <label class="o-sb">Độ khó<select class="o-nhap" id="f-doKho">${tuyChon([0, 1, 2, 3, 4, 5].map(i => [i, i ? "★".repeat(i) : "Chưa đặt"]), b.doKho)}</select></label>
      <label class="o-sb">Nhóm tuổi<select class="o-nhap" id="f-nhomTuoi">${tuyChon(Object.entries(TEN_NHOM_TUOI).map(([k, t]) => [k, k ? t : `Theo chương (${TEN_NHOM_TUOI[ch?.nhomTuoi] ?? ch?.nhomTuoi ?? "?"})`]), b.nhomTuoi ?? "")}</select></label>
      <label class="o-sb">Bậc gợi ý tối đa của Robo<select class="o-nhap" id="f-bac">${tuyChon([[0, `Theo chương (${ch?.bacGoiYToiDa ?? 3})`], [1, "1"], [2, "2"], [3, "3"], [4, "4"]], b.bacGoiYToiDa)}</select></label>
      <label class="o-sb">So đáp án<select class="o-nhap" id="f-soSanh">${tuyChon(Object.entries(TEN_SO_SANH).filter(([k]) => k !== "kiem-tra" || dang.coKiemTra), b.soSanh)}</select></label>
      ${dang.coKiemTra ? `<p class="trong rong">Bài này có chương trình kiểm tra riêng (nhiều đáp án đúng): máy chấm dùng chương trình đó thay cho so đáp án.</p>` : ""}
      <label class="o-sb rong">Mô tả ngắn (để trống: tự lấy đầu đề bài)<input class="o-nhap" id="f-moTaNgan" value="${escapeHtml(b.moTaNgan ?? "")}" maxlength="500"></label>
      <label class="o-sb rong">Khái niệm chưa dạy (Robo không dùng khi gợi ý), cách nhau bằng dấu phẩy${(ch?.khaiNiemChuaDay?.length && !(b.khaiNiemChuaDay?.length)) ? ` — để trống dùng của chương: ${escapeHtml(ch.khaiNiemChuaDay.join(", "))}` : ""}
        <input class="o-nhap" id="f-khaiNiem" value="${escapeHtml((b.khaiNiemChuaDay ?? []).join(", "))}"></label>
      <label class="o-sb rong">Đề bài (markdown: **đậm**, \`code\`, ### tiêu đề, - danh sách, bảng |a|b|, công thức $a_i$)
        <textarea class="o-test de-sb" id="f-deBai" spellcheck="false">${escapeHtml(b.deBai)}</textarea></label>
    </div>
    <div class="xem-truoc">
      <div class="nhan-o">Xem trước như học sinh thấy</div>
      <div class="de-bai" id="xem-truoc"></div>
    </div></div>`;
  gan($("f-tieuDe"), b, "tieuDe", v => v, veXemTruoc);
  if (dang.laMoi) gan($("f-id"), b, "id", v => v.trim().toLowerCase());
  gan($("f-maGoc"), b, "maGoc", v => v, veXemTruoc);
  // Đổi chương: lấy đủ giá trị mặc định của chương MỚI (code khởi đầu, nhóm tuổi, khái niệm, bậc gợi ý, số bài đầu), không gộp với chương cũ.
  gan($("f-chuong"), b, "chuong", v => v, () => {
    const c = chuongThat.find(x => x.id === b.chuong)?.macDinh;
    dang.chuong = c ? { ...c, codeMau: c.codeMau ?? {}, khaiNiemChuaDay: c.khaiNiemChuaDay ?? [] } : null;
    veKhung();
  });
  gan($("f-thuTu"), b, "thuTu", v => parseInt(v) || 0, veXemTruoc);
  gan($("f-doKho"), b, "doKho", v => parseInt(v) || 0, veXemTruoc);
  gan($("f-nhomTuoi"), b, "nhomTuoi");
  gan($("f-bac"), b, "bacGoiYToiDa", v => parseInt(v) || 0);
  gan($("f-soSanh"), b, "soSanh", v => v, veXemTruoc);
  gan($("f-moTaNgan"), b, "moTaNgan");
  gan($("f-khaiNiem"), b, "khaiNiemChuaDay", v => v.split(",").map(x => x.trim()).filter(Boolean));
  let hen;
  gan($("f-deBai"), b, "deBai", v => v, () => { clearTimeout(hen); hen = setTimeout(veXemTruoc, 250); });
  veXemTruoc();
}

function veXemTruoc() {
  const el = $("xem-truoc");
  if (!el) return;
  const b = dang.bai, soTestAn = dang.testAn.length;
  const laBaiSql = b.soSanh === "bang" || b.soSanh === "bang-thu-tu" || !!(b.codeMau?.sql ?? dang.chuong?.codeMau?.sql);
  const viDu = soTestAn > 0 ? b.tests : b.tests.slice(0, 2);
  const so = b.thuTu && dang.chuong?.soBaiDau ? dang.chuong.soBaiDau + b.thuTu - 1 : b.thuTu;
  el.innerHTML = `<h1>${so ? so + ". " : ""}${escapeHtml(b.tieuDe || "(chưa có tiêu đề)")}</h1>` +
    (b.maGoc ? `<p class="phu">Mã bài ${escapeHtml(b.maGoc)}${b.doKho ? ` · <span class="sao">${"★".repeat(b.doKho)}</span>` : ""}` +
      `${soTestAn ? ` · nộp bài chấm thêm ${soTestAn} test ẩn` : ""}${dang.coKiemTra ? " · nhiều đáp án đúng" : ""}</p>` : "") +
    markdown(b.deBai || "") +
    viDu.map((t, i) => {
      if (laBaiSql) {
        const v = docDauVaoSql(t.dauVao);
        return `<div class="vi-du"><div><b>Ví dụ ${i + 1}</b> · chạy trên CSDL <code>${escapeHtml(v.csdl)}</code></div>
          ${v.kiemTra ? `<div class="phu">Máy chấm xem kết quả bằng câu:</div><pre>${escapeHtml(v.kiemTra)}</pre>` : ""}
          <div><b>Kết quả mong đợi</b></div>${bangHtml(t.mongDoi)}</div>`;
      }
      return `<div class="vi-du"><div><b>Ví dụ ${i + 1}</b></div>
        <div><b>Đầu vào:</b><pre>${escapeHtml(t.dauVao)}</pre></div>
        <div><b>Đầu ra:</b><pre>${escapeHtml(t.mongDoi)}</pre></div></div>`;
    }).join("");
}

// ---------- Tab Test ----------
function veTabTest() {
  const b = dang.bai;
  const o = (t, i, an) => t.lon
    ? `<div class="test-sb lon"><div class="dau-test"><b>${an ? "Test ẩn" : "Ví dụ"} ${i + 1}</b>
        <span class="trong">Dữ liệu lớn (${t.doDaiVao.toLocaleString("vi-VN")} + ${t.doDaiRa.toLocaleString("vi-VN")} ký tự): chỉ xem đoạn đầu, lưu sẽ giữ nguyên.</span>
        <button class="nut phu nho" data-xoa="${an ? "an" : "cong"}:${i}">Xoá</button></div>
        <div class="hai-o"><pre class="o-xem">${escapeHtml(t.dauVao)}…</pre><pre class="o-xem">${escapeHtml(t.mongDoi)}…</pre></div></div>`
    : `<div class="test-sb"><div class="dau-test"><b>${an ? "Test ẩn" : "Ví dụ"} ${i + 1}</b>
        <button class="nut phu nho" data-chuyen="${an ? "an" : "cong"}:${i}" title="${an ? "Cho học sinh thấy trong đề" : "Ẩn khỏi đề, chỉ dùng khi chấm"}">${an ? "→ Ví dụ công khai" : "→ Test ẩn"}</button>
        <button class="nut phu nho" data-xoa="${an ? "an" : "cong"}:${i}">Xoá</button></div>
        <div class="hai-o">
          <label><span class="nhan-o">Đầu vào</span><textarea class="o-test" data-o="${an ? "an" : "cong"}:${i}:dauVao" spellcheck="false">${escapeHtml(t.dauVao ?? "")}</textarea></label>
          <label><span class="nhan-o">Đầu ra mong đợi</span><textarea class="o-test" data-o="${an ? "an" : "cong"}:${i}:mongDoi" spellcheck="false">${escapeHtml(t.mongDoi ?? "")}</textarea></label>
        </div></div>`;
  $("noi-tab").innerHTML = `
    <h3 class="dau-muc">Ví dụ công khai <small>hiện trong đề, học sinh chạy thử được (${b.tests.length})</small></h3>
    ${b.tests.map((t, i) => o(t, i, false)).join("") || `<p class="trong">Chưa có ví dụ công khai.</p>`}
    <button class="nut phu nho" id="them-cong">＋ Thêm ví dụ</button>
    <h3 class="dau-muc">Test ẩn <small>chỉ máy chủ giữ, chấm khi nộp bài (${dang.testAn.length})</small></h3>
    ${dang.testAn.map((t, i) => o(t, i, true)).join("") || `<p class="trong">Chưa có test ẩn.</p>`}
    <button class="nut phu nho" id="them-an">＋ Thêm test ẩn</button>`;
  const ds = k => k === "an" ? dang.testAn : b.tests;
  $("noi-tab").querySelectorAll("[data-o]").forEach(el => {
    const [k, i, f] = el.dataset.o.split(":");
    gan(el, ds(k)[+i], f);
  });
  $("noi-tab").querySelectorAll("[data-xoa]").forEach(n => n.onclick = () => {
    const [k, i] = n.dataset.xoa.split(":");
    ds(k).splice(+i, 1); datSua(); veKhung();
  });
  $("noi-tab").querySelectorAll("[data-chuyen]").forEach(n => n.onclick = () => {
    const [k, i] = n.dataset.chuyen.split(":");
    const [t] = ds(k).splice(+i, 1);
    ds(k === "an" ? "cong" : "an").push(t); datSua(); veKhung();
  });
  $("them-cong").onclick = () => { b.tests.push({ dauVao: "", mongDoi: "" }); datSua(); veKhung(); };
  $("them-an").onclick = () => { dang.testAn.push({ dauVao: "", mongDoi: "" }); datSua(); veKhung(); };
}

// ---------- Tab Gợi ý soạn sẵn ----------
function veTabGoiY() {
  const ds = dang.bai.goiYSoanSan;
  $("noi-tab").innerHTML = `
    <p class="trong">Robo trả đúng gợi ý này (không gọi model) khi bài nộp có kết quả và bậc khớp. Điều kiện để trống thì không xét;
      gợi ý khớp nhiều điều kiện hơn được ưu tiên.</p>
    ${ds.map((g, i) => `<div class="test-sb">
      <div class="dau-test"><b>Gợi ý ${i + 1}</b>
        <select class="o-nhap nho" data-g="${i}:loai">${tuyChon(["WA", "CE", "RE", "TLE"].map(x => [x, `${x} · ${TEN_LOAI[x]}`]), g.loai)}</select>
        <select class="o-nhap nho" data-g="${i}:bac">${tuyChon([1, 2, 3, 4].map(x => [x, `Bậc ${x}`]), g.bac)}</select>
        <button class="nut phu nho" data-xoa-g="${i}">Xoá</button></div>
      <textarea class="o-test" data-g="${i}:noiDung" placeholder="Nội dung gợi ý (markdown)">${escapeHtml(g.noiDung ?? "")}</textarea>
      <details class="dk-sb" ${g.dauVao || g.nhan || g.chua || g.ngonNgu?.length ? "open" : ""}><summary>Điều kiện thêm</summary>
        <div class="hai-o">
          <label><span class="nhan-o">WA/RE: đầu vào của test sai</span><input class="o-nhap" data-g="${i}:dauVao" value="${escapeHtml(g.dauVao ?? "")}"></label>
          <label><span class="nhan-o">WA: đầu ra học sinh nhận được</span><input class="o-nhap" data-g="${i}:nhan" value="${escapeHtml(g.nhan ?? "")}"></label>
          <label><span class="nhan-o">CE/RE: thông báo lỗi có chứa</span><input class="o-nhap" data-g="${i}:chua" value="${escapeHtml(g.chua ?? "")}"></label>
          <label><span class="nhan-o">Chỉ cho ngôn ngữ (cách nhau dấu phẩy: python, cpp…)</span><input class="o-nhap" data-g="${i}:ngonNgu" value="${escapeHtml((g.ngonNgu ?? []).join(", "))}"></label>
        </div></details>
    </div>`).join("") || `<p class="trong">Bài chưa có gợi ý soạn sẵn.</p>`}
    <button class="nut phu nho" id="them-g">＋ Thêm gợi ý</button>`;
  $("noi-tab").querySelectorAll("[data-g]").forEach(el => {
    const [i, f] = el.dataset.g.split(":");
    gan(el, ds[+i], f, f === "bac" ? v => parseInt(v) : f === "ngonNgu" ? v => v.split(",").map(x => x.trim()).filter(Boolean) : v => v);
  });
  $("noi-tab").querySelectorAll("[data-xoa-g]").forEach(n => n.onclick = () => { ds.splice(+n.dataset.xoaG, 1); datSua(); veKhung(); });
  $("them-g").onclick = () => { ds.push({ loai: "WA", bac: 1, noiDung: "" }); datSua(); veKhung(); };
}

// ---------- Tab Code khởi đầu ----------
function veTabCode() {
  const b = dang.bai, chung = dang.chuong?.codeMau ?? {};
  const rieng = Object.keys(b.codeMau).filter(k => b.codeMau[k]?.trim());
  const nhan = id => b.codeMau[id]?.trim() ? `<span class="nhan-sb sua">riêng của bài</span>`
    : rieng.length ? `<span class="trong">học sinh không chọn được ngôn ngữ này</span>`
    : chung[id] ? `<span class="trong">theo chương</span>` : `<span class="trong">chương không dùng</span>`;
  $("noi-tab").innerHTML = `
    <p class="trong">Code có sẵn trong trình soạn khi học sinh mở bài; học sinh chỉ chọn được những ngôn ngữ có code khởi đầu.
      <b>Để trống tất cả</b> thì bài dùng đúng các ngôn ngữ và code chung của chương;
      điền ít nhất một ô thì bài chỉ dùng những ngôn ngữ đã điền.
      ${rieng.length ? "" : "Bài này đang dùng code chung của chương."}</p>
    <button class="nut phu nho" id="chep-chuong">Chép code của chương vào các ô trống</button>
    ${dsNgonNgu.map(n => `<div class="test-sb"><div class="dau-test"><b>${escapeHtml(n.ten)}</b> ${nhan(n.id)}</div>
      <textarea class="o-test code-sb" data-c="${n.id}" spellcheck="false" placeholder="${escapeHtml(chung[n.id] ?? "")}">${escapeHtml(b.codeMau[n.id] ?? "")}</textarea></div>`).join("")}`;
  $("noi-tab").querySelectorAll("[data-c]").forEach(el => gan(el, b.codeMau, el.dataset.c));
  $("chep-chuong").onclick = () => {
    for (const [k, v] of Object.entries(chung)) if (!b.codeMau[k]?.trim()) b.codeMau[k] = v;
    datSua(); veKhung();
  };
}

// ---------- Tab Lời giải & chạy thử ----------
function veTabLoiGiai() {
  $("noi-tab").innerHTML = `
    <p class="trong">Lời giải mẫu chỉ thầy cô thấy (không gửi cho học sinh, Robo không đọc được).
      ${dang.nguonLoiGiai === "nguon-bai" ? "Đang lấy từ thư mục NguonBai của repo; sửa và lưu thì dùng bản mới." : ""}
      Bấm <b>Chạy thử</b> để chấm lời giải với mọi test đang soạn (chưa cần lưu) bằng đúng bộ chấm khi học sinh nộp bài.</p>
    <div class="hang-dau"><select class="o-nhap nho" id="ngon-ngu-lg">${tuyChon(dsNgonNgu.map(n => [n.id, n.ten]), dang.ngonNguLoiGiai)}</select>
      <button class="nut xanh" id="chay-thu">${icon("play", 15)} Chạy thử với ${dang.bai.tests.length + dang.testAn.length} test</button></div>
    <div class="vung-code vung-lg" id="vung-lg"></div>
    <div id="ket-qua-chay"></div>`;
  $("ngon-ngu-lg").onchange = e => { dang.ngonNguLoiGiai = e.target.value; trinhLoiGiai?.setOption("mode", e.target.value); datSua(); };
  taoTrinhSoan($("vung-lg"), { value: dang.loiGiaiMau, ngonNgu: dang.ngonNguLoiGiai }).then(t => {
    trinhLoiGiai = t;
    t.on("change", () => { dang.loiGiaiMau = t.getValue(); datSua(); });
  });
  $("chay-thu").onclick = chayThu;
}

const testGui = ds => ds.map(t => t.lon ? { giu: t.giu } : { dauVao: t.dauVao ?? "", mongDoi: t.mongDoi ?? "" });

async function chayThu() {
  const nut = $("chay-thu"), kq = $("ket-qua-chay");
  nut.disabled = true;
  kq.innerHTML = `<p class="dang-nghi">Đang chấm…</p>`;
  try {
    const r = await layJson(`${API}/chay-thu`, {
      method: "POST", headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        baiId: dang.laMoi ? null : dang.bai.id, ngonNgu: dang.ngonNguLoiGiai, code: dang.loiGiaiMau, soSanh: dang.bai.soSanh,
        tests: testGui(dang.bai.tests), testAn: testGui(dang.testAn),
      }),
    });
    const dat = r.tomTat.loai === "AC";
    kq.innerHTML = `<p class="ket-luan ${dat ? "dat" : "truot"}">${dat ? "Lời giải đúng mọi test" : TEN_LOAI[r.tomTat.loai] ?? r.tomTat.loai}
        <small>${r.tomTat.soDung}/${r.tomTat.tong} test đúng</small></p>
      <table class="ds-nop"><thead><tr><th>Test</th><th>Kết quả</th><th>Thời gian</th><th></th></tr></thead><tbody>
      ${r.tests.map((t, i) => `<tr><td>${escapeHtml(t.ten)}</td><td class="${t.loai === "AC" ? "so-dung" : "so-sai"}">${escapeHtml(TEN_LOAI[t.loai] ?? t.loai)}</td>
        <td>${t.thoiGianMs} ms</td><td>${t.loai === "AC" ? "" : `<button class="nut phu nho" data-xem="${i}">Xem</button>`}</td></tr>`).join("")}
      </tbody></table><div id="chi-tiet-chay"></div>`;
    kq.querySelectorAll("[data-xem]").forEach(n => n.onclick = () => {
      const t = r.tests[+n.dataset.xem];
      $("chi-tiet-chay").innerHTML = `<h4>${escapeHtml(t.ten)} · ${escapeHtml(TEN_LOAI[t.loai] ?? t.loai)}</h4>
        <div class="nhan-o">Đầu vào</div><pre class="o-xem">${escapeHtml(t.dauVao ?? "")}</pre>
        <div class="hai-o"><div><div class="nhan-o">Đầu ra mong đợi</div><pre class="o-xem">${escapeHtml(t.mongDoi ?? "")}</pre></div>
        <div><div class="nhan-o">Lời giải in ra</div><pre class="o-xem">${escapeHtml(t.dauRa ?? "")}</pre></div></div>
        ${t.thongBaoLoi ? `<div class="nhan-o">Thông báo lỗi</div><pre class="o-xem loi">${escapeHtml(t.thongBaoLoi)}</pre>` : ""}`;
    });
  } catch (e) {
    kq.innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`;
  } finally { nut.disabled = false; }
}

// ---------- Tab Lịch sử ----------
function veTabLichSu() {
  const TEN = { them: "Thêm bài", sua: "Sửa", bo: "Bỏ bản soạn", "nhan-ban": "Nhân bản từ bài khác" };
  $("noi-tab").innerHTML = dang.lichSu?.length
    ? `<table class="ds-nop"><thead><tr><th>Lúc</th><th>Người sửa</th><th>Việc</th></tr></thead><tbody>
      ${dang.lichSu.map(l => `<tr><td>${new Date(l.luc).toLocaleString("vi-VN")}</td><td>${escapeHtml(l.nguoiSua)}</td><td>${TEN[l.hanhDong] ?? escapeHtml(l.hanhDong)}</td></tr>`).join("")}
      </tbody></table>
      <p class="trong">${deThi ? "Bài riêng của đề: chỉ học sinh đang làm đề này thấy, không có trong danh sách bài thường." : dang.coBanGoc ?"Bài gốc trong kho bài vẫn còn nguyên: bấm \"Về bản gốc\" để bỏ mọi chỉnh sửa." : "Bài này thêm trên trang soạn bài."}</p>`
    : `<p class="trong">Bài chưa được sửa trên trang này${dang.coBanGoc ? " (đang dùng bản gốc trong kho bài)" : ""}.</p>`;
}

// ---------- Lưu ----------
function kiemTraTruoc() {
  const b = dang.bai, loi = [];
  if (!/^[a-z0-9][a-z0-9_-]{0,63}$/.test(b.id)) loi.push("Mã bài chỉ gồm chữ thường không dấu, số, '-' hoặc '_'.");
  if (!b.tieuDe?.trim()) loi.push("Bài cần có tiêu đề.");
  if (!b.deBai?.trim()) loi.push("Bài cần có đề bài.");
  if (!(b.thuTu > 0)) loi.push("Thứ tự trong chương phải là số nguyên dương.");
  if (b.tests.length + dang.testAn.length === 0) loi.push("Bài cần ít nhất một test.");
  if (deThi && !b.chuong && !Object.values(b.codeMau ?? {}).some(v => v?.trim()))
    loi.push("Bài không theo chương nào: điền ít nhất một ô ở tab Code khởi đầu (học sinh chỉ chọn được ngôn ngữ có code), hoặc chọn chương ở tab Đề bài để dùng code chung của chương.");
  [...b.tests.map((t, i) => ["Ví dụ", t, i]), ...dang.testAn.map((t, i) => ["Test ẩn", t, i])].forEach(([ten, t, i]) => {
    if (!t.lon && !String(t.mongDoi ?? "").trim()) loi.push(`${ten} ${i + 1}: đầu ra mong đợi đang trống.`);
  });
  b.goiYSoanSan.forEach((g, i) => { if (!g.noiDung?.trim()) loi.push(`Gợi ý ${i + 1}: chưa có nội dung.`); });
  if (dang.loiGiaiMau?.trim() && !dang.ngonNguLoiGiai) loi.push("Chọn ngôn ngữ của lời giải mẫu.");
  return loi;
}

function hienLoi(loi) {
  const el = $("loi-sb");
  el.hidden = !loi.length;
  el.innerHTML = loi.length ? `<b>Chưa lưu được:</b><ul>${loi.map(l => `<li>${escapeHtml(l)}</li>`).join("")}</ul>` : "";
}

async function luu() {
  if (trinhLoiGiai) dang.loiGiaiMau = trinhLoiGiai.getValue();
  const loi = kiemTraTruoc();
  hienLoi(loi);
  if (loi.length) return;
  const b = dang.bai;
  const yc = {
    id: b.id, chuong: b.chuong, tieuDe: b.tieuDe, moTaNgan: b.moTaNgan, nhomTuoi: b.nhomTuoi ?? "", deBai: b.deBai,
    codeMau: b.codeMau, tests: testGui(b.tests), testAn: testGui(dang.testAn), bacGoiYToiDa: b.bacGoiYToiDa,
    khaiNiemChuaDay: b.khaiNiemChuaDay ?? [], goiYSoanSan: b.goiYSoanSan.map(g => ({ ...g, ngonNgu: g.ngonNgu?.length ? g.ngonNgu : null })),
    thuTu: b.thuTu, doKho: b.doKho, maGoc: b.maGoc, soSanh: b.soSanh,
    loiGiaiMau: dang.loiGiaiMau, ngonNguLoiGiai: dang.ngonNguLoiGiai, phienBan: dang.phienBan,
  };
  $("nut-luu").disabled = true;
  try {
    const moi = await layJson(dang.laMoi ? `${API}/bai` : `${API}/bai/${encodeURIComponent(b.id)}`, {
      method: dang.laMoi ? "POST" : "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify(yc),
    });
    daSua = false;
    // Bài riêng mới đã vào đề (cuối đề, điểm mặc định): quay về trang đề, mở tab Bài.
    if (deThi && dang.laMoi) { location.href = veDe(moi.bai.id); return; }
    moBai(moi);
    history.replaceState(null, "", "#" + encodeURIComponent(moi.bai.id));
    $("trang-thai-luu").textContent = deThi ? "Đã lưu vào đề" : "Đã lưu, học sinh thấy ngay";
    $("trang-thai-luu").className = "tt-luu xong";
    taiCay();
  } catch (e) {
    hienLoi(e.message.split("\n"));
    $("nut-luu").disabled = false;
  }
}

async function boBanSoan() {
  const b = dang.bai;
  const hoi = deThi
    ? `Xoá bài riêng "${b.tieuDe}" khỏi đề? Bài nộp của học sinh ở bài này không còn được tính điểm.`
    : dang.coBanGoc
    ? `Bỏ mọi chỉnh sửa của bài "${b.tieuDe}" và dùng lại bản gốc trong kho bài?`
    : `Xoá bài mới "${b.tieuDe}"? Học sinh sẽ không thấy bài này nữa (bản soạn vẫn được cất vào thư mục da-bo trên máy chủ).`;
  if (!(await xacNhan(hoi))) return;
  try {
    const r = await layJson(`${API}/bai/${encodeURIComponent(b.id)}`, { method: "DELETE" });
    daSua = false;
    await taiCay();
    if (r.conBai) { dang = null; moTheoHash(); }
    else { dang = null; history.replaceState(null, "", location.pathname + location.search); $("khung-soan").innerHTML = `<div class="noi-dung"><p class="trong-giua">Đã xoá bài mới.</p></div>`; veCay(); }
  } catch (e) { thongBao(e.message); }
}

// Nhân bản: máy chủ chép bài đã lưu (đề, test, gợi ý, code khởi đầu, lời giải mẫu) thành bài mới ngay sau bài gốc, rồi mở bản sao.
async function nhanBan() {
  const b = dang.bai;
  const hoi = `Nhân bản bài "${b.tieuDe}"? Bản sao (tiêu đề thêm "(bản sao)") nằm ngay sau bài gốc, học sinh thấy ngay.`
    + (daSua ? "\n\nBài đang có thay đổi chưa lưu: bản sao lấy theo bản đã lưu, các thay đổi đang sửa sẽ bị bỏ." : "");
  if (!(await xacNhan(hoi))) return;
  const nut = $("nut-nhan-ban");
  if (nut) nut.disabled = true;
  try {
    const moi = await layJson(`${API}/bai/${encodeURIComponent(b.id)}/nhan-ban`, { method: "POST" });
    daSua = false;
    moBai(moi);
    history.replaceState(null, "", "#" + encodeURIComponent(moi.bai.id));
    $("trang-thai-luu").textContent = `Đã nhân bản từ "${b.tieuDe}"`;
    $("trang-thai-luu").className = "tt-luu xong";
    taiCay();
  } catch (e) {
    if ($("nut-nhan-ban")) $("nut-nhan-ban").disabled = false;
    thongBao(e.message);
  }
}

await taiCay();
moTheoHash();
