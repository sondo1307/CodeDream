// OCR PP-OCR (det DBNet + rec CTC) trên onnxruntime-web, bản JS rút gọn của RapidOCR 3.x (cách sidecar Python gọi: không cls,
// ảnh BGR). Rút gọn có chủ ý: hộp chữ coi là hình chữ nhật nằm ngang (bao của vùng liên thông) thay cho minAreaRect + pyclipper —
// màn hình máy tính gần như chỉ có chữ ngang. `ort` (onnxruntime-web) được truyền vào, module không tự nạp thư viện.
import { doiCoCv, rgbTuRgba } from './tien-xu-ly.mjs';

// ------------------------------------------------------------------ đọc metadata của file .onnx (bảng chữ của mô hình rec)
function docVarint(b, o) {
  let v = 0, nhan = 1, x;
  do { x = b[o++]; v += (x & 0x7f) * nhan; nhan *= 128; } while (x & 0x80);
  return [v, o];
}

/** {khoá: giá trị} từ ModelProto.metadata_props (trường 14) — chỉ duyệt trường cấp đầu, bỏ qua graph. */
export function docMetadataOnnx(buf) {
  const b = buf instanceof Uint8Array ? buf : new Uint8Array(buf);
  const ra = {};
  const td = new TextDecoder();
  for (let o = 0; o < b.length;) {
    let khoa;
    [khoa, o] = docVarint(b, o);
    const truong = Math.floor(khoa / 8), kieu = khoa & 7;
    if (kieu === 0) { [, o] = docVarint(b, o); continue; }
    if (kieu === 1) { o += 8; continue; }
    if (kieu === 5) { o += 4; continue; }
    if (kieu !== 2) break;
    let dai;
    [dai, o] = docVarint(b, o);
    if (truong === 14) {
      let k = '', v = '';
      for (let p = o; p < o + dai;) {
        let kk, d;
        [kk, p] = docVarint(b, p);
        [d, p] = docVarint(b, p);
        const s = td.decode(b.subarray(p, p + d));
        if (kk >> 3 === 1) k = s; else if (kk >> 3 === 2) v = s;
        p += d;
      }
      ra[k] = v;
    }
    o += dai;
  }
  return ra;
}

// ------------------------------------------------------------------ det
/** Cỡ đầu vào det: kiểu RapidOCR (limit_type 'min', cạnh nhỏ ≥ canhNho, làm tròn bội 32), chặn cạnh lớn ≤ canhLonToiDa. */
const lamTronChan = (x) => { const f = Math.floor(x); const d = x - f; return d > 0.5 || (d === 0.5 && f % 2) ? f + 1 : f; }; // round() của Python
export function coDet(w, h, { canhNho = 736, canhLonToiDa = 2000 } = {}) {
  let ty = Math.min(w, h) < canhNho ? canhNho / Math.min(w, h) : 1;
  if (Math.max(w, h) * ty > canhLonToiDa) ty = canhLonToiDa / Math.max(w, h);
  const rw = Math.max(32, lamTronChan(Math.trunc(w * ty) / 32) * 32);
  const rh = Math.max(32, lamTronChan(Math.trunc(h * ty) / 32) * 32);
  return [rw, rh];
}

