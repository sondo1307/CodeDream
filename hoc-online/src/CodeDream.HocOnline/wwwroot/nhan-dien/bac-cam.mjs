// Chính sách bậc AI camera theo sức máy học sinh (thiet-ke.md mục 41.3; module thuần, thử được bằng Node).
//
// | Bậc         | Chạy (nhịp = mauCamGiay, mặc định 2,5 s)                                   | thieu gửi máy chủ                  |
// | 'day-du'    | FaceLandmarker (2 mặt) mỗi nhịp; điện thoại mỗi 4 nhịp (10 s), chỉ khi có mặt | []                                 |
// | 'nhe'       | BlazeFace mỗi nhịp; FaceLandmarker mỗi 4 nhịp (10 s); điện thoại mỗi 12 nhịp (30 s) | []                          |
// | 'toi-thieu' | BlazeFace mỗi 2 nhịp (5 s)                                                  | ['cui', 'nham-mat', 'dien-thoai']  |
// | 'tat'       | không chạy; gửi tat: 'cham' (hoặc lý do khác)                               |                                    |
//
// Bậc đầu: phần cứng (hardwareConcurrency ≤ 2 hoặc deviceMemory ≤ 2 ⇒ 'nhe'; cả hai ⇒ 'toi-thieu') và đo BlazeFace (lần 3 trên khung
// hiện tại, k = t / 3,8 ms: ≤ 3 giữ, ≤ 8 tối đa 'nhe', ≤ 20 tối đa 'toi-thieu', > 20 tắt); lấy bậc thấp hơn. Bậc do đo k là TRẦN khi nâng.
// Đổi bậc: trung vị 5 lần gần nhất mỗi mô hình; tải = Σ trung vị ÷ chu kỳ của mô hình đó. Một cửa sổ (chuKyCamGiay) vượt 4 % một lõi
// hoặc có lần > 250 ms là "vượt"; 2 cửa sổ vượt liền ⇒ hạ một bậc. Dưới 1,5 % liên tục 2 phút ⇒ nâng một bậc (không quá trần).
// (Mỗi lần đã phải hạ khỏi một bậc, thời gian chờ để nâng lại bậc đó gấp đôi: 2, 4, 8… phút.)
// qualityLimitationReason 'cpu' liên tục ≥ 30 s ⇒ hạ một bậc. Tắt hẳn chỉ khi đang 'toi-thieu' mà trung vị BlazeFace > 150 ms hoặc lỗi 3 lần liền.
// Mọi ngưỡng thời gian xử lý (ms) nhân với heSo (heSoMayYeu): làm bằng cách chia thời gian đo được cho heSo.
import { DemCpu } from './bac-may.mjs';

export const BAC_CAM = ['day-du', 'nhe', 'toi-thieu'];

export const NGUONG_CAM = {
  kChuanMs: 3.8, // BlazeFace trên M4 (lần 3, khung 320×240)
  kGiu: 3, kNhe: 8, kToiThieu: 20,
  nganSach: 0.04, // ≤ 4 % một lõi
  nganSachNang: 0.015, // dưới 1,5 % ...
  nangSauMs: 120000, // ... suốt 2 phút thì nâng
  motLanToiDaMs: 250,
  blazeTatMs: 150,
  soLanXet: 5,
  cuaSoVuotLien: 2,
  loiLienTiep: 3,
  cpuLienTucMs: 30000,
};

// Lịch mỗi bậc: nhịp cơ bản (bội của mauCamGiay) và mỗi bao nhiêu nhịp chạy một mô hình (0 = không chạy).
export const LICH = {
  'day-du': { nhip: 1, blaze: 0, lm: 1, dt: 4 },
  nhe: { nhip: 1, blaze: 1, lm: 4, dt: 12 },
  'toi-thieu': { nhip: 2, blaze: 1, lm: 0, dt: 0 },
};

export const THIEU = { 'day-du': [], nhe: [], 'toi-thieu': ['cui', 'nham-mat', 'dien-thoai'] };

const thapHon = (a, b) => (BAC_CAM.indexOf(a) >= BAC_CAM.indexOf(b) ? a : b);
const trungVi = (a) => { const s = [...a].sort((x, y) => x - y); return s.length ? s[(s.length - 1) >> 1] : 0; };

