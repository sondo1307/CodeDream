import { escapeHtml, markdown, layJson, hienTrangThai, hienNguoiDung, layToi, thoiGian, TEN_TRANG_THAI } from "./app.js";
import { taoTrinhSoan } from "./trinh-soan.js";
import { datCauTrucSql } from "./goi-y-sql.js";
import { docDauVaoSql, khopBang, bangHtml, csdlHtml } from "./sql-xem.js";
import { banPhaoHoa } from "./phao-hoa.js";

const $ = id => document.getElementById(id);
const luu = {
  doc: k => { try { return localStorage.getItem(k); } catch { return null; } },
  ghi: (k, v) => { try { localStorage.setItem(k, v); } catch { } },
};

const baiId = new URLSearchParams(location.search).get("id");
hienTrangThai($("trang-thai"));
hienNguoiDung($("nguoi-dung"));

const [bai, dsBai, dsNgonNgu, dsChuong, tienDo] = await Promise.all([
  layJson(`/api/bai-hoc/${encodeURIComponent(baiId)}`),
  layJson("/api/bai-hoc"),
  layJson("/api/ngon-ngu"),
  layJson("/api/chuong"),
  layJson("/api/tien-do").catch(() => ({})),
]).catch(e => {
  // Không mở được bài (vd. 403: chương chưa mở cho khoá học của em): báo lý do thay cho trang trống, dừng tại đây.
  $("ba-cot").innerHTML = `<section class="bang"><div class="de-bai"><p>${escapeHtml(e.message)}</p><p><a href="/">← Về danh sách bài</a></p></div></section>`;
  return new Promise(() => { });
});
document.title = `${bai.tieuDe} · ${window.THUONG_HIEU?.ten ?? "CodeDream"}`;

// ---------- Chọn bài (bài đã hoàn thành có ✅, làm sai có ❌) ----------
// Menu chọn của hệ điều hành không cho tô màu chữ trong <option>, nên dùng emoji có sẵn màu xanh/đỏ.
const dauTT = id => ({ dung: "✅ ", sai: "❌ " })[tienDo[id]?.trangThai] ?? "";
const tenChon = b => `${dauTT(b.id)}${(b.soHienThi || b.thuTu) ? (b.soHienThi || b.thuTu) + ". " : ""}${b.tieuDe}`;
const tuyChon = b => `<option value="${escapeHtml(b.id)}" ${b.id === bai.id ? "selected" : ""}>${escapeHtml(tenChon(b))}</option>`;
$("chon-bai").innerHTML = dsBai.filter(b => !b.chuong).map(tuyChon).join("") +
  dsChuong.map(c => `<optgroup label="${escapeHtml(c.ten)}">${dsBai.filter(b => b.chuong === c.id).map(tuyChon).join("")}</optgroup>`).join("");
$("chon-bai").onchange = e => { location.href = `bai.html?id=${encodeURIComponent(e.target.value)}`; };
// Nút bài trước / bài sau: theo đúng thứ tự trong ô chọn bài (từng chương, theo số thứ tự).
{
  const thuTu = [...$("chon-bai").options].map(o => o.value), i = thuTu.indexOf(bai.id);
  const gan = (nut, id) => {
    const b = id && dsBai.find(x => x.id === id);
    nut.disabled = !b;
    if (b) { nut.title = `${nut.id === "bai-truoc" ? "Bài trước" : "Bài sau"}: ${tenChon(b)}`; nut.onclick = () => { location.href = `bai.html?id=${encodeURIComponent(id)}`; }; }
  };
  gan($("bai-truoc"), thuTu[i - 1]);
  gan($("bai-sau"), thuTu[i + 1]);
}

// ---------- Đề bài ----------
// Bài SQL: chương chỉ có code mẫu SQL. Ví dụ hiện CSDL dùng để chạy và bảng kết quả mong đợi thay cho đầu vào/đầu ra chữ.
const laBaiSql = !!bai.codeMau.sql;
const viDu = bai.soTestAn > 0 ? bai.tests : bai.tests.slice(0, 2);
$("de-bai").innerHTML = `<h1>${(bai.soHienThi || bai.thuTu) ? (bai.soHienThi || bai.thuTu) + ". " : ""}${escapeHtml(bai.tieuDe)}<span id="dau-tich" class="dau-tich" title="Đã hoàn thành" hidden>✓</span>` +
  `<button class="nut-sao" id="nut-danh-dau" type="button" aria-pressed="false" title="Đánh dấu bài này">☆</button></h1>` +
  (bai.maGoc ? `<p class="phu">Mã bài ${escapeHtml(bai.maGoc)}${bai.doKho ? ` · <span class="sao">${"★".repeat(bai.doKho)}</span>` : ""}` +
    `${bai.soTestAn ? ` · nộp bài chấm thêm ${bai.soTestAn} test ẩn${laBaiSql ? " (CSDL khác, cùng cấu trúc)" : ""}` : ""}${bai.coKiemTra ? " · nhiều đáp án đúng" : ""}</p>` : "") +
  markdown(bai.deBai) +
  (laBaiSql ? `<div id="csdl-de"></div>` + viDu.map((t, i) => {
    const v = docDauVaoSql(t.dauVao);
    return `<div class="vi-du"><div><b>Ví dụ ${i + 1}</b> · chạy trên CSDL <code>${escapeHtml(v.csdl)}</code></div>
      ${v.kiemTra ? `<div class="phu">Chạy xong lệnh của em, máy chấm xem kết quả bằng câu:</div><pre>${escapeHtml(v.kiemTra)}</pre>` : ""}
      <div><b>Kết quả mong đợi</b>${bai.soSanh === "bang" ? ` <span class="phu">(thứ tự các dòng không quan trọng)</span>` : ""}</div>${bangHtml(t.mongDoi)}</div>`;
  }).join("") :
  viDu.map((t, i) => `
    <div class="vi-du"><div><b>Ví dụ ${i + 1}</b></div>
      <div><b>Đầu vào:</b><pre>${escapeHtml(t.dauVao)}</pre></div>
      <div><b>Đầu ra:</b><pre>${escapeHtml(t.mongDoi)}</pre></div></div>`).join(""));

async function veCsdl() {
  const ten = [...new Set(bai.tests.map(t => docDauVaoSql(t.dauVao).csdl).filter(Boolean))];
  const ds = [];
  for (const c of ten) { try { ds.push(await layJson(`/api/sql/csdl/${encodeURIComponent(c)}`)); } catch (e) { ds.push({ ten: c, loi: e.message }); } }
  datCauTrucSql(ds.flatMap(d => d.bang ?? []));
  $("csdl-de").innerHTML = ds.map(csdlHtml).join("");
}
if (laBaiSql) veCsdl();
// Tab "Kiến thức": tóm tắt kiến thức của chương (nếu chương có).
{
  const ch = dsChuong.find(c => c.id === bai.chuong);
  if (ch?.gioiThieu) { $("tab-kien-thuc").hidden = false; $("kien-thuc").innerHTML = `<h1>📘 ${escapeHtml(ch.ten)}</h1>` + markdown(ch.gioiThieu); }
}

