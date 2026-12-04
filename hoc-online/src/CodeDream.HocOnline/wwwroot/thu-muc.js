'use strict';
// Trang "Thư mục lớp" (thiet-ke.md mục 22): mỗi buổi học một mục, gồm video ghi hình của buổi và ảnh kiểm tra người dạy đã lưu.
// Chỉ người dạy (học sinh: API trả 403). GET /api/lop/{id}/thu-muc; xoá ảnh: DELETE /api/lop/{id}/thu-muc/anh/{ten}.
const lopId = new URLSearchParams(location.search).get('lop') || '';
const apiLop = (duoi = '') => `/api/lop/${encodeURIComponent(lopId)}${duoi}`;
const coDep = (b) => (b >= 1 << 30 ? (b / (1 << 30)).toFixed(2) + ' GB' : b >= 1 << 20 ? (b / (1 << 20)).toFixed(1) + ' MB' : Math.max(1, Math.round((b || 0) / 1024)) + ' KB');
const TEN_LOAI = { cam: 'Cam', 'man-hinh': 'Màn hình' };

async function khoiDong() {
  if (!lopId) { $('#loi-tm').textContent = 'Đường dẫn thiếu mã lớp. Mở Thư mục lớp từ trang "Lớp của tôi".'; $('#ds-buoi').replaceChildren(); return; }
  try {
    const toi = await api('/api/toi');
    if (!laNguoiDay(toi.vaiTro)) {
      $('#ds-buoi').replaceChildren();
      $('#loi-tm').textContent = 'Chỉ thầy cô xem được thư mục lớp.';
      return;
    }
    $('#vao-lop-tm').href = '/lop/' + encodeURIComponent(lopId);
    $('#vao-lop-tm').hidden = false;
    api('/api/lop').then((ds) => {
      const l = (ds || []).find((x) => String(x.id).toLowerCase() === lopId.toLowerCase());
      if (!l) return;
      $('#ten-lop-tm').textContent = [l.ten, l.maLop].filter(Boolean).join(' · ');
      document.title = 'Thư mục lớp – ' + (l.ten || 'Lớp');
    }).catch(() => {});
    await taiThuMuc();
  } catch (err) {
    if (err.status !== 401) $('#loi-tm').textContent = err.message;
  }
}

async function taiThuMuc() {
  const nut = $('#tai-lai-tm');
  nut.disabled = true;
  try {
    const kq = await api(apiLop('/thu-muc'));
    $('#loi-tm').textContent = '';
    veThuMuc(kq?.buoi || []);
  } catch (err) {
    if (err.status === 401) return;
    $('#ds-buoi').replaceChildren();
    $('#loi-tm').textContent = err.status === 403 || err.status === 404 ? 'Bạn không xem được thư mục của lớp này.' : err.message;
  } finally { nut.disabled = false; }
}
$('#tai-lai-tm').onclick = taiThuMuc;

function veThuMuc(dsBuoi) {
  const noi = $('#ds-buoi');
  if (!dsBuoi.length) {
    thayCon(noi, taoTheTag('p', { class: 'phu trong' },
      'Chưa có video hay ảnh nào. Video ghi hình của từng buổi và ảnh thầy cô bấm "⭐ Lưu vào thư mục lớp" sẽ hiện ở đây.'));
    return;
  }
  thayCon(noi, dsBuoi.map(veBuoi));
}