/** Bậc theo phần cứng. */
export function bacPhanCung({ hardwareConcurrency = null, deviceMemory = null } = {}) {
  const itLoi = Number.isFinite(hardwareConcurrency) && hardwareConcurrency <= 2;
  const itRam = Number.isFinite(deviceMemory) && deviceMemory <= 2;
  if (itLoi && itRam) return 'toi-thieu';
  if (itLoi || itRam) return 'nhe';
  return 'day-du';
}

/** Bậc tối đa theo thời gian BlazeFace đo được (ms, lần 3). 'tat' khi quá chậm. */
export function bacTheoDo(tMs, heSo = 1, ng = NGUONG_CAM) {
  const k = tMs / (ng.kChuanMs * (heSo > 0 ? heSo : 1));
  if (k <= ng.kGiu) return 'day-du';
  if (k <= ng.kNhe) return 'nhe';
  if (k <= ng.kToiThieu) return 'toi-thieu';
  return 'tat';
}

export class ChinhSachCam {
  /**
   * phanCung: {hardwareConcurrency, deviceMemory}. mauCamGiay: nhịp cơ bản. cuaSoGiay: chuKyCamGiay (độ dài một cửa sổ xét tải).
   * heSo: heSoMayYeu.
   */
  constructor({ phanCung = {}, mauCamGiay = 2.5, cuaSoGiay = 12, heSo = 1, nguong = NGUONG_CAM } = {}) {
    this.ng = nguong;
    this.heSo = heSo > 0 ? heSo : 1;
    this.mauMs = (mauCamGiay > 0 ? mauCamGiay : 2.5) * 1000;
    this.cuaSoMs = (cuaSoGiay > 0 ? cuaSoGiay : 12) * 1000;
    this.bac = bacPhanCung(phanCung);
    this.tran = 'day-du';
    this.tat = null; // null | 'cham' | 'loi' | 'thieu-thu-vien' | 'khong-ho-tro'
    this.daDo = false;
    this.nhip = 0;
    this.ms = { blaze: [], lm: [], dt: [] };
    this.loi = 0;
    this.cuaSoTu = null;
    this.vuotTrongCuaSo = false;
    this.soCuaSoVuot = 0;
    this.thapTu = null;
    this.soLanHa = {}; // bậc → số lần đã phải hạ khỏi bậc đó: nâng lại cần chờ 2, 4, 8… phút (tránh nâng / hạ qua lại)
    this.cpu = new DemCpu(nguong.cpuLienTucMs);
  }

  /** Sau khi đo BlazeFace 3 lần (tMs = lần 3). Trả bậc. */
  ghiDo(tMs, luc = 0) {
    this.daDo = true;
    const theoDo = bacTheoDo(tMs, this.heSo, this.ng);
    if (theoDo === 'tat') { this.tatHan('cham'); return this.bac; }
    this.tran = theoDo;
    this.bac = thapHon(this.bac, theoDo);
    this.batDauCuaSo(luc);
    return this.bac;
  }

  batDauCuaSo(luc) { this.cuaSoTu = luc; this.vuotTrongCuaSo = false; this.thapTu = null; }

  tatHan(lyDo) { if (!this.tat) this.tat = lyDo; }

  get dangChay() { return !this.tat; }
  get thieu() { return THIEU[this.bac] || []; }
  /** Thời gian (ms) tới nhịp kế. */
  get henMs() { return this.mauMs * (LICH[this.bac]?.nhip || 1); }

  /** Nhịp này chạy những gì: {blaze, lm, dt}. Gọi một lần mỗi khung; dt chỉ khi `coMat` (kiểm ở nơi gọi sau khi biết có mặt). */
  viecNhipNay() {
    const l = LICH[this.bac];
    const n = this.nhip++;
    return { blaze: !!l.blaze && n % l.blaze === 0, lm: !!l.lm && n % l.lm === 0, dt: !!l.dt && n % l.dt === 0 };
  }

  /** Đổi bậc: đặt lại nhịp để bậc mới bắt đầu bằng một lượt đủ mô hình. */
  doiBac(moi, luc) {
    if (moi === this.bac) return;
    this.bac = moi;
    this.nhip = 0;
    this.ms = { blaze: [], lm: [], dt: [] };
    this.soCuaSoVuot = 0;
    this.batDauCuaSo(luc);
  }

