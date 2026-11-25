// node --test hoc-online/nhan-dien-web/test/*.test.mjs
// So bản JS của luật với hàm Python gốc (test/mau-luat.json do tao_mau_luat.py sinh) + vài ca tay.
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { chuanHoa, demTuMa, quyetDinh, quyetDinhChiOcr, xacSuatZeroShot } from '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/quyet-dinh.mjs';

const DIR = path.dirname(fileURLToPath(import.meta.url));
const CH = JSON.parse(fs.readFileSync(path.join(DIR, '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/cau-hinh.json'), 'utf8'));

test('chuanHoa giống Python', () => {
  assert.equal(chuanHoa('Liên Quân Mobile'), 'lienquanmobile');
  assert.equal(chuanHoa('Đề bài'), 'debai');
  assert.equal(chuanHoa('Y8.com'), 'y8com');
  assert.equal(chuanHoa('Nhập tin nhắn...'), 'nhaptinnhan');
});

test('đếm từ mã: \\b theo unicode như Python', () => {
  assert.equal(demTuMa(['def tinh(a, b):', 'return a'], CH), 2);
  assert.equal(demTuMa(['definition imports'], CH), 0);
  assert.equal(demTuMa(['中文def中文'], CH), 0); // Python: chữ Hán là chữ của từ → không có ranh giới
  assert.equal(demTuMa(['é def ç'], CH), 1);
});

test('khớp 600 ca của Python quyet_dinh', () => {
  const ca = JSON.parse(fs.readFileSync(path.join(DIR, 'mau-luat.json'), 'utf8'));
  assert.ok(ca.length >= 500);
  let i = 0;
  for (const c of ca) {
    const kq = quyetDinh(c.xs, c.chu, CH);
    const kv = c.ky_vong;
    const ten = `ca ${i++}: ${JSON.stringify(c.chu)}`;
    assert.equal(kq.nhan, kv.nhan, ten);
    assert.equal(kq.luat, kv.luat, ten);
    assert.ok(Math.abs(kq.doTinCay - kv.doTinCay) < 1e-3, ten);
    assert.equal(kq.clip.nhan, kv.clip.nhan, ten);
    assert.deepEqual(kq.ocr, kv.ocr, ten);
  }
});

test('chỉ OCR không bao giờ vượt ngưỡng cảnh báo 0,6', () => {
  const r = quyetDinhChiOcr(['ROBLOX', 'Play now'], CH);
  assert.equal(r.nhan, 'game');
  assert.ok(r.doTinCay < 0.6);
  assert.equal(quyetDinhChiOcr(['YouTube', 'Đề bài', 'Bài nộp'], CH).nhan, 'hoc-code');
  assert.equal(quyetDinhChiOcr(['YouTube', 'Facebook'], CH).nhan, 'khac'); // hai nhãn chơi: không đoán
  assert.equal(quyetDinhChiOcr(['Roblox', 'Giơ tay'], CH).nhan, 'khac'); // trang lớp online
});

test('xacSuatZeroShot = softmax(100·cos)', () => {
  const T = { a: [1, 0], b: [0, 1] };
  const xs = xacSuatZeroShot([2, 0], T, ['a', 'b'], 100);
  assert.ok(xs.a > 0.999 && Math.abs(xs.a + xs.b - 1) < 1e-9);
});