function veBuoi(b) {
  const video = b.video || [], anh = b.anh || [];
  const dem = [video.length ? `${video.length} video` : '', anh.length ? `${anh.length} ảnh` : ''].filter(Boolean).join(' · ');
  return taoTheTag('section', { class: 'buoi-tm' + (b.loai === 'ngoai-gio' ? ' ngoai-gio' : ''), 'data-khoa': b.khoa || '' },
    taoTheTag('header', {},
      taoTheTag('h2', {}, b.nhan || (b.batDau ? ngayGioVn(b.batDau) : b.khoa || 'Buổi học')),
      taoTheTag('span', { class: 'phu nho' }, dem)),
    video.length ? taoTheTag('h3', {}, 'Video ghi hình') : null,
    video.length ? taoTheTag('div', { class: 'ds-video' }, video.map(veVideo)) : null,
    anh.length ? taoTheTag('h3', {}, 'Ảnh đã lưu') : null,
    anh.length ? taoTheTag('div', { class: 'luoi-anh' }, anh.map((a) => veAnh(b, a))) : null);
}

function veVideo(v) {
  const url = v.url || apiLop('/ghi-hinh/' + encodeURIComponent(v.ten));
  return taoTheTag('div', { class: 'o-video', 'data-ten': v.ten },
    taoTheTag('video', { controls: true, preload: 'metadata', playsinline: true, src: url }),
    taoTheTag('div', { class: 'hang-nut nho' },
      taoTheTag('span', { class: 'ten-file nho', title: v.ten }, v.ten),
      taoTheTag('span', { class: 'phu nho' }, [v.coByte != null ? coDep(v.coByte) : '', v.luc ? ngayGioVn(v.luc) : ''].filter(Boolean).join(' · ')),
      taoTheTag('a', { class: 'nut', href: url, download: v.ten }, '⬇ Tải về')));
}

function veAnh(b, a) {
  const luc = a.chupLuc || lucTuTenAnh(a.ten);
  const ten = a.hoTen || a.danhTinh || 'Học sinh';
  return taoTheTag('figure', { class: 'o-anh', 'data-ten': a.ten },
    taoTheTag('button', { type: 'button', class: 'mo-anh', title: 'Phóng to', 'aria-label': `Phóng to ảnh ${TEN_LOAI[a.loai] || ''} của ${ten}`, onclick: () => xemAnhThuMuc(b, a) },
      taoTheTag('img', { src: a.url, alt: `${TEN_LOAI[a.loai] || 'Ảnh'} – ${ten}`, loading: 'lazy' })),
    taoTheTag('span', { class: 'loai' }, TEN_LOAI[a.loai] || 'Ảnh'),
    taoTheTag('figcaption', {}, taoTheTag('b', {}, ten), luc ? ' · ' + gioVn(luc instanceof Date ? luc.toISOString() : luc) : ''));
}

function xemAnhThuMuc(b, a) {
  const luc = a.chupLuc || lucTuTenAnh(a.ten);
  const ten = a.hoTen || a.danhTinh || 'Học sinh';
  const nutXoa = taoTheTag('button', { type: 'button', id: 'xoa-anh', class: 'nguy' }, '🗑 Xoá');
  nutXoa.onclick = async () => {
    if (!await xacNhan(`Xoá ảnh ${TEN_LOAI[a.loai]?.toLowerCase() || ''} của ${ten} khỏi thư mục lớp? Không khôi phục được.`)) return;
    nutXoa.disabled = true;
    try {
      await api(apiLop('/thu-muc/anh/' + encodeURIComponent(a.ten)), { method: 'DELETE' });
      dongXemAnh();
      thongBao('Đã xoá ảnh');
      await taiThuMuc();
    } catch (err) { nutXoa.disabled = false; if (err.status !== 401) thongBao(err.message, 'loi'); }
  };
  const luuBoi = a.luuBoi?.hoTen ? ` · lưu bởi ${a.luuBoi.hoTen}` : '';
  moXemAnh({
    url: a.url,
    tieuDe: `${ten} – ${(TEN_LOAI[a.loai] || 'ảnh').toLowerCase()}${luc ? ' chụp lúc ' + gioVn(luc instanceof Date ? luc.toISOString() : luc) : ''}`,
    phu: (b.nhan || '') + luuBoi,
    tenTai: tenFileAnh(ten, a.loai, luc),
    nut: [nutXoa],
  });
}

khoiDong();
