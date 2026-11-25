'use strict';
// Classic Worker phân tích camera trên máy học sinh (thiet-ke.md mục 41.3). Classic (không phải module) vì MediaPipe nạp
// vision_wasm_internal.js bằng importScripts. Tạo bởi giam-sat-ai.js: new Worker('/nhan-dien/worker-cam.js').
// Ảnh camera KHÔNG BAO GIỜ rời Worker: chỉ trả cờ / số đếm.
// Tin vào:
//   {loai: 'nap', thuVien, ch: {mauCamGiay, chuKyCamGiay, nguongYawDo, nguongCuiDo, nguongNgangDo, camMocChuanGiay, heSoMayYeu},
//    phanCung: {hardwareConcurrency, deviceMemory}, batDau}
//       → {loai: 'da-nap', bac, henMs} | {loai: 'tat', tat: 'thieu-thu-vien' | 'mang' | 'loi'}   ('mang': trang thử lại sau, không gửi máy chủ)
//   {loai: 'khung', anh: ImageBitmap (vừa 320×240, chuyển quyền), luc: Date.now()}   (mọi `luc` là Date.now(): Worker và trang khác gốc performance.now())
//       → {loai: 'mau', mau: null | {soMat, nhinNgoai, coLm, nhamMat, coDt, dienThoai, ms}, bac, thieu, tat, henMs}
//   {loai: 'cpu', laCpu, luc}   (qualityLimitationReason của track gửi)
//   {loai: 'dong'}

let thuVien = null, tep = null, mp = null;
let blaze = null, lm = null, dt = null;
let cs = null, moc = null, nguong = null;
let mods = null;

// Wasm của MediaPipe in "INFO: Created TensorFlow Lite XNNPACK delegate for CPU." bằng console.error (không phải lỗi): chuyển đúng các
// dòng "INFO: " sang console.info (cài trước khi nạp wasm) để e2e không thấy lỗi console giả.
(() => {
  const goc = console.error;
  console.error = function (...a) {
    if (a.length === 1 && typeof a[0] === 'string' && /^INFO: /.test(a[0])) { console.info(a[0]); return; }
    return goc.apply(this, a);
  };
})();

// Worker chỉ được gọi mạng về đúng máy chủ của trang (cùng gốc). MediaPipe 1.2.2 tự gửi thống kê sử dụng
// (POST https://odml.pa.googleapis.com/v1/log mỗi 60 s và lúc đóng): chặn tại đây để không gì rời máy học sinh ngoài API hoc-online.
// Từ chối (không trả 200 giả) để bộ ghi của MediaPipe tự tắt sau lần đầu. Máy chủ còn gửi kèm CSP connect-src 'self' cho file này.
(() => {
  const goc = self.fetch.bind(self);
  self.fetch = function (dauVao, tuyChon) {
    let u = null;
    try { u = new URL(dauVao instanceof Request ? dauVao.url : String(dauVao), self.location.href); } catch { u = null; }
    if (u && u.protocol !== 'blob:' && u.protocol !== 'data:' && u.origin !== self.location.origin) {
      return Promise.reject(new TypeError('Chặn yêu cầu ra ngoài máy chủ lớp học'));
    }
    return goc(dauVao, tuyChon);
  };
})();

// Thiếu file thật (404 / 410) → 'thieu-thu-vien' (tắt hẳn). Lỗi mạng / 5xx / đứt giữa chừng → LoiMang: thử lại sau, không tắt.
class LoiThieu extends Error {}
class LoiMang extends Error {}

// Tự tải file mô hình (để phân biệt 404 với mạng chập chờn, và để thời gian tải không lẫn vào thời gian xử lý khung).
async function taiMoHinh(url) {
  let r;
  try { r = await fetch(url); } catch (e) { throw new LoiMang(`${url}: ${e.message}`); }
  if (r.status === 404 || r.status === 410) throw new LoiThieu(`${url}: HTTP ${r.status}`);
  if (!r.ok) throw new LoiMang(`${url}: HTTP ${r.status}`);
  try { return new Uint8Array(await r.arrayBuffer()); } catch (e) { throw new LoiMang(`${url}: ${e.message}`); }
}

// Lỗi lúc nạp thư viện (import / wasm do MediaPipe tự tải): hỏi lại bằng HEAD để biết thiếu file hay mạng lỗi.
async function phanLoaiLoi(err, urls) {
  if (err instanceof LoiThieu || err instanceof LoiMang) return err;
  for (const u of urls) {
    let r;
    try { r = await fetch(u, { method: 'HEAD', cache: 'no-store' }); } catch { return new LoiMang(String(err?.message || err)); }
    if (r.status === 404 || r.status === 410) return new LoiThieu(`${u}: HTTP ${r.status}`);
    if (!r.ok) return new LoiMang(`${u}: HTTP ${r.status}`);
  }
  return err;
}

const TEP_MO_HINH = { blaze: 'blaze_face_short_range.tflite', lm: 'face_landmarker.task', dt: 'efficientdet_lite0.tflite' };

