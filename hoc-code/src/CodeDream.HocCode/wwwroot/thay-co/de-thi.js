// Trang đề thi / bài kiểm tra của thầy cô, quản trị: tạo đề (tên, mô tả, thời gian làm, khung giờ mở–đóng), chọn bài từ ngân hàng
// bài hoặc soạn bài riêng cho đề (mở trang Soạn bài ở chế độ đề thi), đặt điểm từng bài, giao cho lớp mình phụ trách, xem kết quả.
import { escapeHtml, layJson, layToi, hienNguoiDung, thoiGian, icon } from "../app.js";

const $ = id => document.getElementById(id);
const toi = await layToi();
if (!toi.dangNhap) location.href = `/dang-nhap.html?tiep=${encodeURIComponent(location.pathname + location.search + location.hash)}`;
hienNguoiDung($("nguoi-dung"));
if (toi.dangNhap && toi.vaiTro === "hoc-sinh") {
  document.querySelector("main").innerHTML = `<div class="trang"><p class="trong-giua">Trang này dành cho thầy cô. <a href="/de-thi.html">Về trang bài kiểm tra</a></p></div>`;
  throw new Error("học sinh");
}

const TEN_TT = { "sap-mo": "Sắp mở", "dang-mo": "Đang mở", "da-dong": "Đã đóng" };
const TEN_TT_HS = { "chua-lam": "Chưa làm", "dang-lam": "Đang làm", "da-xong": "Đã xong" };
const so = x => Number(x).toLocaleString("vi-VN", { maximumFractionDigits: 2 });
const gio = iso => new Date(iso).toLocaleString("vi-VN", { hour: "2-digit", minute: "2-digit", day: "2-digit", month: "2-digit", year: "numeric" });
// <input type="datetime-local"> dùng giờ máy, máy chủ lưu giờ UTC.
const raInput = iso => { const d = new Date(iso); return new Date(d - d.getTimezoneOffset() * 60000).toISOString().slice(0, 16); };
const vaoIso = v => v ? new Date(v).toISOString() : null;
const boDau = s => String(s ?? "").normalize("NFD").replace(/\p{Mn}/gu, "").replace(/đ/g, "d").replace(/Đ/g, "D").toLowerCase();
const tuyThoiGian = giay => giay == null ? "–" : `${Math.floor(giay / 60)} phút ${String(giay % 60).padStart(2, "0")} giây`;

let ds = [];            // đề thầy cô thấy (tóm tắt)
let dang = null;        // đề đang mở: như /api/quan-ly-de-thi/{id}, hoặc đề mới chưa lưu
let daSua = false;
let tab = "thong-tin";
let lopCuaToi = null;   // lớp mình phụ trách (QLĐT)
let nganHang = null;    // ngân hàng bài { nhom, bai } (từ /api/soan-bai/cay, kèm số test), để chọn vào đề
let timNh = "";         // ô tìm trong ngân hàng bài
const moNh = new Set(); // nhóm, chương đang mở trong cây ngân hàng
let cuonNh = 0;         // chỗ cuộn của khung ngân hàng cần giữ khi vẽ lại
let baiVuaThem = null;  // bài vừa thêm (từ ngân hàng, hoặc bài riêng vừa soạn xong): tô sáng trong danh sách
const DIEM_MAC_DINH = 10; // như DeThiDichVu.DiemMacDinh
let ketQua = null, hsChon = null;

addEventListener("beforeunload", e => { if (daSua) { e.preventDefault(); e.returnValue = ""; } });

// Trang Soạn bài (bài riêng của đề) quay về: ?tab=bai&bai=<mã bài vừa lưu> → mở thẳng tab Bài, tô sáng bài đó.
if (location.search) {
  const p = new URLSearchParams(location.search);
  if (p.get("tab") === "bai") tab = "bai";
  baiVuaThem = p.get("bai");
  history.replaceState(null, "", location.pathname + location.hash);
}

