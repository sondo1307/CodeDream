// Chế độ sáng/tối của giao diện: đặt data-bs-theme lên <html> và nhớ trong trình duyệt.
// index.html áp lại ngay khi tải trang để không nháy màu. Mặc định: tối.
const KHOA_CD = 'cd_che_do_mau';

export function doc() {
  try {
    return localStorage.getItem(KHOA_CD) || 'toi';
  } catch {
    return 'toi';
  }
}

export function dat(cheDo) {
  const html = document.documentElement;
  if (cheDo === 'sang') html.removeAttribute('data-bs-theme');
  else html.setAttribute('data-bs-theme', 'dark');
  try {
    localStorage.setItem(KHOA_CD, cheDo);
  } catch { /* chế độ riêng tư: chỉ áp cho phiên này */ }
}
