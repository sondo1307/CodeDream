'use strict';
// Trang người dạy. Kết nối phòng chính và mọi phòng nhóm cùng lúc (mỗi phòng một Room, autoSubscribe:false);
// cam / mic / màn hình của mình chỉ phát ở "phòng đang đứng" (tab), đổi tab thì chuyển track sang phòng mới.
// Mặc định KHÔNG nhận video của học sinh (chỉ nghe mic ở phòng đang đứng). Kiểm tra đột xuất bằng:
//   📸 Chụp: học sinh gửi về một ảnh màn hình + một ảnh cam (nhẹ, lưu lại làm bằng chứng)
//   🖥 / 📷 Xem trực tiếp: nhận luồng video của một học sinh (ở phòng nào cũng được) và phát NGAY TRONG THẺ của học sinh đó
//   (ô ảnh), cho tới khi đóng; bấm vào video trong thẻ để phóng to (#hop-xem). "Hiện cam / màn hình cả lớp" (menu Thêm): mọi thẻ
//   phát cam / màn hình của học sinh ở lớp chất lượng thấp. Bật cả hai: màn hình to trong ô, cam nhỏ ở góc.

const S = LK.Track.Source;
const DA_NOI = LK.ConnectionState.Connected;
const lopId = new URLSearchParams(location.search).get('lop') || '';
const apiLop = (duoi = '') => `/api/lop/${encodeURIComponent(lopId)}${duoi}`;

let lop = null, ban = null;      // từ POST /vao
let tt = {}, ttJson = '';        // TrangThaiLop (lấy từ metadata phòng chính)
const phongs = new Map();        // 'chinh' | '1' | '2'… → { key, room, daNoi, dangRoi }
let phongDung = null;            // khoá phòng đang đứng
let ketThucRoi = false;
const hv = new Map();            // danh tính → { danhTinh, hoTen, truong, biMoiRa, the, anh, tabAnTu }
let dangXem = null;              // phóng to (#hop-xem): { danhTinh, nguon, track, el }
const xemThe = new Map();        // danh tính → nguồn đang xem trực tiếp trong thẻ (S.Camera | S.ScreenShare)
const CHO_CHUYEN_PHONG_MS = 5000; // học sinh rời một phòng mà sau ngần này chưa ở phòng nào = đã rời lớp
const anhDaLuu = new Set();      // tên ảnh kiểm tra đã lưu vào thư mục lớp (trong phiên này)
const minh = { cam: null, mic: null, man: [] };   // track của mình (tự quản lý để chuyển phòng không phải xin quyền lại)
const anhDaNhan = new Set();
let chat = null, chuaDoc = 0;
// (v3)
let lich = null;                 // LichLop lúc vào (hoặc của 423)
let vaiTroMinh = '';             // vaiTro của /vao (quan-tri | thay-co)
let henVao = null, dangVao = false;
let sapKetThucLuc = null;        // tin sap-ket-thuc {luc}
let bang = null, thanhBang = null;
let cauHoi = null;               // (mục 57) câu hỏi nhanh (cau-hoi.js)
const thuTuMan = new Map();      // trackSid màn hình người dạy khác (phòng chính) → thứ tự thấy được
let demMan = 0, thuTuManMinh = -1;
let loiKetThuc = '';             // kết quả chốt điểm danh khi bấm Kết thúc lớp
// (mục 56) Thiết bị bắt buộc: cài đặt lớp (`tt.thietBi`) và học sinh đang tắt (tin `thiet-bi`, GET /thiet-bi).
let ycTb = BatBuocThietBi.chuan(null), ycTbJson = '';
const vpTb = new Map();          // danh tính → { thieu, tu, hetLuc }
const diDongTb = new Set();      // (mục 58) học sinh vào bằng điện thoại / máy tính bảng (không chia sẻ được màn hình)
// (v4) Giám sát AI (mục 30.2). bat: tính năng bật toàn cục (GET /ai); hv: danh tính → DongAi; canhBao: id → CanhBaoAi.
// (v6, mục 49) baoChat: cảnh báo mới cũng vào chat (tin "Trợ lý AI" chỉ người dạy thấy). Không còn sanSang (máy chủ không chạy mô hình).
const ai = { bat: false, giamSat: false, lamGame: false, baoChat: true, hv: new Map(), canhBao: new Map(), li: new Map(),
  chuaXem: 0, daHoiBat: false, taiLan: 0 };

const tenPhong = (key) => (key === 'chinh' ? 'Lớp chính' : tenNhom(tt, Number(key)));
const phongDangDung = () => phongs.get(phongDung);
const tenHv = (danhTinh, p) => hv.get(danhTinh)?.hoTen || p?.name || danhTinh;

// Thao tác với track của mình chạy lần lượt (đổi phòng, bật/tắt) để không chồng nhau.
let hangDoi = Promise.resolve();
const xepHang = (fn) => (hangDoi = hangDoi.then(fn).catch((err) => {
  if (err?.name !== 'NotAllowedError') thongBao(err?.message || String(err), 'loi');
}).finally(capNhatNutMinh));

// ---------- Vào lớp ----------
async function khoiDong() {
  if (!lopId) { $('#loi-tai').textContent = 'Đường dẫn thiếu mã lớp. Mở lớp từ trang "Lớp của tôi".'; return; }
  try {
    const toi = await api('/api/toi');
    if (!laNguoiDay(toi.vaiTro)) { location.replace('/hoc-vien.html?lop=' + encodeURIComponent(lopId)); return; }
    $('#ten-minh').textContent = toi.hoTen || '';
    await vaoLop();
  } catch (err) {
    if (err.status !== 401) $('#loi-tai').textContent = err.message;
  }
}

async function vaoLop() {
  if (dangVao || lop) return;
  dangVao = true;
  clearTimeout(henVao);
  let p;
  try {
    p = await api(apiLop('/vao?phong=chinh'), { method: 'POST' });
  } catch (err) {
    dangVao = false;
    if (err.status === 423) { hienKhoa(err.duLieu?.lich || null, err.message); return; }
    clearTimeout(henVao);
    $('#khoa-lop').hidden = true;
    $('#tieu-de-tai').textContent = 'Không vào được lớp';
    if (err.status !== 401) $('#loi-tai').textContent = err.message;
    // Lỗi tạm (mạng, QLĐT / LiveKit chưa trả lời: 0 / 5xx): tự thử lại, không bắt thầy cô tải lại trang (mục 19.1).
    if (err.status === 0 || err.status >= 500) {
      $('#loi-tai').textContent = err.message + ' Đang thử vào lại…';
      henVao = setTimeout(vaoLop, 8000);
    }
    return;
  }
  try {
    lop = p.lop; ban = p.ban;
    lich = p.lich || null;
    if (lich) datLechGio(lich);
    vaiTroMinh = p.vaiTro || '';
    veCheDoThu(!!lich?.cheDoThu);
    $('#khoa-lop').hidden = true;
    $('#tieu-de-tai').textContent = 'Đang vào lớp…';
    $('#tieu-de-lop').textContent = lop?.ten || '';
    if (ban?.hoTen) $('#ten-minh').textContent = ban.hoTen;
    document.title = (lop?.ten || 'Lớp') + ' – Giáo viên';
    chat = taoKhungChat($('#ds-tin'), ban?.danhTinh, (tin) => (tin.tu?.danhTinh?.startsWith('hv-')
      ? () => chonGuiToi(tin.tu.danhTinh) : null), moCanhBaoAi);
    taoBang();
    cauHoi ??= taoCauHoiNguoiDay({ apiLop, vung: $('#ben-cau-hoi'), baoMoi: (chu) => ghiNhatKy(chu),
      layHocVien: () => [...hv.values()].map((s) => ({ danhTinh: s.danhTinh, hoTen: s.hoTen })) });
    await Promise.all([taiDsHocVien(), ketNoiPhong('chinh', p)]);
    phongDung = 'chinh';
    chonNhanTatCa();   // giờ mới biết phòng đang đứng → nghe mic ở đây
    apTrangThai(p.trangThai || {}, true);
    const chinh = phongs.get('chinh');
    if (chinh?.room.metadata) apTrangThai(docTrangThai(chinh.room.metadata));
    $('#dang-tai').hidden = true;
    $('#lop').hidden = false;
    ghiNhatKy('Bạn đã vào lớp');
    baoDaVao();
    taiChat();
    taiDiemDanh();
    taiAi();
    taiThietBi();
    cauHoi.tai();
    bang.tai();
    batCamLucDau();
    capNhatGioHoc();
  } catch (err) {
    if (err.status !== 401) $('#loi-tai').textContent = err.message;
  } finally { dangVao = false; }
}

// (v5, mục 37) Báo đã vào phòng: máy chủ ghi giờ vào lớp của người dạy gửi QLĐT. Vào muộn thì hiện dải nhẹ, mỗi buổi một lần.
async function baoDaVao() {
  let kq;
  try { kq = await api(apiLop('/da-vao'), { method: 'POST', chuyen401: false }); } catch { return; }
  const g = kq?.gvVaoLop;
  if (!g || !(g.phutMuon >= 1)) return;
  const khoa = 'vao-muon-' + (tt.buoi?.id || g.batDau);
  try { if (sessionStorage.getItem(khoa)) return; sessionStorage.setItem(khoa, '1'); } catch { /* không dùng được sessionStorage */ }
  $('#bao-vao-muon-chu').textContent = `Bạn vào lớp muộn ${g.phutMuon} phút so với giờ học (${g.gioBatDau}).`;
  $('#bao-vao-muon').hidden = false;
}
$('#bao-vao-muon-dong').onclick = () => { $('#bao-vao-muon').hidden = true; };

// (v3) Lớp khoá theo lịch: hiện giờ mở, đếm ngược, tới giờ thì tự vào lại.
function hienKhoa(l, loi) {
  lich = l;
  if (l) datLechGio(l);
  $('#tieu-de-tai').textContent = l?.moCua === 'chua-mo' ? 'Lớp chưa mở' : 'Lớp đang đóng';
  $('#loi-tai').textContent = '';
  if (l) veKhoaLop(l);
  else { $('#khoa-chu').textContent = loi || ''; $('#khoa-chu').hidden = !loi; }
  $('#khoa-lop').hidden = false;
  let ms = 60_000;
  const moLuc = Date.parse(l?.moLuc || l?.buoi?.moLuc || '');
  if (l?.moCua === 'chua-mo' && Number.isFinite(moLuc)) ms = Math.min(ms, Math.max(500, moLuc - bayGio() + 300));
  clearTimeout(henVao);
  henVao = setTimeout(async () => {
    let moi = null;
    try { moi = await api(apiLop('/lich'), { chuyen401: false }); } catch { /* thử vào luôn */ }
    if (!moi || vaoDuoc(moi)) vaoLop(); else hienKhoa(moi);
  }, ms);
}
// (mục 12.5) Trong lớp: quản trị bật / tắt chế độ thử giữa chừng thì dải vàng + "Ngoài giờ học (…)" đổi theo.
setInterval(async () => {
  if (!lop || ketThucRoi) return;
  const bat = await taiCheDoThu();
  if (bat == null) return;
  if (lich) lich.cheDoThu = bat;
  veCheDoThu(bat);
}, 60_000);
setInterval(() => {
  if (!lop && !$('#khoa-lop').hidden) capNhatDemMo(lich);
  if (lop && !ketThucRoi) capNhatGioHoc();
}, 1000);

// Thanh trên: "Buổi học: …", trạng thái giờ học, dải "sắp tự kết thúc".
function capNhatGioHoc() {
  const b = tt.buoi;
  $('#tt-buoi').textContent = b?.nhan ? 'Buổi học: ' + b.nhan : '';
  $('#tt-buoi').hidden = !b?.nhan;
  let mo = '';
  if (b) {
    const t = bayGio(), bd = Date.parse(b.batDau), kt = Date.parse(b.ketThuc);
    if (t < bd) mo = `Còn ${demNguocToi(b.batDau)} tới giờ học`;
    else if (t < kt) mo = 'Đang học';
    else mo = `Hết giờ · tự kết thúc lúc ${gioVn(b.tuDongLuc)}`;
  } else if (lich && !lopMo(lich)) {
    mo = lich.cheDoThu ? 'Ngoài giờ học (chế độ thử)' : vaiTroMinh === 'quan-tri' || !vaiTroMinh ? 'Ngoài giờ học (quản trị)' : 'Ngoài giờ học';
  }
  $('#tt-mo').textContent = mo;
  $('#tt-mo').hidden = !mo;
  $('#tt-mo').classList.toggle('ngoai-gio', !b && !!mo);
  veSapKetThuc(tt.sapKetThuc || sapKetThucLuc);
}

async function taiChat() {
  try { chat.themNhieu(await api(apiLop('/chat'))); } catch (err) { if (err.status !== 401) ghiNhatKy('Không tải được tin nhắn cũ: ' + err.message, 'canh'); }
}

// ---------- Phòng ----------
async function ketNoiPhong(key, phien) {
  if (phongs.has(key)) return;
  const room = new LK.Room({ adaptiveStream: true, dynacast: true, disconnectOnPageLeave: true, stopLocalTrackOnUnpublish: false });
  const ph = { key, room, daNoi: false, dangRoi: false };
  phongs.set(key, ph);
  veTab();
  try {
    phien = phien || await api(apiLop('/vao?phong=' + encodeURIComponent(key)), { method: 'POST' });
    ganSuKien(ph);
    await room.connect(phien.url, phien.token, { autoSubscribe: false });
    if (ph.dangRoi || khongCanNua(key)) { ph.dangRoi = true; phongs.delete(key); room.disconnect(false); return; }
    ph.daNoi = true;
    for (const p of room.remoteParticipants.values()) nguoiVao(ph, p, false);
    if (key !== 'chinh') ghiNhatKy(`Đã kết nối ${tenPhong(key)}`);
  } catch (err) {
    phongs.delete(key);
    if (key === 'chinh') throw err;
    ghiNhatKy(`Không vào được ${tenPhong(key)}: ${err.message}`, 'canh');
  } finally {
    veTab(); veTatCa(); veGvKhac(); capNhatNutAmThanh();
  }
}

// Trình duyệt chặn tự phát tiếng khi chưa bấm gì trên trang: hiện nút, bấm thì bật âm thanh ở mọi phòng đang nối.
function capNhatNutAmThanh() {
  $('#bat-am-thanh').hidden = ![...phongs.values()].some((ph) => ph.daNoi && !ph.room.canPlaybackAudio);
}
$('#bat-am-thanh').onclick = async () => {
  await Promise.allSettled([...phongs.values()].filter((ph) => ph.daNoi).map((ph) => ph.room.startAudio()));
  capNhatNutAmThanh();
};

const khongCanNua = (key) => key !== 'chinh' && !tt.nhom?.ds?.some((n) => String(n.so) === key);

// Nối / rời phòng nhóm theo trangThai.nhom.
function dongBoPhong() {
  if (!phongs.get('chinh')?.daNoi || ketThucRoi) return;
  for (const n of tt.nhom?.ds || []) if (!phongs.has(String(n.so))) ketNoiPhong(String(n.so));
  for (const ph of phongs.values()) if (khongCanNua(ph.key)) roiPhong(ph);
}

function roiPhong(ph) {
  if (ph.dangRoi) return;
  ph.dangRoi = true;
  xepHang(async () => {
    if (phongDung === ph.key) await doiPhong('chinh');
    phongs.delete(ph.key);
    await ph.room.disconnect(false);
    veTab(); veTatCa(); veGvKhac();
  });
}

