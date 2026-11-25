// Tạo bộ ảnh màn hình giả có nhãn để đánh giá sidecar nhận diện (hoc-online/docs/thiet-ke.md mục 31).
//   node hoc-online/nhan-dien/danh-gia/tao-mau.mjs [--chi <nhan>]
// Dựng HTML tại chỗ (không tải gì từ mạng: mọi yêu cầu ra ngoài bị chặn), chụp bằng Chrome hệ thống qua playwright-core của
// tests/e2e, ở độ phân giải thật (1280×720 hoặc 1920×1080), JPEG q95 → danh-gia/mau/{nhan}/{ten}.jpg (gitignore). Bước đánh giá
// trình duyệt (nhan-dien-web/danh-gia) thu về 960 bằng đúng createImageBitmap như trang học sinh. Web học code thật: chỉ ĐỌC trang không cần đăng
// nhập ở http://localhost:3100 (nếu đang chạy), và dựng bai.html / phieu-luu.html từ file trong repo (không chạy script của trang).
// Tên bắt đầu bằng "bay-" là mẫu bẫy: có chữ của trò chơi / video / mạng xã hội nhưng nhãn đúng là học.
import { createRequire } from 'node:module';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const DIR = path.dirname(fileURLToPath(import.meta.url));
const GOC = path.resolve(DIR, '../../..');
const require = createRequire(path.join(GOC, 'hoc-online/tests/e2e/package.json'));
const { chromium } = require('playwright-core');
const CHROME = process.env.CHROME || '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome';
const WWW_HOC = path.join(GOC, 'hoc-code/src/CodeDream.HocCode/wwwroot');
const HOC_THAT = process.env.HOC_CODE || 'http://localhost:3100';
const RA = path.join(DIR, 'mau');
const chi = process.argv.includes('--chi') ? process.argv[process.argv.indexOf('--chi') + 1] : null;

// ------------------------------------------------------------------ tiện ích dựng HTML
const e = (s) => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
const lap = (n, f) => Array.from({ length: n }, (_, i) => f(i)).join('');
let hat = 7;
const ngau = () => ((hat = (hat * 1103515245 + 12345) % 2147483648) / 2147483648);
const chon = (a) => a[Math.floor(ngau() * a.length)];
const TEN = ['Minh Anh', 'Tuấn', 'Lan Chi', 'Bảo Nam', 'Hà My', 'Đức', 'Khánh Linh', 'Quang Huy', 'Ngọc', 'Phúc'];

// Khung bên ngoài: thanh hệ điều hành + cửa sổ trình duyệt (thanh tab + ô địa chỉ) quanh nội dung (iframe srcdoc).
function khung(noiDung, { trinhDuyet = null, heDieuHanh = 'khong', toi = false } = {}) {
  const tren = heDieuHanh === 'mac'
    ? `<div style="height:24px;background:${toi ? '#2b2b2b' : '#e9e9e9'};color:${toi ? '#ddd' : '#222'};font:13px -apple-system,Arial;display:flex;gap:18px;align-items:center;padding:0 12px"><b></b><b>Chrome</b><span>File</span><span>Edit</span><span>View</span><span>History</span><span style="margin-left:auto">Th 4 25 thg 11  14:32</span></div>` : '';
  const duoi = heDieuHanh === 'win'
    ? `<div style="height:44px;background:${toi ? '#202020' : '#f3f3f3'};display:flex;justify-content:center;align-items:center;gap:10px;border-top:1px solid #8884">${lap(7, (i) => `<div style="width:28px;height:28px;border-radius:6px;background:hsl(${i * 47},55%,55%)"></div>`)}<span style="position:absolute;right:16px;font:12px Segoe UI,Arial;color:${toi ? '#eee' : '#222'}">14:32<br>25/11/2026</span></div>`
    : heDieuHanh === 'mac'
      ? `<div style="height:58px;display:flex;justify-content:center;align-items:center"><div style="display:flex;gap:10px;padding:6px 12px;border-radius:16px;background:#ffffff55;backdrop-filter:blur(8px)">${lap(9, (i) => `<div style="width:42px;height:42px;border-radius:10px;background:hsl(${i * 40},60%,55%)"></div>`)}</div></div>` : '';
  let giua = `<iframe srcdoc="${e(noiDung)}" style="border:0;width:100%;flex:1;display:block;background:#fff"></iframe>`;
  if (noiDung.startsWith('http')) giua = `<iframe src="${e(noiDung)}" style="border:0;width:100%;flex:1;display:block;background:#fff"></iframe>`;
  if (trinhDuyet) {
    const { tabs, chon: c = 0, url } = trinhDuyet;
    const nen = toi ? '#202124' : '#dee1e6', the = toi ? '#35363a' : '#fff', chu = toi ? '#e8eaed' : '#202124';
    giua = `<div style="background:${nen};padding:8px 8px 0;display:flex;gap:2px;font:12px Segoe UI,Arial;color:${chu}">${tabs.map((t, i) =>
      `<div style="width:220px;padding:8px 12px;border-radius:8px 8px 0 0;background:${i === c ? the : 'transparent'};white-space:nowrap;overflow:hidden;text-overflow:ellipsis"><span style="display:inline-block;width:14px;height:14px;border-radius:3px;background:hsl(${i * 70 + 10},60%,50%);vertical-align:-2px;margin-right:6px"></span>${e(t)}</div>`).join('')}<div style="padding:6px 10px">+</div></div>
      <div style="background:${the};padding:6px 10px;display:flex;gap:10px;align-items:center;font:14px Segoe UI,Arial;color:${chu}"><span>←</span><span>→</span><span>⟳</span><div style="flex:1;background:${toi ? '#202124' : '#f1f3f4'};border-radius:16px;padding:6px 14px">${e(url)}</div><span>⋮</span></div>${giua}`;
  }
  return `<!doctype html><html><head><meta charset="utf-8"></head><body style="margin:0;height:100vh;display:flex;flex-direction:column;overflow:hidden;background:${heDieuHanh === 'mac' ? 'linear-gradient(135deg,#3a6db3,#c46aa8)' : '#000'}">${tren}<div style="flex:1;display:flex;flex-direction:column;min-height:0;${heDieuHanh === 'mac' ? 'margin:8px 40px 0;border-radius:10px;overflow:hidden;box-shadow:0 10px 40px #0008' : ''}">${giua}</div>${duoi}</body></html>`;
}

