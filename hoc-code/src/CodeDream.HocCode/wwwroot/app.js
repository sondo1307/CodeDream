// Tiện ích dùng chung cho các trang.
import "./xac-nhan.js"; // window.xacNhan / nhapChu / thongBao (thay confirm, prompt, alert)

export function escapeHtml(s) {
  return String(s).replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

/** Markdown tối giản: khối code, `code`, **đậm**, đoạn văn. Escape trước nên an toàn. */
export function markdown(md) {
  const parts = String(md).split(/```[^\n]*\n?([\s\S]*?)```/g);
  let html = "";
  parts.forEach((p, i) => {
    if (i % 2 === 1) { html += `<pre><code>${escapeHtml(p.replace(/\n$/, ""))}</code></pre>`; return; }
    // Dòng tiêu đề (### ...) luôn tách thành đoạn riêng, kể cả khi đề viết liền với dòng dưới.
    for (const doan of p.replace(/^(#{1,4}[ \t]+.*)$/gm, "\n\n$1\n\n").split(/\n{2,}/)) {
      const t = doan.trim();
      if (!t) continue;
      const dong = t.split("\n");
      const h = /^(#{1,4})\s+(.*)$/.exec(t);
      if (h && dong.length === 1) { const c = Math.min(4, h[1].length + 1); html += `<h${c}>${noiDong(h[2])}</h${c}>`; continue; }
      // Bảng markdown: | a | b | rồi dòng |---|---|
      if (dong.length >= 2 && dong.every(d => d.trim().startsWith("|")) && /^\|?[\s:|-]+\|?$/.test(dong[1].trim())) {
        const o = d => d.trim().replace(/^\||\|$/g, "").split("|").map(x => noiDong(x.trim()));
        html += `<table class="bang-md"><thead><tr>${o(dong[0]).map(x => `<th>${x}</th>`).join("")}</tr></thead><tbody>` +
          dong.slice(2).map(d => `<tr>${o(d).map(x => `<td>${x}</td>`).join("")}</tr>`).join("") + "</tbody></table>";
        continue;
      }
      if (dong.every(d => /^\s*[-*]\s+/.test(d))) { html += `<ul>${dong.map(d => `<li>${noiDong(d.replace(/^\s*[-*]\s+/, ""))}</li>`).join("")}</ul>`; continue; }
      html += `<p>${noiDong(t).replace(/\n/g, "<br>")}</p>`;
    }
  });
  return html;
}

function noiDong(t) {
  // Công thức kiểu LaTeX ($N$, $$a_i$$) chỉ đổi ở ngoài `code`.
  return escapeHtml(t).split(/(`[^`]+`)/g)
    .map((p, i) => i % 2 ? `<code>${p.slice(1, -1)}</code>` : congThuc(p))
    .join("")
    .replace(/\*\*([^*]+)\*\*/g, "<b>$1</b>"); // không đổi *x* thành nghiêng: đề hay có phép nhân a*b
}

// Lệnh LaTeX hay gặp trong câu trả lời của model → ký hiệu đọc được.
const KY_HIEU = {
  le: "≤", leq: "≤", ge: "≥", geq: "≥", ne: "≠", neq: "≠", times: "×", cdot: "·", div: "÷", pm: "±",
  ldots: "…", dots: "…", cdots: "…", infty: "∞", to: "→", rightarrow: "→", leftarrow: "←", approx: "≈",
  in: "∈", sum: "∑", log: "log", min: "min", max: "max", mod: "mod", bmod: "mod", lfloor: "⌊", rfloor: "⌋",
  lceil: "⌈", rceil: "⌉", quad: " ", qquad: " ", "{": "{", "}": "}", "%": "%", "_": "_", ",": " ", ";": " ",
};

/** Bỏ dấu $ của công thức ($N$, $$...$$, \(...\)) và đổi lệnh LaTeX đơn giản thành chữ thường. Nhận chuỗi đã escape. */
export function congThuc(s) {
  const doi = x => x
    .replace(/\\(?:text|mathrm|mathbf|mathit|operatorname)\{([^{}]*)\}/g, "$1")
    .replace(/\\frac\{([^{}]*)\}\{([^{}]*)\}/g, "($1)/($2)")
    .replace(/\\sqrt\{([^{}]*)\}/g, "√($1)")
    .replace(/\\(left|right|big|Big)\b/g, "")
    .replace(/\\([a-zA-Z]+|[{}%_,;])/g, (m, ten) => KY_HIEU[ten] ?? ten)
    .replace(/\^\{([^{}]*)\}/g, "<sup>$1</sup>")
    .replace(/_\{([^{}]*)\}/g, "<sub>$1</sub>")
    .replace(/([A-Za-z0-9)\]])_([A-Za-z0-9])/g, "$1<sub>$2</sub>")
    .replace(/[{}]/g, "")
    .trim();
  return s
    .replace(/\$\$([\s\S]+?)\$\$/g, (m, x) => `<i class="cong-thuc">${doi(x)}</i>`)
    .replace(/\\\(([\s\S]+?)\\\)|\\\[([\s\S]+?)\\\]/g, (m, a, b) => `<i class="cong-thuc">${doi(a ?? b)}</i>`)
    // $...$ một dòng; không bắt "5$ và 10$" (sau $ mở và trước $ đóng không được là khoảng trắng)
    .replace(/\$(?!\s)([^$\n]+?)(?<!\s)\$/g, (m, x) => `<i class="cong-thuc">${doi(x)}</i>`);
}

export async function layJson(url, opts) {
  const res = await fetch(url, opts);
  const body = await res.json().catch(() => ({}));
  if (!res.ok) throw Object.assign(new Error(body.loi || `Lỗi ${res.status}`), { status: res.status, body });
  return body;
}

const TEN_NCC = { gemini: "Gemini", claude: "Claude" };

/** Nhãn model ở thanh trên cùng. Thầy cô, quản trị thấy dropdown để đổi Gemini/Claude cho cả web. */
export async function hienTrangThai(el) {
  let t;
  try { t = await layJson("/api/trang-thai"); } catch { el.textContent = "Không kết nối được máy chủ"; return; }
  el.classList.toggle("thu", t.cheDoThu);
  el.title = t.cheDoThu
    ? "Robo đang trả lời bằng câu mẫu. Điền key vào src/CodeDream.HocCode/api-keys.json rồi khởi động lại server."
    : `Rẻ: ${t.model.re}\nVừa: ${t.model.vua}\nMạnh: ${t.model.manh}`;
  const ten = n => TEN_NCC[n] ?? n;
  if (!t.duocDoi) {
    el.textContent = t.cheDoThu ? "Chế độ thử: chưa điền API key" : `${t.nhaCungCap} · 3 nấc model`;
    return;
  }
  el.classList.add("chon-ncc");
  el.innerHTML = `<select aria-label="Nhà cung cấp model của Robo">${t.luaChon.map(l =>
    `<option value="${escapeHtml(l.ten)}"${l.ten === t.nhaCungCap ? " selected" : ""}${l.coKey || l.ten === t.nhaCungCap ? "" : " disabled"}>${escapeHtml(ten(l.ten))}${l.coKey ? "" : " (chưa có key)"} · 3 nấc model</option>`).join("")}</select>`;
  const chon = el.querySelector("select");
  chon.onchange = async () => {
    chon.disabled = true;
    try {
      await layJson("/api/nha-cung-cap", {
        method: "POST", headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ nhaCungCap: chon.value }),
      });
    } catch (err) { await thongBao(err.message); }
    await hienTrangThai(el);
  };
}

let _toi;
/** Người đang đăng nhập (hỏi server một lần mỗi trang). */
export function layToi() {
  _toi ??= layJson("/api/toi").catch(() => ({ dangNhap: false }));
  return _toi;
}

export async function dangXuat() {
  await fetch("/api/dang-xuat", { method: "POST" });
  location.reload();
}

/** Ô người dùng trên thanh trên cùng: avatar chữ cái đầu + tên + vai trò, nút trang thầy cô và đăng xuất.
 *  Chưa đăng nhập thì chuyển sang trang đăng nhập. */
export async function hienNguoiDung(el) {
  const toi = await layToi();
  const tiep = encodeURIComponent(location.pathname + location.search);
  if (!toi.dangNhap) {
    location.replace(`/dang-nhap.html?tiep=${tiep}`);
    return;
  }
  const laThayCo = toi.vaiTro !== "hoc-sinh";
  const chuDau = String(toi.hoTen).trim().split(/\s+/).slice(-2).map(t => t[0] ?? "").join("").toUpperCase();
  const vaiTro = { "hoc-sinh": "Học viên", "thay-co": "Thầy cô", "quan-tri": "Quản trị" }[toi.vaiTro] ?? "";
  const oTrangThayCo = location.pathname.startsWith("/thay-co");
  const nutChuyen = !laThayCo ? "" : oTrangThayCo
    ? `<a class="nut phu nho" href="/" id="nut-ve-bai-tap">${icon("book-open")}<span class="an-hep">Bài tập</span></a>`
    : `<a class="nut phu nho" href="/thay-co/">${icon("users")}<span class="an-hep">Trang thầy cô</span></a>`;
  el.innerHTML = `${nutChuyen}
    <span class="o-nguoi"><span class="avatar">${escapeHtml(chuDau)}</span>
      <span class="ten-nguoi"><b>${escapeHtml(toi.hoTen)}</b><small>${vaiTro}</small></span></span>
    ${laThayCo ? "" : `<a class="nut-icon" href="/doi-mat-khau.html" title="Đổi mật khẩu" aria-label="Đổi mật khẩu">${icon("key")}</a>`}
    <button class="nut-icon" id="nut-dang-xuat" title="Đăng xuất" aria-label="Đăng xuất">${icon("log-out")}</button>`;
  el.querySelector("#nut-dang-xuat").onclick = dangXuat;
  const veBai = el.querySelector("#nut-ve-bai-tap");
  if (veBai) veBai.onclick = () => { try { sessionStorage.setItem(KHOA_XEM_BAI, "1"); } catch {} };
}

const KHOA_XEM_BAI = "thayCoXemBaiTap";
/** Thầy cô mở web (tab mới) thì vào thẳng trang thầy cô; đã bấm "Bài tập" trong tab này thì ở lại trang bài tập. */
export function thayCoVaoThang(toi) {
  if (!toi.dangNhap || toi.vaiTro === "hoc-sinh") return false;
  let daChon = false;
  try { daChon = sessionStorage.getItem(KHOA_XEM_BAI) === "1"; } catch {}
  if (daChon) return false;
  location.replace("/thay-co/");
  return true;
}

// ---------- Icon (nét vẽ kiểu Lucide, tô theo màu chữ) ----------
const DUONG_ICON = {
  "search": '<circle cx="11" cy="11" r="8"/><path d="m21 21-4.3-4.3"/>',
  "sun": '<circle cx="12" cy="12" r="4"/><path d="M12 2v2M12 20v2M4.9 4.9l1.4 1.4M17.7 17.7l1.4 1.4M2 12h2M20 12h2M6.3 17.7l-1.4 1.4M19.1 4.9l-1.4 1.4"/>',
  "moon": '<path d="M12 3a6 6 0 0 0 9 9 9 9 0 1 1-9-9Z"/>',
  "panel-left": '<rect width="18" height="18" x="3" y="3" rx="2"/><path d="M9 3v18"/>',
  "key": '<circle cx="7.5" cy="15.5" r="5.5"/><path d="m21 2-9.6 9.6"/><path d="m15.5 7.5 3 3L22 7l-3-3"/>',
  "log-out": '<path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><path d="m16 17 5-5-5-5"/><path d="M21 12H9"/>',
  "book-open": '<path d="M2 3h6a4 4 0 0 1 4 4v14a3 3 0 0 0-3-3H2z"/><path d="M22 3h-6a4 4 0 0 0-4 4v14a3 3 0 0 1 3-3h7z"/>',
  "grid": '<rect width="7" height="7" x="3" y="3" rx="1"/><rect width="7" height="7" x="14" y="3" rx="1"/><rect width="7" height="7" x="14" y="14" rx="1"/><rect width="7" height="7" x="3" y="14" rx="1"/>',
  "users": '<path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.9M16 3.1a4 4 0 0 1 0 7.8"/>',
  "check-circle": '<circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/>',
  "x-circle": '<circle cx="12" cy="12" r="10"/><path d="m15 9-6 6M9 9l6 6"/>',
  "circle": '<circle cx="12" cy="12" r="10" stroke-dasharray="3 3"/>',
  "percent": '<path d="M19 5 5 19"/><circle cx="6.5" cy="6.5" r="2.5"/><circle cx="17.5" cy="17.5" r="2.5"/>',
  "home": '<path d="M3 10 12 3l9 7v10a1 1 0 0 1-1 1h-5v-6H9v6H4a1 1 0 0 1-1-1z"/>',
  "chevron-right": '<path d="m9 18 6-6-6-6"/>',
  "chevron-left": '<path d="m15 18-6-6 6-6"/>',
  "folder": '<path d="M4 20h16a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-7.9a2 2 0 0 1-1.7-.9L9.6 3.9A2 2 0 0 0 7.9 3H4a2 2 0 0 0-2 2v13a2 2 0 0 0 2 2Z"/>',
  "bot": '<rect width="16" height="12" x="4" y="8" rx="2"/><path d="M12 8V4H8M2 14h2M20 14h2M15 13v2M9 13v2"/>',
  "play": '<path d="m6 3 14 9-14 9z"/>',
  "upload": '<path d="M12 13v8M4 14.9A7 7 0 1 1 15.7 8h1.8a4.5 4.5 0 0 1 2.5 8.2"/><path d="m8 17 4-4 4 4"/>',
};
export function icon(ten, co = 18) {
  return `<svg class="icon" width="${co}" height="${co}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${DUONG_ICON[ten] ?? ""}</svg>`;
}

// ---------- Sáng / tối ----------
// Mặc định theo máy; bấm nút thì ghi nhớ lựa chọn (localStorage "giao-dien"). Mỗi trang đặt sẵn data-theme trong <head> để không nháy.
const laToi = () => (document.documentElement.dataset.theme ?? (matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light")) === "dark";
export function ganNutGiaoDien(nut) {
  const ve = () => { nut.innerHTML = icon(laToi() ? "sun" : "moon"); nut.title = laToi() ? "Chuyển sang nền sáng" : "Chuyển sang nền tối"; };
  nut.onclick = () => {
    const moi = laToi() ? "light" : "dark";
    document.documentElement.dataset.theme = moi;
    try { localStorage.setItem("giao-dien", moi); } catch { }
    ve();
    window.dispatchEvent(new Event("doi-giao-dien"));
  };
  ve();
}

/** "5 phút trước", "hôm qua 14:20"... */
export function thoiGian(iso) {
  const d = new Date(iso), giay = (Date.now() - d) / 1000;
  if (giay < 60) return "vừa xong";
  if (giay < 3600) return `${Math.floor(giay / 60)} phút trước`;
  const gio = d.toLocaleTimeString("vi-VN", { hour: "2-digit", minute: "2-digit" });
  if (new Date().toDateString() === d.toDateString()) return gio;
  return `${d.toLocaleDateString("vi-VN", { day: "2-digit", month: "2-digit" })} ${gio}`;
}

export const TEN_TRANG_THAI = { "moi": "Chờ thầy cô", "dang-trao-doi": "Đang trao đổi", "da-xong": "Đã xong" };

// Mọi trang: vẽ icon vào phần tử có data-icon và gắn nút đổi sáng/tối nếu trang có (#nut-giao-dien).
function veIconTrang() {
  document.querySelectorAll("[data-icon]").forEach(e => { if (!e.firstChild) e.innerHTML = icon(e.dataset.icon, e.classList.contains("logo-o") ? 20 : 16); });
  const nut = document.getElementById("nut-giao-dien");
  if (nut && !nut.onclick) ganNutGiaoDien(nut);
}
if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", veIconTrang); else veIconTrang();
