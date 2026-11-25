// Đánh giá bộ phân loại màn hình CHẠY TRÊN TRÌNH DUYỆT trên bộ mẫu nhan-dien/danh-gia/mau/{nhan}/*.jpg, có giả lập máy yếu.
//   node hoc-online/nhan-dien-web/danh-gia/chay.mjs --cau-hinh 'anh=mobileclip-s0-fp16 ocr=v4' [--cau-hinh '…'] \
//        [--tiet-luu 1,4,6] [--so-mau-tre 12] [--chi-tre] [--coi] [--hien] [--khong-ghi]
// Mỗi cấu hình: Chrome hệ thống mới (playwright-core của tests/e2e, hồ sơ trống ⇒ nạp "lạnh"), máy chủ tĩnh 127.0.0.1 cổng ngẫu nhiên.
//  - tiết lưu đầu tiên (mặc định 1×): chạy CẢ bộ mẫu → độ chính xác như danh_gia.py + độ trễ;
//  - các tiết lưu sau (CDP Emulation.setCPUThrottlingRate 4×, 6×): nạp lại từ đầu, chạy --so-mau-tre ảnh (chia đều các nhãn) → độ trễ.
// Bộ nhớ: RSS lớn nhất của tiến trình renderer (và cả cây tiến trình Chrome) lấy mẫu mỗi 150 ms bằng `ps`; heap JS từ performance.memory.
// Cấu hình: anh=<khoá MO_HINH_ANH | -> ocr=<v4 | en-v3 | v4det-en-v3rec | -> det=<cạnh nhỏ ảnh det, 736> rong=<rộng ảnh OCR, 960>
//           toiUu=<all|basic|disabled> memPattern=0 ocrKhi=choi (chỉ OCR khi nhãn cao nhất của mô hình ảnh là nhãn chơi)
//           webgpu=1 luong=<số luồng wasm, cần --coi> ten=<tên in ra>
//           thuNho=<medium|high|low|pixelated>: phép thu mẫu (độ phân giải thật) về rộng 960 — mặc định 'medium' như giam-sat-ai.js
import { execFileSync } from 'node:child_process';
import { createRequire } from 'node:module';
import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { inChiSo, phanVi, tinhChiSo } from './chi-so.mjs';

const DIR = path.dirname(fileURLToPath(import.meta.url));
const WEB = path.dirname(DIR);
const HOC_ONLINE = path.dirname(WEB);
const require = createRequire(path.join(HOC_ONLINE, 'tests/e2e/package.json'));
const { chromium } = require('playwright-core');
const CHROME = process.env.CHROME || '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome';
const WWW = path.join(HOC_ONLINE, 'src/CodeDream.HocOnline/wwwroot');
const MAU = path.join(HOC_ONLINE, 'nhan-dien/danh-gia/mau');
const ND = path.join(WWW, 'nhan-dien'); // mô-đun + cau-hinh.json + vector câu mô tả mà trang học sinh dùng thật (mục 41.2)
const CAU_HINH = JSON.parse(fs.readFileSync(path.join(ND, 'cau-hinh.json'), 'utf8'));

const args = process.argv.slice(2);
const lay = (ten, md) => (args.includes(ten) ? args[args.indexOf(ten) + 1] : md);
const tatCa = (ten) => args.flatMap((a, i) => (a === ten ? [args[i + 1]] : []));
const tietLuu = lay('--tiet-luu', '1,4,6').split(',').map(Number);
const soMauTre = Number(lay('--so-mau-tre', '12'));
const coi = args.includes('--coi');
const dsCauHinh = tatCa('--cau-hinh').map((s) => Object.fromEntries(s.trim().split(/\s+/).map((kv) => kv.split('='))));
if (!dsCauHinh.length) dsCauHinh.push({ anh: 'mobileclip-s0-fp16', ocr: 'v4' });

