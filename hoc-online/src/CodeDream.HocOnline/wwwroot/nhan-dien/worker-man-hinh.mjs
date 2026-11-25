// Module Worker phân loại màn hình trên máy học sinh (thiet-ke.md mục 41.4). Tạo bởi giam-sat-ai.js:
//   new Worker('/nhan-dien/worker-man-hinh.mjs', { type: 'module' })
// Tin vào:
//   {loai: 'nap', ort: '/lib/onnxruntime-web-1.31.1', moHinh: '/lib/mo-hinh-man-hinh-1'}
//       → {loai: 'da-nap', napMs, taiMs} | {loai: 'loi-nap', lyDo: 'thieu-thu-vien' | 'mang' | 'loi', thongDiep}
//     taiMs: đồng hồ tường của phần tải mạng (song song); napMs: CHỈ biên dịch wasm + tạo phiên (từ bộ nhớ, không mạng).
//     'mang': lỗi mạng / 5xx / đứt giữa chừng — trang thử lại sau (không phải thiếu thư viện, không phải máy yếu).
//   {loai: 'phan-loai', maMau, anh: ImageBitmap (chuyển quyền)}
//       → {loai: 'kq', maMau, kq: {nhan, doTinCay, luat, xacSuat, tuKhoa, coOcr, doTre}} | {loai: 'loi', maMau, thongDiep}
//     Worker GIỮ khung của maMau này (chỉ một khung) tới khi nhận 'bo-anh' hoặc mẫu kế.
//   {loai: 'jpeg', maMau, chatLuong} → {loai: 'jpeg', maMau, blob: Blob | null}   (null: không còn giữ khung của maMau này)
//   {loai: 'bo-anh'} → bỏ khung đang giữ.
// Chữ OCR đọc được KHÔNG BAO GIỜ ra khỏi Worker: chỉ trả nhãn + số + từ khoá thuộc danh sách cau-hinh.json (ketQuaGui).
import { BoPhanLoaiWeb, MO_HINH_ANH, MO_HINH_OCR, ketQuaGui } from './phan-loai-web.mjs';

const TEN_ANH = 'mobileclip-s0-fp16';
const TEN_OCR = 'v4';

// Worker chỉ được gọi mạng về đúng máy chủ của trang (cùng gốc), như worker-cam.js (onnxruntime-web không tự gửi gì ra ngoài;
// đây là chặn phòng hờ). Máy chủ còn gửi kèm CSP connect-src 'self' cho file này.
{
  const goc = self.fetch.bind(self);
  self.fetch = function (dauVao, tuyChon) {
    let u = null;
    try { u = new URL(dauVao instanceof Request ? dauVao.url : String(dauVao), self.location.href); } catch { u = null; }
    if (u && u.protocol !== 'blob:' && u.protocol !== 'data:' && u.origin !== self.location.origin) {
      return Promise.reject(new TypeError('Chặn yêu cầu ra ngoài máy chủ lớp học'));
    }
    return goc(dauVao, tuyChon);
  };
}

let bo = null;
let cauHinh = null;
let giu = null; // {maMau, anh: ImageBitmap}

function boAnh() {
  try { giu?.anh.close(); } catch { /* đã đóng */ }
  giu = null;
}

// Thiếu file thật (404 / 410) → 'thieu-thu-vien' (máy chủ chưa chạy tai-mo-hinh.mjs: thử lại vô ích). Lỗi mạng / 5xx / đứt giữa chừng →
// 'mang' (trang thử lại sau, không coi là thiếu thư viện hay máy yếu).
class LoiThieu extends Error {}
class LoiMang extends Error {}

async function taiBuf(url) {
  let r;
  try { r = await fetch(url); } catch (e) { throw new LoiMang(`${url}: ${e.message}`); }
  if (r.status === 404 || r.status === 410) throw new LoiThieu(`${url}: HTTP ${r.status}`);
  if (!r.ok) throw new LoiMang(`${url}: HTTP ${r.status}`);
  try { return await r.arrayBuffer(); } catch (e) { throw new LoiMang(`${url}: ${e.message}`); }
}
async function taiJson(url) { return JSON.parse(new TextDecoder().decode(await taiBuf(url))); }

// import() lỗi không cho biết 404 hay mạng: hỏi lại bằng HEAD.
async function nhapModule(url) {
  try { return await import(url); } catch (e) {
    let r;
    try { r = await fetch(url, { method: 'HEAD', cache: 'no-store' }); } catch { throw new LoiMang(`${url}: ${e.message}`); }
    if (r.status === 404 || r.status === 410) throw new LoiThieu(`${url}: HTTP ${r.status}`);
    if (!r.ok) throw new LoiMang(`${url}: HTTP ${r.status}`);
    throw e;   // file có mà không chạy được (cú pháp / trình duyệt) → 'loi'
  }
}

const WASM_ORT = 'ort-wasm-simd-threaded';   // bản ort.wasm.min.mjs 1.31 nạp (SIMD, 1 luồng vẫn dùng file này)

