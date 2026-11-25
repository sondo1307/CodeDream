'use strict';
// Trang học sinh: phòng chờ (bắt bật cam + chia sẻ toàn màn hình) → trong lớp.
// Cam và màn hình được phát lên LiveKit nhưng không ai nhận thì máy chủ báo dừng gửi (dynacast),
// nên gần như không tốn mạng cho tới khi giáo viên bấm xem hoặc chụp kiểm tra.
// Học sinh không tự gửi dữ liệu / sửa thuộc tính: tab, giơ tay, ảnh, chat đều đi qua REST của máy chủ.

const S = LK.Track.Source;
// Màn hình phát hai lớp: lớp cao (1,5 Mbps, 10 khung/giây) khi thầy cô xem riêng / trình chiếu, lớp thấp 640×360 3 khung/giây
// cho "Hiện màn hình cả lớp" (người dạy nhận lớp thấp của mọi bạn). Không ai xem → dynacast dừng cả hai.
const TUY_CHON_MAN = { source: S.ScreenShare, simulcast: true, screenShareEncoding: { maxBitrate: 1_500_000, maxFramerate: 10 },
  screenShareSimulcastLayers: [LK.ScreenSharePresets.h360fps3] };
const lopId = new URLSearchParams(location.search).get('lop') || '';
const chuanId = (s) => String(s || '').replace(/[{}-]/g, '').toLowerCase();
const apiLop = (duoi = '') => `/api/lop/${encodeURIComponent(lopId)}${duoi}`;

let phien = null;      // kết quả POST /vao: { token, url, phong, nhomSo, ban, lop, trangThai, ... }
let room = null;       // phòng đang kết nối (null trong lúc chuyển phòng)
let tt = {};           // TrangThaiLop
let camTrack = null, manTrack = null, micTrack = null;
let giaiDoan = 'tai';  // tai | cho | lop | ket-thuc
let dangChuyen = false, canChuyenLai = false;
let tayDangGio = false;
let chat = null;
// (v3)
let lich = null;              // LichLop (GET /lich, hoặc `lich` của /vao / 423)
let khoaLop = false;          // phòng chờ: lớp đang khoá theo lịch
let henLich = null;
let sapKetThucLuc = null;     // tin sap-ket-thuc {luc} (dự phòng khi metadata chưa tới)
let bang = null, thanhBang = null;
const thuTuMan = new Map();   // trackSid màn hình người dạy → thứ tự thấy được (lấy track phát sau cùng)
let demMan = 0;
// (v6) Giám sát AI (giam-sat-ai.js): mô hình màn hình + camera chạy ngay trên máy học sinh, chỉ khi lớp bật `tt.ai.giamSat`.
let giamSatAi = null;
let daiAiThuNho = false;      // học sinh bấm ✕: dải thu thành chấm #cham-ai (không ẩn hẳn được)

// ---------- Phòng chờ ----------
async function khoiDong() {
  if (!lopId) { $('#ten-lop').textContent = 'Không rõ lớp'; $('#loi-cho').textContent = 'Đường dẫn thiếu mã lớp. Mở lớp từ trang "Lớp của tôi".'; return; }
  try {
    const [toi, ds, lichDau] = await Promise.all([api('/api/toi'), api('/api/lop'), taiLich()]);
    if (laNguoiDay(toi.vaiTro)) { location.replace('/giao-vien.html?lop=' + encodeURIComponent(lopId)); return; }
    const lop = ds.find((l) => chuanId(l.id) === chuanId(lopId));
    if (!lop) {
      $('#ten-lop').textContent = 'Không tìm thấy lớp';
      $('#loi-cho').textContent = 'Lớp này không có trong danh sách lớp online của bạn.';
      return;
    }
    $('#ten-lop').textContent = lop.ten;
    $('#ban-la').replaceChildren('Bạn: ', taoTheTag('b', {}, toi.hoTen || ''));
    document.title = lop.ten;
    giaiDoan = 'cho';
    hienBaoAiCho();
    $('#nut-cam').disabled = false;
    $('#nut-man').disabled = false;
    apLich(lichDau, false);
  } catch (err) {
    if (err.status !== 401) $('#loi-cho').textContent = err.message;
  }
}

// ---------- (v3) Lịch: khoá phòng chờ tới giờ mở lớp ----------
async function taiLich() {
  try { return await api(apiLop('/lich'), { chuyen401: false }); }
  catch { return null; }   // máy chủ cũ / lỗi: không khoá (máy chủ vẫn kiểm ở /vao)
}

function apLich(moi, baoMo = true) {
  if (!moi) { khoaLop = false; veKhoaLop(null); capNhatNutCho(); return; }
  datLechGio(moi);
  const dangKhoa = khoaLop;
  lich = moi;
  khoaLop = veKhoaLop(moi);
  capNhatNutCho();
  if (dangKhoa && !khoaLop && baoMo && giaiDoan === 'cho') thongBao('Lớp đã mở, bạn vào được rồi');
  henXemLich();
}

// Tới moLuc (theo giờ máy chủ) hoặc mỗi 60 giây thì hỏi lại lịch.
function henXemLich() {
  clearTimeout(henLich);
  if (giaiDoan !== 'cho' && giaiDoan !== 'tai') return;
  let ms = 60_000;
  const moLuc = Date.parse(lich?.moLuc || lich?.buoi?.moLuc || '');
  if (khoaLop && lich?.moCua === 'chua-mo' && Number.isFinite(moLuc)) ms = Math.min(ms, Math.max(500, moLuc - bayGio() + 300));
  henLich = setTimeout(async () => {
    if (giaiDoan !== 'cho') return;
    const moi = await taiLich();
    hienBaoAiCho();
    if (moi) apLich(moi); else henXemLich();
  }, ms);
}
// (mục 12.5) Trong lớp: quản trị bật / tắt chế độ thử giữa chừng thì dải vàng đổi theo (không đá ai ra).
setInterval(async () => {
  if (giaiDoan !== 'lop') return;
  const bat = await taiCheDoThu();
  if (bat == null) return;
  if (lich) lich.cheDoThu = bat;
  veCheDoThu(bat);
}, 60_000);
setInterval(() => {
  if (giaiDoan === 'cho' && khoaLop) capNhatDemMo(lich);
  if (giaiDoan === 'lop') { veSapKetThuc(tt.sapKetThuc || sapKetThucLuc); capNhatNhom(); }
}, 1000);

