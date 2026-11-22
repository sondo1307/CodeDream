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

// Link mở web khác (vd. "Hỏi đáp học code"): có data-tab-ten thì mở vào một tab đặt tên cố định.
// Tab đó đang mở thì chỉ nhảy sang, không mở thêm tab mới và không tải lại trang (thầy cô đang gõ dở vẫn còn).
// Bắt ở pha capture, đồng bộ trong cú bấm, để trình duyệt không coi là popup.
if (!window.__cdMoTab) {
  window.__cdMoTab = true;
  document.addEventListener('click', e => {
    if (e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
    const a = e.target.closest?.('a[data-tab-ten]');
    if (!a) return;
    const w = window.open('', a.dataset.tabTen);
    if (!w) return; // bị chặn popup: để link mở theo cách thường
    e.preventDefault();
    try {
      // Tab mới tinh (about:blank, cùng nguồn) thì nạp trang; tab đã có web học code (khác nguồn) thì đọc sẽ lỗi → giữ nguyên.
      if (w.location.href === 'about:blank') w.location.href = a.href;
    } catch { /* tab đã mở sẵn trang */ }
    w.focus();
  }, true);
}