  ha(luc) {
    const i = BAC_CAM.indexOf(this.bac);
    if (i < BAC_CAM.length - 1) {
      this.soLanHa[this.bac] = (this.soLanHa[this.bac] || 0) + 1;
      this.doiBac(BAC_CAM[i + 1], luc);
    }
  }

  nang(luc) {
    const i = BAC_CAM.indexOf(this.bac);
    if (i > 0 && i > BAC_CAM.indexOf(this.tran)) this.doiBac(BAC_CAM[i - 1], luc);
  }

  /** Tải ước tính (phần một lõi) theo trung vị mỗi mô hình và lịch của bậc hiện tại. */
  taiUocTinh() {
    const l = LICH[this.bac];
    let tai = 0;
    for (const m of ['blaze', 'lm', 'dt']) {
      if (!l[m] || !this.ms[m].length) continue;
      const chuKy = this.mauMs * l.nhip * l[m]; // điện thoại chỉ chạy khi có mặt: ước tính như luôn chạy (an toàn)
      tai += trungVi(this.ms[m]) / this.heSo / chuKy;
    }
    return tai;
  }

  /** Ghi một nhịp đã chạy xong: msMoi = {blaze?, lm?, dt?} (ms). Trả bậc (có thể đã đổi / tắt). */
  ghiNhip(msMoi, luc) {
    if (this.tat) return this.bac;
    this.loi = 0;
    for (const [m, v] of Object.entries(msMoi)) {
      if (!Number.isFinite(v)) continue;
      this.ms[m].push(v);
      if (this.ms[m].length > this.ng.soLanXet) this.ms[m].shift();
      if (v / this.heSo > this.ng.motLanToiDaMs) this.vuotTrongCuaSo = true;
    }
    if (this.bac === 'toi-thieu' && this.ms.blaze.length >= this.ng.soLanXet && trungVi(this.ms.blaze) / this.heSo > this.ng.blazeTatMs) {
      this.tatHan('cham');
      return this.bac;
    }
    const tai = this.taiUocTinh();
    if (tai > this.ng.nganSach) this.vuotTrongCuaSo = true;
    // nâng: dưới 1,5 % liên tục 2 phút
    if (tai < this.ng.nganSachNang) {
      if (this.thapTu === null) this.thapTu = luc;
      else if (luc - this.thapTu >= this.ng.nangSauMs * 2 ** (this.soLanHa[BAC_CAM[BAC_CAM.indexOf(this.bac) - 1]] || 0)) {
        const truoc = this.bac;
        this.nang(luc);
        if (this.bac !== truoc) return this.bac;
        // Đã ở đỉnh / trần: không nâng được ⇒ đếm lại từ đây và VẪN xét cửa sổ bên dưới (lần chạy > 250 ms vẫn phải tính).
        this.thapTu = luc;
      }
    } else this.thapTu = null;
    if (this.cuaSoTu === null) this.cuaSoTu = luc;
    if (luc - this.cuaSoTu >= this.cuaSoMs) {
      this.soCuaSoVuot = this.vuotTrongCuaSo ? this.soCuaSoVuot + 1 : 0;
      const thapTu = this.thapTu;
      this.cuaSoTu = luc;
      this.vuotTrongCuaSo = false;
      if (this.soCuaSoVuot >= this.ng.cuaSoVuotLien) {
        if (this.bac === 'toi-thieu') { this.soCuaSoVuot = 0; } // ở đáy: chỉ tắt theo luật 150 ms
        else this.ha(luc);
      } else this.thapTu = thapTu;
    }
    return this.bac;
  }

  /** Một nhịp lỗi. 3 lần liền ⇒ tắt 'loi'. */
  ghiLoi() {
    if (++this.loi >= this.ng.loiLienTiep) this.tatHan('loi');
    return this.bac;
  }

  /** Thống kê WebRTC: track gửi bị giới hạn vì CPU. Liên tục ≥ 30 s ⇒ hạ một bậc (ở đáy thì giữ). */
  ghiCpu(laCpu, luc) {
    if (this.cpu.ghi(laCpu, luc)) this.ha(luc);
    return this.bac;
  }
}
