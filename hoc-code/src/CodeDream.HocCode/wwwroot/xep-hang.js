// Trang xếp hạng & huy hiệu của học sinh: bảng xếp hạng lớp em (tuần này / tổng, top 10 + hạng của em, tên rút gọn)
// và mọi huy hiệu (đã đạt, chưa đạt kèm tiến trình). Thầy cô xem bảng đầy đủ ở trang thầy cô.
import { escapeHtml, layJson, hienNguoiDung, layToi, ganNutGiaoDien } from "./app.js";

const $ = id => document.getElementById(id);
hienNguoiDung($("nguoi-dung"));
ganNutGiaoDien($("nut-giao-dien"));
const toi = await layToi();

// ---------- Bảng xếp hạng ----------
const KHOA_LOP = "xep-hang-lop", KHOA_BANG = "xep-hang-bang";
const nho = k => { try { return localStorage.getItem(k); } catch { return null; } };
const ghiNho = (k, v) => { try { localStorage.setItem(k, v); } catch { } };
let dsLop = [], lopChon = null, bangChon = nho(KHOA_BANG) === "tong" ? "tong" : "tuanNay";

const huyChuong = h => h === 1 ? `<span class="huy-chuong" title="Hạng 1">🥇</span>` : h === 2 ? `<span class="huy-chuong" title="Hạng 2">🥈</span>`
  : h === 3 ? `<span class="huy-chuong" title="Hạng 3">🥉</span>` : h ?? "–";
const ngayVn = s => { const [y, m, d] = s.split("-").map(Number); return `${d}/${m}`; };

