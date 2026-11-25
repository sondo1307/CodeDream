// Tư thế đầu từ kết quả MediaPipe (thiet-ke.md mục 41.3; module thuần, thử được bằng Node).
//
// gocDau(ma trận): ma trận biến đổi 4×4 của FaceLandmarker (`facialTransformationMatrixes[i].data`, THEO CỘT: R[r][c] = data[c*4 + r])
// đưa mặt chuẩn (Y lên, Z hướng ra trước mặt) vào không gian camera (Y lên, camera nhìn theo −Z). Cúi đầu = quay quanh trục X làm véc-tơ
// "trước mặt" (0,0,1) thành (0, −sin a, cos a) ⇒ R[2][1] = sin a, R[2][2] = cos a ⇒ pitch = atan2(R[2][1], R[2][2]) = a > 0.
// Vậy **pitch DƯƠNG khi cúi**, âm khi ngửa (bản 4 so `pitch < −nguongCuiDo` là sai dấu: cúi bị coi là ngửa). yaw = asin(−R[2][0]).
//
// gocBlaze(6 điểm của BlazeFace): mắt phải, mắt trái, mũi, miệng, tai phải, tai trái (toạ độ chuẩn hoá 0..1).
// bYaw = độ lệch ngang của mũi so với giữa hai mắt, chia khoảng cách hai mắt: nhìn thẳng ≈ 0, quay ≈ 45° ⇒ |bYaw| ≈ 0,5–0,7.
//
// MocChuan: trung vị yaw / pitch của các mẫu có ĐÚNG 1 mặt (có landmarker) trong `giay` (60) giây đầu. Ngoài khoảng hợp lý (học sinh đang
// không nhìn màn hình lúc vào) hoặc chưa đủ thời gian ⇒ mốc 0.

const doTuRad = (r) => (r * 180) / Math.PI;
const kep = (x) => Math.max(-1, Math.min(1, x));

/** {yaw, pitch} (độ) từ ma trận 4×4 theo cột; null nếu thiếu. */
export function gocDau(mt) {
  const d = mt?.data ?? mt;
  if (!d || d.length < 16) return null;
  const R = (r, c) => d[c * 4 + r];
  const yaw = doTuRad(Math.asin(kep(-R(2, 0))));
  const pitch = doTuRad(Math.atan2(R(2, 1), R(2, 2)));
  return { yaw, pitch };
}

/** bYaw từ 6 điểm BlazeFace (mảng {x, y}); null nếu thiếu. Hai mắt gần như trùng nhau (mặt nghiêng hẳn) ⇒ ±2. */
export function gocBlaze(diem) {
  if (!diem || diem.length < 3) return null;
  const [mp, mt, mui] = diem;
  const kc = Math.abs(mt.x - mp.x);
  const lech = mui.x - (mp.x + mt.x) / 2;
  if (kc < 1e-3) return { bYaw: lech >= 0 ? 2 : -2 };
  return { bYaw: Math.max(-2, Math.min(2, lech / kc)) };
}

const trungVi = (a) => { const s = [...a].sort((x, y) => x - y); const n = s.length; return n ? (n % 2 ? s[(n - 1) / 2] : (s[n / 2 - 1] + s[n / 2]) / 2) : 0; };

export const GIOI_HAN_MOC = { yawToiDa: 20, pitchMin: -15, pitchMax: 30 };

export class MocChuan {
  /** giay: camMocChuanGiay. batDau: mốc thời gian (ms) khi bắt đầu lấy mẫu camera. */
  constructor(giay = 60, batDau = 0) {
    this.hanMs = batDau + giay * 1000;
    this.yaw = [];
    this.pitch = [];
    this.moc = null; // null = chưa chốt
  }

  /** Ghi một mẫu landmarker. soMat: số mặt; goc: {yaw, pitch} của mặt lớn nhất. */
  ghi(soMat, goc, luc) {
    if (this.moc) return;
    if (luc >= this.hanMs) { this.chot(); return; }
    if (soMat === 1 && goc) { this.yaw.push(goc.yaw); this.pitch.push(goc.pitch); }
  }

  chot() {
    if (this.moc) return this.moc;
    const yaw = this.yaw.length ? trungVi(this.yaw) : 0;
    const pitch = this.pitch.length ? trungVi(this.pitch) : 0;
    const g = GIOI_HAN_MOC;
    this.moc = Math.abs(yaw) > g.yawToiDa || pitch < g.pitchMin || pitch > g.pitchMax ? { yaw: 0, pitch: 0 } : { yaw, pitch };
    return this.moc;
  }

  /** Mốc dùng lúc `luc`: chưa đủ thời gian ⇒ 0. */
  lay(luc) {
    if (!this.moc && luc >= this.hanMs) this.chot();
    return this.moc || { yaw: 0, pitch: 0 };
  }
}

/**
 * Cờ tư thế từ góc landmarker so với mốc. nguong: {nguongYawDo, nguongCuiDo, nguongNgangDo}.
 * cui = pitch − moc.pitch > nguongCuiDo; ngua = pitch − moc.pitch < −nguongNgangDo; nhinNgang = |yaw − moc.yaw| > nguongYawDo.
 */
export function coTuThe(goc, moc, nguong) {
  if (!goc) return { cui: false, ngua: false, nhinNgang: false, nhinNgoai: false };
  const dp = goc.pitch - (moc?.pitch || 0);
  const cui = dp > nguong.nguongCuiDo;
  const ngua = dp < -nguong.nguongNgangDo;
  const nhinNgang = Math.abs(goc.yaw - (moc?.yaw || 0)) > nguong.nguongYawDo;
  return { cui, ngua, nhinNgang, nhinNgoai: cui || ngua || nhinNgang };
}

/** Mẫu BlazeFace: chỉ nhìn ngang (|bYaw| > 0,5). */
export const NGUONG_BYAW = 0.5;
export function nhinNgangBlaze(g) { return !!g && Math.abs(g.bYaw) > NGUONG_BYAW; }