async function batCam() {
  camTrack?.stop();
  camTrack = await LK.createLocalVideoTrack({ resolution: LK.VideoPresets.h360.resolution, facingMode: 'user' });
  camTrack.attach($('#xem-cam'));
  if (giaiDoan === 'lop') camTrack.attach($('#cam-minh'));
  camTrack.on(LK.TrackEvent.Ended, () => biChan('Camera đã bị tắt hoặc rút ra. Bật lại camera để tiếp tục học.'));
}

async function batManHinh() {
  manTrack?.stop();
  const [t] = await LK.createLocalScreenTracks({
    audio: false,
    video: { displaySurface: 'monitor' },
    resolution: LK.ScreenSharePresets.h1080fps15.resolution,
    selfBrowserSurface: 'include',
    surfaceSwitching: 'exclude',
    systemAudio: 'exclude',
    contentHint: 'detail',
  });
  const mat = t.mediaStreamTrack.getSettings().displaySurface;
  // Trình duyệt không báo (Safari cũ) thì chấp nhận; báo "window"/"browser" thì bắt chọn lại.
  if (mat && mat !== 'monitor') {
    t.stop();
    throw new Error('Bạn phải chọn "Toàn màn hình" (Entire screen), không chọn một cửa sổ hay một tab.');
  }
  manTrack = t;
  manTrack.attach($('#xem-man'));
  manTrack.on(LK.TrackEvent.Ended, () => biChan('Bạn đã dừng chia sẻ màn hình. Chia sẻ lại toàn màn hình để tiếp tục học.'));
}

const conSong = (t) => t?.mediaStreamTrack?.readyState === 'live';

function capNhatNutCho() {
  $('#nut-cam').classList.toggle('xong', conSong(camTrack));
  $('#nut-man').classList.toggle('xong', conSong(manTrack));
  $('#nut-vao').disabled = giaiDoan !== 'cho' || khoaLop || !(conSong(camTrack) && conSong(manTrack));
  $('#nut-vao').textContent = khoaLop ? 'Lớp chưa mở' : 'Vào lớp';
}

async function thu(fn) {
  $('#loi-cho').textContent = '';
  try { await fn(); }
  catch (err) {
    $('#loi-cho').textContent = err.name === 'NotAllowedError'
      ? 'Bạn chưa cho phép. Bấm lại và chọn "Cho phép" (Allow).'
      : (err.message || String(err));
  }
  capNhatNutCho();
}
$('#nut-cam').onclick = () => thu(batCam);
$('#nut-man').onclick = () => thu(batManHinh);
$('#nut-vao').onclick = () => thu(vaoLop);

// ---------- Vào lớp ----------
async function vaoLop() {
  $('#nut-vao').disabled = true;
  try {
    phien = await api(apiLop('/vao'), { method: 'POST' });
    await ketNoi(null);
  } catch (err) {
    const r = room; room = null; r?.disconnect(false);
    if (err.status === 410) { ketThuc('Lớp học đã kết thúc'); return; }   // giáo viên đã kết thúc lớp
    if (err.status === 423) {   // lớp khoá theo lịch: hiện lại khối khoá, đợi tới giờ mở
      const l = err.duLieu?.lich;
      if (l) apLich(l, false); else { khoaLop = true; $('#khoa-lop').hidden = false; $('#khoa-chu').hidden = false; $('#khoa-chu').textContent = err.message; henXemLich(); }
      return;
    }
    throw err;
  }
  if (giaiDoan !== 'cho' || !room) return;   // lớp kết thúc / bị mời ra trong lúc đang kết nối
  giaiDoan = 'lop';
  clearTimeout(henLich);
  $('#buoc-cho').hidden = true;
  $('#lop').hidden = false;
  $('#tieu-de-lop').textContent = phien.lop?.ten || '';
  document.title = phien.lop?.ten || document.title;
  camTrack.attach($('#cam-minh'));
  chat = taoKhungChat($('#ds-tin'), phien.ban?.danhTinh);
  taiChat();
  if (!oNhom()) bang?.tai();
  capNhatThanh();
  capNhatChat();
  capNhatNutAmThanh();
  capNhatAi();
  // Trạng thái lớp lúc kết nối xong có thể đã đổi nhóm (lỡ tin chuyen-phong khi chưa vào hẳn): kiểm lại.
  if (nhomCuaToi(tt) !== (phien.nhomSo ?? null)) chuyenPhong();
}

async function taiChat() {
  try { chat?.themNhieu(await api(apiLop('/chat'))); } catch { /* không có lịch sử cũng được */ }
}

