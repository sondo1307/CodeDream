import assert from 'node:assert/strict';
import { createRequire } from 'node:module';
import test from 'node:test';

// wwwroot/thiet-bi.js là script thường (giao-vien.html nạp bằng <script>), Node nạp bằng require (mục 54 thiet-ke.md).
const ThietBi = createRequire(import.meta.url)('../../src/CodeDream.HocOnline/wwwroot/thiet-bi.js');
const loi = (name, message = '') => Object.assign(new Error(message), { name });

test('lỗi getUserMedia → trạng thái thiết bị', () => {
  assert.equal(ThietBi.phanLoaiLoi(loi('NotFoundError')), 'khong-co');
  assert.equal(ThietBi.phanLoaiLoi(loi('DevicesNotFoundError')), 'khong-co');
  assert.equal(ThietBi.phanLoaiLoi(loi('OverconstrainedError')), 'khong-co');
  assert.equal(ThietBi.phanLoaiLoi(loi('NotAllowedError')), 'bi-chan');
  assert.equal(ThietBi.phanLoaiLoi(loi('SecurityError')), 'bi-chan');
  assert.equal(ThietBi.phanLoaiLoi(loi('NotReadableError')), 'dang-ban');
  assert.equal(ThietBi.phanLoaiLoi(new TypeError("Cannot read properties of undefined (reading 'getUserMedia')")), 'khong-ho-tro');
  assert.equal(ThietBi.phanLoaiLoi(new TypeError('x is not a function')), 'loi');
  assert.equal(ThietBi.phanLoaiLoi(undefined), 'loi');
});

test('mô tả và gợi ý tiếng Việt cho từng trạng thái; dùng được thì rỗng', () => {
  assert.equal(ThietBi.moTa('cam', 'khong-co'), 'Không tìm thấy camera');
  assert.equal(ThietBi.moTa('mic', 'bi-chan'), 'Chưa cho phép dùng micro');
  assert.equal(ThietBi.moTa('cam', 'dang-ban'), 'Camera đang bị ứng dụng khác dùng');
  assert.equal(ThietBi.moTa('cam', ''), '');
  assert.match(ThietBi.goiY('cam', 'khong-co'), /vẫn dạy được/);
  assert.match(ThietBi.goiY('mic', 'bi-chan'), /cho phép micro/);
});

test('danh sách thiết bị: không có → khong-co; cắm vào → dùng được; chưa cho quyền thì giữ bi-chan', () => {
  const coCam = [{ kind: 'videoinput' }, { kind: 'audiooutput' }];
  assert.equal(ThietBi.theoDanhSach('cam', [], ''), 'khong-co');
  assert.equal(ThietBi.theoDanhSach('mic', coCam, ''), 'khong-co');
  assert.equal(ThietBi.theoDanhSach('cam', coCam, 'khong-co'), '');
  assert.equal(ThietBi.theoDanhSach('cam', coCam, 'bi-chan'), 'bi-chan');
  assert.equal(ThietBi.theoDanhSach('cam', coCam, 'dang-ban'), 'dang-ban');
  assert.equal(ThietBi.theoDanhSach('cam', undefined, 'bi-chan'), 'bi-chan');
});

test('đổi quyền: cho phép gỡ bi-chan, chặn → bi-chan, không có thiết bị thì vẫn khong-co', () => {
  assert.equal(ThietBi.theoQuyen('granted', 'bi-chan'), '');
  assert.equal(ThietBi.theoQuyen('granted', 'khong-co'), 'khong-co');
  assert.equal(ThietBi.theoQuyen('denied', ''), 'bi-chan');
  assert.equal(ThietBi.theoQuyen('denied', 'khong-co'), 'khong-co');
  assert.equal(ThietBi.theoQuyen('prompt', 'bi-chan'), 'bi-chan');
});

test('tóm tắt trên ô "Bạn" và nhắc khi thiết bị dùng được lại', () => {
  assert.equal(ThietBi.tomTat({ cam: '', mic: '' }), '');
  assert.equal(ThietBi.tomTat({ cam: 'khong-co', mic: 'khong-co' }), 'Không có camera và micro');
  assert.equal(ThietBi.tomTat({ cam: 'bi-chan', mic: 'bi-chan' }), 'Chưa cho phép camera và micro');
  assert.equal(ThietBi.tomTat({ cam: 'khong-co', mic: '' }), 'Không tìm thấy camera');
  assert.equal(ThietBi.tomTat({ cam: 'bi-chan', mic: 'khong-co' }), 'Chưa cho phép dùng camera · Không tìm thấy micro');
  assert.equal(ThietBi.vuaCoLai('khong-co', ''), true);
  assert.equal(ThietBi.vuaCoLai('', ''), false);
  assert.equal(ThietBi.vuaCoLai('', 'bi-chan'), false);
});
