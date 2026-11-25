// Script tải DUY NHẤT cho giám sát AI chạy trên trình duyệt học sinh (thiet-ke.md mục 42): ghim phiên bản + kiểm sha256 / integrity.
//   node hoc-online/nhan-dien-web/tai-mo-hinh.mjs [--wwwroot <thư mục>] [--thu] [--webgpu] [--chi <tên,tên>]
// Mặc định tải vào <wwwroot>/lib/ (gitignore; máy chủ cho giữ đệm 1 năm "immutable" vì tên thư mục có số phiên bản):
//   onnxruntime-web-1.31.1/        ort.wasm.min.mjs, ort-wasm-simd-threaded.{mjs,wasm}                (npm, kiểm integrity gói)
//   mo-hinh-man-hinh-1/            mobileclip-s0/vision_model_fp16.onnx, ocr/ch_PP-OCRv4_{det,rec}_infer.onnx   (huggingface, sha256)
//   mediapipe-tasks-vision-1.2.2/  vision_bundle.mjs, wasm/vision_wasm_internal.{js,wasm} (npm) + face_landmarker.task,
//                                  efficientdet_lite0.tflite, blaze_face_short_range.tflite (storage.googleapis.com/mediapipe-models, sha256)
// Sau khi tải: ghi bản nén sẵn X.br (brotli q11) và X.gz (gzip -9) cho mọi .wasm / .mjs / .js trong ba thư mục trên (máy chủ trả bản nén
// theo Accept-Encoding, không nén lúc chạy). Mỗi thư mục có kiem-tra.json (sha256) và .gitignore riêng (`*`).
// Vector câu mô tả (wwwroot/nhan-dien/nhung-mobileclip-s0.json) có trong git; script chỉ kiểm `bam` khớp cau-hinh.json và cảnh báo.
// --thu    : thêm mọi mô hình ứng viên của spike vào nhan-dien-web/mo-hinh-thu/ (gitignore), kể cả mô hình chữ (chỉ dùng lúc tính
//            vector câu mô tả bằng Python, KHÔNG gửi cho học sinh). Chỉ để đánh giá.
// --webgpu : thêm file wasm cho đường WebGPU (tuỳ chọn, ~29 MB; chỉ để đánh giá, trang học sinh không dùng WebGPU).
// Chạy lại bao nhiêu lần cũng được: file đã đúng sha256 thì bỏ qua. Lỗi mạng / sai sha256 → thoát mã 2.
// Nguồn chỉ gồm registry.npmjs.org, huggingface.co (ghim revision) và storage.googleapis.com/mediapipe-models.
import crypto from 'node:crypto';
import fs from 'node:fs';
import path from 'node:path';
import zlib from 'node:zlib';
import { fileURLToPath } from 'node:url';

const DIR = path.dirname(fileURLToPath(import.meta.url));
const thamSo = (ten, macDinh) => (process.argv.includes(ten) ? process.argv[process.argv.indexOf(ten) + 1] : macDinh);
const WWWROOT = path.resolve(thamSo('--wwwroot', path.join(DIR, '../src/CodeDream.HocOnline/wwwroot')));
const THU = path.join(DIR, 'mo-hinh-thu');
const coThu = process.argv.includes('--thu');
const coWebgpu = process.argv.includes('--webgpu');
const chi = thamSo('--chi', null)?.split(',');
const ND = path.join(WWWROOT, 'nhan-dien');