// Kết nối phòng theo `phien`, phát lại cam + màn hình (+ mic nếu truyền vào track mic đang bật).
async function ketNoi(micCu) {
  const r = new LK.Room({ adaptiveStream: true, dynacast: true, disconnectOnPageLeave: true, stopLocalTrackOnUnpublish: false });
  room = r;
  ganSuKien(r);
  if (phien.lich) { datLechGio(phien.lich); lich = phien.lich; }
  veCheDoThu(!!lich?.cheDoThu);
  if (!bang) taoBang();
  apTrangThai(phien.trangThai || {});
  await r.connect(phien.url, phien.token, { autoSubscribe: false });
  if (r !== room) { r.disconnect(false); return; }   // đã kết thúc / rời lớp trong lúc kết nối
  if (r.metadata) apTrangThai(docTrangThai(r.metadata));
  capNhatQuyenXem();   // đặt quyền trước khi phát để không lộ cam / màn hình
  const lp = r.localParticipant;
  quenChatLuongCu(camTrack);
  quenChatLuongCu(manTrack);
  if (conSong(camTrack)) await lp.publishTrack(camTrack, { source: S.Camera, simulcast: true, videoSimulcastLayers: [LK.VideoPresets.h180] });
  if (conSong(manTrack)) await lp.publishTrack(manTrack, TUY_CHON_MAN);
  if (micCu && conSong(micCu) && !tt.khoaMic) await lp.publishTrack(micCu, { source: S.Microphone });
  else micCu?.stop();
  capNhatQuyenXem();
  baoTrangThai({ tab: document.hidden ? 'an' : 'hien', tay: tayDangGio });
  for (const p of r.remoteParticipants.values()) {
    for (const pub of p.trackPublications.values()) ghiThuTuMan(p, pub);
    nhanTuNguoi(p);
  }
  veKhung();
  capNhatThanh();
  capNhatNutAmThanh();
  // (v3) Báo đã vào phòng để máy chủ điểm danh; lỗi bỏ qua (máy chủ còn tự quét người trong phòng).
  api(apiLop('/da-vao'), { method: 'POST', chuyen401: false }).catch(() => {});
  if (giaiDoan === 'lop' && !oNhom()) bang?.tai();
}

// Trình duyệt chặn tự phát tiếng khi chưa bấm gì trên trang: hiện nút để học sinh bấm bật âm thanh.
function capNhatNutAmThanh() {
  $('#bat-am-thanh').hidden = !room || room.canPlaybackAudio;
}
$('#bat-am-thanh').onclick = async () => {
  try { await room?.startAudio(); } catch (err) { thongBao('Không bật được âm thanh: ' + err.message, 'loi'); }
  capNhatNutAmThanh();
};

const oNhom = () => phien?.nhomSo != null;

// Người dạy xem được mọi track; học sinh khác: chỉ mic (phòng chính) hoặc mic + cam (phòng nhóm);
// người khác (egress ghi hình…): chỉ mic. Màn hình chỉ người dạy xem.
function capNhatQuyenXem() {
  const r = room;
  if (!r || r.state !== LK.ConnectionState.Connected) return;
  const lp = r.localParticipant;
  const micSid = lp.getTrackPublication(S.Microphone)?.trackSid;
  const camSid = lp.getTrackPublication(S.Camera)?.trackSid;
  // (v3) Đang được trình chiếu ở phòng chính: mở track màn hình cho mọi người (kể cả egress ghi hình).
  const manSid = dangDuocChieu() ? lp.getTrackPublication(S.ScreenShare)?.trackSid : null;
  const quyen = [...r.remoteParticipants.values()].map((p) => laGiaoVien(p)
    ? { participantIdentity: p.identity, allowAll: true }
    : { participantIdentity: p.identity, allowAll: false, allowedTrackSids: [micSid, laHocVien(p) && oNhom() ? camSid : null, manSid].filter(Boolean) });
  lp.setTrackSubscriptionPermissions(false, quyen);
}

const banLa = () => phien?.ban?.danhTinh || '';
const dangDuocChieu = () => !oNhom() && !!banLa() && tt.trinhChieu?.danhTinh === banLa();

// Nhận: mọi track của người dạy; mic của học sinh khác (+ cam khi ở phòng nhóm);
// (v3) + màn hình của học sinh đang được trình chiếu (chỉ ở phòng chính).
function nhanTuNguoi(p) { for (const pub of p.trackPublications.values()) chonNhan(p, pub); }
function chonNhan(p, pub) {
  const chieu = !oNhom() && pub.source === S.ScreenShare && tt.trinhChieu?.danhTinh === p.identity;
  const can = laGiaoVien(p) || (laHocVien(p) && (pub.source === S.Microphone || (oNhom() && pub.source === S.Camera) || chieu));
  if (pub.isDesired !== can) pub.setSubscribed(can);
}
function ghiThuTuMan(p, pub) {
  if (laGiaoVien(p) && pub.source === S.ScreenShare && pub.trackSid && !thuTuMan.has(pub.trackSid)) thuTuMan.set(pub.trackSid, ++demMan);
}

