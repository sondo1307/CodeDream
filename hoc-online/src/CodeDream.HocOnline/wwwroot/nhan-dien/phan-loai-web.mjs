// Bộ phân loại màn hình chạy hoàn toàn trên trình duyệt học sinh: mô hình ảnh zero-shot (vector câu mô tả tính sẵn) + OCR PP-OCR
// + luật L0–L4 (quyet-dinh.mjs). Ảnh không rời máy. `ort` (onnxruntime-web) được truyền vào để dùng được cả trong Worker.
// Trang học sinh dùng qua worker-man-hinh.mjs (mục 41.4); danh-gia/chay.mjs dùng trực tiếp (cùng mã). Các mô hình ứng viên khác ngoài
// MobileCLIP-S0 fp16 + PP-OCRv4 chỉ để đánh giá (file ở nhan-dien-web/mo-hinh-thu/, không gửi học sinh).
import { BoOcr } from './ocr.mjs';
import { quyetDinh, quyetDinhChiOcr, xacSuatZeroShot } from './quyet-dinh.mjs';
import { rgbTuRgba, tensorAnh, thuVeRong } from './tien-xu-ly.mjs';

const CLIP_MEAN = [0.48145466, 0.4578275, 0.40821073];
const CLIP_STD = [0.26862954, 0.26130258, 0.27577711];

// Mô hình ảnh ứng viên. file: đường dẫn dưới thư mục mô hình; nhung: tên vector câu mô tả (mobileclip-s0: wwwroot/nhan-dien/nhung-mobileclip-s0.json;
// còn lại nhan-dien-web/nhung/<nhung>.json).
export const MO_HINH_ANH = {
  'mobileclip-s0-q8': { file: 'mobileclip-s0/vision_model_quantized.onnx', co: 256, kieu: 'bilinear', mean: null, std: null, nhung: 'mobileclip-s0' },
  'mobileclip-s0-fp32': { file: 'mobileclip-s0/vision_model.onnx', co: 256, kieu: 'bilinear', mean: null, std: null, nhung: 'mobileclip-s0' },
  'mobileclip-s0-q4': { file: 'mobileclip-s0/vision_model_q4.onnx', co: 256, kieu: 'bilinear', mean: null, std: null, nhung: 'mobileclip-s0' },
  'mobileclip-s0-fp16': { file: 'mobileclip-s0/vision_model_fp16.onnx', co: 256, kieu: 'bilinear', mean: null, std: null, nhung: 'mobileclip-s0', fp16: true },
  'mobileclip-s1-q8': { file: 'mobileclip-s1/vision_model_quantized.onnx', co: 256, kieu: 'bilinear', mean: null, std: null, nhung: 'mobileclip-s1' },
  'mobileclip-s1-fp32': { file: 'mobileclip-s1/vision_model.onnx', co: 256, kieu: 'bilinear', mean: null, std: null, nhung: 'mobileclip-s1' },
  'b32-q8': { file: 'clip-b32/vision_model_quantized.onnx', co: 224, kieu: 'bicubic', mean: CLIP_MEAN, std: CLIP_STD, nhung: 'clip-b32' },
  'b32-q4': { file: 'clip-b32/vision_model_q4.onnx', co: 224, kieu: 'bicubic', mean: CLIP_MEAN, std: CLIP_STD, nhung: 'clip-b32' },
  'b32-fp16': { file: 'clip-b32/vision_model_fp16.onnx', co: 224, kieu: 'bicubic', mean: CLIP_MEAN, std: CLIP_STD, nhung: 'clip-b32', fp16: true },
  'tinyclip-8m-q8': { file: 'tinyclip-8m/model_quantized.onnx', co: 224, kieu: 'bicubic', mean: CLIP_MEAN, std: CLIP_STD, nhung: 'tinyclip-8m', ghep: true },
  'tinyclip-8m-fp32': { file: 'tinyclip-8m/model.onnx', co: 224, kieu: 'bicubic', mean: CLIP_MEAN, std: CLIP_STD, nhung: 'tinyclip-8m', ghep: true },
};

export const MO_HINH_OCR = {
  v4: { det: 'ocr/ch_PP-OCRv4_det_infer.onnx', rec: 'ocr/ch_PP-OCRv4_rec_infer.onnx' },
  'en-v3': { det: 'ocr/en_PP-OCRv3_det_infer.onnx', rec: 'ocr/en_PP-OCRv3_rec_infer.onnx' },
  'v4det-en-v3rec': { det: 'ocr/ch_PP-OCRv4_det_infer.onnx', rec: 'ocr/en_PP-OCRv3_rec_infer.onnx' },
};

