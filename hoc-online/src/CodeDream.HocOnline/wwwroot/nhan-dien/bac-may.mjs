// Chọn bậc chạy AI màn hình theo sức máy học sinh (thiet-ke.md mục 41.3; module thuần, thử được bằng Node).
// Ngưỡng rút từ spike (nhan-dien-web/README.md, mục "Số đo"): M4 tiết lưu CPU 6× (≈ laptop Celeron / i3 cũ): mô hình ảnh
// MobileCLIP-S0 ≈ 0,85 s/ảnh, OCR (det 544) ≈ 6,7 s trung vị, 10,4 s p95.
//
// Bậc (chỉ hạ, không nâng lại trong một lượt vào lớp):
//   'day-du'  mỗi chuKyManHinhGiay (10 s): mô hình ảnh; OCR chỉ khi nhãn cao nhất là nhãn chơi. MỘT Worker sống suốt buổi.
//   'nhe'     mỗi chuKyNheGiay (30 s): tạo Worker cho mỗi mẫu, terminate() ngay sau mẫu (trả hết ~300–450 MB RAM).
//   'tat'     không chạy mô hình; vẫn gửi mẫu trạng thái. lyDo: 'may-yeu' (chậm / lỗi / thiếu RAM), 'khong-ho-tro' (thiếu WebAssembly
//             SIMD / Worker / OffscreenCanvas), 'thieu-thu-vien' (tải /lib 404), 'loi' (Worker hỏng ngoài dự kiến).
// Mọi ngưỡng thời gian xử lý (ms) nhân với `heSo` = heSoMayYeu của máy chủ (mặc định 1; e2e đặt 10 để máy thử chạy chậm không bị coi
// là máy yếu). Thời gian quan sát (30 s CPU) là giờ thật, không nhân.
export const NGUONG = {
  chuKyDayDuGiay: 10,
  chuKyNheGiay: 30,
  soMauXet: 3, // trung vị của 3 mẫu gần nhất (bỏ mẫu đầu: khởi động wasm)
  anhDayDuMs: 1500, // ≈ 1,8 × M4@6×
  ocrDayDuMs: 12000,
  anhNheMs: 3500, // ≈ 4 × M4@6× ⇒ máy chậm hơn laptop Celeron cũ khoảng 4 lần thì tắt
  ocrNheMs: 25000,
  motLanToiDaMs: 45000, // một lần phân loại (ảnh + OCR) quá 45 s ⇒ tắt ngay
  napToiDaMs: 60000, // tạo phiên quá 60 s (chỉ đo phần tạo phiên, mạng chậm không tính)
  loiLienTiep: 3,
  ramNheGB: 2, // navigator.deviceMemory ≤ 2 ⇒ bắt đầu ở bậc 'nhe'
  ramTatGB: 1, // ≤ 1 ⇒ tắt
  cpuLienTucMs: 30000, // qualityLimitationReason === 'cpu' liên tục ≥ 30 s ⇒ hạ một bậc
};

export const LY_DO_TAT = ['dang-tai', 'may-yeu', 'khong-ho-tro', 'thieu-thu-vien', 'loi', 'khong-chia-se'];

const trungVi = (a) => { const s = [...a].sort((x, y) => x - y); return s.length ? s[(s.length - 1) >> 1] : 0; };
const soDuong = (x, md) => (Number.isFinite(+x) && +x > 0 ? +x : md);

/** Kiểm tra trình duyệt trước khi tải mô hình. Trả null (được) hoặc lý do 'khong-ho-tro'. */
export function kiemTraHoTro(g = globalThis) {
  try {
    // module wasm nhỏ nhất có lệnh SIMD (v128.const) — onnxruntime-web 1.31 chỉ có bản SIMD
    const simd = new Uint8Array([0, 97, 115, 109, 1, 0, 0, 0, 1, 5, 1, 96, 0, 1, 123, 3, 2, 1, 0, 10, 22, 1, 20, 0, 253, 12, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 11]);
    if (!g.WebAssembly?.validate(simd)) return 'khong-ho-tro';
  } catch { return 'khong-ho-tro'; }
  if (typeof g.Worker !== 'function' || typeof g.OffscreenCanvas !== 'function') return 'khong-ho-tro';
  return null;
}

/** Đếm thời gian `qualityLimitationReason === 'cpu'` liên tục. ghi() trả true đúng một lần mỗi khi đủ `lienTucMs` (rồi đếm lại). */
export class DemCpu {
  constructor(lienTucMs = NGUONG.cpuLienTucMs) { this.lienTucMs = lienTucMs; this.tu = null; }
  ghi(laCpu, luc) {
    if (!laCpu) { this.tu = null; return false; }
    if (this.tu === null) { this.tu = luc; return false; }
    if (luc - this.tu >= this.lienTucMs) { this.tu = luc; return true; }
    return false;
  }
}