function ganSuKien(r) {
  const E = LK.RoomEvent;
  const day = (fn) => (...a) => { if (r === room) fn(...a); };   // bỏ sự kiện của phòng cũ
  r.on(E.ParticipantConnected, day((p) => { capNhatQuyenXem(); nhanTuNguoi(p); veKhung(); }))
   .on(E.ParticipantDisconnected, day(() => { capNhatQuyenXem(); veKhung(); }))
   .on(E.TrackPublished, day((pub, p) => { ghiThuTuMan(p, pub); chonNhan(p, pub); veKhung(); }))
   .on(E.TrackUnpublished, day(() => veKhung()))
   .on(E.TrackSubscribed, day((track) => {
     if (track.kind === 'audio') $('#am-thanh').append(track.attach());
     else veKhung();
   }))
   .on(E.TrackUnsubscribed, day((track) => { goTrack(track); veKhung(); }))
   .on(E.TrackMuted, day((pub, p) => (p === r.localParticipant ? capNhatThanh() : veKhung())))
   .on(E.TrackUnmuted, day((pub, p) => (p === r.localParticipant ? capNhatThanh() : veKhung())))
   .on(E.LocalTrackPublished, day((pub) => {
     if (pub.source === S.Microphone) micTrack = pub.track;
     capNhatQuyenXem(); capNhatThanh();
   }))
   .on(E.LocalTrackUnpublished, day(() => capNhatThanh()))
   .on(E.ParticipantAttributesChanged, day((doi, p) => {
     if (p !== r.localParticipant) return;
     if ('tay' in doi) tayDangGio = doi.tay === '1';
     capNhatThanh();
   }))
   .on(E.RoomMetadataChanged, day((m) => apTrangThai(docTrangThai(m))))
   .on(E.ActiveSpeakersChanged, day(() => { if (!oNhom()) veKhung(); }))
   .on(E.AudioPlaybackStatusChanged, day(() => capNhatNutAmThanh()))
   .on(E.DataReceived, day((payload, p, _kind, topic) => {
     if (p && !laGiaoVien(p)) return;   // chỉ làm theo máy chủ (không người gửi) hoặc người dạy
     const tin = giaiMa(payload) || {};
     if (topic === 'kiem-tra') guiAnhKiemTra(tin);
     else if (topic === 'moi-mic') { if (!tt.khoaMic) $('#hop-moi-mic').hidden = false; }
     else if (topic === 'chuyen-phong') chuyenPhong();
     else if (topic === 'chat') chat?.them(tin);
     else if (topic === 'ket-thuc') ketThuc(tin.tuDong ? 'Lớp học đã kết thúc (hết giờ học)' : 'Lớp học đã kết thúc');
     else if (topic === 'sap-ket-thuc') { sapKetThucLuc = tin.luc || null; veSapKetThuc(tt.sapKetThuc || sapKetThucLuc); }
     else if (topic === 'bang') bang?.nhanTin(tin);
     else if (topic === 'moi-ra') ketThuc('Giáo viên đã mời bạn ra khỏi lớp. Nhờ giáo viên cho vào lại nhé.');
   }))
   // Kết nối lại phòng (mục 15.3): tin bang / trạng thái có thể đã lỡ → tải lại bảng, đặt lại quyền xem.
   .on(E.Reconnected, day(() => {
     if (r !== room) return;
     capNhatQuyenXem();
     if (r.metadata) apTrangThai(docTrangThai(r.metadata));
     if (giaiDoan === 'lop' && !oNhom()) bang?.tai();
     veKhung();
   }))
   .on(E.Disconnected, (lyDo) => { if (r === room && !dangChuyen) xuLyNgat(lyDo); });
}

function xuLyNgat(lyDo) {
  if (giaiDoan !== 'lop') return;
  const R = LK.DisconnectReason;
  // Nhóm kết thúc (phòng nhóm bị xoá) hoặc bị gỡ khỏi phòng: hỏi lại máy chủ. Bị mời ra thì /vao trả 403 kèm lời,
  // lớp đã kết thúc (lỡ tin ket-thuc) thì /vao trả 410 → chuyenPhong hiện "Lớp học đã kết thúc", không vào lại phòng trống.
  if ((lyDo === R.ROOM_DELETED && oNhom()) || lyDo === R.PARTICIPANT_REMOVED) { chuyenPhong(lyDo); return; }
  if (lyDo === R.ROOM_DELETED) ketThuc('Lớp học đã kết thúc');
  else if (lyDo === R.DUPLICATE_IDENTITY) ketThuc('Bạn đã vào lớp ở một tab hoặc máy khác', 'Tab này đã bị ngắt.', true);
  else ketThuc('Mất kết nối với lớp học', 'Kiểm tra mạng rồi bấm "Vào lại".', true);
}

// Máy chủ báo chuyển phòng (chia nhóm / gom về): lấy mã mới rồi kết nối phòng mới, giữ nguyên track.
async function chuyenPhong(lyDoNgat) {
  if (giaiDoan !== 'lop') return;
  if (dangChuyen) { canChuyenLai = true; return; }
  dangChuyen = true;
  $('#dang-chuyen-chu').textContent = '';
  $('#dang-chuyen').hidden = false;
  const phongCu = phien?.phong;
  let lan = 0;
  // Phòng đang ở vẫn lệch nhóm theo trạng thái lớp (đổi nhóm trong lúc chuyển) thì chuyển lại, tối đa vài lần.
  const lechNhom = () => ++lan < 4 && nhomCuaToi(tt) !== (phien.nhomSo ?? null);
  try {
    do {
      canChuyenLai = false;
      const moi = await api(apiLop('/vao'), { method: 'POST' });
      if (giaiDoan !== 'lop') return;   // ket-thuc / moi-ra tới trong lúc chờ
      const cu = room;
      // Vẫn đúng phòng và còn kết nối thì thôi.
      if (moi.phong === phien.phong && cu?.state === LK.ConnectionState.Connected) { apTrangThai(moi.trangThai || tt); continue; }
      const micPub = cu?.localParticipant.getTrackPublication(S.Microphone);
      const micCu = micPub?.track || micTrack;
      const micBat = !!micCu && !micCu.isMuted && conSong(micCu);
      // Track của phòng cũ: sự kiện TrackUnsubscribed lúc ngắt bị bỏ (room đã khác) nên tự gỡ <audio>/<video>.
      const trackCu = cu ? [...cu.remoteParticipants.values()].flatMap((p) => [...p.trackPublications.values()].map((pub) => pub.track)).filter(Boolean) : [];
      room = null;
      if (cu) await cu.disconnect(false);
      trackCu.forEach(goTrack);
      $('#am-thanh').replaceChildren();
      micTrack = null;
      phien = moi;
      await ketNoi(micBat ? micCu : (micCu?.stop(), null));
      if (giaiDoan !== 'lop') return;
    } while (canChuyenLai || lechNhom());
    taiChat();
    if (phien.phong !== phongCu) thongBao(oNhom() ? `Bạn đã vào ${tenNhom(tt, phien.nhomSo)}` : 'Bạn đã về lớp chính');
  } catch (err) {
    if (err.status === 401) return;
    if (err.status === 410) ketThuc('Lớp học đã kết thúc');
    else if (err.status === 403) ketThuc(err.message);
    else if (lyDoNgat === LK.DisconnectReason.PARTICIPANT_REMOVED) ketThuc('Giáo viên đã mời bạn ra khỏi lớp');
    else ketThuc('Không vào được phòng mới', err.message, true);
  } finally {
    dangChuyen = false;
    $('#dang-chuyen').hidden = true;
  }
}

