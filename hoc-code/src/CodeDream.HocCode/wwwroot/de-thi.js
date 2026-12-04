// Trang bài kiểm tra của học sinh: danh sách đề lớp em được giao, xem một đề, bắt đầu làm (máy chủ ghi giờ bắt đầu),
// chọn bài để làm ở trang làm bài (bai.html?de=...), kết thúc sớm, xem điểm khi xong. Thầy cô mở trang này để xem thử.
import { escapeHtml, markdown, layJson, hienNguoiDung } from "./app.js";

const $ = id => document.getElementById(id);
hienNguoiDung($("nguoi-dung"));

const TEN_TT = { "sap-mo": "Sắp mở", "dang-mo": "Đang mở", "da-dong": "Đã đóng" };
const gio = iso => new Date(iso).toLocaleString("vi-VN", { hour: "2-digit", minute: "2-digit", day: "2-digit", month: "2-digit", year: "numeric" });
const so = x => Number(x).toLocaleString("vi-VN", { maximumFractionDigits: 2 });
const dongHo = giay => {
  const h = Math.floor(giay / 3600), m = Math.floor(giay % 3600 / 60), s = giay % 60;
  return `${h ? h + ":" : ""}${String(m).padStart(h ? 2 : 1, "0")}:${String(s).padStart(2, "0")}`;
};
let henDem = null, henTai = null;

function nhanCuaToi(d) {
  if (d.laXemThu) return `<span class="nhan-thi ${d.trangThai}">${TEN_TT[d.trangThai]}</span>`;
  if (d.luot?.dangLam) return `<span class="nhan-thi dang-lam">Đang làm · còn ${Math.ceil(d.luot.conLaiGiay / 60)} phút</span>`;
  if (d.luot) return `<span class="nhan-thi da-dong">Đã làm · ${so(d.luot.tongDiem)}/${so(d.tongDiem)} điểm</span>`;
  return `<span class="nhan-thi ${d.trangThai}">${TEN_TT[d.trangThai]}</span>`;
}

async function veDanhSach() {
  const luot = ++luotTai;
  document.title = `Bài kiểm tra · ${window.THUONG_HIEU?.ten ?? "CodeDream"}`;
  const ds = await layJson("/api/de-thi");
  if (luot !== luotTai || location.hash.length > 1) return;
  $("noi-dung").innerHTML = `<h1>📝 Bài kiểm tra</h1>
    <p class="phu">Bài kiểm tra thầy cô giao cho lớp em. Mỗi bài có giờ mở, giờ đóng và thời gian làm: bấm <b>Bắt đầu</b> thì đồng hồ bắt đầu chạy.</p>
    <div class="ds-thi">${ds.map(d => `<a class="khung the-thi" href="#${encodeURIComponent(d.id)}">
      <span class="ten">${escapeHtml(d.ten)}<small>Mở ${gio(d.moLuc)} · đóng ${gio(d.dongLuc)} · ${d.thoiGianPhut} phút · ${d.soBai} bài · ${so(d.tongDiem)} điểm</small></span>
      ${nhanCuaToi(d)}</a>`).join("") || `<div class="khung" style="padding:24px;text-align:center"><p class="trong" style="margin:0">Chưa có bài kiểm tra nào cho lớp của em.</p></div>`}</div>`;
}

// Lượt tải: kết quả về muộn (mạng chậm) của lần tải trước, hoặc khi em đã rời sang trang khác (hash đổi), thì bỏ qua.
let luotTai = 0;
const dangXemDe = id => decodeURIComponent(location.hash.slice(1)) === id;