// ---------- Tab ----------
function ganTab(nhom) {
  const thanh = document.querySelector(`.the-tab[data-nhom="${nhom}"]`);
  const bang = thanh.parentElement;
  const chon = ten => {
    thanh.querySelectorAll("button.tab").forEach(b => b.classList.toggle("chon", b.dataset.tab === ten));
    bang.querySelectorAll(":scope > .noi-dung").forEach(n => n.hidden = n.dataset.noi !== ten);
  };
  thanh.querySelectorAll("button.tab").forEach(b => b.onclick = () => chon(b.dataset.tab));
  return chon;
}
const chonTabTrai = ganTab("trai");
const chonTabConsole = ganTab("console");
const chonTabChat = ganTab("chat");

// ---------- Ngôn ngữ + trình soạn code ----------
const theoId = Object.fromEntries(dsNgonNgu.map(n => [n.id, n]));
let ngonNgu = luu.doc("ngon-ngu") ?? "python";
if (!theoId[ngonNgu]?.coSan || !bai.codeMau[ngonNgu]) ngonNgu = bai.codeMau.python ? "python" : Object.keys(bai.codeMau)[0] ?? "python";

$("chon-ngon-ngu").innerHTML = dsNgonNgu
  .filter(n => bai.codeMau[n.id])
  .map(n => `<option value="${n.id}" ${n.coSan ? "" : "disabled"} ${n.id === ngonNgu ? "selected" : ""}>${escapeHtml(n.ten)}${n.coSan ? "" : " — " + escapeHtml(n.lyDo ?? "chưa có")}</option>`)
  .join("");

const khoaCode = () => `code:${bai.id}:${ngonNgu}`;
const codeBanDau = () => bai.codeMau[ngonNgu] ?? "";

// Trình soạn Monaco (lõi của VS Code): màu giống VS Code, gợi ý hàm có sẵn. Không tải được thì là ô nhập thường.
const editor = await taoTrinhSoan($("vung-code"), { value: luu.doc(khoaCode()) ?? codeBanDau(), ngonNgu });
editor.on("change", () => luu.ghi(khoaCode(), editor.getValue()));

$("chon-ngon-ngu").onchange = e => {
  ngonNgu = e.target.value;
  luu.ghi("ngon-ngu", ngonNgu);
  editor.setOption("mode", ngonNgu);
  editor.setValue(luu.doc(khoaCode()) ?? codeBanDau());
  ketQuaCham = "chưa chạy"; thongBaoLoi = null; testsCham = []; ketQuaMoiNhat = "chưa chạy"; loiMoiNhat = null;
  capNhatNutHoi();
};
// ---------- Lưu code vào tài khoản + đánh dấu bài ----------
let banLuu = [];
const tenNgonNgu = id => theoId[id]?.ten ?? id;
function veBanLuu() {
  $("dem-ban-luu").hidden = !banLuu.length;
  $("dem-ban-luu").textContent = banLuu.length;
  $("ds-ban-luu").innerHTML = banLuu.length
    ? `<table class="ds-nop"><thead><tr><th>Bản lưu</th><th>Ngôn ngữ</th><th>Lúc</th><th></th></tr></thead><tbody>${banLuu.map(b => {
        const dau = String(b.code).split("\n").find(d => d.trim())?.trim() ?? "";
        return `<tr><td>${escapeHtml(b.ten || `${String(b.code).split("\n").length} dòng`)}<div class="phu ma-dong">${escapeHtml(dau.slice(0, 50))}</div></td>
          <td>${escapeHtml(tenNgonNgu(b.ngonNgu))}</td><td title="${new Date(b.luc).toLocaleString("vi-VN")}">${thoiGian(b.luc)}</td>
          <td class="phai-o"><button class="nut phu nho" data-mo-ban="${b.id}">Mở</button> <button class="nut phu nho" data-xoa-ban="${b.id}" title="Xoá bản lưu">✕</button></td></tr>`;
      }).join("")}</tbody></table>`
    : `<p class="trong">Chưa có bản lưu nào.</p>`;
}
function veDanhDau(co) {
  const n = $("nut-danh-dau");
  n.textContent = co ? "★" : "☆";
  n.classList.toggle("bat", co);
  n.setAttribute("aria-pressed", String(co));
  n.title = co ? "Bỏ đánh dấu bài này" : "Đánh dấu bài này để tìm lại nhanh";
}
async function taiBanLuu() {
  try { const r = await layJson(`/api/ban-luu/${encodeURIComponent(bai.id)}`); banLuu = r.ban ?? []; veDanhDau(!!r.danhDau); }
  catch { banLuu = []; }
  veBanLuu();
}
function baoNhanh(chu) {
  const o = $("trang-thai-chay");
  o.textContent = chu;
  clearTimeout(baoNhanh.hen);
  baoNhanh.hen = setTimeout(() => { if (o.textContent === chu) o.textContent = ""; }, 3000);
}
async function luuCode() {
  const code = editor.getValue();
  if (banLuu[0] && banLuu[0].code === code && banLuu[0].ngonNgu === ngonNgu) { baoNhanh("Bản này đã lưu rồi."); return; }
  $("nut-luu").disabled = true;
  try {
    const b = await layJson(`/api/ban-luu/${encodeURIComponent(bai.id)}`, {
      method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ ngonNgu, code }),
    });
    banLuu = [b, ...banLuu].slice(0, 20);
    veBanLuu();
    baoNhanh("💾 Đã lưu code vào tài khoản.");
  } catch (e) { baoNhanh(e.message); }
  finally { $("nut-luu").disabled = false; }
}
$("nut-luu").onclick = luuCode;
addEventListener("keydown", e => {
  if ((e.ctrlKey || e.metaKey) && !e.altKey && e.key.toLowerCase() === "s") { e.preventDefault(); luuCode(); }
}, true);
$("ds-ban-luu").onclick = async e => {
  const mo = e.target.closest("[data-mo-ban]")?.dataset.moBan, xoa = e.target.closest("[data-xoa-ban]")?.dataset.xoaBan;
  if (mo) {
    const b = banLuu.find(x => x.id === mo);
    if (!b || !confirm("Mở bản lưu này? Code đang viết sẽ bị thay (nên bấm 💾 Lưu trước nếu muốn giữ).")) return;
    if (b.ngonNgu !== ngonNgu && theoId[b.ngonNgu]?.coSan) { $("chon-ngon-ngu").value = b.ngonNgu; $("chon-ngon-ngu").dispatchEvent(new Event("change")); }
    editor.setValue(b.code);
  } else if (xoa && confirm("Xoá bản lưu này?")) {
    try {
      await fetch(`/api/ban-luu/${encodeURIComponent(bai.id)}/${encodeURIComponent(xoa)}`, { method: "DELETE" });
      banLuu = banLuu.filter(x => x.id !== xoa);
      veBanLuu();
    } catch { baoNhanh("Chưa xoá được, em thử lại nhé."); }
  }
};
$("nut-danh-dau").onclick = async () => {
  const co = $("nut-danh-dau").getAttribute("aria-pressed") !== "true";
  veDanhDau(co);
  try {
    await layJson(`/api/danh-dau/${encodeURIComponent(bai.id)}`, {
      method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ danhDau: co }),
    });
  } catch (e) { veDanhDau(!co); baoNhanh(e.message); }
};
taiBanLuu();

