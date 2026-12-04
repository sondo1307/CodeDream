'use strict';
// Video từ xa (mục 55 thiet-ke.md): nhận cam của người khác và gắn vào <video>. Tệp này chỉ có hàm thuần (không đụng DOM /
// LiveKit thật) để giao-vien.js, hoc-vien.js dùng và `node --test` kiểm được (nạp bằng require như thiet-bi.js).
// Nguồn theo LiveKit Track.Source: 'camera' | 'microphone' | 'screen_share' | 'screen_share_audio'; loại: 'audio' | 'video'.
const VideoXa = (() => {
  // Phần tử <video> CỐ ĐỊNH của trang (vd. #cam-gv) có cần gắn (lại) track không. Gỡ srcObject để tạm tắt ô (giáo viên tắt cam
  // tạm thời = TrackMuted) không làm track quên phần tử: attachedElements vẫn còn → trước đây kiểm "đã gắn chưa" chỉ bằng
  // attachedElements nên bật lại cam là ô đen mãi. Kiểm thêm srcObject có đang chứa đúng MediaStreamTrack của track không.
  function canGanLai(track, el) {
    if (!track || !el) return false;
    if (!(track.attachedElements || []).includes(el)) return true;
    const ms = el.srcObject;
    if (!ms) return true;
    const mst = track.mediaStreamTrack;
    return !!mst && typeof ms.getTracks === 'function' && !ms.getTracks().includes(mst);
  }

  // Người dạy nhận gì của MỘT NGƯỜI DẠY KHÁC (trang giao-vien.js kết nối phòng chính + mọi phòng nhóm cùng lúc):
  //  - tiếng (mic, tiếng màn hình): chỉ ở phòng mình đang đứng;
  //  - cam: ở mọi phòng (người kia chỉ phát ở phòng họ đang đứng) → ô "Thầy cô khác" cạnh ô "Bạn". Trước đây không nhận
  //    nên hai thầy cô / quản trị cùng vào lớp không ai thấy cam của nhau;
  //  - màn hình: ở phòng chính, chất lượng cao (sân khấu).
  function nhanTuNguoiDayKhac({ phong, phongDung, nguon, loai }) {
    if (nguon === 'screen_share' && phong === 'chinh') return { can: true, cao: true };
    if (nguon === 'camera') return { can: true, cao: false };
    return { can: loai === 'audio' && phong === phongDung, cao: false };
  }

  // Trang học sinh, phòng chính: cam người dạy nào lên sân khấu, cam nào ở ô bên (#o-cam-gv).
  // coCam: danh tính người dạy đang có cam (theo thứ tự); dangNoi: danh tính người dạy đang nói (hoặc null);
  // sanKhauLaCam: sân khấu đang chiếu cam người dạy (không có màn hình / bảng / trình chiếu).
  // Sân khấu: người đang nói, không thì người đầu tiên. Ô bên: khi sân khấu đã là cam thì là cam của người dạy KHÁC (nếu có),
  // không thì cùng người với sân khấu (để học sinh vẫn thấy mặt thầy cô khi sân khấu chiếu màn hình).
  // anBen: ô bên trùng cam đang ở sân khấu → ẩn ô (track vẫn gắn, không tốn thêm: adaptiveStream theo ô lớn nhất đang hiện).
  function chonCamGv(coCam, dangNoi, sanKhauLaCam) {
    const ds = coCam || [];
    const sanKhau = (dangNoi && ds.includes(dangNoi) ? dangNoi : ds[0]) ?? null;
    const khac = sanKhauLaCam ? ds.find((d) => d !== sanKhau) : undefined;
    const ben = khac ?? sanKhau;
    return { sanKhau, ben, anBen: !!sanKhauLaCam && ben === sanKhau };
  }

  return { canGanLai, nhanTuNguoiDayKhac, chonCamGv };
})();

if (typeof module === 'object' && module.exports) module.exports = VideoXa;
