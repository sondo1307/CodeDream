'use strict';
// Trang đăng nhập. ?tiep= chỉ nhận đường dẫn nội bộ ("/..." nhưng không "//" hay "/\") để không bị lợi dụng chuyển hướng ra ngoài.

function diemDen() {
  const tiep = new URLSearchParams(location.search).get('tiep') || '';
  if (!/^\/(?![\/\\])/.test(tiep) || tiep.includes('\\') || /[\u0000-\u001f]/.test(tiep)) return '/';
  try {
    const u = new URL(tiep, location.origin);
    if (u.origin !== location.origin || u.pathname.startsWith('/dang-nhap')) return '/';
    return u.pathname + u.search + u.hash;
  } catch { return '/'; }
}

const f = $('#f-dn');

f.addEventListener('submit', async (e) => {
  e.preventDefault();
  $('#loi').textContent = '';
  const taiKhoan = f.taiKhoan.value.trim(), matKhau = f.matKhau.value;
  if (!taiKhoan || !matKhau) { $('#loi').textContent = 'Nhập tài khoản và mật khẩu.'; return; }
  $('#nut-dn').disabled = true;
  try {
    await api('/api/dang-nhap', { method: 'POST', chuyen401: false, body: { taiKhoan, matKhau, ghiNho: f.ghiNho.checked } });
    location.replace(diemDen());
  } catch (err) {
    $('#loi').textContent = err.status === 401 && err.message.startsWith('Lỗi') ? 'Sai tài khoản hoặc mật khẩu.' : err.message;
    f.matKhau.select();
    $('#nut-dn').disabled = false;
  }
});

// Đặt con trỏ vào ô tài khoản ngay khi mở trang (không đợi /api/toi: người dùng có thể đã gõ sang ô mật khẩu).
f.taiKhoan.focus();

// Đã đăng nhập sẵn (cookie còn hạn): cho đi tiếp luôn hoặc đổi tài khoản.
(async () => {
  try {
    const toi = await api('/api/toi', { chuyen401: false });
    const dong = $('#da-dang-nhap');
    dong.replaceChildren('Bạn đang đăng nhập là ', taoTheTag('b', {}, toi.hoTen || ''), '. ',
      taoTheTag('a', { href: diemDen() }, 'Tiếp tục →'), ' hoặc đăng nhập tài khoản khác bên dưới.');
    dong.hidden = false;
  } catch { /* chưa đăng nhập */ }
})();
