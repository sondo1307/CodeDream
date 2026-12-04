import assert from 'node:assert/strict';
import test from 'node:test';
import { kiemTraHoTro, TheoDoiMay } from '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/bac-may.mjs';

test('Node có WebAssembly SIMD; thiếu Worker thì không hỗ trợ', () => {
  assert.equal(kiemTraHoTro({ WebAssembly, Worker: function () {}, OffscreenCanvas: function () {} }), null);
  assert.equal(kiemTraHoTro({ WebAssembly }), 'khong-ho-tro');
  assert.equal(kiemTraHoTro({}), 'khong-ho-tro');
});

test('máy như M4@6× giữ bậc đầy đủ', () => {
  const m = new TheoDoiMay();
  for (const [a, o] of [[1000, 9000], [850, 0], [840, 6700], [860, 0], [845, 10400]]) m.ghiMau({ anhMs: a, ocrMs: o });
  assert.equal(m.bac, 'day-du');
  assert.equal(m.chuKyGiay, 10);
});

test('chậm gấp đôi → nhẹ (30 s, OCR theo lần); chậm gấp 5 → tắt "may-yeu"', () => {
  const m = new TheoDoiMay();
  for (let i = 0; i < 4; i++) m.ghiMau({ anhMs: 1700, ocrMs: i % 2 ? 14000 : 0 });
  assert.equal(m.bac, 'nhe');
  assert.equal(m.chuKyGiay, 30);
  assert.ok(m.workerTheoMau);
  for (let i = 0; i < 4; i++) m.ghiMau({ anhMs: 4200 });
  assert.equal(m.bac, 'tat');
  assert.equal(m.lyDo, 'may-yeu');
  m.ghiMau({ anhMs: 100 });
  assert.equal(m.bac, 'tat'); // không nâng lại
});

test('lỗi 3 lần liên tiếp, một lần quá 45 s, RAM ≤ 1 GB → tắt', () => {
  const a = new TheoDoiMay();
  a.ghiMau({ loi: true }); a.ghiMau({ loi: true }); a.ghiMau({ loi: true });
  assert.equal(a.lyDo, 'may-yeu');
  const b = new TheoDoiMay();
  b.ghiMau({ anhMs: 900 }); b.ghiMau({ anhMs: 900, ocrMs: 50000 });
  assert.equal(b.bac, 'tat');
  assert.equal(new TheoDoiMay({ ramGB: 1 }).bac, 'tat');
  assert.equal(new TheoDoiMay({ ramGB: 2 }).bac, 'nhe');
  assert.equal(new TheoDoiMay({ ramGB: 8 }).bac, 'day-du');
});

test('bậc nhẹ: Worker theo mẫu; chu kỳ lấy từ cấu hình máy chủ', () => {
  const m = new TheoDoiMay({ ramGB: 2, chuKyDayDuGiay: 3, chuKyNheGiay: 6 });
  assert.equal(m.bac, 'nhe');
  assert.ok(m.workerTheoMau);
  assert.equal(m.chuKyGiay, 6);
  const t = new TheoDoiMay({ ramGB: 1, chuKyDayDuGiay: 3, chuKyNheGiay: 6 });
  assert.equal(t.lyDo, 'may-yeu');
  assert.equal(t.chuKyGiay, 6); // bậc tắt vẫn gửi mẫu trạng thái theo chu kỳ nhẹ
  assert.equal(new TheoDoiMay({ ramGB: undefined }).bac, 'day-du');
});

test('heSoMayYeu nhân mọi ngưỡng thời gian xử lý', () => {
  const m = new TheoDoiMay({ heSo: 10 });
  for (let i = 0; i < 5; i++) m.ghiMau({ anhMs: 4000 }); // 4 s < 15 s (= 1,5 s × 10)
  assert.equal(m.bac, 'day-du');
  m.ghiMau({ anhMs: 300000 }); // một lần 300 s < 450 s
  assert.equal(m.bac, 'day-du');
  m.ghiNap(500000);
  assert.equal(m.bac, 'day-du');
  m.ghiNap(700000);
  assert.equal(m.lyDo, 'may-yeu');
});

test('qualityLimitationReason cpu liên tục 30 s → nhẹ; ngắt quãng thì không', () => {
  const m = new TheoDoiMay();
  m.ghiCpu(true, 0); m.ghiCpu(true, 20000); m.ghiCpu(false, 25000); m.ghiCpu(true, 30000); m.ghiCpu(true, 55000);
  assert.equal(m.bac, 'day-du');
  m.ghiCpu(true, 60000);
  assert.equal(m.bac, 'nhe');
});

test('tắt giữ lý do đầu tiên', () => {
  const m = new TheoDoiMay();
  m.tat('thieu-thu-vien');
  m.tat('may-yeu');
  assert.equal(m.lyDo, 'thieu-thu-vien');
});

test('bậc đầy đủ bỏ lần OCR đầu (phiên det / rec còn lạnh); lần sau vẫn xét ngay', () => {
  const m = new TheoDoiMay();
  m.ghiMau({ anhMs: 2500 });                   // mẫu đầu: bỏ
  m.ghiMau({ anhMs: 900 });
  m.ghiMau({ anhMs: 900, ocrMs: 12500 });      // OCR lạnh đầu tiên: không tính
  assert.equal(m.bac, 'day-du');
  m.ghiMau({ anhMs: 900, ocrMs: 12500 });      // OCR ấm vẫn chậm → nhẹ
  assert.equal(m.bac, 'nhe');
  const m2 = new TheoDoiMay();
  m2.ghiMau({ anhMs: 2500, ocrMs: 9000 });     // mẫu đầu có OCR: đã làm ấm phiên
  m2.ghiMau({ anhMs: 900, ocrMs: 12500 });
  assert.equal(m2.bac, 'nhe');
});

test('chu kỳ mặc định: máy khỏe 10 s, máy yếu 30 s — khớp NhanDienOptions / appsettings.json của máy chủ', async () => {
  const { readFile } = await import('node:fs/promises');
  const { NGUONG } = await import('../../src/CodeDream.HocOnline/wwwroot/nhan-dien/bac-may.mjs');
  assert.equal(NGUONG.chuKyDayDuGiay, 10);
  assert.equal(NGUONG.chuKyNheGiay, 30);
  assert.equal(new TheoDoiMay().chuKyGiay, 10);
  assert.equal(new TheoDoiMay({ ramGB: 2 }).chuKyGiay, 30);
  assert.equal(new TheoDoiMay({ ramGB: 1 }).chuKyGiay, 30); // bậc tắt gửi mẫu trạng thái theo chu kỳ nhẹ
  const goc = new URL('../../src/CodeDream.HocOnline/', import.meta.url);
  const cs = await readFile(new URL('NhanDien/NhanDienOptions.cs', goc), 'utf8');
  assert.match(cs, /ChuKyManHinhGiay \{ get; set; \} = 10;/);
  assert.match(cs, /ChuKyNheGiay \{ get; set; \} = 30;/);
  const js = await readFile(new URL('appsettings.json', goc), 'utf8');
  assert.match(js, /"ChuKyManHinhGiay": 10,/);
  assert.match(js, /"ChuKyNheGiay": 30,/);
});
