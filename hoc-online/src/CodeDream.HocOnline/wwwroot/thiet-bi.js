'use strict';
// Camera / micro của người dạy (mục 54 thiet-ke.md). Thầy cô / quản trị KHÔNG bắt buộc có cam, mic: thiếu thiết bị hay
// từ chối quyền vẫn vào lớp, điều khiển lớp, xem học sinh, chat, chia sẻ màn hình. Tệp này chỉ có hàm thuần (không đụng
// DOM / LiveKit) để giao-vien.js dùng và `node --test` kiểm được (nạp bằng require: không có package.json "type":"module").
// Trạng thái một thiết bị: '' = dùng được / chưa biết; 'khong-co' = máy không có; 'bi-chan' = chưa cho phép (hoặc bị chặn);
// 'dang-ban' = ứng dụng khác đang dùng / không mở được; 'khong-ho-tro' = trình duyệt không cho (trang không https…); 'loi' = lỗi khác.
const ThietBi = (() => {
  const TEN = { cam: 'camera', mic: 'micro' };
  const LOAI = { cam: 'videoinput', mic: 'audioinput' };

  // Lỗi của getUserMedia / createLocalVideoTrack / createLocalAudioTrack → trạng thái.
  function phanLoaiLoi(err) {
    const ten = err?.name || '';
    if (ten === 'NotFoundError' || ten === 'DevicesNotFoundError' || ten === 'OverconstrainedError'
      || ten === 'ConstraintNotSatisfiedError') return 'khong-co';
    if (ten === 'NotAllowedError' || ten === 'PermissionDeniedError' || ten === 'SecurityError') return 'bi-chan';
    if (ten === 'NotReadableError' || ten === 'TrackStartError' || ten === 'AbortError') return 'dang-ban';
    // navigator.mediaDevices không có (http không phải localhost) → TypeError khi gọi.
    if (ten === 'TypeError' && /mediaDevices|getUserMedia/i.test(err?.message || '')) return 'khong-ho-tro';
    return 'loi';
  }

  // Câu ngắn cho trạng thái (hiện ở ô "Bạn", title nút và thông báo).
  function moTa(thietBi, tt) {
    const ten = TEN[thietBi] || thietBi;
    switch (tt) {
      case 'khong-co': return `Không tìm thấy ${ten}`;
      case 'bi-chan': return `Chưa cho phép dùng ${ten}`;
      case 'dang-ban': return `${ten[0].toUpperCase()}${ten.slice(1)} đang bị ứng dụng khác dùng`;
      case 'khong-ho-tro': return `Trình duyệt không cho dùng ${ten} ở trang này`;
      case 'loi': return `Không bật được ${ten}`;
      default: return '';
    }
  }

  // Gợi ý cách bật lại (thông báo khi bấm nút mà không bật được).
  function goiY(thietBi, tt) {
    const ten = TEN[thietBi] || thietBi;
    switch (tt) {
      case 'khong-co': return `Cắm ${ten} vào rồi bấm lại. Không có ${ten} vẫn dạy được (chat, bảng trắng, chia sẻ màn hình).`;
      case 'bi-chan': return `Bấm biểu tượng ổ khoá cạnh địa chỉ trang, cho phép ${ten}, rồi bấm lại.`;
      case 'dang-ban': return `Đóng ứng dụng khác đang dùng ${ten} (Zoom, Meet…) rồi bấm lại.`;
      case 'khong-ho-tro': return 'Mở lớp bằng đường dẫn https.';
      default: return 'Thử bấm lại.';
    }
  }

  // Danh sách enumerateDevices() → trạng thái mới của một thiết bị, giữ trạng thái cũ khi danh sách không nói được gì hơn.
  // Không có thiết bị loại đó → 'khong-co'. Có rồi mà trước đó 'khong-co' → '' (vừa cắm vào). Còn lại (bi-chan, dang-ban…)
  // giữ nguyên: danh sách vẫn liệt kê thiết bị dù chưa cho quyền / đang bị ứng dụng khác dùng.
  function theoDanhSach(thietBi, ds, cu = '') {
    if (!Array.isArray(ds)) return cu;
    const co = ds.some((d) => d?.kind === LOAI[thietBi]);
    if (!co) return 'khong-co';
    return cu === 'khong-co' ? '' : cu;
  }

  // Quyền đổi (navigator.permissions 'change') → trạng thái mới. 'granted' gỡ 'bi-chan'; 'denied' → 'bi-chan'.
  function theoQuyen(state, cu = '') {
    if (state === 'denied') return cu === 'khong-co' ? cu : 'bi-chan';
    if (state === 'granted' && cu === 'bi-chan') return '';
    return cu;
  }

  // Dòng tóm tắt trên ô "Bạn": '' khi cả hai dùng được.
  function tomTat(tt) {
    const thieu = ['cam', 'mic'].filter((k) => tt?.[k]);
    if (!thieu.length) return '';
    if (thieu.length === 2 && tt.cam === tt.mic && tt.cam === 'khong-co') return 'Không có camera và micro';
    if (thieu.length === 2 && tt.cam === tt.mic && tt.cam === 'bi-chan') return 'Chưa cho phép camera và micro';
    return thieu.map((k) => moTa(k, tt[k])).join(' · ');
  }

  // Thiết bị vừa dùng được lại (cắm vào / cho quyền) → cần báo "bấm Bật … để bật".
  const vuaCoLai = (cu, moi) => !!cu && !moi;

  return { phanLoaiLoi, moTa, goiY, theoDanhSach, theoQuyen, tomTat, vuaCoLai };
})();

if (typeof module === 'object' && module.exports) module.exports = ThietBi;