class BoAnh {
  static async tao(ort, spec, buf, nhung, nhan, tuyChonPhien) {
    const b = new BoAnh();
    Object.assign(b, { ort, spec, nhan });
    b.phien = await ort.InferenceSession.create(buf, tuyChonPhien);
    b.T = {};
    for (const k of nhan) {
      if (!nhung.nhan[k]) throw new Error(`Thiếu vector câu mô tả của nhãn ${k}`);
      b.T[k] = Float32Array.from(nhung.nhan[k]);
    }
    return b;
  }

  async xacSuat(anh, nhietDo) {
    const { spec, ort } = this;
    const x = tensorAnh(anh, spec.co, spec);
    const feeds = { pixel_values: new ort.Tensor('float32', x, [1, 3, spec.co, spec.co]) };
    if (spec.ghep) { // mô hình CLIP đủ (chữ + ảnh): cho một câu giả ngắn, chỉ lấy image_embeds
      feeds.input_ids = new ort.Tensor('int64', BigInt64Array.from([49406n, 49407n]), [1, 2]);
      if (this.phien.inputNames.includes('attention_mask')) feeds.attention_mask = new ort.Tensor('int64', BigInt64Array.from([1n, 1n]), [1, 2]);
    }
    const ten = this.phien.inputNames;
    for (const k of Object.keys(feeds)) if (!ten.includes(k)) delete feeds[k];
    if (!feeds.pixel_values) feeds[ten[0]] = new ort.Tensor('float32', x, [1, 3, spec.co, spec.co]);
    const out = await this.phien.run(feeds);
    const e = (out.image_embeds || out[this.phien.outputNames[0]]).data;
    const xs = xacSuatZeroShot(e, this.T, this.nhan, nhietDo);
    for (const t of Object.values(out)) t.dispose?.();
    return xs;
  }
}

export class BoPhanLoaiWeb {
  /**
   * ort: onnxruntime-web. taiFile(duong) → ArrayBuffer (đường dẫn dưới thư mục mô hình), taiNhung(ten) → JSON vector câu mô tả.
   * cauHinh: nhan-dien/cau-hinh.json. anh: khoá MO_HINH_ANH hoặc null (bậc chỉ OCR). ocr: khoá MO_HINH_OCR hoặc null.
   * ocrTuyChon: {canhNho, canhLonToiDa, hopToiDa} cho det. rongOcr: rộng ảnh OCR (mặc định cauHinh.anh.rongOcr = 960).
   */
  static async tao(ort, { taiFile, taiNhung, cauHinh, anh = 'mobileclip-s0-fp16', ocr = 'v4', ocrTuyChon = { canhNho: 544 }, rongOcr = null, tuyChonPhien = {} }) {
    const b = new BoPhanLoaiWeb();
    b.cauHinh = cauHinh;
    b.rongOcr = rongOcr || cauHinh.anh.rongOcr;
    const t0 = performance.now();
    // Tải song song, nhưng tạo phiên lần lượt: EP WebGPU không cho tạo hai phiên cùng lúc.
    const specAnh = anh ? MO_HINH_ANH[anh] : null;
    if (anh && !specAnh) throw new Error(`Không biết mô hình ảnh ${anh}`);
    const mOcr = ocr ? MO_HINH_OCR[ocr] : null;
    const [bufAnh, nhung, det, rec] = await Promise.all([
      specAnh && taiFile(specAnh.file), specAnh && taiNhung(specAnh.nhung), mOcr && taiFile(mOcr.det), mOcr && taiFile(mOcr.rec)]);
    if (specAnh) b.boAnh = await BoAnh.tao(ort, specAnh, bufAnh, nhung, cauHinh.nhan, tuyChonPhien);
    if (mOcr) b.boOcr = await BoOcr.tao(ort, det, rec, { tuyChonPhien, ...ocrTuyChon });
    b.napMs = performance.now() - t0;
    return b;
  }