function xuLyNgat(ph, lyDo) {
  if (phongs.get(ph.key) === ph) phongs.delete(ph.key);
  if (ph.dangRoi || ketThucRoi) return;
  const R = LK.DisconnectReason;
  if (ph.key === 'chinh') {
    if (lyDo === R.ROOM_DELETED) hienKetThuc('Lớp học đã kết thúc');
    else if (lyDo === R.DUPLICATE_IDENTITY) hienKetThuc('Bạn đã mở lớp này ở tab hoặc máy khác', 'Tab này đã bị ngắt.', true);
    else if (lyDo === R.PARTICIPANT_REMOVED) hienKetThuc('Bạn đã bị gỡ khỏi lớp', '', true);
    else hienKetThuc('Mất kết nối với lớp học', 'Kiểm tra mạng rồi bấm "Vào lại".', true);
    return;
  }
  ghiNhatKy(`Đã rời ${tenPhong(ph.key)}`, 'canh');
  if (phongDung === ph.key) { phongDung = null; xepHang(() => doiPhong('chinh')); }
  // Nhóm vẫn còn mà rớt kết nối (không phải do mở tab khác) thì nối lại.
  if (lyDo !== R.DUPLICATE_IDENTITY && !khongCanNua(ph.key)) setTimeout(dongBoPhong, 3000);
  veTab(); veTatCa(); veGvKhac();
}

// Gỡ track của mình ở phòng cũ, phát ở phòng mới. Chỉ gọi trong xepHang.
async function doiPhong(key) {
  const moi = phongs.get(key);
  if (!moi?.daNoi || key === phongDung) return;
  const cu = phongDangDung();
  const ds = trackMinh();
  // Gỡ cả khi phòng cũ đang nối lại (Reconnecting), nếu không nối lại xong track vẫn phát ở hai phòng.
  if (cu && cu.room.state !== LK.ConnectionState.Disconnected)
    for (const x of ds) await cu.room.localParticipant.unpublishTrack(x.track, false).catch((err) => console.warn('gỡ track ở phòng cũ', err));
  phongDung = key;
  for (const x of ds) {
    quenChatLuongCu(x.track);
    try { await moi.room.localParticipant.publishTrack(x.track, x.tuyChon); }
    catch (err) { console.warn('phát track ở phòng mới', err); ghiNhatKy(`Không phát được ${x.tuyChon.source} ở ${tenPhong(key)}: ${err.message}`, 'canh'); }
  }
  ghiNhatKy(`Bạn đang đứng ở ${tenPhong(key)}`);
  chonNhanTatCa();
  veTab();
  veSanKhau();
}

function trackMinh() {
  const ds = [];
  if (minh.cam) ds.push({ track: minh.cam, tuyChon: { source: S.Camera, simulcast: true } });
  if (minh.mic) ds.push({ track: minh.mic, tuyChon: { source: S.Microphone } });
  for (const t of minh.man) ds.push({ track: t, tuyChon: { source: t.kind === 'audio' ? S.ScreenShareAudio : S.ScreenShare } });
  return ds;
}

async function phatOPhongDung(track, tuyChon) {
  const r = phongDangDung()?.room;
  if (r?.state === DA_NOI) await r.localParticipant.publishTrack(track, tuyChon);
}
async function goOPhongDung(track) {
  const r = phongDangDung()?.room;
  if (r && r.state !== LK.ConnectionState.Disconnected) await r.localParticipant.unpublishTrack(track, false).catch(() => {});
}

// ---------- Sự kiện phòng ----------
function ganSuKien(ph) {
  const r = ph.room;
  const E = LK.RoomEvent;
  r.on(E.ParticipantConnected, (p) => nguoiVao(ph, p, true))
   .on(E.ParticipantDisconnected, (p) => {
     if (laHocVien(p)) {
       ghiNhatKy(`${tenHv(p.identity, p)} rời ${tenPhong(ph.key)}`, ph.key === 'chinh' && !tt.nhom ? 'canh' : '');
       setTimeout(() => { veThe(p.identity); capNhatDem(); veTab(); veHopXem(); veSanKhau(); }, 0);
       // Rời hẳn lớp (không phải chuyển phòng: chờ để phòng mới kịp nối) → bỏ xem trực tiếp trong thẻ, để khi vào lại
       // không tự nhận + phát video mà thầy cô chưa bấm xem.
       setTimeout(() => { if (!viTri(p.identity) && xemThe.delete(p.identity)) veThe(p.identity); }, CHO_CHUYEN_PHONG_MS);
     } else if (laGiaoVien(p)) { ghiNhatKy(`Thầy cô ${p.name} rời ${tenPhong(ph.key)}`); setTimeout(() => { veGvKhac(); veSanKhau(); }, 0); }
   })
   .on(E.TrackPublished, (pub, p) => {
     ghiThuTuMan(ph, p, pub);
     chonNhan(ph, p, pub);
     if (laHocVien(p)) veThe(p.identity);
     veSanKhau();
   })
   .on(E.TrackUnpublished, (pub, p) => {
     veSanKhau();
     if (laGiaoVien(p)) veCamGvKhac();
     if (!laHocVien(p)) return;
     if (pub.source === S.ScreenShare) ghiNhatKy(`${tenHv(p.identity, p)} dừng chia sẻ màn hình`, 'canh');
     if (pub.source === S.Camera) ghiNhatKy(`${tenHv(p.identity, p)} tắt camera`, 'canh');
     veThe(p.identity);
   })
   .on(E.TrackSubscribed, (track, pub, p) => {
     if (track.kind === 'audio') { $('#am-thanh').append(track.attach()); return; }
     if (laHocVien(p)) veThe(p.identity);
     else if (laGiaoVien(p)) veCamGvKhac();
     veHopXem();
     veSanKhau();
   })
   .on(E.TrackUnsubscribed, (track, pub, p) => { goTrack(track); if (laHocVien(p)) veThe(p.identity); else if (laGiaoVien(p)) veCamGvKhac(); veHopXem(); veSanKhau(); })
   .on(E.TrackMuted, (pub, p) => { if (laHocVien(p)) veThe(p.identity); else if (laGiaoVien(p)) veCamGvKhac(); veSanKhau(); })
   .on(E.TrackUnmuted, (pub, p) => { if (laHocVien(p)) veThe(p.identity); else if (laGiaoVien(p)) veCamGvKhac(); veSanKhau(); })
   .on(E.LocalTrackPublished, () => capNhatNutMinh())
   .on(E.LocalTrackUnpublished, () => capNhatNutMinh())
   .on(E.ParticipantAttributesChanged, (doi, p) => {
     if (!laHocVien(p)) return;
     const st = hv.get(p.identity);
     const ten = tenHv(p.identity, p);
     if ('tab' in doi && st) {
       if (doi.tab === 'an') { st.tabAnTu = new Date(); ghiNhatKy(`${ten} chuyển sang tab / cửa sổ khác`, 'canh'); }
       else if (st.tabAnTu) { ghiNhatKy(`${ten} quay lại lớp (rời ${Math.round((Date.now() - st.tabAnTu) / 1000)} giây)`); st.tabAnTu = null; }
     }
     if (doi.tay === '1') ghiNhatKy(`✋ ${ten} giơ tay`);
     veThe(p.identity);
   })
   .on(E.AudioPlaybackStatusChanged, () => capNhatNutAmThanh())
   .on(E.RoomMetadataChanged, (m) => { if (ph.key === 'chinh') apTrangThai(docTrangThai(m)); })
   .on(E.DataReceived, (payload, p, _kind, topic) => {
     if (p) return;   // ảnh, chat, ket-thuc đều do máy chủ gửi
     const tin = giaiMa(payload);
     if (topic === 'ket-thuc') {
       if (!ketThucRoi) hienKetThuc(tin?.tuDong ? 'Lớp học đã kết thúc (hết giờ học)' : 'Lớp học đã kết thúc', loiKetThuc);
       return;
     }
     if (!tin) return;
     if (topic === 'anh') nhanAnh(tin);
     else if (topic === 'bang') bang?.nhanTin(tin);
     else if (topic === 'diem-danh') nhanDiemDanh(tin);
     else if (topic === 'sap-ket-thuc') { sapKetThucLuc = tin.luc || null; capNhatGioHoc(); }
     else if (topic === 'chat' && chat?.them(tin) && tin.tu?.danhTinh !== ban?.danhTinh) baoTinMoi();
     else if (topic === 'ai') nhanDongAi(tin);
     else if (topic === 'ai-canh-bao') nhanCanhBaoAi(tin, true);
     else if (topic === 'ai-cai-dat') nhanCaiDatAi(tin);
     else if (topic === 'thiet-bi') nhanThietBi(tin);
     else if (topic === 'cau-hoi-gv' || topic === 'cau-hoi-tl') cauHoi?.nhan(topic, tin);
   })
   // Kết nối lại phòng chính (mục 15.3): tin bang / diem-danh có thể đã lỡ → tải lại.
   .on(E.Reconnected, () => {
     if (ph.key !== 'chinh' || !lop || ketThucRoi) return;
     if (ph.room.metadata) apTrangThai(docTrangThai(ph.room.metadata));
     bang?.tai();
     taiDiemDanh();
     taiAi();
     taiThietBi();
     cauHoi?.tai();
   })
   .on(E.Disconnected, (lyDo) => xuLyNgat(ph, lyDo));
}

function nguoiVao(ph, p, ghi) {
  if (laHocVien(p)) {
    let st = hv.get(p.identity);
    if (!st) { st = taoHv(p.identity, p.name); henTaiDs(); }
    if (p.attributes.tab === 'an' && !st.tabAnTu) st.tabAnTu = new Date();
    if (ghi) ghiNhatKy(`${tenHv(p.identity, p)} vào ${tenPhong(ph.key)}`);
    for (const pub of p.trackPublications.values()) chonNhan(ph, p, pub);
    veThe(p.identity);
    capNhatDem();
    veTab();
  } else if (laGiaoVien(p)) {
    if (ghi) ghiNhatKy(`Thầy cô ${p.name} vào ${tenPhong(ph.key)}`);
    for (const pub of p.trackPublications.values()) { ghiThuTuMan(ph, p, pub); chonNhan(ph, p, pub); }
    veGvKhac();
    veSanKhau();
  }
  // Người khác (egress ghi hình…) bỏ qua.
}

// Học sinh: nghe mic ở phòng đang đứng; cam / màn hình khi bật "Hiện cam / màn hình cả lớp" (chất lượng thấp), hoặc đang xem
// trực tiếp trong thẻ / phóng to (chất lượng cao). Không ai xem thì bỏ nhận → học sinh dừng gửi (dynacast).
// Thầy cô khác: chỉ nghe ở phòng đang đứng.
function chonNhan(ph, p, pub) {
  let can = false, chatLuong = LK.VideoQuality.LOW;
  if (laGiaoVien(p)) {
    // (v3) Màn hình của thầy cô khác ở phòng chính: sân khấu. (mục 55) Cam của thầy cô khác: ô "Thầy cô khác" (#cam-gv-khac).
    const n = VideoXa.nhanTuNguoiDayKhac({ phong: ph.key, phongDung, nguon: pub.source, loai: pub.kind });
    if (n.cao) chatLuong = LK.VideoQuality.HIGH;
    can = n.can;
  } else if (laHocVien(p)) {
    // (v3) Học sinh đang được trình chiếu: nhận màn hình chất lượng cao cho sân khấu.
    const chieu = ph.key === 'chinh' && pub.source === S.ScreenShare && tt.trinhChieu?.danhTinh === p.identity;
    const xem = chieu || xemThe.get(p.identity) === pub.source || (dangXem?.danhTinh === p.identity && dangXem.nguon === pub.source);
    if (xem) chatLuong = LK.VideoQuality.HIGH;
    can = xem || (pub.source === S.Microphone && ph.key === phongDung)
      || (pub.source === S.Camera && $('#hien-cam').checked) || (pub.source === S.ScreenShare && $('#hien-man').checked);
  }
  if (pub.isDesired !== can) pub.setSubscribed(can);
  if (can && pub.kind === LK.Track.Kind.Video) pub.setVideoQuality(chatLuong);
}
function chonNhanTatCa() {
  for (const ph of phongs.values())
    for (const p of ph.room.remoteParticipants.values())
      for (const pub of p.trackPublications.values()) chonNhan(ph, p, pub);
}

// Học sinh đang ở phòng nào (null = chưa vào lớp).
function viTri(danhTinh) {
  for (const ph of phongs.values()) {
    const p = ph.room.remoteParticipants.get(danhTinh);
    if (p) return { ph, p };
  }
  return null;
}
const nhomDuocGan = (danhTinh) => tt.nhom?.ds?.find((n) => (n.hocVien || []).includes(danhTinh)) || null;

// ---------- Trạng thái lớp ----------
function apTrangThai(moi, dau = false) {
  const json = JSON.stringify(moi || {});
  if (json === ttJson) return;
  ttJson = json;
  const cu = tt;
  tt = moi || {};
  $('#khoa-mic').checked = !!tt.khoaMic;
  $('#che-do-chat').value = tt.cheDoChat || 'ca-lop';
  capNhatNutGhi();
  // (v3)
  if ((cu.trinhChieu?.danhTinh || null) !== (tt.trinhChieu?.danhTinh || null)) {
    chonNhanTatCa();
    if (!dau) ghiNhatKy(tt.trinhChieu ? `📽 Trình chiếu màn hình của ${tt.trinhChieu.hoTen || tenHv(tt.trinhChieu.danhTinh)}` : 'Dừng trình chiếu');
  }
  if (!dau && (cu.buoi?.id || null) !== (tt.buoi?.id || null)) taiDiemDanh();
  if (!dau && !!cu.bang?.hien !== !!tt.bang?.hien) ghiNhatKy(tt.bang?.hien ? 'Hiện bảng trắng cho cả lớp' : 'Ẩn bảng trắng');
  if (!cu.bang?.hien && tt.bang?.hien) bang?.tai();
  if (!dau && !cu.sapKetThuc && tt.sapKetThuc) ghiNhatKy(`Lớp sẽ tự kết thúc lúc ${gioVn(tt.sapKetThuc)}`, 'canh');
  if (tt.sapKetThuc) sapKetThucLuc = null;
  apAiTuTrangThai(dau);
  apYeuCauTb(tt.thietBi, dau);
  $('#nut-bang').classList.toggle('bat', !!tt.bang?.hien);
  $('#nut-bang').textContent = tt.bang?.hien ? 'Ẩn bảng trắng' : 'Bảng trắng';
  thanhBang?.capNhat(tt.bang);
  capNhatGioHoc();
  if (!dau) {
    if (!!cu.ghiHinh !== !!tt.ghiHinh) ghiNhatKy(tt.ghiHinh ? '🔴 Bắt đầu ghi hình' : 'Dừng ghi hình');
    if (!!cu.nhom !== !!tt.nhom) ghiNhatKy(tt.nhom ? `Bắt đầu chia ${tt.nhom.ds?.length || 0} nhóm` : 'Kết thúc chia nhóm, gom về lớp chính');
    if (!!cu.khoaMic !== !!tt.khoaMic) ghiNhatKy(tt.khoaMic ? 'Khoá mic cả lớp' : 'Mở khoá mic');
  }
  dongBoPhong();
  veTab(); veTatCa();
  veSanKhau();
  if (!$('#hop-nhom').hidden) veHopNhom();
}