// ------------------------------------------------------------------ onnxruntime-web (npm)
export const ORT = {
  ten: 'onnxruntime-web-1.31.1', // phát hành 2026-10-26
  tgz: 'https://registry.npmjs.org/onnxruntime-web/-/onnxruntime-web-1.31.1.tgz',
  integrity: 'sha512-5GeH+bWQ+HxM10z7erGlsWqryrwMbSvm/1tkIsKTT48g0fI19VXVVC435t4t7VsPdSQeS7NmuZPXrQ73k82URw==',
  file: [ // [file trong gói, có cần --webgpu]
    ['package/dist/ort.wasm.min.mjs', false], // chỉ CPU (wasm), 54 KB
    ['package/dist/ort-wasm-simd-threaded.mjs', false],
    ['package/dist/ort-wasm-simd-threaded.wasm', false], // 14,8 MB (gzip ≈ 3,6 MB)
    ['package/dist/ort.webgpu.min.mjs', true],
    ['package/dist/ort-wasm-simd-threaded.asyncify.mjs', true],
    ['package/dist/ort-wasm-simd-threaded.asyncify.wasm', true],
    ['package/package.json', false],
  ],
};

// ------------------------------------------------------------------ mô hình (huggingface.co, ghim revision)
const HF = (repo, rev, file) => `https://huggingface.co/${repo}/resolve/${rev}/${file}`;
const B32 = ['Xenova/clip-vit-base-patch32', '6b7c523703ae26e39be4b03774966f8571c7f523'];
const S0 = ['Xenova/mobileclip_s0', '757d59c9c6870a76a4b0306f05f5061bca15c39f'];
const S1 = ['Xenova/mobileclip_s1', '48c0a9f89ff272544d1f2595483011a183fd1a52'];
const TINY8 = ['onnx-community/TinyCLIP-ViT-8M-16-Text-3M-YFCC15M-ONNX', '9463a9c508a344c837ffefe9d724f3827bf2dc79'];
const OCR = ['SWHL/RapidOCR', '1cfba2e90fc938db55889873735088de210cc173']; // repo HF của tác giả RapidOCR; v4 = đúng file trong wheel PyPI rapidocr_onnxruntime 1.4.4