/** Hộp chữ từ bản đồ xác suất det (H×W): nhị phân > nguong, giãn 2×2, vùng liên thông 8 hướng → hình chữ nhật đã nở (unclip). */
export function hopTuBanDo(pred, W, H, srcW, srcH, { nguong = 0.3, nguongHop = 0.5, tiLeNo = 1.6, toiDa = 1000 } = {}) {
  const bit = new Uint8Array(W * H);
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      // giãn 2×2 (cv2.dilate, nhân [[1,1],[1,1]], neo (1,1)): điểm bật nếu nó hoặc trái / trên / chéo trên-trái bật
      const i = y * W + x;
      if (pred[i] > nguong || (x > 0 && pred[i - 1] > nguong) || (y > 0 && pred[i - W] > nguong) || (x > 0 && y > 0 && pred[i - W - 1] > nguong)) bit[i] = 1;
    }
  }
  const nhanVung = new Int32Array(W * H);
  const hop = [];
  const ngan = new Int32Array(W * H);
  let soVung = 0;
  for (let i0 = 0; i0 < W * H && hop.length < toiDa; i0++) {
    if (!bit[i0] || nhanVung[i0]) continue;
    soVung++;
    let dinh = 0;
    ngan[dinh++] = i0;
    nhanVung[i0] = soVung;
    let x0 = W, y0 = H, x1 = -1, y1 = -1;
    while (dinh) {
      const i = ngan[--dinh];
      const x = i % W, y = (i / W) | 0;
      if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y;
      for (let dy = -1; dy <= 1; dy++) {
        const yy = y + dy;
        if (yy < 0 || yy >= H) continue;
        for (let dx = -1; dx <= 1; dx++) {
          const xx = x + dx;
          if (xx < 0 || xx >= W) continue;
          const j = yy * W + xx;
          if (bit[j] && !nhanVung[j]) { nhanVung[j] = soVung; ngan[dinh++] = j; }
        }
      }
    }
    const w = x1 - x0, h = y1 - y0; // minAreaRect trên toạ độ điểm ảnh: cạnh = max − min
    if (Math.min(w, h) < 3) continue;
    let tong = 0;
    for (let y = y0; y <= y1; y++) for (let x = x0; x <= x1; x++) tong += pred[y * W + x];
    const diem = tong / ((x1 - x0 + 1) * (y1 - y0 + 1));
    if (diem < nguongHop) continue;
    const d = (w * h * tiLeNo) / (2 * (w + h));
    const nx0 = x0 - d, ny0 = y0 - d, nx1 = x1 + d, ny1 = y1 + d;
    if (Math.min(nx1 - nx0, ny1 - ny0) < 5) continue;
    const kx = srcW / W, ky = srcH / H;
    const bx0 = Math.min(Math.max(Math.round(nx0 * kx), 0), srcW - 1), bx1 = Math.min(Math.max(Math.round(nx1 * kx), 0), srcW - 1);
    const by0 = Math.min(Math.max(Math.round(ny0 * ky), 0), srcH - 1), by1 = Math.min(Math.max(Math.round(ny1 * ky), 0), srcH - 1);
    if (bx1 - bx0 <= 3 || by1 - by0 <= 3) continue;
    hop.push({ x: bx0, y: by0, w: bx1 - bx0, h: by1 - by0, diem });
  }
  // thứ tự đọc: trên → dưới, trái → phải (như sorted_boxes của RapidOCR)
  hop.sort((a, b) => a.y - b.y || a.x - b.x);
  for (let i = 0; i < hop.length - 1; i++) {
    for (let j = i; j >= 0 && Math.abs(hop[j + 1].y - hop[j].y) < 10 && hop[j + 1].x < hop[j].x; j--) [hop[j], hop[j + 1]] = [hop[j + 1], hop[j]];
  }
  return hop;
}

// ------------------------------------------------------------------ rec
/** Giải CTC tham lam: bỏ blank (0) và ký tự lặp liền nhau. Trả [chuỗi, điểm trung bình]. */
export function giaiCtc(xs, T, C, o, bangChu) {
  let s = '', tong = 0, dem = 0, truoc = -1;
  for (let t = 0; t < T; t++) {
    const p = o + t * C;
    let m = 0, mv = xs[p];
    for (let c = 1; c < C; c++) if (xs[p + c] > mv) { mv = xs[p + c]; m = c; }
    if (m !== 0 && m !== truoc) { s += bangChu[m] ?? ''; tong += mv; dem++; }
    truoc = m;
  }
  return [s, dem ? tong / dem : 0];
}