async function taoBo(loai, tenTep, tuyChon) {
  const buf = await taiMoHinh(`${thuVien}/${tenTep}`);
  try {
    return await mp[loai].createFromOptions(tep, { ...tuyChon, baseOptions: { modelAssetBuffer: buf, delegate: 'CPU' } });
  } catch (err) {
    throw await phanLoaiLoi(err, [`${thuVien}/wasm/vision_wasm_internal.js`, `${thuVien}/wasm/vision_wasm_internal.wasm`]);
  }
}

const napBlaze = () => taoBo('FaceDetector', TEP_MO_HINH.blaze, { runningMode: 'IMAGE', minDetectionConfidence: 0.5 });
const napLm = () => taoBo('FaceLandmarker', TEP_MO_HINH.lm, {
  runningMode: 'IMAGE', numFaces: 2, outputFacialTransformationMatrixes: true, outputFaceBlendshapes: true,
});
const napDt = () => taoBo('ObjectDetector', TEP_MO_HINH.dt, {
  runningMode: 'IMAGE', scoreThreshold: 0.45, categoryAllowlist: ['cell phone'], maxResults: 2,
});

// FaceLandmarker (3,7 MB) / EfficientDet (4,6 MB) nạp NỀN khi bậc cần lần đầu: khung đang xử lý không chờ (trang đặt hạn 60 s cho
// mỗi khung — tải chậm không được coi là máy chậm). Chưa có thì nhịp đó dùng BlazeFace thay FaceLandmarker / bỏ điện thoại.
// Mạng lỗi: thử lại sau 15 s, 30 s, 60 s… (tối đa 5 phút). 404: tắt camera ('thieu-thu-vien').
const dangNap = { lm: null, dt: null };
const thuLaiSau = { lm: 0, dt: 0 };
const soLanLoiMang = { lm: 0, dt: 0 };
let daDong = false;

function napNen(k) {
  if (dangNap[k] || Date.now() < thuLaiSau[k]) return;
  dangNap[k] = (k === 'lm' ? napLm() : napDt()).then((bo) => {
    soLanLoiMang[k] = 0;
    if (daDong || !cs || cs.tat || !mods.LICH[cs.bac]?.[k]) { dong(bo); return; }
    if (k === 'lm') lm = bo; else dt = bo;
  }, (err) => {
    if (err instanceof LoiThieu) cs?.tatHan('thieu-thu-vien');
    else if (err instanceof LoiMang) thuLaiSau[k] = Date.now() + Math.min(300_000, 15_000 * 2 ** soLanLoiMang[k]++);
    else cs?.ghiLoi();
  }).finally(() => { dangNap[k] = null; });
}

function dong(bo) { try { bo?.close(); } catch { /* đã đóng */ } }

// Bỏ mô hình bậc hiện tại không dùng nữa (trả RAM).
function donTheoBac() {
  const l = mods.LICH[cs.bac];
  if (!l?.lm && lm) { dong(lm); lm = null; }
  if (!l?.dt && dt) { dong(dt); dt = null; }
}

function traLoi(mau) {
  self.postMessage({ loai: 'mau', mau, bac: cs.bac, thieu: cs.thieu, tat: cs.tat, henMs: cs.henMs });
}

async function nap(m) {
  thuVien = m.thuVien;
  const ch = m.ch || {};
  nguong = { nguongYawDo: +ch.nguongYawDo || 35, nguongCuiDo: +ch.nguongCuiDo || 35, nguongNgangDo: +ch.nguongNgangDo || 30 };
  const [bacCam, tuThe] = await Promise.all([import('/nhan-dien/bac-cam.mjs'), import('/nhan-dien/tu-the-dau.mjs')]);
  mods = { ...bacCam, ...tuThe };
  cs = new mods.ChinhSachCam({ phanCung: m.phanCung, mauCamGiay: +ch.mauCamGiay || 2.5, cuaSoGiay: +ch.chuKyCamGiay || 12, heSo: +ch.heSoMayYeu || 1 });
  moc = new mods.MocChuan(+ch.camMocChuanGiay || 60, m.batDau ?? Date.now());
  try { mp = await import(`${thuVien}/vision_bundle.mjs`); } catch (e) { throw await phanLoaiLoi(e, [`${thuVien}/vision_bundle.mjs`]); }
  try { tep = await mp.FilesetResolver.forVisionTasks(`${thuVien}/wasm`); } catch (e) { throw await phanLoaiLoi(e, [`${thuVien}/wasm/vision_wasm_internal.js`]); }
  blaze = await napBlaze();
}