// goi: 'chinh' = gửi cho học sinh (wwwroot/lib/<THU_MUC_CHINH>/), 'thu' = chỉ spike (mo-hinh-thu/).
export const THU_MUC_CHINH = 'mo-hinh-man-hinh-1';
export const MO_HINH = [
  // OCR (PP-OCR mobile). det v4 + rec v4 = đúng cặp sidecar Python dùng.
  { ten: 'ocr-det-v4', goi: 'chinh', nguon: OCR, file: 'PP-OCRv4/ch_PP-OCRv4_det_infer.onnx', ra: 'ocr/ch_PP-OCRv4_det_infer.onnx', co: 4745517, sha256: 'd2a7720d45a54257208b1e13e36a8479894cb74155a5efe29462512d42f49da9' },
  { ten: 'ocr-rec-v4', goi: 'chinh', nguon: OCR, file: 'PP-OCRv4/ch_PP-OCRv4_rec_infer.onnx', ra: 'ocr/ch_PP-OCRv4_rec_infer.onnx', co: 10857958, sha256: '48fc40f24f6d2a207a2b1091d3437eb3cc3eb6b676dc3ef9c37384005483683b' },
  { ten: 'ocr-det-en-v3', goi: 'thu', nguon: OCR, file: 'PP-OCRv4/en_PP-OCRv3_det_infer.onnx', ra: 'ocr/en_PP-OCRv3_det_infer.onnx', co: 2423224, sha256: 'f139598bc2af4e4b6fe98dec11574e30edfdd91fc94ac1425c18ace3bd5a866b' },
  { ten: 'ocr-rec-en-v3', goi: 'thu', nguon: OCR, file: 'PP-OCRv3/en_PP-OCRv3_rec_infer.onnx', ra: 'ocr/en_PP-OCRv3_rec_infer.onnx', co: 8967018, sha256: 'ef7abd8bd3629ae57ea2c28b425c1bd258a871b93fd2fe7c433946ade9b5d9ea' },
  { ten: 'ocr-rec-en-v2', goi: 'thu', nguon: OCR, file: 'PP-OCRv1/en_number_mobile_v2.0_rec_infer.onnx', ra: 'ocr/en_number_mobile_v2.0_rec_infer.onnx', co: 1882607, sha256: 'e679ba625c544444be78292a50d9e1af9caa1569239a88bb8b864cb688b11c01' },
  // Mô hình ảnh (bộ mã hoá ảnh; vector câu mô tả tính sẵn bằng Python → nhan-dien-web/nhung/*.json).
  // Chọn MobileCLIP-S0 fp16 (22,9 MB): chạy được trên wasm CPU, kết quả trùng fp32. Bản int8 (`_quantized`) của MobileCLIP hỏng
  // (lượng tử hoá động phá các lớp tích chập: top-1 0,12 ≈ đoán bừa) — KHÔNG dùng.
  { ten: 'mobileclip-s0-q8', goi: 'thu', nguon: S0, file: 'onnx/vision_model_quantized.onnx', ra: 'mobileclip-s0/vision_model_quantized.onnx', co: 11846843, sha256: 'fcbd153d1aa1314fb72ea39b20c37e0572e7e7b05359b51f3efee5d682658472' },
  { ten: 'mobileclip-s0-fp32', goi: 'thu', nguon: S0, file: 'onnx/vision_model.onnx', ra: 'mobileclip-s0/vision_model.onnx', co: 45543630, sha256: '17d3c037b1d488c10c50e09f6009ea5a198caef4e0e8f4ea5617b7cb2d067ac0' },
  { ten: 'mobileclip-s0-q4', goi: 'thu', nguon: S0, file: 'onnx/vision_model_q4.onnx', ra: 'mobileclip-s0/vision_model_q4.onnx', co: 36697020, sha256: 'd122be38f8bef9cb165c63f67af2da5ddf037dc3239b9785b83f4ad4a683d6ea' },
  { ten: 'mobileclip-s0-fp16', goi: 'chinh', nguon: S0, file: 'onnx/vision_model_fp16.onnx', ra: 'mobileclip-s0/vision_model_fp16.onnx', co: 22876479, sha256: '22b1d36ecc6837e8205aee05003440a25e1c1ee0c7e2945dbb9dd597211c59dc' },
  { ten: 'mobileclip-s0-text', goi: 'thu', nguon: S0, file: 'onnx/text_model.onnx', ra: 'mobileclip-s0/text_model.onnx', co: 169807789, sha256: 'f6e9bd5742bfc515889e901634d8a2ff2a57fab8564e4ad3760e800b1a51b77c' },
  { ten: 'mobileclip-s1-q8', goi: 'thu', nguon: S1, file: 'onnx/vision_model_quantized.onnx', ra: 'mobileclip-s1/vision_model_quantized.onnx', co: 22357254, sha256: '6ec6b349e08a9258e41e45f1d143a9c3ffb6d6dcafa8249d88f3c618efda8b00' },
  { ten: 'mobileclip-s1-fp32', goi: 'thu', nguon: S1, file: 'onnx/vision_model.onnx', ra: 'mobileclip-s1/vision_model.onnx', co: 86048150, sha256: '5dece7da38f907d440f91c86cca841919c5a1affd2329ca0e94f8593fd0bfbfb' },
  { ten: 'mobileclip-s1-text', goi: 'thu', nguon: S1, file: 'onnx/text_model.onnx', ra: 'mobileclip-s1/text_model.onnx', co: 253894023, sha256: '33b298fe97cfc9007e2a067fc8b5f8ae63689a161b4b72c9944e5078c1139b47' },
  { ten: 'b32-q8', goi: 'thu', nguon: B32, file: 'onnx/vision_model_quantized.onnx', ra: 'clip-b32/vision_model_quantized.onnx', co: 89117001, sha256: '583fd1110a514667812fee7d684952aaf82a99b959760c8d7dca7e0ab9839299' },
  { ten: 'b32-q4', goi: 'thu', nguon: B32, file: 'onnx/vision_model_q4.onnx', ra: 'clip-b32/vision_model_q4.onnx', co: 63642858, sha256: '0769eb1d2f6f68927bbfa6e5330df4c4c3c112f89cd43eae28baafa9e6bd34b4' },
  { ten: 'b32-fp16', goi: 'thu', nguon: B32, file: 'onnx/vision_model_fp16.onnx', ra: 'clip-b32/vision_model_fp16.onnx', co: 176080659, sha256: '35c4e0fb0aeee527dcde1693520b214a34424a786babd530f35366bad5844efd' },
  { ten: 'tinyclip-8m-q8', goi: 'thu', nguon: TINY8, file: 'onnx/model_quantized.onnx', ra: 'tinyclip-8m/model_quantized.onnx', co: 24281512, sha256: '10921310ddef06557ec1598d1260470a0a4db53f70ffe0deb60b946dcad6d27a' },
  { ten: 'tinyclip-8m-fp32', goi: 'thu', nguon: TINY8, file: 'onnx/model.onnx', ra: 'tinyclip-8m/model.onnx', co: 94071688, sha256: '31d28cb07209533d10fc4fef73ac324ce17de6741a2372e7e1531a4ac8fdaeb2' },
];