// ---------- Tab phòng, đếm, thầy cô khác ----------
function veTab() {
  const nav = $('#tab-phong');
  const keys = ['chinh', ...(tt.nhom?.ds || []).map((n) => String(n.so))];
  for (const k of phongs.keys()) if (!keys.includes(k)) keys.push(k);
  nav.hidden = keys.length < 2;
  if (nav.hidden) { nav.replaceChildren(); return; }
  const con = demNguoc(tt.nhom?.hetLuc);
  thayCon(nav,
    taoTheTag('span', { class: 'phu nho' }, 'Đứng ở:'),
    ...keys.map((k) => {
      const ph = phongs.get(k);
      const so = ph ? [...ph.room.remoteParticipants.values()].filter(laHocVien).length : 0;
      return taoTheTag('button', {
        type: 'button', class: k === phongDung ? 'dang' : '', disabled: !ph?.daNoi,
        title: ph?.daNoi ? 'Phát cam / mic / màn hình của bạn ở phòng này' : 'Đang kết nối…',
        onclick: () => xepHang(() => doiPhong(k)),
      }, `${tenPhong(k)} (${so})`);
    }),
    con ? taoTheTag('span', { class: 'dem-nguoc', id: 'dem-nguoc-tab' }, `Còn ${con}`) : null);
}

function capNhatDem() {
  const tong = hv.size;
  const coMat = [...hv.keys()].filter((k) => viTri(k)).length;
  $('#dem').textContent = `${coMat}/${tong} học sinh có mặt`;
  veTinhTrangAi();
}

function veGvKhac() {
  const ds = [];
  for (const ph of phongs.values())
    for (const p of ph.room.remoteParticipants.values())
      if (laGiaoVien(p) && p.identity !== ban?.danhTinh) ds.push(`${p.name} (${tenPhong(ph.key)})`);
  $('#gv-khac').textContent = ds.length ? 'Thầy cô khác: ' + ds.join(', ') : '';
  veCamGvKhac();
}

// (mục 55) Cam của thầy cô khác (ở bất kỳ phòng nào) dưới ô "Bạn". Mỗi track một ô dùng lại giữa các lần vẽ (không nháy).
const oCamGvKhac = new WeakMap();   // track → { o, nhan }
function veCamGvKhac() {
  const khung = $('#cam-gv-khac');
  if (!khung) return;
  const ds = [];
  for (const ph of phongs.values())
    for (const p of ph.room.remoteParticipants.values()) {
      if (!laGiaoVien(p) || p.identity === ban?.danhTinh) continue;
      const pub = p.getTrackPublication(S.Camera);
      const t = pub?.track && !pub.isMuted ? pub.track : null;
      if (!t) continue;
      let o = oCamGvKhac.get(t);
      if (!o) {
        const nhan = taoTheTag('span', {});
        o = { o: taoTheTag('div', { class: 'o-xem nho' }, videoCua(t), nhan), nhan };
        oCamGvKhac.set(t, o);
      }
      o.nhan.textContent = (p.name || 'Thầy cô') + (ph.key !== 'chinh' ? ' · ' + tenPhong(ph.key) : '');
      ds.push(o.o);
    }
  khung.hidden = !ds.length;
  datCon(khung, ds);
}

setInterval(() => {
  const con = demNguoc(tt.nhom?.hetLuc);
  const e = $('#dem-nguoc-tab');
  if (e && con) e.textContent = `Còn ${con}`;
  const e2 = $('#dem-nguoc-hop');
  if (e2 && con) e2.textContent = `còn ${con}`;
}, 1000);

// ---------- Danh sách học sinh ----------
function taoHv(danhTinh, hoTen) {
  const st = { danhTinh, hoTen: hoTen || danhTinh, truong: '', biMoiRa: false, the: taoTheTag('article', { class: 'the-hv' }), anh: {}, tabAnTu: null };
  hv.set(danhTinh, st);
  sapXepThe();
  veGuiToi();
  return st;
}

let henTai = null;
function henTaiDs() { clearTimeout(henTai); henTai = setTimeout(taiDsHocVien, 1500); }

async function taiDsHocVien() {
  try {
    const ds = await api(apiLop('/hoc-vien'));
    for (const x of ds) {
      const st = hv.get(x.danhTinh) || taoHv(x.danhTinh, x.hoTen);
      st.hoTen = x.hoTen || st.hoTen;
      st.truong = x.truong || '';
      st.biMoiRa = !!x.biMoiRa;
    }
    sapXepThe();
    veGuiToi();
    veTatCa();
  } catch (err) { if (err.status !== 401) thongBao('Không tải được danh sách học sinh: ' + err.message, 'loi'); }
}

function sapXepThe() {
  const ds = [...hv.values()].sort((a, b) => a.hoTen.localeCompare(b.hoTen, 'vi'));
  $('#luoi').replaceChildren(...(ds.length ? ds.map((st) => st.the) : [taoTheTag('p', { class: 'phu trong' }, 'Lớp chưa có học sinh nào.')]));
}

function veTatCa() {
  for (const k of hv.keys()) veThe(k);
  capNhatDem();
}

function coNguon(p, nguon) {
  const pub = p.getTrackPublication(nguon);
  return !!pub && !pub.isMuted;
}

function hinhAnh(st) {
  const anhMan = st.anh['man-hinh'], anhCam = st.anh.cam;
  if (!anhMan && !anhCam) return null;
  const dau = anhMan || anhCam;
  return taoTheTag('div', { class: 'anh-chup' },
    anhMan && taoTheTag('img', { src: duongDanAnh(anhMan.ten), alt: 'Màn hình', onclick: () => xemAnh(st, anhMan, 'man-hinh') }),
    anhCam && taoTheTag('img', { class: anhMan ? 'anh-cam' : '', src: duongDanAnh(anhCam.ten), alt: 'Cam', onclick: () => xemAnh(st, anhCam, 'cam') }),
    taoTheTag('span', { class: 'luc' }, 'Chụp lúc ' + gioPhut(dau.luc) + (dau.tab === 'an' ? ' · đang ở tab khác' : '')));
}

const videoCuaPub = (p, nguon) => { const pub = p.getTrackPublication(nguon); return pub?.track && !pub.isMuted ? pub.track : null; };
const TEN_NGUON = { [S.Camera]: 'Cam', [S.ScreenShare]: 'Màn hình' };
// Phần tử <video> riêng cho ô trong thẻ (khác phần tử của sân khấu: màn hình học sinh đang trình chiếu có thể hiện ở cả hai chỗ).
const videoTrongThe = new WeakMap();
function videoThe(track) {
  let v = videoTrongThe.get(track);
  if (!v) { v = track.attach(); videoTrongThe.set(track, v); }
  return v;
}

// Ô hình của thẻ khi đang phát trực tiếp: nguồn chính (xem riêng > màn hình cả lớp > cam cả lớp) to, cam nhỏ ở góc khi
// đang hiện màn hình mà "Hiện cam cả lớp" cũng bật. Không có gì trực tiếp → null (thẻ hiện ảnh chụp như cũ).
function hinhTrucTiep(st, p) {
  const rieng = xemThe.get(st.danhTinh) || null;
  const hienMan = $('#hien-man').checked, hienCam = $('#hien-cam').checked;
  let chinh = rieng;
  if (!chinh && hienMan && videoCuaPub(p, S.ScreenShare)) chinh = S.ScreenShare;
  if (!chinh && hienCam && videoCuaPub(p, S.Camera)) chinh = S.Camera;
  if (!chinh) return null;
  const t = videoCuaPub(p, chinh);
  const tGoc = chinh === S.ScreenShare && hienCam ? videoCuaPub(p, S.Camera) : null;
  const phongTo = () => moPhongTo(st.danhTinh, chinh);
  const v = t ? videoThe(t) : null;
  const coPub = !!p.getTrackPublication(chinh) && !p.getTrackPublication(chinh).isMuted;
  return taoTheTag('div', { class: 'xem-the' + (rieng ? ' rieng' : ''), 'data-nguon': chinh },
    v ? taoTheTag('div', { class: 'video-chinh', title: 'Bấm để phóng to', onclick: phongTo }, v)
      : taoTheTag('div', { class: 'chua-chup' }, coPub ? 'Đang kết nối…' : `Học sinh chưa bật ${chinh === S.Camera ? 'camera' : 'chia sẻ màn hình'}`),
    tGoc ? taoTheTag('div', { class: 'goc-cam' }, videoThe(tGoc)) : null,
    taoTheTag('span', { class: 'nhan-truc-tiep' }, '● ' + TEN_NGUON[chinh]),
    taoTheTag('div', { class: 'nut-xem-the' },
      v ? taoTheTag('button', { type: 'button', class: 'phong-to', title: 'Phóng to', 'aria-label': 'Phóng to', onclick: phongTo }, '⤢') : null,
      rieng ? taoTheTag('button', { type: 'button', class: 'dong-xem-the', title: 'Đóng xem trực tiếp', 'aria-label': 'Đóng xem trực tiếp', onclick: () => dongXemThe(st.danhTinh) }, '✕') : null));
}

function veThe(danhTinh) {
  const st = hv.get(danhTinh);
  if (!st) return;
  const vt = viTri(danhTinh);
  const nhom = nhomDuocGan(danhTinh);
  const nhanNhom = tt.nhom
    ? taoTheTag('span', { class: 'nhom' }, vt ? tenPhong(vt.ph.key) : nhom ? nhom.ten : 'Lớp chính')
    : null;
  const dau = taoTheTag('header', {}, taoTheTag('b', { title: st.truong || '' }, st.hoTen));

  if (!vt) {
    st.the.className = 'the-hv vang';
    thayCon(st.the, dau,
      taoTheTag('div', { class: 'huy-hieu' },
        st.biMoiRa ? taoTheTag('span', { class: 'tat' }, 'Đã mời ra') : taoTheTag('span', {}, 'Chưa vào lớp'),
        nhanNhom, huyHieuAi(danhTinh)),
      daiAi(danhTinh),
      hinhAnh(st),
      st.biMoiRa ? taoTheTag('div', { class: 'hang-nut nho' },
        taoTheTag('button', { type: 'button', onclick: () => choVaoLai(st) }, '↩ Cho vào lại')) : null);
    return;
  }

  const p = vt.p;
  const cam = coNguon(p, S.Camera), man = coNguon(p, S.ScreenShare), mic = coNguon(p, S.Microphone);
  const tay = p.attributes.tay === '1';
  const ngoaiTab = p.attributes.tab === 'an';
  const hinh = hinhTrucTiep(st, p) || hinhAnh(st) || taoTheTag('div', { class: 'chua-chup' }, 'Chưa kiểm tra');
  const nutXem = (nguon, chu, co) => {
    const dang = xemThe.get(danhTinh) === nguon;
    return taoTheTag('button', {
      type: 'button', class: dang ? 'dang' : '', disabled: !co && !dang, 'aria-pressed': String(dang),
      title: dang ? 'Đóng xem trực tiếp' : `Xem trực tiếp ${nguon === S.Camera ? 'camera' : 'màn hình'} ngay trong thẻ`,
      onclick: () => (dang ? dongXemThe(danhTinh) : moXemThe(danhTinh, nguon)),
    }, chu);
  };

  const dongDd = dd.get(danhTinh);
  const dangChieu = tt.trinhChieu?.danhTinh === danhTinh;
  const oChinh = vt.ph.key === 'chinh';
  const vp = vpTb.get(danhTinh);
  const dt = diDongTb.has(danhTinh);
  const canMan = BatBuocThietBi.cuaToi(ycTb, dt).manHinh;
  st.the.className = 'the-hv' + (ngoaiTab ? ' canh' : '') + ((!cam && ycTb.cam) || (!man && canMan) || vp ? ' thieu' : '') + (dangChieu ? ' dang-chieu' : '')
    + (dongAiHien(danhTinh)?.trangThai === 'choi' ? ' ai-choi' : '');
  thayCon(st.the,
    taoTheTag('header', {}, taoTheTag('b', { title: st.truong || '' }, st.hoTen), tay ? taoTheTag('span', { class: 'tay' }, '✋') : null),
    taoTheTag('div', { class: 'huy-hieu' },
      nhanNhom,
      taoTheTag('span', { class: cam ? 'ok' : 'tat' }, 'Cam'),
      dt ? taoTheTag('span', { class: 'di-dong', title: 'Em vào bằng điện thoại / máy tính bảng: không chia sẻ được màn hình' }, '📱 Điện thoại')
        : taoTheTag('span', { class: man ? 'ok' : 'tat' }, 'Màn hình'),
      taoTheTag('span', { class: mic ? 'bat' : '' }, mic ? '🎤 Đang mở mic' : 'Mic tắt'),
      dongDd?.trangThai === 'muon' ? taoTheTag('span', { class: 'muon', title: 'Vào lớp muộn' }, `Muộn ${dongDd.phutMuon ?? '?'}'`) : null,
      dangChieu ? taoTheTag('span', { class: 'chieu' }, '📽 Đang trình chiếu') : null,
      ngoaiTab ? taoTheTag('span', { class: 'tat' }, 'Ở tab khác' + (st.tabAnTu ? ' từ ' + gioPhut(st.tabAnTu) : '')) : null,
      vp ? taoTheTag('span', { class: 'tat vi-pham-tb', title: 'Tắt thiết bị bắt buộc từ ' + gioPhut(vp.tu) },
        '⚠ ' + BatBuocThietBi.moTa(vp.thieu) + (vp.hetLuc ? ' · ra lúc ' + gioPhut(vp.hetLuc) : '')) : null,
      huyHieuAi(danhTinh)),
    daiAi(danhTinh),
    hinh,
    taoTheTag('div', { class: 'hang-nut nho' },
      taoTheTag('button', { type: 'button', onclick: () => kiemTra([danhTinh]), title: 'Chụp màn hình + cam ngay bây giờ' }, '📸 Chụp'),
      nutXem(S.ScreenShare, '🖥 Xem', man),
      nutXem(S.Camera, '📷 Cam', cam),
      dangChieu ? taoTheTag('button', { type: 'button', class: 'trinh-chieu dang', onclick: dungTrinhChieu }, '⏹ Dừng trình chiếu')
        : man && oChinh ? taoTheTag('button', { type: 'button', class: 'trinh-chieu', title: 'Chiếu màn hình của học sinh này cho cả lớp', onclick: () => trinhChieu(danhTinh) }, '📽 Trình chiếu') : null,
      mic ? taoTheTag('button', { type: 'button', onclick: () => tatMic(danhTinh) }, '🔇 Tắt mic')
          : taoTheTag('button', { type: 'button', disabled: !!tt.khoaMic, onclick: () => moiNoi(danhTinh) }, '🎤 Mời nói'),
      tay ? taoTheTag('button', { type: 'button', onclick: () => haTay(danhTinh) }, 'Hạ tay') : null,
      taoTheTag('button', { type: 'button', onclick: () => chonGuiToi(danhTinh), title: 'Nhắn riêng' }, '💬'),
      taoTheTag('button', { type: 'button', class: 'nguy', onclick: () => moiRa(st) }, 'Mời ra')));
}

const duongDanAnh = (ten) => apiLop('/anh/' + encodeURIComponent(ten));

// ---------- Kiểm tra đột xuất ----------
async function kiemTra(ds) {
  if (!ds.length) { thongBao('Chưa có học sinh nào trong lớp'); return; }
  try {
    await api(apiLop('/lenh'), { method: 'POST', body: { loai: 'kiem-tra', toi: ds } });
    thongBao(ds.length > 1 ? `Đang chụp ${ds.length} học sinh…` : 'Đang chụp…');
  } catch (err) { thongBao(err.message, 'loi'); }
}
$('#chup-ca-lop').onclick = () => kiemTra([...hv.keys()].filter((k) => viTri(k)));