// ------------------------------------------------------------------ máy chủ tĩnh (chỉ 127.0.0.1)
const KIEU = { '.html': 'text/html; charset=utf-8', '.mjs': 'text/javascript', '.js': 'text/javascript', '.wasm': 'application/wasm', '.json': 'application/json', '.onnx': 'application/octet-stream', '.jpg': 'image/jpeg' };
const tep = (p) => (fs.existsSync(p) && fs.statSync(p).isFile() ? p : null);
function timFile(url) {
  const u = decodeURIComponent(new URL(url, 'http://x').pathname);
  if (u.includes('..')) return null;
  if (u === '/' || u === '/trang.html') return tep(path.join(DIR, 'trang.html'));
  if (u.startsWith('/nhan-dien/')) return tep(path.join(ND, u.slice(11)));
  if (u.startsWith('/web/nhung/') || u.startsWith('/web/danh-gia/')) return tep(path.join(WEB, u.slice(5)));
  if (u.startsWith('/ort/')) return tep(path.join(WWW, 'lib/onnxruntime-web-1.31.1', u.slice(5)));
  if (u.startsWith('/mo-hinh/')) return tep(path.join(WWW, 'lib/mo-hinh-man-hinh-1', u.slice(9))) || tep(path.join(WEB, 'mo-hinh-thu', u.slice(9)));
  if (u.startsWith('/mau/')) return tep(path.join(MAU, u.slice(5)));
  return null;
}
const mayChu = http.createServer((yc, tl) => {
  const f = timFile(yc.url);
  const dau = { 'Cache-Control': 'no-store' };
  if (coi) Object.assign(dau, { 'Cross-Origin-Opener-Policy': 'same-origin', 'Cross-Origin-Embedder-Policy': 'require-corp' });
  if (!f) { tl.writeHead(404, dau); tl.end(); return; }
  tl.writeHead(200, { ...dau, 'Content-Type': KIEU[path.extname(f)] || 'application/octet-stream', 'Content-Length': fs.statSync(f).size });
  fs.createReadStream(f).pipe(tl);
});
await new Promise((ok) => mayChu.listen(0, '127.0.0.1', ok));
const GOC = `http://127.0.0.1:${mayChu.address().port}`;

// ------------------------------------------------------------------ bộ nhớ tiến trình
function cayTienTrinh(goc) {
  const ra = execFileSync('ps', ['-ax', '-o', 'pid=,ppid=,rss=,command='], { encoding: 'utf8', maxBuffer: 1 << 26 });
  const ds = ra.trim().split('\n').map((d) => { const m = d.trim().match(/^(\d+)\s+(\d+)\s+(\d+)\s+(.*)$/); return m && { pid: +m[1], ppid: +m[2], rss: +m[3] * 1024, lenh: m[4] }; }).filter(Boolean);
  const con = new Set([goc]);
  for (let doi = true; doi;) { doi = false; for (const p of ds) if (!con.has(p.pid) && con.has(p.ppid)) { con.add(p.pid); doi = true; } }
  const cua = ds.filter((p) => con.has(p.pid));
  return { tong: cua.reduce((s, p) => s + p.rss, 0), renderer: Math.max(0, ...cua.filter((p) => p.lenh.includes('--type=renderer')).map((p) => p.rss)) };
}
function theoDoiBoNho(pid) {
  const dinh = { tong: 0, renderer: 0 };
  const lay1 = () => { try { const m = cayTienTrinh(pid); dinh.tong = Math.max(dinh.tong, m.tong); dinh.renderer = Math.max(dinh.renderer, m.renderer); } catch { /* tiến trình vừa thoát */ } };
  const t = setInterval(lay1, 150);
  return { dinh, dung: () => { clearInterval(t); lay1(); return dinh; } };
}

// ------------------------------------------------------------------ mẫu
const tatCaMau = fs.readdirSync(MAU).filter((n) => CAU_HINH.nhan.includes(n)).flatMap((n) => fs.readdirSync(path.join(MAU, n)).filter((f) => f.endsWith('.jpg')).sort().map((f) => `${n}/${f}`));
if (!tatCaMau.length) { console.error('Chưa có mẫu: node hoc-online/nhan-dien/danh-gia/tao-mau.mjs'); process.exit(1); }
function chonDeu(ds, n) { // chia đều các nhãn, ổn định
  const theoNhan = {};
  for (const t of ds) (theoNhan[t.split('/')[0]] ||= []).push(t);
  const ra = [];
  for (let i = 0; ra.length < Math.min(n, ds.length); i++) for (const k of Object.keys(theoNhan)) if (theoNhan[k][i] && ra.length < n) ra.push(theoNhan[k][i]);
  return ra;
}

