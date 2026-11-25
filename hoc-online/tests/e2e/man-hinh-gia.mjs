// (v4, v6) Màn hình giả cho kịch bản giám sát AI (mục 32.4, 50.2): trang HTML dựng tại chỗ (không tải gì từ mạng), chụp 1280×720 PNG
// rồi vẽ lên canvas làm "màn hình đang chia sẻ" của học sinh (init script `manHinhCanvas`). Mô hình thật trên trang học sinh phải
// nhận màn hình code là nhãn học (kịch bản 32, 45).

const e = (s) => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');

const MA_PY = ['import math', 'from collections import Counter', '', 'def tinh_tong(a, b):', '    return a + b', '',
  'class HocSinh:', '    def __init__(self, ten, diem):', '        self.ten = ten', '        self.diem = diem', '',
  '    def xep_loai(self):', '        if self.diem >= 8:', '            return "Gioi"', '        elif self.diem >= 6.5:',
  '            return "Kha"', '        return "Trung binh"', '', 'def main():', '    n = int(input())', '    for i in range(n):',
  '        print(tinh_tong(i, 2))', '', 'if __name__ == "__main__":', '    main()'];

const code = () => `<!doctype html><meta charset="utf-8"><body style="margin:0;height:100vh;display:flex;flex-direction:column;background:#1e1e1e;color:#d4d4d4;font:16px Menlo,Consolas,monospace">
<div style="height:30px;background:#3c3c3c;color:#ccc;font:13px Arial;display:flex;align-items:center;justify-content:center">bai_tap.py — Visual Studio Code</div>
<div style="flex:1;display:flex;min-height:0"><div style="width:48px;background:#333"></div>
<div style="width:220px;background:#252526;font:14px Arial;padding:10px;color:#ccc">EXPLORER<br><br>▾ BAI-TAP<br>&nbsp;&nbsp;bai_tap.py<br>&nbsp;&nbsp;kiem_tra.py<br>&nbsp;&nbsp;du_lieu.txt</div>
<div style="flex:1;display:flex;flex-direction:column"><div style="background:#2d2d2d;font:14px Arial;padding:8px 14px;color:#fff">bai_tap.py ×</div>
<pre style="margin:0;padding:10px 16px;flex:1;line-height:1.45">${MA_PY.map((d, i) => `<span style="color:#858585">${String(i + 1).padStart(2)}</span>  ${e(d)
    .replace(/\b(import|from|def|class|return|if|elif|for|in)\b/g, '<span style="color:#c586c0">$1</span>')
    .replace(/\b(print|int|input|range)\b/g, '<span style="color:#dcdcaa">$1</span>')}`).join('\n')}</pre>
<div style="height:150px;background:#181818;border-top:1px solid #444;padding:8px 16px;font:15px Menlo,monospace">TERMINAL<br>$ python3 bai_tap.py<br>3<br>2<br>3<br>4<br>$</div>
</div></div></body>`;

const game = () => `<!doctype html><meta charset="utf-8"><body style="margin:0;overflow:hidden;background:#000">
<canvas id="c" width="1280" height="720"></canvas><script>
const x = document.getElementById('c').getContext('2d'), W = 1280, H = 720;
let s = 3; const r = () => ((s = (s * 16807) % 2147483647) / 2147483647);
const g = x.createLinearGradient(0, 0, 0, H); g.addColorStop(0, '#4aa8ff'); g.addColorStop(1, '#bfe6ff'); x.fillStyle = g; x.fillRect(0, 0, W, H);
for (let i = 0; i < 6; i++) { x.fillStyle = '#fff'; x.beginPath(); x.arc(r() * W, 60 + r() * 150, 30 + r() * 30, 0, 7); x.fill(); }
for (let i = 0; i < 8; i++) { const px = i * 170 + r() * 40, py = 380 + r() * 200; x.fillStyle = '#8d5524'; x.fillRect(px, py, 140, 26); x.fillStyle = '#3cb043'; x.fillRect(px, py, 140, 9); }
x.fillStyle = '#5b3a1e'; x.fillRect(0, H - 60, W, 60); x.fillStyle = '#3cb043'; x.fillRect(0, H - 60, W, 14);
for (let i = 0; i < 12; i++) { x.fillStyle = '#ffd700'; x.beginPath(); x.arc(100 + r() * 1080, 300 + r() * 300, 14, 0, 7); x.fill(); }
x.fillStyle = '#e53935'; x.fillRect(300, H - 140, 46, 80); x.fillStyle = '#ffcc99'; x.fillRect(306, H - 176, 34, 36);
x.fillStyle = '#7b1fa2'; x.beginPath(); x.arc(820, H - 90, 30, 0, 7); x.fill();
x.font = 'bold 34px Arial'; x.fillStyle = '#fff'; x.strokeStyle = '#000'; x.lineWidth = 5;
x.strokeText('ROBLOX  Obby Adventure', 30, 52); x.fillText('ROBLOX  Obby Adventure', 30, 52);
x.strokeText('SCORE 12450   ♥♥♥   LEVEL 7', 760, 52); x.fillText('SCORE 12450   ♥♥♥   LEVEL 7', 760, 52);
</script></body>`;