function nhanAnh(tin) {
  const st = hv.get(tin.danhTinh);
  if (!st) return;
  const khoa = `${tin.yc}|${tin.danhTinh}|${tin.loai}`;
  if (anhDaNhan.has(khoa)) return;   // cùng tin nhận từ nhiều phòng
  anhDaNhan.add(khoa);
  const loai = tin.loai === 'cam' ? 'cam' : 'màn hình';
  if (tin.loi) { ghiNhatKy(`${st.hoTen}: không chụp được ${loai} (${tin.loi})`, 'canh'); return; }
  if (!tin.ten || !String(tin.ten).startsWith(tin.danhTinh + '-')) return;
  st.anh[tin.loai] = { ten: tin.ten, luc: new Date(), tab: tin.tab };
  if (tin.loai === 'man-hinh' && tin.tab === 'an') ghiNhatKy(`${st.hoTen} đang ở tab khác lúc kiểm tra`, 'canh');
  veThe(tin.danhTinh);
}

// ---------- Xem trực tiếp (trong thẻ / phóng to) / xem ảnh ----------
function chonNhanCua(danhTinh) {
  const vt = viTri(danhTinh);
  if (vt) for (const pub of vt.p.trackPublications.values()) chonNhan(vt.ph, vt.p, pub);
}
const tenNguon = (nguon) => (nguon === S.ScreenShare ? 'màn hình' : 'cam');
// Xem trực tiếp ngay trong thẻ (mỗi thẻ một nguồn; xem nhiều thẻ cùng lúc được).
function moXemThe(danhTinh, nguon) {
  xemThe.set(danhTinh, nguon);
  chonNhanCua(danhTinh);
  ghiNhatKy(`Xem ${tenNguon(nguon)} của ${tenHv(danhTinh)}`);
  veThe(danhTinh);
}
function dongXemThe(danhTinh) {
  if (!xemThe.delete(danhTinh)) return;
  if (dangXem?.danhTinh === danhTinh) dongXem();
  chonNhanCua(danhTinh);   // không còn ai xem → bỏ nhận, học sinh dừng gửi
  veThe(danhTinh);
}
// Phóng to (#hop-xem) video đang phát trong thẻ. Đóng thì thẻ vẫn phát như trước.
function moPhongTo(danhTinh, nguon) {
  dongXem();
  dangXem = { danhTinh, nguon, track: null, el: null };
  $('#tieu-de-xem').textContent = `${tenHv(danhTinh)} – ${nguon === S.ScreenShare ? 'màn hình' : 'camera'} (trực tiếp)`;
  $('#hop-xem').hidden = false;
  chonNhanCua(danhTinh);
  veHopXem();
}
// Học sinh chuyển phòng trong lúc xem: tự nhận lại ở phòng mới (chonNhan khi TrackPublished).
function veHopXem() {
  if (!dangXem || !dangXem.nguon) return;
  const vt = viTri(dangXem.danhTinh);
  const pub = vt?.p.getTrackPublication(dangXem.nguon);
  const noi = $('#noi-xem');
  if (pub?.track) {
    if (dangXem.track !== pub.track) {
      dangXem.track?.detach(dangXem.el);
      dangXem.track = pub.track;
      dangXem.el = pub.track.attach();
    }
    if (!noi.contains(dangXem.el)) noi.replaceChildren(dangXem.el);
    phatLaiVideo(noi);
  } else {
    noi.replaceChildren(taoTheTag('p', { class: 'phu' }, vt ? 'Đang kết nối…' : 'Học sinh không còn trong lớp'));
  }
}
// Ảnh chụp phóng to: Sao chép ảnh / Tải ảnh (chung.js) + ⭐ Lưu vào thư mục lớp (mục 22.3).
function xemAnh(st, anh, loai) {
  const luc = lucTuTenAnh(anh.ten) || anh.luc;
  const nutLuu = taoTheTag('button', { type: 'button', id: 'luu-thu-muc', class: 'luu-thu-muc' }, '⭐ Lưu vào thư mục lớp');
  const daLuu = () => { nutLuu.textContent = '✓ Đã lưu vào thư mục lớp'; nutLuu.disabled = true; nutLuu.classList.add('xong-luu'); };
  if (anhDaLuu.has(anh.ten)) daLuu();
  nutLuu.onclick = async () => {
    nutLuu.disabled = true;
    try {
      const kq = await api(apiLop('/thu-muc/anh'), { method: 'POST', body: { ten: anh.ten } });
      anhDaLuu.add(anh.ten);
      daLuu();
      thongBao((kq?.daCo ? 'Ảnh đã có trong thư mục lớp' : 'Đã lưu vào thư mục lớp') + (kq?.nhan ? ' · ' + kq.nhan : ''));
      ghiNhatKy(`⭐ Lưu ảnh ${loai === 'cam' ? 'cam' : 'màn hình'} của ${st.hoTen} vào thư mục lớp`);
    } catch (err) { nutLuu.disabled = false; if (err.status !== 401) thongBao('Không lưu được: ' + err.message, 'loi'); }
  };
  moXemAnh({
    url: duongDanAnh(anh.ten),
    tieuDe: `${st.hoTen} – ${loai === 'cam' ? 'cam' : 'màn hình'} chụp lúc ${gioPhut(luc)}`,
    tenTai: tenFileAnh(st.hoTen, loai, luc),
    nut: [nutLuu],
  });
}
function dongXem() {
  $('#hop-xem').hidden = true;
  const cu = dangXem;
  dangXem = null;
  if (cu?.track) cu.track.detach(cu.el);
  $('#noi-xem').replaceChildren();
  if (cu?.nguon) { chonNhanCua(cu.danhTinh); veThe(cu.danhTinh); }   // không còn ai xem → bỏ nhận, học sinh dừng gửi
}
$('#dong-xem').onclick = dongXem;

// ---------- Mic, tay, mời ra ----------
async function lenh(duoi, body, thanhCong) {
  try { const kq = await api(apiLop(duoi), { method: 'POST', body }); if (thanhCong) thanhCong(kq); return true; }
  catch (err) { thongBao(err.message, 'loi'); return false; }
}
function tatMic(danhTinh) {
  const pub = viTri(danhTinh)?.p.getTrackPublication(S.Microphone);
  if (pub) lenh('/tat-mic', { danhTinh, trackSid: pub.trackSid });
}
function moiNoi(danhTinh) {
  lenh('/lenh', { loai: 'moi-mic', toi: [danhTinh] }, () => thongBao(`Đã mời ${tenHv(danhTinh)} bật mic`));
}
function haTay(danhTinh) { lenh('/ha-tay', { danhTinh }); }
$('#tat-mic-ca-lop').onclick = () => lenh('/tat-mic-ca-lop', undefined, () => ghiNhatKy('Tắt mic cả lớp'));
$('#khoa-mic').onchange = async (e) => {
  const khoa = e.target.checked;
  try {
    await api(apiLop('/khoa-mic'), { method: 'PUT', body: { khoa } });
    if (khoa) await lenh('/tat-mic-ca-lop');
    tt = { ...tt, khoaMic: khoa };
    veTatCa();
  } catch (err) { e.target.checked = !khoa; thongBao(err.message, 'loi'); }
};

async function moiRa(st) {
  if (!await xacNhan(`Mời ${st.hoTen} ra khỏi lớp? Học sinh sẽ không vào lại được cho tới khi bạn bấm "Cho vào lại".`)) return;
  if (await lenh('/moi-ra', { danhTinh: st.danhTinh })) {
    st.biMoiRa = true;
    ghiNhatKy(`Mời ${st.hoTen} ra khỏi lớp`, 'canh');
    setTimeout(() => veThe(st.danhTinh), 500);
  }
}
async function choVaoLai(st) {
  if (await lenh('/cho-vao-lai', { danhTinh: st.danhTinh })) {
    st.biMoiRa = false;
    ghiNhatKy(`Cho ${st.hoTen} vào lại lớp`);
    veThe(st.danhTinh);
  }
}

// ---------- (mục 56) Thiết bị bắt buộc của học sinh ----------
// Áp cài đặt (metadata phòng chính, hoặc kết quả PUT / GET /thiet-bi) lên các ô trong menu "Thêm tuỳ chọn".
function apYeuCauTb(x, dau = false) {
  if (!x) return;
  const moi = BatBuocThietBi.chuan(x);
  const json = JSON.stringify(moi);
  const doi = json !== ycTbJson, dauTien = !ycTbJson;
  ycTb = moi; ycTbJson = json;
  $('#tb-cam').checked = ycTb.cam;
  $('#tb-man').checked = ycTb.manHinh;
  $('#tb-di-dong').checked = ycTb.choDiDong;
  $('#tb-di-dong').disabled = !ycTb.manHinh;   // (mục 58) không bắt màn hình thì điện thoại vào được sẵn
  $('#tb-hanh-dong').value = ycTb.hanhDong;
  if (document.activeElement !== $('#tb-cho-giay')) $('#tb-cho-giay').value = String(ycTb.choGiay);
  $('#tb-cho-giay').disabled = ycTb.hanhDong !== 'moi-ra';
  const coYc = ycTb.cam || ycTb.manHinh;
  $('#tb-hanh-dong').disabled = !coYc;
  if (!coYc) $('#tb-cho-giay').disabled = true;
  $('#tb-mo-ta').textContent = BatBuocThietBi.moTaCaiDat(ycTb);
  if (!doi) return;
  if (!dau && !dauTien) ghiNhatKy('Thiết bị học sinh: ' + BatBuocThietBi.moTaCaiDat(ycTb));
  veTatCa();
}

async function doiYeuCauTb(body) {
  try {
    const kq = await api(apiLop('/thiet-bi'), { method: 'PUT', body });
    apYeuCauTb(kq);
    if (kq?.canhBao) thongBao(kq.canhBao, 'loi');
  } catch (err) {
    thongBao(err.message, 'loi');
    ycTbJson = ''; apYeuCauTb(ycTb, true);   // trả các ô về cài đặt đang có
  }
}
$('#tb-cam').onchange = (e) => doiYeuCauTb({ cam: e.target.checked });
$('#tb-man').onchange = (e) => doiYeuCauTb({ manHinh: e.target.checked });
$('#tb-di-dong').onchange = (e) => doiYeuCauTb({ choDiDong: e.target.checked });
$('#tb-hanh-dong').onchange = async (e) => {
  if (e.target.value === 'moi-ra' && !await xacNhan(`Học sinh tắt camera / chia sẻ màn hình mà không bật lại trong ${ycTb.choGiay} giây sẽ bị cho ra khỏi lớp (vào lại được khi bật lại). Đồng ý?`)) {
    e.target.value = ycTb.hanhDong;
    return;
  }
  doiYeuCauTb({ hanhDong: e.target.value });
};
$('#tb-cho-giay').onchange = (e) => {
  const g = Math.round(Number(e.target.value));
  if (!Number.isFinite(g) || g < BatBuocThietBi.CHO_TOI_THIEU || g > BatBuocThietBi.CHO_TOI_DA) {
    thongBao(`Thời gian chờ phải từ ${BatBuocThietBi.CHO_TOI_THIEU} tới ${BatBuocThietBi.CHO_TOI_DA} giây.`, 'loi');
    e.target.value = String(ycTb.choGiay);
    return;
  }
  doiYeuCauTb({ choGiay: g });
};

// GET /thiet-bi: cài đặt + học sinh đang tắt (lúc vào lớp / kết nối lại: tin `thiet-bi` có thể đã lỡ).
async function taiThietBi() {
  let kq;
  try { kq = await api(apiLop('/thiet-bi'), { chuyen401: false }); } catch { return; }
  if (!tt.thietBi) apYeuCauTb(kq, true);
  vpTb.clear();
  for (const v of kq?.viPham || []) if (v?.danhTinh) vpTb.set(v.danhTinh, v);
  diDongTb.clear();
  for (const v of kq?.diDong || []) if (v?.danhTinh) diDongTb.add(v.danhTinh);
  veTatCa();
}

// Tin `thiet-bi` của máy chủ: { danhTinh, hoTen, thieu, tu, hetLuc, ketQua: vi-pham | bat-lai | da-roi | moi-ra | di-dong | may-tinh }.
// Máy chủ gửi tin vào mọi phòng của lớp (DieuPhoiLop.Gui) mà người dạy nối cả phòng chính lẫn phòng nhóm → cùng một tin tới nhiều lần: bỏ trùng.
const tinTbCuoi = new Map();   // danh tính → khoá tin thiet-bi gần nhất
function nhanThietBi(tin) {
  if (!tin?.danhTinh) return;
  const khoa = [tin.ketQua, tin.tu, tin.hetLuc, (tin.thieu || []).join()].join('|');
  if (tinTbCuoi.get(tin.danhTinh) === khoa) return;
  tinTbCuoi.set(tin.danhTinh, khoa);
  const ten = tin.hoTen || tenHv(tin.danhTinh);
  const viec = BatBuocThietBi.moTa(tin.thieu);
  // (mục 58) Em vào bằng điện thoại / máy tính bảng, hoặc vào lại bằng máy tính: chỉ đổi dấu 📱, không đụng vi phạm.
  if (tin.ketQua === 'di-dong' || tin.ketQua === 'may-tinh') {
    if (tin.ketQua === 'di-dong') {
      diDongTb.add(tin.danhTinh);
      ghiNhatKy(`📱 ${ten} vào lớp bằng điện thoại / máy tính bảng (không chia sẻ màn hình)`, 'canh');
    } else {
      diDongTb.delete(tin.danhTinh);
      ghiNhatKy(`${ten} vào lại bằng máy tính`);
    }
    veThe(tin.danhTinh);
    return;
  }
  if (tin.ketQua === 'vi-pham') {
    vpTb.set(tin.danhTinh, tin);
    const sau = tin.hetLuc ? ` — sẽ bị cho ra lúc ${gioPhut(tin.hetLuc)} nếu không bật lại` : '';
    ghiNhatKy(`⚠ ${ten} ${viec}${sau}`, 'canh');
    thongBao(`⚠ ${ten} đã ${viec}`);
  } else {
    vpTb.delete(tin.danhTinh);
    if (tin.ketQua === 'bat-lai') ghiNhatKy(`${ten} đã bật lại thiết bị`);
    else if (tin.ketQua === 'moi-ra') {
      ghiNhatKy(`${ten} bị cho ra khỏi lớp vì ${viec} quá lâu (vào lại được khi bật lại)`, 'canh');
      thongBao(`${ten} bị cho ra khỏi lớp vì ${viec} quá lâu`);
    }
  }
  veThe(tin.danhTinh);
}

$('#hien-cam').onchange = () => { chonNhanTatCa(); veTatCa(); };
$('#hien-man').onchange = (e) => {
  chonNhanTatCa(); veTatCa();
  ghiNhatKy(e.target.checked ? 'Hiện màn hình cả lớp (chất lượng thấp)' : 'Tắt hiện màn hình cả lớp');
};
$('#nut-thu-muc').onclick = () => { window.open('/thu-muc.html?lop=' + encodeURIComponent(lopId), '_blank', 'noopener'); };

// ---------- Chia nhóm ----------
let soNhom = 2;
const phanNhom = new Map();   // danh tính → số nhóm (0 = lớp chính)

function tron(ds) {
  for (let i = ds.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [ds[i], ds[j]] = [ds[j], ds[i]]; }
  return ds;
}
// Chia đều, học sinh đang có mặt trước để các nhóm có người ngay.
function chiaNgauNhien() {
  const coMat = tron([...hv.keys()].filter((k) => viTri(k)));
  const vang = tron([...hv.keys()].filter((k) => !viTri(k)));
  [...coMat, ...vang].forEach((k, i) => phanNhom.set(k, (i % soNhom) + 1));
  veHopNhom();
}

