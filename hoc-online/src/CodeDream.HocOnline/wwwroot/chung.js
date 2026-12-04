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

// Trình duyệt TẠM DỪNG một <video> khi nó bị gỡ khỏi trang (chuẩn HTML: "removed from a document → pause"), và gắn lại vào
// trang KHÔNG tự phát lại (autoplay chỉ chạy lúc tải). Phần tử video của một track được dùng lại (videoCua) nên khi sân khấu
// đổi màn hình → cam (hoặc thẻ đổi ảnh → cam), video cũ quay lại trang ở trạng thái dừng: đứng hình ở khung cuối.
// Gọi sau mỗi lần thay nội dung có thể chứa video dùng lại.
function phatLaiVideo(goc) {
  if (!goc) return;
  const ds = goc.tagName === 'VIDEO' ? [goc] : goc.querySelectorAll('video');
  for (const v of ds) if (v.paused && v.srcObject && v.isConnected) v.play().catch(() => {});
}

// replaceChildren nhưng bỏ qua null / false (replaceChildren(null) sẽ in chữ "null").
const thayCon = (e, ...con) => { e.replaceChildren(...con.flat().filter((c) => c != null && c !== false)); phatLaiVideo(e); };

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
  if (moi.length === el.childNodes.length && moi.every((c, i) => el.childNodes[i] === c)) { phatLaiVideo(el); return; }
  el.replaceChildren(...moi);
  phatLaiVideo(el);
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

// ---------- Toàn màn hình (Fullscreen API) ----------
function batTatToanMan(el) {
  const dang = document.fullscreenElement || document.webkitFullscreenElement;
  if (dang) { (document.exitFullscreen || document.webkitExitFullscreen)?.call(document)?.catch?.(() => {}); return; }
  const mo = el.requestFullscreen || el.webkitRequestFullscreen;
  if (!mo) { thongBao('Trình duyệt này không hỗ trợ toàn màn hình', 'loi'); return; }
  try { mo.call(el)?.catch?.((err) => thongBao('Không mở được toàn màn hình: ' + err.message, 'loi')); }
  catch (err) { thongBao('Không mở được toàn màn hình: ' + err.message, 'loi'); }
}