  /**
   * anh: ImageData (RGBA) hoặc {data RGB, width, height, kenh: 3}. Trả kết quả cùng dạng sidecar (mục 25.4) + doTre.
   * ocr: true = luôn OCR; 'khi-choi' = chỉ OCR khi nhãn cao nhất của mô hình ảnh là nhãn chơi. Hai cách cho CÙNG tập cảnh báo:
   * theo luật L0–L4, ảnh chỉ có thể thành cảnh báo chơi (doTinCay ≥ 0,6) khi nhãn cao nhất của mô hình ảnh ∈ choi (L2 cho 0,9 chỉ khi
   * top ∈ choi; còn lại ≤ max(xs[k], 0,5) < 0,6 vì xs[k] < xs[top]; L0/L1/L3 cho nhãn học). Chỉ nhãn học hiển thị (code / hoc-code /
   * tai-lieu) kém chính xác hơn một chút. 'khi-choi' bỏ OCR ở phần lớn ảnh của một lớp đang học ⇒ nhẹ hơn nhiều.
   */
  async phanLoai(anhVao, { ocr = true } = {}) {
    const t0 = performance.now();
    const anh = thuVeRong(rgbTuRgba(anhVao), this.cauHinh.anh.rongToiDa);
    const t1 = performance.now();
    const xs = this.boAnh ? await this.boAnh.xacSuat(anh, this.cauHinh.anh.nhietDo) : null;
    const t2 = performance.now();
    if (ocr === 'khi-choi' && xs) {
      let top = null;
      for (const k of this.cauHinh.nhan) if (top === null || xs[k] > xs[top]) top = k;
      ocr = this.cauHinh.choi.includes(top);
    }
    let chu = null, ocrKq = null;
    if (ocr && this.boOcr) {
      ocrKq = await this.boOcr.doc(thuVeRong(anh, this.rongOcr));
      chu = ocrKq.dong;
    }
    const t3 = performance.now();
    const kq = xs ? quyetDinh(xs, chu, this.cauHinh) : quyetDinhChiOcr(chu, this.cauHinh);
    kq.xacSuat = xs;
    kq.doTre = { anhMs: Math.round(t2 - t1), ocrMs: Math.round(t3 - t2), detMs: ocrKq ? Math.round(ocrKq.detMs) : 0, recMs: ocrKq ? Math.round(ocrKq.recMs) : 0,
      soHop: ocrKq?.soHop ?? 0, coOcr: ocrKq ? 1 : 0, chuanBiMs: Math.round(t1 - t0), tongMs: Math.round(t3 - t0) };
    kq.kichThuoc = [anh.width, anh.height];
    kq._dong = chu; // chỉ để đánh giá; bản thật KHÔNG gửi chữ đọc được đi đâu
    return kq;
  }
}

// ------------------------------------------------------------------ kết quả gửi máy chủ (mục 43.1)
/** Tên bộ mô hình học sinh đang chạy (trường `moHinh`, ≤ 64 ký tự). */
export const TEN_BO_MO_HINH = 'mobileclip-s0-fp16+ppocrv4-det544';

/** Mọi từ hợp lệ của `tuKhoa` (tuKhoa + giaoDien của cau-hinh.json): máy chủ từ chối từ lạ. */
export function tuHopLe(cauHinh) {
  const ds = new Set();
  for (const bang of [cauHinh.tuKhoa, cauHinh.giaoDien]) for (const v of Object.values(bang || {})) for (const t of v) ds.add(t);
  return ds;
}

/**
 * Rút kết quả phanLoai() về đúng các trường được gửi đi: nhãn + số, KHÔNG có chữ OCR (bỏ `_dong`, `ocr.soDong`…).
 * xacSuat làm tròn 3 chữ số; tuKhoa ≤ 5 và chỉ từ trong danh sách cau-hinh.json.
 */
export function ketQuaGui(kq, cauHinh) {
  const hopLe = tuHopLe(cauHinh);
  const xacSuat = {};
  for (const k of cauHinh.nhan) xacSuat[k] = Math.round(Number(kq.xacSuat?.[k] || 0) * 1000) / 1000;
  const tuKhoa = [...new Set(kq.ocr?.tuKhoa || [])].filter((t) => hopLe.has(t)).slice(0, 5);
  const d = kq.doTre || {};
  const so = (x) => Math.max(0, Math.round(Number(x) || 0));
  return {
    nhan: kq.nhan,
    doTinCay: Math.min(1, Math.max(0, Math.round(Number(kq.doTinCay) * 1000) / 1000)),
    luat: kq.luat,
    xacSuat,
    tuKhoa,
    coOcr: !!d.coOcr,
    doTre: { anhMs: so(d.anhMs), ocrMs: so(d.ocrMs), tongMs: so(d.tongMs) },
  };
}