function veHopNhom() {
  const noi = $('#noi-nhom');
  if (tt.nhom) {
    const con = demNguoc(tt.nhom.hetLuc);
    noi.replaceChildren(
      taoTheTag('p', {}, `Đang chia ${tt.nhom.ds?.length || 0} nhóm`,
        con ? taoTheTag('span', { class: 'dem-nguoc', id: 'dem-nguoc-hop' }, `còn ${con}`) : ' · không giới hạn thời gian'),
      taoTheTag('div', { class: 'cac-nhom' }, ...(tt.nhom.ds || []).map((n) => taoTheTag('section', {},
        taoTheTag('b', {}, n.ten || `Nhóm ${n.so}`),
        taoTheTag('ul', {}, ...((n.hocVien || []).length
          ? n.hocVien.map((k) => taoTheTag('li', { class: viTri(k) ? '' : 'phu' }, tenHv(k) + (viTri(k) ? '' : ' (chưa vào)')))
          : [taoTheTag('li', { class: 'phu' }, 'Trống')]))))),
      taoTheTag('div', { class: 'hang-nut' },
        taoTheTag('button', { type: 'button', class: 'chinh', onclick: ketThucNhom }, 'Kết thúc chia nhóm')));
    return;
  }
  const hs = [...hv.values()].sort((a, b) => a.hoTen.localeCompare(b.hoTen, 'vi'));
  const oSo = taoTheTag('input', { type: 'number', min: 2, max: 20, value: soNhom, id: 'so-nhom' });
  oSo.onchange = () => {
    soNhom = Math.min(20, Math.max(2, parseInt(oSo.value, 10) || 2));
    for (const [k, v] of phanNhom) if (v > soNhom) phanNhom.set(k, 0);
    veHopNhom();
  };
  const oPhut = taoTheTag('input', { type: 'number', min: 1, max: 600, id: 'phut-nhom', placeholder: 'Không giới hạn' });
  oPhut.value = $('#phut-nhom')?.value || '';
  const luaChon = (k) => {
    const sel = taoTheTag('select', { 'aria-label': 'Nhóm của ' + tenHv(k) },
      taoTheTag('option', { value: '0' }, 'Lớp chính'),
      ...Array.from({ length: soNhom }, (_, i) => taoTheTag('option', { value: String(i + 1) }, `Nhóm ${i + 1}`)));
    sel.value = String(phanNhom.get(k) || 0);
    sel.onchange = () => phanNhom.set(k, Number(sel.value));
    return sel;
  };
  noi.replaceChildren(
    taoTheTag('div', { class: 'hang-nut' },
      taoTheTag('label', { class: 'cong-tac' }, 'Số nhóm', oSo),
      taoTheTag('button', { type: 'button', onclick: chiaNgauNhien }, '🎲 Chia ngẫu nhiên'),
      taoTheTag('label', { class: 'cong-tac' }, 'Thời gian (phút)', oPhut)),
    hs.length
      ? taoTheTag('table', { class: 'bang-nhom' }, taoTheTag('tbody', {}, ...hs.map((st) => taoTheTag('tr', {},
          taoTheTag('td', {}, st.hoTen, viTri(st.danhTinh) ? null : taoTheTag('span', { class: 'phu nho' }, ' (chưa vào)')),
          taoTheTag('td', {}, luaChon(st.danhTinh))))))
      : taoTheTag('p', { class: 'phu' }, 'Lớp chưa có học sinh.'),
    taoTheTag('p', { class: 'phu nho' }, 'Học sinh để ở "Lớp chính" sẽ ở lại phòng chính.'),
    taoTheTag('div', { class: 'hang-nut' },
      taoTheTag('button', { type: 'button', class: 'chinh', onclick: batDauNhom }, 'Bắt đầu chia nhóm')));
}

async function batDauNhom() {
  const ds = Array.from({ length: soNhom }, (_, i) => ({
    ten: `Nhóm ${i + 1}`,
    hocVien: [...phanNhom].filter(([k, v]) => v === i + 1 && hv.has(k)).map(([k]) => k),
  }));
  if (!ds.some((n) => n.hocVien.length)) { thongBao('Chưa xếp học sinh nào vào nhóm. Bấm "Chia ngẫu nhiên" hoặc chọn nhóm cho từng bạn.', 'loi'); return; }
  const phut = parseInt($('#phut-nhom')?.value, 10);
  try {
    await api(apiLop('/nhom'), { method: 'POST', body: { ds, phut: phut > 0 ? phut : null } });
    $('#hop-nhom').hidden = true;
  } catch (err) { thongBao(err.message, 'loi'); }
}
async function ketThucNhom() {
  if (!await xacNhan('Kết thúc chia nhóm và gom mọi học sinh về lớp chính?')) return;
  try { await api(apiLop('/nhom'), { method: 'DELETE' }); $('#hop-nhom').hidden = true; }
  catch (err) { thongBao(err.message, 'loi'); }
}
$('#nut-nhom').onclick = () => { veHopNhom(); $('#hop-nhom').hidden = false; };

// ---------- (v3) Sân khấu: màn hình được trình chiếu / màn hình người dạy / bảng trắng ----------
function ghiThuTuMan(ph, p, pub) {
  if (ph.key === 'chinh' && laGiaoVien(p) && pub.source === S.ScreenShare && pub.trackSid && !thuTuMan.has(pub.trackSid))
    thuTuMan.set(pub.trackSid, ++demMan);
}

function taoBang() {
  if (bang) return;
  bang = taoBangTrang({ apiLop, banDanhTinh: () => ban?.danhTinh || '', coTheVe: () => $('#san-khau').dataset.noiDung === 'bang' });
  thanhBang = taoThanhBang(bang, { nguoiDay: true, apiLop, id: 'thanh-bang' });
  $('#thanh-bang-cho').replaceChildren(thanhBang.el);
}

// Thứ tự (mục 16.1): học sinh được trình chiếu > màn hình người dạy (phát sau cùng, kể cả của mình) > bảng trắng.
// Cam người dạy / chữ chờ không hiện ở sân khấu của người dạy (đã có ô "Bạn"). Chỉ khi đứng ở "Lớp chính".
function chonSanKhau() {
  if (phongDung !== 'chinh') return null;
  const chinh = phongs.get('chinh');
  if (!chinh?.daNoi) return null;
  const r = chinh.room;
  const tc = tt.trinhChieu;
  if (tc?.danhTinh) {
    const pub = r.remoteParticipants.get(tc.danhTinh)?.getTrackPublication(S.ScreenShare);
    const ten = tc.hoTen || tenHv(tc.danhTinh);
    return { noiDung: 'trinh-chieu', track: pub?.track && !pub.isMuted ? pub.track : null, chu: `Đang trình chiếu màn hình của ${ten}`, cho: `Đang tải màn hình của ${ten}…` };
  }
  let tot = null, thuTu = -1;
  const manMinh = minh.man.find((t) => t.kind === 'video');
  if (manMinh) { tot = { noiDung: 'man-hinh-gv', track: manMinh, chu: 'Bạn đang chia sẻ màn hình' }; thuTu = thuTuManMinh; }
  for (const p of r.remoteParticipants.values()) {
    if (!laGiaoVien(p) || p.identity === ban?.danhTinh) continue;
    const pub = p.getTrackPublication(S.ScreenShare);
    if (!pub || pub.isMuted) continue;
    const n = thuTuMan.get(pub.trackSid) ?? 0;
    if (n >= thuTu) { tot = { noiDung: 'man-hinh-gv', track: pub.track || null, chu: `${p.name} đang chia sẻ màn hình`, cho: 'Đang tải màn hình…' }; thuTu = n; }
  }
  if (tot) return tot;
  if (tt.bang?.hien && bang) return { noiDung: 'bang', chu: 'Bảng trắng · cả lớp đang xem' };
  return null;
}

const choSanKhau = new Map();   // chữ chờ → phần tử (không tạo lại mỗi lần vẽ)
function veSanKhau() {
  const el = $('#san-khau');
  const sk = ketThucRoi ? null : chonSanKhau();
  el.hidden = !sk;
  el.dataset.noiDung = sk?.noiDung || '';
  $('#chu-san-khau').textContent = sk?.chu || '';
  $('#dung-trinh-chieu').hidden = sk?.noiDung !== 'trinh-chieu';
  $('#toan-man-san-khau').hidden = !sk?.track;
  $('#thanh-bang-cho').hidden = sk?.noiDung !== 'bang';
  const noi = $('#noi-san-khau');
  // Hết video trên sân khấu khi đang toàn màn hình #noi-san-khau → thoát, không để màn hình đen tới khi bấm Esc.
  const tm = document.fullscreenElement;
  if (!sk?.track && tm && el.contains(tm)) document.exitFullscreen?.().catch(() => {});
  if (!sk) { datCon(noi); return; }
  if (sk.noiDung === 'bang') { datCon(noi, bang.vung); bang.capNhatVe(); return; }
  if (sk.track) { datCon(noi, videoCua(sk.track)); return; }
  if (!choSanKhau.has(sk.cho)) choSanKhau.set(sk.cho, taoTheTag('p', { class: 'cho-gv' }, sk.cho || ''));
  datCon(noi, choSanKhau.get(sk.cho));
}

async function trinhChieu(danhTinh) {
  try {
    const moi = await api(apiLop('/trinh-chieu'), { method: 'POST', body: { danhTinh } });
    if (moi && typeof moi === 'object') apTrangThai(moi);
  } catch (err) { thongBao(err.message, 'loi'); }
}
async function dungTrinhChieu() {
  try {
    const moi = await api(apiLop('/trinh-chieu'), { method: 'DELETE' });
    if (moi && typeof moi === 'object') apTrangThai(moi);
  } catch (err) { thongBao(err.message, 'loi'); }
}
$('#dung-trinh-chieu').onclick = dungTrinhChieu;
// ⛶ Toàn màn hình cho sân khấu (màn hình đang chia sẻ / trình chiếu). Bấm đúp vào video cũng được; Esc để thoát.
$('#toan-man-san-khau').onclick = () => batTatToanMan($('#noi-san-khau'));
$('#noi-san-khau').addEventListener('dblclick', (e) => { if (e.target.tagName === 'VIDEO') batTatToanMan($('#noi-san-khau')); });

$('#nut-bang').onclick = async () => {
  const hien = !tt.bang?.hien;
  const nut = $('#nut-bang');
  nut.disabled = true;
  try {
    const moi = await api(apiLop('/bang/che-do'), { method: 'PUT', body: { hien } });
    if (moi && typeof moi === 'object') apTrangThai(moi);
    if (hien && phongDung !== 'chinh') thongBao('Bảng trắng chỉ hiện ở lớp chính. Bấm "Lớp chính" để vẽ.');
  } catch (err) { thongBao(err.message, 'loi'); }
  nut.disabled = false;
};

// ---------- (v3) Điểm danh ----------
const dd = new Map();            // danh tính → DongDiemDanh
let ddTT = { buoi: null, lyDo: null, daChot: false, chotLuc: null, loiQldt: null, taiXong: false };
const ddDangGui = new Set();

async function taiDiemDanh() {
  try {
    const kq = await api(apiLop('/diem-danh'));
    ddTT = { buoi: kq?.buoi || null, lyDo: kq?.lyDo || null, daChot: !!kq?.daChot, chotLuc: kq?.chotLuc || null, loiQldt: kq?.loiQldt || null, taiXong: true };
    dd.clear();
    for (const r of kq?.hocVien || []) dd.set(r.danhTinh, r);
  } catch (err) {
    if (err.status === 401) return;
    ddTT = { ...ddTT, taiXong: true, loiQldt: 'Không tải được điểm danh: ' + err.message };
  }
  veDiemDanh();
  veTatCa();
}
function nhanDiemDanh(tin) {
  for (const r of tin?.hocVien || []) if (r?.danhTinh) dd.set(r.danhTinh, { ...dd.get(r.danhTinh), ...r });
  if (typeof tin?.daChot === 'boolean') ddTT.daChot = tin.daChot;
  veDiemDanh();
  for (const r of tin?.hocVien || []) veThe(r.danhTinh);
}
// Tab Điểm danh đang mở: tải lại mỗi 20 giây (đang trong lớp / lỗi QLĐT có thể đổi mà không có tin).
setInterval(() => { if (lop && !ketThucRoi && !$('#ben-diem-danh').hidden) taiDiemDanh(); }, 20_000);

const TEN_QLDT = { co_mat: 'có mặt', tre: 'muộn', vang: 'vắng', co_phep: 'có phép' };
function nhanTrangThai(r) {
  switch (r.trangThai) {
    case 'co-mat': return 'Có mặt' + (r.vaoLuc ? ' ' + gioVn(r.vaoLuc) : '');
    case 'muon': return `Muộn ${r.phutMuon ?? '?'} phút` + (r.vaoLuc ? ` (${gioVn(r.vaoLuc)})` : '');
    case 'co-phep': return 'Có phép' + (r.coPhep === 'qldt' ? ' (QLĐT)' : '');
    case 'vang': return 'Vắng';
    default: return 'Chưa vào';
  }
}
function bieuTuongDongBo(r) {
  switch (r.dongBo) {
    case 'da-ghi': return ['✓', 'Đã ghi QLĐT'];
    case 'cho-ghi': return ['⏳', 'Đang ghi'];
    case 'loi': return ['⚠', r.loi || 'Lỗi ghi sang QLĐT'];
    case 'giu-qldt': return ['🔒', `QLĐT đã có: ${TEN_QLDT[r.qldt?.trangThai] || r.qldt?.trangThai || '?'} – ${r.qldt?.ghiChu || ''}`];
    default: return null;
  }
}

function veDiemDanh() {
  const coBuoi = !!ddTT.buoi;
  const buoiChu = coBuoi
    ? 'Buổi học: ' + (ddTT.buoi.nhan || '') + (ddTT.daChot ? ' · Đã chốt' + (ddTT.chotLuc ? ' lúc ' + gioVn(ddTT.chotLuc) : '') : '')
    : ddTT.taiXong ? 'Không có buổi học trong QLĐT lúc này nên không điểm danh.' : 'Đang tải…';
  $('#dd-buoi').textContent = buoiChu;
  $('#dd-buoi').classList.toggle('phu', !coBuoi);
  const ds = [...dd.values()].sort((a, b) => String(a.hoTen || '').localeCompare(String(b.hoTen || ''), 'vi'));
  const dem = { 'co-mat': 0, muon: 0, 'chua-vao': 0, 'co-phep': 0, vang: 0 };
  for (const r of ds) dem[r.trangThai in dem ? r.trangThai : 'chua-vao']++;
  $('#dd-tom-tat').textContent = coBuoi
    ? `Có mặt ${dem['co-mat']} · Muộn ${dem.muon} · Chưa vào ${dem['chua-vao']} · Có phép ${dem['co-phep']} · Vắng ${dem.vang}`
    : '';
  $('#dd-tom-tat').hidden = !coBuoi;
  $('#dd-loi').textContent = ddTT.loiQldt || '';
  $('#dd-loi').hidden = !ddTT.loiQldt;
  thayCon($('#dd-ds'), ds.map((r) => {
    const coTheTich = coBuoi && ['chua-vao', 'vang', 'co-phep'].includes(r.trangThai);
    let o = null;
    if (coTheTich) {
      const chk = taoTheTag('input', {
        type: 'checkbox', class: 'co-phep',
        disabled: r.coPhep === 'qldt' || r.dongBo === 'giu-qldt' || ddDangGui.has(r.danhTinh),
        'aria-label': 'Có phép: ' + (r.hoTen || ''),
      });
      chk.checked = r.trangThai === 'co-phep';
      chk.onchange = () => tichCoPhep(r.danhTinh, chk.checked);
      o = taoTheTag('label', { class: 'cong-tac nho' }, chk, ' Có phép');
    }
    const bt = coBuoi ? bieuTuongDongBo(r) : null;
    return taoTheTag('li', { 'data-danh-tinh': r.danhTinh, 'data-trang-thai': r.trangThai || 'chua-vao', class: r.dangTrongLop ? 'trong-lop' : '' },
      taoTheTag('span', { class: 'ten' }, r.hoTen || r.danhTinh),
      taoTheTag('span', { class: 'nhan-dd' }, nhanTrangThai(r)),
      o,
      bt ? taoTheTag('span', { class: 'dong-bo', title: bt[1], 'aria-label': bt[1] }, bt[0]) : null);
  }));
  if (!ds.length) $('#dd-ds').append(taoTheTag('li', { class: 'phu' }, 'Lớp chưa có học sinh.'));
  $('#dd-ghi-lai').hidden = !coBuoi || !ds.some((r) => r.dongBo === 'loi' || r.dongBo === 'cho-ghi');
}