async function nap({ ort: thuMucOrt, moHinh }) {
  // 1) Tải mọi thứ qua mạng trước (đo bằng đồng hồ tường): JS onnxruntime, wasm 14,8 MB, cấu hình, vector câu mô tả, mô hình.
  const t0 = performance.now();
  const ort = await nhapModule(`${thuMucOrt}/ort.wasm.min.mjs`);
  await nhapModule(`${thuMucOrt}/${WASM_ORT}.mjs`);   // để onnxruntime import lại từ bộ nhớ đệm module, không qua mạng lúc tạo phiên
  ort.env.wasm.wasmPaths = `${thuMucOrt}/`;
  ort.env.wasm.numThreads = 1; // không COOP/COEP; 1 luồng để không chiếm nhiều lõi khi đang gọi video
  ort.env.wasm.proxy = false;
  ort.env.logLevel = 'error';
  const daTai = new Map();
  const giuTai = (k, p) => p.then((v) => { daTai.set(k, v); });
  const [wasm, ch] = await Promise.all([
    taiBuf(`${thuMucOrt}/${WASM_ORT}.wasm`), taiJson('/nhan-dien/cau-hinh.json'),
    giuTai('anh', taiBuf(`${moHinh}/${MO_HINH_ANH[TEN_ANH].file}`)),
    giuTai('nhung', taiJson(`/nhan-dien/nhung-${MO_HINH_ANH[TEN_ANH].nhung}.json`)),
    giuTai('det', taiBuf(`${moHinh}/${MO_HINH_OCR[TEN_OCR].det}`)),
    giuTai('rec', taiBuf(`${moHinh}/${MO_HINH_OCR[TEN_OCR].rec}`)),
  ]);
  ort.env.wasm.wasmBinary = wasm;
  cauHinh = ch;
  delete cauHinh.cauMoTa;
  const taiMs = performance.now() - t0;
  // 2) Tạo phiên từ bộ nhớ (không còn mạng): napMs chỉ gồm biên dịch wasm + tạo phiên — dùng xét máy yếu (mục 41.3).
  const lay = (k) => { const v = daTai.get(k); daTai.delete(k); return v; };
  const tenFile = { [MO_HINH_ANH[TEN_ANH].file]: 'anh', [MO_HINH_OCR[TEN_OCR].det]: 'det', [MO_HINH_OCR[TEN_OCR].rec]: 'rec' };
  const t1 = performance.now();
  bo = await BoPhanLoaiWeb.tao(ort, {
    taiFile: async (d) => { if (!tenFile[d]) throw new Error(`không có ${d}`); return lay(tenFile[d]); },
    taiNhung: async () => lay('nhung'),
    cauHinh, anh: TEN_ANH, ocr: TEN_OCR, ocrTuyChon: { canhNho: 544 },
    tuyChonPhien: { executionProviders: ['wasm'], graphOptimizationLevel: 'all', enableCpuMemArena: false },
  });
  ort.env.wasm.wasmBinary = undefined;   // phiên đã tạo xong: thả bản sao 14,8 MB
  return { napMs: Math.round(performance.now() - t1), taiMs: Math.round(taiMs) };
}

function docAnh(bm) {
  const c = new OffscreenCanvas(bm.width, bm.height);
  const g = c.getContext('2d', { willReadFrequently: true });
  g.drawImage(bm, 0, 0);
  return g.getImageData(0, 0, c.width, c.height);
}

async function jpeg(maMau, chatLuong) {
  if (!giu || giu.maMau !== maMau) return null;
  const { anh } = giu;
  const c = new OffscreenCanvas(anh.width, anh.height);
  c.getContext('2d').drawImage(anh, 0, 0);
  return c.convertToBlob({ type: 'image/jpeg', quality: Math.min(0.95, Math.max(0.3, Number(chatLuong) || 0.7)) });
}

self.onmessage = async (e) => {
  const m = e.data || {};
  if (m.loai === 'nap') {
    try {
      const r = await nap(m);
      self.postMessage({ loai: 'da-nap', ...r });
    } catch (err) {
      const lyDo = err instanceof LoiThieu ? 'thieu-thu-vien' : err instanceof LoiMang ? 'mang' : 'loi';
      self.postMessage({ loai: 'loi-nap', lyDo, thongDiep: String(err?.message || err).slice(0, 300) });
    }
  } else if (m.loai === 'phan-loai') {
    boAnh();
    giu = { maMau: m.maMau, anh: m.anh };
    try {
      if (!bo) throw new Error('chưa nạp mô hình');
      const kq = await bo.phanLoai(docAnh(m.anh), { ocr: 'khi-choi' });
      self.postMessage({ loai: 'kq', maMau: m.maMau, kq: ketQuaGui(kq, cauHinh) });
    } catch (err) {
      boAnh();
      self.postMessage({ loai: 'loi', maMau: m.maMau, thongDiep: String(err?.message || err).slice(0, 300) });
    }
  } else if (m.loai === 'jpeg') {
    let blob = null;
    try { blob = await jpeg(m.maMau, m.chatLuong); } catch { blob = null; }
    self.postMessage({ loai: 'jpeg', maMau: m.maMau, blob });
  } else if (m.loai === 'bo-anh') {
    boAnh();
  }
};
