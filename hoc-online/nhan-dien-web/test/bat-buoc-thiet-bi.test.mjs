import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import test from 'node:test';

// wwwroot/bat-buoc-thiet-bi.js là script thường (hoc-vien.html, giao-vien.html nạp bằng <script>), Node nạp bằng require (mục 56 thiet-ke.md).
const B = createRequire(import.meta.url)('../../src/CodeDream.HocOnline/wwwroot/bat-buoc-thiet-bi.js');

test('chuan: máy chủ cũ không gửi thietBi → bắt cả hai, chỉ cảnh báo, 60 giây', () => {
  assert.deepEqual(B.chuan(null), { cam: true, manHinh: true, hanhDong: 'canh-bao', choGiay: 60, choDiDong: false });
  assert.deepEqual(B.chuan({ cam: false, manHinh: true, hanhDong: 'moi-ra', choGiay: 45 }), { cam: false, manHinh: true, hanhDong: 'moi-ra', choGiay: 45, choDiDong: false });
  assert.equal(B.chuan({ choDiDong: true }).choDiDong, true);
  assert.equal(B.chuan({ choDiDong: 'true' }).choDiDong, false);
  assert.equal(B.chuan({ hanhDong: 'la' }).hanhDong, 'canh-bao');
  assert.equal(B.chuan({ choGiay: 3 }).choGiay, 10);
  assert.equal(B.chuan({ choGiay: 9999 }).choGiay, 600);
  assert.equal(B.chuan({ choGiay: 'x' }).choGiay, 60);
});

test('thieu / duVao: chỉ xét thiết bị bắt buộc, thứ tự cố định', () => {
  const ca = { cam: true, manHinh: true };
  assert.deepEqual(B.thieu(ca, { cam: false, manHinh: false }), ['cam', 'man-hinh']);
  assert.deepEqual(B.thieu(ca, { cam: true, manHinh: false }), ['man-hinh']);
  assert.deepEqual(B.thieu({ cam: false, manHinh: true }, { cam: false, manHinh: true }), []);
  assert.deepEqual(B.thieu({ cam: false, manHinh: false }, {}), []);
  assert.equal(B.duVao({ cam: true, manHinh: false }, { cam: true, manHinh: false }), true);
  assert.equal(B.duVao(ca, { cam: true, manHinh: false }), false);
});

test('moTa: lời tiếng Việt khớp máy chủ (LuatThietBi.MoTa)', () => {
  assert.equal(B.moTa(['cam']), 'tắt camera');
  assert.equal(B.moTa(['man-hinh']), 'dừng chia sẻ màn hình');
  assert.equal(B.moTa(['man-hinh', 'cam']), 'tắt camera và dừng chia sẻ màn hình');
  assert.equal(B.moTa([]), '');
});

test('conLaiGiay: chỉ khi cho ra; làm tròn lên, không âm', () => {
  const yc = { cam: true, manHinh: true, hanhDong: 'moi-ra', choGiay: 30 };
  assert.equal(B.conLaiGiay(yc, 1000, 1000), 30);
  assert.equal(B.conLaiGiay(yc, 1000, 1500), 30);
  assert.equal(B.conLaiGiay(yc, 1000, 30_999), 1);
  assert.equal(B.conLaiGiay(yc, 1000, 31_000), 0);
  assert.equal(B.conLaiGiay(yc, 1000, 99_000), 0);
  assert.equal(B.conLaiGiay({ ...yc, hanhDong: 'canh-bao' }, 1000, 99_000), null);
});

test('loiCanhBao / moTaCaiDat', () => {
  assert.match(B.loiCanhBao({ hanhDong: 'moi-ra', choGiay: 60 }, ['cam'], 12), /tắt camera.*trong 12 giây.*cho ra khỏi lớp/);
  assert.match(B.loiCanhBao({ hanhDong: 'canh-bao' }, ['man-hinh'], null), /chia sẻ lại toàn màn hình/);
  assert.doesNotMatch(B.loiCanhBao({ hanhDong: 'canh-bao' }, ['cam'], null), /cho ra/);
  assert.equal(B.loiCanhBao({}, [], null), '');
  assert.match(B.moTaCaiDat({ cam: false, manHinh: false }), /Không bắt/);
  assert.match(B.moTaCaiDat({ cam: true, manHinh: false, hanhDong: 'moi-ra', choGiay: 90 }), /bật camera\. .*90 giây/);
});

test('mặc định và giới hạn khớp máy chủ (GiamSatThietBi.cs)', () => {
  const cs = readFileSync(new URL('../../src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs', import.meta.url), 'utf8');
  assert.match(cs, new RegExp(`ChoGiayMacDinh = ${B.MAC_DINH.choGiay};`));
  assert.match(cs, new RegExp(`ChoGiayToiThieu = ${B.CHO_TOI_THIEU};`));
  assert.match(cs, new RegExp(`ChoGiayToiDa = ${B.CHO_TOI_DA};`));
  assert.match(cs, /MacDinh = new\(true, true, HanhDongThietBi\.CanhBao, ChoGiayMacDinh\)/);
});

test('(mục 58) điện thoại: nhận biết, miễn màn hình khi lớp cho, chặn khi không cho', () => {
  assert.equal(B.chiaSeManHinhDuoc({ mediaDevices: { getDisplayMedia() {} } }), true);
  assert.equal(B.chiaSeManHinhDuoc({ mediaDevices: { getUserMedia() {} } }), false);   // Safari iOS, Chrome Android
  assert.equal(B.chiaSeManHinhDuoc({}), false);
  assert.equal(B.chiaSeManHinhDuoc({}, false), true);   // trang không HTTPS: không coi là điện thoại
  const ca = { cam: true, manHinh: true };
  assert.equal(B.cuaToi(ca, true).manHinh, true);
  assert.equal(B.cuaToi({ ...ca, choDiDong: true }, true).manHinh, false);
  assert.equal(B.cuaToi({ ...ca, choDiDong: true }, true).cam, true);
  assert.equal(B.cuaToi({ ...ca, choDiDong: true }, false).manHinh, true);
  assert.equal(B.chanDiDong(ca, true), true);
  assert.equal(B.chanDiDong(ca, false), false);
  assert.equal(B.chanDiDong({ ...ca, choDiDong: true }, true), false);
  assert.equal(B.chanDiDong({ cam: true, manHinh: false }, true), false);
  assert.equal(B.duVao(B.cuaToi({ ...ca, choDiDong: true }, true), { cam: true, manHinh: false }), true);
  assert.match(B.moTaCaiDat({ ...ca, choDiDong: true }), /điện thoại/);
  assert.doesNotMatch(B.moTaCaiDat(ca), /điện thoại/);
});

test('(mục 58) lời chặn điện thoại khớp máy chủ (LuatThietBi.LoiDiDong)', () => {
  const cs = readFileSync(new URL('../../src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs', import.meta.url), 'utf8');
  const m = cs.match(/LoiDiDong = "([^"]*)"\s*\+\s*"((?:[^"\]|\.)*)";/);
  assert.ok(m);
  assert.equal(B.LOI_DI_DONG, (m[1] + m[2]).replace(/\\"/g, '"'));
});
