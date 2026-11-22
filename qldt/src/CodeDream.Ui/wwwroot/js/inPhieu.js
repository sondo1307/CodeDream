// In phiếu đánh giá học sinh ra PDF: dựng trang A4 trong một iframe ẩn rồi mở hộp in của trình duyệt
// (chọn "Lưu dưới dạng PDF"). Không dùng thư viện ngoài; chữ là chữ thật nên nét và đúng tiếng Việt.
// Tên file PDF gợi ý lấy theo tiêu đề trang (tieuDe).
export function inPhieu(html, tieuDe) {
  document.getElementById('cd-in-phieu')?.remove();
  const f = document.createElement('iframe');
  f.id = 'cd-in-phieu';
  f.setAttribute('aria-hidden', 'true');
  f.style.cssText = 'position:fixed;right:0;bottom:0;width:0;height:0;border:0;visibility:hidden';
  document.body.appendChild(f);
  const d = f.contentDocument;
  d.open();
  d.write(`<!doctype html><html lang="vi"><head><meta charset="utf-8"><title>${tieuDe.replace(/</g, '&lt;')}</title>
<style>
  @page { size: A4; margin: 14mm 14mm 16mm; }
  * { box-sizing: border-box; }
  body { font-family: "Be Vietnam Pro", "Segoe UI", Arial, sans-serif; font-size: 11.5pt; color: #1b1b1f; margin: 0; }
  .dau { display: flex; justify-content: space-between; align-items: flex-end; border-bottom: 2px solid #5b3a9b; padding-bottom: 6px; margin-bottom: 10px; }
  .thuong-hieu { font-weight: 700; color: #5b3a9b; font-size: 13pt; }
  .ngay { font-size: 9.5pt; color: #555; }
  h1 { text-align: center; font-size: 17pt; margin: 8px 0 12px; color: #2b2b33; letter-spacing: .3px; }
  h2 { font-size: 11.5pt; background: #efe9f8; color: #4a2f80; padding: 4px 8px; margin: 12px 0 6px; border-radius: 3px; break-after: avoid; }
  table { width: 100%; border-collapse: collapse; }
  td { border: 1px solid #cfcfd6; padding: 5px 7px; vertical-align: top; }
  td.nhan { width: 34%; background: #fafafc; font-weight: 600; }
  .luoi td.nhan { width: 22%; }
  .luoi td.gt { width: 28%; }
  .muc td { text-align: center; width: 15%; }
  .muc td.nhan { text-align: left; width: 40%; }
  .muc .x { font-weight: 700; color: #5b3a9b; }
  .van { white-space: pre-wrap; }
  tr { break-inside: avoid; }
  .ky { display: flex; justify-content: space-between; margin-top: 22px; text-align: center; break-inside: avoid; }
  .ky div { width: 45%; }
  .ky .chu-ky { height: 60px; }
</style></head><body>${html}</body></html>`);
  d.close();
  // Đợi font + bố cục xong rồi mới in.
  const w = f.contentWindow;
  // Chrome đặt tên file PDF theo tiêu đề trang chính: đổi tạm trong lúc in.
  const chay = () => {
    const cu = document.title;
    document.title = tieuDe;
    w.focus();
    w.print();
    setTimeout(() => { document.title = cu; }, 1000);
  };
  if (d.fonts?.ready) d.fonts.ready.then(() => setTimeout(chay, 50)); else setTimeout(chay, 200);
}
