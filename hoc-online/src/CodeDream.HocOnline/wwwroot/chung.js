// Dùng chung cho mọi trang (đăng nhập, lớp của tôi, học sinh, người dạy).
'use strict';
const LK = window.LivekitClient;
const $ = (s, goc = document) => goc.querySelector(s);
const taoTheTag = (tag, thuocTinh = {}, ...con) => {
  const e = document.createElement(tag);
  for (const [k, v] of Object.entries(thuocTinh)) {
    if (k === 'class') e.className = v;
    else if (k.startsWith('on')) e.addEventListener(k.slice(2), v);
    else if (v !== false && v != null) e.setAttribute(k, v === true ? '' : v);
  }
  for (const c of con.flat()) if (c != null && c !== false) e.append(c);
  return e;
};

// replaceChildren nhưng bỏ qua null / false (replaceChildren(null) sẽ in chữ "null").
const thayCon = (e, ...con) => e.replaceChildren(...con.flat().filter((c) => c != null && c !== false));

const veDangNhap = () => {
  location.href = '/dang-nhap.html?tiep=' + encodeURIComponent(location.pathname + location.search);
};

// Gọi API JSON. Lỗi ném Error có .status, lời lấy từ ProblemDetails.title.
// 401 (chưa đăng nhập / hết hạn) → chuyển sang trang đăng nhập, trừ khi chuyen401 = false.
// Luôn gửi X-Requested-With: máy chủ từ chối POST/PUT/DELETE /api thiếu header này (chống CSRF).
async function api(duongDan, { method = 'GET', body, chuyen401 = true } = {}) {
  let r;
  try {
    const headers = { 'X-Requested-With': 'hoc-online' };
    if (body !== undefined) headers['Content-Type'] = 'application/json';
    r = await fetch(duongDan, {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch {
    const loi = new Error('Không kết nối được máy chủ. Kiểm tra mạng rồi thử lại.');
    loi.status = 0;
    throw loi;
  }
  const ct = r.headers.get('content-type') || '';
  let dl = null;
  if (ct.includes('json')) { try { dl = await r.json(); } catch { dl = null; } }
  if (!r.ok) {
    if (r.status === 401 && chuyen401) veDangNhap();
    const loi = new Error(dl?.title || dl?.detail || dl?.message || `Lỗi ${r.status}`);
    loi.status = r.status;
    loi.duLieu = dl;   // (v3) 423 kèm `lich`
    throw loi;
  }
  return dl;
}

async function dangXuat() {
  try { await api('/api/dang-xuat', { method: 'POST', chuyen401: false }); } catch { /* vẫn về trang đăng nhập */ }
  location.href = '/dang-nhap.html';
}

function thongBao(noiDung, loai = '') {
  const vung = $('#thong-bao') || document.body.appendChild(taoTheTag('div', { id: 'thong-bao' }));
  const e = taoTheTag('div', { class: 'tb ' + loai }, noiDung);
  vung.append(e);
  setTimeout(() => e.remove(), 5000);
}

const gioPhut = (d = new Date()) => new Date(d).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', second: '2-digit' });
const gioNgan = (d) => new Date(d).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
const giaiMa = (b) => { try { return JSON.parse(new TextDecoder().decode(b)); } catch { return null; } };
const laGiaoVien = (p) => !!p?.identity?.startsWith('gv-');
const laHocVien = (p) => !!p?.identity?.startsWith('hv-');
const laNguoiDay = (vaiTro) => vaiTro === 'thay-co' || vaiTro === 'quan-tri';
// Một số trường QLĐT có thể là chuỗi hoặc đối tượng ({hoTen} / {ten}).
const tenCua = (x) => (x == null ? '' : typeof x === 'string' ? x : x.hoTen || x.ho_ten || x.ten || '');

function docTrangThai(metadata) {
  try { const t = JSON.parse(metadata || '{}'); return t && typeof t === 'object' ? t : {}; } catch { return {}; }
}
const tenNhom = (tt, so) => tt?.nhom?.ds?.find((n) => n.so === so)?.ten || `Nhóm ${so}`;
// (v3) Lệch giờ giữa máy chủ và máy này (ms): lechGio = giờ máy chủ − Date.now(). Đặt mỗi khi nhận LichLop.
let lechGio = 0;
function datLechGio(lich) {
  const t = Date.parse(lich?.bayGio || '');
  if (Number.isFinite(t)) lechGio = t - Date.now();
}
const bayGio = () => Date.now() + lechGio;

// Số giây → "mm:ss" (hoặc "h:mm:ss").
function dinhDangGiay(s) {
  s = Math.max(0, Math.floor(s));
  const h = Math.floor(s / 3600), m = Math.floor((s % 3600) / 60), g = s % 60;
  const hai = (n) => String(n).padStart(2, '0');
  return h ? `${h}:${hai(m)}:${hai(g)}` : `${hai(m)}:${hai(g)}`;
}
// (v3) Đếm ngược tới mốc `iso` theo giờ máy chủ → "mm:ss" / "h:mm:ss"; null nếu không có mốc.
function demNguocToi(iso) {
  const t = Date.parse(iso || '');
  if (!Number.isFinite(t)) return null;
  return dinhDangGiay(Math.ceil((t - bayGio()) / 1000));
}
// Đếm ngược tới hetLuc (nhóm) → "mm:ss" (hoặc "h:mm:ss"); null nếu không giới hạn.
const demNguoc = (hetLuc) => (hetLuc ? demNguocToi(hetLuc) : null);

// (v3) "HH:mm" theo giờ Việt Nam (+07, không theo múi giờ của máy) của một mốc ISO bất kỳ.
function gioVn(iso) {
  const t = Date.parse(iso || '');
  if (!Number.isFinite(t)) return '';
  const d = new Date(t + 7 * 3600_000);
  return String(d.getUTCHours()).padStart(2, '0') + ':' + String(d.getUTCMinutes()).padStart(2, '0');
}

// (v3) "dd/MM HH:mm" theo giờ Việt Nam.
function ngayGioVn(iso) {
  const t = Date.parse(iso || '');
  if (!Number.isFinite(t)) return '';
  const d = new Date(t + 7 * 3600_000);
  const hai = (n) => String(n).padStart(2, '0');
  return `${hai(d.getUTCDate())}/${hai(d.getUTCMonth() + 1)} ${hai(d.getUTCHours())}:${hai(d.getUTCMinutes())}`;
}

// Thay con của `el` chỉ khi khác (giữ nguyên <video> đang phát, không nháy).
function datCon(el, ...con) {
  const moi = con.flat().filter((c) => c != null && c !== false);
  if (moi.length === el.childNodes.length && moi.every((c, i) => el.childNodes[i] === c)) return;
  el.replaceChildren(...moi);
}

// (v3) Khối khoá lớp theo lịch (#khoa-lop: #buoi-nhan, #khoa-chu, #dem-mo). Trả true khi lớp đang khoá.
// lopMo: mở theo giờ học; vaoDuoc: vào được (mở theo giờ, hoặc chế độ thử đang bật — mục 12.5).
const lopMo = (lich) => !lich || lich.moCua === 'mo' || lich.moCua === 'tat';
const vaoDuoc = (lich) => lopMo(lich) || !!lich?.cheDoThu;
function veKhoaLop(lich) {
  veCheDoThu(!!lich?.cheDoThu);
  const khoi = $('#khoa-lop');
  if (!khoi) return !vaoDuoc(lich);
  const buoi = lich?.buoi;
  $('#buoi-nhan').textContent = buoi?.nhan ? 'Buổi học: ' + buoi.nhan : '';
  $('#buoi-nhan').hidden = !buoi?.nhan;
  $('#khoa-chu').textContent = lich?.loi || '';
  $('#khoa-chu').hidden = !lich?.loi;
  capNhatDemMo(lich);
  khoi.hidden = !lich || lich.moCua === 'tat' || (!buoi?.nhan && !lich.loi);
  khoi.classList.toggle('khoa', !vaoDuoc(lich));
  return !vaoDuoc(lich);
}
// (mục 12.5) Dải vàng "Chế độ thử: bỏ qua giờ học" (mọi phần tử .bao-che-do-thu của trang).
function veCheDoThu(bat) {
  for (const e of document.querySelectorAll('.bao-che-do-thu')) e.hidden = !bat;
}
// Hỏi lại chế độ thử (quản trị có thể bật / tắt giữa chừng). Trả true/false, null khi lỗi.
async function taiCheDoThu() {
  try { return !!(await api('/api/che-do-thu', { chuyen401: false }))?.bat; } catch { return null; }
}
function capNhatDemMo(lich) {
  const e = $('#dem-mo');
  if (!e) return;
  const con = lich?.moCua === 'chua-mo' && !lich.cheDoThu ? demNguocToi(lich.moLuc || lich.buoi?.moLuc) : null;
  e.textContent = con ? `Lớp mở sau ${con}` : '';
  e.hidden = !con;
}
// Dải "Lớp sẽ tự kết thúc lúc HH:mm (còn mm:ss)" (#bao-sap-ket-thuc), luc = UTC Z hoặc null.
function veSapKetThuc(luc) {
  const e = $('#bao-sap-ket-thuc');
  if (!e) return;
  const con = luc ? demNguocToi(luc) : null;
  e.textContent = con ? `Lớp sẽ tự kết thúc lúc ${gioVn(luc)} (còn ${con})` : '';
  e.hidden = !con;
}

// Phát lại một track video đã từng phát ở phòng khác (chuyển phòng nhóm / đổi tab phòng của giáo viên).
// livekit-client giữ trên chính track "lớp chất lượng người xem cần" (subscribedCodecs) mà phòng CŨ báo, và áp lại sau mỗi
// lần thương lượng WebRTC. Phòng cũ không ai xem (dynacast đã tắt hết lớp) thì ở phòng mới track bị tắt ngay trước khi gửi
// khung hình nào → LiveKit không bao giờ công bố track, không ai thấy cam. Quên lựa chọn cũ trước khi phát ở phòng mới.
function quenChatLuongCu(track) {
  if (track && track.kind === 'video' && 'subscribedCodecs' in track) track.subscribedCodecs = undefined;
}

// Một phần tử <video> riêng cho mỗi track (dùng lại giữa các lần vẽ, không gắn thêm phần tử mới mỗi lần).
const videoCuaTrack = new WeakMap();
function videoCua(track) {
  let v = videoCuaTrack.get(track);
  if (!v) { v = track.attach(); videoCuaTrack.set(track, v); }
  return v;
}
function goTrack(track) {
  // Phần tử cố định của trang (có id) chỉ gỡ track, không xoá khỏi trang.
  track.detach().forEach((el) => { if (!el.id) el.remove?.(); });
  videoCuaTrack.delete(track);
}

// Vẽ một tin nhắn chat. banDanhTinh: danh tính của mình (đánh dấu tin của mình).
function veTinNhan(tin, banDanhTinh, traLoi) {
  const cuaMinh = tin.tu?.danhTinh === banDanhTinh;
  const rieng = tin.pham === 'rieng';
  let nhan = null;
  if (rieng) nhan = tin.toi ? `Riêng → ${tin.toi.ten}` : 'Riêng cho giáo viên';
  return taoTheTag('li', { class: 'tin' + (rieng ? ' rieng' : '') + (cuaMinh ? ' cua-minh' : '') + (tin.tu?.danhTinh?.startsWith('gv-') ? ' tu-gv' : '') },
    taoTheTag('div', { class: 'dau-tin' },
      taoTheTag('b', {}, cuaMinh ? 'Bạn' : (tin.tu?.ten || '?')),
      nhan ? taoTheTag('span', { class: 'nhan-rieng' }, nhan) : null,
      taoTheTag('time', {}, gioNgan(tin.luc || Date.now())),
      traLoi ? taoTheTag('button', { type: 'button', class: 'tra-loi', title: 'Trả lời riêng', onclick: traLoi }, '↩') : null),
    taoTheTag('p', {}, tin.noiDung || ''));
}

// Danh sách chat: giữ thứ tự theo thời gian, bỏ tin trùng (cùng id nhận từ nhiều phòng / từ API).
function taoKhungChat(dsEl, banDanhTinh, layTraLoi) {
  const daCo = new Set();
  return {
    them(tin) {
      if (!tin?.id || daCo.has(tin.id)) return false;
      daCo.add(tin.id);
      const cuoi = dsEl.scrollHeight - dsEl.scrollTop - dsEl.clientHeight < 40;
      dsEl.append(veTinNhan(tin, banDanhTinh, layTraLoi?.(tin)));
      while (dsEl.children.length > 300) dsEl.firstChild.remove();
      if (cuoi) dsEl.scrollTop = dsEl.scrollHeight;
      return true;
    },
    themNhieu(ds) {
      for (const t of [...(ds || [])].sort((a, b) => new Date(a.luc) - new Date(b.luc))) this.them(t);
      dsEl.scrollTop = dsEl.scrollHeight;
    },
  };
}

function localStorageAnToan(k, v) {
  try { if (v === undefined) return localStorage.getItem(k); localStorage.setItem(k, v); } catch { return null; }
  return null;
}
