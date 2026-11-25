// So bản JS đổi cỡ ảnh với Pillow (test/mau-doi-co.json do tao_mau_doi_co.py sinh), và các hàm phụ của OCR.
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { doiCoPillow, tensorAnh } from '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/tien-xu-ly.mjs';
import { coDet, docMetadataOnnx, giaiCtc, hopTuBanDo } from '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/ocr.mjs';

const DIR = path.dirname(fileURLToPath(import.meta.url));

test('doiCoPillow khớp PIL.Image.resize (sai lệch ≤ 1 mức xám)', () => {
  const m = JSON.parse(fs.readFileSync(path.join(DIR, 'mau-doi-co.json'), 'utf8'));
  const anh = { data: Uint8Array.from(m.px), width: m.w, height: m.h, kenh: 3 };
  for (const c of m.ca) {
    const r = doiCoPillow(anh, c.rw, c.rh, c.kieu);
    let lech = 0;
    for (let i = 0; i < c.ra.length; i++) lech = Math.max(lech, Math.abs(r.data[i] - c.ra[i]));
    assert.ok(lech <= 1, `${c.kieu} ${c.rw}×${c.rh}: lệch ${lech}`);
  }
});

test('tensorAnh: NCHW, chia 255, mean/std', () => {
  const anh = { data: new Uint8Array([255, 0, 128, 255, 0, 128, 255, 0, 128, 255, 0, 128]), width: 2, height: 2, kenh: 3 };
  const t = tensorAnh(anh, 2, { kieu: 'bilinear' });
  assert.equal(t.length, 12);
  assert.equal(t[0], 1);
  assert.equal(t[4], 0);
  const u = tensorAnh(anh, 2, { kieu: 'bilinear', mean: [0.5, 0.5, 0.5], std: [0.5, 0.5, 0.5] });
  assert.equal(u[0], 1);
  assert.equal(u[4], -1);
});

test('coDet giống RapidOCR (limit_type min 736, bội 32)', () => {
  assert.deepEqual(coDet(960, 540), [1312, 736]);
  assert.deepEqual(coDet(960, 540, { canhNho: 544 }), [960, 544]);
  assert.deepEqual(coDet(960, 1200), [960, 1216]); // round(37,5) = 38
  assert.deepEqual(coDet(1168, 960), [1152, 960]); // round(36,5) = 36 (làm tròn về số chẵn như Python)
});

test('giaiCtc bỏ blank và ký tự lặp', () => {
  const bang = ['blank', 'a', 'b', ' '];
  const xs = new Float32Array([0, 1, 0, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0]);
  const [s, d] = giaiCtc(xs, 5, 4, 0, bang);
  assert.equal(s, 'aab');
  assert.equal(d, 1);
});

test('hopTuBanDo: một dòng chữ ngang → một hộp đã nở', () => {
  const W = 40, H = 20;
  const pred = new Float32Array(W * H);
  for (let y = 8; y < 12; y++) for (let x = 5; x < 30; x++) pred[y * W + x] = 0.9;
  const hop = hopTuBanDo(pred, W, H, 80, 40);
  assert.equal(hop.length, 1);
  assert.ok(hop[0].x < 10 && hop[0].x + hop[0].w > 58 && hop[0].h >= 8);
});

test('docMetadataOnnx đọc bảng chữ của mô hình rec (nếu đã tải)', (t) => {
  const f = path.join(DIR, '../../src/CodeDream.HocOnline/wwwroot/lib/mo-hinh-man-hinh-1/ocr/ch_PP-OCRv4_rec_infer.onnx');
  if (!fs.existsSync(f)) { t.skip('chưa tải mô hình (node tai-mo-hinh.mjs)'); return; }
  const meta = docMetadataOnnx(fs.readFileSync(f));
  const ds = meta.character.split('\n');
  assert.ok(ds.length >= 6620, `có ${ds.length} ký tự`);
});
