// Hiển thị cho bài SQL (dùng ở trang làm bài và Sân chơi SQL): đọc bảng kết quả dạng TAB, so bảng như máy chấm,
// vẽ bảng HTML (tô dòng lệch), vẽ cấu trúc + dữ liệu một CSDL.
import { escapeHtml } from "./app.js";

export function docDauVaoSql(dauVao) {
  const dong = String(dauVao ?? "").replace(/\r\n/g, "\n").split("\n");
  const csdl = dong.find(d => d.trim().startsWith("@csdl "))?.trim().slice(6).trim() ?? "";
  const i = dong.findIndex(d => d.trim().startsWith("@kiemtra"));
  return { csdl, kiemTra: i < 0 ? null : dong.slice(i).join("\n").trim().slice(8).trim() || null };
}
export function docBang(tsv) {
  const d = String(tsv ?? "").replace(/\r\n/g, "\n").replace(/\n+$/, "").split("\n");
  return d[0] ? { cot: d[0].split("\t"), dong: d.slice(1).map(x => x.split("\t")) } : null;
}
// Như máy chủ (ChamBai.ChuanHoaO): số bỏ số 0 thừa sau dấu chấm để 45000 = 45000.00.
function chuanO(o) {
  o = String(o).trimEnd();
  if (!/^-?\d+(\.\d+)?$|^-?\.\d+$/.test(o)) return o;
  if (o.includes(".")) o = o.replace(/0+$/, "").replace(/\.$/, "");
  o = o.replace(/^(-?)0+(?=\d)/, "$1");
  return o === "-0" ? "0" : o;
}
const khoaDong = d => d.map(chuanO).join("\t");
export function khopBang(ra, mong, thuTu) {
  const a = docBang(ra), b = docBang(mong);
  if (!a || !b || a.cot.length !== b.cot.length || a.dong.length !== b.dong.length) return false;
  const x = a.dong.map(khoaDong), y = b.dong.map(khoaDong);
  if (!thuTu) { x.sort(); y.sort(); }
  return x.every((v, i) => v === y[i]);
}
/** Bảng HTML từ kết quả dạng TAB. soVoi: bảng kia để tô dòng thừa/thiếu (dòng của em không có trong đáp án và ngược lại). */
export function bangHtml(tsv, soVoi = null, thuTu = false) {
  const t = docBang(tsv);
  if (!t) return `<p class="phu">(không có bảng kết quả)</p>`;
  let sai = new Set();
  const k = soVoi && docBang(soVoi);
  if (k) {
    if (thuTu) t.dong.forEach((d, i) => { if (khoaDong(d) !== (k.dong[i] ? khoaDong(k.dong[i]) : null)) sai.add(i); });
    else {
      const con = new Map();
      for (const d of k.dong) con.set(khoaDong(d), (con.get(khoaDong(d)) ?? 0) + 1);
      t.dong.forEach((d, i) => { const c = con.get(khoaDong(d)) ?? 0; if (c > 0) con.set(khoaDong(d), c - 1); else sai.add(i); });
    }
  }
  const HIEN = 200;
  return `<div class="bang-sql-boc"><table class="bang-sql"><thead><tr>${t.cot.map(c => `<th>${escapeHtml(c)}</th>`).join("")}</tr></thead>
    <tbody>${t.dong.slice(0, HIEN).map((d, i) => `<tr class="${sai.has(i) ? "lech" : ""}">${d.map(o => `<td class="${o === "NULL" ? "o-null" : ""}">${escapeHtml(o)}</td>`).join("")}</tr>`).join("")}</tbody></table></div>
    <div class="phu nho-chu">${t.dong.length} dòng${t.dong.length > HIEN ? ` (hiện ${HIEN} dòng đầu)` : ""}${sai.size ? ` · <span class="chu-lech">${sai.size} dòng tô đỏ ${soVoi ? "không khớp" : ""}</span>` : ""}</div>`;
}
/** Khung cấu trúc + dữ liệu một CSDL (kết quả /api/sql/csdl/{ten}). */
export const csdlHtml = d => d.loi ? `<p class="phu">Chưa tải được CSDL ${escapeHtml(d.ten)}: ${escapeHtml(d.loi)}</p>` : `
    <div class="csdl"><div class="csdl-dau">🗄️ Cơ sở dữ liệu <code>${escapeHtml(d.ten)}</code> <span class="phu">· ${d.bang.length} bảng${d.bang.length ? "" : " (trống, em tự tạo bảng)"}</span></div>
    ${d.bang.map(b => `<details class="csdl-bang"><summary><b>${escapeHtml(b.ten)}</b> <span class="phu">(${b.cot.map(c => escapeHtml(c.ten)).join(", ")}) · ${b.soDong} dòng</span></summary>
      <table class="bang-sql cau-truc"><thead><tr><th>Cột</th><th>Kiểu</th><th>Ghi chú</th></tr></thead><tbody>${b.cot.map(c => `<tr>
        <td><code>${escapeHtml(c.ten)}</code></td><td>${escapeHtml(c.kieu)}</td>
        <td>${c.khoaChinh ? "🔑 khoá chính " : ""}${c.thamChieu ? `🔗 → ${escapeHtml(c.thamChieu)} ` : ""}${c.coNull ? "<span class='phu'>có thể NULL</span>" : ""}</td></tr>`).join("")}</tbody></table>
      ${b.dong.length ? bangHtml([b.cot.map(c => c.ten).join("\t"), ...b.dong.map(r => r.join("\t"))].join("\n")) : `<p class="phu">(bảng chưa có dòng nào)</p>`}
    </details>`).join("")}</div>`;