async function veXepHang() {
  const el = $("xep-hang");
  if (toi.vaiTro !== "hoc-sinh") {
    el.innerHTML = `<p class="trong" style="margin:0">Thầy cô xem bảng xếp hạng đầy đủ của từng lớp ở <a href="/thay-co/">trang thầy cô</a> (mục 🏆 Xếp hạng của lớp).</p>`;
    return;
  }
  try { dsLop = await layJson("/api/xep-hang/lop"); }
  catch (e) { el.innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  if (!dsLop.length) { el.innerHTML = `<p class="trong" style="margin:0">Em chưa ở lớp nào nên chưa có bảng xếp hạng.</p>`; return; }
  lopChon = dsLop.find(l => l.id === nho(KHOA_LOP))?.id ?? dsLop[0].id;
  await veBang();
}

async function veBang() {
  const el = $("xep-hang");
  const chonLop = dsLop.length > 1
    ? `<select class="chon-ngon-ngu" id="chon-lop" aria-label="Chọn lớp">${dsLop.map(l => `<option value="${l.id}" ${l.id === lopChon ? "selected" : ""}>${escapeHtml(l.ten)}</option>`).join("")}</select>` : "";
  let kq;
  try { kq = await layJson(`/api/xep-hang/lop/${encodeURIComponent(lopChon)}`); }
  catch (e) { kq = { loi: e.message }; }
  const dau = `<div class="dau-xh"><h2>Bảng xếp hạng · ${escapeHtml(kq.ten ?? dsLop.find(l => l.id === lopChon)?.ten ?? "")}</h2>
    <div class="phai">${chonLop}
      ${kq.an || kq.loi ? "" : `<div class="loc-tt" style="margin:0">
        <button class="nut ${bangChon === "tuanNay" ? "chon" : ""}" data-bang="tuanNay">Tuần này</button>
        <button class="nut ${bangChon === "tong" ? "chon" : ""}" data-bang="tong">Tổng</button></div>`}</div></div>`;
  let than;
  if (kq.loi) than = `<p class="tin he-thong">${escapeHtml(kq.loi)}</p>`;
  else if (kq.an) than = `<p class="trong" style="margin:0">Thầy cô đang tắt bảng xếp hạng của lớp này. Em cứ làm bài thật tốt nhé! 💪</p>`;
  else {
    const b = kq[bangChon];
    const giaiThich = bangChon === "tuanNay"
      ? `Số bài em làm đúng <b>lần đầu</b> trong tuần này (từ thứ Hai ${ngayVn(kq.tuan)}). Mỗi tuần tính lại từ đầu, ai cũng có cơ hội!`
      : `Tổng số bài đã làm đúng trong khoá của lớp. Bằng điểm thì bạn đạt được trước xếp trên.`;
    const dong = d => `<tr class="${d.laToi ? "la-toi" : ""}"><td class="hang">${huyChuong(d.hang)}</td>
      <td>${escapeHtml(d.ten)}${d.laToi ? " <b>(em)</b>" : ""}</td><td class="diem">${d.diem} bài</td></tr>`;
    const coToiTrongTop = b.top.some(d => d.laToi);
    than = `<p class="phu" style="margin:0 0 10px">${giaiThich}</p>
      ${b.top.length ? `<table class="bang-xh"><tbody>${b.top.map(dong).join("")}
        ${!coToiTrongTop && b.toi ? `<tr class="tach"><td colspan="3">…</td></tr>${dong(b.toi)}` : ""}</tbody></table>`
        : `<p class="trong">Chưa bạn nào có điểm${bangChon === "tuanNay" ? " trong tuần này" : ""}. Làm đúng một bài để lên bảng đầu tiên nhé!</p>`}
      ${b.toi && !b.toi.hang ? `<p class="phu" style="margin:10px 0 0">Em chưa có điểm ở bảng này. Làm đúng một bài là có hạng ngay!</p>` : ""}
      <p class="phu" style="margin:10px 0 0;font-size:12.5px">Lớp có ${b.soHocSinh} bạn có tài khoản. Bảng chỉ hiện tên và chữ cái đầu của họ.</p>`;
  }
  el.innerHTML = dau + than;
  el.querySelectorAll("[data-bang]").forEach(n => n.onclick = () => { bangChon = n.dataset.bang; ghiNho(KHOA_BANG, bangChon === "tong" ? "tong" : "tuan"); veBang(); });
  if ($("chon-lop")) $("chon-lop").onchange = e => { lopChon = e.target.value; ghiNho(KHOA_LOP, lopChon); veBang(); };
}

// ---------- Huy hiệu ----------
async function veHuyHieu() {
  const el = $("huy-hieu");
  let ds;
  try { ds = await layJson("/api/huy-hieu"); }
  catch (e) { el.innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  const dat = ds.filter(h => h.dat).length;
  const nhom = [...new Set(ds.map(h => h.nhom))];
  const the = h => {
    const pt = Math.min(100, Math.round(100 * h.hienTai / h.moc));
    return `<div class="the-hh ${h.dat ? "dat" : "chua"} ${h.moi ? "moi" : ""}" title="${escapeHtml(h.moTa)}">
      <span class="bt">${h.bieuTuong}</span><b>${escapeHtml(h.ten)}${h.moi ? " · mới!" : ""}</b>
      <small>${h.dat ? `Đạt ngày ${new Date(h.datLuc).toLocaleDateString("vi-VN")}` : escapeHtml(h.moTa)}</small>
      ${h.dat ? "" : `<span class="vach-hh" title="${Math.min(h.hienTai, h.moc)}/${h.moc}"><span style="width:${pt}%"></span></span>`}
    </div>`;
  };
  el.innerHTML = `<div class="dau-xh"><h2>🎖️ Huy hiệu của em</h2><div class="phai"><span class="phu">${dat}/${ds.length} huy hiệu</span></div></div>
    ${nhom.map(n => `<div class="nhom-hh">${escapeHtml(n)}</div>
      <div class="luoi-hh">${ds.filter(h => h.nhom === n).sort((a, b) => b.dat - a.dat || a.moc - b.moc).map(the).join("")}</div>`).join("")}`;
}

veXepHang();
veHuyHieu();