async function chayMot(ch, tl, mau) {
  const dauHieu = `${process.pid}-${Date.now()}`; // cờ lạ để tìm pid tiến trình Chrome chính (Chrome bỏ qua cờ không biết)
  const trinhDuyet = await chromium.launch({
    executablePath: CHROME, headless: !args.includes('--hien'),
    args: ['--no-first-run', '--disable-extensions', `--codedream-danh-gia=${dauHieu}`, ...(ch.webgpu ? ['--enable-unsafe-webgpu', '--enable-features=Vulkan'] : [])],
  });
  const pid = execFileSync('ps', ['-ax', '-o', 'pid=,command='], { encoding: 'utf8', maxBuffer: 1 << 26 }).split('\n')
    .filter((d) => d.includes(`--codedream-danh-gia=${dauHieu}`) && !d.includes('--type=')).map((d) => Number(d.trim().split(/\s+/)[0]))[0];
  const nhin = pid ? theoDoiBoNho(pid) : null;
  const ctx = await trinhDuyet.newContext();
  // chặn mọi yêu cầu ra ngoài máy chủ thử (ảnh không rời máy, và để chắc không tải gì từ mạng)
  await ctx.route((u) => !u.href.startsWith(GOC), (r) => r.abort());
  const trang = await ctx.newPage();
  const loi = [];
  trang.on('pageerror', (e) => loi.push(String(e)));
  const cdp = await ctx.newCDPSession(trang);
  await cdp.send('Emulation.setCPUThrottlingRate', { rate: tl });
  await trang.goto(`${GOC}/trang.html${ch.thuNho ? `?thu=${encodeURIComponent(ch.thuNho)}` : ''}`);
  const bdNap = cayTienTrinh(pid);
  const nap = await trang.evaluate((c) => window.napBo(c), ch);
  const sauNap = cayTienTrinh(pid);
  // khởi động (lần đầu chậm hơn: cấp phát bộ nhớ wasm, JIT)
  const tKhoi0 = Date.now();
  await trang.evaluate((u) => window.chayAnh(u, true), `/mau/${mau[0]}`);
  const khoiDongMs = Date.now() - tKhoi0;
  const ds = [];
  for (const m of mau) {
    const kq = await trang.evaluate(([u, o]) => window.chayAnh(u, o), [`/mau/${m}`, ch.ocrKhi === 'choi' ? 'khi-choi' : true]);
    ds.push({ tep: m, dung: m.split('/')[0], ai: kq.nhan, doTinCay: kq.doTinCay, luat: kq.luat, clip: kq.clip, tuKhoa: kq.ocr.tuKhoa, soTuMa: kq.ocr.soTuMa,
      doTre: { anhMs: kq.doTre.anhMs, ocrMs: kq.doTre.ocrMs, detMs: kq.doTre.detMs, recMs: kq.doTre.recMs, giaiMs: kq.doTre.giaiMs, tongMs: kq.doTre.tongMs + kq.doTre.giaiMs },
      soHop: kq.doTre.soHop, coOcr: kq.doTre.coOcr, heapMB: kq.heapMB, bay: m.split('/').pop().startsWith('bay-') });
  }
  const boNho = nhin?.dung();
  await Promise.race([trinhDuyet.close(), new Promise((ok) => setTimeout(ok, 10000))]); // Chrome có WebGPU đôi khi treo lúc đóng
  return { nap, khoiDongMs, ds, loi, boNho: { truocNapMB: Math.round(bdNap.renderer / 1e6), sauNapMB: Math.round(sauNap.renderer / 1e6), dinhRendererMB: Math.round(boNho.renderer / 1e6), dinhTongMB: Math.round(boNho.tong / 1e6), heapToiDaMB: Math.max(...ds.map((r) => r.heapMB || 0)) } };
}