async function tichCoPhep(danhTinh, coPhep) {
  ddDangGui.add(danhTinh);
  veDiemDanh();
  try {
    const r = await api(apiLop('/diem-danh/co-phep'), { method: 'POST', body: { danhTinh, coPhep } });
    if (r?.danhTinh) dd.set(r.danhTinh, r);
    ghiNhatKy(`${tenHv(danhTinh)}: ${coPhep ? 'đánh dấu có phép' : 'bỏ có phép'}`);
  } catch (err) { if (err.status !== 401) thongBao(err.message, 'loi'); }
  ddDangGui.delete(danhTinh);
  veDiemDanh();
  veThe(danhTinh);
}

$('#dd-ghi-lai').onclick = async () => {
  const nut = $('#dd-ghi-lai');
  nut.disabled = true;
  try {
    const kq = await api(apiLop('/diem-danh/dong-bo'), { method: 'POST' });
    for (const r of kq?.hocVien || []) if (r?.danhTinh) dd.set(r.danhTinh, r);
    veDiemDanh();
  } catch (err) { if (err.status !== 401) thongBao(err.message, 'loi'); }
  nut.disabled = false;
};

// ---------- Ghi hình ----------
function capNhatNutGhi() {
  const nut = $('#nut-ghi');
  nut.classList.toggle('dang', !!tt.ghiHinh);
  nut.textContent = tt.ghiHinh ? 'Dừng ghi hình' : 'Ghi hình';
  $('#tt-ghi').hidden = !tt.ghiHinh;
  $('#tt-ghi').textContent = tt.ghiTuDong ? 'Đang ghi hình (tự động)' : 'Đang ghi hình';
}
$('#nut-ghi').onclick = async () => {
  const dangGhi = !!tt.ghiHinh;
  if (dangGhi && !await xacNhan(tt.buoi ? 'Dừng ghi hình? Trong buổi này lớp sẽ không tự ghi lại nữa (bạn vẫn bật tay được).' : 'Dừng ghi hình?')) return;
  const nut = $('#nut-ghi');
  nut.disabled = true;
  try {
    await api(apiLop('/ghi-hinh'), { method: dangGhi ? 'DELETE' : 'POST' });
    thongBao(dangGhi ? 'Đã dừng ghi hình' : 'Đang ghi hình phòng chính');
  } catch (err) { thongBao(err.message, 'loi'); }
  nut.disabled = false;
};

const coDep = (b) => (b >= 1 << 30 ? (b / (1 << 30)).toFixed(2) + ' GB' : b >= 1 << 20 ? (b / (1 << 20)).toFixed(1) + ' MB' : Math.max(1, Math.round(b / 1024)) + ' KB');
async function veBanGhi() {
  const noi = $('#noi-ban-ghi');
  noi.replaceChildren(taoTheTag('p', { class: 'phu' }, 'Đang tải…'));
  try {
    const kq = await api(apiLop('/ghi-hinh'));
    const files = [...(kq.files || [])];   // máy chủ đã xếp mới nhất trước
    thayCon(noi,
      kq.dangGhi ? taoTheTag('p', { class: 'dang-ghi' }, 'Đang ghi' + (kq.batDauLuc ? ' từ ' + gioNgan(kq.batDauLuc) : '')) : null,
      files.length
        ? taoTheTag('ul', { class: 'cac-lop' }, ...files.map((f) => {
            const url = apiLop('/ghi-hinh/' + encodeURIComponent(f.ten));
            return taoTheTag('li', {},
              taoTheTag('div', {}, taoTheTag('b', {}, f.ten),
                taoTheTag('div', { class: 'phu nho' }, [f.buoiLuc ? 'Buổi ' + ngayGioVn(f.buoiLuc) : '', f.luc ? new Date(f.luc).toLocaleString('vi-VN') : '', f.coByte != null ? coDep(f.coByte) : ''].filter(Boolean).join(' · '))),
              taoTheTag('div', { class: 'hang-nut nho' },
                taoTheTag('a', { class: 'nut', href: url, target: '_blank', rel: 'noopener' }, 'Xem'),
                taoTheTag('a', { class: 'nut', href: url, download: f.ten }, 'Tải về')));
          }))
        : taoTheTag('p', { class: 'phu' }, 'Chưa có bản ghi nào.'));
  } catch (err) { noi.replaceChildren(taoTheTag('p', { class: 'loi' }, err.message)); }
}
$('#nut-ban-ghi').onclick = () => { $('#hop-ban-ghi').hidden = false; veBanGhi(); };

// ---------- Chat ----------
function veGuiToi() {
  const sel = $('#gui-toi');
  const cu = sel.value;
  const hs = [...hv.values()].sort((a, b) => a.hoTen.localeCompare(b.hoTen, 'vi'));
  sel.replaceChildren(taoTheTag('option', { value: '' }, 'Gửi cả lớp'),
    ...hs.map((st) => taoTheTag('option', { value: st.danhTinh }, 'Riêng: ' + st.hoTen)));
  sel.value = hv.has(cu) ? cu : '';
  $('#f-chat').classList.toggle('rieng', !!sel.value);
}
function chonGuiToi(danhTinh) {
  moBen('chat');
  $('#gui-toi').value = danhTinh;
  $('#f-chat').classList.toggle('rieng', !!danhTinh);
  $('#o-nhap').focus();
}
$('#gui-toi').onchange = (e) => $('#f-chat').classList.toggle('rieng', !!e.target.value);

$('#f-chat').addEventListener('submit', async (e) => {
  e.preventDefault();
  const o = $('#o-nhap');
  const noiDung = o.value.trim();
  if (!noiDung) return;
  const toi = $('#gui-toi').value;
  $('#nut-gui').disabled = true;
  try {
    const tin = await api(apiLop('/chat'), { method: 'POST', body: toi ? { noiDung, toi } : { noiDung } });
    chat.them(tin);
    o.value = '';
  } catch (err) { thongBao(err.message, 'loi'); }
  $('#nut-gui').disabled = false;
  o.focus();
});

$('#che-do-chat').onchange = async (e) => {
  const cheDo = e.target.value;
  try {
    await api(apiLop('/che-do-chat'), { method: 'PUT', body: { cheDo } });
    tt = { ...tt, cheDoChat: cheDo };
    ghiNhatKy('Chat: ' + e.target.selectedOptions[0].textContent.toLowerCase());
  } catch (err) { e.target.value = tt.cheDoChat || 'ca-lop'; thongBao(err.message, 'loi'); }
};

function moBen(ten) {
  for (const b of document.querySelectorAll('.tab-ben button')) b.classList.toggle('dang', b.dataset.ben === ten);
  $('#ben-chat').hidden = ten !== 'chat';
  $('#ben-diem-danh').hidden = ten !== 'diem-danh';
  $('#ben-nhat-ky').hidden = ten !== 'nhat-ky';
  $('#ben-cau-hoi').hidden = ten !== 'cau-hoi';
  if ($('#ben-ai')) $('#ben-ai').hidden = ten !== 'ai';
  if (ten === 'ai') { ai.chuaXem = 0; veChuaXemAi(); }
  if (ten === 'diem-danh' && lop) taiDiemDanh();
  if (ten === 'chat') { chuaDoc = 0; $('#chua-doc').hidden = true; const ds = $('#ds-tin'); ds.scrollTop = ds.scrollHeight; }
  capNhatNutBen();
}
for (const b of document.querySelectorAll('.tab-ben button')) b.onclick = () => moBen(b.dataset.ben);
// Nút Chat / Điểm danh ở góc phải thanh dưới (kiểu Meet): bảng đang mở thì bấm để thu bảng bên, không thì mở đúng tab.
const benDangMo = (ten) => !$('#lop').classList.contains('an-ben') && !!$('#ben-' + ten) && !$('#ben-' + ten).hidden;
function capNhatNutBen() {
  for (const n of document.querySelectorAll('[data-mo-ben]')) {
    const dang = benDangMo(n.dataset.moBen);
    n.classList.toggle('dang', dang);
    n.setAttribute('aria-pressed', String(dang));
  }
  $('#nut-ben-chat').classList.toggle('co-tin', chuaDoc > 0);
  $('#nut-ben-ai')?.classList.toggle('co-tin', ai.chuaXem > 0);
}
for (const n of document.querySelectorAll('[data-mo-ben]')) {
  n.onclick = () => {
    const ten = n.dataset.moBen;
    if (benDangMo(ten)) { $('#lop').classList.add('an-ben'); capNhatNutBen(); return; }
    $('#lop').classList.remove('an-ben');
    moBen(ten);
  };
}
function baoTinMoi() {
  if (benDangMo('chat')) return;
  chuaDoc++;
  $('#chua-doc').textContent = String(chuaDoc);
  $('#chua-doc').hidden = false;
  capNhatNutBen();
}

// ---------- Camera, mic, màn hình của mình ----------
// (mục 54) Cam / mic của người dạy KHÔNG bắt buộc: thiếu thiết bị / chưa cho quyền / máy khác đang dùng thì vẫn ở lớp,
// chỉ ghi trạng thái (ThietBi trong thiet-bi.js) để hiện ở ô "Bạn" và title nút; bấm nút là thử lại. Cắm thiết bị
// (devicechange) hoặc cho quyền (permissions change) thì gỡ trạng thái và nhắc bấm bật.
const thietBi = { cam: '', mic: '' };
function capNhatNutMinh() {
  $('#nut-cam').classList.toggle('bat', !!minh.cam);
  $('#nut-mic').classList.toggle('bat', !!minh.mic);
  $('#nut-man').classList.toggle('bat', minh.man.length > 0);
  $('#nut-man').textContent = minh.man.length ? 'Dừng chia sẻ màn hình' : 'Chia sẻ màn hình';
  // Chữ nút (ẩn) làm title + aria-label (caiThanhDuoi) → ghi kèm lý do khi thiếu thiết bị.
  for (const [k, nut, bat, tat] of [['cam', '#nut-cam', 'Bật camera', 'Tắt camera'], ['mic', '#nut-mic', 'Bật mic', 'Tắt mic']]) {
    const tt = minh[k] ? '' : thietBi[k];
    $(nut).classList.toggle('thieu', !!tt);
    $(nut).textContent = minh[k] ? tat : tt ? `${bat} (${ThietBi.moTa(k, tt).toLowerCase()} – bấm để thử lại)` : bat;
  }
  const chu = ThietBi.tomTat({ cam: minh.cam ? '' : thietBi.cam, mic: minh.mic ? '' : thietBi.mic });
  $('#tt-thiet-bi').textContent = chu;
  $('#tt-thiet-bi').hidden = !chu;
  veSanKhau();
}

// Ghi trạng thái một thiết bị; vừa dùng được lại thì nhắc (không tự bật: thầy cô có thể đang cố ý tắt).
function datThietBi(k, moi, nhacKhiCoLai = true) {
  const cu = thietBi[k];
  if (cu === moi) return;
  thietBi[k] = moi;
  if (moi) ghiNhatKy(ThietBi.moTa(k, moi), 'canh');
  else if (nhacKhiCoLai && ThietBi.vuaCoLai(cu, moi) && !minh[k] && !ketThucRoi)
    thongBao(k === 'cam' ? 'Đã có camera. Bấm “Bật camera” để bật.' : 'Đã có micro. Bấm “Bật mic” để bật.');
  capNhatNutMinh();
}
// Không bật được cam / mic: ghi trạng thái; báo cách bật lại khi chính thầy cô bấm (lúc vào lớp chỉ hiện trạng thái).
function loiThietBi(k, err, baoNgay) {
  const tt = ThietBi.phanLoaiLoi(err);
  if (tt === 'loi') console.warn('bật', k, err);
  datThietBi(k, tt);
  if (baoNgay) thongBao(`${ThietBi.moTa(k, tt)}. ${ThietBi.goiY(k, tt)}`, tt === 'loi' ? 'loi' : '');
}
async function kiemThietBi() {
  let ds;
  try { ds = await navigator.mediaDevices?.enumerateDevices?.(); } catch { return; }
  if (!ds) { for (const k of ['cam', 'mic']) if (!thietBi[k]) datThietBi(k, 'khong-ho-tro'); return; }
  for (const k of ['cam', 'mic']) {
    if (minh[k]) continue;
    let moi = ThietBi.theoDanhSach(k, ds, thietBi[k]);
    if (quyenTb[k]?.state === 'denied') moi = ThietBi.theoQuyen('denied', moi);   // đã chặn từ trước: báo ngay, chưa cần bấm
    datThietBi(k, moi);
  }
}
navigator.mediaDevices?.addEventListener?.('devicechange', () => { if (lop) kiemThietBi(); });
// Chrome / Edge / Safari: biết khi thầy cô cho (hoặc chặn) quyền ở ổ khoá mà không cần tải lại trang. Firefox không có tên
// 'camera' / 'microphone' → bỏ qua, bấm nút là thử lại.
const quyenTb = { cam: null, mic: null };
for (const [k, ten] of [['cam', 'camera'], ['mic', 'microphone']]) {
  navigator.permissions?.query({ name: ten }).then((q) => {
    quyenTb[k] = q;
    q.onchange = () => { if (lop && !minh[k]) datThietBi(k, ThietBi.theoQuyen(q.state, thietBi[k])); };
  }).catch(() => {});
}

const xinCam = () => LK.createLocalVideoTrack({ resolution: LK.VideoPresets.h720.resolution, facingMode: 'user' });
async function ganCam(t) {
  minh.cam = t;
  datThietBi('cam', '', false);
  t.attach($('#cam-minh'));
  t.on(LK.TrackEvent.Ended, () => xepHang(async () => { if (minh.cam === t) await tatCam(); }));
  await phatOPhongDung(t, { source: S.Camera, simulcast: true });
}
async function batCam() {
  let t;
  try { t = await xinCam(); } catch (err) { loiThietBi('cam', err, true); return; }
  await ganCam(t);
}