// Nhóm của mình theo trạng thái lớp (null = phòng chính). Lệch với phòng đang ở thì tự chuyển (phòng khi lỡ tin chuyen-phong).
function nhomCuaToi(t) {
  const ban = phien?.ban?.danhTinh;
  return t?.nhom?.ds?.find((n) => (n.hocVien || []).includes(ban))?.so ?? null;
}

function apTrangThai(moi) {
  const cu = tt;
  tt = moi || {};
  if (giaiDoan === 'lop') {
    if (!!cu.khoaMic !== !!tt.khoaMic) thongBao(tt.khoaMic ? 'Giáo viên đã khoá mic cả lớp' : 'Giáo viên đã mở khoá mic');
    if (cu.cheDoChat && cu.cheDoChat !== tt.cheDoChat)
      thongBao(tt.cheDoChat === 'tat' ? 'Giáo viên đã tắt chat' : tt.cheDoChat === 'chi-gv' ? 'Chat: chỉ gửi được cho giáo viên' : 'Chat: gửi được cả lớp');
    if (!cu.ghiHinh && tt.ghiHinh) thongBao(tt.ghiTuDong ? 'Lớp học đang được tự động ghi hình' : 'Giáo viên bắt đầu ghi hình buổi học');
    const chieuCu = cu.trinhChieu?.danhTinh || null, chieuMoi = tt.trinhChieu?.danhTinh || null;
    if (chieuCu !== chieuMoi) {
      if (chieuMoi && chieuMoi === banLa()) thongBao('Giáo viên đang trình chiếu màn hình của bạn cho cả lớp');
      capNhatQuyenXem();
      for (const p of room?.remoteParticipants.values() || []) nhanTuNguoi(p);
    }
    if (!!cu.bang?.hien !== !!tt.bang?.hien && tt.bang?.hien && !oNhom()) bang?.tai();
    if (!dangChuyen && room?.state === LK.ConnectionState.Connected && nhomCuaToi(tt) !== (phien.nhomSo ?? null)) chuyenPhong();
  }
  if (tt.khoaMic && room?.localParticipant.isMicrophoneEnabled) room.localParticipant.setMicrophoneEnabled(false).catch(() => {});
  if (tt.khoaMic) $('#hop-moi-mic').hidden = true;
  if (tt.sapKetThuc) sapKetThucLuc = null;
  capNhatThanh();
  capNhatChat();
  veKhung();
  capNhatAi();
}

// ---------- (v4) Giám sát AI ----------
// Phòng chờ: hiện #bao-ai khi lớp bật giám sát (GET /ai/cau-hinh gọi được cả khi lớp đang khoá).
async function hienBaoAiCho() {
  if (giaiDoan !== 'cho' || typeof lopBatGiamSatAi !== 'function') return;
  const bat = await lopBatGiamSatAi(apiLop);
  if (giaiDoan === 'cho') $('#bao-ai').hidden = !bat;
}
// Trong lớp: dải #dai-ai (thu được thành chấm #cham-ai) + bật / tắt vòng lấy mẫu theo `tt.ai.giamSat`.
// Chuyển phòng (nhóm) không dừng vòng: metadata phòng nhóm cũng mang `ai`.
function capNhatAi() {
  const bat = giaiDoan === 'lop' && !!tt.ai?.giamSat;
  $('#dai-ai').hidden = !bat || daiAiThuNho;
  $('#cham-ai').hidden = !bat || !daiAiThuNho;
  if (typeof taoGiamSatAi !== 'function') return;
  if (bat) {
    giamSatAi ??= taoGiamSatAi({ apiLop, layManTrack: () => manTrack, layCamTrack: () => camTrack, chupKhung, baoTinhTrang: hienTinhTrangAi });
    giamSatAi.batDau();
  } else giamSatAi?.dung();
}
// (v6, mục 41.5) Trạng thái máy trên `title` của #cham-ai (không hiện nhãn AI cho học sinh).
const CHU_BAO_AI = 'Lớp có bật giám sát AI (camera và màn hình)';
const CHU_TINH_TRANG_AI = {
  'dang-tai': 'Đang tải mô hình AI (lần đầu khoảng 45 MB)…',
  nhe: 'AI chạy chế độ nhẹ vì máy hơi chậm',
  'may-yeu': 'Máy bạn chưa đủ mạnh nên AI màn hình đã tắt',
  'khong-ho-tro': 'Trình duyệt này chưa chạy được AI màn hình',
};
function hienTinhTrangAi({ man, lyDo }) {
  const phu = CHU_TINH_TRANG_AI[man === 'tat' ? lyDo : man];
  const chu = phu ? `${CHU_BAO_AI} — ${phu}` : CHU_BAO_AI;
  const cham = $('#cham-ai');
  cham.title = chu;
  cham.setAttribute('aria-label', chu);
}
$('#thu-dai-ai').onclick = () => { daiAiThuNho = true; capNhatAi(); };
const moRongDaiAi = () => { daiAiThuNho = false; capNhatAi(); };
$('#cham-ai').onclick = moRongDaiAi;
$('#cham-ai').onkeydown = (e) => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); moRongDaiAi(); } };

// ---------- Vẽ ----------
function videoDangPhat(p, nguon) {
  const pub = p.getTrackPublication(nguon);
  return pub?.track && !pub.isMuted ? pub.track : null;
}

// (v3) Bảng trắng: học sinh chỉ vẽ khi thầy cô bật bảng + cho học sinh vẽ, và đang ở phòng chính.
const hsDuocVe = () => giaiDoan === 'lop' && !oNhom() && !!tt.bang?.hien && !!tt.bang?.hocSinhVe;
function taoBang() {
  bang = taoBangTrang({ apiLop, banDanhTinh: banLa, coTheVe: hsDuocVe });
  thanhBang = taoThanhBang(bang, { nguoiDay: false, apiLop, id: 'thanh-bang-hs' });
  $('#thanh-bang-hs-cho').replaceChildren(thanhBang.el);
}