$("nut-lam-lai").onclick = () => {
  if (confirm("Trả về code ban đầu? Code hiện tại sẽ mất.")) { editor.setValue(codeBanDau()); luu.ghi(khoaCode(), codeBanDau()); }
};

// ---------- Ca test trong khung Test ----------
const cacCa = bai.tests.map((t, i) => ({ ten: `Ví dụ ${i + 1}`, dauVao: t.dauVao, mongDoi: t.mongDoi }));
let caChon = 0;
function veChipTest() {
  $("chip-test").innerHTML = cacCa.map((c, i) => `<button class="chip ${i === caChon ? "chon" : ""}" data-i="${i}">${escapeHtml(c.ten)}</button>`).join("") +
    `<button class="chip" id="them-ca" title="Thêm ca test của em">＋</button>`;
  $("chip-test").querySelectorAll("[data-i]").forEach(b => b.onclick = () => { caChon = +b.dataset.i; veChipTest(); });
  $("them-ca").onclick = () => { cacCa.push({ ten: `Của em ${cacCa.length - bai.tests.length + 1}`, dauVao: "", mongDoi: null }); caChon = cacCa.length - 1; veChipTest(); $("o-dau-vao").focus(); };
  const c = cacCa[caChon];
  $("o-dau-vao").value = c.dauVao;
  $("khung-mong-doi").hidden = c.mongDoi === null;
  if (laBaiSql) { $("o-mong-doi").innerHTML = c.mongDoi === null ? "" : bangHtml(c.mongDoi); $("them-ca").style.display = "none"; }
  else $("o-mong-doi").textContent = c.mongDoi ?? "";
}
if (laBaiSql) {
  // Bài SQL: "đầu vào" là CSDL máy chấm dùng, không phải chữ em gõ.
  $("o-dau-vao").readOnly = true;
  $("o-dau-vao").previousElementSibling.textContent = "CSDL dùng để chạy";
  $("o-mong-doi").replaceWith(Object.assign(document.createElement("div"), { id: "o-mong-doi" }));
}
$("o-dau-vao").oninput = e => { cacCa[caChon].dauVao = e.target.value; };
veChipTest();

// ---------- Chạy code ----------
const GIOI_HAN_MS = 3000;
let worker, sanSang;
function taoWorker() {
  worker = new Worker("python-worker.js");
  sanSang = new Promise(res => worker.addEventListener("message", function f(e) {
    if (e.data.loai === "san-sang") { worker.removeEventListener("message", f); res(); }
  }));
}
let demId = 0;
async function chayPython(code, dauVao) {
  if (!worker) taoWorker();
  $("trang-thai-chay").textContent = "Đang tải Python…";
  await sanSang;
  const id = ++demId;
  return new Promise(res => {
    const batDau = performance.now();
    const hetGio = setTimeout(() => {
      worker.terminate(); worker = null; // dừng vòng lặp vô hạn
      res({ dauRa: "", loaiLoi: "TLE", thongBaoLoi: `Chương trình chạy quá ${GIOI_HAN_MS / 1000} giây.`, thoiGianMs: GIOI_HAN_MS });
    }, GIOI_HAN_MS);
    worker.addEventListener("message", function f(e) {
      if (e.data.loai !== "ket-qua" || e.data.id !== id) return;
      clearTimeout(hetGio);
      worker.removeEventListener("message", f);
      res({ ...e.data, thoiGianMs: Math.round(performance.now() - batDau) });
    });
    worker.postMessage({ id, code, dauVao });
  });
}

/** Chạy code với nhiều đầu vào; trả mảng kết quả cùng độ dài. */
async function chayNhieu(code, dsVao) {
  if (theoId[ngonNgu].cheDo === "trinh-duyet") {
    const kq = [];
    for (const v of dsVao) {
      const r = await chayPython(code, v);
      kq.push(r);
      if (r.loaiLoi === "CE") break;
    }
    return kq;
  }
  $("trang-thai-chay").textContent = ngonNgu === "sql" ? "Đang chạy SQL…" : "Đang biên dịch và chạy…";
  return layJson("/api/chay", {
    method: "POST", headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ ngonNgu, code, dauVao: dsVao }),
  });
}

// So như máy chủ (ChamBai.Khop): từng từ; "so-thuc" cho phép lệch ≤ 1e-6.
function khop(ra, mong, soSanh) {
  if (soSanh === "bang" || soSanh === "bang-thu-tu") return khopBang(ra, mong, soSanh === "bang-thu-tu");
  if (soSanh === "dong") {
    const d = s => String(s ?? "").replace(/\r\n/g, "\n").split("\n").map(x => x.trimEnd()).join("\n").replace(/\n+$/, "");
    return d(ra) === d(mong);
  }
  const a = String(ra ?? "").split(/\s+/).filter(Boolean), b = String(mong ?? "").split(/\s+/).filter(Boolean);
  return a.length === b.length && a.every((x, i) => {
    if (x === b[i]) return true;
    if (soSanh !== "so-thuc") return false;
    const u = Number(x), v = Number(b[i]);
    return Number.isFinite(u) && Number.isFinite(v) && x.trim() !== "" && Math.abs(u - v) <= 1e-6 * Math.max(1, Math.abs(v));
  });
}
const chuanHoa = s => String(s ?? "").replace(/\r\n/g, "\n").split("\n").map(d => d.trimEnd()).join("\n").trim();
const TEN_KET_QUA = { AC: "Đúng hết", WA: "Sai đáp án", CE: "Lỗi biên dịch", RE: "Lỗi khi chạy", TLE: "Quá thời gian" };

