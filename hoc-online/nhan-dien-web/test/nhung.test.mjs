// Vector câu mô tả tính sẵn khớp cau-hinh.json (bam), và kết quả gửi máy chủ không mang chữ OCR (thiet-ke.md mục 41.2, 43.1).
import assert from 'node:assert/strict';
import crypto from 'node:crypto';
import fs from 'node:fs';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { ketQuaGui, TEN_BO_MO_HINH, tuHopLe } from '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/phan-loai-web.mjs';
import { jsonPython } from '../tai-mo-hinh.mjs';

const DIR = path.dirname(fileURLToPath(import.meta.url));
const ND = path.join(DIR, '../../src/CodeDream.HocOnline/wwwroot/nhan-dien');
const CH = JSON.parse(fs.readFileSync(path.join(ND, 'cau-hinh.json'), 'utf8'));

test('nhung-mobileclip-s0.json: bam khớp câu mô tả hiện tại, đủ 7 nhãn, vector đã chuẩn hoá', () => {
  const d = JSON.parse(fs.readFileSync(path.join(ND, 'nhung-mobileclip-s0.json'), 'utf8'));
  const bam = crypto.createHash('sha256').update(jsonPython({ cauMoTa: CH.cauMoTa, moHinh: d.moHinh })).digest('hex');
  assert.equal(d.bam, bam, 'sửa cauMoTa thì chạy lại nhan-dien-web/cong-cu/nhung_van_ban.py');
  assert.equal(d.moHinh, 'Xenova/mobileclip_s0@757d59c');
  for (const k of CH.nhan) {
    const v = d.nhan[k];
    assert.equal(v.length, 512, k);
    const n = Math.sqrt(v.reduce((s, x) => s + x * x, 0));
    assert.ok(Math.abs(n - 1) < 1e-3, `${k}: |v| = ${n}`);
  }
});

test('ketQuaGui: chỉ nhãn + số; tuKhoa ≤ 5 thuộc danh sách; không có chữ OCR', () => {
  const xs = { code: 0.0123456, 'hoc-code': 0, 'tai-lieu': 0.02, game: 0.9312, video: 0.0265, 'mang-xa-hoi': 0.01, khac: 0 };
  const kq = {
    nhan: 'game', doTinCay: 0.9, luat: 'tu-khoa', xacSuat: xs, clip: { nhan: 'game', doTinCay: 0.93 },
    ocr: { tuKhoa: ['roblox', 'minecraft', 'garena', 'poki', 'friv', 'youtube', 'chu-la-khong-co'], soDong: 12, soTuMa: 0 },
    doTre: { anhMs: 820.4, ocrMs: 6900, detMs: 1, recMs: 2, soHop: 3, coOcr: 1, chuanBiMs: 3, tongMs: 7800 },
    kichThuoc: [960, 540], _dong: ['Roblox — chơi ngay', 'bí mật của học sinh'],
  };
  const g = ketQuaGui(kq, CH);
  assert.deepEqual(Object.keys(g).sort(), ['coOcr', 'doTinCay', 'doTre', 'luat', 'nhan', 'tuKhoa', 'xacSuat']);
  assert.deepEqual(g.tuKhoa, ['roblox', 'minecraft', 'garena', 'poki', 'friv']);
  assert.equal(g.xacSuat.code, 0.012);
  const tong = Object.values(g.xacSuat).reduce((a, b) => a + b, 0);
  assert.ok(tong >= 0.97 && tong <= 1.03);
  assert.deepEqual(g.doTre, { anhMs: 820, ocrMs: 6900, tongMs: 7800 });
  assert.equal(g.coOcr, true);
  assert.ok(!JSON.stringify(g).includes('bí mật'));
  const hopLe = tuHopLe(CH);
  assert.ok(hopLe.has('giamsatai') && hopLe.has('roblox') && !hopLe.has('chu-la-khong-co'));
  assert.ok(TEN_BO_MO_HINH.length <= 64);
});