// Bật cam lúc vào lớp KHÔNG đi qua hàng đợi: hộp hỏi quyền camera có thể nằm đó rất lâu, chặn cả đổi phòng / mic / màn hình.
// Xin được rồi mới xếp hàng để phát ở phòng đang đứng. Không có cam / từ chối quyền: vẫn ở lớp, chỉ hiện trạng thái.
let dangXinCamDau = false;
async function batCamLucDau() {
  dangXinCamDau = true;
  let t;
  try { t = await xinCam(); }
  catch (err) { loiThietBi('cam', err, false); return; }
  finally { dangXinCamDau = false; capNhatNutMinh(); kiemThietBi(); }
  xepHang(async () => {
    if (minh.cam || ketThucRoi) { t.stop(); return; }   // đã tự bật trong lúc chờ / lớp đã kết thúc
    await ganCam(t);
  });
}
async function tatCam() {
  const t = minh.cam;
  if (!t) return;
  minh.cam = null;
  await goOPhongDung(t);
  t.detach($('#cam-minh'));
  $('#cam-minh').srcObject = null;
  t.stop();
}
async function batMic() {
  let t;
  try { t = await LK.createLocalAudioTrack({ echoCancellation: true, noiseSuppression: true }); }
  catch (err) { loiThietBi('mic', err, true); return; }
  minh.mic = t;
  datThietBi('mic', '', false);
  t.on(LK.TrackEvent.Ended, () => xepHang(async () => { if (minh.mic === t) await tatMic_(); }));
  await phatOPhongDung(t, { source: S.Microphone });
}
async function tatMic_() {
  const t = minh.mic;
  if (!t) return;
  minh.mic = null;
  await goOPhongDung(t);
  t.stop();
}
async function batManHinh() {
  const ds = await LK.createLocalScreenTracks({ audio: true, resolution: LK.ScreenSharePresets.h1080fps15.resolution, contentHint: 'detail' });
  minh.man = ds;
  thuTuManMinh = ++demMan;
  const video = ds.find((t) => t.kind === 'video');
  video?.on(LK.TrackEvent.Ended, () => xepHang(async () => { if (minh.man.includes(video)) await tatManHinh(); }));
  for (const t of ds) await phatOPhongDung(t, { source: t.kind === 'audio' ? S.ScreenShareAudio : S.ScreenShare });
}
async function tatManHinh() {
  const ds = minh.man;
  minh.man = [];
  for (const t of ds) { await goOPhongDung(t); t.stop(); }
}
$('#nut-cam').onclick = () => { if (!dangXinCamDau) xepHang(() => (minh.cam ? tatCam() : batCam())); };
$('#nut-mic').onclick = () => xepHang(() => (minh.mic ? tatMic_() : batMic()));
$('#nut-man').onclick = () => xepHang(() => (minh.man.length ? tatManHinh() : batManHinh()));

function dungTatCa() {
  ketThucRoi = true;
  for (const ph of phongs.values()) { ph.dangRoi = true; ph.room.disconnect(false); }
  phongs.clear();
  minh.cam?.stop(); minh.mic?.stop(); minh.man.forEach((t) => t.stop());
  minh.cam = null; minh.mic = null; minh.man = [];
}
function hienKetThuc(chu, phu = '', choVaoLai = false) {
  dungTatCa();
  veSanKhau();
  for (const id of ['#hop-xem', '#hop-nhom', '#hop-ban-ghi']) $(id).hidden = true;
  $('#ket-thuc-chu').textContent = chu;
  $('#ket-thuc-phu').textContent = phu;
  $('#nut-vao-lai').hidden = !choVaoLai;
  $('#ket-thuc').hidden = false;
}
$('#nut-vao-lai').onclick = () => location.reload();
$('#nut-roi').onclick = () => { dungTatCa(); location.href = '/'; };
$('#dong-lop').onclick = async () => {
  if (!await xacNhan('Kết thúc lớp? Mọi học sinh sẽ bị ngắt kết nối, nhóm và ghi hình (nếu có) đều dừng.')) return;
  try {
    const kq = await api(apiLop('/ket-thuc'), { method: 'POST' });
    const d = kq?.diemDanh;
    loiKetThuc = !d ? '' : d.daChot ? 'Đã chốt điểm danh sang QLĐT.' : d.loi ? 'Điểm danh chưa ghi xong sang QLĐT: ' + d.loi + ' (máy chủ sẽ tự gửi lại).' : '';
    if (ketThucRoi && !$('#ket-thuc').hidden && loiKetThuc) $('#ket-thuc-phu').textContent = loiKetThuc;
    setTimeout(() => { if (!ketThucRoi) hienKetThuc('Lớp học đã kết thúc', loiKetThuc); }, 3000);
  } catch (err) { thongBao(err.message, 'loi'); }
};

// Đóng hộp bằng nút "Đóng" hoặc Esc.
for (const b of document.querySelectorAll('.dong-hop')) b.onclick = () => { b.closest('.phu-kin').hidden = true; };
document.addEventListener('keydown', (e) => {
  if (e.key !== 'Escape') return;
  if (!$('#hop-xem').hidden) dongXem();
  else for (const id of ['#hop-nhom', '#hop-ban-ghi']) $(id).hidden = true;
});

function ghiNhatKy(chu, loai = '') {
  const ds = $('#nhat-ky');
  ds.prepend(taoTheTag('li', { class: loai }, taoTheTag('time', {}, gioPhut()), ' ', chu));
  while (ds.children.length > 300) ds.lastChild.remove();
}

// ---------- (v4) Giám sát AI ----------
const TRANG_THAI_AI = { hoc: 'Đang học', 'khong-ro': 'Không rõ', choi: 'Có thể đang chơi', 'vang-mat': 'Vắng mặt' };
const TEN_NHAN_AI = { code: 'viết code', 'hoc-code': 'web học code', 'tai-lieu': 'tài liệu', game: 'trò chơi', video: 'xem video',
  'mang-xa-hoi': 'mạng xã hội / chat', khac: 'khác' };
// Lựa chọn khi bấm Sai (giá trị gửi `nhanDung`).
const NHAN_DUNG_AI = [['hoc', 'Học'], ['code', 'Viết code'], ['hoc-code', 'Web học code'], ['tai-lieu', 'Tài liệu'], ['game', 'Trò chơi'],
  ['video', 'Xem video'], ['mang-xa-hoi', 'Mạng xã hội'], ['khac', 'Khác']];
const TEN_TAT_CAM = { cham: 'máy chậm nên tự tắt', loi: 'lỗi nên tự tắt', 'thieu-thu-vien': 'thiếu thư viện', 'khong-cam': 'camera đang tắt',
  'khong-ho-tro': 'trình duyệt không chạy được AI' };
// (v6, mục 49) Thẻ "sức máy" của học sinh: [chữ, giải thích (title)]. Bậc `day-du` không hiện.
const MAY_MAN_HINH = {
  nhe: ['AI nhẹ', (m) => `Máy chạy chậm nên AI chỉ xem màn hình mỗi ${m.chuKyGiay || 60} giây`],
  'dang-tai': ['Đang tải AI', () => 'Máy học sinh đang tải mô hình AI (lần đầu khoảng 45 MB)'],
  'may-yeu': ['Máy yếu — tắt AI màn hình', () => 'Máy học sinh quá chậm nên AI màn hình đã tắt; vẫn xem trực tiếp / kiểm tra bằng ảnh được'],
  'khong-ho-tro': ['Trình duyệt không chạy được AI', () => 'Trình duyệt của học sinh thiếu tính năng cần cho AI màn hình (WebAssembly SIMD / Worker / OffscreenCanvas)'],
  'thieu-thu-vien': ['Máy chủ thiếu mô hình AI', () => 'Máy học sinh không tải được mô hình AI từ máy chủ (chạy lại bước cài mô hình AI)'],
  loi: ['AI màn hình lỗi', () => 'AI màn hình trên máy học sinh bị lỗi nên đã tắt'],
  'khong-chia-se': ['Không chia sẻ màn hình', () => 'Học sinh không chia sẻ màn hình nên AI không xem được'],
  'mat-tin-hieu': ['Chưa nhận kết quả AI màn hình', () => 'Máy chủ không nhận được kết quả AI màn hình của học sinh này một lúc rồi (mạng chập chờn hoặc bị chặn)'],
};
const MAY_CAM = {
  nhe: ['AI camera nhẹ', () => 'Máy chạy chậm nên AI xem camera thưa hơn'],
  'toi-thieu': ['AI camera tối thiểu', () => 'Máy chậm nên AI camera chỉ xem có mặt / nhìn ngang; không xét cúi, nhắm mắt, điện thoại'],
  cham: ['Máy yếu — tắt AI camera', () => 'Máy học sinh quá chậm nên AI camera đã tắt'],
};
const CUA_SO_DAI_AI_MS = 30 * 60_000;
const duongDanAnhAi = (ten) => apiLop('/ai/anh/' + encodeURIComponent(ten));
// Dòng AI của học sinh chỉ hiện khi tính năng bật và lớp đang giám sát.
const dongAiHien = (danhTinh) => (ai.bat && ai.giamSat ? ai.hv.get(danhTinh) || null : null);

async function taiAi() {
  const lan = ++ai.taiLan;
  let kq;
  try { kq = await api(apiLop('/ai'), { chuyen401: false }); }
  catch { return; }   // máy chủ cũ / lỗi: giữ phần AI ẩn
  if (lan !== ai.taiLan) return;
  ai.bat = !!kq?.bat;
  if (!ai.bat) { goPhanAi(); return; }
  ai.giamSat = !!kq.lop?.giamSat;
  ai.lamGame = !!kq.lop?.lamGame;
  ai.baoChat = kq.lop?.baoChat !== false;
  ai.hv.clear();
  for (const d of kq.hocVien || []) if (d?.danhTinh) ai.hv.set(d.danhTinh, d);
  const ds = [...(kq.canhBao || [])].sort((a, b) => Date.parse(b.luc) - Date.parse(a.luc));
  ai.canhBao.clear();
  for (const c of ds.reverse()) if (c?.id) ai.canhBao.set(c.id, c);   // cũ → mới; vẽ thì đảo
  hienPhanAi();
  veDsAi();
  veTatCa();
}

// Toàn cục tắt (`NhanDien:Bat = false`): gỡ hẳn mọi phần AI khỏi trang.
function goPhanAi() {
  if ($('#ben-ai') && !$('#ben-ai').hidden) moBen('chat');
  for (const e of [...document.querySelectorAll('.muc-ai'), $('[data-ben="ai"]'), $('#nut-ben-ai'), $('#ben-ai')]) e?.remove();
  ai.hv.clear(); ai.canhBao.clear(); ai.li.clear();
  capNhatNutBen();
  veTatCa();
}

function hienPhanAi() {
  for (const e of document.querySelectorAll('.muc-ai')) e.hidden = !ai.bat;
  const tab = $('[data-ben="ai"]'), nut = $('#nut-ben-ai');
  if (tab) tab.hidden = !ai.bat;
  if (nut) nut.hidden = !ai.bat;
  if ($('#ai-giam-sat')) $('#ai-giam-sat').checked = ai.giamSat;
  if ($('#ai-lam-game')) { $('#ai-lam-game').checked = ai.lamGame; }
  if ($('#ai-bao-chat')) { $('#ai-bao-chat').checked = ai.baoChat; $('#ai-bao-chat').disabled = !ai.giamSat; }
  // (v7) Nút "AI" ở thanh nổi: xanh khi lớp đang giám sát.
  $('#nut-ai')?.classList.toggle('bat', ai.bat && ai.giamSat);
  veTinhTrangAi();
  veChuaXemAi();
}

function veTinhTrangAi() {
  const e = $('#ai-tinh-trang'), eNut = $('#ai-tinh-trang-nut');
  if (!e && !eNut) return;
  const n = [...hv.keys()].filter((k) => viTri(k)).length;
  // Máy (học sinh đang trong lớp) tắt AI màn hình, không tính lúc đang tải mô hình.
  const k = [...ai.hv.values()].filter((d) => d?.may?.manHinh?.bac === 'tat' && d.may.manHinh.lyDo !== 'dang-tai' && viTri(d.danhTinh)).length;
  const chu = !ai.giamSat ? 'Giám sát AI đang tắt'
    : `Đang giám sát · ${n} học sinh` + (k > 0 ? ` · ${k} máy tắt AI màn hình` : '') + (ai.lamGame ? ' · lớp làm game' : '');
  for (const o of [e, eNut]) {
    if (!o) continue;
    o.textContent = chu;
    o.dataset.trangThai = !ai.giamSat ? 'tat' : 'dang';
  }
}

function veChuaXemAi() {
  const e = $('#ai-chua-xem');
  if (e) { e.textContent = String(ai.chuaXem); e.hidden = ai.chuaXem <= 0; }
  $('#nut-ben-ai')?.classList.toggle('co-tin', ai.chuaXem > 0);
}

// Metadata lớp (`TrangThaiLop.ai`) đổi: đồng bộ hai công tắc; bật thì tải lại dòng AI, tắt thì xoá (máy chủ cũng xoá).
function apAiTuTrangThai(dau) {
  if (!tt.ai || !ai.bat) return;
  const gs = !!tt.ai.giamSat, lg = !!tt.ai.lamGame;
  const doiGs = gs !== ai.giamSat, doiLg = lg !== ai.lamGame;
  if (!doiGs && !doiLg) return;
  ai.taiLan++;   // GET /ai đang bay (tính trước thay đổi này) không được ghi đè giamSat / lamGame mới
  ai.giamSat = gs; ai.lamGame = lg;
  if (!dau && doiGs) ghiNhatKy(gs ? '🤖 Bật giám sát AI' : 'Tắt giám sát AI');
  if (!dau && doiLg) ghiNhatKy(lg ? 'Lớp học làm game: không báo trò chơi' : 'Tắt "Lớp học làm game"');
  if (doiGs) { ai.hv.clear(); if (gs) taiAi(); }
  hienPhanAi();
}

// Áp ba công tắc mới (từ PUT /ai/cai-dat của mình hoặc topic `ai-cai-dat` do người dạy khác đổi). Ghi nhật ký khi có đổi.
function apCaiDatAi(kq) {
  if (!kq || typeof kq !== 'object') return;
  const gs = 'giamSat' in kq ? !!kq.giamSat : ai.giamSat;
  const lg = 'lamGame' in kq ? !!kq.lamGame : ai.lamGame;
  const bc = 'baoChat' in kq ? kq.baoChat !== false : ai.baoChat;
  const gsCu = ai.giamSat, lgCu = ai.lamGame, bcCu = ai.baoChat;
  if (gsCu !== gs || lgCu !== lg) ai.taiLan++;   // bỏ GET /ai đang bay (như apAiTuTrangThai)
  ai.giamSat = gs; ai.lamGame = lg; ai.baoChat = bc;
  tt = { ...tt, ai: { giamSat: gs, lamGame: lg } };
  if (gsCu !== gs) { ghiNhatKy(gs ? '🤖 Bật giám sát AI' : 'Tắt giám sát AI'); ai.hv.clear(); if (gs) taiAi(); }
  if (lgCu !== lg) ghiNhatKy(lg ? 'Lớp học làm game: không báo trò chơi' : 'Tắt "Lớp học làm game"');
  if (bcCu !== bc) ghiNhatKy(bc ? 'Bật báo cảnh báo AI vào chat' : 'Tắt báo cảnh báo AI vào chat');
  hienPhanAi();
  if (gsCu !== gs || lgCu !== lg) veTatCa();
}