// Kết quả chấm gần nhất: gửi cho Robo làm ngữ cảnh.
let ketQuaCham = "chưa chạy", thongBaoLoi = null;
// Các test của lần chạy/nộp đó: gửi kèm khi hỏi thầy cô để thầy cô thấy đầu vào, đáp án và đầu ra của em.
// Luôn là lần chạy MỚI NHẤT (kể cả khi đúng hết), khác ketQuaCham vốn giữ lần sai gần nhất cho Robo.
let testsCham = [], ketQuaMoiNhat = "chưa chạy", loiMoiNhat = null;
const ganTestsCham = (ds, th) => {
  ketQuaMoiNhat = th.text; loiMoiNhat = th.loi;
  testsCham = ds.map(c => ({ ten: c.ten ?? "", dauVao: c.dauVao ?? null, mongDoi: c.mongDoi ?? null, dauRa: c.dauRa ?? null,
    loai: c.loai ?? "", thongBaoLoi: c.thongBaoLoi ?? null, an: !!c.an }));
};

function chamKetQua(ca, kq) {
  // CE: một kết quả dùng cho mọi ca.
  return ca.map((c, i) => {
    const r = kq[i] ?? (kq[0]?.loaiLoi === "CE" ? kq[0] : { loaiLoi: "RE", thongBaoLoi: "Không chạy được." });
    // Bài nhiều đáp án đúng: trình duyệt không tự so được, bấm Nộp bài để máy chủ kiểm tra.
    const loai = r.loaiLoi ?? (c.mongDoi === null || bai.coKiemTra ? "OK" : khop(r.dauRa, c.mongDoi, bai.soSanh) ? "AC" : "WA");
    return { ...c, ...r, loai };
  });
}

function tongHop(dsCham) {
  const sai = dsCham.findIndex(c => c.loai !== "AC" && c.loai !== "OK");
  if (sai < 0) return { loai: "AC", text: "AC", loi: null };
  const c = dsCham[sai];
  if (c.loai === "CE") return { loai: "CE", text: "CE", loi: c.thongBaoLoi };
  if (c.loai === "WA") return { loai: "WA", text: `WA test ${sai + 1}: đầu vào ${c.dauVao}, mong đợi "${c.mongDoi}", nhận "${chuanHoa(c.dauRa)}"`, loi: null };
  return { loai: c.loai, text: `${c.loai} test ${sai + 1}: đầu vào ${c.dauVao}`, loi: c.thongBaoLoi };
}

function veKetQua(dsCham, laNop, thMayChu = null) {
  const th = thMayChu ?? tongHop(dsCham);
  const ms = Math.max(0, ...dsCham.map(c => c.thoiGianMs ?? 0));
  let chon = Math.max(0, dsCham.findIndex(c => c.loai !== "AC" && c.loai !== "OK"));
  const ve = () => {
    const c = dsCham[chon];
    const coLoiChung = th.loai === "CE";
    $("ket-qua").innerHTML = `
      <p class="ket-luan ${th.loai === "AC" ? "dat" : "truot"}">${escapeHtml(TEN_KET_QUA[th.loai] ?? th.loai)} (${th.loai})
        <small>${laNop ? `${dsCham.filter(c => c.loai === "AC").length}/${dsCham.length} test đúng · ` : ""}${ms} ms</small></p>
      ${coLoiChung ? `<pre class="o-xem loi">${escapeHtml(th.loi ?? "")}</pre>` : `
      <div class="chip-hang">${dsCham.map((x, i) => `<button class="chip ${i === chon ? "chon" : ""}" data-i="${i}">
        <span class="cham ${x.loai === "AC" ? "dat" : x.loai === "OK" ? "" : "truot"}"></span>${escapeHtml(x.ten)}</button>`).join("")}</div>
      ${c.an && c.dauVao == null ? `<p class="phu">Đây là test ẩn: em không xem được đầu vào và đáp án.</p>` : `
      ${c.an && [c.dauVao, c.dauRa, c.mongDoi].some(x => String(x ?? "").endsWith("...")) ? `<p class="phu">Test lớn nên chỉ hiện phần đầu, giống trang chấm gốc.</p>` : ""}
      ${laBaiSql ? `
      <div class="nhan-o">CSDL</div><pre class="o-xem">${escapeHtml(c.dauVao)}</pre>
      <div class="nhan-o">Kết quả của em</div>${c.loai === "CE" || c.loai === "RE" || c.loai === "TLE" ? `<p class="phu">(không có)</p>` : bangHtml(c.dauRa, c.mongDoi, bai.soSanh === "bang-thu-tu")}
      ${c.mongDoi !== null ? `<div class="nhan-o">Mong đợi${bai.soSanh === "bang" ? ` <span class="phu">(thứ tự dòng không quan trọng)</span>` : ""}</div>${bangHtml(c.mongDoi, c.loai === "WA" ? c.dauRa : null, bai.soSanh === "bang-thu-tu")}` : ""}` : `
      <div class="nhan-o">Đầu vào</div><pre class="o-xem">${escapeHtml(c.dauVao)}</pre>
      <div class="nhan-o">Đầu ra của em</div><pre class="o-xem">${escapeHtml(c.dauRa || "(không in gì)")}</pre>
      ${c.mongDoi !== null ? `<div class="nhan-o">Mong đợi</div><pre class="o-xem">${escapeHtml(c.mongDoi)}</pre>` : ""}`}`}
      ${c.thongBaoLoi ? `<div class="nhan-o">Thông báo lỗi</div><pre class="o-xem loi">${escapeHtml(c.thongBaoLoi)}</pre>` : ""}`}`;
    $("ket-qua").querySelectorAll("[data-i]").forEach(b => b.onclick = () => { chon = +b.dataset.i; ve(); });
  };
  ve();
  chonTabConsole("ket-qua");
  return { th, ms };
}

// Bài có test ẩn: gửi code lên máy chủ chấm. Máy chủ trả từng test kèm đầu vào, đáp án, đầu ra của em (test lớn bị cắt bớt).
async function nopMayChu() {
  $("nut-chay").disabled = $("nut-nop").disabled = true;
  $("trang-thai-chay").textContent = "Đang chấm bài…";
  try {
    const kq = await layJson("/api/nop", {
      method: "POST", headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ baiId: bai.id, ngonNgu, code: editor.getValue() }),
    });
    const dsCham = kq.tests.map(t => ({ ...t, mongDoi: t.mongDoi ?? null }));
    const th = { loai: kq.tomTat.loai, text: kq.tomTat.text, loi: kq.tomTat.loi };
    const { ms } = veKetQua(dsCham, true, th);
    ketQuaCham = th.text; thongBaoLoi = th.loi; ganTestsCham(dsCham, th);
    capNhatNutHoi();
    ghiBaiNop(th.loai);
  } catch (e) {
    $("ket-qua").innerHTML = `<pre class="o-xem loi">${escapeHtml(e.message)}</pre>`;
    chonTabConsole("ket-qua");
  } finally {
    $("trang-thai-chay").textContent = "";
    $("nut-chay").disabled = $("nut-nop").disabled = false;
  }
}