class LoiTai extends Error {}

function sha256File(f) {
  const h = crypto.createHash('sha256');
  const fd = fs.openSync(f, 'r');
  const buf = Buffer.alloc(1 << 20);
  let n;
  while ((n = fs.readSync(fd, buf, 0, buf.length)) > 0) h.update(buf.subarray(0, n));
  fs.closeSync(fd);
  return h.digest('hex');
}

async function tai(url) {
  const r = await fetch(url, { redirect: 'follow', headers: { 'User-Agent': 'codedream-tai-mo-hinh' } });
  if (!r.ok) throw new LoiTai(`${url}: HTTP ${r.status}`);
  return Buffer.from(await r.arrayBuffer());
}

async function taiMoHinh(m, goc) {
  const dich = path.join(goc, m.ra);
  if (fs.existsSync(dich) && fs.statSync(dich).size === m.co && sha256File(dich) === m.sha256) return false;
  const b = await tai(HF(m.nguon[0], m.nguon[1], m.file));
  const h = crypto.createHash('sha256').update(b).digest('hex');
  if (b.length !== m.co || h !== m.sha256) throw new LoiTai(`${m.ten}: sai cỡ / sha256 (${b.length} B, ${h})`);
  fs.mkdirSync(path.dirname(dich), { recursive: true });
  fs.writeFileSync(dich + '.tam', b);
  fs.renameSync(dich + '.tam', dich);
  return true;
}

// Đọc file tar (ustar, đã gunzip): {tên: Buffer}
function docTar(buf) {
  const ra = {};
  for (let o = 0; o + 512 <= buf.length;) {
    const ten = buf.toString('utf8', o, o + 100).replace(/\0.*$/s, '');
    if (!ten) break;
    const tienTo = buf.toString('utf8', o + 345, o + 500).replace(/\0.*$/s, '');
    const co = parseInt(buf.toString('utf8', o + 124, o + 136).replace(/\0.*$/s, '').trim() || '0', 8);
    ra[tienTo ? `${tienTo}/${ten}` : ten] = buf.subarray(o + 512, o + 512 + co);
    o += 512 + Math.ceil(co / 512) * 512;
  }
  return ra;
}

async function taiOrt(goc) {
  const thuMuc = path.join(goc, 'lib', ORT.ten);
  const can = ORT.file.filter(([, gpu]) => coWebgpu || !gpu);
  const kiem = path.join(thuMuc, 'kiem-tra.json');
  const daCo = fs.existsSync(kiem) ? JSON.parse(fs.readFileSync(kiem, 'utf8')) : {};
  if (can.every(([f]) => { const d = path.join(thuMuc, path.basename(f)); return daCo[path.basename(f)] && fs.existsSync(d) && sha256File(d) === daCo[path.basename(f)]; })) return false;
  const tgz = await tai(ORT.tgz);
  const [thuat, b64] = ORT.integrity.split('-');
  if (crypto.createHash(thuat).update(tgz).digest('base64') !== b64) throw new LoiTai(`${ORT.ten}: sai integrity gói npm`);
  const tep = docTar(zlib.gunzipSync(tgz));
  fs.mkdirSync(thuMuc, { recursive: true });
  for (const [f] of can) {
    if (!tep[f]) throw new LoiTai(`${ORT.ten}: gói thiếu ${f}`);
    ghiNguyenTu(path.join(thuMuc, path.basename(f)), tep[f]);
    daCo[path.basename(f)] = crypto.createHash('sha256').update(tep[f]).digest('hex');
  }
  ghiKiem(thuMuc, daCo);
  return true;
}

