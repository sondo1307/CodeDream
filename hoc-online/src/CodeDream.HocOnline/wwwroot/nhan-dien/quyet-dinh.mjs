// Luật hợp nhất mô hình ảnh + chữ OCR → nhãn màn hình (bản JS của nhan-dien/phan_loai.py `quyet_dinh`, thiet-ke.md mục 25.3).
// Module thuần (không DOM, không mô hình): chạy được trong trình duyệt, Web Worker và Node (thử: node --test hoc-online/nhan-dien-web/test/*.test.mjs).
// Cấu hình = wwwroot/nhan-dien/cau-hinh.json (bản chuẩn duy nhất: trình duyệt, máy chủ, công cụ đánh giá Python cùng đọc).

/** Chữ thường, bỏ dấu (NFD bỏ dấu, đ → d). */
export function boDau(s) {
  return String(s).replace(/đ/g, 'd').replace(/Đ/g, 'D').normalize('NFD').replace(/\p{Mn}/gu, '');
}

/** Chữ thường, bỏ dấu, chỉ giữ [a-z0-9], nối liền ("Liên Quân" → "lienquan"). */
export function chuanHoa(s) {
  return boDau(String(s).toLowerCase()).replace(/[^a-z0-9]/g, '');
}

// `\b` của Python (re, chuỗi unicode) coi chữ / số unicode là chữ của từ; `\b` của JS chỉ coi [A-Za-z0-9_]. Đổi sang dạng unicode.
const W = '[\\p{L}\\p{N}_]';
const BIEN_TU = `(?:(?<=${W})(?!${W})|(?<!${W})(?=${W}))`;
const boNhoRegex = new Map();
function regexTuMa(mau) {
  let r = boNhoRegex.get(mau);
  if (!r) {
    r = new RegExp(mau.replace(/\\b/g, BIEN_TU), 'gu');
    boNhoRegex.set(mau, r);
  }
  r.lastIndex = 0;
  return r;
}

/** {nhan: [chữ thấy được]}: so trên từng dòng đã chuẩn hoá riêng (không ghép cuối dòng này với đầu dòng sau). */
function timTheoDong(dongChuan, bang) {
  const thay = {};
  for (const [nhan, ds] of Object.entries(bang || {})) {
    const tim = ds.filter((k) => k && dongChuan.some((d) => d.includes(chuanHoa(k))));
    if (tim.length) thay[nhan] = tim;
  }
  return thay;
}

export function timTuKhoa(dong, cauHinh) {
  return timTheoDong(dong.map(chuanHoa), cauHinh.tuKhoa);
}

export function timGiaoDien(dong, cauHinh) {
  return timTheoDong(dong.map(chuanHoa), cauHinh.giaoDien);
}

/** Số từ khoá lập trình (def, import, cout…) trên chữ thường còn khoảng trắng. */
export function demTuMa(dong, cauHinh) {
  const chu = boDau(dong.join('\n').toLowerCase());
  return (chu.match(regexTuMa(cauHinh.tuMa)) || []).length;
}

/** Xác suất zero-shot: softmax(nhietDo · T·e), e đã chuẩn hoá L2 ở đây. T: {nhan: Float32Array|number[]} đã chuẩn hoá. */
export function xacSuatZeroShot(e, T, nhan, nhietDo = 100) {
  let n2 = 0;
  for (let i = 0; i < e.length; i++) n2 += e[i] * e[i];
  const chia = Math.sqrt(n2) || 1;
  const lg = nhan.map((k) => {
    const t = T[k];
    let s = 0;
    for (let i = 0; i < e.length; i++) s += t[i] * e[i];
    return (nhietDo * s) / chia;
  });
  const m = Math.max(...lg);
  const ex = lg.map((v) => Math.exp(v - m));
  const tong = ex.reduce((a, b) => a + b, 0);
  const xs = {};
  nhan.forEach((k, i) => { xs[k] = ex[i] / tong; });
  return xs;
}

const lamTron = (x, n = 4) => Math.round(x * 10 ** n) / 10 ** n;

/**
 * Hợp nhất xác suất mô hình ảnh và chữ OCR thành nhãn cuối theo luật L0–L4.
 * xsClip: {nhan: xác suất} đủ các nhãn theo thứ tự cauHinh.nhan, hoặc null khi KHÔNG chạy mô hình ảnh (chỉ OCR: xem `xsKhongCoAnh`).
 * chuOcr: mảng dòng chữ OCR, hoặc null khi không chạy OCR.
 * Trả {nhan, doTinCay, luat, clip: {nhan, doTinCay}, ocr: {tuKhoa, soDong, soTuMa}}.
 */