async function chayVaCham(ca, laNop) {
  $("nut-chay").disabled = $("nut-nop").disabled = true;
  try {
    const kq = await chayNhieu(editor.getValue(), ca.map(c => c.dauVao));
    const dsCham = chamKetQua(ca, kq);
    const { th, ms } = veKetQua(dsCham, laNop);
    if (th.loai !== "AC" || laNop) { ketQuaCham = th.text; thongBaoLoi = th.loi; }
    ganTestsCham(dsCham, th);
    capNhatNutHoi();
  } catch (e) {
    $("ket-qua").innerHTML = `<pre class="o-xem loi">${escapeHtml(e.message)}</pre>`;
    chonTabConsole("ket-qua");
  } finally {
    $("trang-thai-chay").textContent = "";
    $("nut-chay").disabled = $("nut-nop").disabled = false;
  }
}

$("nut-chay").onclick = () => chayVaCham(cacCa, false);
// Nộp luôn chấm ở máy chủ (ví dụ + test ẩn) để kết quả được lưu vào tiến độ của em.
$("nut-nop").onclick = () => nopMayChu();
$("nut-chay").disabled = $("nut-nop").disabled = false;

// ---------- Lịch sử nộp (máy chủ lưu theo tài khoản, kèm code) ----------
let dsNop = [];
function veBaiNop() {
  $("chua-nop").hidden = dsNop.length > 0;
  $("ds-nop").innerHTML = dsNop.map(n => `<tr>
    <td style="color:var(${n.loai === "AC" ? "--xanh" : "--do"});font-weight:600">${escapeHtml(TEN_KET_QUA[n.loai] ?? n.loai)}
      <span class="phu">${n.soDung}/${n.tong}</span></td>
    <td>${escapeHtml(theoId[n.ngonNgu]?.ten ?? n.ngonNgu)}</td><td>${n.thoiGianMs} ms</td>
    <td>${new Date(n.luc).toLocaleString("vi-VN", { hour: "2-digit", minute: "2-digit", day: "2-digit", month: "2-digit" })}</td>
    <td><button class="nut phu-nut" data-xem-nop="${escapeHtml(n.id)}" title="Mở lại code của lần nộp này">Xem code</button></td></tr>`).join("");
  const dung = dsNop.some(n => n.loai === "AC");
  // Dấu tích cạnh tên đề và trong danh sách chọn bài ở trên cùng.
  $("dau-tich").hidden = !dung;
  if (dsNop.length) {
    tienDo[bai.id] = { ...tienDo[bai.id], trangThai: dung ? "dung" : "sai" };
    const o = $("chon-bai").querySelector(`option[value="${CSS.escape(bai.id)}"]`);
    if (o) o.textContent = tenChon(bai);
  }
  $("trang-thai-bai").innerHTML = !dsNop.length || dung ? "" :
    `<span class="tt-bai sai">✗ Chưa đúng · ${dsNop.length} lần nộp</span>`;
}
$("ds-nop").onclick = e => {
  const id = e.target.closest("[data-xem-nop]")?.dataset.xemNop;
  const n = dsNop.find(x => x.id === id);
  if (!n || !confirm("Mở lại code của lần nộp này? Code đang viết sẽ bị thay.")) return;
  if (n.ngonNgu !== ngonNgu && theoId[n.ngonNgu]?.coSan) { $("chon-ngon-ngu").value = n.ngonNgu; $("chon-ngon-ngu").dispatchEvent(new Event("change")); }
  editor.setValue(n.code);
};
async function taiBaiNop() {
  try { dsNop = await layJson(`/api/bai-nop/${encodeURIComponent(bai.id)}`); } catch { dsNop = []; }
  veBaiNop();
}
function ghiBaiNop(loai) {
  taiBaiNop();   // máy chủ đã lưu lần nộp này lúc chấm
  if (loai === "AC") { banPhaoHoa(); themTin("robo", markdown("🎉 Giỏi quá! Em làm đúng hết các test rồi.")); baoGameMo(); }
}
// Làm đúng bài mà trong chương có màn Robo phiêu lưu đang mở (em chưa qua) thì Robo rủ em chơi.
async function baoGameMo() {
  if (!window.THUONG_HIEU?.coPhieuLuu || !bai.chuong) return;
  const ds = await layJson("/api/phieu-luu/man").catch(() => []);
  const g = ds.find(m => m.chuong === bai.chuong && m.trangThai === "mo");
  if (g) themTin("robo", `<p>🎮 Màn <b>Robo phiêu lưu · ${escapeHtml(g.ten)}</b> đang mở chờ em! <a href="phieu-luu.html?man=${encodeURIComponent(g.id)}">Chơi ngay →</a></p>`);
}
taiBaiNop();

// ---------- Kéo đổi kích thước cột ----------
const baCot = $("ba-cot"), cotGiua = $("cot-giua");
const kichThuoc = JSON.parse(luu.doc("kich-thuoc") ?? "{}");
const apDung = () => {
  if (kichThuoc.trai) baCot.style.setProperty("--cot-trai", kichThuoc.trai + "px");
  if (kichThuoc.phai) baCot.style.setProperty("--cot-phai", kichThuoc.phai + "px");
  if (kichThuoc.console) cotGiua.style.setProperty("--cao-console", kichThuoc.console + "px");
  editor.refresh();
};
apDung();
document.querySelectorAll(".thanh-keo").forEach(thanh => {
  thanh.addEventListener("pointerdown", e => {
    e.preventDefault();
    thanh.classList.add("dang-keo");
    thanh.setPointerCapture(e.pointerId);
    const loai = thanh.dataset.keo;
    const keo = ev => {
      const r = baCot.getBoundingClientRect(), g = cotGiua.getBoundingClientRect();
      if (loai === "trai") kichThuoc.trai = Math.min(Math.max(ev.clientX - r.left, 240), r.width * 0.5);
      if (loai === "phai") kichThuoc.phai = Math.min(Math.max(r.right - ev.clientX, 260), r.width * 0.45);
      if (loai === "console") kichThuoc.console = Math.min(Math.max(g.bottom - ev.clientY, 120), g.height - 140);
      apDung();
    };
    const tha = () => {
      thanh.classList.remove("dang-keo");
      thanh.removeEventListener("pointermove", keo);
      luu.ghi("kich-thuoc", JSON.stringify(kichThuoc));
    };
    thanh.addEventListener("pointermove", keo);
    thanh.addEventListener("pointerup", tha, { once: true });
  });
});