// Mặt lớn nhất của FaceLandmarker (khung bao các điểm mốc).
function matLonNhatLm(kq) {
  let tot = -1, dt0 = -1;
  (kq.faceLandmarks || []).forEach((ds, i) => {
    let x0 = 1, x1 = 0, y0 = 1, y1 = 0;
    for (const p of ds) { if (p.x < x0) x0 = p.x; if (p.x > x1) x1 = p.x; if (p.y < y0) y0 = p.y; if (p.y > y1) y1 = p.y; }
    const s = (x1 - x0) * (y1 - y0);
    if (s > dt0) { dt0 = s; tot = i; }
  });
  return tot;
}
function matLonNhatBlaze(kq) {
  let tot = null, s0 = -1;
  for (const d of kq.detections || []) {
    const b = d.boundingBox;
    const s = b ? b.width * b.height : 0;
    if (s > s0) { s0 = s; tot = d; }
  }
  return tot;
}

async function hieuChinh(anh, luc) {
  let t = 0;
  for (let i = 0; i < 3; i++) {
    const t0 = performance.now();
    blaze.detect(anh);
    t = performance.now() - t0;
  }
  cs.ghiDo(t, luc);
  donTheoBac();
}

async function xuLyKhung(anh, luc) {
  if (!cs.daDo) await hieuChinh(anh, luc);
  if (cs.tat) return null;
  const viec = cs.viecNhipNay();
  const msMoi = {};
  let soMat = 0, nhinNgoai = false, coLm = false, nhamMat = false, coDt = false, dienThoai = false;
  let tong = 0;
  // Mô hình nặng chưa nạp xong: nạp nền, nhịp này dùng BlazeFace (luôn có) thay FaceLandmarker.
  if (viec.lm && !lm) { napNen('lm'); viec.lm = false; viec.blaze = true; }
  if (viec.blaze) {
    const t0 = performance.now();
    const kq = blaze.detect(anh);
    msMoi.blaze = performance.now() - t0;
    tong += msMoi.blaze;
    soMat = (kq.detections || []).length;
    const g = mods.gocBlaze((matLonNhatBlaze(kq)?.keypoints) || null);
    nhinNgoai = soMat > 0 && mods.nhinNgangBlaze(g);
  }
  if (viec.lm) {
    lm ??= await napLm();
    const t0 = performance.now();
    const kq = lm.detect(anh);
    msMoi.lm = performance.now() - t0;
    tong += msMoi.lm;
    coLm = true;
    soMat = (kq.faceLandmarks || []).length;
    nhinNgoai = false;
    if (soMat >= 1) {
      const i = matLonNhatLm(kq);
      const goc = mods.gocDau(kq.facialTransformationMatrixes?.[i]);
      moc.ghi(soMat, goc, luc);
      nhinNgoai = mods.coTuThe(goc, moc.lay(luc), nguong).nhinNgoai;
      const bs = kq.faceBlendshapes?.[i]?.categories || [];
      const diem = (ten) => bs.find((x) => x.categoryName === ten)?.score ?? 0;
      nhamMat = diem('eyeBlinkLeft') > 0.6 && diem('eyeBlinkRight') > 0.6;
    } else moc.ghi(0, null, luc);
  }
  if (viec.dt && soMat >= 1 && !dt) napNen('dt');
  if (viec.dt && soMat >= 1 && dt) {
    const t0 = performance.now();
    const kq = dt.detect(anh);
    msMoi.dt = performance.now() - t0;
    tong += msMoi.dt;
    coDt = true;
    dienThoai = (kq.detections || []).length > 0;
  }
  cs.ghiNhip(msMoi, luc);
  donTheoBac();
  return { soMat, nhinNgoai, coLm, nhamMat: coLm && nhamMat, coDt, dienThoai, ms: Math.round(tong) };
}

self.onmessage = async (e) => {
  const m = e.data || {};
  if (m.loai === 'nap') {
    try {
      await nap(m);
      self.postMessage({ loai: 'da-nap', bac: cs.bac, henMs: cs.henMs });
    } catch (err) {
      const tat = err instanceof LoiThieu ? 'thieu-thu-vien' : err instanceof LoiMang ? 'mang' : 'loi';
      self.postMessage({ loai: 'tat', tat, thongDiep: String(err?.message || err).slice(0, 300) });
    }
  } else if (m.loai === 'khung') {
    const anh = m.anh;
    let mau = null;
    try {
      if (!cs || cs.tat) { /* đã tắt */ } else mau = await xuLyKhung(anh, m.luc ?? Date.now());
    } catch (err) {
      if (err instanceof LoiThieu) cs.tatHan('thieu-thu-vien');
      else cs?.ghiLoi();
    } finally {
      try { anh?.close(); } catch { /* đã đóng */ }
    }
    if (cs?.tat) { dong(blaze); dong(lm); dong(dt); blaze = lm = dt = null; }
    if (cs) traLoi(mau);
  } else if (m.loai === 'cpu') {
    if (cs && !cs.tat) { cs.ghiCpu(!!m.laCpu, m.luc ?? Date.now()); donTheoBac(); }
  } else if (m.loai === 'dong') {
    daDong = true;
    dong(blaze); dong(lm); dong(dt);
    blaze = lm = dt = null;
    self.close();
  }
};
