import assert from 'node:assert/strict';
import { createRequire } from 'node:module';
import test from 'node:test';

// wwwroot/video-xa.js là script thường (giao-vien.html, hoc-vien.html nạp bằng <script>), Node nạp bằng require (mục 55 thiet-ke.md).
const VideoXa = createRequire(import.meta.url)('../../src/CodeDream.HocOnline/wwwroot/video-xa.js');

// Giả lập tối thiểu track LiveKit + <video>: attach(el) ghi phần tử và đặt srcObject chứa đúng MediaStreamTrack.
const taoTrack = () => {
  const mst = { id: Math.random().toString(36) };
  const t = { mediaStreamTrack: mst, attachedElements: [] };
  t.attach = (el) => { if (!t.attachedElements.includes(el)) t.attachedElements.push(el); el.srcObject = { getTracks: () => [mst] }; return el; };
  return t;
};

test('canGanLai: chưa gắn → gắn; đã gắn và đang phát → không gắn lại', () => {
  const t = taoTrack();
  const v = { srcObject: null };
  assert.equal(VideoXa.canGanLai(t, v), true);
  t.attach(v);
  assert.equal(VideoXa.canGanLai(t, v), false);
  assert.equal(VideoXa.canGanLai(null, v), false);
  assert.equal(VideoXa.canGanLai(t, null), false);
});

test('canGanLai: ô bị gỡ srcObject (giáo viên tắt cam tạm rồi bật lại) → phải gắn lại dù track vẫn nhớ phần tử', () => {
  const t = taoTrack();
  const v = { srcObject: null };
  t.attach(v);
  v.srcObject = null;   // cách cũ ẩn ô #cam-gv
  assert.ok(t.attachedElements.includes(v));
  assert.equal(VideoXa.canGanLai(t, v), true);
  t.attach(v);
  assert.equal(VideoXa.canGanLai(t, v), false);
});

test('canGanLai: phần tử đang phát track KHÁC → gắn lại', () => {
  const a = taoTrack(), b = taoTrack();
  const v = { srcObject: null };
  b.attach(v);
  a.attachedElements.push(v);   // a từng gắn v rồi b chiếm
  assert.equal(VideoXa.canGanLai(a, v), true);
});

test('người dạy nhận cam của người dạy khác ở mọi phòng; tiếng chỉ ở phòng đang đứng; màn hình ở phòng chính (cao)', () => {
  const n = (phong, nguon, loai, phongDung = 'chinh') => VideoXa.nhanTuNguoiDayKhac({ phong, phongDung, nguon, loai });
  assert.deepEqual(n('chinh', 'camera', 'video'), { can: true, cao: false });
  assert.deepEqual(n('2', 'camera', 'video'), { can: true, cao: false });
  assert.deepEqual(n('chinh', 'microphone', 'audio'), { can: true, cao: false });
  assert.deepEqual(n('2', 'microphone', 'audio'), { can: false, cao: false });
  assert.deepEqual(n('2', 'microphone', 'audio', '2'), { can: true, cao: false });
  assert.deepEqual(n('chinh', 'screen_share_audio', 'audio'), { can: true, cao: false });
  assert.deepEqual(n('chinh', 'screen_share', 'video'), { can: true, cao: true });
  assert.deepEqual(n('2', 'screen_share', 'video', '2'), { can: false, cao: false });
});

test('học sinh: sân khấu là cam người đang nói (không thì người đầu); ô bên là người dạy khác khi sân khấu đã là cam', () => {
  assert.deepEqual(VideoXa.chonCamGv([], null, false), { sanKhau: null, ben: null, anBen: false });
  // Một người dạy, cam đã ở sân khấu: ô bên ẩn nhưng vẫn gắn cùng track.
  assert.deepEqual(VideoXa.chonCamGv(['a'], null, true), { sanKhau: 'a', ben: 'a', anBen: true });
  assert.deepEqual(VideoXa.chonCamGv(['a'], null, false), { sanKhau: 'a', ben: 'a', anBen: false });
  assert.deepEqual(VideoXa.chonCamGv(['a', 'b'], null, true), { sanKhau: 'a', ben: 'b', anBen: false });
  assert.deepEqual(VideoXa.chonCamGv(['a', 'b'], 'b', true), { sanKhau: 'b', ben: 'a', anBen: false });
  assert.deepEqual(VideoXa.chonCamGv(['a', 'b'], 'b', false), { sanKhau: 'b', ben: 'b', anBen: false });
  // Người đang nói không có cam → không chọn.
  assert.deepEqual(VideoXa.chonCamGv(['a'], 'x', true), { sanKhau: 'a', ben: 'a', anBen: true });
  assert.deepEqual(VideoXa.chonCamGv([], null, true), { sanKhau: null, ben: null, anBen: true });
});