// ---------- Chat với Robo ----------
const dong = $("dong-tin");
function themTin(loai, html) {
  const d = document.createElement("div");
  d.className = `tin ${loai}`;
  d.innerHTML = html;
  dong.append(d);
  dong.scrollTop = dong.scrollHeight;
  return d;
}
themTin("robo", markdown(laBaiSql ? "Chào em! Em xem **Cơ sở dữ liệu** trong đề, viết câu lệnh MySQL rồi bấm ▶ **Chạy** để so với ví dụ, xong thì **Nộp bài** để chấm thêm trên các CSDL ẩn. Nếu chưa đúng, bấm **Gợi ý** để xem gợi ý của thầy cô, hoặc **Phân tích lỗi sai** để Robo đọc câu lệnh của em nhé." : "Chào em! Em chọn ngôn ngữ, viết code rồi bấm **Nộp bài**. Nếu chưa đúng, bấm **Gợi ý** để xem gợi ý của thầy cô, hoặc **Phân tích lỗi sai** để Robo đọc code của em nhé."));

// Chống bấm liên tục: hai nút chỉ mở sau khi đã chạy code;
// "Gợi ý" phải sửa code hoặc chờ GIAY_CHO giây mới lên bậc tiếp (server cũng kiểm tra lại).
const GIAY_CHO = 20;
let lanGoiYCuoi = 0, codeLucGoiY = null;
// Số lần "Phân tích lỗi sai" còn lại ở bài này: {conLai, tong}; tong = 0 là không giới hạn. Máy chủ lưu và tự chặn.
let luotPhanTich = null;
layJson(`/api/tro-giang/luot-phan-tich?baiId=${encodeURIComponent(bai.id)}`).then(l => { luotPhanTich = l; capNhatNutHoi(); }).catch(() => { });
function capNhatNutHoi() {
  const daChay = ketQuaCham !== "chưa chạy";
  const hetLuot = luotPhanTich?.tong > 0 && luotPhanTich.conLai === 0;
  $("nut-phan-tich").disabled = !daChay || hetLuot;
  $("nut-phan-tich").textContent = luotPhanTich?.tong > 0 ? `Phân tích lỗi sai ${luotPhanTich.conLai}/${luotPhanTich.tong}` : "Phân tích lỗi sai";
  $("nut-phan-tich").title = hetLuot ? "Em đã dùng hết lượt phân tích cho bài này"
    : daChay ? "Robo đọc code của em và chỉ ra chỗ sai" : "Em bấm ▶ Chạy hoặc ☁ Nộp bài trước đã nhé";
  const conLai = Math.ceil(GIAY_CHO - (Date.now() - lanGoiYCuoi) / 1000);
  const daSua = codeLucGoiY === null || editor.getValue() !== codeLucGoiY;
  const cho = !daSua && conLai > 0;
  const daDung = ketQuaCham === "AC";
  $("nut-goi-y").disabled = !daChay || daDung || cho;
  $("nut-goi-y").textContent = cho ? `Gợi ý (${conLai}s)` : "Gợi ý";
  $("nut-goi-y").title = !daChay ? "Em chạy code trước đã nhé" : daDung ? "Bài của em đã đúng hết rồi!"
    : cho ? "Em thử sửa code theo gợi ý trước, hoặc chờ một chút" : "Gợi ý thầy cô soạn sẵn, mỗi lần bấm rõ hơn một chút";
}
setInterval(capNhatNutHoi, 1000);
capNhatNutHoi();

let dangHoi = false;

// Câu chữ cho từng bước máy chủ báo về trong lúc chờ (chưa có nội dung: phải kiểm tra lộ đáp án xong mới hiện).
const TEN_BUOC = {
  "nghi": () => "Robo đang suy nghĩ…",
  "viet": n => `Robo đang viết… ${n} chữ`,
  "kiem-tra": () => "Robo đang đọc lại câu trả lời…",
  "viet-lai": () => "Robo đang viết lại cho dễ hiểu hơn…",
};
const giay = ms => (ms / 1000).toLocaleString("vi-VN", { minimumFractionDigits: 1, maximumFractionDigits: 1 }) + " giây";
const giayNgan = ms => (ms / 1000).toLocaleString("vi-VN", { minimumFractionDigits: 1, maximumFractionDigits: 1 }) + "s";
/** Dòng thời gian ở cuối câu của Robo: tổng, kèm nghĩ / viết / kiểm tra nếu có. */
function dongThoiGian(tg) {
  if (!tg) return "";
  const chiTiet = [];
  if (tg.nghiMs != null) chiTiet.push(`nghĩ ${giayNgan(tg.nghiMs)}`);
  if (tg.vietMs != null) chiTiet.push(`viết ${giayNgan(tg.vietMs)}`);
  if (tg.kiemTraMs != null) chiTiet.push(`kiểm tra ${giayNgan(tg.kiemTraMs)}`);
  return `<span class="thoi-gian" title="Thời gian từ lúc máy chủ nhận câu hỏi tới khi có câu trả lời">⏱ ${giay(tg.tongMs)}${chiTiet.length ? " · " + chiTiet.join(" · ") : ""}</span>`;
}

/** Gửi câu hỏi, đọc từng dòng JSON máy chủ trả về; gọi baoBuoc với mỗi bước, trả về câu trả lời cuối. */
async function hoiTrucTiep(duLieu, signal, baoBuoc) {
  const res = await fetch("/api/tro-giang/hoi-truc-tiep", {
    signal, method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(duLieu),
  });
  if (!res.ok) {
    const body = await res.json().catch(() => ({}));
    throw Object.assign(new Error(body.loi || `Lỗi ${res.status}`), { status: res.status, body });
  }
  const doc = res.body.getReader(), giaiMa = new TextDecoder();
  let dem = "";
  while (true) {
    const { value, done } = await doc.read();
    if (value) dem += giaiMa.decode(value, { stream: true });
    let i;
    while ((i = dem.indexOf("\n")) >= 0) {
      const dong = dem.slice(0, i).trim();
      dem = dem.slice(i + 1);
      if (!dong) continue;
      const m = JSON.parse(dong);
      if (m.loai === "buoc") baoBuoc(m);
      else if (m.loai === "xong") return m.traLoi;
      else if (m.loai === "loi") throw Object.assign(new Error(m.loi), { status: m.ma });
    }
    if (done) throw new Error("Mất kết nối với máy chủ, em bấm hỏi lại nhé.");
  }
}