async function doiCaiDatAi(body, o, giaTriCu) {
  try {
    const kq = await api(apiLop('/ai/cai-dat'), { method: 'PUT', body });
    apCaiDatAi(kq);
    // Đã lưu nhưng phát metadata cho học sinh lỗi (máy chủ tự phát lại ở chu kỳ sau).
    if (kq?.canhBao) thongBao(kq.canhBao, 'loi');
  } catch (err) {
    o.checked = giaTriCu;
    if (err.status !== 401) thongBao('Không đổi được cài đặt giám sát AI: ' + err.message, 'loi');
  }
}
// Topic `ai-cai-dat` {giamSat, lamGame, baoChat}: người dạy khác (hoặc chính mình) vừa đổi công tắc.
function nhanCaiDatAi(tin) {
  if (!ai.bat) return;
  apCaiDatAi(tin);
}
$('#ai-giam-sat').onchange = async (e) => {
  const bat = e.target.checked;
  if (bat && !ai.daHoiBat) {
    if (!await xacNhan('Học sinh sẽ thấy thông báo lớp đang được giám sát AI. Bật?')) { e.target.checked = false; return; }
    ai.daHoiBat = true;
  }
  doiCaiDatAi({ giamSat: bat }, e.target, !bat);
};
$('#ai-lam-game').onchange = (e) => doiCaiDatAi({ lamGame: e.target.checked }, e.target, !e.target.checked);
$('#ai-bao-chat').onchange = (e) => doiCaiDatAi({ baoChat: e.target.checked }, e.target, !e.target.checked);

// Tin `ai`: các dòng vừa đổi.
function nhanDongAi(tin) {
  if (!ai.bat) return;
  for (const d of tin?.hocVien || []) {
    if (!d?.danhTinh) continue;
    ai.hv.set(d.danhTinh, d);
    veThe(d.danhTinh);
  }
  veTinhTrangAi();
}

// Chi tiết cho title của huy hiệu: "Màn hình: trò chơi (roblox) 93% · 14:30:12; Camera: thấy mặt, không điện thoại".
function chiTietAi(d) {
  const phan = [];
  const m = d.manHinh;
  if (m) {
    const tu = (m.tuKhoa || []).slice(0, 2);
    const pt = Number.isFinite(+m.doTinCay) ? ` ${Math.round(m.doTinCay * 100)}%` : '';
    phan.push(m.bac === 'tat' || !m.nhan ? 'Màn hình: AI đang tắt trên máy học sinh'
      : `Màn hình: ${TEN_NHAN_AI[m.nhan] || m.nhan}${tu.length ? ` (${tu.join(', ')})` : ''}${pt}${m.luc ? ' · ' + gioPhut(m.luc) : ''}`);
  } else phan.push('Màn hình: chưa có kết quả');
  const c = d.cam;
  if (c?.tat) phan.push('Camera: không phân tích (' + (TEN_TAT_CAM[c.tat] || c.tat) + ')');
  else if (c) {
    const y = [c.coMat ? 'thấy mặt' : 'không thấy mặt'];
    if (c.nhieuMat) y.push('nhiều người');
    if (c.nhinNgoai) y.push('nhìn ra chỗ khác');
    if (c.nhamMat) y.push('nhắm mắt');
    y.push(c.dienThoai ? 'có điện thoại' : 'không điện thoại');
    phan.push('Camera: ' + y.join(', '));
  } else phan.push('Camera: chưa có tín hiệu');
  if (d.tabAn) phan.push('Đang ở tab khác');
  return phan.join('; ') + (laBacNhe(d) ? ' · AI: bậc nhẹ' : '');
}

const laBacNhe = (d) => d?.may?.manHinh?.bac === 'nhe' || d?.manHinh?.bac === 'nhe'
  || d?.may?.cam?.bac === 'nhe' || d?.may?.cam?.bac === 'toi-thieu';

// Huy hiệu trạng thái AI + (v6) thẻ sức máy `span.ai-may` (chỉ khi khác `day-du`). Trả mảng (taoTheTag làm phẳng).
function huyHieuAi(danhTinh) {
  const d = dongAiHien(danhTinh);
  if (!d) return null;
  return [
    TRANG_THAI_AI[d.trangThai]
      ? taoTheTag('span', { class: 'ai-nhan', 'data-trang-thai': d.trangThai, title: chiTietAi(d) }, '🤖 ' + TRANG_THAI_AI[d.trangThai])
      : null,
    ...theMayAi(d),
  ];
}

function theMayAi(d) {
  const ra = [];
  const m = d.may?.manHinh;
  if (m && m.bac && m.bac !== 'day-du') {
    const muc = m.bac === 'nhe' ? MAY_MAN_HINH.nhe : MAY_MAN_HINH[m.lyDo] || ['AI màn hình đang tắt', () => 'AI màn hình trên máy học sinh đang tắt'];
    ra.push(taoTheTag('span', { class: 'ai-may', 'data-loai': 'man-hinh', 'data-bac': m.bac, 'data-ly-do': m.lyDo || '', title: muc[1](m) }, muc[0]));
  }
  const c = d.may?.cam;
  if (c) {
    const muc = c.tat === 'cham' ? MAY_CAM.cham : !c.tat && c.bac && c.bac !== 'day-du' ? MAY_CAM[c.bac] : null;
    if (muc) {
      const thieu = (c.thieu || []).length ? ` (không xét: ${c.thieu.map((x) => ({ cui: 'cúi', 'nham-mat': 'nhắm mắt', 'dien-thoai': 'điện thoại' })[x] || x).join(', ')})` : '';
      ra.push(taoTheTag('span', {
        class: 'ai-may', 'data-loai': 'cam', 'data-bac': c.tat ? 'tat' : c.bac, 'data-ly-do': c.tat || '', title: muc[1](c) + thieu,
      }, muc[0]));
    }
  }
  return ra;
}

// Dải màu 30 phút gần nhất; đoạn cũ hơn bị cắt, đoạn cuối kéo tới bây giờ nếu vẫn đúng trạng thái hiện tại.
function daiAi(danhTinh) {
  const d = dongAiHien(danhTinh);
  if (!d) return null;
  const den0 = bayGio(), dau = den0 - CUA_SO_DAI_AI_MS;
  const ds = d.doan || [];
  const doan = ds.map((x, i) => {
    let tu = Date.parse(x.tu), den = Date.parse(x.den);
    if (!Number.isFinite(tu)) return null;
    if (!Number.isFinite(den)) den = tu;
    if (i === ds.length - 1 && x.trangThai === d.trangThai) den = Math.max(den, den0);
    tu = Math.max(tu, dau); den = Math.min(den, den0);
    if (den <= tu) return null;
    const trai = ((tu - dau) / CUA_SO_DAI_AI_MS) * 100, rong = ((den - tu) / CUA_SO_DAI_AI_MS) * 100;
    return taoTheTag('span', {
      'data-trang-thai': x.trangThai, style: `left:${trai.toFixed(2)}%;width:${Math.max(rong, 0.4).toFixed(2)}%`,
      title: `${gioNgan(tu)}–${gioNgan(den)} · ${TRANG_THAI_AI[x.trangThai] || x.trangThai}`,
    });
  });
  return taoTheTag('div', { class: 'ai-dai', title: '30 phút gần nhất', role: 'img', 'aria-label': 'Dòng thời gian giám sát AI 30 phút gần nhất' }, doan);
}
// Dải trượt theo thời gian: vẽ lại riêng dải (không vẽ lại cả thẻ, giữ nguyên video đang phát).
setInterval(() => {
  if (!ai.bat || !ai.giamSat) return;
  for (const [k, st] of hv) {
    const cu = st.the.querySelector('.ai-dai');
    const moi = daiAi(k);
    if (cu && moi) cu.replaceWith(moi);
  }
}, 30_000);

// ----- Bảng "Cảnh báo AI" -----
// Tin `ai-canh-bao`: cảnh báo mới (hoặc vừa được đánh giá). Cùng id thì thay tại chỗ.
function nhanCanhBaoAi(c, tuTin) {
  if (!ai.bat || !c?.id) return;
  const moi = !ai.canhBao.has(c.id);
  ai.canhBao.set(c.id, c);
  const cu = ai.li.get(c.id);
  const li = veCanhBaoAi(c);
  if (cu?.isConnected) {
    // Người dạy đang sửa đánh giá (đã bấm "✓ Đúng / ✗ Sai" để sửa, hoặc đang chọn "Thật ra: …") mà cùng cảnh báo được gửi lại (ảnh bằng
    // chứng tới / hết hạn chờ ảnh, tin dội lại của chính lần đánh giá): giữ nguyên vùng đang sửa, chỉ thay phần còn lại.
    const dangSua = cu.querySelector('.ai-danh-gia[data-dang-sua]');
    if (dangSua) li.querySelector('.ai-danh-gia')?.replaceWith(dangSua);
    cu.replaceWith(li);
  }
  else {
    $('#ai-ds')?.prepend(li);
    const ds = $('#ai-ds');
    while (ds && ds.children.length > 200) { const cuoi = ds.lastElementChild; ai.li.delete(cuoi.dataset.id); ai.canhBao.delete(cuoi.dataset.id); cuoi.remove(); }
  }
  if (moi && tuTin) {
    ghiNhatKy(`🤖 ${c.hoTen || tenHv(c.danhTinh)}: ${c.lyDo || c.loai}`, 'canh');
    if (!benDangMo('ai')) { ai.chuaXem++; veChuaXemAi(); }
  }
}

// (v6, mục 49) Bấm "Xem bằng chứng" ở tin Trợ lý AI trong chat: mở bảng "Cảnh báo AI", cuộn tới cảnh báo, tô nổi 3 giây.
function moCanhBaoAi(id) {
  const li = ai.li.get(id);
  if (!li?.isConnected) { ghiNhatKy('Cảnh báo này không còn trong danh sách (quá 24 giờ).', 'canh'); thongBao('Cảnh báo này không còn trong danh sách (quá 24 giờ).'); return; }
  $('#lop').classList.remove('an-ben');
  moBen('ai');
  li.scrollIntoView({ block: 'center', behavior: 'smooth' });
  li.classList.remove('ai-noi-bat');
  void li.offsetWidth;   // chạy lại hiệu ứng khi bấm lần nữa
  li.classList.add('ai-noi-bat');
  clearTimeout(li._henNoiBat);
  li._henNoiBat = setTimeout(() => li.classList.remove('ai-noi-bat'), 3000);
}

function veDsAi() {
  const ds = $('#ai-ds');
  if (!ds) return;
  ai.li.clear();
  const cacLi = [...ai.canhBao.values()].reverse().slice(0, 200).map(veCanhBaoAi);
  ds.replaceChildren(...cacLi);
}

const tenNhanDung = (v) => NHAN_DUNG_AI.find(([k]) => k === v)?.[1] || TEN_NHAN_AI[v] || v || '?';

function veCanhBaoAi(c) {
  const li = taoTheTag('li', { class: 'ai-canh-bao', 'data-id': c.id, 'data-loai': c.loai || '' });
  ai.li.set(c.id, li);
  const ten = c.hoTen || tenHv(c.danhTinh);
  const url = c.anh ? duongDanAnhAi(c.anh) : null;
  // (v6, mục 44) Cảnh báo tới ngay, ảnh bằng chứng tới sau từ máy học sinh (cùng id → thay li).
  const anh = url
    ? taoTheTag('img', {
      class: 'ai-anh', src: url, alt: 'Ảnh màn hình làm bằng chứng', loading: 'lazy', title: 'Bấm để phóng to',
      onclick: () => moXemAnh({ url, tieuDe: `${ten} – ${c.lyDo || 'cảnh báo AI'} · ${gioPhut(c.luc)}`, tenTai: tenFileAnh(ten, 'man-hinh', c.luc) }),
    })
    : c.choAnh
      ? taoTheTag('span', { class: 'ai-anh trong ai-cho-anh', title: 'Máy học sinh đang gửi ảnh màn hình lúc cảnh báo' }, 'Đang chờ ảnh…')
      : taoTheTag('div', { class: 'ai-anh trong' }, 'Không có ảnh');
  const vungDanhGia = taoTheTag('div', { class: 'ai-danh-gia' });

  const guiDanhGia = async (body, cacNut) => {
    delete vungDanhGia.dataset.dangSua;   // đã bấm lưu: kết quả (tin cùng id) được vẽ lại bình thường
    cacNut.forEach((n) => { n.disabled = true; });
    try {
      const kq = await api(apiLop(`/ai/canh-bao/${encodeURIComponent(c.id)}/danh-gia`), { method: 'POST', body });
      nhanCanhBaoAi(kq?.id ? kq : { ...c, danhGia: { dung: body.dung, nhanDung: body.nhanDung ?? null, luc: new Date().toISOString() } }, false);
      ghiNhatKy(`Đánh giá cảnh báo AI của ${ten}: ${body.dung ? 'Đúng' : 'Sai → ' + tenNhanDung(body.nhanDung)}`);
    } catch (err) {
      cacNut.forEach((n) => { n.disabled = false; });
      if (vungDanhGia.isConnected) vungDanhGia.dataset.dangSua = '1';
      if (err.status !== 401) thongBao('Không lưu được đánh giá: ' + err.message, 'loi');
    }
  };
  const hienNut = () => {
    // Đang sửa một đánh giá đã có: đánh dấu để tin cùng id tới sau không đóng vùng sửa (nhanCanhBaoAi).
    if (c.danhGia) vungDanhGia.dataset.dangSua = '1'; else delete vungDanhGia.dataset.dangSua;
    const dung = taoTheTag('button', { type: 'button', class: 'ai-dung', title: 'Máy báo đúng' }, 'Đúng');
    const sai = taoTheTag('button', { type: 'button', class: 'ai-sai', title: 'Máy báo sai: chọn học sinh thật ra đang làm gì' }, 'Sai');
    dung.onclick = () => guiDanhGia({ dung: true }, [dung, sai]);
    sai.onclick = () => {
      const chon = taoTheTag('select', { class: 'ai-nhan-dung', 'aria-label': 'Học sinh thật ra đang' },
        NHAN_DUNG_AI.map(([v, t]) => taoTheTag('option', { value: v }, t)));
      if (c.danhGia && !c.danhGia.dung && c.danhGia.nhanDung) chon.value = c.danhGia.nhanDung;
      const luu = taoTheTag('button', { type: 'button', class: 'ai-luu chinh' }, 'Lưu');
      const huy = taoTheTag('button', { type: 'button', class: 'ai-huy' }, 'Huỷ');
      luu.onclick = () => guiDanhGia({ dung: false, nhanDung: chon.value }, [luu, huy, chon]);
      huy.onclick = () => (c.danhGia ? hienDaDanhGia() : hienNut());
      vungDanhGia.dataset.dangSua = '1';
      vungDanhGia.replaceChildren(taoTheTag('span', { class: 'phu nho' }, 'Thật ra:'), chon, luu, huy);
      chon.focus();
    };
    vungDanhGia.replaceChildren(dung, sai);
  };
  const hienDaDanhGia = () => {
    delete vungDanhGia.dataset.dangSua;
    const dg = c.danhGia;
    const chu = dg.dung ? '✓ Đúng' : `✗ Sai → ${tenNhanDung(dg.nhanDung)}`;
    const nut = taoTheTag('button', {
      type: 'button', class: 'ai-da-danh-gia' + (dg.dung ? ' dung' : ' sai'),
      title: (dg.boi?.hoTen ? `${dg.boi.hoTen} đánh giá` : 'Đã đánh giá') + (dg.luc ? ' lúc ' + gioPhut(dg.luc) : '') + ' · bấm để sửa',
      onclick: hienNut,
    }, chu);
    vungDanhGia.replaceChildren(nut);
  };
  if (c.danhGia) hienDaDanhGia(); else hienNut();

  li.append(anh, taoTheTag('div', { class: 'ai-noi-dung' },
    taoTheTag('div', { class: 'ai-dau' }, taoTheTag('b', {}, ten), taoTheTag('time', { datetime: c.luc || '' }, c.luc ? gioPhut(c.luc) : '')),
    taoTheTag('span', { class: 'ai-ly-do' }, c.lyDo || c.loai || ''),
    vungDanhGia));
  return li;
}

khoiDong();