const ketQua = [];
const lucBatDau = new Date();
const p2 = (n) => String(n).padStart(2, '0');
const fileKq = path.join(DIR, 'ket-qua', `${lucBatDau.getFullYear()}${p2(lucBatDau.getMonth() + 1)}${p2(lucBatDau.getDate())}-${p2(lucBatDau.getHours())}${p2(lucBatDau.getMinutes())}${p2(lucBatDau.getSeconds())}.json`);
function ghiKetQua() { // ghi sau mỗi cấu hình: lỗi giữa chừng không mất số đã đo
  if (args.includes('--khong-ghi')) return;
  fs.mkdirSync(path.dirname(fileKq), { recursive: true });
  fs.writeFileSync(fileKq, JSON.stringify({ luc: lucBatDau.toISOString(), chrome: CHROME, tietLuu, ketQua }, null, 1));
}
for (const ch of dsCauHinh) {
  const ten = ch.ten || `${ch.anh || '-'} + OCR ${ch.ocr || '-'}${ch.det ? ` det${ch.det}` : ''}${ch.rong ? ` rong${ch.rong}` : ''}${ch.webgpu ? ' webgpu' : ''}${ch.luong ? ` ${ch.luong} luồng` : ''}${ch.ocrKhi ? ` OCR khi ${ch.ocrKhi}` : ''}${ch.toiUu ? ` tối ưu ${ch.toiUu}` : ''}${ch.memPattern === '0' ? ' memPattern tắt' : ''}`;
  for (const k of ['det', 'rong', 'luong', 'hopToiDa']) if (ch[k]) ch[k] = Number(ch[k]);
  if (ch.anh === '-') ch.anh = null;
  if (ch.ocr === '-') ch.ocr = null;
  ch.webgpu = ch.webgpu === '1';
  const mot = { ten, cauHinh: ch, theoTietLuu: {} };
  for (const [i, tl] of tietLuu.entries()) {
    const mau = i === 0 && !args.includes('--chi-tre') ? tatCaMau : chonDeu(tatCaMau, soMauTre);
    process.stdout.write(`… ${ten} @${tl}× (${mau.length} ảnh)\n`);
    let r;
    try { r = await chayMot(ch, tl, mau); } catch (e) { console.log(`  LỖI ${ten} @${tl}×: ${e.message.split('\n')[0]}`); mot.theoTietLuu[tl] = { loi: [e.message] }; continue; }
    const tre = (k) => ({ trungVi: phanVi(r.ds.map((x) => x.doTre[k]), 0.5), p95: phanVi(r.ds.map((x) => x.doTre[k]), 0.95) });
    mot.theoTietLuu[tl] = { soAnh: mau.length, tiLeOcr: +(r.ds.filter((x) => x.coOcr).length / r.ds.length).toFixed(2), napMs: r.nap.napMs, khoiDongMs: r.khoiDongMs, taiMB: +(r.nap.soByteTai / 1e6).toFixed(1), coi: r.nap.coi,
      tre: { anh: tre('anhMs'), ocr: tre('ocrMs'), det: tre('detMs'), rec: tre('recMs'), giai: tre('giaiMs'), tong: tre('tongMs') }, boNho: r.boNho, loi: r.loi };
    if (mau.length === tatCaMau.length) {
      mot.chiSo = tinhChiSo(r.ds, CAU_HINH);
      mot.chiTiet = r.ds;
      console.log(inChiSo(`${ten} (trình duyệt, ${tl}×)`, mot.chiSo, CAU_HINH));
    }
    const t = mot.theoTietLuu[tl];
    console.log(`  @${tl}×: tải ${t.taiMB} MB, nạp ${t.napMs} ms, ảnh đầu ${t.khoiDongMs} ms; mỗi ảnh trung vị ${t.tre.tong.trungVi} ms (OCR ở ${Math.round(t.tiLeOcr * 100)}% ảnh) (mô hình ảnh ${t.tre.anh.trungVi}, OCR ${t.tre.ocr.trungVi} = det ${t.tre.det.trungVi} + rec ${t.tre.rec.trungVi}), p95 ${t.tre.tong.p95} ms; RSS renderer đỉnh ${t.boNho.dinhRendererMB} MB (sau nạp ${t.boNho.sauNapMB}), cả Chrome ${t.boNho.dinhTongMB} MB, heap JS ${t.boNho.heapToiDaMB} MB${t.loi.length ? `; LỖI ${t.loi.join(' | ')}` : ''}`);
  }
  ketQua.push(mot);
  ghiKetQua();
}
mayChu.close();

if (!args.includes('--khong-ghi')) console.log(`\nĐã ghi ${path.relative(process.cwd(), fileKq)}`);
