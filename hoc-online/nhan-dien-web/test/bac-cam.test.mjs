// Chính sách bậc AI camera (thiet-ke.md mục 41.3).
import assert from 'node:assert/strict';
import test from 'node:test';
import { bacPhanCung, bacTheoDo, ChinhSachCam, LICH } from '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/bac-cam.mjs';

test('bậc theo phần cứng', () => {
  assert.equal(bacPhanCung({ hardwareConcurrency: 8, deviceMemory: 8 }), 'day-du');
  assert.equal(bacPhanCung({ hardwareConcurrency: 2, deviceMemory: 8 }), 'nhe');
  assert.equal(bacPhanCung({ hardwareConcurrency: 8, deviceMemory: 2 }), 'nhe');
  assert.equal(bacPhanCung({ hardwareConcurrency: 2, deviceMemory: 2 }), 'toi-thieu');
  assert.equal(bacPhanCung({}), 'day-du');
});

test('bậc theo đo BlazeFace k = t / 3,8 ms (× heSo)', () => {
  assert.equal(bacTheoDo(3.8 * 3), 'day-du');
  assert.equal(bacTheoDo(3.8 * 5), 'nhe');
  assert.equal(bacTheoDo(3.8 * 15), 'toi-thieu');
  assert.equal(bacTheoDo(3.8 * 25), 'tat');
  assert.equal(bacTheoDo(3.8 * 25, 10), 'day-du');
});

test('bậc đầu = thấp hơn của phần cứng và đo; đo quá chậm thì tắt "cham"', () => {
  const a = new ChinhSachCam({ phanCung: { hardwareConcurrency: 2 } });
  a.ghiDo(5, 0);
  assert.equal(a.bac, 'nhe');
  assert.equal(a.tran, 'day-du');
  const b = new ChinhSachCam({ phanCung: { hardwareConcurrency: 8 } });
  b.ghiDo(3.8 * 10, 0);
  assert.equal(b.bac, 'toi-thieu');
  assert.deepEqual(b.thieu, ['cui', 'nham-mat', 'dien-thoai']);
  const c = new ChinhSachCam();
  c.ghiDo(200, 0);
  assert.equal(c.tat, 'cham');
});

test('lịch từng bậc', () => {
  const cs = new ChinhSachCam({ mauCamGiay: 2.5 });
  cs.ghiDo(3, 0);
  const viec = Array.from({ length: 8 }, () => cs.viecNhipNay());
  assert.deepEqual(viec.map((v) => v.lm), Array(8).fill(true));
  assert.deepEqual(viec.map((v) => v.dt), [true, false, false, false, true, false, false, false]);
  assert.ok(viec.every((v) => !v.blaze));
  assert.equal(cs.henMs, 2500);
  cs.doiBac('toi-thieu', 0);
  assert.equal(cs.henMs, 5000);
  assert.deepEqual(cs.viecNhipNay(), { blaze: true, lm: false, dt: false });
  assert.equal(LICH.nhe.dt * LICH.nhe.nhip * 2.5, 30);
});

test('vượt 4 % hai cửa sổ liền → hạ; dưới 1,5 % hai phút → nâng (không quá trần)', () => {
  const cs = new ChinhSachCam({ mauCamGiay: 2.5, cuaSoGiay: 12 });
  cs.ghiDo(3, 0);
  let t = 0;
  // landmarker 150 ms mỗi 2,5 s = 6 % > 4 %
  for (let i = 0; i < 12; i++) { t += 2500; cs.viecNhipNay(); cs.ghiNhip({ lm: 150 }, t); }
  assert.equal(cs.bac, 'nhe');
  // ở 'nhe': BlazeFace 5 ms mỗi 2,5 s, landmarker mỗi 10 s ⇒ thấp; nâng sau 2 phút × 2 (đã hạ khỏi day-du một lần)
  for (let i = 0; i < 60; i++) { t += 2500; const v = cs.viecNhipNay(); cs.ghiNhip({ blaze: 5, ...(v.lm ? { lm: 10 } : {}) }, t); }
  assert.equal(cs.bac, 'nhe'); // mới 150 s < 240 s
  for (let i = 0; i < 60; i++) { t += 2500; const v = cs.viecNhipNay(); cs.ghiNhip({ blaze: 5, ...(v.lm ? { lm: 10 } : {}) }, t); }
  assert.equal(cs.bac, 'day-du');
  // trần do đo k: đo ra 'nhe' thì không bao giờ lên 'day-du'
  const d = new ChinhSachCam();
  d.ghiDo(3.8 * 5, 0);
  for (let i = 0; i < 200; i++) { t += 2500; const v = d.viecNhipNay(); d.ghiNhip({ blaze: 1, ...(v.lm ? { lm: 1 } : {}) }, t); }
  assert.equal(d.bac, 'nhe');
});

