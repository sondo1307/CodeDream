// Trang "Lớp của tôi".
'use strict';
const TEN_VAI_TRO = { 'hoc-sinh': 'Học sinh', 'thay-co': 'Thầy cô', 'quan-tri': 'Quản trị' };
$('#nut-dang-xuat').onclick = dangXuat;

async function chepLink(link) {
  try { await navigator.clipboard.writeText(link); thongBao('Đã chép link lớp'); }
  catch { await nhapChu('Không chép tự động được. Link lớp học (chọn rồi chép):', link); }
}

// (v3) Mỗi lớp một dòng giờ học theo lịch QLĐT (gọi song song; lỗi thì bỏ dòng).
async function ganBuoi(id, el) {
  try {
    const lich = await api(`/api/lop/${encodeURIComponent(id)}/lich`, { chuyen401: false });
    let chu = '';
    if (lich?.moCua === 'mo') chu = 'Đang học · ' + (lich.buoi?.nhan || '');
    else if (lich?.moCua === 'chua-mo') chu = 'Buổi tới: ' + (lich.buoi?.nhan || '');
    else if (lich?.moCua !== 'tat') chu = lich?.loi || '';
    if (chu && lich?.cheDoThu && lich.moCua !== 'mo' && lich.moCua !== 'tat') chu += ' (chế độ thử: vẫn vào được)';
    el.textContent = chu;
    el.hidden = !chu;
    el.classList.toggle('dang-hoc', lich?.moCua === 'mo');
  } catch { el.remove(); }
}

// (mục 12.5) Chế độ thử: ai cũng thấy dải vàng khi bật; chỉ quản trị thấy công tắc.
function veCongTacThu(tt) {
  const bat = !!tt?.bat;
  veCheDoThu(bat);
  $('#che-do-thu').checked = bat;
  $('#che-do-thu-phu').textContent = tt?.doiLuc ? `Lần đổi gần nhất: ${ngayGioVn(tt.doiLuc)}${tt.nguoiDoi ? ' · ' + tt.nguoiDoi : ''}` : '';
}
async function taiCongTacThu(quanTri) {
  try {
    const tt = await api('/api/che-do-thu', { chuyen401: false });
    $('#khung-che-do-thu').hidden = !quanTri;
    veCongTacThu(tt);
  } catch { /* máy chủ cũ: không có chế độ thử */ }
}
$('#che-do-thu').onchange = async (e) => {
  const o = e.target;
  o.disabled = true;
  try {
    veCongTacThu(await api('/api/che-do-thu', { method: 'PUT', body: { bat: o.checked } }));
    thongBao(o.checked ? 'Đã bật chế độ thử: vào lớp được ngoài giờ học' : 'Đã tắt chế độ thử: lớp khoá theo giờ học');
    for (const li of document.querySelectorAll('#cac-lop li[data-lop]')) { const d = li.querySelector('.buoi'); if (d) ganBuoi(li.dataset.lop, d); }
  } catch (err) {
    o.checked = !o.checked;
    thongBao(err.message, 'loi');
  } finally { o.disabled = false; }
};

(async () => {
  try {
    const [toi, ds] = await Promise.all([api('/api/toi'), api('/api/lop')]);
    $('#ten-toi').textContent = `${toi.hoTen} · ${TEN_VAI_TRO[toi.vaiTro] || toi.vaiTro}`;
    taiCongTacThu(toi.vaiTro === 'quan-tri');
    const nguoiDay = laNguoiDay(toi.vaiTro);
    $('#cac-lop').replaceChildren(...(ds.length ? ds.map((l) => {
      const link = l.link || `${location.origin}/lop/${l.id}`;
      const phu = [l.maLop, tenCua(l.khoaHoc), tenCua(l.giaoVien) && 'GV: ' + tenCua(l.giaoVien)].filter(Boolean).join(' · ');
      const dongBuoi = taoTheTag('div', { class: 'buoi nho', hidden: true });
      ganBuoi(l.id, dongBuoi);
      return taoTheTag('li', { 'data-lop': l.id },
        taoTheTag('div', {}, taoTheTag('b', {}, l.ten || ''), phu ? taoTheTag('div', { class: 'phu nho' }, phu) : null, dongBuoi),
        taoTheTag('div', { class: 'hang-nut' },
          nguoiDay ? taoTheTag('button', { type: 'button', onclick: () => chepLink(link) }, 'Chép link') : null,
          nguoiDay ? taoTheTag('a', { class: 'nut thu-muc-lop', href: `/thu-muc.html?lop=${encodeURIComponent(l.id)}` }, '📁 Thư mục lớp') : null,
          taoTheTag('a', { class: 'nut chinh', href: `/lop/${encodeURIComponent(l.id)}` }, 'Vào lớp')));
    }) : [taoTheTag('li', { class: 'phu' }, nguoiDay
      ? 'Bạn chưa có lớp học online nào. Lớp hình thức "online" trong QLĐT sẽ hiện ở đây.'
      : 'Bạn chưa có lớp học online nào. Hỏi giáo viên nếu bạn nghĩ đây là nhầm lẫn.')]));
  } catch (err) {
    if (err.status !== 401) $('#cac-lop').replaceChildren(taoTheTag('li', { class: 'loi' }, err.message));
  }
})();
