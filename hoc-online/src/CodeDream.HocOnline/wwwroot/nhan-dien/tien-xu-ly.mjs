// Tiền xử lý ảnh cho mô hình ảnh và OCR, viết bằng JS thuần (không canvas) để kết quả giống nhau trên mọi trình duyệt và giống
// sidecar Python (Pillow / OpenCV). Ảnh vào: {data: Uint8ClampedArray|Uint8Array RGBA (ImageData) hoặc RGB, width, height, kenh: 4|3}.

/** Ảnh RGB 3 kênh liền (Uint8Array) từ ImageData RGBA. */
export function rgbTuRgba(anh) {
  if ((anh.kenh || 4) === 3) return { data: anh.data, width: anh.width, height: anh.height, kenh: 3 };
  const { width: w, height: h, data } = anh;
  const ra = new Uint8Array(w * h * 3);
  for (let i = 0, j = 0; i < w * h; i++, j += 4) {
    ra[i * 3] = data[j];
    ra[i * 3 + 1] = data[j + 1];
    ra[i * 3 + 2] = data[j + 2];
  }
  return { data: ra, width: w, height: h, kenh: 3 };
}

// ------------------------------------------------------------------ thu nhỏ kiểu Pillow (có khử răng cưa, hai lượt, trung gian 8 bit)
const LOC = {
  bicubic: { ho: 2, f: (x) => { const a = -0.5; x = Math.abs(x); if (x < 1) return ((a + 2) * x - (a + 3)) * x * x + 1; if (x < 2) return (((x - 5) * x + 8) * x - 4) * a; return 0; } },
  bilinear: { ho: 1, f: (x) => { x = Math.abs(x); return x < 1 ? 1 - x : 0; } },
};

function heSo(vao, ra, loc) {
  const ty = vao / ra;
  const tyLoc = Math.max(ty, 1);
  const ho = loc.ho * tyLoc;
  const ksize = Math.ceil(ho) * 2 + 1;
  const bd = new Int32Array(ra * 2);
  const k = new Float64Array(ra * ksize);
  for (let x = 0; x < ra; x++) {
    const tam = (x + 0.5) * ty;
    let xmin = Math.max(Math.trunc(tam - ho + 0.5), 0);
    const xmax = Math.min(Math.trunc(tam + ho + 0.5), vao) - xmin;
    let tong = 0;
    for (let i = 0; i < xmax; i++) {
      const w = loc.f((i + xmin - tam + 0.5) / tyLoc);
      k[x * ksize + i] = w;
      tong += w;
    }
    if (tong) for (let i = 0; i < xmax; i++) k[x * ksize + i] /= tong;
    bd[x * 2] = xmin;
    bd[x * 2 + 1] = xmax;
  }
  return { bd, k, ksize };
}

const kep = (v) => (v <= 0 ? 0 : v >= 255 ? 255 : Math.round(v));

/** Đổi cỡ ảnh RGB như PIL.Image.resize(…, BICUBIC|BILINEAR) (lượt ngang rồi dọc, mỗi lượt làm tròn về 8 bit). */
export function doiCoPillow(anh, rw, rh, kieu = 'bicubic') {
  const { data: src, width: w, height: h } = anh;
  const loc = LOC[kieu];
  let tam = src;
  let tw = w;
  if (rw !== w) {
    const { bd, k, ksize } = heSo(w, rw, loc);
    tam = new Uint8Array(rw * h * 3);
    for (let y = 0; y < h; y++) {
      const hang = y * w * 3;
      for (let x = 0; x < rw; x++) {
        const x0 = bd[x * 2], n = bd[x * 2 + 1], o = x * ksize;
        let r = 0, g = 0, b = 0;
        for (let i = 0; i < n; i++) {
          const p = hang + (x0 + i) * 3, c = k[o + i];
          r += src[p] * c; g += src[p + 1] * c; b += src[p + 2] * c;
        }
        const q = (y * rw + x) * 3;
        tam[q] = kep(r); tam[q + 1] = kep(g); tam[q + 2] = kep(b);
      }
    }
    tw = rw;
  }
  if (rh === h) return { data: tam, width: tw, height: h, kenh: 3 };
  const { bd, k, ksize } = heSo(h, rh, loc);
  const ra = new Uint8Array(tw * rh * 3);
  for (let y = 0; y < rh; y++) {
    const y0 = bd[y * 2], n = bd[y * 2 + 1], o = y * ksize;
    for (let x = 0; x < tw; x++) {
      let r = 0, g = 0, b = 0;
      for (let i = 0; i < n; i++) {
        const p = ((y0 + i) * tw + x) * 3, c = k[o + i];
        r += tam[p] * c; g += tam[p + 1] * c; b += tam[p + 2] * c;
      }
      const q = (y * tw + x) * 3;
      ra[q] = kep(r); ra[q + 1] = kep(g); ra[q + 2] = kep(b);
    }
  }
  return { data: ra, width: tw, height: rh, kenh: 3 };
}