// ---------- Ảnh kiểm tra: phóng to, sao chép, tải về ----------
// Lúc chụp đọc từ tên ảnh "{danhTinh}-{loai}-{yyyyMMdd-HHmmss-fff}.jpg" (giờ UTC). Không đọc được → null.
function lucTuTenAnh(ten) {
  const m = /-(\d{4})(\d{2})(\d{2})-(\d{2})(\d{2})(\d{2})(?:-(\d{3}))?\.jpg$/i.exec(String(ten || ''));
  if (!m) return null;
  const d = new Date(Date.UTC(+m[1], +m[2] - 1, +m[3], +m[4], +m[5], +m[6], +(m[7] || 0)));
  return Number.isFinite(d.getTime()) ? d : null;
}
// Tên file dễ đọc khi tải: <học sinh>-<cam|man-hinh>-<yyyyMMdd-HHmm>.jpg (giờ Việt Nam, bỏ dấu).
function tenFileAnh(hoTen, loai, luc) {
  const ten = String(hoTen || '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/g, 'd').replace(/Đ/g, 'D')
    .replace(/[^A-Za-z0-9]+/g, '-').replace(/^-+|-+$/g, '') || 'hoc-sinh';
  const t = Date.parse(luc instanceof Date ? luc.toISOString() : luc || '');
  const d = new Date((Number.isFinite(t) ? t : Date.now()) + 7 * 3600_000);
  const hai = (n) => String(n).padStart(2, '0');
  const moc = `${d.getUTCFullYear()}${hai(d.getUTCMonth() + 1)}${hai(d.getUTCDate())}-${hai(d.getUTCHours())}${hai(d.getUTCMinutes())}`;
  return `${ten}-${loai === 'cam' ? 'cam' : 'man-hinh'}-${moc}.jpg`;
}
async function taiBlob(url) {
  const r = await fetch(url, { credentials: 'same-origin' });
  if (!r.ok) throw new Error(r.status === 404 ? 'Ảnh không còn trên máy chủ' : `Lỗi ${r.status}`);
  return r.blob();
}
// JPEG → PNG (bộ nhớ tạm của trình duyệt chỉ nhận chắc chắn image/png).
async function anhPng(url) {
  const bmp = await createImageBitmap(await taiBlob(url));
  const c = document.createElement('canvas');
  c.width = bmp.width; c.height = bmp.height;
  c.getContext('2d').drawImage(bmp, 0, 0);
  bmp.close?.();
  return new Promise((ok, loi) => c.toBlob((b) => (b ? ok(b) : loi(new Error('Không tạo được ảnh PNG'))), 'image/png'));
}
const coTheChepAnh = () => !!(window.isSecureContext && navigator.clipboard?.write && typeof ClipboardItem !== 'undefined');
// Chép ảnh vào bộ nhớ tạm để dán vào Zalo / Messenger gửi phụ huynh. Trả true khi chép được.
async function saoChepAnh(url) {
  if (!coTheChepAnh()) {
    thongBao('Trình duyệt này không cho chép ảnh (cần HTTPS và trình duyệt mới). Hãy bấm "Tải ảnh" rồi gửi file.', 'loi');
    return false;
  }
  try {
    // Truyền Promise ngay trong lúc bấm (Safari đòi ClipboardItem tạo đồng bộ trong thao tác người dùng).
    await navigator.clipboard.write([new ClipboardItem({ 'image/png': anhPng(url) })]);
    thongBao('Đã sao chép ảnh. Dán (Ctrl+V / ⌘V) vào tin nhắn để gửi phụ huynh.');
    return true;
  } catch (err) {
    thongBao('Không sao chép được ảnh: ' + (err?.message || err) + '. Hãy dùng "Tải ảnh".', 'loi');
    return false;
  }
}
async function taiAnh(url, tenFile) {
  try {
    const blob = await taiBlob(url);
    const lk = URL.createObjectURL(blob);
    const a = taoTheTag('a', { href: lk, download: tenFile || 'anh.jpg', hidden: true });
    document.body.append(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(lk), 30_000);
    return true;
  } catch (err) { thongBao('Không tải được ảnh: ' + err.message, 'loi'); return false; }
}

// Khung phóng to ảnh (#xem-anh): Sao chép ảnh, Tải ảnh, các nút thêm của trang (⭐ Lưu vào thư mục lớp, Xoá…), Đóng.
// Đóng bằng nút Đóng, Esc, hoặc bấm ra ngoài ảnh.
let khungXemAnh = null;
function dongXemAnh() { khungXemAnh?.remove(); khungXemAnh = null; }
function moXemAnh({ url, tieuDe = '', tenTai = 'anh.jpg', nut = [], phu = null }) {
  dongXemAnh();
  const hop = taoTheTag('div', { class: 'phu-kin xem-anh', id: 'xem-anh', role: 'dialog', 'aria-modal': 'true', 'aria-label': tieuDe || 'Ảnh' });
  hop.addEventListener('click', (e) => { if (e.target === hop || e.target.classList.contains('noi-xem')) dongXemAnh(); });
  const nutChep = taoTheTag('button', { type: 'button', id: 'sao-chep-anh', title: coTheChepAnh() ? 'Chép ảnh để dán vào tin nhắn' : 'Trình duyệt này không cho chép ảnh' }, '📋 Sao chép ảnh');
  nutChep.onclick = async () => { nutChep.disabled = true; await saoChepAnh(url); nutChep.disabled = false; };
  const nutTai = taoTheTag('button', { type: 'button', id: 'tai-anh', title: tenTai }, '⬇ Tải ảnh');
  nutTai.onclick = async () => { nutTai.disabled = true; await taiAnh(url, tenTai); nutTai.disabled = false; };
  const nutDong = taoTheTag('button', { type: 'button', id: 'dong-xem-anh', onclick: dongXemAnh }, 'Đóng');
  hop.append(taoTheTag('div', { class: 'hop-xem' },
    taoTheTag('header', { class: 'thanh' },
      taoTheTag('div', { class: 'tieu-de-anh' }, taoTheTag('b', {}, tieuDe), phu ? taoTheTag('div', { class: 'phu nho' }, phu) : null),
      taoTheTag('span', { class: 'gian' }),
      taoTheTag('div', { class: 'hang-nut nho nut-anh' }, nutChep, nutTai, ...nut, nutDong)),
    taoTheTag('div', { class: 'noi-xem' }, taoTheTag('img', { src: url, alt: tieuDe || 'Ảnh' }))));
  document.body.append(hop);
  khungXemAnh = hop;
  nutDong.focus();
  return hop;
}
// Esc đóng khung ảnh trước (không để trang đóng thêm hộp khác phía dưới).
document.addEventListener('keydown', (e) => {
  if (e.key !== 'Escape' || !khungXemAnh) return;
  dongXemAnh();
  e.stopImmediatePropagation();
}, true);

// Vẽ một tin nhắn chat. banDanhTinh: danh tính của mình (đánh dấu tin của mình).
// (v6) moCanhBao(id): chỉ trang người dạy truyền; tin `nguoi-day` (cảnh báo AI của máy chủ, mục 45) vẽ riêng bằng veTinAi.
function veTinNhan(tin, banDanhTinh, traLoi, moCanhBao) {
  if (tin.pham === 'nguoi-day') return veTinAi(tin, moCanhBao);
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

// (v6, mục 49) Tin "Trợ lý AI" chỉ người dạy thấy: nội dung + tối đa 5 nút mở cảnh báo trong bảng "Cảnh báo AI". Không nút trả lời.
function veTinAi(tin, moCanhBao) {
  const ds = (Array.isArray(tin.canhBao) ? tin.canhBao : []).filter((c) => c?.id);
  const nut = ds.slice(0, 5).map((c) => taoTheTag('button', {
    type: 'button', class: 'mo-canh-bao', 'data-id': c.id,
    title: c.lyDo ? `${c.hoTen || ''} — ${c.lyDo}` : 'Mở cảnh báo trong bảng "Cảnh báo AI"',
    onclick: () => moCanhBao?.(c.id),
  }, ds.length === 1 ? 'Xem bằng chứng' : `Xem: ${c.hoTen || '?'}`));
  return taoTheTag('li', { class: 'tin tin-ai', 'data-canh-bao': ds.map((c) => c.id).join(' ') },
    taoTheTag('div', { class: 'dau-tin' },
      // (mục 56) Tin "Nhắc thiết bị" (học sinh tắt camera / chia sẻ màn hình) cũng là tin chỉ người dạy thấy.
      taoTheTag('b', {}, (tin.tu?.danhTinh === 'nhac-thiet-bi' ? '⚠ ' : '🤖 ') + (tin.tu?.ten || 'Trợ lý AI')),
      taoTheTag('span', { class: 'nhan-rieng' }, 'Chỉ người dạy thấy'),
      taoTheTag('time', {}, gioNgan(tin.luc || Date.now()))),
    taoTheTag('p', {}, tin.noiDung || ''),
    nut.length ? taoTheTag('div', { class: 'tin-ai-nut' }, nut) : null);
}

// Danh sách chat: giữ thứ tự theo thời gian, bỏ tin trùng (cùng id nhận từ nhiều phòng / từ API).
// moCanhBao: chỉ trang người dạy truyền. Không có (trang học sinh) thì bỏ hẳn tin `nguoi-day` nếu lỡ nhận được (máy chủ vốn không gửi).
function taoKhungChat(dsEl, banDanhTinh, layTraLoi, moCanhBao) {
  const daCo = new Set();
  return {
    them(tin) {
      if (!tin?.id || daCo.has(tin.id)) return false;
      if (tin.pham === 'nguoi-day' && !moCanhBao) return false;
      daCo.add(tin.id);
      const cuoi = dsEl.scrollHeight - dsEl.scrollTop - dsEl.clientHeight < 40;
      dsEl.append(veTinNhan(tin, banDanhTinh, tin.pham === 'nguoi-day' ? null : layTraLoi?.(tin), moCanhBao));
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

// ---------- Thanh điều khiển nổi ở đáy (kiểu Google Meet, #thanh-duoi) ----------
// Trái: giờ + tên lớp; giữa: nút tròn (chữ của nút ẩn đi, làm gợi ý title + aria-label); phải: mở bảng bên.
// Thiếu chỗ thì lần lượt: ẩn khối trái, ẩn khối phải, rồi dồn các nút có data-tran (số nhỏ dồn trước) vào menu "Thêm".
function caiThanhDuoi(thanh) {
  const giua = $('.td-giua', thanh), trai = $('.td-trai', thanh), phai = $('.td-phai', thanh);
  const menu = $('#menu-them', thanh), nutThem = $('#nut-them', thanh);

  // Gợi ý = chữ của nút, bỏ biểu tượng cảm xúc ở đầu. Tự cập nhật khi trang đổi chữ nút.
  const ganGoiY = () => {
    for (const n of thanh.querySelectorAll('button')) {
      const t = n.textContent.replace(/^[^\p{L}\p{N}]+/u, '').trim();
      if (n.title !== t) n.title = t;
      if (n.getAttribute('aria-label') !== t) n.setAttribute('aria-label', t);
    }
  };
  ganGoiY();
  new MutationObserver(ganGoiY).observe(thanh, { subtree: true, childList: true, characterData: true });

  const dongHo = $('#dong-ho', thanh);
  if (dongHo) {
    const veGio = () => { dongHo.textContent = gioVn(new Date(bayGio()).toISOString()); };
    veGio();
    setInterval(veGio, 5000);
  }

  // Menu "Thêm" (và (v7) bảng "AI" của người dạy, #nut-ai / #menu-ai): mở lên trên; Escape hoặc bấm ra ngoài thì đóng; bấm một nút
  // trong menu cũng đóng (bấm ô chọn thì không). Mỗi lúc chỉ mở một menu: mở menu này (chuột hay bàn phím) thì menu kia đóng.
  let dongMenuDangMo = null;
  function ganMenuNoi(nut, bang) {
    if (!nut || !bang) return;
    const dong = () => dat(false);
    function dat(mo) {
      if (mo && dongMenuDangMo && dongMenuDangMo !== dong) dongMenuDangMo();
      if (mo) dongMenuDangMo = dong;
      else if (dongMenuDangMo === dong) dongMenuDangMo = null;
      bang.hidden = !mo;
      nut.setAttribute('aria-expanded', String(mo));
      nut.classList.toggle('dang', mo);
      bang.style.marginLeft = '0px';
      if (!mo) return;
      const r = bang.getBoundingClientRect(), rong = document.documentElement.clientWidth;
      const lech = r.left < 8 ? 8 - r.left : r.right > rong - 8 ? rong - 8 - r.right : 0;
      bang.style.marginLeft = lech + 'px';
    }
    nut.addEventListener('click', () => dat(bang.hidden));
    bang.addEventListener('click', (e) => { if (e.target.closest('button')) dat(false); });
    document.addEventListener('pointerdown', (e) => { if (!bang.hidden && !nut.parentElement.contains(e.target)) dat(false); });
    document.addEventListener('keydown', (e) => {
      if (e.key !== 'Escape' || bang.hidden) return;
      dat(false);
      nut.focus();
    });
  }
  ganMenuNoi(nutThem, menu);
  ganMenuNoi($('#nut-ai', thanh), $('#menu-ai', thanh));

  // Chỗ cũ của từng nút có thể dồn vào menu (một comment rỗng đứng trước nút).
  const coTheDon = [...thanh.querySelectorAll('[data-tran]')].sort((a, b) => a.dataset.tran - b.dataset.tran);
  const moc = new Map(coTheDon.map((n) => { const m = document.createComment(''); n.before(m); return [n, m]; }));
  const dauMenu = menu ? menu.firstElementChild : null;

  function sapCho() {
    for (const n of coTheDon) moc.get(n).after(n);
    thanh.classList.remove('gon-trai', 'gon-phai');
    if (!thanh.clientWidth) return;   // trang lớp chưa hiện
    const cs = getComputedStyle(thanh);
    const rong = thanh.clientWidth - parseFloat(cs.paddingLeft) - parseFloat(cs.paddingRight);
    const khe = 12, traiItNhat = 150;
    const can = (coTrai, coPhai) => giua.offsetWidth + 2 * Math.max(coTrai ? traiItNhat : 0, coPhai ? phai?.offsetWidth || 0 : 0) + 2 * khe;
    if (can(true, true) <= rong) return;
    thanh.classList.add('gon-trai');
    if (can(false, true) <= rong) return;
    thanh.classList.add('gon-phai');
    if (!menu) return;
    for (const n of coTheDon) {
      if (giua.offsetWidth <= rong) break;
      dauMenu ? dauMenu.before(n) : menu.append(n);
    }
  }
  sapCho();
  const ro = new ResizeObserver(() => sapCho());
  ro.observe(thanh);
  ro.observe(giua);
}
if ($('#thanh-duoi')) caiThanhDuoi($('#thanh-duoi'));