// ------------------------------------------------------------------ MediaPipe (camera, mục 26.1 + 41.1)
export const MEDIAPIPE = {
  ten: 'mediapipe-tasks-vision-1.2.2', // phát hành 2026-11-03 (1.2.3 của 11/11 còn quá mới)
  tgz: 'https://registry.npmjs.org/@mediapipe/tasks-vision/-/tasks-vision-1.2.2.tgz',
  integrity: 'sha512-Z7BikxnTvlKgc3d/Nw+LV6B0xyAACxYeAHHUu/xUhm1SV7jlExa9M37beiF/wZFoy0H+cs1PlIT2Z4km02UEHQ==',
  file: [ // [file trong gói, đường dẫn dưới thư mục]
    ['package/vision_bundle.mjs', 'vision_bundle.mjs'],
    ['package/wasm/vision_wasm_internal.js', 'wasm/vision_wasm_internal.js'],
    ['package/wasm/vision_wasm_internal.wasm', 'wasm/vision_wasm_internal.wasm'],
    ['package/package.json', 'package.json'],
  ],
  moHinh: [ // [tên file, URL, cỡ, sha256]
    ['face_landmarker.task', 'https://storage.googleapis.com/mediapipe-models/face_landmarker/face_landmarker/float16/1/face_landmarker.task', 3758596,
      '64184e229b263107bc2b804c6625db1341ff2bb731874b0bcc2fe6544e0bc9ff'],
    ['efficientdet_lite0.tflite', 'https://storage.googleapis.com/mediapipe-models/object_detector/efficientdet_lite0/int8/1/efficientdet_lite0.tflite', 4602795,
      '0720bf247bd76e6594ea28fa9c6f7c5242be774818997dbbeffc4da460c723bb'],
    ['blaze_face_short_range.tflite', 'https://storage.googleapis.com/mediapipe-models/face_detector/blaze_face_short_range/float16/1/blaze_face_short_range.tflite', 229746,
      'b4578f35940bf5a1a655214a1cce5cab13eba73c1297cd78e1a04c2380b0152f'],
  ],
};

const docKiem = (thuMuc) => { try { return JSON.parse(fs.readFileSync(path.join(thuMuc, 'kiem-tra.json'), 'utf8')); } catch { return {}; } };
function ghiKiem(thuMuc, d) {
  const f = path.join(thuMuc, 'kiem-tra.json');
  fs.writeFileSync(f + '.tam', JSON.stringify(d, null, 1));
  fs.renameSync(f + '.tam', f);
}
function ghiNguyenTu(dich, buf) {
  fs.mkdirSync(path.dirname(dich), { recursive: true });
  fs.writeFileSync(dich + '.tam', buf);
  fs.renameSync(dich + '.tam', dich);
}
const sha256 = (b) => crypto.createHash('sha256').update(b).digest('hex');