/** Vẽ một câu của Robo (câu vừa trả lời, hoặc câu đã lưu khi mở lại bài). */
function veTraLoi(tl, phanTich, cauHoi) {
  const nhan = tl.nhaCungCap === "he-thong" ? [] : [phanTich ? "phân tích code" : `gợi ý bậc ${tl.bac}`];
  if (tl.soanSan && tl.nhaCungCap === "soan-san") nhan.push("gợi ý soạn sẵn");
  if (tl.tuBoNho) nhan.push("trả lời đã lưu");
  if (tl.cheDoThu && !tl.soanSan) nhan.push("chế độ thử");
  const tin = themTin(tl.chuyenGiaoVien ? "he-thong" : "robo",
    markdown(tl.noiDung) + (nhan.length ? `<span class="nhan">${nhan.join(" · ")}</span>` : "") + dongThoiGian(tl.thoiGian));
  if (!tl.chuyenGiaoVien) goiYCuaRobo.push(tl.noiDung);
  else {
    const nut = Object.assign(document.createElement("button"), { className: "nut nho", textContent: "Gửi câu này cho thầy cô" });
    nut.onclick = () => moHoiThayCo(cauHoi);
    tin.append(document.createElement("br"), nut);
  }
}

// Mở lại bài: hiện lại các tin với Robo đã lưu trên máy chủ (sau lời chào).
async function taiLichSuChat() {
  let ds;
  try { ds = await layJson(`/api/tro-giang/lich-su?baiId=${encodeURIComponent(bai.id)}`); } catch { return; }
  let cauTruoc = "";
  for (const t of ds) {
    if (t.laHocSinh) { cauTruoc = t.noiDung; themTin("hs", escapeHtml(t.noiDung)); continue; }
    const h = t.hien ?? {};
    veTraLoi({ ...h, noiDung: t.noiDung }, h.phanTich, cauTruoc);
  }
}

async function hoi(cauHoi, goiYThem = false, tuNutNhanh = false, phanTich = false) {
  if (dangHoi) return;
  dangHoi = true;
  themTin("hs", escapeHtml(cauHoi));
  const cho = themTin("robo dang-nghi", "Robo đang suy nghĩ…");
  // Trạng thái chờ: bước máy chủ báo + số giây đã chờ (đếm ở trình duyệt).
  const batDau = Date.now();
  let chuBuoc = TEN_BUOC.nghi();
  const veCho = () => { cho.textContent = `${chuBuoc} ${Math.floor((Date.now() - batDau) / 1000)}s`; };
  veCho();
  const demGiay = setInterval(veCho, 1000);
  // Máy chủ tự dừng sau 40 giây; đây là chốt chặn phía trình duyệt nếu mạng hoặc máy chủ treo.
  const huy = new AbortController();
  const henHuy = setTimeout(() => huy.abort(), 60_000);
  try {
    const tl = await hoiTrucTiep(
      { baiId: bai.id, ngonNgu, code: editor.getValue(), ketQuaCham, thongBaoLoi, cauHoi, goiYThem, tuNutNhanh, phanTich },
      huy.signal,
      b => { chuBuoc = (TEN_BUOC[b.buoc] ?? TEN_BUOC.nghi)(b.soChu); veCho(); });
    cho.remove();
    if (phanTich && tl.tongPhanTich) { luotPhanTich = { conLai: tl.conLaiPhanTich, tong: tl.tongPhanTich }; capNhatNutHoi(); }
    if (goiYThem && tl.nhaCungCap === "soan-san") { lanGoiYCuoi = Date.now(); codeLucGoiY = editor.getValue(); capNhatNutHoi(); }
    veTraLoi(tl, phanTich, cauHoi);
  } catch (e) {
    cho.remove();
    themTin("he-thong", escapeHtml(e.name === "AbortError" ? "Robo trả lời lâu quá, em bấm hỏi lại nhé." : e.message));
  } finally {
    clearInterval(demGiay);
    clearTimeout(henHuy);
    dangHoi = false;
  }
}
$("nut-goi-y").onclick = () => hoi("Cho em xin gợi ý", true, true);
$("nut-phan-tich").onclick = () => hoi("Robo phân tích giúp em lỗi sai trong code này với", false, false, true);
$("nut-thay-co").onclick = () => moHoiThayCo("");
$("form-hoi").onsubmit = e => {
  e.preventDefault();
  const v = $("o-hoi").value.trim();
  if (!v) return;
  $("o-hoi").value = "";
  hoi(v);
};

// ---------- Hỏi thầy cô ----------
// Câu hỏi gửi thầy cô của lớp em (lấy từ QLĐT), kèm code, kết quả chấm và các gợi ý Robo đã đưa.
const goiYCuaRobo = [];
taiLichSuChat();
const vungTc = $("thay-co");
const toi = await layToi();
let cheDoTc = "ds", cauDangXem = null, henGio = null;

function moHoiThayCo(cauGoiY) {
  chonTabChat("thay-co");
  veThayCo({ che: "moi", cauGoiY });
}
document.querySelector('.the-tab[data-nhom="chat"] [data-tab="thay-co"]').addEventListener("click", () => veThayCo({ che: "ds" }));

async function veThayCo({ che = cheDoTc, id = cauDangXem, cauGoiY = "" } = {}) {
  cheDoTc = che; cauDangXem = id;
  clearTimeout(henGio);
  const tiep = encodeURIComponent(location.pathname + location.search);
  if (!toi.dangNhap) {
    vungTc.innerHTML = `<div class="trong-giua">
      <p>Em đăng nhập bằng tài khoản trung tâm cấp để gửi câu hỏi cho thầy cô của lớp mình nhé.</p>
      <a class="nut" href="/dang-nhap.html?tiep=${tiep}">Đăng nhập</a></div>`;
    return;
  }
  if (toi.vaiTro !== "hoc-sinh") {
    vungTc.innerHTML = `<div class="trong-giua"><p>Bạn đang đăng nhập bằng tài khoản thầy cô.</p>
      <a class="nut" href="/thay-co/">Mở trang thầy cô</a></div>`;
    return;
  }
  try {
    if (che === "moi") return veFormMoi(cauGoiY);
    if (che === "xem") return await veCuocTroChuyen(id);
    return await veDanhSach();
  } catch (e) {
    vungTc.innerHTML = `<div class="tin he-thong">${escapeHtml(e.message)}</div>`;
  }
}