const cho = (chu) => taoTheTag('p', { class: 'cho-gv' }, chu);
let chuChoCu = null;   // giữ nguyên phần tử chữ chờ nếu chữ không đổi
function chuCho(chu) {
  if (chuChoCu?.textContent !== chu) chuChoCu = cho(chu);
  return chuChoCu;
}

// Sân khấu phòng chính (mục 16.1): màn hình học sinh được trình chiếu > màn hình người dạy (phát sau cùng)
// > bảng trắng (khi hiện) > cam người dạy (người đang nói, không thì người đầu tiên có cam) > chữ chờ.
function chonSanKhau(gvs) {
  const r = room;
  const tc = tt.trinhChieu;
  if (tc?.danhTinh) {
    if (tc.danhTinh === banLa()) return { noiDung: 'trinh-chieu', track: conSong(manTrack) ? manTrack : null, chu: 'Màn hình của bạn' };
    const p = r.remoteParticipants.get(tc.danhTinh);
    const t = p && videoDangPhat(p, S.ScreenShare);
    return { noiDung: 'trinh-chieu', track: t, chu: `Đang tải màn hình của ${tc.hoTen || p?.name || 'bạn học'}…` };
  }
  let manGv = null, thuTu = -1;
  for (const p of gvs) {
    const pub = p.getTrackPublication(S.ScreenShare);
    const t = videoDangPhat(p, S.ScreenShare);
    const n = thuTuMan.get(pub?.trackSid) ?? 0;
    if (t && n >= thuTu) { manGv = t; thuTu = n; }
  }
  if (manGv) return { noiDung: 'man-hinh-gv', track: manGv };
  if (tt.bang?.hien && bang) return { noiDung: 'bang' };
  const coCam = gvs.filter((p) => videoDangPhat(p, S.Camera));
  const dangNoi = (r.activeSpeakers || []).find((p) => laGiaoVien(p) && coCam.includes(p));
  const gvCam = dangNoi || coCam[0];
  if (gvCam) return { noiDung: 'cam-gv', track: videoDangPhat(gvCam, S.Camera) };
  return { noiDung: 'cho', chu: gvs.length ? `${gvs[0].name} chưa bật camera` : 'Đang chờ giáo viên…' };
}

function veKhung() {
  const r = room;
  if (!r || giaiDoan === 'tai') return;
  const khung = $('#khung-chinh');
  const nguoi = [...r.remoteParticipants.values()];
  const gvs = nguoi.filter(laGiaoVien);
  const coCam = gvs.filter((p) => videoDangPhat(p, S.Camera));
  const camGv = coCam.length ? videoDangPhat(coCam[0], S.Camera) : null;
  let noiDung;

  if (oNhom()) {
    // Phòng nhóm: lưới cam các bạn cùng nhóm (+ người dạy đang đứng ở nhóm này, hiện màn hình nếu đang chia sẻ).
    // Người dạy kết nối sẵn mọi phòng nhóm nhưng chỉ phát ở phòng đang đứng: không phát gì = chỉ ghé qua, không hiện ô.
    noiDung = 'nhom';
    khung.className = 'khung-chinh luoi-nhom';
    const gvDung = gvs.filter((p) => p.trackPublications.size > 0);
    const o = [...gvDung, ...nguoi.filter(laHocVien)].map((p) => {
      const t = laGiaoVien(p) ? (videoDangPhat(p, S.ScreenShare) || videoDangPhat(p, S.Camera)) : videoDangPhat(p, S.Camera);
      return taoTheTag('div', { class: 'o-xem' + (laGiaoVien(p) ? ' gv' : '') },
        t ? videoCua(t) : taoTheTag('div', { class: 'chua-chup' }, 'Chưa bật camera'),
        taoTheTag('span', {}, (laGiaoVien(p) ? 'GV · ' : '') + (p.name || '')));
    });
    thayCon(khung, o.length ? o : [cho('Chưa có bạn nào khác trong nhóm')]);
  } else {
    const sk = chonSanKhau(gvs);
    noiDung = sk.noiDung;
    khung.className = 'khung-chinh';
    if (sk.noiDung === 'bang') datCon(khung, bang.vung);
    else datCon(khung, sk.track ? videoCua(sk.track) : chuCho(sk.chu || ''));
    // Cam người dạy đang ở sân khấu: đổi sang cam của đúng người đó cho ô bên.
  }
  khung.dataset.noiDung = noiDung;
  $('#o-cam-gv').hidden = oNhom() || noiDung === 'cam-gv';
  $('#toan-man-hs').hidden = !['man-hinh-gv', 'trinh-chieu', 'cam-gv'].includes(noiDung) || !khung.querySelector('video');
  const v = $('#cam-gv');
  if (camGv && !oNhom()) { if (!camGv.attachedElements.includes(v)) camGv.attach(v); }
  else if (v.srcObject) v.srcObject = null;
  const duocVe = hsDuocVe() && noiDung === 'bang';
  // Tắt "Cho học sinh vẽ" mà em còn nét trên bảng: vẫn hoàn tác được (mục 15.2), chỉ hiện nút Hoàn tác.
  const chiHoanTac = !duocVe && giaiDoan === 'lop' && !oNhom() && noiDung === 'bang' && !!bang?.coNetCuaToi;
  $('#thanh-bang-hs-cho').hidden = !(duocVe || chiHoanTac);
  thanhBang?.el.classList.toggle('chi-hoan-tac', chiHoanTac);
  bang?.capNhatVe();
  $('#dang-duoc-chieu').hidden = !dangDuocChieu();
}

