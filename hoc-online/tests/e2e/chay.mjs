// Bật QLĐT giả + máy chủ hoc-online (cổng riêng, thư mục dữ liệu tạm), chạy kich-ban.mjs, rồi tắt.
//   node chay.mjs                                   # tự bật mọi thứ (cần LiveKit + egress đang chạy trong Docker)
//   HOC_ONLINE_URL=http://localhost:3391 node chay.mjs   # dùng máy chủ đang chạy sẵn (đã trỏ vào QLĐT giả)
// Biến môi trường: CONG (mặc định 3391), CONG_QLDT (18081), HIEN=1 (mở Chrome có giao diện), CHROME (đường dẫn Chrome),
//   CHI=16,17,25 (chỉ chạy các kịch bản này; bản 3 tự đăng nhập nếu chưa), BUILD (thư mục --artifacts-path khi build máy chủ),
//   THAM_SO='--LiveKit:UrlTrinhDuyet=ws://localhost:7880' (tham số cấu hình thêm cho máy chủ thử, cách nhau bằng khoảng trắng).
//   (v6) Giám sát AI chạy trong trình duyệt học sinh, không còn sidecar: kịch bản cần mô hình thật tự "BỎ QUA" nếu chưa tải
//   (node hoc-online/nhan-dien-web/tai-mo-hinh.mjs).
import { spawn, spawnSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import net from 'node:net';
import { fileURLToPath } from 'node:url';
import { chayKichBan } from './kich-ban.mjs';

const DAY = path.dirname(fileURLToPath(import.meta.url));
const ONLINE = path.resolve(DAY, '../..');
const DU_AN = path.join(ONLINE, 'src', 'CodeDream.HocOnline');
const CONG = Number(process.env.CONG || 3391);
const CONG_QLDT = Number(process.env.CONG_QLDT || 18081);
const THU_MUC_KQ = path.join(DAY, 'ket-qua');
// Egress ghi vào hoc-online/livekit/ghi-hinh/<thương hiệu> (xem appsettings.json → GhiHinh:ThuMuc).
const THU_MUC_GHI_HINH = path.join(ONLINE, 'livekit', 'ghi-hinh', 'CodeDream');

// Build riêng (không đụng bin/obj của project, các bản build song song không giẫm nhau) rồi chạy file dll.
const THU_MUC_BUILD = process.env.BUILD || '/private/tmp/claude-502/v3-e2e';
const DLL = path.join(THU_MUC_BUILD, 'bin', 'CodeDream.HocOnline', 'debug', 'CodeDream.HocOnline.dll');
// (v3) Lịch học rút ngắn cho bộ thử (thiet-ke.md mục 20.1).
const THAM_SO_LICH = ['--LichHoc:ChuKyGiay=1', '--LichHoc:GiuLichGiay=0', '--LichHoc:TuKetThucSauPhut=0.5', '--LichHoc:CanhBaoTruocPhut=0.25',
  // Danh sách lớp giữ 3 giây (kịch bản 28 bỏ dạy thay thấy ngay), bảng trắng đầy sau 40 nét (kịch bản 25 thử 413).
  '--Qldt:GiuBoNhoGiay=3', '--BangTrang:NetToiDa=40'];

// (v6) Giám sát AI (thiet-ke.md mục 50.2): thông số rút ngắn cho bộ thử; mọi ngưỡng thời gian phía máy học sinh × HeSoMayYeu (nhiều
// Chrome chạy cùng lúc trên một máy nên nới ngưỡng "máy chậm" để AI không tự hạ bậc giữa kịch bản).
const THAM_SO_AI = ['--NhanDien:ChuKyManHinhGiay=3', '--NhanDien:ChuKyNheGiay=6', '--NhanDien:ChuKyCamGiay=3',
  '--NhanDien:MauCamGiay=1', '--NhanDien:VangMatGiay=6', '--NhanDien:NhinNgoaiGiay=6', '--NhanDien:TabAnGiay=6',
  '--NhanDien:MatTinHieuGiay=15', '--NhanDien:ChanLapPhut=0.2', '--NhanDien:HanAnhGiay=10', '--NhanDien:HeSoMayYeu=10',
  '--NhanDien:ChatGomGiay=1', '--NhanDien:ChatToiDaMoiPhut=30'];
// Mô hình màn hình + ORT web đã tải (wwwroot/lib, gitignore) thì chạy kịch bản cần mô hình thật (32, 45, 48 phần "nhẹ").
const LIB = path.join(DU_AN, 'wwwroot', 'lib');
const coMoHinh = fs.existsSync(path.join(LIB, 'onnxruntime-web-1.31.1', 'ort.wasm.min.mjs'))
  && fs.existsSync(path.join(LIB, 'mo-hinh-man-hinh-1', 'mobileclip-s0', 'vision_model_fp16.onnx'))
  && fs.existsSync(path.join(LIB, 'mo-hinh-man-hinh-1', 'ocr'));

const THAM_SO_ENV = (process.env.THAM_SO || '').split(/\s+/).filter(Boolean);
const conCho = [];
const ngu = (ms) => new Promise((r) => setTimeout(r, ms));

function congMo(cong) {
  return new Promise((ok) => {
    const s = net.connect(cong, '127.0.0.1');
    s.once('connect', () => { s.destroy(); ok(true); });
    s.once('error', () => ok(false));
  });
}

function bat(ten, lenh, thamSo, file, cwd = path.resolve(ONLINE, '..')) {
  const out = fs.openSync(file, 'a');
  const p = spawn(lenh, thamSo, { cwd, stdio: ['ignore', out, out], detached: true });
  conCho.push({ ten, p });
  p.on('exit', (code) => { if (code && !p.daTat) console.log(`${ten} thoát (mã ${code}), xem ${file}`); });
  return p;
}

async function doi(url, giay) {
  const het = Date.now() + giay * 1000;
  while (Date.now() < het) {
    try { const r = await fetch(url); if (r.ok) return; } catch { /* chưa lên */ }
    await ngu(500);
  }
  throw new Error(`${url} chưa chạy sau ${giay} giây`);
}

function tat(p) {
  p.daTat = true;
  try { process.kill(-p.pid, 'SIGTERM'); } catch { try { p.kill('SIGTERM'); } catch { /* đã tắt */ } }
}
function tatHet() { for (const { p } of conCho) tat(p); }

let mayChu = null;
let thamSoThem = [];
function batMayChu() {
  mayChu = bat('hoc-online', 'dotnet', [DLL,
    '--environment', 'Development', '--contentRoot', DU_AN, '--urls', `http://localhost:${CONG}`,
    `--Qldt:DiaChiApi=http://localhost:${CONG_QLDT}/api/v1`, '--Qldt:KhoaTichHop=khoa-gia',
    `--ThuMucDuLieu=${duLieu}`, ...THAM_SO_LICH, ...THAM_SO_AI, ...THAM_SO_ENV, ...thamSoThem], path.join(THU_MUC_KQ, 'may-chu.log'), DU_AN);
}
// (v3, kịch bản 22) Khởi động lại máy chủ của bộ thử: cùng cổng, cùng thư mục dữ liệu.
// (v4) them: tham số cấu hình thêm cho lần chạy này (vd ['--NhanDien:Bat=false']); [] = như cũ.
async function khoiDongLai(them = []) {
  thamSoThem = them;
  if (!mayChu) throw new Error('máy chủ không do chay.mjs bật (HOC_ONLINE_URL) nên không khởi động lại được');
  const cu = mayChu;
  const daTat = new Promise((ok) => (cu.exitCode != null ? ok() : cu.once('exit', ok)));
  tat(cu);
  await Promise.race([daTat, ngu(10000)]);
  for (let i = 0; i < 40 && (await congMo(CONG)); i++) await ngu(250);
  conCho.splice(conCho.findIndex((x) => x.p === cu), 1);
  batMayChu();
  await doi(base + '/dang-nhap.html', 60);
}
process.on('SIGINT', () => { tatHet(); process.exit(130); });

let base = process.env.HOC_ONLINE_URL;
let duLieu = null;
let maThoat = 1;
try {
  fs.rmSync(THU_MUC_KQ, { recursive: true, force: true });
  fs.mkdirSync(THU_MUC_KQ, { recursive: true });
  if (!(await congMo(7880))) throw new Error('LiveKit chưa chạy (cổng 7880): docker compose -f hoc-online/livekit/compose.yaml up -d');
  if (!base) {
    if (await congMo(CONG)) throw new Error(`Cổng ${CONG} đang bận: đặt CONG=... hoặc HOC_ONLINE_URL`);
    if (await congMo(CONG_QLDT)) throw new Error(`Cổng ${CONG_QLDT} (QLĐT giả) đang bận: đặt CONG_QLDT=...`);
    duLieu = fs.mkdtempSync(path.join(os.tmpdir(), 'hoc-online-e2e-'));
    console.log('Bật QLĐT giả và máy chủ hoc-online… (dữ liệu tạm:', duLieu + ')');
    console.log('Build máy chủ vào', THU_MUC_BUILD);
    const build = spawnSync('dotnet', ['build', DU_AN, '--artifacts-path', THU_MUC_BUILD, '-v', 'q', '-nologo'], { encoding: 'utf8' });
    if (build.status !== 0) throw new Error('build hỏng:\n' + (build.stdout + build.stderr).split('\n').filter((d) => /error/i.test(d)).slice(0, 10).join('\n'));
    bat('QLĐT giả', 'python3', [path.join(ONLINE, 'tests', 'qldt-gia', 'qldt_gia.py'), String(CONG_QLDT)], path.join(THU_MUC_KQ, 'qldt.log'));
    base = `http://localhost:${CONG}`;
    batMayChu();
    for (let i = 0; i < 40 && !(await congMo(CONG_QLDT)); i++) await ngu(250);
    await doi(base + '/dang-nhap.html', 120);
  }
  console.log('Thử', base, coMoHinh ? '(có mô hình AI màn hình)' : '(chưa tải mô hình AI màn hình: kịch bản cần mô hình sẽ BỎ QUA)');
  const qldt = process.env.QLDT_URL || `http://localhost:${CONG_QLDT}/api/v1`;
  const chi = process.env.CHI ? process.env.CHI.split(',').map((x) => x.trim()).filter(Boolean) : null;
  const ketQua = await chayKichBan({ base, qldt, thuMucGhiHinh: THU_MUC_GHI_HINH, thuMucKetQua: THU_MUC_KQ,
    hienTrinhDuyet: process.env.HIEN === '1', chi, khoiDongLai: mayChu ? khoiDongLai : null,
    duLieu, coMoHinh });
  console.log('\n===== KẾT QUẢ =====');
  for (const k of ketQua) console.log(`${k.ok ? 'ĐẠT ' : 'HỎNG'}  ${String(k.so).padEnd(3)} ${k.ten}${k.ok ? '' : '\n        → ' + k.loi}`);
  const hong = ketQua.filter((k) => !k.ok).length;
  console.log(`\n${ketQua.length - hong}/${ketQua.length} đạt`);
  fs.writeFileSync(path.join(THU_MUC_KQ, 'ket-qua.json'), JSON.stringify(ketQua, null, 2));
  maThoat = hong ? 1 : 0;
} catch (e) {
  console.error('Lỗi:', e.message);
} finally {
  tatHet();
  if (duLieu) { await ngu(500); fs.rmSync(duLieu, { recursive: true, force: true }); }
}
process.exit(maThoat);
