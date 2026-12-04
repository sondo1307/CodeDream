// Bảng công việc (kanban): Firefox chỉ cho kéo khi dragstart có gọi dataTransfer.setData,
// Blazor không đặt được nên gắn một lần ở đây cho thẻ và đầu cột.
let daGan = false;

export function khoiTao() {
  if (daGan) return;
  daGan = true;
  document.addEventListener('dragstart', (e) => {
    const el = e.target instanceof Element ? e.target.closest('.cv-the, .cv-cot-dau') : null;
    if (!el || !e.dataTransfer) return;
    try {
      e.dataTransfer.setData('text/plain', '');
      e.dataTransfer.effectAllowed = 'move';
    } catch { /* trình duyệt cũ */ }
  }, true);
}