async function taiMediaPipe(goc) {
  const thuMuc = path.join(goc, 'lib', MEDIAPIPE.ten);
  const kiem = docKiem(thuMuc);
  const duNpm = kiem.npm === MEDIAPIPE.integrity && MEDIAPIPE.file.every(([, d]) => {
    const f = path.join(thuMuc, d);
    // kiem-tra.json do tai_mo_hinh.py cũ ghi chỉ có `npm`: tin file có sẵn (đã kiểm integrity lúc đó), ghi sha256 lần này.
    if (!fs.existsSync(f)) return false;
    if (kiem[d] && sha256File(f) !== kiem[d]) return false;
    kiem[d] ??= sha256File(f);
    return true;
  });
  let moi = false;
  if (!duNpm) {
    const tgz = await tai(MEDIAPIPE.tgz);
    const [thuat, b64] = MEDIAPIPE.integrity.split('-');
    if (crypto.createHash(thuat).update(tgz).digest('base64') !== b64) throw new LoiTai(`${MEDIAPIPE.ten}: sai integrity gói npm`);
    const tep = docTar(zlib.gunzipSync(tgz));
    for (const [f, d] of MEDIAPIPE.file) {
      if (!tep[f]) throw new LoiTai(`${MEDIAPIPE.ten}: gói thiếu ${f}`);
      ghiNguyenTu(path.join(thuMuc, d), tep[f]);
      kiem[d] = sha256(tep[f]);
    }
    kiem.npm = MEDIAPIPE.integrity;
    moi = true;
  }
  for (const [ten, url, co, sha] of MEDIAPIPE.moHinh) {
    const f = path.join(thuMuc, ten);
    if (fs.existsSync(f) && fs.statSync(f).size === co && (kiem[ten] === sha ? true : sha256File(f) === sha)) { kiem[ten] = sha; continue; }
    const b = await tai(url);
    if (b.length !== co || sha256(b) !== sha) throw new LoiTai(`${ten}: sai cỡ / sha256 (${b.length} B, ${sha256(b)})`);
    ghiNguyenTu(f, b);
    kiem[ten] = sha;
    moi = true;
  }
  fs.mkdirSync(thuMuc, { recursive: true });
  ghiKiem(thuMuc, kiem);
  return moi;
}

// Thư mục mô hình màn hình: ghi kiem-tra.json (sha256 từng file) sau khi tải.
function ghiKiemMoHinh(goc) {
  const thuMuc = path.join(goc, 'lib', THU_MUC_CHINH);
  if (!fs.existsSync(thuMuc)) return;
  const kiem = docKiem(thuMuc);
  for (const m of MO_HINH) if (m.goi === 'chinh' && fs.existsSync(path.join(thuMuc, m.ra))) kiem[m.ra] = m.sha256;
  ghiKiem(thuMuc, kiem);
}

// ------------------------------------------------------------------ bản nén sẵn (.br / .gz) cho .wasm / .mjs / .js
const NEN = new Set(['.wasm', '.mjs', '.js']);
function danhSachTep(thuMuc) {
  const ra = [];
  for (const e of fs.readdirSync(thuMuc, { withFileTypes: true })) {
    const f = path.join(thuMuc, e.name);
    if (e.isDirectory()) ra.push(...danhSachTep(f));
    else if (e.isFile() && NEN.has(path.extname(e.name))) ra.push(f);
  }
  return ra;
}
export function nenSan(thuMuc) {
  if (!fs.existsSync(thuMuc)) return 0;
  const kiem = docKiem(thuMuc);
  kiem.nen ??= {};
  let so = 0;
  for (const f of danhSachTep(thuMuc)) {
    const khoa = path.relative(thuMuc, f).split(path.sep).join('/');
    const h = sha256File(f);
    if (kiem.nen[khoa] === h && fs.existsSync(f + '.br') && fs.existsSync(f + '.gz')) continue;
    const b = fs.readFileSync(f);
    ghiNguyenTu(f + '.br', zlib.brotliCompressSync(b, { params: {
      [zlib.constants.BROTLI_PARAM_QUALITY]: 11, [zlib.constants.BROTLI_PARAM_LGWIN]: 24,
      [zlib.constants.BROTLI_PARAM_MODE]: path.extname(f) === '.wasm' ? zlib.constants.BROTLI_MODE_GENERIC : zlib.constants.BROTLI_MODE_TEXT,
      [zlib.constants.BROTLI_PARAM_SIZE_HINT]: b.length } }));
    ghiNguyenTu(f + '.gz', zlib.gzipSync(b, { level: 9 }));
    kiem.nen[khoa] = h;
    so++;
  }
  ghiKiem(thuMuc, kiem);
  return so;
}