export function quyetDinh(xsClip, chuOcr, cauHinh) {
  const ng = cauHinh.nguong;
  const choi = new Set(cauHinh.choi);
  const dong = [...(chuOcr || [])];
  const dongChuan = dong.map(chuanHoa);
  const tk = dong.length ? timTheoDong(dongChuan, cauHinh.tuKhoa) : {};
  const gd = dong.length ? timTheoDong(dongChuan, cauHinh.giaoDien) : {};
  const soTuMa = dong.length ? demTuMa(dong, cauHinh) : 0;
  const xs = xsClip || xsKhongCoAnh(cauHinh);
  let top = null;
  for (const k of cauHinh.nhan) if (top === null || xs[k] > xs[top]) top = k;
  const pTop = Number(xs[top]);

  let nhan = null;
  let luat = null;
  // L0 giao diện trung tâm
  for (const [k, tim] of Object.entries(gd)) {
    if (tim.length + (k === 'hoc-code' && tk['hoc-code'] ? 1 : 0) >= ng.giaoDienSoTu) { nhan = k; luat = 'giao-dien'; break; }
  }
  // L1 thương hiệu
  if (nhan === null && tk['hoc-code'] && (!choi.has(top) || pTop < ng.l1ChoiToiDa)) { nhan = 'hoc-code'; luat = 'thuong-hieu'; }
  // L2 từ khoá chơi (bỏ khi thấy chữ giao diện trang lớp online)
  const yeu = new Set(cauHinh.tuKhoaYeu || []);
  if (nhan === null && !gd['tai-lieu']) {
    const codeManh = soTuMa >= ng.codeManhSoTuMa || (xs.code || 0) >= ng.codeManhClip;
    const ungVien = cauHinh.choi.filter((k) => (tk[k] || []).some((t) => !yeu.has(t)) && (k === top || (xs[k] || 0) >= ng.l2XacSuatToiThieu));
    if (ungVien.length && !codeManh) {
      nhan = ungVien.reduce((a, b) => ((xs[b] || 0) > (xs[a] || 0) ? b : a));
      luat = 'tu-khoa';
    }
  }
  // L3 code theo chữ
  if (nhan === null && soTuMa >= ng.l3SoTuMa && !choi.has(top)) { nhan = 'code'; luat = 'tu-ma'; }
  // L4 mô hình ảnh
  if (nhan === null) {
    if (pTop < ng.clipYeu) { nhan = 'khac'; luat = 'clip-yeu'; } else { nhan = top; luat = 'clip'; }
  }

  let doTinCay = Number(xs[nhan] || 0);
  if (['giao-dien', 'thuong-hieu', 'tu-ma'].includes(luat) || (luat === 'tu-khoa' && choi.has(top))) {
    doTinCay = Math.max(doTinCay, ng.doTinCayLuat);
  } else if (luat === 'tu-khoa') {
    doTinCay = Math.max(doTinCay, ng.l2DoTinCayChiTuKhoa);
  }
  if (choi.has(nhan) && gd['tai-lieu']) doTinCay = Math.min(doTinCay, ng.l2DoTinCayChiTuKhoa);

  const tuKhoa = [...(tk[nhan] || [])];
  for (const k of Object.keys(cauHinh.tuKhoa)) for (const t of tk[k] || []) if (!tuKhoa.includes(t)) tuKhoa.push(t);
  for (const k of Object.keys(gd)) for (const t of gd[k]) if (!tuKhoa.includes(t)) tuKhoa.push(t);
  return {
    nhan, doTinCay: lamTron(doTinCay), luat,
    clip: { nhan: top, doTinCay: lamTron(pTop) },
    ocr: { tuKhoa, soDong: dong.length, soTuMa },
  };
}

/** Xác suất "trung tính" khi không chạy mô hình ảnh: mọi nhãn bằng nhau (1/7 ≈ 0,143, dưới clipYeu 0,40 và l2XacSuatToiThieu 0,15)
 * ⇒ chỉ L0, L1, L3 quyết định được; còn lại `khac`. Bậc "chỉ OCR" dùng `quyetDinhChiOcr`. */
export function xsKhongCoAnh(cauHinh) {
  const xs = {};
  for (const k of cauHinh.nhan) xs[k] = 1 / cauHinh.nhan.length;
  return xs;
}

/**
 * Bậc "chỉ OCR" (máy rất yếu / không có mô hình ảnh): nhãn chơi chỉ khi có từ khoá MẠNH của đúng một nhãn chơi, không có chữ giao
 * diện / thương hiệu trung tâm, không có bằng chứng code; độ tin cậy luôn `l2DoTinCayChiTuKhoa` (0,5) < NguongChoi ⇒ KHÔNG BAO GIỜ
 * tự thành cảnh báo (giữ precision 1,00), chỉ để hiện trên thẻ học sinh cho người dạy xem. Nhãn học từ L0/L1/L3 giữ như luật thường.
 */
export function quyetDinhChiOcr(chuOcr, cauHinh) {
  const kq = quyetDinh(null, chuOcr, cauHinh);
  if (['giao-dien', 'thuong-hieu', 'tu-ma'].includes(kq.luat)) return { ...kq, clip: null };
  const ng = cauHinh.nguong;
  const dong = [...(chuOcr || [])];
  const tk = timTuKhoa(dong, cauHinh);
  const gd = timGiaoDien(dong, cauHinh);
  const yeu = new Set(cauHinh.tuKhoaYeu || []);
  const choi = cauHinh.choi.filter((k) => (tk[k] || []).some((t) => !yeu.has(t)));
  if (choi.length === 1 && !gd['tai-lieu'] && kq.ocr.soTuMa < ng.codeManhSoTuMa) {
    return { ...kq, nhan: choi[0], doTinCay: ng.l2DoTinCayChiTuKhoa, luat: 'tu-khoa', clip: null };
  }
  return { ...kq, nhan: 'khac', doTinCay: 0, luat: 'chi-ocr', clip: null };
}
