// Pháo hoa chúc mừng khi nộp bài đúng hết test: vẽ trên một canvas phủ màn hình, không chặn chuột, tự gỡ sau ~3 giây.
// Người dùng bật "giảm chuyển động" trong hệ điều hành thì chỉ bắn ít hạt, rơi nhẹ.
const MAU = ["#ff5d73", "#ffc145", "#4ade80", "#38bdf8", "#a78bfa", "#f472b6", "#fb923c"];

export function banPhaoHoa({ soChum = 6, thoiGian = 3000 } = {}) {
  const giam = matchMedia("(prefers-reduced-motion: reduce)").matches;
  const c = document.createElement("canvas");
  c.className = "phao-hoa";
  c.setAttribute("aria-hidden", "true");
  c.style.cssText = "position:fixed;inset:0;width:100vw;height:100vh;pointer-events:none;z-index:9999";
  document.body.appendChild(c);
  const tl = devicePixelRatio || 1;
  const W = c.width = innerWidth * tl, H = c.height = innerHeight * tl;
  const ctx = c.getContext("2d");
  const hat = [];

  const no = (x, y) => {
    const mau = MAU[Math.floor(Math.random() * MAU.length)];
    const n = giam ? 18 : 70;
    for (let i = 0; i < n; i++) {
      const goc = (Math.PI * 2 * i) / n + Math.random() * 0.2;
      const toc = (giam ? 1.5 : 3 + Math.random() * 4) * tl;
      hat.push({ x, y, vx: Math.cos(goc) * toc, vy: Math.sin(goc) * toc, song: 1, mau: Math.random() < 0.25 ? "#fff" : mau, r: (1.6 + Math.random() * 1.8) * tl });
    }
  };
  // Các chùm nổ lệch nhau một chút ở nửa trên màn hình.
  const chum = giam ? 2 : soChum;
  for (let i = 0; i < chum; i++)
    setTimeout(() => no(W * (0.15 + Math.random() * 0.7), H * (0.12 + Math.random() * 0.38)), i * 280);

  const batDau = performance.now();
  const ve = t => {
    ctx.globalCompositeOperation = "destination-out";
    ctx.fillStyle = "rgba(0,0,0,0.22)";            // để lại vệt mờ phía sau hạt
    ctx.fillRect(0, 0, W, H);
    ctx.globalCompositeOperation = "lighter";
    for (const h of hat) {
      if (h.song <= 0) continue;
      h.vx *= 0.985; h.vy = h.vy * 0.985 + 0.06 * tl; // sức cản + trọng lực
      h.x += h.vx; h.y += h.vy; h.song -= 0.012;
      ctx.globalAlpha = Math.max(0, h.song);
      ctx.fillStyle = h.mau;
      ctx.beginPath(); ctx.arc(h.x, h.y, h.r, 0, Math.PI * 2); ctx.fill();
    }
    ctx.globalAlpha = 1;
    if (t - batDau < thoiGian || hat.some(h => h.song > 0 && t - batDau < thoiGian + 1500)) requestAnimationFrame(ve);
    else c.remove();
  };
  requestAnimationFrame(ve);
}
