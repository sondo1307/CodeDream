// Tư thế đầu: dấu pitch (dương khi cúi), góc BlazeFace, mốc chuẩn (thiet-ke.md mục 41.3).
import assert from 'node:assert/strict';
import test from 'node:test';
import { coTuThe, gocBlaze, gocDau, MocChuan, nhinNgangBlaze } from '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/tu-the-dau.mjs';

// Ma trận 4×4 THEO CỘT (như MediaPipe) của phép quay quanh X một góc a (độ) rồi quanh Y một góc b.
function maTran(aDo, bDo = 0) {
  const a = (aDo * Math.PI) / 180, b = (bDo * Math.PI) / 180;
  const Rx = [[1, 0, 0], [0, Math.cos(a), -Math.sin(a)], [0, Math.sin(a), Math.cos(a)]];
  const Ry = [[Math.cos(b), 0, Math.sin(b)], [0, 1, 0], [-Math.sin(b), 0, Math.cos(b)]];
  const R = Ry.map((h, i) => [0, 1, 2].map((j) => h.reduce((s, _, k) => s + Ry[i][k] * Rx[k][j], 0)));
  const d = new Array(16).fill(0);
  for (let r = 0; r < 3; r++) for (let c = 0; c < 3; c++) d[c * 4 + r] = R[r][c];
  d[15] = 1;
  return { data: d };
}

test('cúi đầu (véc-tơ trước mặt quay xuống dưới, camera Y lên) cho pitch DƯƠNG', () => {
  const m = maTran(25);
  // kiểm hình học: véc-tơ trước mặt (0,0,1) sau quay có y < 0 (chỉ xuống)
  const yTruoc = m.data[2 * 4 + 1];
  assert.ok(yTruoc < 0);
  const g = gocDau(m);
  assert.ok(Math.abs(g.pitch - 25) < 1e-9);
  assert.ok(Math.abs(g.yaw) < 1e-9);
  assert.ok(gocDau(maTran(-20)).pitch < 0); // ngửa
  assert.ok(Math.abs(gocDau(maTran(0, 40)).yaw - 40) < 1e-9);
  assert.equal(gocDau(null), null);
});

test('cờ cúi / ngửa / nhìn ngang so với mốc', () => {
  const ng = { nguongYawDo: 35, nguongCuiDo: 35, nguongNgangDo: 30 };
  assert.ok(coTuThe(gocDau(maTran(40)), { yaw: 0, pitch: 0 }, ng).cui);
  assert.ok(!coTuThe(gocDau(maTran(40)), { yaw: 0, pitch: 10 }, ng).cui); // mốc cúi sẵn 10° (cam đặt cao)
  assert.ok(coTuThe(gocDau(maTran(-35)), { yaw: 0, pitch: 0 }, ng).ngua);
  assert.ok(!coTuThe(gocDau(maTran(-35)), { yaw: 0, pitch: 0 }, ng).cui);
  const ngang = coTuThe(gocDau(maTran(0, 45)), { yaw: 0, pitch: 0 }, ng);
  assert.ok(ngang.nhinNgang && ngang.nhinNgoai && !ngang.cui);
  assert.ok(!coTuThe(gocDau(maTran(10, 10)), null, ng).nhinNgoai);
});

test('gocBlaze: mũi giữa hai mắt ≈ 0; lệch hẳn sang một bên > 0,5', () => {
  const thang = [{ x: 0.4, y: 0.4 }, { x: 0.6, y: 0.4 }, { x: 0.5, y: 0.5 }];
  assert.ok(Math.abs(gocBlaze(thang).bYaw) < 1e-9);
  assert.ok(!nhinNgangBlaze(gocBlaze(thang)));
  const quay = [{ x: 0.45, y: 0.4 }, { x: 0.55, y: 0.4 }, { x: 0.58, y: 0.5 }];
  assert.ok(nhinNgangBlaze(gocBlaze(quay)));
  assert.equal(gocBlaze([{ x: 0.5, y: 0.4 }, { x: 0.5, y: 0.4 }, { x: 0.6, y: 0.5 }]).bYaw, 2);
  assert.equal(gocBlaze(null), null);
});

test('mốc chuẩn: trung vị 60 s đầu, chỉ mẫu đúng 1 mặt; lạ thì 0; chưa đủ thời gian thì 0', () => {
  const m = new MocChuan(60, 0);
  m.ghi(1, { yaw: 5, pitch: 12 }, 1000);
  m.ghi(1, { yaw: 7, pitch: 14 }, 2000);
  m.ghi(2, { yaw: 50, pitch: 50 }, 3000); // 2 mặt: bỏ
  m.ghi(1, { yaw: 6, pitch: 13 }, 4000);
  assert.deepEqual(m.lay(30000), { yaw: 0, pitch: 0 });
  assert.deepEqual(m.lay(61000), { yaw: 6, pitch: 13 });
  m.ghi(1, { yaw: 30, pitch: 30 }, 70000); // sau khi chốt: không đổi
  assert.deepEqual(m.lay(80000), { yaw: 6, pitch: 13 });
  const la = new MocChuan(60, 0);
  la.ghi(1, { yaw: 25, pitch: 0 }, 1000);
  assert.deepEqual(la.lay(60000), { yaw: 0, pitch: 0 });
  const cui = new MocChuan(60, 0);
  cui.ghi(1, { yaw: 0, pitch: 40 }, 1000);
  assert.deepEqual(cui.lay(60000), { yaw: 0, pitch: 0 });
});