async function veDanhSach() {
  const ds = await layJson(`/api/hoi-thay-co?baiId=${encodeURIComponent(bai.id)}`);
  capNhatDem(ds);
  vungTc.innerHTML = `
    <div class="hang-dau"><b>Câu hỏi của em</b><button class="nut nho" id="tc-moi">✍️ Hỏi câu mới</button></div>
    ${ds.length === 0 ? `<p class="trong">Em chưa hỏi thầy cô câu nào về bài này.</p>` : ""}
    <div class="ds-cau">${ds.map(c => `
      <button class="the-cau" data-id="${c.id}">
        <span class="dong1"><span class="tt tt-${c.trangThai}">${TEN_TRANG_THAI[c.trangThai]}</span>
          ${c.chuaDoc ? `<span class="huy-hieu dem">${c.chuaDoc} mới</span>` : ""}<span class="luc">${thoiGian(c.capNhatLuc)}</span></span>
        <span class="dong2">${escapeHtml(c.tinCuoi?.noiDung ?? "")}</span>
      </button>`).join("")}</div>`;
  $("tc-moi").onclick = () => veThayCo({ che: "moi" });
  vungTc.querySelectorAll("[data-id]").forEach(b => b.onclick = () => veThayCo({ che: "xem", id: b.dataset.id }));
  henGio = setTimeout(() => cheDoTc === "ds" && veThayCo(), 20000);
}

function veFormMoi(cauGoiY) {
  const lop = toi.lop ?? [];
  vungTc.innerHTML = `
    <div class="hang-dau thanh-quay-lai"><button class="nut phu nho" id="tc-quay">← Câu hỏi của em</button></div>
    <form id="tc-form" class="form-tc">
      ${lop.length > 1 ? `<label>Gửi cho lớp <select class="chon-ngon-ngu" id="tc-lop">${lop.map(l => `<option value="${l.id}">${escapeHtml(l.ten)}</option>`).join("")}</select></label>`
        : lop.length === 1 ? `<p class="trong">Gửi cho thầy cô của 🏫 <b>${escapeHtml(lop[0].ten)}</b>${lop[0].giaoVien ? ` (${escapeHtml(lop[0].giaoVien.hoTen)})` : ""}</p>` : ""}
      <textarea class="o-test" id="tc-noi-dung" rows="5" maxlength="2000" placeholder="Em đang vướng ở đâu? Em đã thử những gì?">${escapeHtml(cauGoiY)}</textarea>
      <p class="trong">Thầy cô sẽ thấy đề bài, code ${escapeHtml(theoId[ngonNgu].ten)} hiện tại của em${testsCham.length ? `, ${testsCham.length} test lần chạy gần nhất (đầu vào, đáp án, đầu ra của em)` : ""}${goiYCuaRobo.length ? " và các gợi ý Robo đã đưa" : ""}.${testsCham.length ? "" : " Em bấm ▶ Chạy hoặc ☁ Nộp bài trước để thầy cô thấy cả kết quả chạy nhé."}</p>
      <button class="nut" type="submit">Gửi thầy cô</button>
    </form>`;
  $("tc-quay").onclick = () => veThayCo({ che: "ds" });
  $("tc-noi-dung").focus();
  $("tc-form").onsubmit = async e => {
    e.preventDefault();
    const nut = e.submitter; nut.disabled = true;
    try {
      const c = await layJson("/api/hoi-thay-co", {
        method: "POST", headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ baiId: bai.id, ngonNgu, code: editor.getValue(), ketQuaCham: ketQuaMoiNhat, thongBaoLoi: loiMoiNhat,
          noiDung: $("tc-noi-dung").value, lopId: $("tc-lop")?.value || null, goiYCuaRobo, tests: testsCham }),
      });
      veThayCo({ che: "xem", id: c.id });
    } catch (err) {
      nut.disabled = false;
      alert(err.message);
    }
  };
}

async function veCuocTroChuyen(id) {
  const c = await layJson(`/api/hoi-thay-co/${encodeURIComponent(id)}`);
  const cuoi = vungTc.querySelector(".dong-tin");
  const oCuoi = cuoi ? cuoi.scrollHeight - cuoi.scrollTop - cuoi.clientHeight < 40 : true;
  const nhap = $("tc-tra-loi")?.value ?? "";
  vungTc.innerHTML = `
    <div class="hang-dau thanh-quay-lai"><button class="nut phu nho" id="tc-quay">← Câu hỏi của em</button>
      <span class="tt tt-${c.trangThai}">${TEN_TRANG_THAI[c.trangThai]}</span></div>
    <p class="trong">🏫 ${escapeHtml(c.lopTen)} · ${escapeHtml(c.baiTen)}</p>
    <div class="dong-tin">${c.tinNhan.map(t => `
      <div class="tin ${t.tu === "hoc-sinh" ? "hs" : "robo"}">
        ${t.tu === "thay-co" ? `<b>${escapeHtml(t.tenNguoiGui)}</b><br>` : ""}${markdown(t.noiDung)}
        ${t.code ? `<span class="nhan">(đã gửi kèm code mới)</span>` : ""}
        <span class="nhan">${thoiGian(t.luc)}</span>
      </div>`).join("")}</div>
    <form id="tc-form-tra-loi" class="form-tc">
      <textarea class="o-test" id="tc-tra-loi" rows="2" maxlength="2000" placeholder="Nhắn thầy cô…"></textarea>
      <label class="trong"><input type="checkbox" id="tc-kem-code"> Gửi kèm code hiện tại và kết quả chạy gần nhất</label>
      <button class="nut nho" type="submit">Gửi</button>
    </form>`;
  $("tc-tra-loi").value = nhap;
  const dong = vungTc.querySelector(".dong-tin");
  if (oCuoi) dong.scrollTop = dong.scrollHeight;
  $("tc-quay").onclick = () => veThayCo({ che: "ds" });
  $("tc-form-tra-loi").onsubmit = async e => {
    e.preventDefault();
    const noiDung = $("tc-tra-loi").value.trim();
    if (!noiDung) return;
    await layJson(`/api/hoi-thay-co/${encodeURIComponent(id)}/tin-nhan`, {
      method: "POST", headers: { "Content-Type": "application/json" },
      body: JSON.stringify($("tc-kem-code").checked
        ? { noiDung, code: editor.getValue(), ketQuaCham: ketQuaMoiNhat, thongBaoLoi: loiMoiNhat, tests: testsCham }
        : { noiDung }),
    }).catch(err => alert(err.message));
    $("tc-tra-loi").value = "";
    veThayCo();
  };
  henGio = setTimeout(() => cheDoTc === "xem" && cauDangXem === id && veThayCo(), 8000);
}

// Số câu thầy cô mới trả lời, hiện trên tab "Thầy cô" (kiểm tra mỗi 30 giây).
function capNhatDem(ds) {
  const n = ds.reduce((t, c) => t + c.chuaDoc, 0);
  $("dem-thay-co").hidden = n === 0;
  $("dem-thay-co").textContent = n;
}
if (toi.dangNhap && toi.vaiTro === "hoc-sinh") {
  const kiemTra = () => layJson(`/api/hoi-thay-co?baiId=${encodeURIComponent(bai.id)}`).then(capNhatDem).catch(() => { });
  kiemTra();
  setInterval(kiemTra, 30000);
}