// Mỗi thư mục /lib/* có .gitignore riêng (`*`) để không lỡ đưa file lớn vào git.
function ghiGitignore(thuMuc) {
  if (!fs.existsSync(thuMuc)) return;
  fs.writeFileSync(path.join(thuMuc, '.gitignore'), '# Tải bằng hoc-online/nhan-dien-web/tai-mo-hinh.mjs (thiet-ke.md mục 42); không đưa vào git.\n*\n');
}

// Vector câu mô tả của mô hình ảnh đã chọn (file nhỏ, có trong git, cạnh cau-hinh.json): kiểm `bam` khớp câu mô tả hiện tại.
export const NHUNG_CHINH = 'mobileclip-s0';
function kiemNhung() {
  const d = JSON.parse(fs.readFileSync(path.join(ND, `nhung-${NHUNG_CHINH}.json`), 'utf8'));
  const ch = JSON.parse(fs.readFileSync(path.join(ND, 'cau-hinh.json'), 'utf8'));
  const bam = crypto.createHash('sha256').update(jsonPython({ cauMoTa: ch.cauMoTa, moHinh: d.moHinh })).digest('hex');
  if (bam !== d.bam) console.warn(`Cảnh báo: wwwroot/nhan-dien/nhung-${NHUNG_CHINH}.json cũ hơn câu mô tả trong cau-hinh.json — chạy cong-cu/nhung_van_ban.py`);
}
// json.dumps(v, ensure_ascii=False, sort_keys=True) của Python: khoá sắp xếp, phân cách ", " và ": " (chỉ chuỗi / mảng / đối tượng)
export function jsonPython(v) {
  if (Array.isArray(v)) return `[${v.map(jsonPython).join(', ')}]`;
  if (v && typeof v === 'object') return `{${Object.keys(v).sort().map((k) => `${JSON.stringify(k)}: ${jsonPython(v[k])}`).join(', ')}}`;
  return JSON.stringify(v);
}

async function main() {
  try {
    kiemNhung();
    const rel = (d) => path.relative(process.cwd(), d);
    console.log(`${ORT.ten}: ${(await taiOrt(WWWROOT)) ? 'đã tải' : 'đã có'} → ${rel(path.join(WWWROOT, 'lib', ORT.ten))}`);
    for (const m of MO_HINH) {
      if (chi && !chi.includes(m.ten)) continue;
      const goc = m.goi === 'chinh' ? path.join(WWWROOT, 'lib', THU_MUC_CHINH) : (coThu || chi ? THU : null);
      if (!goc) continue;
      const moi = await taiMoHinh(m, goc);
      console.log(`${m.ten}: ${moi ? 'đã tải' : 'đã có'} (${(m.co / 1e6).toFixed(1)} MB) → ${rel(path.join(goc, m.ra))}`);
    }
    ghiKiemMoHinh(WWWROOT);
    console.log(`${MEDIAPIPE.ten} (camera): ${(await taiMediaPipe(WWWROOT)) ? 'đã tải' : 'đã có'} → ${rel(path.join(WWWROOT, 'lib', MEDIAPIPE.ten))}`);
    for (const ten of [ORT.ten, THU_MUC_CHINH, MEDIAPIPE.ten]) {
      const thuMuc = path.join(WWWROOT, 'lib', ten);
      ghiGitignore(thuMuc);
      const so = nenSan(thuMuc);
      if (so) console.log(`${ten}: nén sẵn ${so} file (.br, .gz)`);
    }
  } catch (e) {
    console.error(`Lỗi tải mô hình: ${e.message}`);
    process.exit(2);
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