// ---------- Danh sách đề ----------
async function taiDs() {
  try { ds = await layJson("/api/quan-ly-de-thi"); }
  catch (e) { $("ds-de").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  veDs();
}
// Ngân hàng đề: đề công khai mọi thầy cô thấy, đề riêng chỉ người tạo (và quản trị) thấy.
const nhanCheDo = d => d.congKhai ? `<span class="nhan-de cong-khai" title="Mọi thầy cô thấy và thêm được vào lớp mình dạy">công khai</span>`
  : `<span class="nhan-de rieng" title="Chỉ người tạo đề và quản trị thấy">riêng</span>`;
const LOC_DE = { "tat-ca": () => true, "cua-toi": d => d.cuaToi, "cong-khai": d => d.congKhai };

function veDs() {
  const q = boDau($("tim").value.trim());
  const locCheDo = LOC_DE[$("loc-de")?.value] ?? LOC_DE["tat-ca"];
  const khop = d => !q || boDau(d.ten).includes(q) || boDau(d.nguoiTao).includes(q) || d.lop.some(l => boDau(l.ten).includes(q));
  const loc = ds.filter(d => locCheDo(d) && khop(d));
  $("ds-de").innerHTML = loc.map(d => `<a class="de-ds ${d.id === dang?.id ? "chon" : ""}" href="#${encodeURIComponent(d.id)}">
      <b>${escapeHtml(d.ten)}</b>
      <small><span class="nhan-de ${d.trangThai}">${TEN_TT[d.trangThai]}</span>${nhanCheDo(d)}${gio(d.moLuc)} · ${d.thoiGianPhut} phút · ${d.soBai} bài${d.soLuot == null ? "" : ` · ${d.soLuot} lượt làm`}</small><br>
      <small>${d.lop.length ? escapeHtml(d.lop.map(l => l.ten).join(", ")) : d.duocSua ? "Chưa giao lớp nào" : "Chưa giao lớp bạn dạy"}${d.cuaToi ? "" : ` · ${escapeHtml(d.nguoiTao)} tạo`}</small></a>`).join("")
    || `<p class="trong">${ds.length ? "Không có đề nào khớp." : "Chưa có đề nào. Bấm ＋ Đề mới để tạo."}</p>`;
}
$("tim").oninput = veDs;
if ($("loc-de")) $("loc-de").onchange = veDs;

// ---------- Mở đề ----------
function deMoi() {
  const mo = new Date(); mo.setMinutes(0, 0, 0); mo.setHours(mo.getHours() + 1);
  const dong = new Date(mo); dong.setDate(dong.getDate() + 7);
  return { laMoi: true, id: null, ten: "", moTa: "", thoiGianPhut: 45, moLuc: mo.toISOString(), dongLuc: dong.toISOString(),
    lop: [], bai: [], phienBan: 0, phienBanLop: 0, duocSua: true, duocGiaoLop: true, cuaToi: true, congKhai: false, trangThai: "sap-mo", soLuot: 0 };
}

async function theoHash() {
  const h = decodeURIComponent(location.hash.slice(1));
  if (!h) return;
  if (dang && (h === dang.id || h === "moi" && dang.laMoi)) return;
  if (daSua && !(await xacNhan("Đề đang sửa chưa lưu. Bỏ các thay đổi?"))) {
    history.replaceState(null, "", "#" + (dang.laMoi ? "moi" : encodeURIComponent(dang.id)));
    return;
  }
  if (dang && h !== dang.id) baiVuaThem = null;
  $("khung-de").innerHTML = `<div class="noi-dung"><p class="trong-giua">Đang tải…</p></div>`;
  try {
    if (h === "moi") tab = "thong-tin";
    moDe(h === "moi" ? deMoi() : await layJson(`/api/quan-ly-de-thi/${encodeURIComponent(h)}`));
  } catch (e) {
    dang = null;
    $("khung-de").innerHTML = `<div class="noi-dung"><p class="tin he-thong">${escapeHtml(e.message)}</p></div>`;
  }
}
addEventListener("hashchange", theoHash);

function moDe(d) {
  // lopGoc: lớp đang được giao lúc mở (đề không còn công khai: thầy cô khác không giao thêm được);
  // lopBanGiao: lớp do chính mình giao (thầy cô không sửa được đề chỉ bỏ giao được những lớp này);
  // congKhaiGoc: chế độ lúc mở, để hỏi lại khi chuyển từ công khai về riêng.
  dang = { ...d, bai: (d.bai ?? []).map(b => ({ ...b })), lopIds: new Set((d.lop ?? []).map(l => l.id)),
    lopGoc: new Set((d.lop ?? []).map(l => l.id)), lopBanGiao: new Set((d.lop ?? []).filter(l => l.banGiao).map(l => l.id)),
    congKhai: !!d.congKhai, congKhaiGoc: !!d.congKhai };
  daSua = false; ketQua = null; hsChon = null;
  veKhung();
  veDs();
}

// Bài riêng soạn ngay trong tab này (trang Soạn bài ?de=), lưu xong quay về thì trang tải lại: không cần tải lại đề khi focus cửa sổ
// (vẽ lại cả khung làm mất chỗ cuộn, ô đang gõ, bài nộp đang xem ở tab Kết quả).

const datSua = () => { daSua = true; const t = $("trang-thai-luu"); if (t) { t.textContent = "Có thay đổi chưa lưu"; t.className = "tt-luu chua"; } };

function veKhung() {
  const d = dang, khoa = !d.duocSua;
  if (tab === "ket-qua" && d.laMoi) tab = "thong-tin";
  $("khung-de").innerHTML = `
    <div class="dau-sb">
      <div class="tieu-de-sb"><b>${d.laMoi ? "Đề mới" : escapeHtml(d.ten)}</b>
        <small>${d.laMoi ? "Chưa lưu · bấm Tạo đề, hoặc tạo bài mới ở tab Bài (tự lưu đề)" : `<span class="nhan-de ${d.trangThai}">${TEN_TT[d.trangThai]}</span>${nhanCheDo(d)}
          ${escapeHtml(d.nguoiTao ?? "")} tạo · ${escapeHtml(d.nguoiSua ?? "")} sửa ${d.lucSua ? thoiGian(d.lucSua) : ""}${d.soLuot == null ? "" : ` · ${d.soLuot} lượt làm`}`}
          ${!khoa ? "" : d.duocGiaoLop ? " · <b>đề công khai</b>: xem và thêm vào lớp bạn dạy (tab Thông tin & lớp); chỉ người tạo đề hoặc quản trị sửa được nội dung"
            : " · <b>chỉ xem</b> (người tạo đề hoặc quản trị mới sửa được)"}</small></div>
      <span id="trang-thai-luu" class="tt-luu"></span>
      ${d.laMoi ? "" : `<a class="nut phu nho" href="/de-thi.html#${encodeURIComponent(d.id)}" target="_blank" title="Mở trang bài kiểm tra như học sinh thấy">Xem thử ↗</a>`}
      ${!d.laMoi && !khoa ? `<button class="nut phu nho" id="nut-xoa">Xoá đề</button>` : ""}
      ${khoa ? `<button class="nut" id="nut-luu" title="Chỉ lưu các lớp bạn phụ trách được giao đề, không đổi nội dung đề">Lưu lớp</button>`
        : `<button class="nut" id="nut-luu">${d.laMoi ? "Tạo đề" : "Lưu"}</button>`}
    </div>
    <div class="the-tab" id="tab-de">
      ${[["thong-tin", "Thông tin & lớp"], ["bai", `Bài (${d.bai.length}) · ${so(d.bai.reduce((s, b) => s + Number(b.diem || 0), 0))} điểm`], ...(d.laMoi ? [] : [["ket-qua", "Kết quả"]])]
        .map(([k, t]) => `<button class="tab ${k === tab ? "chon" : ""}" data-tab="${k}">${t}</button>`).join("")}
    </div>
    <div class="loi-sb" id="loi-de" hidden></div>
    <div class="noi-dung" id="noi-tab"></div>`;
  $("tab-de").querySelectorAll("[data-tab]").forEach(n => n.onclick = () => { tab = n.dataset.tab; veKhung(); });
  $("nut-luu")?.addEventListener("click", luu);
  $("nut-xoa")?.addEventListener("click", xoa);
  if (daSua) datSua();
  return ({ "thong-tin": veThongTin, bai: veBai, "ket-qua": veKetQua })[tab]();   // promise: xong khi tab vẽ xong (cả khung ngân hàng)
}

// ---------- Tab Thông tin & lớp ----------
async function veThongTin() {
  const d = dang, khoa = d.duocSua ? "" : "disabled";
  $("noi-tab").innerHTML = `<div class="form-sb">
      <label class="o-sb rong">Tên đề<input class="o-nhap" id="f-ten" maxlength="200" value="${escapeHtml(d.ten)}" ${khoa} placeholder="vd. Kiểm tra giữa kỳ · Python 1"></label>
      <label class="o-sb">Mở lúc<input class="o-nhap" id="f-mo" type="datetime-local" value="${raInput(d.moLuc)}" ${khoa}></label>
      <label class="o-sb">Đóng lúc<input class="o-nhap" id="f-dong" type="datetime-local" value="${raInput(d.dongLuc)}" ${khoa}></label>
      <label class="o-sb">Thời gian làm bài (phút)<input class="o-nhap" id="f-phut" type="number" min="1" max="1440" value="${d.thoiGianPhut}" ${khoa}></label>
      <p class="trong">Học sinh bấm <b>Bắt đầu</b> trong khung giờ mở–đóng thì có đủ số phút này, nhưng không quá giờ đóng đề.
        Đổi giờ đóng hoặc thời gian sau khi đã có em làm thì áp dụng ngay cho cả các em đang làm.</p>
      <label class="o-sb rong">Mô tả, lời dặn (markdown, học sinh thấy trước khi bắt đầu)
        <textarea class="o-test" id="f-mota" rows="5" ${khoa}>${escapeHtml(d.moTa ?? "")}</textarea></label>
    </div>
    <h3 class="dau-muc">Ngân hàng đề <small>${d.duocSua ? "đổi lúc nào cũng được" : `chế độ do ${escapeHtml(d.nguoiTao ?? "người tạo đề")} chọn`}</small></h3>
    <div class="che-do-de">
      <label><input type="radio" name="che-do" value="rieng" ${d.congKhai ? "" : "checked"} ${khoa}>
        <span><b>Riêng</b><small>Chỉ ${d.cuaToi ? "bạn" : "người tạo đề"} và quản trị thấy đề này.</small></span></label>
      <label><input type="radio" name="che-do" value="cong-khai" ${d.congKhai ? "checked" : ""} ${khoa}>
        <span><b>Công khai</b><small>Mọi thầy cô thấy đề, xem được bài, điểm, thời gian (không có test ẩn, lời giải) và thêm đề vào lớp mình dạy.
          Chỉ người tạo đề và quản trị sửa được nội dung.</small></span></label>
    </div>
    <p class="ghi-chu-de" id="ghi-chu-che-do"></p>
    <h3 class="dau-muc">${d.duocSua ? "Giao cho lớp" : "Thêm vào lớp bạn dạy"} <small>học sinh của lớp được giao thấy đề trong khung giờ mở</small></h3>
    <div id="ds-lop"><p class="trong">Đang tải lớp từ QLĐT…</p></div>`;
  const ghiChuCheDo = () => {
    const el = $("ghi-chu-che-do");
    if (!el) return;
    el.textContent = d.duocSua && d.congKhaiGoc && !d.congKhai && !d.laMoi
      ? "Chuyển về riêng: các lớp thầy cô khác đã giao vẫn giữ (học sinh đang làm không bị mất bài), nhưng thầy cô khác không thấy đề trong ngân hàng đề và không giao thêm lớp được nữa."
      : !d.duocSua && !d.duocGiaoLop
        ? "Đề này đang là đề riêng của người tạo: bạn thấy vì lớp bạn phụ trách đang được giao. Chỉ bỏ giao được lớp do chính bạn giao, không giao thêm lớp được."
        : !d.duocSua
          ? "Bạn chỉ thêm / bỏ được lớp bạn dạy; lớp do người tạo đề hoặc thầy cô khác giao thì giữ nguyên."
          : "";
  };
  ghiChuCheDo();
  $("noi-tab").querySelectorAll("input[name=che-do]").forEach(r => r.onchange = () => { d.congKhai = r.value === "cong-khai"; ghiChuCheDo(); datSua(); });
  const gan = (id, khoaTruong, doi = v => v) => $(id).addEventListener("input", e => { d[khoaTruong] = doi(e.target.value); datSua(); });
  gan("f-ten", "ten");
  gan("f-mota", "moTa");
  gan("f-phut", "thoiGianPhut", v => parseInt(v) || 0);
  gan("f-mo", "moLuc", vaoIso);
  gan("f-dong", "dongLuc", vaoIso);
  try { lopCuaToi ??= await layJson("/api/thay-co/lop"); }
  catch (e) { $("ds-lop").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  if (dang !== d || tab !== "thong-tin") return;
  const cuaToi = new Set(lopCuaToi.map(l => l.id));
  const khac = (d.lop ?? []).filter(l => !cuaToi.has(l.id));
  // Chủ đề, quản trị: giao / bỏ giao mọi lớp mình phụ trách. Thầy cô khác: lớp đang giao chỉ bỏ được nếu chính mình giao
  // (lớp chủ đề giao giữ nguyên dù mình là trợ giảng / dạy thay); lớp chưa giao chỉ thêm được khi đề công khai.
  const lyDoKhoa = l => d.duocSua ? ""
    : d.lopGoc.has(l.id) ? (d.lopBanGiao.has(l.id) ? "" : "Lớp do người tạo đề hoặc thầy cô khác giao: giữ nguyên")
    : d.duocGiaoLop ? "" : "Đề riêng của người khác: không giao thêm lớp được";
  $("ds-lop").innerHTML = `<div class="ds-lop-giao">
    ${lopCuaToi.map(l => { const ly = lyDoKhoa(l); return `<label ${ly ? `class="khac" title="${escapeHtml(ly)}"` : ""}><input type="checkbox" data-lop="${l.id}" ${d.lopIds.has(l.id) ? "checked" : ""} ${ly ? "disabled" : ""}>
      ${escapeHtml(l.ten)}${l.maLop ? ` <small class="trong">${escapeHtml(l.maLop)}</small>` : ""}</label>`; }).join("")}
    ${khac.map(l => `<label class="khac" title="Lớp người khác giao, bạn không phụ trách: giữ nguyên"><input type="checkbox" checked disabled>${escapeHtml(l.ten)}</label>`).join("")}
    </div>${d.soLopKhac ? `<p class="trong">Đề còn giao cho ${d.soLopKhac} lớp của thầy cô khác (giữ nguyên).</p>` : ""}
    ${lopCuaToi.length || khac.length ? "" : `<p class="trong">Bạn chưa phụ trách lớp nào đang mở trên QLĐT.</p>`}`;
  $("ds-lop").querySelectorAll("[data-lop]").forEach(c => c.onchange = () => {
    c.checked ? d.lopIds.add(c.dataset.lop) : d.lopIds.delete(c.dataset.lop);
    datSua();
  });
}

// ---------- Tab Bài ----------
const linkSoan = (deId, hash) => `/thay-co/soan-bai.html?de=${encodeURIComponent(deId)}#${encodeURIComponent(hash)}`;

function veBai() {
  const d = dang, khoa = !d.duocSua;
  const tong = so(d.bai.reduce((s, b) => s + Number(b.diem || 0), 0));
  $("noi-tab").innerHTML = `
    <p class="trong">Mỗi bài tính điểm theo số test đúng (ví dụ + test ẩn) của lần nộp cao nhất. Học sinh không thấy test ẩn, kể cả khi xem kết quả chấm.
      Bài lấy từ ngân hàng vẫn hiện ở danh sách bài thường nếu chương đã mở cho lớp (đề bài và ví dụ xem được trước; dữ liệu test ẩn được che tới khi đóng đề); muốn giữ kín đề thì <b>tạo bài mới cho đề</b>.</p>
    <div class="cuon-ngang"><table class="bang-de"><thead><tr><th>#</th><th>Bài</th><th class="so">Test</th><th class="so">Điểm</th><th></th></tr></thead><tbody>
    ${d.bai.map((b, i) => `<tr class="${b.baiId === baiVuaThem ? "chon" : ""}">
      <td>${i + 1}</td>
      <td>${b.rieng && !khoa ? `<a href="${linkSoan(d.id, b.baiId)}" data-soan="${escapeHtml(b.baiId)}" title="Mở để sửa đề bài, test, lời giải">${escapeHtml(b.tieuDe ?? b.baiId)}</a>` : escapeHtml(b.tieuDe ?? b.baiId)}
        ${b.rieng ? `<span class="nhan-sb moi" title="Soạn riêng cho đề, không có trong ngân hàng bài">bài riêng</span>` : `<span class="nhan-sb nh" title="Lấy từ ngân hàng bài">ngân hàng</span>`}${b.conBai === false ? `<span class="nhan-sb sua">không còn</span>` : ""}<br>
        <small>${escapeHtml(b.baiId)}${b.maGoc ? " · " + escapeHtml(b.maGoc) : ""}${b.chuong ? " · " + escapeHtml(b.chuong) : ""}</small></td>
      <td class="so">${b.soVidu ?? "?"} + ${b.soTestAn ?? "?"} ẩn</td>
      <td class="so"><input class="o-nhap nho diem" type="number" min="0.01" max="1000" step="0.25" data-diem="${i}" value="${b.diem}" ${khoa ? "disabled" : ""}></td>
      <td class="so">${khoa ? "" : `<button class="nut phu nho" data-len="${i}" ${i ? "" : "disabled"} title="Lên">↑</button>
        <button class="nut phu nho" data-xuong="${i}" ${i < d.bai.length - 1 ? "" : "disabled"} title="Xuống">↓</button>
        ${b.rieng ? `<a class="nut phu nho" href="${linkSoan(d.id, b.baiId)}" data-soan="${escapeHtml(b.baiId)}" title="Sửa đề bài, test, lời giải (xoá bài riêng ở trang soạn)">✎ Sửa</a>` : `<button class="nut phu nho" data-bo="${i}">Bỏ</button>`}`}</td>
    </tr>`).join("") || `<tr><td colspan="5" class="trong">Đề chưa có bài nào. Tạo bài mới cho đề hoặc thêm bài từ ngân hàng ở bên dưới.</td></tr>`}
    </tbody><tfoot><tr><td></td><td><b>Tổng</b></td><td></td><td class="so"><b>${tong}</b></td><td></td></tr></tfoot></table></div>
    ${khoa ? "" : `<div class="khoi-them-bai">
      <div class="khoi-bai-moi">
        <div class="dau-khoi"><b>Tạo bài mới cho đề (ngoài ngân hàng)</b>
          <small>Tự soạn tiêu đề, đề bài, test công khai và test ẩn, code khởi đầu, lời giải mẫu. Bài chỉ nằm trong đề này:
            học sinh chỉ thấy khi làm bài kiểm tra, không có trong ngân hàng bài. Lưu xong bài vào đề với ${so(DIEM_MAC_DINH)} điểm.</small></div>
        ${d.laMoi ? `<label class="o-sb">Tên đề (đề chưa lưu: bấm tạo bài thì tự lưu đề trước)
          <input class="o-nhap" id="ten-de-nhanh" maxlength="200" value="${escapeHtml(d.ten)}" placeholder="vd. Kiểm tra giữa kỳ · Python 1"></label>` : ""}
        <div class="hang-tao-bai"><button class="nut" id="nut-bai-rieng">＋ Tạo bài mới</button>
          <span class="trong" id="tt-bai-rieng">${d.laMoi ? `Đề sẽ được lưu với thông tin đang có (mở ${gio(d.moLuc)}, đóng ${gio(d.dongLuc)}, ${d.thoiGianPhut} phút; sửa ở tab Thông tin & lớp) rồi mở trình soạn.` : daSua ? "Đề có thay đổi chưa lưu: bấm tạo bài thì tự lưu đề trước." : ""}</span></div>
      </div>
      <div class="tim-ngan-hang"><div class="dau-khoi"><b>Thêm bài từ ngân hàng bài</b>
          <small>Duyệt theo nhóm → chương, hoặc gõ để tìm.</small></div>
        <input class="o-nhap" id="tim-nh" type="search" placeholder="Tìm theo tên, mã bài, mã gốc, chương… (gõ không dấu cũng được)" autocomplete="off" value="${escapeHtml(timNh)}">
        <div class="kq-ngan-hang" id="kq-nh"><p class="trong">Đang tải ngân hàng bài…</p></div></div>
    </div>`}`;
  $("noi-tab").querySelectorAll("[data-diem]").forEach(el => el.addEventListener("input", () => { d.bai[+el.dataset.diem].diem = Number(el.value); datSua(); }));
  $("noi-tab").querySelectorAll("[data-len]").forEach(n => n.onclick = () => { const i = +n.dataset.len; [d.bai[i - 1], d.bai[i]] = [d.bai[i], d.bai[i - 1]]; datSua(); veLaiBai(); });
  $("noi-tab").querySelectorAll("[data-xuong]").forEach(n => n.onclick = () => { const i = +n.dataset.xuong; [d.bai[i + 1], d.bai[i]] = [d.bai[i], d.bai[i + 1]]; datSua(); veLaiBai(); });
  $("noi-tab").querySelectorAll("[data-bo]").forEach(n => n.onclick = () => { d.bai.splice(+n.dataset.bo, 1); datSua(); veLaiBai(); });
  $("noi-tab").querySelectorAll("[data-soan]").forEach(n => n.onclick = e => { e.preventDefault(); moTrinhSoan(n.dataset.soan); });
  $("ten-de-nhanh")?.addEventListener("input", e => { d.ten = e.target.value; datSua(); });
  $("nut-bai-rieng")?.addEventListener("click", () => moTrinhSoan(null));
  if ($("tim-nh")) { $("tim-nh").oninput = () => { timNh = $("tim-nh").value; veNganHang(); }; return veNganHang(); }
}

// Vị trí trên màn hình của dòng bài trong khung ngân hàng (null nếu không thấy).
const viTriDongNh = id => id == null ? null
  : document.querySelector(`#kq-nh .dong-nh[data-id="${CSS.escape(id)}"]`)?.getBoundingClientRect().top ?? null;

/**
 * Vẽ lại tab Bài (số bài, tổng điểm trên tab cũng đổi) mà giữ chỗ đang cuộn của trang và của khung ngân hàng.
 * neo: mã bài vừa bấm trong khung ngân hàng: bảng bài của đề phía trên cao thêm một dòng thì cuộn bù để dòng đó đứng đúng chỗ cũ
 * dưới con trỏ (bấm "＋ Thêm" liên tiếp không trúng nhầm dòng bên cạnh).
 */
async function veLaiBai(neo = null) {
  const cuon = $("noi-tab")?.scrollTop ?? 0;
  const truoc = viTriDongNh(neo);
  cuonNh = $("kq-nh")?.scrollTop ?? 0;   // veNganHang cuộn khung ngân hàng lại
  await veKhung();                        // chờ cả khung ngân hàng vẽ xong rồi mới đặt chỗ cuộn (không bị kẹp vì nội dung còn ngắn)
  const noi = $("noi-tab");
  if (!noi) return;
  noi.scrollTop = cuon;
  const sau = viTriDongNh(neo);
  if (truoc == null || sau == null || Math.abs(sau - truoc) < 1) return;
  noi.scrollTop += sau - truoc;
  const conLech = (viTriDongNh(neo) ?? truoc) - truoc;   // #noi-tab không cuộn được (trang tự cuộn): cuộn cửa sổ
  if (Math.abs(conLech) >= 1) scrollBy(0, conLech);
}

/**
 * Mở trang Soạn bài cho bài riêng của đề (baiId null: bài mới). Đề chưa lưu hoặc có thay đổi chưa lưu thì lưu trước
 * (cần tên đề: nhắc ngay ở khối tạo bài), lưu không được thì báo lỗi và ở lại.
 */
let dangMoSoan = false;   // đang tự lưu đề / chuyển sang trình soạn: bấm lại (bấm đúp, mạng chậm) không lưu thêm lần nữa
async function moTrinhSoan(baiId) {
  if (dangMoSoan) return;
  const tt = $("tt-bai-rieng");
  if (dang.laMoi && !dang.ten?.trim()) {
    if (tt) { tt.textContent = "Nhập tên đề trước đã."; tt.className = "loi-chu"; }
    $("ten-de-nhanh")?.focus();
    return;
  }
  dangMoSoan = true;
  if ($("nut-bai-rieng")) $("nut-bai-rieng").disabled = true;
  if (dang.laMoi || daSua) {
    if (tt) { tt.textContent = "Đang lưu đề…"; tt.className = "trong"; }
    const loi = await luu();
    if (loi.length) {
      dangMoSoan = false;
      if ($("nut-bai-rieng")) $("nut-bai-rieng").disabled = false;
      const t2 = $("tt-bai-rieng");
      if (t2) { t2.textContent = "Chưa lưu được đề: " + loi.join(" "); t2.className = "loi-chu"; }
      return;
    }
    if ($("nut-bai-rieng")) $("nut-bai-rieng").disabled = true;   // khung vừa vẽ lại sau khi lưu
  }
  location.href = linkSoan(dang.id, baiId ?? "moi:" + dang.id);
}

// Ngân hàng bài: chương (kèm bài, số test) từ /api/soan-bai/cay; bài phẳng để tìm và thêm.
async function taiNganHang() {
  if (!nganHang) {
    const cay = (await layJson("/api/soan-bai/cay")).chuong;
    const nhom = [];
    for (const c of cay) {
      const cuoi = nhom[nhom.length - 1];
      cuoi && cuoi.ten === c.nhom ? cuoi.chuong.push(c) : nhom.push({ ten: c.nhom, chuong: [c] });
    }
    nganHang = { nhom, bai: cay.flatMap(c => c.bai.map(b => ({ ...b, chuong: c.tenNgan, chuongId: c.id, nhom: c.nhom }))) };
  }
  return nganHang;
}

async function veNganHang() {
  let nh;
  try { nh = await taiNganHang(); }
  catch (e) { if ($("kq-nh")) $("kq-nh").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  const el = $("kq-nh");          // có thể đã vẽ lại trong lúc chờ tải
  if (!el || tab !== "bai") return;
  const q = boDau(timNh.trim());
  const khop = b => !q || boDau(b.tieuDe).includes(q) || b.id.includes(q) || boDau(b.maGoc).includes(q);
  const co = new Set(dang.bai.map(b => b.baiId));
  const dong = b => `<div class="dong-nh" data-id="${escapeHtml(b.id)}"><span class="so">${b.soHienThi || b.thuTu}.</span>
      <span class="ten">${escapeHtml(b.tieuDe)} <small>${escapeHtml(b.id)}${b.maGoc ? " · " + escapeHtml(b.maGoc) : ""}${b.soVidu == null ? "" : ` · ${b.soVidu} + ${b.soTestAn ?? 0} test ẩn`}</small></span>
      ${co.has(b.id) ? `<small class="da-co">đã có trong đề</small>` : `<button class="nut phu nho" data-them="${escapeHtml(b.id)}">＋ Thêm</button>`}</div>`;
  let soKhop = 0;
  const html = nh.nhom.map(n => {
    // Gõ tìm: chương hoặc nhóm khớp tên thì hiện cả chương; còn lại chỉ bài khớp.
    const chuong = n.chuong.map(c => ({ c, bai: !q || boDau(`${n.ten} ${c.tenNgan}`).includes(q) ? c.bai : c.bai.filter(khop) }))
      .filter(x => x.bai.length || !q);
    if (!chuong.length) return "";
    const tong = chuong.reduce((s, x) => s + x.bai.length, 0);
    soKhop += tong;
    const kn = "n:" + n.ten;
    return `<details class="nhom-sb" data-mo="${escapeHtml(kn)}" ${q || moNh.has(kn) ? "open" : ""}>
      <summary>${icon("book-open", 16)}<b>${escapeHtml(n.ten)}</b><small>${chuong.length} chương · ${tong} bài</small></summary>` +
      chuong.map(({ c, bai }) => {
        const kc = "c:" + c.id, daChon = bai.filter(b => co.has(b.id)).length;
        return `<details class="chuong-sb" data-mo="${escapeHtml(kc)}" ${q || moNh.has(kc) ? "open" : ""}>
          <summary>${icon("folder", 15)}<span>${escapeHtml(c.tenNgan)}</span><small>${daChon ? `${daChon} trong đề · ` : ""}${bai.length} bài</small></summary>
          ${bai.map(dong).join("") || `<p class="trong">Chương chưa có bài.</p>`}</details>`;
      }).join("") + `</details>`;
  }).join("");
  el.innerHTML = html ? (q ? `<p class="trong">${soKhop} bài khớp.</p>` : "") + html
    : `<p class="trong">${nh.bai.length ? "Không có bài nào khớp." : "Ngân hàng chưa có bài nào."}</p>`;
  if (cuonNh) { el.scrollTop = cuonNh; cuonNh = 0; }
  // Nhớ nhóm/chương đang mở để vẽ lại (sau khi thêm bài) không bị gập hết.
  if (!q) el.querySelectorAll("details[data-mo]").forEach(x => x.addEventListener("toggle", () => {
    x.open ? moNh.add(x.dataset.mo) : moNh.delete(x.dataset.mo);
  }));
  el.querySelectorAll("[data-them]").forEach(n => n.onclick = () => {
    const b = nh.bai.find(x => x.id === n.dataset.them);
    if (!b || dang.bai.some(x => x.baiId === b.id)) return;
    dang.bai.push({ baiId: b.id, diem: DIEM_MAC_DINH, rieng: false, tieuDe: b.tieuDe, chuong: b.chuong, maGoc: b.maGoc,
      soVidu: b.soVidu, soTestAn: b.soTestAn, conBai: true });
    baiVuaThem = b.id;
    datSua();
    veLaiBai(b.id).then(() => { if (timNh) $("tim-nh")?.focus({ preventScroll: true }); });   // đang tìm: gõ tiếp để thêm bài khác
  });
}

// ---------- Tab Kết quả ----------
async function veKetQua() {
  $("noi-tab").innerHTML = `<p class="trong">Đang tải kết quả…</p>`;
  try { ketQua = await layJson(`/api/quan-ly-de-thi/${encodeURIComponent(dang.id)}/ket-qua`); }
  catch (e) { $("noi-tab").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  if (tab !== "ket-qua") return;
  const k = ketQua;
  const daLam = k.hocSinh.filter(h => h.trangThai !== "chua-lam");
  const tb = daLam.length ? daLam.reduce((s, h) => s + h.tongDiem, 0) / daLam.length : null;
  const o = (h, b) => {
    const x = h.diem[b.id];
    if (x == null) return `<td class="so chua-nop">${h.soLanNop[b.id] ? "0" : "–"}</td>`;
    return `<td class="so ${x >= b.diem ? "diem-du" : "diem-thieu"}" title="${h.soLanNop[b.id]} lần nộp">${so(x)}</td>`;
  };
  $("noi-tab").innerHTML = `
    <div class="hang-dau"><span class="trong">${daLam.length}/${k.hocSinh.length} em đã làm${tb == null ? "" : ` · điểm trung bình ${so(tb)}/${so(k.tongDiemToiDa)}`}
      · cập nhật ${new Date(k.bayGio).toLocaleTimeString("vi-VN")}</span>
      <button class="nut phu nho" id="tai-lai-kq">↻ Tải lại</button>
      <button class="nut phu nho" id="tai-csv" title="Tải bảng điểm về máy (mở bằng Excel)">⬇ CSV</button></div>
    <div class="cuon-ngang"><table class="bang-de"><thead><tr><th>Học sinh</th><th>Lớp</th><th>Trạng thái</th><th>Bắt đầu</th><th class="so">Thời gian làm</th>
      ${k.bai.map((b, i) => `<th class="so" title="${escapeHtml(b.tieuDe)}">B${i + 1}<br><small>/${so(b.diem)}</small></th>`).join("")}
      <th class="so">Tổng<br><small>/${so(k.tongDiemToiDa)}</small></th></tr></thead><tbody>
    ${k.hocSinh.map((h, i) => `<tr class="${h.userId ? "dong-hs" : ""} ${h.userId && h.userId === hsChon ? "chon" : ""}" data-hs="${i}">
      <td>${escapeHtml(h.hoTen)}</td><td><small>${escapeHtml(h.lop)}</small></td>
      <td><span class="tt-hs ${h.trangThai}">${TEN_TT_HS[h.trangThai]}</span></td>
      <td>${h.batDauLuc ? gio(h.batDauLuc) : "–"}</td><td class="so">${tuyThoiGian(h.thoiGianLamGiay)}</td>
      ${k.bai.map(b => o(h, b)).join("")}<td class="so"><b>${h.trangThai === "chua-lam" ? "–" : so(h.tongDiem)}</b></td></tr>`).join("")
      || `<tr><td colspan="${6 + k.bai.length}" class="trong">Chưa giao cho lớp nào bạn phụ trách.</td></tr>`}
    </tbody></table></div>
    <p class="trong">${k.bai.map((b, i) => `B${i + 1}: ${escapeHtml(b.tieuDe)}`).join(" · ")}</p>
    <div id="chi-tiet-hs"></div>`;
  $("tai-lai-kq").onclick = veKetQua;
  $("tai-csv").onclick = taiCsv;
  $("noi-tab").querySelectorAll("tr.dong-hs").forEach(r => r.onclick = () => xemHocSinh(k.hocSinh[+r.dataset.hs]));
  if (hsChon) { const h = k.hocSinh.find(x => x.userId === hsChon); if (h) xemHocSinh(h); }
}

async function xemHocSinh(h) {
  hsChon = h.userId;
  $("noi-tab").querySelectorAll("tr.dong-hs").forEach(r => r.classList.toggle("chon", ketQua.hocSinh[+r.dataset.hs].userId === hsChon));
  const el = $("chi-tiet-hs");
  el.innerHTML = `<p class="trong">Đang tải bài nộp của ${escapeHtml(h.hoTen)}…</p>`;
  try {
    const ds = await layJson(`/api/quan-ly-de-thi/${encodeURIComponent(dang.id)}/ket-qua/${h.userId}`);
    const ten = id => ketQua.bai.find(b => b.id === id)?.tieuDe ?? id;
    el.innerHTML = `<h3 class="dau-muc">Bài nộp của ${escapeHtml(h.hoTen)} <small>${ds.length} lần, mới nhất trước</small></h3>` +
      (ds.map(n => `<details class="lan-nop"><summary><b>${escapeHtml(ten(n.baiId))}</b> · ${escapeHtml(n.loai)} ${n.soDung}/${n.tong} test
        · ${escapeHtml(n.ngonNgu)} · ${gio(n.luc)}</summary><pre class="o-xem">${escapeHtml(n.code)}</pre></details>`).join("")
        || `<p class="trong">Em chưa nộp bài nào.</p>`);
  } catch (e) { el.innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; }
}

function taiCsv() {
  const k = ketQua, o = x => `"${String(x ?? "").replace(/"/g, '""')}"`;
  const dong = [["Học sinh", "Lớp", "Trạng thái", "Bắt đầu", "Thời gian làm (phút)", ...k.bai.map((b, i) => `B${i + 1} ${b.tieuDe} (/${b.diem})`), `Tổng (/${k.tongDiemToiDa})`]]
    .concat(k.hocSinh.map(h => [h.hoTen, h.lop, TEN_TT_HS[h.trangThai], h.batDauLuc ? gio(h.batDauLuc) : "",
      h.thoiGianLamGiay == null ? "" : (h.thoiGianLamGiay / 60).toFixed(1), ...k.bai.map(b => h.diem[b.id] ?? ""), h.trangThai === "chua-lam" ? "" : h.tongDiem]));
  const blob = new Blob(["﻿" + dong.map(r => r.map(o).join(",")).join("\r\n")], { type: "text/csv;charset=utf-8" });
  const a = Object.assign(document.createElement("a"), { href: URL.createObjectURL(blob), download: `ket-qua-${boDau(k.ten).replace(/[^a-z0-9]+/g, "-")}.csv` });
  a.click();
  setTimeout(() => URL.revokeObjectURL(a.href), 1000);
}

// ---------- Lưu, xoá ----------
function kiemTraTruoc() {
  const d = dang, loi = [];
  if (!d.ten?.trim()) loi.push("Đề cần có tên.");
  if (!(d.thoiGianPhut >= 1 && d.thoiGianPhut <= 1440)) loi.push("Thời gian làm bài từ 1 đến 1440 phút.");
  if (!d.moLuc || !d.dongLuc) loi.push("Chọn giờ mở và giờ đóng đề.");
  else if (new Date(d.dongLuc) <= new Date(d.moLuc)) loi.push("Giờ đóng đề phải sau giờ mở.");
  d.bai.forEach((b, i) => { if (!(b.diem > 0)) loi.push(`Bài ${i + 1}: điểm phải lớn hơn 0.`); });
  return loi;
}
function hienLoi(loi) {
  const el = $("loi-de");
  el.hidden = !loi.length;
  el.innerHTML = loi.length ? `<b>Chưa lưu được:</b><ul>${loi.map(l => `<li>${escapeHtml(l)}</li>`).join("")}</ul>` : "";
}
/**
 * Lưu đề (tạo mới hoặc sửa). Trả về danh sách lỗi: rỗng = đã lưu. Đang có một lần lưu chạy dở (bấm "Tạo đề" rồi bấm ngay
 * "＋ Tạo bài mới", hoặc bấm đúp) thì dùng chung kết quả lần đó, không gửi thêm (tránh tạo hai đề trùng).
 */
let dangLuu = null;
function luu() {
  return dangLuu ??= luuThat().finally(() => { dangLuu = null; });
}
async function luuThat() {
  const d = dang;
  if (!d.duocSua) return luuLop();
  const loi = kiemTraTruoc();
  hienLoi(loi);
  if (loi.length) return loi;
  if (!d.laMoi && d.congKhaiGoc && !d.congKhai && !await xacNhan("Chuyển đề về riêng?\n\nThầy cô khác sẽ không thấy đề trong ngân hàng đề và không giao thêm lớp được nữa. "
    + "Các lớp họ đã giao vẫn giữ nguyên (học sinh đang làm không bị mất bài).")) return ["Chưa lưu: bạn đã huỷ chuyển đề về riêng."];
  const yc = { ten: d.ten, moTa: d.moTa, bai: d.bai.map(b => ({ baiId: b.baiId, diem: b.diem })), thoiGianPhut: d.thoiGianPhut,
    moLuc: d.moLuc, dongLuc: d.dongLuc, lopIds: [...d.lopIds], phienBan: d.phienBan, phienBanLop: d.phienBanLop, congKhai: d.congKhai };
  return guiLuu(d.laMoi ? "/api/quan-ly-de-thi" : `/api/quan-ly-de-thi/${encodeURIComponent(d.id)}`, d.laMoi ? "POST" : "PUT", yc);
}
/** Thầy cô không phải chủ đề: chỉ gửi các lớp mình phụ trách muốn giao (máy chủ giữ nguyên nội dung đề và lớp người khác). */
async function luuLop() {
  const d = dang;
  try { lopCuaToi ??= await layJson("/api/thay-co/lop"); }
  catch (e) { hienLoi([e.message]); return [e.message]; }
  const cuaToi = new Set(lopCuaToi.map(l => l.id));
  hienLoi([]);
  return guiLuu(`/api/quan-ly-de-thi/${encodeURIComponent(d.id)}/lop`, "PUT",
    { lopIds: [...d.lopIds].filter(id => cuaToi.has(id)) });
}
async function guiLuu(url, method, yc) {
  $("nut-luu").disabled = true;
  try {
    const moi = await layJson(url, { method, headers: { "Content-Type": "application/json" }, body: JSON.stringify(yc) });
    daSua = false;
    moDe(moi);
    history.replaceState(null, "", "#" + encodeURIComponent(moi.id));
    $("trang-thai-luu").textContent = "Đã lưu";
    $("trang-thai-luu").className = "tt-luu xong";
    taiDs();
    return [];
  } catch (e) {
    const loiMay = e.message.split("\n");
    hienLoi(loiMay);
    $("nut-luu").disabled = false;
    return loiMay;
  }
}
async function xoa() {
  if (!(await xacNhan(`Xoá đề "${dang.ten}"? Học sinh không thấy đề nữa (bản đề và bài làm của học sinh vẫn được cất lại trên máy chủ).`))) return;
  try {
    await layJson(`/api/quan-ly-de-thi/${encodeURIComponent(dang.id)}`, { method: "DELETE" });
    daSua = false; dang = null;
    history.replaceState(null, "", location.pathname);
    $("khung-de").innerHTML = `<div class="noi-dung"><p class="trong-giua">Đã xoá đề.</p></div>`;
    taiDs();
  } catch (e) { thongBao(e.message); }
}

await taiDs();
theoHash();