export class TheoDoiMay {
  /**
   * ramGB: navigator.deviceMemory (null = không biết). heSo: heSoMayYeu. chuKyDayDuGiay / chuKyNheGiay: từ GET /ai/cau-hinh.
   */
  constructor({ ramGB = null, heSo = 1, chuKyDayDuGiay = null, chuKyNheGiay = null, nguong = NGUONG } = {}) {
    const h = soDuong(heSo, 1);
    this.ng = { ...nguong };
    for (const k of ['anhDayDuMs', 'ocrDayDuMs', 'anhNheMs', 'ocrNheMs', 'motLanToiDaMs', 'napToiDaMs']) this.ng[k] = nguong[k] * h;
    this.ng.chuKyDayDuGiay = soDuong(chuKyDayDuGiay, nguong.chuKyDayDuGiay);
    this.ng.chuKyNheGiay = Math.max(this.ng.chuKyDayDuGiay, soDuong(chuKyNheGiay, nguong.chuKyNheGiay));
    this.anh = [];
    this.ocr = [];
    this.loi = 0;
    this.soMau = 0;
    this.soOcr = 0;
    this.bac = 'day-du';
    this.lyDo = null;
    this.cpu = new DemCpu(nguong.cpuLienTucMs);
    const ram = Number.isFinite(+ramGB) && ramGB !== null && ramGB !== '' ? +ramGB : null;
    if (ram !== null && ram <= nguong.ramTatGB) this.tat('may-yeu');
    else if (ram !== null && ram <= nguong.ramNheGB) this.bac = 'nhe';
  }

  /** Chu kỳ (giây) của bậc hiện tại; bậc 'tat' gửi mẫu trạng thái theo chu kỳ nhẹ. */
  get chuKyGiay() { return this.bac === 'day-du' ? this.ng.chuKyDayDuGiay : this.ng.chuKyNheGiay; }
  /** Bậc 'nhe': tạo Worker cho mỗi mẫu, đóng ngay sau mẫu. */
  get workerTheoMau() { return this.bac === 'nhe'; }

  tat(lyDo) { if (this.bac !== 'tat') { this.bac = 'tat'; this.lyDo = lyDo; } return this.bac; }

  /** Thời gian tạo phiên (không gồm tải mạng). */
  ghiNap(napMs) { if (this.bac !== 'tat' && napMs > this.ng.napToiDaMs) this.tat('may-yeu'); return this.bac; }

  /** Mỗi lần đọc thống kê WebRTC: laCpu = track gửi bị giới hạn vì CPU. Liên tục ≥ 30 s ⇒ 'day-du' → 'nhe'. */
  ghiCpu(laCpu, luc = Date.now()) {
    if (this.cpu.ghi(laCpu, luc) && this.bac === 'day-du') this.bac = 'nhe';
    return this.bac;
  }

  /** Ghi một lần phân loại: {anhMs, ocrMs (0 khi không OCR), loi: bool}. Trả bậc mới. */
  ghiMau({ anhMs = 0, ocrMs = 0, loi = false } = {}) {
    if (this.bac === 'tat') return this.bac;
    if (loi) {
      if (++this.loi >= this.ng.loiLienTiep) this.tat('may-yeu');
      return this.bac;
    }
    this.loi = 0;
    if (anhMs + ocrMs > this.ng.motLanToiDaMs) { this.tat('may-yeu'); return this.bac; }
    // Mẫu đầu sau mỗi lần tạo phiên chậm hơn hẳn (khởi động wasm): chỉ bỏ ở bậc 'day-du' (Worker sống cả buổi). Bậc 'nhe' mẫu nào
    // cũng là mẫu đầu của một phiên mới nên tính hết (ngưỡng nhẹ đã rộng hơn).
    const ocrDau = ocrMs > 0 && ++this.soOcr === 1;   // lần OCR đầu của phiên (cold)
    if (++this.soMau === 1 && this.bac === 'day-du') return this.bac;
    this.anh.push(anhMs);
    if (this.anh.length > this.ng.soMauXet) this.anh.shift();
    // OCR chỉ chạy khi nghi chơi nên lần OCR đầu thường KHÔNG rơi vào mẫu đầu đã bỏ: đó là lần đầu của phiên det / rec (cấp phát, khởi
    // động nhân tính) — chậm hơn ~1,3×. Bậc 'day-du' bỏ lần OCR đầu như bỏ mẫu đầu của mô hình ảnh (bậc 'nhe': phiên mới mỗi mẫu, tính hết).
    if (ocrMs > 0 && !(ocrDau && this.bac === 'day-du')) {
      this.ocr.push(ocrMs);
      if (this.ocr.length > this.ng.soMauXet) this.ocr.shift();
    }
    const a = this.anh.length >= this.ng.soMauXet ? trungVi(this.anh) : 0;
    const o = this.ocr.length ? trungVi(this.ocr) : 0; // OCR hiếm: xét ngay từ lần OCR đầu được tính
    if (a > this.ng.anhNheMs || o > this.ng.ocrNheMs) this.tat('may-yeu');
    else if (this.bac === 'day-du' && (a > this.ng.anhDayDuMs || o > this.ng.ocrDayDuMs)) this.bac = 'nhe';
    return this.bac;
  }
}