const video = () => `<!doctype html><meta charset="utf-8"><body style="margin:0;background:#0f0f0f;color:#fff;font:15px Roboto,Arial">
<div style="height:56px;display:flex;align-items:center;padding:0 20px;gap:16px"><b style="font-size:22px"><span style="color:#f00">▶</span> YouTube</b>
<div style="flex:1;max-width:560px;margin:auto;border:1px solid #333;border-radius:20px;padding:8px 14px;color:#aaa">Tìm kiếm</div></div>
<div style="display:flex;gap:20px;padding:0 24px"><div style="flex:1">
<div style="height:500px;border-radius:12px;background:linear-gradient(135deg,#ff8a00,#e52e71 40%,#1e3c72);position:relative;overflow:hidden">
<div style="position:absolute;left:38%;top:30%;width:180px;height:180px;border-radius:50%;background:#ffe082"></div>
<div style="position:absolute;left:20%;bottom:0;width:60%;height:160px;background:#2e7d32;border-radius:50% 50% 0 0"></div>
<div style="position:absolute;bottom:0;left:0;right:0;height:46px;background:linear-gradient(transparent,#000c);display:flex;align-items:center;gap:16px;padding:0 14px">
<span>▶</span><span>⏭</span><span>🔊</span><span>3:12 / 10:45</span><div style="flex:1;height:4px;background:#fff4"><div style="width:30%;height:4px;background:#f00"></div></div><span>⚙</span><span>⛶</span></div></div>
<h2 style="margin:12px 0 4px">Hoạt hình vui nhộn tập 12 - Phim hoạt hình hay nhất</h2><span style="color:#aaa">1,2 Tr lượt xem · 2 ngày trước</span></div>
<div style="width:380px">${Array.from({ length: 5 }, (_, i) => `<div style="display:flex;gap:8px;margin-bottom:10px"><div style="width:160px;height:90px;border-radius:8px;background:hsl(${i * 67},60%,45%)"></div><div><b>Video đề xuất ${i + 1}</b><br><span style="color:#aaa">Kênh vui · ${i + 3}00 N lượt xem</span></div></div>`).join('')}</div></div></body>`;

export const MAN_HINH = { code, game, video };

// Chụp một trang giả thành data URL PNG (1280×720) bằng một context riêng của trình duyệt đang chạy.
export async function chupManHinhGia(browser, loai) {
  const ctx = await browser.newContext({ viewport: { width: 1280, height: 720 } });
  try {
    const p = await ctx.newPage();
    await p.route('**/*', (r) => (r.request().url().startsWith('data:') ? r.continue() : r.abort()));
    await p.setContent(MAN_HINH[loai](), { waitUntil: 'load' });
    await p.waitForTimeout(200);
    return 'data:image/png;base64,' + (await p.screenshot({ type: 'png' })).toString('base64');
  } finally { await ctx.close(); }
}

// Init script (chạy trong trang học sinh): getDisplayMedia trả track của một canvas 1280×720 vẽ ảnh `window.__manGia.dat(url)`.
// Vẽ lại 5 lần / giây để track luôn có khung mới (canvas đứng yên thì captureStream không ra khung). Chỉ dùng trong bộ thử.
export function manHinhCanvas() {
  const md = navigator.mediaDevices;
  if (!md?.getDisplayMedia) return;
  const c = document.createElement('canvas');
  c.width = 1280; c.height = 720;
  const x = c.getContext('2d');
  let anh = null, nhip = 0;
  const ve = () => {
    if (anh) x.drawImage(anh, 0, 0, 1280, 720); else { x.fillStyle = '#808080'; x.fillRect(0, 0, 1280, 720); }
    x.fillStyle = nhip++ % 2 ? '#010101' : '#020202'; x.fillRect(1279, 719, 1, 1);
  };
  setInterval(ve, 200);
  ve();
  window.__manGia = {
    dat: (url) => new Promise((ok, loi) => { const i = new Image(); i.onload = () => { anh = i; ve(); ok(); }; i.onerror = loi; i.src = url; }),
  };
  md.getDisplayMedia = async () => {
    window.__dem && window.__dem.gdm++;
    return c.captureStream(5);
  };
}