export class BoOcr {
  /**
   * ort: module onnxruntime-web. det / rec: ArrayBuffer của file .onnx. bangChu: mảng ký tự (không gồm blank / khoảng trắng); bỏ trống
   * thì đọc metadata `character` của mô hình rec.
   */
  static async tao(ort, det, rec, { tuyChonPhien = {}, bangChu = null, canhNho = 736, canhLonToiDa = 2000, loNhan = 6, nguongChu = 0.5, hopToiDa = 400 } = {}) {
    const o = new BoOcr();
    o.ort = ort;
    let ds = bangChu;
    if (!ds) {
      const meta = docMetadataOnnx(rec);
      if (!meta.character) throw new Error('Mô hình rec không có bảng chữ (metadata character)');
      ds = meta.character.split(/\r?\n/);
      if (ds.at(-1) === '') ds.pop();
    }
    o.bangChu = ['blank', ...ds, ' '];
    o.det = await ort.InferenceSession.create(det, tuyChonPhien);
    o.rec = await ort.InferenceSession.create(rec, tuyChonPhien);
    Object.assign(o, { canhNho, canhLonToiDa, loNhan, nguongChu, hopToiDa });
    return o;
  }

  /** anh: RGB/RGBA (đã thu về rộng ≤ 960). Trả {dong: [chuỗi], soHop, detMs, recMs}. */
  async doc(anhVao) {
    const anh = rgbTuRgba(anhVao);
    const t0 = performance.now();
    const [dw, dh] = coDet(anh.width, anh.height, { canhNho: this.canhNho, canhLonToiDa: this.canhLonToiDa });
    const r = doiCoCv(anh, dw, dh);
    const n = dw * dh;
    const x = new Float32Array(3 * n);
    for (let i = 0; i < n; i++) {
      for (let c = 0; c < 3; c++) x[c * n + i] = (r.data[i * 3 + (2 - c)] / 255 - 0.5) / 0.5; // BGR
    }
    const vao = new this.ort.Tensor('float32', x, [1, 3, dh, dw]);
    const out = await this.det.run({ [this.det.inputNames[0]]: vao });
    const pred = out[this.det.outputNames[0]];
    const [H, W] = pred.dims.slice(-2);
    let hop = hopTuBanDo(pred.data, W, H, anh.width, anh.height);
    vao.dispose?.(); pred.dispose?.();
    if (hop.length > this.hopToiDa) hop = [...hop].sort((a, b) => b.diem - a.diem).slice(0, this.hopToiDa).sort((a, b) => a.y - b.y || a.x - b.x);
    const t1 = performance.now();
    const dong = await this.nhanChu(anh, hop);
    const t2 = performance.now();
    return { dong, soHop: hop.length, detMs: t1 - t0, recMs: t2 - t1, coDet: [dw, dh] };
  }

  async nhanChu(anh, hop) {
    const H = 48;
    const tiLe = hop.map((b) => b.w / b.h);
    const thuTu = tiLe.map((_, i) => i).sort((a, b) => tiLe[a] - tiLe[b]);
    const kq = new Array(hop.length).fill(null);
    for (let s = 0; s < thuTu.length; s += this.loNhan) {
      const lo = thuTu.slice(s, s + this.loNhan);
      let maxTiLe = 320 / 48;
      for (const i of lo) maxTiLe = Math.max(maxTiLe, tiLe[i]);
      const W = Math.trunc(H * maxTiLe);
      const x = new Float32Array(lo.length * 3 * H * W); // đệm 0
      lo.forEach((i, k) => {
        const b = hop[i];
        const rw = Math.min(W, Math.ceil(H * tiLe[i]));
        const r = doiCoCv(anh, rw, H, [b.x, b.y, b.w, b.h]);
        const goc = k * 3 * H * W;
        for (let y = 0; y < H; y++) {
          for (let xx = 0; xx < rw; xx++) {
            const p = (y * rw + xx) * 3;
            for (let c = 0; c < 3; c++) x[goc + c * H * W + y * W + xx] = (r.data[p + (2 - c)] / 255 - 0.5) / 0.5;
          }
        }
      });
      const vao = new this.ort.Tensor('float32', x, [lo.length, 3, H, W]);
      const out = await this.rec.run({ [this.rec.inputNames[0]]: vao });
      const y = out[this.rec.outputNames[0]];
      const [, T, C] = y.dims;
      lo.forEach((i, k) => { kq[i] = giaiCtc(y.data, T, C, k * T * C, this.bangChu); });
      vao.dispose?.(); y.dispose?.();
    }
    return kq.filter(([s, d]) => s && d >= this.nguongChu).map(([s]) => s);
  }

  async giaiPhong() {
    await this.det?.release?.();
    await this.rec?.release?.();
  }
}