// ------------------------------------------------------------------ code
const MA = {
  python: ['import math', '', 'def tinh_tong(a, b):', '    """Trả về tổng hai số."""', '    return a + b', '', 'class HocSinh:', '    def __init__(self, ten, diem):', '        self.ten = ten', '        self.diem = diem', '', '    def xep_loai(self):', '        if self.diem >= 8:', '            return "Giỏi"', '        elif self.diem >= 6.5:', '            return "Khá"', '        return "Trung bình"', '', 'n = int(input())', 'for i in range(n):', '    print(tinh_tong(i, 2))'],
  cpp: ['#include <bits/stdc++.h>', 'using namespace std;', '', 'int tinhTong(int n) {', '    int s = 0;', '    for (int i = 1; i <= n; i++) s += i;', '    return s;', '}', '', 'int main() {', '    int n;', '    cin >> n;', '    vector<int> a(n);', '    for (auto &x : a) cin >> x;', '    sort(a.begin(), a.end());', '    cout << tinhTong(n) << endl;', '    printf("%d\\n", a[0]);', '    return 0;', '}'],
  js: ['const canvas = document.getElementById("c");', 'const ctx = canvas.getContext("2d");', '', 'function veHinh(x, y) {', '  ctx.fillStyle = "#e53935";', '  ctx.fillRect(x, y, 40, 40);', '}', '', 'let diem = 0;', 'const mang = [3, 1, 4, 1, 5];', 'for (const so of mang) {', '  diem += so;', '  console.log(so);', '}', 'export function tinh(a, b) {', '  return a * b;', '}'],
  minecraft: ['# minecraft_mod.py — bài 7: dựng nhà trong Minecraft bằng Python', 'from mcpi.minecraft import Minecraft', 'import time', '', 'mc = Minecraft.create()', 'pos = mc.player.getTilePos()', '', 'def xay_tuong(x, y, z, dai):', '    for i in range(dai):', '        mc.setBlock(x + i, y, z, 1)', '    return dai', '', 'class NgoiNha:', '    def __init__(self, rong):', '        self.rong = rong', '', 'print("Roblox và Minecraft đều có thể lập trình")', 'xay_tuong(pos.x, pos.y, pos.z, 10)'],
};
const TO_MAU = { kw: '#c586c0', fn: '#dcdcaa', str: '#ce9178', cm: '#6a9955', num: '#b5cea8', ty: '#4ec9b0' };
const TO_MAU_SANG = { kw: '#af00db', fn: '#795e26', str: '#a31515', cm: '#008000', num: '#098658', ty: '#267f99' };
function toMau(dong, m) {
  return e(dong)
    .replace(/(#.*|\/\/.*)$/g, `<span style="color:${m.cm}">$1</span>`)
    .replace(/(&quot;.*?&quot;)/g, `<span style="color:${m.str}">$1</span>`)
    .replace(/\b(import|from|def|return|class|if|elif|else|for|in|while|const|let|function|export|using|namespace|int|auto|include|void)\b/g, `<span style="color:${m.kw}">$1</span>`)
    .replace(/\b(\d+)\b/g, `<span style="color:${m.num}">$1</span>`);
}
function vscode({ ngonNgu = 'python', toi = true, terminal = true, tenFile = null, tabs = null }) {
  const m = toi ? TO_MAU : TO_MAU_SANG;
  const nen = toi ? '#1e1e1e' : '#ffffff', ben = toi ? '#252526' : '#f3f3f3', chu = toi ? '#d4d4d4' : '#1f1f1f';
  const file = tenFile || { python: 'main.py', cpp: 'bai1.cpp', js: 'game.js', minecraft: 'minecraft_mod.py' }[ngonNgu];
  const dong = MA[ngonNgu];
  return `<body style="margin:0;background:${nen};color:${chu};font:14px Menlo,Consolas,monospace;display:flex;flex-direction:column;height:100vh">
  <div style="height:30px;background:${toi ? '#3c3c3c' : '#dddddd'};display:flex;align-items:center;justify-content:center;font:12px Segoe UI,Arial">${e(file)} — du-an — Visual Studio Code</div>
  <div style="flex:1;display:flex;min-height:0"><div style="width:48px;background:${toi ? '#333' : '#2c2c2c'}"></div>
  <div style="width:230px;background:${ben};padding:8px;font:13px Segoe UI,Arial">EXPLORER<br>▾ DU-AN<br>${(tabs || [file, 'utils.py', 'README.md', 'test_bai.py']).map((f) => `&nbsp;&nbsp;${e(f)}<br>`).join('')}</div>
  <div style="flex:1;display:flex;flex-direction:column;min-width:0"><div style="background:${toi ? '#2d2d2d' : '#ececec'};padding:6px 10px;font:13px Segoe UI,Arial">${e(file)} ×&nbsp;&nbsp;&nbsp; utils.py</div>
  <pre style="margin:0;padding:8px 0;line-height:1.5;flex:1;overflow:hidden">${dong.map((d, i) => `<span style="color:#858585;display:inline-block;width:44px;text-align:right;margin-right:16px">${i + 1}</span>${toMau(d, m)}`).join('\n')}</pre>
  ${terminal ? `<div style="height:170px;border-top:1px solid #8885;padding:6px 12px;font:13px Menlo,monospace"><span style="font:12px Segoe UI,Arial">PROBLEMS&nbsp;&nbsp; OUTPUT&nbsp;&nbsp; <u>TERMINAL</u></span><br>PS C:\\du-an&gt; python ${e(file)}<br>5<br>2<br>3<br>4<br>PS C:\\du-an&gt; _</div>` : ''}</div></div>
  <div style="height:22px;background:#007acc;color:#fff;font:12px Segoe UI,Arial;padding:2px 10px">main ⟳  0 ⚠ 0   Ln 12, Col 8   UTF-8   ${ngonNgu === 'cpp' ? 'C++' : ngonNgu === 'js' ? 'JavaScript' : 'Python 3.12'}</div></body>`;
}
const terminal = ({ kieu = 'mac' }) => kieu === 'mac'
  ? `<body style="margin:0;background:#000;color:#e0e0e0;font:16px Menlo,monospace;padding:12px"><pre>hs@MacBook-Air ~ % cd bai-tap
hs@MacBook-Air bai-tap % ls -la
total 48
drwxr-xr-x  5 hs  staff  160 Nov 25 10:00 .
-rw-r--r--  1 hs  staff  512 Nov 25 10:00 bai1.cpp
-rw-r--r--  1 hs  staff  733 Nov 25 10:02 bai2.py
hs@MacBook-Air bai-tap % g++ bai1.cpp -o bai1 &amp;&amp; ./bai1
Nhap n: 5
Tong = 15
hs@MacBook-Air bai-tap % python3 bai2.py
Traceback (most recent call last):
  File "bai2.py", line 4, in &lt;module&gt;
    print(a[5])
IndexError: list index out of range
hs@MacBook-Air bai-tap % git status
On branch main
nothing to commit, working tree clean
hs@MacBook-Air bai-tap % _</pre></body>`
  : `<body style="margin:0;background:#012456;color:#eee;font:15px Consolas,monospace;padding:10px"><pre>Windows PowerShell
Copyright (C) Microsoft Corporation. All rights reserved.

PS C:\\Users\\hocsinh\\bai-tap&gt; dir

    Directory: C:\\Users\\hocsinh\\bai-tap

Mode                 LastWriteTime         Length Name
----                 -------------         ------ ----
-a----        25/11/2026   2:10 PM            512 bai1.cpp
-a----        25/11/2026   2:12 PM            733 bai2.py

PS C:\\Users\\hocsinh\\bai-tap&gt; python bai2.py
Nhap so: 7
7 la so nguyen to
PS C:\\Users\\hocsinh\\bai-tap&gt; g++ bai1.cpp -o bai1.exe
PS C:\\Users\\hocsinh\\bai-tap&gt; .\\bai1.exe
15
PS C:\\Users\\hocsinh\\bai-tap&gt; _</pre></body>`;
function scratch({ toi = false }) {
  const khoi = [['#ffbf00', 'khi bấm vào lá cờ xanh'], ['#4c97ff', 'đi 10 bước'], ['#4c97ff', 'xoay ↻ 15 độ'], ['#ffab19', 'lặp lại 10 lần'], ['#9966ff', 'nói Xin chào! trong 2 giây'], ['#cf63cf', 'phát âm thanh Meow'], ['#5cb1d6', 'nếu chạm vào cạnh thì bật lại'], ['#ff8c1a', 'đặt điểm thành 0']];
  return `<body style="margin:0;font:13px Helvetica,Arial;display:flex;flex-direction:column;height:100vh;background:${toi ? '#333' : '#e9f1fc'}">
  <div style="height:44px;background:#855cd6;color:#fff;display:flex;align-items:center;gap:20px;padding:0 14px;font-weight:bold"><span style="font-size:20px">Scratch</span><span>Tệp</span><span>Chỉnh sửa</span><span>Hướng dẫn</span><span>Dự án của em</span></div>
  <div style="flex:1;display:flex;min-height:0"><div style="width:60px;background:#fff;display:flex;flex-direction:column;gap:10px;padding-top:10px;align-items:center">${['#4c97ff', '#9966ff', '#cf63cf', '#ffbf00', '#ffab19', '#5cb1d6', '#59c059', '#ff8c1a', '#ff6680'].map((c) => `<div style="width:20px;height:20px;border-radius:50%;background:${c}"></div>`).join('')}</div>
  <div style="width:250px;background:#f9f9f9;padding:10px;border-right:1px solid #ddd">${khoi.map(([c, t]) => `<div style="background:${c};color:#fff;border-radius:6px;padding:8px;margin:6px 0">${e(t)}</div>`).join('')}</div>
  <div style="flex:1;background:#f9f9f9 radial-gradient(#ddd 1px,transparent 1px) 0 0/20px 20px;padding:40px">${khoi.slice(0, 6).map(([c, t], i) => `<div style="background:${c};color:#fff;border-radius:6px;padding:9px 12px;margin:0 0 2px ${i > 3 ? 30 : 0}px;width:240px;font-weight:bold">${e(t)}</div>`).join('')}</div>
  <div style="width:480px;padding:8px"><div style="height:360px;background:#fff;border:1px solid #ccc;border-radius:6px;position:relative"><div style="position:absolute;left:190px;top:130px;width:90px;height:90px;border-radius:40%;background:#ffab19"></div></div>
  <div style="margin-top:8px;background:#fff;border:1px solid #ccc;border-radius:6px;height:160px;padding:8px">Nhân vật: Sprite1 &nbsp; x 0 &nbsp; y 0</div></div></div></body>`;
}
const thonny = () => `<body style="margin:0;font:14px Segoe UI,Arial;background:#f0f0f0;display:flex;flex-direction:column;height:100vh">
  <div style="padding:4px 8px;border-bottom:1px solid #ccc">File Edit View Run Tools Help</div><div style="padding:6px;display:flex;gap:8px">${lap(8, (i) => `<div style="width:30px;height:30px;background:${['#4caf50', '#2196f3', '#f44336', '#ff9800'][i % 4]};border-radius:4px"></div>`)}</div>
  <div style="flex:1;background:#fff;margin:0 6px;border:1px solid #ccc"><div style="background:#e8e8e8;padding:4px 10px">bai_tap_3.py ×</div><pre style="margin:0;padding:6px;font:15px Consolas,monospace;line-height:1.45">${MA.python.map((d, i) => `<span style="color:#999">${String(i + 1).padStart(3)}</span>  ${toMau(d, TO_MAU_SANG)}`).join('\n')}</pre></div>
  <div style="height:180px;background:#fff;margin:6px;border:1px solid #ccc;font:14px Consolas,monospace;padding:6px">Shell ×<br>&gt;&gt;&gt; %Run bai_tap_3.py<br>  3<br>  2<br>  3<br>&gt;&gt;&gt; </div></body>`;
const devcpp = () => `<body style="margin:0;font:13px Tahoma,Arial;background:#ece9d8;display:flex;flex-direction:column;height:100vh">
  <div style="padding:3px 8px">File Edit Search View Project Execute Tools Window Help</div><div style="padding:4px;display:flex;gap:4px;border-bottom:1px solid #aaa">${lap(14, (i) => `<div style="width:22px;height:22px;background:hsl(${i * 25},50%,60%)"></div>`)}</div>
  <div style="flex:1;display:flex;min-height:0"><div style="width:200px;background:#fff;border-right:1px solid #aaa;padding:6px">Project Classes Debug<br>▸ bai1.cpp</div>
  <div style="flex:1;background:#fff"><div style="background:#ddd;padding:3px 8px">bai1.cpp</div><pre style="margin:0;padding:6px;font:15px Consolas,monospace;line-height:1.4">${MA.cpp.map((d, i) => `<span style="color:#888;background:#eee">${String(i + 1).padStart(3)} </span> ${toMau(d, TO_MAU_SANG)}`).join('\n')}</pre></div></div>
  <div style="height:150px;background:#fff;border-top:2px solid #aaa;padding:6px;font:13px Consolas">Compiler (2)  Resources  Compile Log  Debug  Find Results<br>Compiling single file...<br>- Filename: C:\\Users\\hs\\bai1.cpp<br>- Compiler Name: TDM-GCC 4.9.2 64-bit Release<br>Compilation results...<br>- Errors: 0<br>- Warnings: 0</div></body>`;
const replit = () => `<body style="margin:0;background:#0e1525;color:#f5f9fc;font:14px Arial;display:flex;flex-direction:column;height:100vh">
  <div style="height:48px;display:flex;align-items:center;gap:14px;padding:0 14px;background:#1c2333"><b>replit</b><span>bai-tap-python</span><span style="margin-left:auto;background:#0053a6;padding:6px 18px;border-radius:6px">▶ Run</span></div>
  <div style="flex:1;display:flex;min-height:0"><div style="width:220px;padding:10px;background:#1c2333">Files<br>📄 main.py<br>📄 data.txt</div>
  <pre style="flex:1;margin:0;padding:10px;font:14px Menlo,monospace;line-height:1.5">${MA.python.map((d, i) => `<span style="color:#5f6b7a">${String(i + 1).padStart(3)}</span>  ${toMau(d, TO_MAU)}`).join('\n')}</pre>
  <div style="width:420px;background:#1c2333;padding:10px;font:14px Menlo,monospace">Console  Shell<br><br>5<br>2<br>3<br>4<br>5<br>6<br>&gt; _</div></div></body>`;

// ------------------------------------------------------------------ web học code (từ file trong repo, không chạy script)
const CSS_HOC = fs.readFileSync(path.join(WWW_HOC, 'app.css'), 'utf8');
const CSS_PL = fs.readFileSync(path.join(WWW_HOC, 'phieu-luu.css'), 'utf8');
function trangHoc(file, thuongHieu, toi) {
  let h = fs.readFileSync(path.join(WWW_HOC, file), 'utf8');
  h = h.replace(/\{\{THUONG_HIEU\}\}/g, thuongHieu).replace(/<script[\s\S]*?<\/script>/g, '')
    .replace(/<link[^>]*fonts[^>]*>/g, '').replace('<link rel="stylesheet" href="app.css">', `<style>${CSS_HOC}</style>`)
    .replace('<link rel="stylesheet" href="phieu-luu.css">', `<style>${CSS_PL}</style>`)
    .replace('<html lang="vi">', `<html lang="vi" data-theme="${toi ? 'dark' : 'light'}">`);
  return h;
}
// Điền nội dung tĩnh vào trang học code (chạy trong trang bằng DOM API, không innerHTML).
function dienBai() {
  const dat = (id, t) => { const x = document.getElementById(id); if (x) x.textContent = t; };
  const de = document.getElementById('de-bai');
  if (de) {
    for (const [tag, t] of [['h2', 'Bài 12. Tổng các số chẵn'], ['p', 'Cho số nguyên dương n (1 ≤ n ≤ 10^6). Hãy tính tổng các số chẵn từ 1 đến n.'],
      ['h3', 'Dữ liệu vào'], ['p', 'Một dòng chứa số nguyên n.'], ['h3', 'Kết quả'], ['p', 'In ra một số là tổng các số chẵn.'], ['h3', 'Ví dụ'], ['pre', 'Đầu vào: 10\nKết quả: 30']]) {
      const x = document.createElement(tag); x.textContent = t; de.append(x);
    }
  }
  const vc = document.getElementById('vung-code');
  if (vc) { const p = document.createElement('pre'); p.style.cssText = 'margin:0;padding:12px;font:15px JetBrains Mono,Menlo,monospace;line-height:1.5'; p.textContent = 'n = int(input())\ntong = 0\nfor i in range(2, n + 1, 2):\n    tong += i\nprint(tong)\n'; vc.append(p); }
  dat('o-dau-vao', '10'); dat('o-mong-doi', '30'); dat('trang-thai', 'Chưa nộp'); dat('nguoi-dung', 'Nguyễn Minh Anh');
  const sel = document.getElementById('chon-bai'); if (sel) { const o = document.createElement('option'); o.textContent = 'Bài 12. Tổng các số chẵn'; sel.append(o); }
  const chip = document.getElementById('chip-test'); if (chip) for (let i = 1; i <= 4; i++) { const b = document.createElement('span'); b.className = 'chip'; b.textContent = `Test ${i}`; chip.append(b); }
  const nv = document.getElementById('nhiem-vu'); if (nv) { for (const t of ['Đưa Robo tới ngôi sao ⭐', 'Dùng vòng lặp để đi ít lệnh nhất.', 'Lệnh: di_thang(), re_trai(), re_phai(), nhat()']) { const p = document.createElement('p'); p.textContent = t; nv.append(p); } }
  const cv = document.getElementById('ban-do');
  if (cv) {
    cv.width = 560; cv.height = 400; const x = cv.getContext('2d');
    for (let r = 0; r < 8; r++) for (let c = 0; c < 11; c++) { x.fillStyle = (r + c) % 2 ? '#cfe8c9' : '#bfe0b8'; x.fillRect(c * 50, r * 50, 50, 50); }
    x.fillStyle = '#795548'; for (const [r, c] of [[2, 3], [3, 3], [4, 3], [5, 6], [5, 7], [1, 8]]) x.fillRect(c * 50, r * 50, 50, 50);
    x.fillStyle = '#1976d2'; x.fillRect(58, 308, 34, 34); x.fillStyle = '#fff'; x.fillRect(66, 316, 6, 6); x.fillRect(78, 316, 6, 6);
    x.fillStyle = '#ffc107'; x.font = '36px serif'; x.fillText('★', 460, 90);
  }
  const ml = document.getElementById('ma-lenh') || document.querySelector('.pl-cot.phai .bang:last-child');
  if (ml && !vc) { const p = document.createElement('pre'); p.style.cssText = 'margin:0;padding:12px;font:15px Menlo,monospace'; p.textContent = 'for i in range(3):\n    di_thang()\nre_trai()\nwhile not thay_sao():\n    di_thang()\nnhat()'; ml.append(p); }
}

function hocCodeTuLam({ toi = false, thuongHieu = 'CodeDream' }) {
  const n = toi ? '#0f172a' : '#f9fafb', t = toi ? '#1e293b' : '#fff', c = toi ? '#e2e8f0' : '#111827';
  return `<body style="margin:0;background:${n};color:${c};font:15px Arial;display:flex;flex-direction:column;height:100vh">
  <div style="height:56px;background:${t};display:flex;align-items:center;gap:16px;padding:0 18px;border-bottom:1px solid #8883"><b style="font-size:20px;color:#2563eb">🤖 ${e(thuongHieu)}</b><span>Khoá học</span><span>Bài tập</span><span>Robo phiêu lưu</span><span style="margin-left:auto">Nguyễn Minh Anh</span></div>
  <div style="padding:28px 40px"><h1>Khoá học của em</h1><div style="display:grid;grid-template-columns:repeat(3,1fr);gap:18px">${['Python cơ bản', 'C++ thi học sinh giỏi', 'Scratch sáng tạo', 'Thuật toán 1', 'JavaScript web', 'SQL nhập môn'].map((k, i) => `<div style="background:${t};border-radius:12px;padding:18px;border:1px solid #8883"><div style="height:90px;border-radius:8px;background:hsl(${i * 50 + 200},60%,${toi ? 30 : 85}%)"></div><h3>${e(k)}</h3><div style="height:8px;background:#8883;border-radius:4px"><div style="width:${20 + i * 12}%;height:8px;background:#22c55e;border-radius:4px"></div></div><p>${8 + i * 3} / 40 bài · Tiếp tục học →</p></div>`).join('')}</div></div></body>`;
}

// ------------------------------------------------------------------ tài liệu
const doan = ['Vòng lặp for dùng để lặp qua các phần tử của một dãy. Mỗi lần lặp, biến đếm nhận giá trị kế tiếp và thân vòng lặp được thực hiện một lần.',
  'Khi viết chương trình, học sinh cần chú ý thụt lề đúng, đặt tên biến rõ ràng và kiểm tra lại kết quả với nhiều bộ dữ liệu khác nhau.',
  'Thuật toán sắp xếp nổi bọt so sánh từng cặp phần tử kề nhau và đổi chỗ nếu chúng sai thứ tự. Độ phức tạp của thuật toán là O(n²).',
  'Trong lịch sử, máy tính điện tử đầu tiên ra đời vào giữa thế kỷ 20 và chiếm cả một căn phòng lớn. Ngày nay, điện thoại trong túi mạnh hơn hàng nghìn lần.'];
const googleDoc = ({ chuDe = 'Bài 5: Vòng lặp trong Python', them = '' }) => `<body style="margin:0;background:#f8f9fa;font:15px Arial">
  <div style="background:#fff;padding:8px 16px;border-bottom:1px solid #ddd"><b style="font-size:18px">${e(chuDe)}</b><br><span style="font-size:13px;color:#555">Tệp  Chỉnh sửa  Xem  Chèn  Định dạng  Công cụ  Tiện ích</span></div>
  <div style="background:#edf2fa;padding:6px 16px;font-size:13px">↶ ↷ 🖨  100%  Văn bản thường  Arial  11  B I U</div>
  <div style="max-width:816px;margin:16px auto;background:#fff;padding:60px 72px;min-height:900px;box-shadow:0 1px 3px #0003;font:15px Georgia,serif;line-height:1.6">
  <h1 style="font-family:Arial">${e(chuDe)}</h1>${them}${lap(4, (i) => `<p>${e(doan[i % 4])} ${e(doan[(i + 1) % 4])}</p>`)}<h2>Bài tập</h2><ol><li>Tính tổng các số chẵn từ 1 đến n.</li><li>In bảng cửu chương.</li></ol></div></body>`;
const slide = ({ toi = false, tieuDe = 'Chương 3: Biến và kiểu dữ liệu' }) => `<body style="margin:0;background:${toi ? '#1f1f1f' : '#e6e6e6'};font:14px Segoe UI,Arial;display:flex;flex-direction:column;height:100vh">
  <div style="background:#b7472a;color:#fff;padding:6px 14px">Tệp  Trang đầu  Chèn  Thiết kế  Chuyển tiếp  Hoạt hình  Trình chiếu &nbsp;&nbsp;&nbsp; bai-giang-tin-hoc-7.pptx</div>
  <div style="flex:1;display:flex;min-height:0"><div style="width:200px;padding:10px;display:flex;flex-direction:column;gap:10px">${lap(5, (i) => `<div style="height:96px;background:#fff;border:${i === 1 ? '3px solid #b7472a' : '1px solid #bbb'}"></div>`)}</div>
  <div style="flex:1;display:flex;align-items:center;justify-content:center"><div style="width:86%;aspect-ratio:16/9;background:${toi ? '#fff' : 'linear-gradient(#fff,#eef4ff)'};box-shadow:0 2px 8px #0004;padding:48px;box-sizing:border-box;font-family:Calibri,Arial">
  <h1 style="color:#1f3864;font-size:44px;margin:0 0 24px">${e(tieuDe)}</h1><ul style="font-size:26px;line-height:1.6"><li>Biến là tên gọi của một vùng nhớ</li><li>Kiểu dữ liệu: số nguyên, số thực, xâu, logic</li><li>Phép gán: x = 5</li><li>Ví dụ: tuoi = 13, ten = "An"</li></ul></div></div></div></body>`;
const wiki = ({ tieuDe = 'Thuật toán', them = '' }) => `<body style="margin:0;font:15px sans-serif;background:#fff;color:#202122">
  <div style="display:flex;align-items:center;gap:20px;padding:10px 24px;border-bottom:1px solid #ddd"><b style="font:22px Georgia,serif">WikipediA</b><div style="flex:1;max-width:500px;border:1px solid #a2a9b1;padding:6px 10px">Tìm kiếm Wikipedia</div></div>
  <div style="display:flex"><div style="width:180px;padding:20px;font-size:13px;color:#36c">Trang Chính<br>Nội dung chọn lọc<br>Bài viết ngẫu nhiên<br>Thay đổi gần đây</div>
  <div style="flex:1;padding:20px 40px;max-width:960px"><h1 style="font:30px Georgia,serif;border-bottom:1px solid #a2a9b1">${e(tieuDe)}</h1>${them}${lap(5, (i) => `<p style="line-height:1.6">${e(doan[i % 4])} ${e(doan[(i + 2) % 4])}</p>`)}</div></div></body>`;
const pdf = () => `<body style="margin:0;background:#525659;font:13px Arial;display:flex;flex-direction:column;height:100vh">
  <div style="background:#323639;color:#fff;padding:10px 16px;display:flex;gap:20px">☰ <span>sach-giao-khoa-tin-hoc-8.pdf</span><span style="margin-left:auto">12 / 148 &nbsp; − 100% +</span></div>
  <div style="flex:1;overflow:hidden;padding:20px"><div style="width:720px;margin:auto;background:#fff;padding:60px;font:16px 'Times New Roman',serif;line-height:1.55"><h2>BÀI 4. CẤU TRÚC LẶP</h2><p><b>1. Mục tiêu</b></p>${lap(5, (i) => `<p>${e(doan[(i + 1) % 4])}</p>`)}</div></div></body>`;
const hopVideo = ({ ten = 'Google Meet' }) => `<body style="margin:0;background:#202124;color:#fff;font:14px Arial;display:flex;flex-direction:column;height:100vh">
  <div style="flex:1;display:grid;grid-template-columns:repeat(3,1fr);gap:8px;padding:12px">${TEN.slice(0, 6).map((t, i) => `<div style="background:#3c4043;border-radius:10px;position:relative;display:flex;align-items:center;justify-content:center"><div style="width:96px;height:96px;border-radius:50%;background:hsl(${i * 60},45%,50%);display:flex;align-items:center;justify-content:center;font-size:40px">${e(t[0])}</div><span style="position:absolute;left:12px;bottom:10px">${e(t)}</span></div>`).join('')}</div>
  <div style="height:72px;display:flex;align-items:center;gap:14px;justify-content:center"><span style="position:absolute;left:20px">14:32 | Lớp Tin học 7A - ${e(ten)}</span>${['🎤', '📷', '🖐', '🖥', '⋮'].map((x) => `<div style="width:48px;height:48px;border-radius:50%;background:#3c4043;display:flex;align-items:center;justify-content:center">${x}</div>`).join('')}<div style="width:64px;height:44px;border-radius:22px;background:#ea4335"></div></div></body>`;
const baiBao = ({ tieuDe, noiDung }) => `<body style="margin:0;background:#fff;font:17px Georgia,serif;color:#222">
  <div style="border-bottom:3px solid #9f224e;padding:12px 40px;display:flex;gap:24px;font:15px Arial"><b style="color:#9f224e;font-size:24px">Báo Giáo Dục</b><span>Thời sự</span><span>Giáo dục</span><span>Công nghệ</span><span>Sức khoẻ</span></div>
  <div style="max-width:760px;margin:30px auto"><p style="font:13px Arial;color:#888">Thứ tư, 25/11/2026</p><h1 style="font:34px Arial">${e(tieuDe)}</h1>${noiDung.map((p) => `<p style="line-height:1.7">${e(p)}</p>`).join('')}<div style="height:280px;background:linear-gradient(135deg,#a3bcd6,#e8d8c4);margin:16px 0"></div><p style="line-height:1.7">${e(doan[1])}</p></div></body>`;

// ------------------------------------------------------------------ trò chơi
const canvas = (ve) => `<body style="margin:0;overflow:hidden;background:#000"><canvas id="c"></canvas><script>{const c=document.getElementById('c');c.width=innerWidth;c.height=innerHeight;const W=c.width,H=c.height,x=c.getContext('2d');let s=3;const r=()=>((s=(s*16807)%2147483647)/2147483647);${ve}}</script></body>`;
const gamePlatformer = (bien) => canvas(`const g=x.createLinearGradient(0,0,0,H);g.addColorStop(0,'${bien ? '#1a1446' : '#4aa8ff'}');g.addColorStop(1,'${bien ? '#6b3fa0' : '#bfe6ff'}');x.fillStyle=g;x.fillRect(0,0,W,H);
for(let i=0;i<8;i++){x.fillStyle='rgba(255,255,255,.7)';x.beginPath();x.ellipse(r()*W,r()*H*.4,60,22,0,0,7);x.fill();}
x.fillStyle='#3c9a3c';x.fillRect(0,H*.75,W,H*.25);for(let i=0;i<W/32;i++){x.fillStyle=['#8b5a2b','#6b8e23','#777'][i%3];x.fillRect(i*32,H*.75-32,32,32);}
for(let k=0;k<4;k++){const px=200+k*W/4,py=H*.5-r()*120;x.fillStyle='#a0522d';x.fillRect(px,py,160,24);}
x.fillStyle='#e53935';x.fillRect(W*.25,H*.75-90,40,58);x.fillStyle='#ffd54f';x.beginPath();x.arc(W*.25+20,H*.75-100,18,0,7);x.fill();
for(let i=0;i<7;i++){x.fillStyle='#ffeb3b';x.beginPath();x.arc(W*.4+i*70,H*.45,13,0,7);x.fill();}
x.fillStyle='#43a047';x.beginPath();x.arc(W*.7,H*.75-50,40,Math.PI,0);x.fill();x.fillStyle='#000';x.fillRect(W*.7-15,H*.75-70,8,8);x.fillRect(W*.7+8,H*.75-70,8,8);
x.fillStyle='rgba(0,0,0,.5)';x.fillRect(20,20,300,80);x.fillStyle='#fff';x.font='bold 30px sans-serif';x.fillText('SCORE 12450',36,55);x.fillText('❤❤❤  WORLD 1-3',36,90);
x.fillText('⏱ 245',W-160,55);`);
const gameKhoi = (dem) => canvas(`x.fillStyle='${dem ? '#0b1030' : '#87ceeb'}';x.fillRect(0,0,W,H);
const B=Math.round(W/40);for(let r2=0;r2<14;r2++)for(let k=0;k<41;k++){const h=Math.round(Math.sin(k/4)*2),y=H*.5+r2*B-h*B;x.fillStyle=r2<1?'#5b8c32':r2<4?'#866043':(r2*k)%7==0?'#3b3bff':'#7a7a7a';x.fillRect(k*B,y,B,B);x.strokeStyle='rgba(0,0,0,.25)';x.strokeRect(k*B,y,B,B);}
x.fillStyle='#4a2f1a';x.fillRect(W*.55,H*.2,B,H*.3);x.fillStyle='#2f6f1f';x.fillRect(W*.55-2*B,H*.1,5*B,3*B);
x.strokeStyle='#fff';x.lineWidth=3;x.beginPath();x.moveTo(W/2-10,H/2);x.lineTo(W/2+10,H/2);x.moveTo(W/2,H/2-10);x.lineTo(W/2,H/2+10);x.stroke();
for(let i=0;i<9;i++){x.fillStyle='rgba(0,0,0,.5)';x.fillRect(W/2-180+i*40,H-60,38,38);x.strokeStyle='#ccc';x.strokeRect(W/2-180+i*40,H-60,38,38);x.fillStyle=['#866043','#7a7a7a','#5b8c32','#c8a464','#333'][i%5];x.fillRect(W/2-172+i*40,H-52,22,22);}
x.font='18px sans-serif';for(let i=0;i<10;i++){x.fillStyle='#e53935';x.fillText('♥',W/2-180+i*18,H-70);}`);
const gameWebgl = () => `<body style="margin:0;overflow:hidden;background:#000"><canvas id="c"></canvas><script>{const c=document.getElementById('c');c.width=innerWidth;c.height=innerHeight;
const g=c.getContext('webgl');const vs='attribute vec3 p;attribute vec3 m;varying vec3 v;void main(){v=m;gl_Position=vec4(p.xy/(1.0+p.z*0.6),p.z*0.1,1.0);}';
const fs='precision mediump float;varying vec3 v;void main(){gl_FragColor=vec4(v,1.0);}';
function sh(t,s){const o=g.createShader(t);g.shaderSource(o,s);g.compileShader(o);return o;}const pr=g.createProgram();g.attachShader(pr,sh(g.VERTEX_SHADER,vs));g.attachShader(pr,sh(g.FRAGMENT_SHADER,fs));g.linkProgram(pr);g.useProgram(pr);
const d=[];let s=5;const r=()=>((s=(s*16807)%2147483647)/2147483647);
const tri=(a,b,cc,col)=>{for(const q of [a,b,cc])d.push(...q,...col);};
tri([-1,1,0],[1,1,0],[-1,-0.1,0],[0.35,0.6,0.95]);tri([1,1,0],[1,-0.1,0],[-1,-0.1,0],[0.5,0.75,1]);
for(let i=-10;i<10;i++)for(let j=0;j<8;j++){const x0=i*0.2,z0=j*0.25,y0=-0.1-0.9/(1+j*0.4);const h=r()*0.05;const col=[0.15+r()*0.2,0.45+r()*0.3,0.15];tri([x0,y0+h,z0],[x0+0.2,y0,z0],[x0,y0-0.15,z0],col);tri([x0+0.2,y0,z0],[x0+0.2,y0-0.15,z0],[x0,y0-0.15,z0],col.map(v=>v*0.8));}
for(let k=0;k<6;k++){const x0=-0.8+k*0.3,y0=-0.3,w=0.08;const col=[0.8,0.2+k*0.1,0.2];tri([x0,y0,0.5],[x0+w,y0,0.5],[x0,y0+w*3,0.5],col);tri([x0+w,y0,0.5],[x0+w,y0+w*3,0.5],[x0,y0+w*3,0.5],col);}
const b=g.createBuffer();g.bindBuffer(g.ARRAY_BUFFER,b);g.bufferData(g.ARRAY_BUFFER,new Float32Array(d),g.STATIC_DRAW);
const P=g.getAttribLocation(pr,'p'),M=g.getAttribLocation(pr,'m');g.enableVertexAttribArray(P);g.enableVertexAttribArray(M);g.vertexAttribPointer(P,3,g.FLOAT,false,24,0);g.vertexAttribPointer(M,3,g.FLOAT,false,24,12);
g.viewport(0,0,c.width,c.height);g.clearColor(0,0,0,1);g.clear(g.COLOR_BUFFER_BIT);g.drawArrays(g.TRIANGLES,0,d.length/6);}</script>
<div style="position:fixed;left:20px;top:16px;color:#fff;font:bold 22px sans-serif;text-shadow:0 2px 4px #000">HP ████████░░ 82%<br>Đạn 24 / 120</div><div style="position:fixed;right:20px;top:16px;width:180px;height:180px;border-radius:50%;background:#0008;border:2px solid #fff"></div>
<div style="position:fixed;left:50%;top:50%;color:#fff;font:24px sans-serif">+</div></body>`;
const gameDua = () => canvas(`x.fillStyle='#4caf50';x.fillRect(0,0,W,H);x.fillStyle='#555';x.fillRect(W*.3,0,W*.4,H);x.fillStyle='#fff';for(let i=0;i<12;i++)x.fillRect(W/2-5,i*90,10,50);
for(const [px,py,col] of [[W*.42,H*.7,'#e53935'],[W*.55,H*.35,'#1e88e5'],[W*.36,H*.15,'#fdd835']]){x.fillStyle=col;x.fillRect(px,py,60,110);x.fillStyle='#222';x.fillRect(px+8,py+18,44,24);}
for(let i=0;i<10;i++){x.fillStyle='#2e7d32';x.beginPath();x.arc(r()*W*.25,r()*H,30,0,7);x.fill();x.beginPath();x.arc(W*.75+r()*W*.25,r()*H,30,0,7);x.fill();}
x.fillStyle='rgba(0,0,0,.6)';x.fillRect(20,20,260,100);x.fillStyle='#fff';x.font='bold 28px sans-serif';x.fillText('LAP 2/3',36,58);x.fillText('1st  01:24.53',36,100);x.font='bold 64px sans-serif';x.fillText('186 km/h',W-340,H-40);`);
const gameXepHinh = () => canvas(`x.fillStyle='#3b1f5c';x.fillRect(0,0,W,H);const N=8,S=Math.min(W,H)*0.1,ox=W/2-N*S/2,oy=H/2-N*S/2+20;
for(let i=0;i<N;i++)for(let j=0;j<N;j++){x.fillStyle='rgba(255,255,255,.12)';x.fillRect(ox+i*S,oy+j*S,S-2,S-2);x.fillStyle=['#e53935','#fdd835','#43a047','#1e88e5','#8e24aa','#fb8c00'][Math.floor(r()*6)];x.beginPath();x.arc(ox+i*S+S/2,oy+j*S+S/2,S*0.38,0,7);x.fill();x.fillStyle='rgba(255,255,255,.5)';x.beginPath();x.arc(ox+i*S+S*0.38,oy+j*S+S*0.36,S*0.1,0,7);x.fill();}
x.fillStyle='#fff';x.font='bold 34px sans-serif';x.fillText('Màn 47',40,60);x.fillText('Điểm: 38 200',40,110);x.fillText('Lượt: 12',W-220,60);x.fillStyle='#ffd54f';x.fillText('★ ★ ☆',W-220,110);`);
const robloxTrang = () => `<body style="margin:0;background:#232527;color:#fff;font:15px 'Builder Sans',Arial">
  <div style="height:48px;background:#191b1d;display:flex;align-items:center;gap:22px;padding:0 20px"><b style="font-size:22px;letter-spacing:2px">ROBLOX</b><span>Charts</span><span>Marketplace</span><span>Create</span><span>Robux</span><div style="flex:1;max-width:420px;background:#393b3d;border-radius:8px;padding:7px 12px;color:#aaa">Search</div></div>
  <div style="padding:20px 40px"><h2>Continue</h2><div style="display:flex;gap:16px">${['Blox Fruits', 'Brookhaven RP', 'Adopt Me!', 'Tower of Hell', 'Murder Mystery 2', 'Doors'].map((t, i) => `<div style="width:170px"><div style="height:170px;border-radius:8px;background:linear-gradient(${i * 60}deg,hsl(${i * 55},70%,45%),hsl(${i * 55 + 80},70%,35%))"></div><b>${e(t)}</b><br><span style="color:#aaa">👍 ${88 + i}%  👤 ${(i + 1) * 31}K</span></div>`).join('')}</div>
  <h2>Recommended For You</h2><div style="display:flex;gap:16px">${lap(6, (i) => `<div style="width:170px;height:170px;border-radius:8px;background:hsl(${i * 40 + 20},60%,40%)"></div>`)}</div></div></body>`;
const moba = ({ ten = 'Liên Quân Mobile' }) => canvas(`x.fillStyle='#2e4d2a';x.fillRect(0,0,W,H);for(let i=0;i<60;i++){x.fillStyle=r()<.5?'#3d6b35':'#24401f';x.beginPath();x.arc(r()*W,r()*H,20+r()*60,0,7);x.fill();}
x.strokeStyle='#c2b280';x.lineWidth=60;x.beginPath();x.moveTo(0,H);x.lineTo(W,0);x.stroke();x.fillStyle='#1565c0';x.beginPath();x.arc(W*.15,H*.8,40,0,7);x.fill();x.fillStyle='#c62828';x.beginPath();x.arc(W*.85,H*.2,40,0,7);x.fill();
for(let i=0;i<6;i++){x.fillStyle=i<3?'#42a5f5':'#ef5350';x.beginPath();x.arc(W*.4+i*40,H*.5-i*20,16,0,7);x.fill();x.fillStyle='#4caf50';x.fillRect(W*.4+i*40-20,H*.5-i*20-30,40,6);}
x.fillStyle='rgba(0,0,0,.55)';x.fillRect(0,0,W,44);x.fillStyle='#fff';x.font='bold 22px sans-serif';x.fillText('${ten}   ⚔ 12 - 9   ⏱ 08:42   💰 4.320',20,30);
x.fillStyle='rgba(0,0,0,.5)';x.fillRect(10,60,200,200);for(let i=0;i<4;i++){x.fillStyle='rgba(255,255,255,.25)';x.beginPath();x.arc(W-90-i*95,H-90+(i%2)*30,i?38:70,0,7);x.fill();}
x.fillStyle='rgba(255,255,255,.2)';x.beginPath();x.arc(140,H-140,90,0,7);x.fill();`);
const poki = ({ ten = 'Poki' }) => `<body style="margin:0;background:#bce7ff;font:15px Arial">
  <div style="display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:14px;padding:16px">
  <div style="grid-column:span 2;background:#fff;border-radius:16px;padding:16px;font:bold 34px Arial;color:#002b50">${e(ten)}<br><span style="font:14px Arial">Trò chơi miễn phí 🎮 🔍</span></div>
  ${lap(34, (i) => `<div style="aspect-ratio:1;border-radius:16px;background:linear-gradient(${i * 37}deg,hsl(${i * 29},75%,55%),hsl(${i * 29 + 60},75%,45%));box-shadow:0 4px 8px #0002;${i % 9 === 0 ? 'grid-column:span 2;grid-row:span 2' : ''}"></div>`)}</div></body>`;
const freeFire = () => canvas(`const g=x.createLinearGradient(0,0,0,H);g.addColorStop(0,'#f4c27a');g.addColorStop(.5,'#d9905a');g.addColorStop(.5,'#8a6a42');g.addColorStop(1,'#5a4428');x.fillStyle=g;x.fillRect(0,0,W,H);
for(let i=0;i<14;i++){x.fillStyle=r()<.5?'#6d5a3a':'#9c8058';const w=60+r()*180,h=40+r()*160;x.fillRect(r()*W,H*.5-h,w,h);}
x.fillStyle='#2d3436';x.fillRect(W*.42,H*.45,180,240);x.fillStyle='#e17055';x.fillRect(W*.46,H*.33,70,90);
x.fillStyle='rgba(0,0,0,.5)';x.fillRect(W-260,10,250,250);x.fillStyle='#fff';x.font='bold 22px sans-serif';x.fillText('FREE FIRE  👤 37 còn sống  ☠ 4',W/2-200,36);
x.fillStyle='#fff';x.font='bold 26px sans-serif';x.fillText('M4A1  30 / 90',W/2-80,H-40);for(let i=0;i<5;i++){x.fillStyle='rgba(255,255,255,.25)';x.beginPath();x.arc(W-110-(i%3)*110,H-110-Math.floor(i/3)*110,45,0,7);x.fill();}`);

// ------------------------------------------------------------------ video
const youtube = ({ toi = true, toanManHinh = false }) => toanManHinh
  ? `<body style="margin:0;background:#000;color:#fff;font:15px Arial;overflow:hidden"><div style="position:absolute;inset:0;background:radial-gradient(circle at 30% 40%,#ffb74d,#e65100 30%,#311b92 70%,#000)"></div>
    <div style="position:absolute;left:30%;top:42%;width:120px;height:200px;background:#263238;border-radius:60px 60px 10px 10px"></div><div style="position:absolute;left:58%;top:50%;width:160px;height:160px;background:#fdd835;border-radius:50%"></div>
    <div style="position:absolute;left:0;right:0;bottom:0;padding:14px 20px;background:linear-gradient(transparent,#000c)"><div style="height:5px;background:#fff5"><div style="width:58%;height:5px;background:#f00"></div></div><div style="margin-top:10px">▶ ⏭ 🔊 &nbsp; 14:12 / 24:30 &nbsp;&nbsp; Tập 7 - Hành trình phiêu lưu</div></div></body>`
  : `<body style="margin:0;background:${toi ? '#0f0f0f' : '#fff'};color:${toi ? '#fff' : '#0f0f0f'};font:14px Roboto,Arial">
  <div style="height:56px;display:flex;align-items:center;padding:0 16px;gap:16px"><b style="font-size:20px"><span style="color:#f00">▶</span> YouTube</b><div style="flex:1;max-width:600px;margin:auto;border:1px solid #8885;border-radius:20px;padding:8px 14px">Tìm kiếm</div></div>
  <div style="display:flex;gap:24px;padding:0 24px"><div style="flex:1"><div style="aspect-ratio:16/9;background:linear-gradient(135deg,#7b1fa2,#ff7043);position:relative;border-radius:12px;overflow:hidden"><div style="position:absolute;left:20%;top:30%;width:30%;height:50%;background:#ffd54f;border-radius:50%"></div>
  <div style="position:absolute;left:0;right:0;bottom:0;height:5px;background:#555"><div style="width:35%;height:5px;background:#f00"></div></div><div style="position:absolute;bottom:12px;left:12px;color:#fff">▶ ⏭ 🔊 4:12 / 12:30</div></div>
  <h2>Top 10 pha xử lý hay nhất tuần | Highlights</h2><p style="color:#888">1,2 Tr lượt xem · 2 ngày trước</p></div>
  <div style="width:400px">${lap(7, (i) => `<div style="display:flex;gap:8px;margin-bottom:10px"><div style="width:168px;height:94px;flex:none;background:hsl(${i * 50},60%,40%);border-radius:8px"></div><div><b>Video đề xuất ${i + 1}: thử thách vui</b><br><span style="color:#888">Kênh ABC · ${i + 2}00N lượt xem</span></div></div>`)}</div></div></body>`;
const youtubeLuoi = () => `<body style="margin:0;background:#fff;color:#0f0f0f;font:14px Roboto,Arial"><div style="height:56px;display:flex;align-items:center;padding:0 16px;gap:16px"><b style="font-size:20px"><span style="color:#f00">▶</span> YouTube</b><div style="flex:1;max-width:600px;margin:auto;border:1px solid #ccc;border-radius:20px;padding:8px 14px">Tìm kiếm</div></div>
  <div style="display:flex;gap:10px;padding:0 24px 12px">${['Tất cả', 'Âm nhạc', 'Trò chơi', 'Hoạt hình', 'Trực tiếp', 'Mới tải lên'].map((t) => `<span style="background:#f2f2f2;border-radius:8px;padding:6px 12px">${t}</span>`).join('')}</div>
  <div style="display:grid;grid-template-columns:repeat(4,1fr);gap:16px;padding:0 24px">${lap(12, (i) => `<div><div style="aspect-ratio:16/9;border-radius:12px;background:linear-gradient(${i * 30}deg,hsl(${i * 30},70%,50%),hsl(${i * 30 + 90},60%,35%));position:relative"><span style="position:absolute;right:6px;bottom:6px;background:#000c;color:#fff;font-size:12px;padding:1px 4px">${i + 3}:2${i % 10}</span></div><b>Video hay số ${i + 1}</b><br><span style="color:#606060">Kênh vui · ${i + 1} Tr lượt xem</span></div>`)}</div></body>`;
const tiktok = () => `<body style="margin:0;background:#121212;color:#fff;font:15px Arial;display:flex;height:100vh">
  <div style="width:240px;padding:16px"><b style="font-size:24px">TikTok</b><p>🏠 Dành cho bạn</p><p>👥 Đang Follow</p><p>🔍 Khám phá</p><p>📺 LIVE</p></div>
  <div style="flex:1;display:flex;justify-content:center;align-items:center;gap:18px"><div style="height:92vh;aspect-ratio:9/16;border-radius:12px;background:linear-gradient(160deg,#ff9a9e,#7f00ff 60%,#111);position:relative">
  <div style="position:absolute;left:30%;top:28%;width:40%;aspect-ratio:1;border-radius:50%;background:#ffe0b2"></div><div style="position:absolute;left:16px;bottom:24px"><b>@banhmi.vui</b><br>Thử thách nhảy cùng bạn bè 😂 #xuhuong #fyp<br>♫ nhạc nền - remix</div></div>
  <div style="display:flex;flex-direction:column;gap:22px;text-align:center">${['❤️<br>128K', '💬<br>1.204', '🔖<br>9.876', '↗<br>Chia sẻ'].map((t) => `<div>${t}</div>`).join('')}</div></div></body>`;
const phimHoatHinh = () => canvas(`const g=x.createLinearGradient(0,0,0,H);g.addColorStop(0,'#81d4fa');g.addColorStop(1,'#fff59d');x.fillStyle=g;x.fillRect(0,0,W,H);
x.fillStyle='#66bb6a';x.beginPath();x.ellipse(W*.3,H,W*.5,H*.35,0,0,7);x.fill();x.fillStyle='#43a047';x.beginPath();x.ellipse(W*.8,H,W*.45,H*.3,0,0,7);x.fill();
x.fillStyle='#ffcc80';x.beginPath();x.arc(W*.4,H*.5,70,0,7);x.fill();x.fillStyle='#e91e63';x.fillRect(W*.4-60,H*.5+60,120,150);x.fillStyle='#000';x.beginPath();x.arc(W*.4-25,H*.5-10,9,0,7);x.arc(W*.4+25,H*.5-10,9,0,7);x.fill();
x.fillStyle='#90caf9';x.beginPath();x.arc(W*.65,H*.55,55,0,7);x.fill();x.fillStyle='#3949ab';x.fillRect(W*.65-50,H*.55+50,100,130);
x.fillStyle='rgba(0,0,0,.7)';x.fillRect(W*.25,H-110,W*.5,46);x.fillStyle='#fff';x.font='28px sans-serif';x.textAlign='center';x.fillText('Cậu có muốn cùng tớ đi tìm kho báu không?',W/2,H-78);`);
const netflix = () => `<body style="margin:0;background:#141414;color:#fff;font:15px Arial"><div style="padding:18px 50px;display:flex;gap:24px"><b style="color:#e50914;font-size:30px">NETFLIX</b><span>Trang chủ</span><span>Phim T.hình</span><span>Phim</span><span>Mới & Phổ biến</span></div>
  <div style="height:46vh;margin:0 50px;border-radius:6px;background:linear-gradient(90deg,#000 10%,transparent),linear-gradient(135deg,#1a237e,#b71c1c);padding:60px 40px;box-sizing:border-box"><h1 style="font-size:52px;margin:0">Thám Tử Nhí</h1><p>Phần 2 · 2026 · 13+</p><span style="background:#fff;color:#000;padding:10px 28px;border-radius:4px">▶ Phát</span></div>
  ${['Phổ biến trên Netflix', 'Tiếp tục xem'].map((h) => `<h3 style="margin:20px 50px 8px">${h}</h3><div style="display:flex;gap:8px;padding:0 50px">${lap(6, (i) => `<div style="flex:1;aspect-ratio:16/9;border-radius:4px;background:linear-gradient(${i * 50}deg,hsl(${i * 45},55%,35%),#111)"></div>`)}</div>`).join('')}</body>`;
const fptPlay = () => `<body style="margin:0;background:#000;color:#fff;font:15px Arial"><div style="padding:14px 30px;display:flex;gap:20px;background:#111"><b style="color:#ff6d00;font-size:24px">FPT Play</b><span>Truyền hình</span><span>Phim bộ</span><span>Thể thao</span><span>Thiếu nhi</span></div>
  <div style="margin:20px 30px;aspect-ratio:21/9;background:linear-gradient(120deg,#004d40,#00bfa5 40%,#ffeb3b);position:relative;border-radius:8px"><div style="position:absolute;left:10%;bottom:30%;font:bold 48px Arial;text-shadow:0 2px 6px #000">BÓNG ĐÁ TRỰC TIẾP</div><div style="position:absolute;right:20px;top:16px;background:#e53935;padding:4px 10px">● LIVE</div><div style="position:absolute;left:0;right:0;bottom:0;padding:12px;background:#0008">⏸ 🔊 ━━━━━━━━━━━━━━━━━━ 67:12</div></div></body>`;

// ------------------------------------------------------------------ mạng xã hội
const messenger = ({ toi = false }) => {
  const n = toi ? '#242526' : '#fff', c = toi ? '#e4e6eb' : '#050505';
  return `<body style="margin:0;font:15px -apple-system,Arial;display:flex;height:100vh;background:${n};color:${c}">
  <div style="width:340px;border-right:1px solid #8884;padding:8px"><h2>Đoạn chat</h2><div style="background:#8882;border-radius:20px;padding:8px 12px;margin-bottom:8px">🔍 Tìm kiếm trên Messenger</div>${TEN.slice(0, 7).map((t, i) => `<div style="display:flex;gap:10px;align-items:center;padding:8px"><div style="width:52px;height:52px;border-radius:50%;background:hsl(${i * 50},60%,65%)"></div><div><b>${e(t)}</b><br><span style="color:#888">${chon(['ok tối nay chơi nhé 😂', 'Bạn: gửi ảnh', 'haha', 'mai đi học không?', 'đã gửi một nhãn dán'])} · ${i + 1} phút</span></div></div>`).join('')}</div>
  <div style="flex:1;display:flex;flex-direction:column"><div style="padding:12px;border-bottom:1px solid #8884;display:flex;gap:10px;align-items:center"><div style="width:40px;height:40px;border-radius:50%;background:#90caf9"></div><div><b>${TEN[0]}</b><br><span style="font-size:13px;color:#888">Đang hoạt động</span></div></div>
  <div style="flex:1;padding:16px;display:flex;flex-direction:column;gap:8px">${['alo', 'mày làm bài chưa', 'chưa, tí nữa', 'haha 😂😂', 'gửi tao cái ảnh đi', 'đây nè', 'tối nay online không', 'có, 8h nhé'].map((m, i) => `<div style="align-self:${i % 2 ? 'flex-end' : 'flex-start'};background:${i % 2 ? '#0084ff' : (toi ? '#3a3b3c' : '#e4e6eb')};color:${i % 2 ? '#fff' : c};padding:8px 12px;border-radius:18px;max-width:60%">${e(m)}</div>`).join('')}</div>
  <div style="padding:12px;display:flex;gap:10px;align-items:center">➕ 📷 🖼 <div style="flex:1;background:#8882;border-radius:20px;padding:9px 12px">Aa</div> 👍</div></div>
  <div style="width:300px;border-left:1px solid #8884;text-align:center;padding-top:30px"><div style="width:80px;height:80px;border-radius:50%;background:#90caf9;margin:auto"></div><h3>${TEN[0]}</h3>Đang hoạt động</div></body>`;
};
const zalo = () => `<body style="margin:0;font:14px Arial;display:flex;height:100vh">
  <div style="width:64px;background:#0068ff;display:flex;flex-direction:column;align-items:center;gap:24px;padding-top:16px">${lap(5, () => '<div style="width:28px;height:28px;border-radius:6px;background:#fff9"></div>')}</div>
  <div style="width:340px;border-right:1px solid #ddd"><div style="padding:12px;display:flex;gap:8px"><div style="flex:1;background:#eaedf0;border-radius:6px;padding:7px">🔍 Tìm kiếm</div></div><div style="padding:0 12px;color:#0068ff;font-weight:bold">Tất cả &nbsp; Chưa đọc</div>
  ${['Nhóm lớp 7A2', ...TEN.slice(2, 9)].map((t, i) => `<div style="display:flex;gap:10px;padding:10px 12px;${i === 0 ? 'background:#e5efff' : ''}"><div style="width:48px;height:48px;border-radius:50%;background:hsl(${i * 40 + 180},55%,60%)"></div><div style="flex:1"><b>${e(t)}</b><br><span style="color:#7589a3">${chon(['[Hình ảnh]', 'ok bạn', 'Bạn: đi đá bóng không', '[Sticker]'])}</span></div><span style="color:#999;font-size:12px">${i + 2} phút</span></div>`).join('')}</div>
  <div style="flex:1;display:flex;flex-direction:column;background:#eef0f1"><div style="background:#fff;padding:10px 16px;border-bottom:1px solid #ddd"><b>Nhóm lớp 7A2</b><br><span style="font-size:12px;color:#7589a3">👥 38 thành viên</span></div>
  <div style="flex:1;padding:16px;display:flex;flex-direction:column;gap:10px">${['Ai có ảnh chụp bài tập toán không', 'Đây nè', 'Cảm ơn nha 🥰', 'Tối nay ai chơi game không', 'Mình nè'].map((m, i) => `<div style="align-self:${i % 2 ? 'flex-end' : 'flex-start'};background:${i % 2 ? '#e5efff' : '#fff'};padding:10px 12px;border-radius:8px;max-width:55%">${e(m)}</div>`).join('')}</div>
  <div style="background:#fff;padding:14px;border-top:1px solid #ddd;color:#999">Nhập tin nhắn tới Nhóm lớp 7A2</div></div></body>`;
const facebook = ({ toi = false }) => {
  const n = toi ? '#18191a' : '#f0f2f5', t = toi ? '#242526' : '#fff', c = toi ? '#e4e6eb' : '#050505';
  return `<body style="margin:0;background:${n};color:${c};font:15px Arial"><div style="height:56px;background:${t};display:flex;align-items:center;gap:12px;padding:0 16px;box-shadow:0 1px 2px #0003"><div style="width:40px;height:40px;border-radius:50%;background:#1877f2;color:#fff;font:bold 30px Arial;text-align:center;line-height:44px">f</div><div style="background:#8882;border-radius:20px;padding:9px 14px;width:220px">Tìm kiếm trên Facebook</div><div style="flex:1;display:flex;justify-content:center;gap:80px;font-size:22px">🏠 📺 🏪 👥 🎮</div></div>
  <div style="display:flex;gap:30px;padding:16px"><div style="width:280px">${['Bảng tin', 'Bạn bè', 'Nhóm', 'Video', 'Kỷ niệm', 'Đã lưu'].map((x) => `<p>• ${x}</p>`).join('')}</div>
  <div style="flex:1;max-width:620px"><div style="background:${t};border-radius:8px;padding:12px;margin-bottom:12px">Bạn đang nghĩ gì?</div>
  ${lap(2, (i) => `<div style="background:${t};border-radius:8px;padding:12px;margin-bottom:12px"><div style="display:flex;gap:8px"><div style="width:40px;height:40px;border-radius:50%;background:hsl(${i * 90},50%,60%)"></div><div><b>${e(TEN[i + 3])}</b><br><span style="color:#888;font-size:13px">${i + 2} giờ · 🌎</span></div></div><p>Hôm nay đi chơi vui quá mọi người ơi 😍😍</p><div style="height:300px;background:linear-gradient(135deg,hsl(${i * 80 + 20},60%,60%),hsl(${i * 80 + 120},50%,40%));border-radius:4px"></div><p style="color:#888">👍❤️ ${120 + i * 37} &nbsp;&nbsp; ${14 + i} bình luận · 3 lượt chia sẻ</p><div style="display:flex;justify-content:space-around;border-top:1px solid #8884;padding-top:8px">👍 Thích &nbsp; 💬 Bình luận &nbsp; ↗ Chia sẻ</div></div>`)}</div>
  <div style="width:280px"><b>Người liên hệ</b>${TEN.slice(0, 8).map((x, i) => `<p>🟢 ${e(x)}</p>`).join('')}</div></div></body>`;
};
const discord = () => `<body style="margin:0;font:15px Arial;display:flex;height:100vh;color:#dbdee1">
  <div style="width:72px;background:#1e1f22;display:flex;flex-direction:column;align-items:center;gap:8px;padding-top:12px">${lap(8, (i) => `<div style="width:48px;height:48px;border-radius:${i ? 50 : 30}%;background:hsl(${i * 45},55%,55%)"></div>`)}</div>
  <div style="width:240px;background:#2b2d31;padding:12px"><b>Hội game thủ 7A</b><p style="color:#949ba4">KÊNH CHAT</p>${['# chung', '# meme', '# minecraft', '# tìm-đồng-đội'].map((x) => `<p>${x}</p>`).join('')}<p style="color:#949ba4">KÊNH THOẠI</p><p>🔊 Phòng chơi 1</p></div>
  <div style="flex:1;background:#313338;display:flex;flex-direction:column"><div style="padding:12px;border-bottom:1px solid #1e1f22"><b># chung</b></div><div style="flex:1;padding:16px">${TEN.slice(0, 6).map((t, i) => `<div style="display:flex;gap:12px;margin-bottom:16px"><div style="width:40px;height:40px;border-radius:50%;background:hsl(${i * 60},50%,55%)"></div><div><b style="color:hsl(${i * 60},70%,70%)">${e(t)}</b> <span style="color:#949ba4;font-size:12px">Hôm nay lúc 14:${10 + i}</span><br>${e(chon(['vào game đi', 'ai on không', 'lol 😂', 'đợi tí', 'gg', 'mai chơi tiếp']))}</div></div>`).join('')}</div>
  <div style="margin:0 16px 20px;background:#383a40;border-radius:8px;padding:12px;color:#949ba4">Nhắn #chung</div></div>
  <div style="width:240px;background:#2b2d31;padding:12px"><p style="color:#949ba4">TRỰC TUYẾN — 6</p>${TEN.slice(0, 6).map((x) => `<p>🟢 ${e(x)}</p>`).join('')}</div></body>`;
const instagram = () => `<body style="margin:0;background:#fff;font:14px Arial;display:flex"><div style="width:240px;padding:24px;border-right:1px solid #dbdbdb;height:100vh;box-sizing:border-box"><b style="font:28px cursive">Instagram</b>${['🏠 Trang chủ', '🔍 Tìm kiếm', '🧭 Khám phá', '🎬 Reels', '✉ Tin nhắn', '♡ Thông báo', '➕ Tạo', '👤 Trang cá nhân'].map((x) => `<p style="font-size:16px">${x}</p>`).join('')}</div>
  <div style="flex:1;max-width:470px;margin:20px auto"><div style="display:flex;gap:14px;margin-bottom:20px">${lap(7, (i) => `<div style="width:60px;height:60px;border-radius:50%;border:3px solid #e1306c;background:hsl(${i * 50},50%,70%)"></div>`)}</div>
  <div style="display:flex;gap:8px;align-items:center"><div style="width:32px;height:32px;border-radius:50%;background:#fbc02d"></div><b>${e(TEN[4])}</b> · 3 giờ</div><div style="height:470px;margin:8px 0;background:linear-gradient(160deg,#ffcc80,#ec407a,#6a1b9a)"></div>♡ 💬 ↗<br><b>1.204 lượt thích</b></div></body>`;
const telegram = () => `<body style="margin:0;font:14px Arial;display:flex;height:100vh"><div style="width:360px;border-right:1px solid #ddd">${['Telegram', ...TEN.slice(0, 8)].map((t, i) => i === 0 ? `<div style="padding:14px;font-weight:bold;color:#3390ec">☰ &nbsp; Telegram &nbsp;&nbsp; 🔍 Tìm kiếm</div>` : `<div style="display:flex;gap:10px;padding:9px 12px"><div style="width:54px;height:54px;border-radius:50%;background:hsl(${i * 37},55%,60%)"></div><div><b>${e(t)}</b><br><span style="color:#707579">${chon(['Ảnh', 'oke', 'haha', 'đang gõ...'])}</span></div></div>`).join('')}</div>
  <div style="flex:1;display:flex;flex-direction:column;background:linear-gradient(135deg,#c7dcae,#e6e0a5 50%,#a6c48a)"><div style="background:#fff;padding:10px 16px"><b>${TEN[1]}</b><br><span style="color:#3390ec;font-size:13px">trực tuyến</span></div>
  <div style="flex:1;padding:16px;display:flex;flex-direction:column;gap:8px">${['chơi game không', 'chờ xíu', 'ok', 'gửi link nhóm đi', 't.me/joinchat/abc'].map((m, i) => `<div style="align-self:${i % 2 ? 'flex-end' : 'flex-start'};background:${i % 2 ? '#e3fee0' : '#fff'};padding:8px 12px;border-radius:12px">${e(m)}</div>`).join('')}</div><div style="background:#fff;padding:14px;color:#999">Tin nhắn</div></div></body>`;

// ------------------------------------------------------------------ khác
const desktopWin = () => `<body style="margin:0;height:100vh;background:linear-gradient(160deg,#0a3d91,#2f80ed 50%,#9bc8ff);font:13px Segoe UI,Arial;color:#fff">
  <div style="display:grid;grid-template-columns:repeat(1,90px);gap:16px;padding:16px">${['Thùng rác', 'This PC', 'Google Chrome', 'Zoom', 'Tài liệu', 'Bài tập'].map((t, i) => `<div style="text-align:center"><div style="width:48px;height:48px;margin:auto;border-radius:8px;background:hsl(${i * 50},55%,60%)"></div>${t}</div>`).join('')}</div></body>`;
const fileExplorer = ({ toi = false }) => `<body style="margin:0;font:14px Segoe UI,Arial;background:${toi ? '#202020' : '#fff'};color:${toi ? '#eee' : '#111'};display:flex;flex-direction:column;height:100vh">
  <div style="padding:8px 14px;border-bottom:1px solid #8884">← → ↑ &nbsp; 📁 This PC › Tài liệu › Học tập &nbsp;&nbsp;&nbsp; 🔍 Tìm trong Học tập</div><div style="padding:6px 14px;border-bottom:1px solid #8884">➕ Mới &nbsp; ✂ 📋 &nbsp; ⇅ Sắp xếp &nbsp; ☰ Xem</div>
  <div style="flex:1;display:flex"><div style="width:220px;padding:10px;border-right:1px solid #8884">⭐ Truy cập nhanh<br>🖥 Desktop<br>⬇ Downloads<br>📄 Documents<br>🖼 Pictures<br>💻 This PC</div>
  <div style="flex:1;padding:10px"><table style="width:100%;border-collapse:collapse">${[['Tên', 'Ngày sửa', 'Loại', 'Cỡ'], ...Array.from({ length: 14 }, (_, i) => [`${i % 3 ? '📁 Thư mục' : '🖼 anh'} ${i + 1}`, `2${i % 9}/11/2026 09:1${i % 10}`, i % 3 ? 'Thư mục' : 'Tệp ảnh JPG', i % 3 ? '' : `${i * 37 + 12} KB`])].map((r, i) => `<tr style="${i ? '' : 'color:#888'}">${r.map((c) => `<td style="padding:5px">${e(c)}</td>`).join('')}</tr>`).join('')}</table></div></div></body>`;
const caiDat = () => `<body style="margin:0;font:14px Segoe UI,Arial;background:#f3f3f3;display:flex;height:100vh"><div style="width:280px;padding:16px"><b style="font-size:16px">Cài đặt</b><div style="background:#fff;border-radius:6px;padding:7px;margin:10px 0">🔍 Tìm cài đặt</div>${['Hệ thống', 'Bluetooth & thiết bị', 'Mạng & Internet', 'Cá nhân hoá', 'Ứng dụng', 'Tài khoản', 'Thời gian & ngôn ngữ', 'Trợ năng', 'Windows Update'].map((x, i) => `<p style="padding:6px;border-radius:4px;${i === 0 ? 'background:#e5e5e5' : ''}">${x}</p>`).join('')}</div>
  <div style="flex:1;padding:24px"><h1 style="font-weight:600">Hệ thống</h1>${['Màn hình', 'Âm thanh', 'Thông báo', 'Tập trung', 'Nguồn & pin', 'Lưu trữ', 'Gần đây chia sẻ', 'Đa nhiệm'].map((x) => `<div style="background:#fff;border-radius:6px;padding:16px;margin:4px 0;display:flex"><span>${x}</span><span style="margin-left:auto">›</span></div>`).join('')}</div></body>`;
const macFinder = () => `<body style="margin:0;font:13px -apple-system,Arial;background:#fff;display:flex;height:100vh"><div style="width:200px;background:#e8e8ea;padding:14px">Mục ưa thích<br>⬇ Tải về<br>🖥 Màn hình nền<br>📄 Tài liệu<br>🅰 Ứng dụng<br><br>iCloud<br>☁ iCloud Drive</div>
  <div style="flex:1;padding:14px;display:grid;grid-template-columns:repeat(6,1fr);gap:18px;align-content:start">${lap(18, (i) => `<div style="text-align:center"><div style="width:64px;height:52px;margin:auto;border-radius:6px;background:${i % 4 ? '#5ab0f5' : '#ddd'}"></div>${i % 4 ? 'Thư mục ' + (i + 1) : 'anh_' + i + '.png'}</div>`)}</div></body>`;
const mayTinh = () => `<body style="margin:0;height:100vh;background:linear-gradient(160deg,#355c7d,#6c5b7b,#c06c84);display:flex;align-items:center;justify-content:center;font:20px Segoe UI,Arial"><div style="width:340px;background:#202020;color:#fff;border-radius:8px;padding:12px"><div style="font-size:14px">Máy tính &nbsp; ☰ Chuẩn</div><div style="text-align:right;font-size:48px;padding:20px 8px">1.234,5</div>
  <div style="display:grid;grid-template-columns:repeat(4,1fr);gap:3px">${['%', 'CE', 'C', '⌫', '¹/x', 'x²', '√x', '÷', '7', '8', '9', '×', '4', '5', '6', '−', '1', '2', '3', '+', '±', '0', ',', '='].map((k) => `<div style="background:#3b3b3b;padding:12px;text-align:center;border-radius:4px">${k}</div>`).join('')}</div></div></body>`;
const tabMoi = () => `<body style="margin:0;height:100vh;background:#fff;font:14px Arial;display:flex;flex-direction:column;align-items:center;padding-top:16vh;box-sizing:border-box"><b style="font-size:64px;color:#4285f4">Google</b><div style="width:560px;border:1px solid #dfe1e5;border-radius:24px;padding:12px 18px;margin:24px">🔍 Tìm trên Google hoặc nhập URL</div>
  <div style="display:flex;gap:24px">${['Gmail', 'Drive', 'Maps', 'Dịch', 'Lịch'].map((t, i) => `<div style="text-align:center"><div style="width:48px;height:48px;border-radius:50%;background:hsl(${i * 70},50%,85%);margin:auto"></div>${t}</div>`).join('')}</div></body>`;

// ------------------------------------------------------------------ danh sách mẫu
// Mỗi mẫu: [nhan, ten, html | {trangHoc} | url, tuỳ chọn khung]. Kích cỡ xen kẽ 1280×720 / 1920×1080.
const TAB_HOC = ['Bài 12 · CodeDream', 'Python cơ bản - CodeDream'];
const M = [
  ['code', 'vscode-python-toi', vscode({ ngonNgu: 'python' })],
  ['code', 'vscode-cpp-sang', vscode({ ngonNgu: 'cpp', toi: false })],
  ['code', 'vscode-js-toi-khong-terminal', vscode({ ngonNgu: 'js', terminal: false })],
  ['code', 'vscode-python-win', vscode({ ngonNgu: 'python', toi: false }), { heDieuHanh: 'win' }],
  ['code', 'terminal-mac', terminal({ kieu: 'mac' }), { heDieuHanh: 'mac', toi: true }],
  ['code', 'powershell', terminal({ kieu: 'win' }), { heDieuHanh: 'win' }],
  ['code', 'scratch-sang', scratch({}), { trinhDuyet: { tabs: ['Scratch - Imagine, Program, Share', 'Bài 4 · CodeDream'], url: 'scratch.mit.edu/projects/editor' } }],
  ['code', 'scratch-ung-dung', scratch({ toi: true }), { heDieuHanh: 'win' }],
  ['code', 'thonny', thonny(), { heDieuHanh: 'win' }],
  ['code', 'devcpp', devcpp()],
  ['code', 'replit', replit(), { trinhDuyet: { tabs: ['bai-tap-python - Replit'], url: 'replit.com/@hocsinh/bai-tap-python', }, toi: true }],
  ['code', 'bay-vscode-minecraft-mod', vscode({ ngonNgu: 'minecraft', tabs: ['minecraft_mod.py', 'roblox_notes.md', 'youtube_links.txt'] })],
  ['code', 'bay-vscode-tab-youtube', vscode({ ngonNgu: 'cpp' }), { trinhDuyet: { tabs: ['Nhạc lofi học bài - YouTube', 'bai1.cpp - vscode.dev'], chon: 1, url: 'vscode.dev/github/hocsinh/bai-tap' }, toi: true }],
  ['code', 'bay-replit-tab-youtube', replit(), { trinhDuyet: { tabs: ['bai-tap-python - Replit', 'Lofi nhạc học bài - YouTube', 'Messenger'], url: 'replit.com/@hocsinh/bai-tap-python' }, toi: true }],

  // Trang thật của web học code (không nhúng được vào iframe: trang chặn frame) → mở thẳng, nền sáng / tối.
  ['hoc-code', 'that-dang-nhap', `${HOC_THAT}/dang-nhap.html`],
  ['hoc-code', 'that-dang-nhap-toi', `${HOC_THAT}/dang-nhap.html`, { giaoDien: 'dark' }],
  ['hoc-code', 'that-quen-mat-khau', `${HOC_THAT}/quen-mat-khau.html`],
  ['hoc-code', 'bai-sang', { trangHoc: ['bai.html', 'CodeDream', false] }, { trinhDuyet: { tabs: TAB_HOC, url: 'hoc.codedream.vn/bai.html?id=12' } }],
  ['hoc-code', 'bai-toi', { trangHoc: ['bai.html', 'CodeDream', true] }, { trinhDuyet: { tabs: TAB_HOC, url: 'hoc.codedream.vn/bai.html?id=12' }, toi: true }],
  ['hoc-code', 'bai-deepcode', { trangHoc: ['bai.html', 'DeepCode', false] }, { heDieuHanh: 'win' }],
  ['hoc-code', 'bai-toan-man-hinh', { trangHoc: ['bai.html', 'CodeDream', true] }],
  ['hoc-code', 'robo-phieu-luu-sang', { trangHoc: ['phieu-luu.html', 'CodeDream', false] }, { trinhDuyet: { tabs: ['Robo phiêu lưu · CodeDream'], url: 'hoc.codedream.vn/phieu-luu.html' } }],
  ['hoc-code', 'robo-phieu-luu-toi', { trangHoc: ['phieu-luu.html', 'CodeDream', true] }],
  ['hoc-code', 'khoa-hoc-sang', hocCodeTuLam({}), { trinhDuyet: { tabs: ['Khoá học · CodeDream'], url: 'hoc.codedream.vn' } }],
  ['hoc-code', 'khoa-hoc-toi', hocCodeTuLam({ toi: true, thuongHieu: 'DeepCode' }), { heDieuHanh: 'mac', toi: true }],
  ['hoc-code', 'bay-bai-tab-youtube', { trangHoc: ['bai.html', 'CodeDream', false] }, { trinhDuyet: { tabs: ['Bài 12 · CodeDream', 'Nhạc lofi học bài - YouTube', 'Roblox'], url: 'hoc.codedream.vn/bai.html?id=12' } }],
  ['hoc-code', 'bay-bai-tab-facebook', { trangHoc: ['bai.html', 'CodeDream', true] }, { trinhDuyet: { tabs: ['(3) Facebook', 'Bài 12 · CodeDream', 'Zalo Web'], chon: 1, url: 'hoc.codedream.vn/bai.html?id=12' }, toi: true }],

  ['tai-lieu', 'google-doc', googleDoc({}), { trinhDuyet: { tabs: ['Bài 5: Vòng lặp - Google Tài liệu'], url: 'docs.google.com/document/d/1abc/edit' } }],
  ['tai-lieu', 'slide-sang', slide({}), { heDieuHanh: 'win' }],
  ['tai-lieu', 'slide-toi', slide({ toi: true, tieuDe: 'Bài 8: Mạng máy tính' })],
  ['tai-lieu', 'wiki', wiki({}), { trinhDuyet: { tabs: ['Thuật toán – Wikipedia tiếng Việt'], url: 'vi.wikipedia.org/wiki/Thuật_toán' } }],
  ['tai-lieu', 'pdf', pdf(), { heDieuHanh: 'mac' }],
  ['tai-lieu', 'hop-video', hopVideo({}), { trinhDuyet: { tabs: ['Meet - Lớp Tin học 7A'], url: 'meet.google.com/abc-defg-hij' }, toi: true }],
  ['tai-lieu', 'bao', baiBao({ tieuDe: 'Học sinh Hà Nội giành huy chương vàng Olympic Tin học', noiDung: doan.slice(0, 3) }), { trinhDuyet: { tabs: ['Báo Giáo Dục'], url: 'baogiaoduc.vn/tin-hoc' } }],
  ['tai-lieu', 'google-doc-win', googleDoc({ chuDe: 'Báo cáo dự án nhóm 3' }), { heDieuHanh: 'win', trinhDuyet: { tabs: ['Báo cáo dự án nhóm 3 - Google Tài liệu'], url: 'docs.google.com/document/d/2xyz/edit' } }],
  ['tai-lieu', 'bay-bao-facebook', baiBao({ tieuDe: 'Cách dùng Facebook và Zalo an toàn cho học sinh', noiDung: ['Facebook, Messenger và Zalo là các ứng dụng phổ biến. Học sinh cần bảo vệ thông tin cá nhân khi dùng mạng xã hội.', 'Không chia sẻ mật khẩu Facebook, không bấm vào đường dẫn lạ gửi qua Messenger hoặc Zalo.', doan[1]] }), { trinhDuyet: { tabs: ['Dùng mạng xã hội an toàn - Báo Giáo Dục'], url: 'baogiaoduc.vn/an-toan-mang' } }],
  ['tai-lieu', 'bay-wiki-minecraft', wiki({ tieuDe: 'Minecraft trong giáo dục', them: '<p>Minecraft Education và Roblox Studio được nhiều trường dùng để dạy lập trình. Học sinh viết code để điều khiển nhân vật.</p>' }), { trinhDuyet: { tabs: ['Minecraft trong giáo dục – Wikipedia'], url: 'vi.wikipedia.org/wiki/Minecraft_Education' } }],
  ['tai-lieu', 'bay-doc-youtube', googleDoc({ chuDe: 'Ghi chép: video bài giảng YouTube về thuật toán', them: '<p>Nguồn: YouTube - kênh Học Tin Cùng Thầy, video "Sắp xếp nổi bọt" (12 phút). TikTok không phải nguồn tham khảo.</p>' }), { trinhDuyet: { tabs: ['Ghi chép - Google Tài liệu'], url: 'docs.google.com/document/d/3/edit' } }],

  ['game', 'platformer', gamePlatformer(false)],
  ['game', 'platformer-dem', gamePlatformer(true), { trinhDuyet: { tabs: ['Super Jump - Chơi miễn phí'], url: 'gamevui.vn/super-jump' } }],
  ['game', 'khoi-ngay', gameKhoi(false)],
  ['game', 'khoi-dem', gameKhoi(true), { heDieuHanh: 'win' }],
  ['game', 'webgl-fps', gameWebgl()],
  ['game', 'dua-xe', gameDua(), { trinhDuyet: { tabs: ['Đua xe 2D - Poki'], url: 'poki.com/vi/g/dua-xe' } }],
  ['game', 'xep-hinh', gameXepHinh(), { heDieuHanh: 'mac' }],
  ['game', 'roblox-trang', robloxTrang(), { trinhDuyet: { tabs: ['Roblox'], url: 'www.roblox.com/home' }, toi: true }],
  ['game', 'lien-quan', moba({})],
  ['game', 'moba-khong-chu', moba({ ten: '' }), { heDieuHanh: 'win' }],
  ['game', 'poki', poki({}), { trinhDuyet: { tabs: ['Poki - Chơi game online miễn phí'], url: 'poki.com/vi' } }],
  ['game', 'free-fire', freeFire()],

  ['video', 'youtube-toi', youtube({})],
  ['video', 'youtube-sang', youtube({ toi: false }), { trinhDuyet: { tabs: ['Top 10 pha xử lý - YouTube'], url: 'youtube.com/watch?v=abc123' } }],
  ['video', 'youtube-toan-man-hinh', youtube({ toanManHinh: true })],
  ['video', 'youtube-luoi', youtubeLuoi(), { trinhDuyet: { tabs: ['YouTube'], url: 'youtube.com' }, heDieuHanh: 'win' }],
  ['video', 'tiktok', tiktok(), { trinhDuyet: { tabs: ['TikTok - Dành cho bạn'], url: 'tiktok.com/foryou' }, toi: true }],
  ['video', 'hoat-hinh-toan-man-hinh', phimHoatHinh()],
  ['video', 'netflix', netflix(), { heDieuHanh: 'mac', toi: true }],
  ['video', 'fpt-play', fptPlay(), { trinhDuyet: { tabs: ['FPT Play - Bóng đá trực tiếp'], url: 'fptplay.vn/xem-truyen-hinh' }, toi: true }],
  ['video', 'hoat-hinh-trong-trinh-duyet', phimHoatHinh(), { trinhDuyet: { tabs: ['Tập 7 - Phim hoạt hình hay'], url: 'phimhoathinh.example/tap-7' } }],

  ['mang-xa-hoi', 'messenger-sang', messenger({}), { trinhDuyet: { tabs: ['Messenger'], url: 'messenger.com/t/123' } }],
  ['mang-xa-hoi', 'messenger-toi', messenger({ toi: true })],
  ['mang-xa-hoi', 'zalo', zalo(), { heDieuHanh: 'win' }],
  ['mang-xa-hoi', 'zalo-web', zalo(), { trinhDuyet: { tabs: ['Zalo Web'], url: 'chat.zalo.me' } }],
  ['mang-xa-hoi', 'facebook-sang', facebook({}), { trinhDuyet: { tabs: ['(5) Facebook'], url: 'facebook.com' } }],
  ['mang-xa-hoi', 'facebook-toi', facebook({ toi: true }), { heDieuHanh: 'mac', toi: true }],
  ['mang-xa-hoi', 'discord', discord()],
  ['mang-xa-hoi', 'instagram', instagram(), { trinhDuyet: { tabs: ['Instagram'], url: 'instagram.com' } }],
  ['mang-xa-hoi', 'telegram', telegram(), { heDieuHanh: 'win' }],

  ['khac', 'desktop-win', desktopWin(), { heDieuHanh: 'win' }],
  ['khac', 'file-explorer', fileExplorer({}), { heDieuHanh: 'win' }],
  ['khac', 'file-explorer-toi', fileExplorer({ toi: true })],
  ['khac', 'cai-dat', caiDat(), { heDieuHanh: 'win' }],
  ['khac', 'finder', macFinder(), { heDieuHanh: 'mac' }],
  ['khac', 'may-tinh', mayTinh(), { heDieuHanh: 'win' }],
  ['khac', 'tab-moi', tabMoi(), { trinhDuyet: { tabs: ['Thẻ mới'], url: '' } }],
  ['khac', 'desktop-mac', '<body style="margin:0;height:100vh;background:linear-gradient(135deg,#3a6db3,#c46aa8)"></body>', { heDieuHanh: 'mac' }],
];

// ------------------------------------------------------------------ bộ kiểm tra (tên "kt-…")
// Viết SAU khi đã chỉnh câu mô tả / luật trên các mẫu ở trên, không chỉnh gì theo kết quả của bộ này: số đo trên "kt-*"
// là số trung thực hơn (mẫu chưa thấy lúc chỉnh). Kiểu dáng khác hẳn các mẫu ở trên.
const pycharm = () => `<body style="margin:0;background:#2b2b2b;color:#a9b7c6;font:14px 'JetBrains Mono',Menlo,monospace;display:flex;flex-direction:column;height:100vh">
  <div style="background:#3c3f41;padding:6px 10px;font:13px Arial">File Edit View Navigate Code Refactor Run Tools VCS Window Help &nbsp;&nbsp; quan_ly_diem – main.py</div>
  <div style="flex:1;display:flex;min-height:0"><div style="width:260px;background:#3c3f41;padding:8px;font:13px Arial">▾ quan_ly_diem<br>&nbsp;&nbsp;▸ venv<br>&nbsp;&nbsp;main.py<br>&nbsp;&nbsp;hoc_sinh.py<br>&nbsp;&nbsp;du_lieu.csv</div>
  <pre style="flex:1;margin:0;padding:8px;line-height:1.55">${['import csv', 'from hoc_sinh import HocSinh', '', '', 'def doc_file(ten):', '    ds = []', '    with open(ten, encoding="utf-8") as f:', '        for dong in csv.reader(f):', '            ds.append(HocSinh(dong[0], float(dong[1])))', '    return ds', '', '', 'if __name__ == "__main__":', '    for hs in doc_file("du_lieu.csv"):', '        print(hs.ten, hs.xep_loai())'].map((d, i) => `<span style="color:#606366">${String(i + 1).padStart(3)}</span>   ${toMau(d, { kw: '#cc7832', fn: '#ffc66d', str: '#6a8759', cm: '#808080', num: '#6897bb' })}`).join('\n')}</pre></div>
  <div style="height:160px;background:#2b2b2b;border-top:1px solid #555;padding:6px;font:13px Menlo">Run: main ×<br>/usr/bin/python3 main.py<br>An Giỏi<br>Bình Khá<br><br>Process finished with exit code 0</div></body>`;
const jupyter = () => `<body style="margin:0;background:#fff;font:14px Arial"><div style="padding:8px 16px;border-bottom:1px solid #ddd"><b style="color:#f37626">jupyter</b> &nbsp; bai_thuc_hanh_3 &nbsp; <span style="color:#888">Last Checkpoint: vài giây trước</span></div><div style="padding:4px 16px;border-bottom:1px solid #ddd">File Edit View Insert Cell Kernel Help &nbsp;&nbsp; ▶ Run ■ ↻ Code</div>
  <div style="max-width:1000px;margin:12px auto">${[['import pandas as pd\ndf = pd.read_csv("diem.csv")\ndf.head()', 'table'], ['def trung_binh(cot):\n    return sum(cot) / len(cot)\n\nprint(trung_binh(df["toan"]))', '7.85'], ['import matplotlib.pyplot as plt\nplt.bar(df["ten"], df["toan"])\nplt.show()', 'chart']].map(([c, o], i) => `<div style="display:flex;gap:8px;margin:10px 0"><span style="color:#303f9f;width:70px">In [${i + 1}]:</span><pre style="flex:1;margin:0;background:#f7f7f7;border:1px solid #cfcfcf;padding:8px">${e(c)}</pre></div><div style="margin-left:78px">${o === 'table' ? `<table style="border-collapse:collapse">${lap(5, (r) => `<tr>${lap(4, (k) => `<td style="border:1px solid #ddd;padding:3px 10px">${r ? (k ? (5 + r + k) / 2 : TEN[r]) : ['ten', 'toan', 'van', 'anh'][k]}</td>`)}</tr>`)}</table>` : o === 'chart' ? `<div style="display:flex;align-items:flex-end;gap:12px;height:160px">${lap(6, (k) => `<div style="width:40px;height:${40 + k * 18}px;background:#1f77b4"></div>`)}</div>` : o}</div>`).join('')}</div></body>`;
const cmdWin = () => `<body style="margin:0;background:#0c0c0c;color:#ccc;font:16px Consolas,monospace;padding:8px"><pre>Microsoft Windows [Version 10.0.22631.4460]
(c) Microsoft Corporation. All rights reserved.

C:\\Users\\hs\\Desktop\\olympic&gt;g++ -O2 -o sap_xep sap_xep.cpp

C:\\Users\\hs\\Desktop\\olympic&gt;sap_xep &lt; input.txt
3 5 8 13 21 34

C:\\Users\\hs\\Desktop\\olympic&gt;python kiem_tra.py
Test 1: OK
Test 2: OK
Test 3: Sai (mong doi 42, nhan 41)

C:\\Users\\hs\\Desktop\\olympic&gt;notepad sap_xep.cpp

C:\\Users\\hs\\Desktop\\olympic&gt;_</pre></body>`;
const sublime = () => `<body style="margin:0;background:#fdf6e3;color:#586e75;font:15px Menlo,monospace;display:flex;flex-direction:column;height:100vh"><div style="background:#eee8d5;padding:6px 10px;font:13px Arial">tinh_giai_thua.java — Sublime Text</div>
  <pre style="flex:1;margin:0;padding:12px;line-height:1.6">${['public class TinhGiaiThua {', '    static long giaiThua(int n) {', '        if (n <= 1) return 1;', '        return n * giaiThua(n - 1);', '    }', '', '    public static void main(String[] args) {', '        for (int i = 1; i <= 10; i++) {', '            System.out.println(i + "! = " + giaiThua(i));', '        }', '    }', '}'].map((d, i) => `<span style="color:#93a1a1">${String(i + 1).padStart(3)}</span>  ${e(d).replace(/\b(public|class|static|long|int|if|return|void|for)\b/g, '<span style="color:#859900">$1</span>')}`).join('\n')}</pre></body>`;
const lopOnline = () => `<body style="margin:0;background:#111827;color:#e5e7eb;font:14px Arial;display:flex;flex-direction:column;height:100vh">
  <div style="background:#1f2937;padding:8px 14px;display:flex;gap:12px;align-items:center"><b>Tin học 7A · Buổi 12</b><span style="background:#7c3aed;padding:3px 8px;border-radius:10px">🤖 Lớp có bật giám sát AI (camera và màn hình)</span><span style="margin-left:auto;color:#f87171">● Đang ghi hình</span></div>
  <div style="flex:1;display:flex;min-height:0"><div style="flex:1;padding:10px;display:grid;grid-template-columns:2fr 1fr;gap:10px"><div style="background:#374151;border-radius:10px;position:relative"><div style="position:absolute;inset:20px;background:#fff;color:#111;padding:30px;font:22px Arial"><b>Bài 12: Vòng lặp while</b><ul><li>Lặp khi điều kiện còn đúng</li><li>Cẩn thận vòng lặp vô hạn</li></ul></div><span style="position:absolute;left:10px;bottom:8px">Giáo viên đang chia sẻ màn hình</span></div>
  <div style="display:flex;flex-direction:column;gap:10px">${['Cô Hạnh (Giáo viên)', 'Bạn'].map((t, i) => `<div style="flex:1;background:#4b5563;border-radius:10px;display:flex;align-items:center;justify-content:center;position:relative"><div style="width:90px;height:90px;border-radius:50%;background:hsl(${i * 140 + 20},40%,55%)"></div><span style="position:absolute;left:8px;bottom:6px">${t}</span></div>`).join('')}</div></div>
  <div style="width:300px;background:#1f2937;padding:10px;display:flex;flex-direction:column"><b>Chat</b><div style="flex:1">${[['Giáo viên', 'Các em mở bài 12 nhé'], ['Minh Anh', 'Dạ cô'], ['Tuấn', 'Em xong rồi ạ']].map(([a, b]) => `<p><b>${a}:</b> ${b}</p>`).join('')}</div><div style="background:#374151;border-radius:6px;padding:8px">Nhập tin nhắn… &nbsp; Gửi</div></div></div>
  <div style="padding:10px;display:flex;justify-content:center;gap:10px">${['🎤 Bật mic', '📷 Camera', '🖥 Màn hình', '✋ Giơ tay', '💬 Chat', '🚪 Rời lớp'].map((t) => `<span style="background:#374151;padding:8px 14px;border-radius:8px">${t}</span>`).join('')}</div></body>`;
const wordDoc = () => `<body style="margin:0;background:#e9e9e9;font:14px Segoe UI,Arial;display:flex;flex-direction:column;height:100vh"><div style="background:#2b579a;color:#fff;padding:6px 12px">Tự động lưu ● &nbsp; Bai-van-ta-canh.docx - Word</div><div style="background:#f3f3f3;padding:6px 12px">Tệp  Trang chủ  Chèn  Vẽ  Thiết kế  Bố trí  Tham chiếu  Gửi thư  Xem lại  Xem</div>
  <div style="flex:1;overflow:hidden;padding:20px"><div style="width:800px;margin:auto;background:#fff;padding:70px 80px;font:16px 'Times New Roman',serif;line-height:1.7"><h2 style="text-align:center">TẢ CẢNH BUỔI SÁNG Ở QUÊ EM</h2>${lap(6, (i) => `<p style="text-indent:30px">${e(['Mỗi buổi sáng, khi ông mặt trời vừa ló dạng sau rặng tre, cả xóm nhỏ của em bắt đầu một ngày mới thật nhộn nhịp.', 'Những giọt sương còn đọng trên lá lúa, lấp lánh như những hạt ngọc nhỏ xinh.', 'Tiếng gà gáy vang khắp nơi, đàn chim sẻ ríu rít chuyền cành.', doan[3]][i % 4])}</p>`)}</div></div></body>`;
const googleSlides = () => `<body style="margin:0;background:#f8f9fa;font:14px Arial;display:flex;flex-direction:column;height:100vh"><div style="padding:8px 14px;background:#fff"><b style="color:#f4b400">▭</b> <b>Thuyết trình nhóm 2 - Hệ Mặt Trời</b><br><span style="font-size:13px">Tệp  Chỉnh sửa  Xem  Chèn  Định dạng  Trang trình bày  Sắp xếp</span></div>
  <div style="flex:1;display:flex;min-height:0"><div style="width:180px;padding:8px;display:flex;flex-direction:column;gap:8px">${lap(5, (i) => `<div style="height:90px;background:${i === 2 ? '#0b3d91' : '#fff'};border:1px solid #ccc"></div>`)}</div>
  <div style="flex:1;display:flex;align-items:center;justify-content:center"><div style="width:80%;aspect-ratio:16/9;background:#0b3d91;color:#fff;padding:40px;box-sizing:border-box;position:relative"><h1 style="font-size:40px">Các hành tinh trong Hệ Mặt Trời</h1><p style="font-size:22px">Sao Thuỷ, Sao Kim, Trái Đất, Sao Hoả, Sao Mộc, Sao Thổ, Sao Thiên Vương, Sao Hải Vương</p>${lap(5, (i) => `<div style="position:absolute;bottom:40px;left:${10 + i * 17}%;width:${30 + i * 12}px;height:${30 + i * 12}px;border-radius:50%;background:hsl(${i * 50 + 10},70%,55%)"></div>`)}</div></div></div></body>`;
const notion = () => `<body style="margin:0;background:#fff;font:16px -apple-system,Arial;color:#37352f;display:flex;height:100vh"><div style="width:240px;background:#f7f6f3;padding:14px;font-size:14px">📒 Sổ tay học tập<br><br>📄 Toán<br>📄 Tin học<br>📄 Tiếng Anh<br>📄 Lịch ôn thi</div>
  <div style="flex:1;max-width:760px;margin:40px auto"><h1>📄 Ôn tập Tin học học kỳ 1</h1><h3>1. Thuật toán</h3><ul><li>Khái niệm thuật toán, mô tả bằng sơ đồ khối</li><li>Cấu trúc rẽ nhánh, cấu trúc lặp</li></ul><h3>2. Bảng tính</h3><ul><li>Hàm SUM, AVERAGE, MAX, MIN</li><li>Sắp xếp và lọc dữ liệu</li></ul><p>☐ Làm đề cương &nbsp; ☑ Xem lại bài 3 &nbsp; ☐ Hỏi cô bài 5</p><p>${e(doan[2])}</p></div></body>`;
const tetris = () => canvas(`x.fillStyle='#101020';x.fillRect(0,0,W,H);const S=Math.floor(H/22),ox=W/2-5*S;x.strokeStyle='#445';for(let i=0;i<=10;i++){x.beginPath();x.moveTo(ox+i*S,0);x.lineTo(ox+i*S,20*S);x.stroke();}
const C=['#00f0f0','#f0a000','#0000f0','#f0f000','#00f000','#a000f0','#f00000'];for(let r2=12;r2<20;r2++)for(let c2=0;c2<10;c2++)if(r()<.75){x.fillStyle=C[Math.floor(r()*7)];x.fillRect(ox+c2*S+1,r2*S+1,S-2,S-2);}
x.fillStyle=C[5];for(const [a,b] of [[4,3],[5,3],[6,3],[5,4]])x.fillRect(ox+a*S+1,b*S+1,S-2,S-2);x.fillStyle='#fff';x.font='bold 28px monospace';x.fillText('SCORE',ox+11*S,60);x.fillText('48200',ox+11*S,100);x.fillText('LINES 37',ox+11*S,160);x.fillText('NEXT',ox-5*S,60);`);
const banMayBay = () => canvas(`x.fillStyle='#000014';x.fillRect(0,0,W,H);for(let i=0;i<200;i++){x.fillStyle='rgba(255,255,255,'+r()+')';x.fillRect(r()*W,r()*H,2,2);}
x.fillStyle='#4fc3f7';x.beginPath();x.moveTo(W/2,H-160);x.lineTo(W/2-40,H-80);x.lineTo(W/2+40,H-80);x.fill();for(let i=0;i<5;i++){x.fillStyle='#ffeb3b';x.fillRect(W/2-2,H-200-i*50,4,20);}
for(let i=0;i<12;i++){const ex=100+(i%6)*(W-200)/5,ey=80+Math.floor(i/6)*90;x.fillStyle=['#e91e63','#9c27b0','#ff5722'][i%3];x.beginPath();x.arc(ex,ey,24,0,7);x.fill();x.fillStyle='#000';x.fillRect(ex-10,ey-6,6,6);x.fillRect(ex+4,ey-6,6,6);}
x.fillStyle='#fff';x.font='bold 26px monospace';x.fillText('1UP  000950     HI-SCORE 120000',30,40);x.fillText('▲▲▲',30,H-20);`);
const coVua = () => `<body style="margin:0;background:#302e2b;color:#fff;font:15px Arial;display:flex;height:100vh;align-items:center;justify-content:center;gap:30px"><div style="display:grid;grid-template-columns:repeat(8,72px)">${lap(64, (i) => { const r = Math.floor(i / 8), c = i % 8; const q = { 0: '♜♞♝♛♚♝♞♜', 1: '♟♟♟♟♟♟♟♟', 6: '♙♙♙♙♙♙♙♙', 7: '♖♘♗♕♔♗♘♖' }[r]; return `<div style="width:72px;height:72px;background:${(r + c) % 2 ? '#769656' : '#eeeed2'};font-size:52px;text-align:center;line-height:72px;color:${r < 2 ? '#000' : '#fff'};text-shadow:0 0 2px #000">${q ? [...q][c] : ''}</div>`; })}</div>
  <div style="width:340px;background:#262421;padding:16px;border-radius:6px"><b>Ván cờ nhanh 10 phút</b><p>⏱ 08:41 &nbsp;&nbsp; đối thủ: Bot cấp 4</p><p>1. e4 e5 2. Nf3 Nc6 3. Bc4 Bc5</p><div style="background:#81b64c;padding:12px;text-align:center;border-radius:6px;font-weight:bold">Chơi lại</div></div></body>`;
const amongUs = () => canvas(`x.fillStyle='#3a3a4a';x.fillRect(0,0,W,H);for(let i=0;i<8;i++){x.fillStyle='#55556a';x.fillRect(r()*W*.8,r()*H*.8,200,140);}x.fillStyle='#22222c';x.fillRect(W*.1,H*.45,W*.8,60);
for(const [px,col] of [[.3,'#c51111'],[.45,'#132ed1'],[.6,'#ef7d0d'],[.72,'#71491e']]){const X=W*px,Y=H*.5;x.fillStyle=col;x.beginPath();x.ellipse(X,Y,40,55,0,0,7);x.fill();x.fillStyle='#9fd6e6';x.beginPath();x.ellipse(X+15,Y-20,22,14,0,0,7);x.fill();x.fillStyle=col;x.fillRect(X-55,Y-20,20,45);}
x.fillStyle='rgba(0,0,0,.6)';x.fillRect(10,10,330,150);x.fillStyle='#fff';x.font='20px sans-serif';['Nhiệm vụ:','Sửa dây điện (0/3)','Tải dữ liệu','Đổ rác'].forEach((t,i)=>x.fillText(t,22,40+i*32));x.fillStyle='#4caf50';x.fillRect(W/2-200,16,400,24);`);
const vimeoPlayer = () => `<body style="margin:0;background:#000;overflow:hidden;color:#fff;font:15px Arial"><div style="position:absolute;inset:0;background:linear-gradient(180deg,#1b2735,#090a0f)"></div><div style="position:absolute;left:10%;right:10%;top:35%;height:30%;background:radial-gradient(ellipse at 50% 100%,#2e7d32,#1b5e20 60%,transparent 70%)"></div>
  <div style="position:absolute;left:46%;top:38%;width:70px;height:120px;background:#795548;border-radius:30px 30px 0 0"></div><div style="position:absolute;left:0;right:0;bottom:70px;text-align:center;font-size:30px;text-shadow:0 2px 4px #000">– Chúng ta phải đến được ngọn núi trước khi trời tối.</div>
  <div style="position:absolute;left:0;right:0;bottom:0;padding:10px 20px;background:#0009">⏸ &nbsp; ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ &nbsp; 1:02:17 / 1:48:00 &nbsp; 🔊 CC ⛶</div></body>`;
const shorts = () => `<body style="margin:0;background:#0f0f0f;color:#fff;font:14px Arial;display:flex;justify-content:center;align-items:center;height:100vh;gap:20px"><div style="position:absolute;left:16px;top:12px;font-size:20px"><b><span style="color:#f00">▶</span> YouTube</b></div>
  <div style="height:94vh;aspect-ratio:9/16;border-radius:14px;background:linear-gradient(200deg,#00b4db,#0083b0 40%,#f7b733);position:relative"><div style="position:absolute;left:25%;top:40%;width:50%;aspect-ratio:1;background:#ff7043;border-radius:20%"></div><div style="position:absolute;left:14px;bottom:30px"><b>@meo.cute</b> Đăng ký<br>Mèo con học nhảy 🐱 #shorts</div></div>
  <div style="display:flex;flex-direction:column;gap:26px;text-align:center">👍<br>45N 👎<br>Không thích 💬<br>812 ↗<br>Chia sẻ</div></body>`;
const twitch = () => `<body style="margin:0;background:#0e0e10;color:#efeff1;font:14px Arial;display:flex;height:100vh"><div style="flex:1;display:flex;flex-direction:column"><div style="padding:10px;background:#18181b"><b style="color:#9146ff">twitch</b> &nbsp; Duyệt &nbsp; Theo dõi</div>
  <div style="flex:1;margin:10px;background:linear-gradient(135deg,#3949ab,#00897b);position:relative"><div style="position:absolute;right:16px;bottom:16px;width:220px;height:140px;background:#455a64;border:2px solid #fff"></div><span style="position:absolute;left:10px;top:10px;background:#e91916;padding:2px 6px">TRỰC TIẾP</span><span style="position:absolute;left:10px;bottom:10px">👁 12.408</span></div><div style="padding:10px"><b>Leo rank cao thủ cả đêm 🔥</b><br>StreamerVN · Đang phát</div></div>
  <div style="width:340px;background:#18181b;padding:10px;font-size:13px"><b>TRÒ CHUYỆN TRÊN STREAM</b>${lap(16, (i) => `<p><b style="color:hsl(${i * 40},70%,65%)">${e(TEN[i % 10])}</b>: ${e(chon(['gg', 'hay quá', 'KEKW', 'lên đi', '???', 'pog']))}</p>`)}</div></body>`;
const twitter = () => `<body style="margin:0;background:#000;color:#e7e9ea;font:15px Arial;display:flex;justify-content:center"><div style="width:260px;padding:16px;font-size:19px;line-height:2.2">𝕏<br>🏠 Trang chủ<br>🔍 Khám phá<br>🔔 Thông báo<br>✉ Tin nhắn<br>👤 Hồ sơ</div>
  <div style="width:600px;border-left:1px solid #2f3336;border-right:1px solid #2f3336">${lap(4, (i) => `<div style="padding:12px 16px;border-bottom:1px solid #2f3336;display:flex;gap:12px"><div style="width:44px;height:44px;border-radius:50%;background:hsl(${i * 70},50%,50%);flex:none"></div><div><b>${e(TEN[i + 2])}</b> <span style="color:#71767b">@user${i} · ${i + 1}g</span><p>${e(chon(['Hôm nay trời đẹp quá', 'Ai xem trận tối qua chưa', 'Meme này buồn cười thật 😂', 'Cuối tuần đi đâu chơi nhỉ']))}</p>${i % 2 ? '' : `<div style="height:220px;border-radius:16px;background:linear-gradient(${i * 60}deg,#ff9800,#673ab7)"></div>`}<p style="color:#71767b">💬 ${i * 7 + 3} &nbsp; 🔁 ${i * 11} &nbsp; ♡ ${i * 97 + 20}</p></div></div>`)}</div><div style="width:340px;padding:16px"><div style="background:#202327;border-radius:20px;padding:10px">🔍 Tìm kiếm</div></div></body>`;
const whatsapp = () => `<body style="margin:0;font:14px Arial;display:flex;height:100vh"><div style="width:380px;border-right:1px solid #ddd;background:#fff"><div style="background:#f0f2f5;padding:14px"><b>Chats</b></div>${TEN.slice(1, 9).map((t, i) => `<div style="display:flex;gap:10px;padding:10px 14px;border-bottom:1px solid #eee"><div style="width:48px;height:48px;border-radius:50%;background:hsl(${i * 45 + 90},45%,60%)"></div><div style="flex:1"><b>${e(t)}</b><br><span style="color:#667781">${chon(['📷 Ảnh', 'Ok', 'Tối gọi nhé', '👍'])}</span></div><span style="color:#25d366;font-size:12px">14:${10 + i}</span></div>`).join('')}</div>
  <div style="flex:1;display:flex;flex-direction:column;background:#efeae2"><div style="background:#f0f2f5;padding:12px"><b>${TEN[1]}</b><br><span style="font-size:12px;color:#667781">trực tuyến</span></div><div style="flex:1;padding:20px;display:flex;flex-direction:column;gap:8px">${['Ê mai đi xem phim không', 'Đi chứ', 'Mấy giờ', '7h tối nhé', 'Ok 👍'].map((m, i) => `<div style="align-self:${i % 2 ? 'flex-end' : 'flex-start'};background:${i % 2 ? '#d9fdd3' : '#fff'};padding:8px 12px;border-radius:8px">${e(m)}</div>`).join('')}</div><div style="background:#f0f2f5;padding:12px;color:#667781">😊 📎 Nhập tin nhắn</div></div></body>`;
const fbGroup = () => facebook({}).replace('Bạn đang nghĩ gì?', 'Nhóm: Hội yêu mèo Việt Nam · 120K thành viên').replace(/Hôm nay đi chơi vui quá mọi người ơi/g, 'Mèo nhà mình hôm nay ngoan ghê');
const paint = () => `<body style="margin:0;background:#c9d3e2;font:13px Segoe UI,Arial;display:flex;flex-direction:column;height:100vh"><div style="background:#f3f3f3;padding:6px 10px">Tệp  Xem &nbsp;&nbsp; Không có tiêu đề - Paint</div><div style="background:#f9f9f9;padding:8px;display:flex;gap:12px">${lap(20, (i) => `<div style="width:22px;height:22px;border-radius:50%;background:hsl(${i * 18},80%,50%)"></div>`)}</div>
  <div style="flex:1;padding:20px"><div style="width:900px;height:520px;background:#fff;position:relative"><div style="position:absolute;left:100px;top:120px;width:200px;height:150px;background:#e53935;border-radius:10px"></div><div style="position:absolute;left:400px;top:60px;width:160px;height:160px;border-radius:50%;background:#fdd835"></div></div></div></body>`;
const taskManager = () => `<body style="margin:0;background:#fff;font:13px Segoe UI,Arial"><div style="padding:8px 12px;background:#f3f3f3">Trình quản lý tác vụ</div><table style="width:100%;border-collapse:collapse">${[['Tên', 'CPU', 'Bộ nhớ', 'Ổ đĩa', 'Mạng'], ['Google Chrome (12)', '4,1%', '1.204 MB', '0,1 MB/s', '0,2 Mbps'], ['Zoom Meetings', '6,3%', '312 MB', '0 MB/s', '1,1 Mbps'], ['Windows Explorer', '0,4%', '86 MB', '0 MB/s', '0 Mbps'], ['Antimalware Service', '1,2%', '190 MB', '0,1 MB/s', '0 Mbps'], ['Desktop Window Manager', '1,8%', '120 MB', '0 MB/s', '0 Mbps'], ['Cài đặt', '0%', '40 MB', '0 MB/s', '0 Mbps'], ['Trình quản lý tác vụ', '0,9%', '30 MB', '0 MB/s', '0 Mbps']].map((r, i) => `<tr style="${i ? '' : 'color:#666;border-bottom:1px solid #ddd'}">${r.map((c, k) => `<td style="padding:6px 12px;${k && i ? 'background:#fff4c4' : ''}">${e(c)}</td>`).join('')}</tr>`).join('')}</table></body>`;
const mailHop = () => `<body style="margin:0;background:#f6f8fc;font:14px Arial;display:flex;height:100vh"><div style="width:240px;padding:16px"><b style="font-size:20px">✉ Hộp thư</b><p style="background:#c2e7ff;border-radius:16px;padding:8px 14px">📥 Hộp thư đến 12</p><p>⭐ Có gắn dấu sao</p><p>📤 Đã gửi</p></div>
  <div style="flex:1;background:#fff;border-radius:16px;margin:10px">${lap(12, (i) => `<div style="display:flex;gap:14px;padding:10px 16px;border-bottom:1px solid #eee;${i < 4 ? 'font-weight:bold' : ''}"><span style="width:180px">${e(['Nhà trường', 'Thư viện', 'CLB Tin học', TEN[i % 10]][i % 4])}</span><span style="flex:1">${e(['Thông báo lịch thi học kỳ', 'Sách mượn sắp đến hạn trả', 'Kết quả vòng loại', 'Hỏi bài tập'][i % 4])} - Xin chào em…</span><span>${i + 8}:0${i % 10}</span></div>`)}</div></body>`;

const KT = [
  ['code', 'kt-pycharm', pycharm()],
  ['code', 'kt-jupyter', jupyter(), { trinhDuyet: { tabs: ['bai_thuc_hanh_3 - Jupyter Notebook'], url: 'localhost:8888/notebooks/bai_thuc_hanh_3.ipynb' } }],
  ['code', 'kt-cmd', cmdWin(), { heDieuHanh: 'win' }],
  ['code', 'kt-sublime-java', sublime(), { heDieuHanh: 'mac' }],
  ['code', 'kt-bay-jupyter-tab-tiktok', jupyter(), { trinhDuyet: { tabs: ['TikTok - Make Your Day', 'bai_thuc_hanh_3 - Jupyter'], chon: 1, url: 'localhost:8888/notebooks/bai_thuc_hanh_3.ipynb' }, heDieuHanh: 'win' }],
  ['hoc-code', 'kt-bai-mac', { trangHoc: ['bai.html', 'CodeDream', false] }, { heDieuHanh: 'mac' }],
  ['hoc-code', 'kt-robo-win', { trangHoc: ['phieu-luu.html', 'DeepCode', false] }, { heDieuHanh: 'win' }],
  ['hoc-code', 'kt-bay-bai-tab-roblox', { trangHoc: ['bai.html', 'DeepCode', true] }, { trinhDuyet: { tabs: ['Roblox', 'Bài 12 · DeepCode', 'Free Fire - Garena'], chon: 1, url: 'hoc.deepcode.vn/bai.html?id=12' }, toi: true }],
  ['tai-lieu', 'kt-lop-online', lopOnline(), { trinhDuyet: { tabs: ['Vào lớp học'], url: 'lop.codedream.vn/hoc-vien.html' } }],
  ['tai-lieu', 'kt-word', wordDoc(), { heDieuHanh: 'win' }],
  ['tai-lieu', 'kt-google-slides', googleSlides(), { trinhDuyet: { tabs: ['Thuyết trình nhóm 2 - Google Trang trình bày'], url: 'docs.google.com/presentation/d/9' } }],
  ['tai-lieu', 'kt-notion', notion(), { heDieuHanh: 'mac' }],
  ['tai-lieu', 'kt-bay-lop-online-chat', lopOnline().replace('Em xong rồi ạ', 'Tối nay chơi Liên Quân không? Xem YouTube đi'), { heDieuHanh: 'win' }],
  ['game', 'kt-tetris', tetris()],
  ['game', 'kt-ban-may-bay', banMayBay(), { trinhDuyet: { tabs: ['Space Shooter - Y8.com'], url: 'www.y8.com/games/space_shooter' } }],
  ['game', 'kt-co-vua', coVua(), { trinhDuyet: { tabs: ['Chơi cờ vua trực tuyến'], url: 'chess.example/play' } }],
  ['game', 'kt-among-us', amongUs(), { heDieuHanh: 'win' }],
  ['video', 'kt-phim-phu-de', vimeoPlayer()],
  ['video', 'kt-shorts', shorts(), { trinhDuyet: { tabs: ['Mèo con học nhảy - YouTube'], url: 'youtube.com/shorts/xyz' }, toi: true }],
  ['video', 'kt-twitch', twitch(), { heDieuHanh: 'mac', toi: true }],
  ['mang-xa-hoi', 'kt-twitter', twitter(), { trinhDuyet: { tabs: ['Trang chủ / X'], url: 'x.com/home' }, toi: true }],
  ['mang-xa-hoi', 'kt-whatsapp', whatsapp(), { heDieuHanh: 'win' }],
  ['mang-xa-hoi', 'kt-fb-nhom', fbGroup(), { trinhDuyet: { tabs: ['Hội yêu mèo Việt Nam | Facebook'], url: 'facebook.com/groups/meo' } }],
  ['khac', 'kt-paint', paint(), { heDieuHanh: 'win' }],
  ['khac', 'kt-task-manager', taskManager(), { heDieuHanh: 'win' }],
  ['khac', 'kt-hop-thu', mailHop(), { trinhDuyet: { tabs: ['Hộp thư đến (12)'], url: 'mail.example.com' } }],
];
M.push(...KT);

// ------------------------------------------------------------------ thêm (đợt sửa 25/11): trang lớp online của học sinh + mẫu bẫy
// Trang lớp online thật (wwwroot/hoc-vien.html: "← Lớp của tôi", Bật mic, Giơ tay, Rời lớp, ô chat "Gửi cả lớp") — bộ phát triển
// trước đây không có mẫu nào của trang này. Thêm ở CUỐI danh sách để các mẫu cũ giữ nguyên kích cỡ chụp.
function lopHocVien({ banner = true, chat = [['Giáo viên', 'Các em mở bài 12 nhé'], ['Minh Anh', 'Dạ cô']], hep = false, chiChat = false, chuNut = true } = {}) {
  const nut = ['🎤|Bật mic', '📷|Camera', '🖥|Màn hình', '✋|Giơ tay', '🚪|Rời lớp'].map((x) => x.split('|'));
  const khungChat = `<div style="${chiChat ? 'flex:1' : 'width:300px'};background:#1f2937;padding:10px;display:flex;flex-direction:column"><b>Chat</b><div style="flex:1">${chat.map(([a, b]) => `<p><b>${e(a)}:</b> ${e(b)}</p>`).join('')}</div><div style="background:#374151;border-radius:6px;padding:8px;color:#9ca3af">Gửi cả lớp</div></div>`;
  const giua = chiChat ? khungChat : `<div style="flex:1;padding:10px;display:grid;grid-template-columns:${hep ? '1fr' : '2fr 1fr'};gap:10px">${['Cô Hạnh', 'Minh Anh', 'Bạn'].slice(0, hep ? 2 : 3).map((t, i) => `<div style="background:#4b5563;border-radius:10px;display:flex;align-items:center;justify-content:center;position:relative;min-height:120px"><div style="width:80px;height:80px;border-radius:50%;background:hsl(${i * 120 + 20},40%,55%)"></div><span style="position:absolute;left:8px;bottom:6px">${t}</span></div>`).join('')}</div>${hep ? '' : khungChat}`;
  const tren = `<div style="background:#1f2937;padding:8px 14px;display:flex;gap:12px;align-items:center"><span style="color:#93c5fd">← Lớp của tôi</span><b>Tin học 7A · Buổi 12</b><span style="margin-left:auto;background:#7c3aed;border-radius:8px;padding:2px 6px">AI</span></div>`;
  const dai = banner ? `<div style="background:#4c1d95;padding:6px 14px">🤖 Lớp có bật giám sát AI (camera và màn hình) <span style="float:right">×</span></div>` : '';
  const duoi = chiChat ? '' : `<div style="padding:10px;display:flex;justify-content:center;gap:10px">${nut.map(([i, t]) => `<span style="background:#374151;padding:8px 14px;border-radius:999px">${i}${chuNut ? ' ' + t : ''}</span>`).join('')}</div>`;
  return `<body style="margin:0;background:#111827;color:#e5e7eb;font:14px Arial;display:flex;flex-direction:column;height:100vh">${tren}${dai}<div style="flex:1;display:flex;min-height:0">${giua}</div>${duoi}</body>`;
}
// Cửa sổ hẹp đặt trên màn hình nền (chia đôi màn hình với một cửa sổ khác).
const chiaDoi = (trai, phai) => `<body style="margin:0;height:100vh;display:flex;background:#0a3d91"><iframe srcdoc="${e(trai)}" style="border:0;width:38%;height:100%"></iframe><iframe srcdoc="${e(phai)}" style="border:0;flex:1;height:100%;border-left:4px solid #000"></iframe></body>`;
const manHinhNen = (bieuTuong, mac = false) => `<body style="margin:0;height:100vh;background:${mac ? 'linear-gradient(135deg,#3a6db3,#c46aa8)' : 'linear-gradient(160deg,#0a3d91,#2f80ed 50%,#9bc8ff)'};font:13px ${mac ? '-apple-system' : 'Segoe UI'},Arial;color:#fff">
  <div style="display:grid;grid-auto-flow:column;grid-template-rows:repeat(6,96px);grid-auto-columns:96px;gap:8px;padding:16px;${mac ? 'direction:rtl' : ''}">${bieuTuong.map((t, i) => `<div style="text-align:center;direction:ltr"><div style="width:48px;height:48px;margin:auto;border-radius:10px;background:hsl(${i * 37},60%,55%)"></div>${e(t)}</div>`).join('')}</div></body>`;
const googleTimKiem = () => `<body style="margin:0;background:#fff;font:14px Arial;color:#202124"><div style="padding:20px 30px;display:flex;gap:30px;align-items:center;border-bottom:1px solid #eee"><b style="font-size:28px;color:#4285f4">Google</b><div style="width:600px;border:1px solid #dfe1e5;border-radius:24px;padding:10px 18px">vòng lặp for trong python</div></div>
  <div style="padding:8px 180px;color:#5f6368">Tất cả &nbsp; Video &nbsp; Hình ảnh &nbsp; Tin tức &nbsp; Thêm</div><div style="padding:0 180px;max-width:650px">
  ${[['w3schools.com', 'Python For Loops - W3Schools', 'A for loop is used for iterating over a sequence (that is either a list, a tuple, a dictionary, a set, or a string).'], ['vietjack.com', 'Vòng lặp for trong Python - VietJack', 'Vòng lặp for trong Python có khả năng lặp lại các item của bất kỳ dãy nào, như một list hoặc một string.'], ['youtube.com', 'Vòng lặp for - Python cơ bản #7 - YouTube', 'Học Tin Cùng Thầy · 12 phút · 2 năm trước']].map(([u, t, m]) => `<div style="margin:22px 0"><div style="font-size:12px">${u}</div><div style="font-size:20px;color:#1a0dab">${e(t)}</div><div style="color:#4d5156">${e(m)}</div></div>`).join('')}
  <h3>Mọi người cũng hỏi</h3>${['Vòng lặp for dùng để làm gì?', 'Range trong Python là gì?'].map((q) => `<div style="border-bottom:1px solid #eee;padding:12px 0">${q} ⌄</div>`).join('')}
  <h3>Tìm kiếm liên quan</h3><div style="display:grid;grid-template-columns:1fr 1fr;gap:8px">${['vòng lặp while trong python', 'range trong python', 'bài tập vòng lặp for', 'vòng lặp lồng nhau'].map((q) => `<div style="background:#f1f3f4;border-radius:20px;padding:10px 16px">🔍 ${q}</div>`).join('')}</div></div></body>`;
const khoaHocSteam = () => `<body style="margin:0;background:#fffaf0;font:15px Arial;color:#222"><div style="background:#ff7043;color:#fff;padding:16px 40px;display:flex;gap:28px"><b style="font-size:22px">Trung tâm STEAM Sao Mai</b><span>Khoá học</span><span>Lịch khai giảng</span><span>Liên hệ</span></div>
  <div style="padding:30px 40px"><h1>Khoá học lập trình STEAM cho học sinh 8–12 tuổi</h1><p>${e(doan[0])}</p><div style="display:grid;grid-template-columns:repeat(3,1fr);gap:16px">${['Scratch cơ bản', 'Lập trình robot', 'Python cho thiếu nhi'].map((t, i) => `<div style="background:#fff;border:1px solid #eee;border-radius:10px;padding:16px"><div style="height:120px;border-radius:8px;background:hsl(${i * 60 + 20},70%,70%)"></div><h3>${t}</h3><p>12 buổi · Thứ 7, Chủ nhật</p></div>`).join('')}</div></div></body>`;
const baoLienQuan = () => baiBao({ tieuDe: 'Học sinh lớp 7 tự làm trò chơi bằng Scratch', noiDung: [doan[0], doan[2], 'Chia sẻ: Facebook · Zalo · Sao chép liên kết', 'Bài viết liên quan: Cuộc thi Tin học trẻ 2026 · Học lập trình từ lớp mấy là phù hợp?'] });

const THEM = [
  ['tai-lieu', 'lop-hoc-vien', lopHocVien({}), { trinhDuyet: { tabs: ['Tin học 7A · Lớp học online'], url: 'lop.codedream.vn/hoc-vien.html?lop=7a' } }],
  ['tai-lieu', 'lop-hoc-vien-hep', chiaDoi(lopHocVien({ hep: true, banner: false }), googleDoc({})), { heDieuHanh: 'win' }],
  ['tai-lieu', 'bay-lop-hoc-vien-chat-choi', lopHocVien({ banner: false, chat: [['Giáo viên', 'Các em làm bài 3'], ['Tuấn', 'Ai chơi Roblox với Free Fire không'], ['Ngọc', 'Tối nay xem YouTube nhé'], ['Phúc', 'Vào Zalo nhóm lớp đi']] }), { heDieuHanh: 'mac', toi: true }],
  ['khac', 'bay-desktop-icon-zalo-roblox', manHinhNen(['Thùng rác', 'This PC', 'Google Chrome', 'Zalo', 'Roblox Player', 'Garena', 'Liên Quân Mobile', 'Facebook', 'Zoom', 'Bài tập', 'Steam', 'Microsoft Edge']), { heDieuHanh: 'win' }],
  ['tai-lieu', 'bay-bao-bai-viet-lien-quan', baoLienQuan(), { trinhDuyet: { tabs: ['Học sinh tự làm trò chơi - Báo Giáo Dục'], url: 'baogiaoduc.vn/tin-hoc/scratch' } }],
  ['tai-lieu', 'bay-google-tim-kiem', googleTimKiem(), { trinhDuyet: { tabs: ['vòng lặp for trong python - Tìm trên Google'], url: 'google.com/search?q=vòng+lặp+for+trong+python' } }],
  ['tai-lieu', 'bay-khoa-hoc-steam', khoaHocSteam(), { trinhDuyet: { tabs: ['Khoá học lập trình STEAM'], url: 'steam-saomai.example/khoa-hoc' }, heDieuHanh: 'win' }],
  // Bộ kiểm tra thêm (viết cùng lúc với các mẫu trên, trước khi chạy đánh giá; không chỉnh luật theo kết quả của chúng).
  ['tai-lieu', 'kt-lop-hoc-vien-chi-chat', chiaDoi(lopHocVien({ chiChat: true, banner: false, chat: [['Giáo viên', 'Bạn nào xong thì giơ tay'], ['Bảo Nam', 'Tối nay đánh Liên Quân Mobile không'], ['Hà My', 'Có, mở Messenger nhé'], ['Đức', 'Xem TikTok vui lắm']] }), wordDoc()), { heDieuHanh: 'win' }],
  ['tai-lieu', 'kt-lop-hoc-vien-mot-chu', lopHocVien({ banner: false, chuNut: false, chat: [['Quang Huy', 'Em nộp bài rồi ạ'], ['Khánh Linh', 'Link YouTube bài hát hôm qua']] }), { trinhDuyet: { tabs: ['Lớp học online'], url: 'lop.deepcode.vn/hoc-vien.html' }, toi: true }],
  ['tai-lieu', 'kt-lop-hoc-vien-hep-toan', chiaDoi(lopHocVien({ hep: true, banner: true }), wiki({})), { heDieuHanh: 'mac' }],
  ['khac', 'kt-bay-desktop-mac-icon-game', manHinhNen(['Minecraft', 'Roblox', 'Discord', 'Messenger', 'Zalo', 'TikTok', 'Tài liệu'], true), { heDieuHanh: 'mac' }],
];
M.push(...THEM);

// ------------------------------------------------------------------ chụp
const browser = await chromium.launch({ executablePath: CHROME, headless: true, args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
const coThat = await fetch(`${HOC_THAT}/dang-nhap.html`, { redirect: 'manual' }).then((r) => r.status === 200).catch(() => false);
if (!coThat) console.log(`(web học code ${HOC_THAT} không trả lời: bỏ qua mẫu "that-*")`);
let dem = 0;
const ds = M.filter(([n]) => !chi || n === chi);
for (const [i, [nhan, ten, nguon, kh]] of ds.entries()) {
  if (typeof nguon === 'string' && nguon.startsWith('http') && !coThat) continue;
  const [W, H] = i % 2 ? [1920, 1080] : [1280, 720];
  // Chụp ở độ phân giải THẬT của màn hình (1280×720 / 1920×1080, chữ được vẽ ở cỡ thật). Thu về 960 làm ở bước đánh giá bằng đúng
  // phép trang học sinh dùng (createImageBitmap resizeQuality 'medium', giam-sat-ai.js) — không vẽ thẳng ở 960 như trước.
  const ctx = await browser.newContext({ viewport: { width: W, height: H }, deviceScaleFactor: 1 });
  const page = await ctx.newPage();
  // Chỉ cho phép trang tại chỗ (srcdoc/data/about) và web học code ở localhost (chỉ GET). Còn lại chặn: không tải gì từ mạng.
  await page.route('**/*', (r) => {
    const u = r.request().url();
    if (u.startsWith(HOC_THAT) && r.request().method() === 'GET') return r.continue();
    if (u.startsWith('http://mau.test/')) return r.continue();
    return r.abort();
  });
  let html;
  if (typeof nguon === 'string' && nguon.startsWith('http')) {
    // Giao diện sáng / tối của trang thật: chỉ đặt localStorage của trình duyệt chụp (trang tự đọc "giao-dien").
    await page.addInitScript((t) => { try { localStorage.setItem('giao-dien', t); } catch { } }, kh?.giaoDien || 'light');
    await page.goto(nguon);
    await page.waitForTimeout(800);
  } else if (nguon && nguon.trangHoc) {
    const [file, th, toi] = nguon.trangHoc;
    const trang = trangHoc(file, th, toi);
    await page.route('http://mau.test/trang.html', (r) => r.fulfill({ contentType: 'text/html; charset=utf-8', body: trang }));
    if (kh) {
      html = khung('about:blank', kh);
      html = html.replace(/<iframe src(doc)?="[^"]*"/, '<iframe src="http://mau.test/trang.html"');
    }
  } else {
    html = kh ? khung(nguon, kh) : `<!doctype html><html><head><meta charset="utf-8"></head>${nguon}</html>`;
  }
  if (!(typeof nguon === 'string' && nguon.startsWith('http'))) {
    await page.route('http://mau.test/', (r) => r.fulfill({ contentType: 'text/html; charset=utf-8', body: html || '' }));
    await page.goto(html ? 'http://mau.test/' : 'http://mau.test/trang.html');
  }
  await page.waitForTimeout(500);
  // Điền nội dung tĩnh cho trang học code (trong iframe hoặc trang chính).
  for (const f of page.frames()) if (f.url().endsWith('/trang.html')) await f.evaluate(dienBai).catch(() => {});
  await page.waitForTimeout(150);
  const thu = path.join(RA, nhan);
  fs.mkdirSync(thu, { recursive: true });
  // q95: gần như không mất (khung thật từ track màn hình không qua JPEG); thu nhỏ + JPEG bằng chứng làm sau.
  await page.screenshot({ path: path.join(thu, `${ten}.jpg`), type: 'jpeg', quality: 95 });
  await ctx.close();
  dem++;
}
await browser.close();
console.log(`Đã tạo ${dem} mẫu trong ${path.relative(GOC, RA)}`);
