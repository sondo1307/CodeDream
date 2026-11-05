// Tiện ích dùng chung cho các trang.

export function escapeHtml(s) {
  return String(s).replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

/** Markdown tối giản: khối code, `code`, **đậm**, đoạn văn. Escape trước nên an toàn. */
export function markdown(md) {
  const parts = String(md).split(/```[^\n]*\n?([\s\S]*?)```/g);
  let html = "";
  parts.forEach((p, i) => {
    if (i % 2 === 1) { html += `<pre><code>${escapeHtml(p.replace(/\n$/, ""))}</code></pre>`; return; }
    for (const doan of p.split(/\n{2,}/)) {
      const t = doan.trim();
      if (!t) continue;
      let x = escapeHtml(t)
        .replace(/`([^`]+)`/g, "<code>$1</code>")
        .replace(/\*\*([^*]+)\*\*/g, "<b>$1</b>")
        .replace(/\n/g, "<br>");
      html += `<p>${x}</p>`;
    }
  });
  return html;
}

export async function layJson(url, opts) {
  const res = await fetch(url, opts);
  const body = await res.json().catch(() => ({}));
  if (!res.ok) throw Object.assign(new Error(body.loi || `Lỗi ${res.status}`), { status: res.status, body });
  return body;
}

export async function hienTrangThai(el) {
  try {
    const t = await layJson("/api/trang-thai");
    el.textContent = t.traLoi.cheDoThu
      ? "Chế độ thử: chưa có API key"
      : `${t.traLoi.nhaCungCap} · ${t.traLoi.model}`;
    el.classList.toggle("thu", t.traLoi.cheDoThu);
    el.title = t.traLoi.cheDoThu
      ? "Robo đang trả lời bằng câu mẫu. Đặt GEMINI_API_KEYS để dùng model thật."
      : `Kiểm tra lộ đáp án: ${t.kiemTra.nhaCungCap} · ${t.kiemTra.model}`;
  } catch { el.textContent = "Không kết nối được máy chủ"; }
}