/** Đổi cỡ như cv2.resize(INTER_LINEAR) (không khử răng cưa) — dùng cho OCR như RapidOCR. Vùng cắt [x0,y0,cw,ch] tuỳ chọn. */
export function doiCoCv(anh, rw, rh, vung = null) {
  const { data: src, width: w } = anh;
  const [vx, vy, vw, vh] = vung || [0, 0, anh.width, anh.height];
  const sx = vw / rw, sy = vh / rh;
  const ra = new Uint8Array(rw * rh * 3);
  for (let y = 0; y < rh; y++) {
    let fy = (y + 0.5) * sy - 0.5;
    if (fy < 0) fy = 0;
    let y0 = Math.floor(fy);
    if (y0 > vh - 1) y0 = vh - 1;
    const y1 = Math.min(y0 + 1, vh - 1);
    const dy = Math.min(fy - y0, 1);
    for (let x = 0; x < rw; x++) {
      let fx = (x + 0.5) * sx - 0.5;
      if (fx < 0) fx = 0;
      let x0 = Math.floor(fx);
      if (x0 > vw - 1) x0 = vw - 1;
      const x1 = Math.min(x0 + 1, vw - 1);
      const dx = Math.min(fx - x0, 1);
      const p00 = ((vy + y0) * w + vx + x0) * 3, p01 = ((vy + y0) * w + vx + x1) * 3;
      const p10 = ((vy + y1) * w + vx + x0) * 3, p11 = ((vy + y1) * w + vx + x1) * 3;
      const q = (y * rw + x) * 3;
      for (let c = 0; c < 3; c++) {
        const v = (src[p00 + c] * (1 - dx) + src[p01 + c] * dx) * (1 - dy) + (src[p10 + c] * (1 - dx) + src[p11 + c] * dx) * dy;
        ra[q + c] = v + 0.5 | 0;
      }
    }
  }
  return { data: ra, width: rw, height: rh, kenh: 3 };
}

/** Thu ảnh về rộng tối đa `rong` (giữ tỉ lệ, Pillow bicubic như sidecar). */
export function thuVeRong(anh, rong) {
  if (anh.width <= rong) return anh;
  return doiCoPillow(anh, rong, Math.max(1, Math.round((anh.height * rong) / anh.width)), 'bicubic');
}

/**
 * Tensor NCHW Float32 cho mô hình ảnh: "ép vuông" (squash, không cắt giữa) về kích thước `co`, chia 255, (x − mean) / std.
 * mean/std = null → chỉ chia 255 (MobileCLIP).
 */
export function tensorAnh(anh, co, { kieu = 'bicubic', mean = null, std = null, bgr = false } = {}) {
  const r = doiCoPillow(rgbTuRgba(anh), co, co, kieu);
  const n = co * co;
  const ra = new Float32Array(3 * n);
  for (let i = 0; i < n; i++) {
    for (let c = 0; c < 3; c++) {
      const cv = bgr ? 2 - c : c;
      let v = r.data[i * 3 + cv] / 255;
      if (mean) v = (v - mean[c]) / std[c];
      ra[c * n + i] = v;
    }
  }
  return ra;
}
