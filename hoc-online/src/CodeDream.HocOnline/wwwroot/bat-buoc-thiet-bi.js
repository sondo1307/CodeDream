'use strict';
// Bắt buộc camera / chia sẻ màn hình (mục 56 thiet-ke.md). Tệp này chỉ có hàm thuần (không đụng DOM / LiveKit) để hoc-vien.js,
// giao-vien.js dùng và `node --test` kiểm được (nạp bằng require như thiet-bi.js, video-xa.js).
// Cài đặt lớp = trường `thietBi` của TrangThaiLop (hoặc GET /thiet-bi ở phòng chờ):
// { cam, manHinh, hanhDong: 'canh-bao' | 'moi-ra', choGiay, choDiDong } (mục 58: choDiDong = nhận học sinh dùng điện thoại / máy tính bảng).
const BatBuocThietBi = (() => {
  const MAC_DINH = Object.freeze({ cam: true, manHinh: true, hanhDong: 'canh-bao', choGiay: 60, choDiDong: false });
  const CHO_TOI_THIEU = 10, CHO_TOI_DA = 600;
  const LOAI = ['cam', 'man-hinh'];

  // Máy chủ cũ không gửi `thietBi` → như trước: bắt bật cả hai, tắt thì chỉ cảnh báo, không nhận điện thoại.
  function chuan(x) {
    if (!x || typeof x !== 'object') return { ...MAC_DINH };
    const g = Number(x.choGiay);
    return {
      cam: x.cam !== false,
      manHinh: x.manHinh !== false,
      hanhDong: x.hanhDong === 'moi-ra' ? 'moi-ra' : 'canh-bao',
      choGiay: Number.isFinite(g) ? Math.min(CHO_TOI_DA, Math.max(CHO_TOI_THIEU, Math.round(g))) : MAC_DINH.choGiay,
      choDiDong: x.choDiDong === true,
    };
  }

  // (mục 58) Trình duyệt này có chia sẻ được màn hình không. Điện thoại, máy tính bảng (Safari iOS/iPadOS, Chrome/Firefox Android)
  // không có getDisplayMedia. Trang không chạy ở HTTPS / localhost thì camera cũng không có: không coi là điện thoại (lỗi khác).
  function chiaSeManHinhDuoc(nav, anToan = true) {
    if (!anToan) return true;
    return typeof nav?.mediaDevices?.getDisplayMedia === 'function';
  }

  // (mục 58) Yêu cầu áp cho chính mình: vào bằng thiết bị không chia sẻ được màn hình và lớp cho phép → không bắt màn hình.
  function cuaToi(yc, diDong) {
    const c = chuan(yc);
    return diDong && c.choDiDong && c.manHinh ? { ...c, manHinh: false } : c;
  }

  // (mục 58) Không chia sẻ được màn hình mà lớp bắt chia sẻ và không nhận điện thoại → không vào được (máy chủ cũng trả 403).
  const chanDiDong = (yc, diDong) => { const c = chuan(yc); return !!diDong && c.manHinh && !c.choDiDong; };

  const LOI_DI_DONG = 'Lớp này bắt buộc chia sẻ toàn màn hình, mà điện thoại / máy tính bảng không chia sẻ được màn hình. '
    + 'Hãy vào lớp bằng máy tính (Chrome, Edge hoặc Firefox), hoặc nhờ thầy cô bật "Cho học sinh dùng điện thoại, máy tính bảng".';

  // Thiết bị bắt buộc đang tắt. co = { cam: bool, manHinh: bool } (track của mình còn chạy).
  function thieu(yc, co) {
    const c = chuan(yc);
    const ds = [];
    if (c.cam && !co?.cam) ds.push('cam');
    if (c.manHinh && !co?.manHinh) ds.push('man-hinh');
    return ds;
  }

  // Phòng chờ: đủ thiết bị bắt buộc thì vào được.
  const duVao = (yc, co) => thieu(yc, co).length === 0;

  // "tắt camera" / "dừng chia sẻ màn hình" / "tắt camera và dừng chia sẻ màn hình".
  function moTa(ds) {
    const co = new Set(ds || []);
    return LOAI.filter((x) => co.has(x)).map((x) => (x === 'cam' ? 'tắt camera' : 'dừng chia sẻ màn hình')).join(' và ');
  }

  // Còn bao nhiêu giây trước khi bị cho ra (làm tròn lên, không âm); chỉ cảnh báo → null.
  function conLaiGiay(yc, tuMs, nowMs) {
    const c = chuan(yc);
    if (c.hanhDong !== 'moi-ra' || !Number.isFinite(tuMs)) return null;
    return Math.max(0, Math.ceil((tuMs + c.choGiay * 1000 - nowMs) / 1000));
  }

  // Lời cảnh báo cho học sinh.
  function loiCanhBao(yc, ds, conLai) {
    const c = chuan(yc);
    const viec = moTa(ds);
    if (!viec) return '';
    const bat = ds.includes('cam') && ds.includes('man-hinh') ? 'bật lại camera và chia sẻ toàn màn hình'
      : ds.includes('cam') ? 'bật lại camera' : 'chia sẻ lại toàn màn hình';
    if (c.hanhDong !== 'moi-ra') return `Bạn đã ${viec}. Giáo viên yêu cầu ${bat} để tiếp tục học.`;
    return `Bạn đã ${viec}. Hãy ${bat} trong ${conLai ?? c.choGiay} giây, nếu không bạn sẽ bị cho ra khỏi lớp.`;
  }

  // Dòng mô tả cài đặt (trang người dạy, phòng chờ học sinh).
  function moTaCaiDat(yc) {
    const c = chuan(yc);
    if (!c.cam && !c.manHinh) return 'Không bắt học sinh bật camera hay chia sẻ màn hình.';
    const can = [c.cam && 'bật camera', c.manHinh && 'chia sẻ toàn màn hình'].filter(Boolean).join(' và ');
    return `Học sinh phải ${can}. ` + (c.hanhDong === 'moi-ra'
      ? `Tắt mà không bật lại trong ${c.choGiay} giây thì bị cho ra khỏi lớp.` : 'Tắt thì bị nhắc bật lại.')
      + (c.manHinh && c.choDiDong ? ' Học sinh dùng điện thoại / máy tính bảng được vào không cần chia sẻ màn hình.' : '');
  }

  return { MAC_DINH, CHO_TOI_THIEU, CHO_TOI_DA, LOI_DI_DONG, chuan, thieu, duVao, moTa, conLaiGiay, loiCanhBao, moTaCaiDat,
    chiaSeManHinhDuoc, cuaToi, chanDiDong };
})();

if (typeof module === 'object' && module.exports) module.exports = BatBuocThietBi;