test('một lần > 250 ms (× heSo) là vượt; heSo 10 thì không', () => {
  const a = new ChinhSachCam({ mauCamGiay: 2.5, cuaSoGiay: 12 });
  a.ghiDo(3, 0);
  let t = 0;
  for (let i = 0; i < 12; i++) { t += 2500; a.viecNhipNay(); a.ghiNhip({ lm: i === 2 || i === 8 ? 300 : 5 }, t); }
  assert.equal(a.bac, 'nhe');
  const b = new ChinhSachCam({ mauCamGiay: 2.5, cuaSoGiay: 12, heSo: 10 });
  b.ghiDo(30, 0);
  t = 0;
  for (let i = 0; i < 12; i++) { t += 2500; b.viecNhipNay(); b.ghiNhip({ lm: i === 2 || i === 8 ? 300 : 5 }, t); }
  assert.equal(b.bac, 'day-du');
});

test('tắt hẳn chỉ ở tối thiểu: BlazeFace > 150 ms hoặc lỗi 3 lần liền', () => {
  const a = new ChinhSachCam({ phanCung: { hardwareConcurrency: 2, deviceMemory: 2 } });
  a.ghiDo(3, 0);
  for (let i = 0; i < 5; i++) a.ghiNhip({ blaze: 200 }, i * 5000);
  assert.equal(a.tat, 'cham');
  const b = new ChinhSachCam();
  b.ghiDo(3, 0);
  for (let i = 0; i < 5; i++) b.ghiNhip({ lm: 200 }, i * 2500);
  assert.equal(b.tat, null); // không ở tối thiểu: chỉ hạ, không tắt
  b.ghiLoi(); b.ghiLoi();
  assert.equal(b.tat, null);
  b.ghiLoi();
  assert.equal(b.tat, 'loi');
});

test('qualityLimitationReason cpu liên tục 30 s → hạ một bậc', () => {
  const cs = new ChinhSachCam();
  cs.ghiDo(3, 0);
  cs.ghiCpu(true, 0); cs.ghiCpu(true, 15000);
  assert.equal(cs.bac, 'day-du');
  cs.ghiCpu(true, 30000);
  assert.equal(cs.bac, 'nhe');
});

test('đã ở đỉnh, tải thấp lâu: lần chạy > 250 ms vẫn tính, hai cửa sổ vượt liền vẫn hạ', () => {
  const c = new ChinhSachCam({ mauCamGiay: 2.5, cuaSoGiay: 12 });
  let luc = 0;
  c.ghiDo(3, luc);
  assert.equal(c.bac, 'day-du');
  for (; luc < 130_000; luc += 2500) c.ghiNhip({ lm: 10 }, luc);   // 2 phút < 1,5 %: muốn nâng nhưng đã ở đỉnh
  assert.equal(c.bac, 'day-du');
  let i = 0;
  for (const het = luc + 30_000; luc < het; luc += 2500, i++) c.ghiNhip({ lm: i % 4 === 0 ? 400 : 10 }, luc);
  assert.equal(c.bac, 'nhe');   // trước khi sửa: kẹt ở 'day-du' mãi (cửa sổ không bao giờ được xét)
});