$('#toan-man-hs').onclick = () => batTatToanMan($('#khung-chinh'));
$('#khung-chinh').addEventListener('dblclick', (e) => { if (e.target.tagName === 'VIDEO') batTatToanMan($('#khung-chinh')); });

function capNhatThanh() {
  if (giaiDoan !== 'lop' && giaiDoan !== 'cho') return;
  const lp = room?.localParticipant;
  const micBat = !!lp?.isMicrophoneEnabled;
  const nut = $('#nut-mic');
  nut.textContent = tt.khoaMic ? 'Mic bị khoá' : micBat ? 'Tắt mic' : 'Bật mic';
  nut.classList.toggle('khoa', !!tt.khoaMic);
  nut.disabled = !!tt.khoaMic || !lp;
  nut.classList.toggle('bat', micBat);
  $('#nut-tay').classList.toggle('bat', tayDangGio);
  $('#nut-tay').textContent = tayDangGio ? 'Hạ tay' : 'Giơ tay';
  $('#tt-cam').classList.toggle('ok', conSong(camTrack));
  $('#tt-man').classList.toggle('ok', conSong(manTrack));
  $('#tt-ghi').hidden = !tt.ghiHinh;
  $('#tt-ghi').textContent = tt.ghiTuDong ? 'Đang ghi hình (tự động)' : 'Đang ghi hình';
  // (v3) Giờ học theo QLĐT, học sinh đang được trình chiếu, lớp sắp tự kết thúc.
  $('#tt-buoi').textContent = tt.buoi?.nhan ? 'Buổi học: ' + tt.buoi.nhan : '';
  $('#tt-buoi').hidden = !tt.buoi?.nhan;
  const tc = tt.trinhChieu;
  $('#tt-trinh-chieu').textContent = tc ? `📽 Đang trình chiếu: ${tc.danhTinh === banLa() ? 'Bạn' : (tc.hoTen || '')}` : '';
  $('#tt-trinh-chieu').hidden = !tc || oNhom();
  veSapKetThuc(tt.sapKetThuc || sapKetThucLuc);
  capNhatNhom();
}

function capNhatNhom() {
  const e = $('#tt-nhom');
  if (!oNhom()) { e.hidden = true; return; }
  const con = demNguoc(tt.nhom?.hetLuc);
  e.textContent = tenNhom(tt, phien.nhomSo) + (con ? ` · còn ${con}` : '');
  e.hidden = false;
}

// ---------- Chat ----------
function capNhatChat() {
  const che = tt.cheDoChat || 'ca-lop';
  const o = $('#o-nhap');
  o.disabled = che === 'tat';
  $('#nut-gui').disabled = che === 'tat';
  o.placeholder = che === 'tat' ? 'Giáo viên đã tắt chat' : che === 'chi-gv' ? 'Gửi cho giáo viên' : 'Gửi cả lớp';
}

$('#f-chat').addEventListener('submit', async (e) => {
  e.preventDefault();
  const o = $('#o-nhap');
  const noiDung = o.value.trim();
  if (!noiDung) return;
  $('#nut-gui').disabled = true;
  try {
    const tin = await api(apiLop('/chat'), { method: 'POST', body: { noiDung } });
    chat?.them(tin);
    o.value = '';
  } catch (err) { thongBao(err.message, 'loi'); }
  capNhatChat();
  o.focus();
});

// ---------- Nút trong lớp ----------
function baoTrangThai(body) {
  return api(apiLop('/trang-thai'), { method: 'POST', body }).catch(() => {});
}

$('#nut-mic').onclick = async () => {
  if (tt.khoaMic || !room) return;
  try { await room.localParticipant.setMicrophoneEnabled(!room.localParticipant.isMicrophoneEnabled); }
  catch (err) { thongBao('Không bật được mic: ' + err.message, 'loi'); }
  capNhatThanh();
};
$('#nut-tay').onclick = async () => {
  const moi = !tayDangGio;
  tayDangGio = moi;
  capNhatThanh();
  try { await api(apiLop('/trang-thai'), { method: 'POST', body: { tay: moi } }); }
  catch (err) { tayDangGio = !moi; capNhatThanh(); thongBao(err.message, 'loi'); }
};
// Nút Chat ở góc phải thanh dưới: thu / mở khung chat (cam giáo viên và cam của mình vẫn ở cột phải).
$('#nut-ben-chat').onclick = () => {
  const an = $('#lop').classList.toggle('an-chat');
  $('#nut-ben-chat').classList.toggle('dang', !an);
  $('#nut-ben-chat').setAttribute('aria-pressed', String(!an));
};
$('#nut-roi').onclick = () => {
  giaiDoan = 'ket-thuc';
  giamSatAi?.dung();
  const r = room; room = null;
  r?.disconnect();
  dungTrack();
  location.href = '/';
};
$('#nhan-mic').onclick = async () => {
  $('#hop-moi-mic').hidden = true;
  try { await room?.localParticipant.setMicrophoneEnabled(true); } catch (err) { thongBao('Không bật được mic: ' + err.message, 'loi'); }
  capNhatThanh();
};
$('#tu-choi-mic').onclick = () => { $('#hop-moi-mic').hidden = true; };

// Chuyển tab / thu nhỏ trình duyệt: báo cho giáo viên.
document.addEventListener('visibilitychange', () => {
  if (giaiDoan === 'lop' && !dangChuyen) baoTrangThai({ tab: document.hidden ? 'an' : 'hien' });
});

function dungTrack() {
  camTrack?.stop(); manTrack?.stop(); micTrack?.stop();
  room?.localParticipant.getTrackPublication(S.Microphone)?.track?.stop();
}