async function veDe(id, duLieu) {
  const luot = ++luotTai;
  const d = duLieu ?? await layJson(`/api/de-thi/${encodeURIComponent(id)}`);
  if (luot !== luotTai || !dangXemDe(id)) return;
  clearInterval(henDem); clearInterval(henTai);
  document.title = `${d.ten} · ${window.THUONG_HIEU?.ten ?? "CodeDream"}`;
  const l = d.luot;
  const lienKet = b => `bai.html?de=${encodeURIComponent(d.id)}&id=${encodeURIComponent(b.id)}`;
  const bangBai = (coLink) => `<table class="bang-bai"><thead><tr><th>#</th><th>Bài</th><th class="cot-kho">Điểm</th><th class="cot-kho">Lần nộp</th></tr></thead><tbody>
    ${d.bai.map((b, i) => `<tr><td>${i + 1}</td><td>${coLink ? `<a href="${lienKet(b)}">${escapeHtml(b.tieuDe)}</a>` : escapeHtml(b.tieuDe)}</td>
      <td class="cot-kho">${b.diemDat == null ? "–" : `<b>${so(b.diemDat)}</b>`} / ${so(b.diem)}</td><td class="cot-kho">${b.soLanNop}</td></tr>`).join("")}
    </tbody></table>`;
  let than;
  if (d.laXemThu) {
    than = `<p class="tin he-thong" style="display:inline-block">Bạn đang xem thử như học sinh: mở bài để xem đề và bấm Chạy, chỉ học sinh mới nộp được.</p>
      <div class="khung">${bangBai(true)}</div>`;
  } else if (l?.dangLam) {
    than = `<div class="hang-nut"><span class="dong-ho-lon" id="dong-ho">${dongHo(l.conLaiGiay)}</span>
        <span class="trong">còn lại · hết giờ lúc ${gio(l.hetHanLuc)}</span>
        <button class="nut phu" id="nut-ket-thuc" style="margin-left:auto">Nộp bài &amp; kết thúc</button></div>
      <p class="trong">Bấm tên bài để làm. Mỗi bài tính điểm theo số test đúng, lấy lần nộp cao nhất. Hết giờ thì không nộp được nữa.</p>
      <div class="khung">${bangBai(true)}</div>
      <p>Điểm hiện tại: <span class="diem-tong">${so(l.tongDiem)}</span> / ${so(d.tongDiem)}</p>`;
  } else if (l) {
    than = `<p>Em đã làm xong lúc ${gio(l.ketThucLuc ?? l.hetHanLuc)} (bắt đầu ${gio(l.batDauLuc)}).</p>
      <p>Tổng điểm: <span class="diem-tong">${so(l.tongDiem)}</span> / ${so(d.tongDiem)}</p>
      <div class="khung">${bangBai(false)}</div>`;
  } else if (d.trangThai === "dang-mo") {
    than = `<div class="hang-nut"><button class="nut xanh" id="nut-bat-dau">Bắt đầu làm bài</button>
      <span class="trong">Bấm là đồng hồ ${d.thoiGianPhut} phút bắt đầu chạy (đề đóng lúc ${gio(d.dongLuc)}).</span></div>`;
  } else if (d.trangThai === "sap-mo") {
    than = `<p>Bài kiểm tra mở lúc <b>${gio(d.moLuc)}</b>. Tới giờ em tải lại trang để bắt đầu nhé.</p>`;
  } else {
    than = `<p>Bài kiểm tra đã đóng, em chưa làm bài này.</p>`;
  }
  $("noi-dung").innerHTML = `<p><a href="#">← Các bài kiểm tra</a></p>
    <div class="khung chi-tiet-thi">
      <h1>${escapeHtml(d.ten)} ${nhanCuaToi(d)}</h1>
      <div class="thong-so"><span>Mở <b>${gio(d.moLuc)}</b></span><span>Đóng <b>${gio(d.dongLuc)}</b></span>
        <span>Thời gian làm <b>${d.thoiGianPhut} phút</b></span><span><b>${d.soBai}</b> bài · <b>${so(d.tongDiem)}</b> điểm</span></div>
      ${d.moTa ? `<div class="de-bai">${markdown(d.moTa)}</div>` : ""}
      <div id="loi-thi"></div>
      ${than}
    </div>`;

  $("nut-bat-dau")?.addEventListener("click", async e => {
    if (!(await xacNhan(`Bắt đầu làm "${d.ten}"? Đồng hồ ${d.thoiGianPhut} phút sẽ chạy ngay và không dừng lại được.`))) return;
    e.target.disabled = true;
    try { veDe(id, await layJson(`/api/de-thi/${encodeURIComponent(id)}/bat-dau`, { method: "POST" })); }
    catch (loi) { $("loi-thi").innerHTML = `<p class="loi-thi">${escapeHtml(loi.message)}</p>`; e.target.disabled = false; }
  });
  $("nut-ket-thuc")?.addEventListener("click", async e => {
    if (!(await xacNhan("Nộp bài và kết thúc? Sau khi kết thúc em không nộp thêm được nữa."))) return;
    e.target.disabled = true;
    try { veDe(id, await layJson(`/api/de-thi/${encodeURIComponent(id)}/ket-thuc`, { method: "POST" })); }
    catch (loi) { $("loi-thi").innerHTML = `<p class="loi-thi">${escapeHtml(loi.message)}</p>`; e.target.disabled = false; }
  });
  if (l?.dangLam) {
    // Đếm theo đồng hồ của máy (không theo giờ máy em có thể đặt sai); hết giờ thì hỏi lại máy chủ.
    const het = performance.now() + l.conLaiGiay * 1000;
    henDem = setInterval(() => {
      const con = Math.max(0, Math.round((het - performance.now()) / 1000));
      const el = $("dong-ho");
      if (el) { el.textContent = dongHo(con); el.classList.toggle("sap-het", con <= 300); }
      if (con <= 0) { clearInterval(henDem); setTimeout(() => veDe(id), 1500); }
    }, 1000);
    henTai = setInterval(() => { if (!document.hidden) veDe(id).catch(() => { }); }, 60_000);   // điểm mới sau khi nộp ở tab khác
  }
}

async function theoHash() {
  clearInterval(henDem); clearInterval(henTai);
  const id = decodeURIComponent(location.hash.slice(1));
  try { await (id ? veDe(id) : veDanhSach()); }
  catch (e) { $("noi-dung").innerHTML = `<p><a href="#">← Các bài kiểm tra</a></p><div class="khung" style="padding:24px"><p style="margin:0">${escapeHtml(e.message)}</p></div>`; }
}
addEventListener("hashchange", theoHash);
addEventListener("focus", () => { if (location.hash.length > 1) theoHash(); });
theoHash();