function ketThuc(chu, phu = '', choVaoLai = false) {
  if (giaiDoan === 'ket-thuc') return;
  giaiDoan = 'ket-thuc';
  giamSatAi?.dung();
  $('#dai-ai').hidden = true;
  $('#cham-ai').hidden = true;
  dungTrack();
  const r = room; room = null;
  r?.disconnect();
  $('#chan').hidden = true;
  $('#hop-moi-mic').hidden = true;
  $('#ket-thuc-chu').textContent = chu;
  $('#ket-thuc-phu').textContent = phu;
  if (choVaoLai) $('#ket-thuc-phu').after(taoTheTag('p', {}, taoTheTag('button', { type: 'button', class: 'chinh', onclick: () => location.reload() }, 'Vào lại')));
  $('#ket-thuc').hidden = false;
}

// ---------- Tắt cam / dừng chia sẻ giữa giờ ----------
async function biChan(lyDo) {
  if (giaiDoan !== 'lop') { capNhatNutCho(); return; }
  $('#ly-do-chan').textContent = lyDo;
  $('#chan').hidden = false;
  capNhatThanh();
  // Gỡ track đã chết để giáo viên thấy ngay trạng thái "không có".
  const lp = room?.localParticipant;
  if (!lp) return;
  for (const pub of lp.trackPublications.values())
    if (pub.track && pub.track.mediaStreamTrack.readyState === 'ended') await lp.unpublishTrack(pub.track).catch(() => {});
}

$('#nut-bat-lai').onclick = async () => {
  try {
    const lp = room?.localParticipant;
    if (!conSong(camTrack)) {
      await batCam();
      if (lp) await lp.publishTrack(camTrack, { source: S.Camera, simulcast: true, videoSimulcastLayers: [LK.VideoPresets.h180] });
    }
    if (!conSong(manTrack)) {
      await batManHinh();
      if (lp) await lp.publishTrack(manTrack, TUY_CHON_MAN);
    }
    $('#chan').hidden = true;
    capNhatQuyenXem();
    capNhatThanh();
  } catch (err) {
    $('#ly-do-chan').textContent = err.name === 'NotAllowedError' ? 'Bạn chưa cho phép. Bấm "Bật lại" và chọn Cho phép.' : err.message;
  }
};

// ---------- Kiểm tra đột xuất: chụp một khung hình rồi gửi về máy chủ ----------
const HET_GIO_CHUP = 4000;
// Chờ tối đa tới hạn `han` (Date.now()); quá hạn thì báo lỗi (tab ẩn có thể làm grabFrame / play() treo mãi).
function trongHan(viecLam, han) {
  let hen;
  return Promise.race([viecLam, new Promise((_, loi) => { hen = setTimeout(() => loi(new Error('hết thời gian chụp (tab ẩn?)')), Math.max(0, han - Date.now())); })])
    .finally(() => clearTimeout(hen));
}

// chatLuong: chất lượng JPEG (0,72 cho ảnh kiểm tra; vòng giám sát AI dùng `chatLuongAnh` của cấu hình).
async function chupKhung(track, rongToiDa, chatLuong = 0.72) {
  const mst = track.mediaStreamTrack;
  const han = Date.now() + HET_GIO_CHUP;
  let nguon = null, v = null;
  try {
    if ('ImageCapture' in window) {
      // grabFrame vẫn chạy khi tab đang ẩn (học sinh chuyển sang việc khác).
      try { nguon = await trongHan(new ImageCapture(mst).grabFrame(), han); } catch { nguon = null; }
    }
    if (!nguon) {
      v = taoTheTag('video', { playsinline: true });
      v.muted = true;
      v.srcObject = new MediaStream([mst]);
      await trongHan((async () => {
        await v.play();
        if (v.readyState < 2) await new Promise((ok) => v.addEventListener('loadeddata', ok, { once: true }));
      })(), han);
      nguon = v;
    }
    const w0 = nguon.width || nguon.videoWidth, h0 = nguon.height || nguon.videoHeight;
    const tiLe = Math.min(1, rongToiDa / w0);
    const c = taoTheTag('canvas');
    c.width = Math.round(w0 * tiLe); c.height = Math.round(h0 * tiLe);
    c.getContext('2d').drawImage(nguon, 0, 0, c.width, c.height);   // không lật: ảnh kiểm tra đúng chiều
    return await trongHan(new Promise((ok, loi) => c.toBlob((b) => (b ? ok(b) : loi(new Error('không tạo được ảnh'))), 'image/jpeg', chatLuong)), han + HET_GIO_CHUP);
  } finally {
    if (nguon && nguon !== v) nguon.close?.();
    if (v) { v.pause(); v.srcObject = null; }
  }
}

// Màn hình và cam chụp độc lập: một cái treo / lỗi không chặn cái kia.
function guiAnhKiemTra(tin) {
  const yc = tin?.yc ?? '';
  return Promise.allSettled(['man-hinh', 'cam'].map((loai) => guiMotAnh(loai, yc)));
}

async function guiMotAnh(loai, yc) {
  const tab = document.hidden ? 'an' : 'hien';
  const track = loai === 'cam' ? camTrack : manTrack;
  let loi = null;
  if (conSong(track)) {
    try {
      const anh = await chupKhung(track, loai === 'cam' ? 480 : 1600);
      const qs = new URLSearchParams({ loai, yc: String(yc), tab });
      const r = await fetch(apiLop('/anh?' + qs), { method: 'POST', body: anh, headers: { 'Content-Type': 'image/jpeg', 'X-Requested-With': 'hoc-online' } });
      if (!r.ok) {
        let tieuDe = '';
        try { tieuDe = (await r.json()).title || ''; } catch { /* không phải JSON */ }
        throw new Error(tieuDe || 'máy chủ trả ' + r.status);
      }
    } catch (err) { loi = String(err.message || err); }
  } else loi = loai === 'cam' ? 'camera đang tắt' : 'không chia sẻ màn hình';
  if (loi) await api(apiLop('/anh-loi'), { method: 'POST', body: { loai, loi, yc, tab } }).catch(() => {});
}

khoiDong();
