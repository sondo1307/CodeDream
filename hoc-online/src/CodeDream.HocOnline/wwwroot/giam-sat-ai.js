'use strict';
// (v6) Giám sát AI trên trang học sinh (thiet-ke.md mục 41, 43, 44). Chỉ chạy khi lớp bật giám sát (`tt.ai.giamSat`).
// MỌI mô hình chạy trên máy học sinh; máy chủ trung tâm không chạy mô hình nào.
//  - Vòng màn hình: mỗi chu kỳ chụp một khung track màn hình → Worker `/nhan-dien/worker-man-hinh.mjs` (MobileCLIP-S0 + PP-OCR, wasm
//    1 luồng) phân loại → POST /ai/man-hinh chỉ NHÃN + SỐ (JSON, không ảnh, không chữ OCR). Máy chủ trả `canAnh: true` (chỉ khi đã tạo
//    cảnh báo) → Worker nén ĐÚNG khung của mẫu đó thành JPEG → POST /ai/man-hinh/{maMau}/anh, một lần. Không có ảnh nào khác rời máy.
//    Bậc theo sức máy (bac-may.mjs): 'day-du' một Worker cả buổi; 'nhe' Worker mới cho mỗi mẫu rồi terminate(); 'tat' chỉ gửi mẫu trạng thái.
//  - Vòng camera: Worker `/nhan-dien/worker-cam.js` (MediaPipe BlazeFace / FaceLandmarker / EfficientDet theo bậc, bac-cam.mjs);
//    mỗi `chuKyCamGiay` gửi bản tóm tắt (chỉ số đếm, KHÔNG gửi hình) → POST /ai/cam.
// Script thường; mô-đun / thư viện nạp lười chỉ khi cần.

const THU_VIEN_CAM = '/lib/mediapipe-tasks-vision-1.2.2';
const THU_VIEN_ORT = '/lib/onnxruntime-web-1.31.1';
const THU_MUC_MO_HINH_MAN = '/lib/mo-hinh-man-hinh-1';
const TEN_MO_HINH_MAN = 'mobileclip-s0-fp16+ppocrv4-det544';
const HET_GIO_GUI_MS = 15_000;   // quá 15 s chưa có phản hồi → bỏ khung

// tuyChon: { apiLop(duoi), layManTrack(), layCamTrack(), chupKhung(track, rong, chatLuong), baoTinhTrang?({man, lyDo}) }
// baoTinhTrang: trạng thái AI màn hình cho #cham-ai: man = 'dang-tai' | 'day-du' | 'nhe' | 'tat'; lyDo khi 'tat'.
function taoGiamSatAi(tuyChon) {
  const { apiLop, layManTrack, layCamTrack, chupKhung } = tuyChon;
  const baoTinhTrang = tuyChon.baoTinhTrang || (() => {});
  let chay = false, lanChay = 0;   // lanChay: bỏ kết quả của lượt cũ sau khi dừng rồi bật lại
  let ch = null;                   // cấu hình GET /ai/cau-hinh
  let henMan = null, henTai = null, henKhung = null, henGui = null, henCauHinh = null, henCpu = null, choMauCam = null, henCamLai = null;
  let soLanTaiLoi = 0, soLanCamLoi = 0;   // lỗi mạng liên tiếp khi tải mô hình màn hình / camera (thử lại giãn dần)
  const choWorker = new Set();     // các hoiWorker đang chờ: dung() huỷ hết (Worker bị terminate() không bao giờ trả lời)
  let bm = null;                   // mô-đun bac-may.mjs
  let may = null;                  // TheoDoiMay — giữ suốt lần mở trang (chỉ hạ, không nâng lại)
  let daTai = false;               // đã tạo phiên mô hình màn hình thành công ít nhất một lần trong lượt này
  let workerMan = null;            // Worker màn hình đang sống (bậc 'day-du': cả buổi; 'nhe': một mẫu)
  let dangMau = false;
  let wCam = null, camTat = null, camBac = null, camThieu = [];
  let cuaSo = null;                // cửa sổ camera đang gom
  let videoDuPhong = null;         // <video> ẩn khi trình duyệt không có ImageCapture
  let tinhTrangCu = '';

  const conSongTrack = (t) => t?.mediaStreamTrack?.readyState === 'live';
  const soGiay = (x, macDinh) => (Number.isFinite(+x) && +x > 0 ? +x : macDinh);
  const heSo = () => soGiay(ch?.heSoMayYeu, 1);
  // grabFrame / play() có thể treo (tab ẩn, track vừa dừng): chờ tối đa 4 s.
  const trongHan = (viec, ms = 4000) => {
    let hen;
    return Promise.race([viec, new Promise((_, loi) => { hen = setTimeout(() => loi(new Error('hết thời gian chụp')), ms); })]).finally(() => clearTimeout(hen));
  };
  const maMauMoi = () => Array.from(crypto.getRandomValues(new Uint8Array(8)), (b) => b.toString(16).padStart(2, '0')).join('');

  function capNhatTinhTrang() {
    let man = 'tat', lyDo = null;
    if (may?.bac === 'tat') lyDo = may.lyDo;
    else if (!daTai) man = 'dang-tai';
    else man = may?.bac || 'day-du';
    const k = man + '|' + lyDo;
    if (k === tinhTrangCu) return;
    tinhTrangCu = k;
    try { baoTinhTrang({ man, lyDo }); } catch { /* giao diện lỗi không làm dừng AI */ }
  }

  async function guiTho(duoi, body, loaiNoiDung, { hetGioMs = HET_GIO_GUI_MS } = {}) {
    const huy = new AbortController();
    const hen = setTimeout(() => huy.abort(), hetGioMs);
    try {
      const r = await fetch(apiLop(duoi), {
        method: 'POST', body, signal: huy.signal,
        headers: { 'Content-Type': loaiNoiDung, 'X-Requested-With': 'hoc-online' },
      });
      let json = null;
      if (r.ok) { try { json = await r.json(); } catch { json = null; } }
      return { ma: r.status, json };
    } finally { clearTimeout(hen); }
  }

  // Lớp tắt giám sát / tính năng tắt / bị mời ra: dừng hẳn (chay = false) để lần metadata sau còn bật `giamSat` thì
  // capNhatAi() → batDau() chạy lại được.
  const laMaDung = (ma) => ma === 409 || ma === 404 || ma === 403 || ma === 410;

  // ---------- Worker màn hình ----------
  // Gửi một tin cho Worker và chờ tin trả lời đầu tiên thoả `khop`. Worker lỗi (onerror) / quá hạn → lỗi.
  // dung() huỷ mọi lần chờ (err.huy) để lượt cũ không bao giờ chờ tới hết giờ rồi tưởng máy yếu.
  function hoiWorker(w, tin, chuyen, khop, hetGioMs) {
    return new Promise((ok, loi) => {
      let hen = null;
      const xong = () => { clearTimeout(hen); w.removeEventListener('message', nghe); w.removeEventListener('error', hong); choWorker.delete(huy); };
      const nghe = (e) => { if (khop(e.data)) { xong(); ok(e.data); } };
      const hong = (e) => { xong(); const err = new Error('Worker hỏng: ' + (e?.message || '')); err.hong = true; loi(err); };
      const huy = () => { xong(); const err = new Error('Đã dừng giám sát'); err.huy = true; loi(err); };
      choWorker.add(huy);
      w.addEventListener('message', nghe);
      w.addEventListener('error', hong);
      if (hetGioMs) hen = setTimeout(() => { xong(); const err = new Error('Worker quá giờ'); err.quaGio = true; loi(err); }, hetGioMs);
      w.postMessage(tin, chuyen || []);
    });
  }

  function dongWorkerMan() {
    try { workerMan?.terminate(); } catch { /* đã đóng */ }
    workerMan = null;
  }

  // Tạo Worker + phiên mô hình. Lỗi → { tat: lyDo } (thiếu file / hỏng / máy yếu) hoặc { mang: true } (mạng chập chờn: thử lại sau,
  // không tắt AI) hoặc { huy: true } (dung() trong lúc nạp).
  async function napWorkerMan() {
    let w;
    try { w = new Worker('/nhan-dien/worker-man-hinh.mjs', { type: 'module' }); } catch { return { tat: 'khong-ho-tro' }; }
    try {
      // Không hạn cho phần tải mạng (lần đầu ≈ 45 MB); chỉ chặn Worker treo hẳn (15 phút: coi như mạng quá chậm, thử lại sau).
      const r = await hoiWorker(w, { loai: 'nap', ort: THU_VIEN_ORT, moHinh: THU_MUC_MO_HINH_MAN }, null,
        (d) => d?.loai === 'da-nap' || d?.loai === 'loi-nap', 15 * 60_000);
      if (r.loai === 'loi-nap') {
        w.terminate();
        if (r.lyDo === 'mang') return { mang: true };
        return { tat: r.lyDo === 'thieu-thu-vien' ? 'thieu-thu-vien' : 'loi' };
      }
      may.ghiNap(r.napMs);   // napMs chỉ gồm tạo phiên (Worker tải hết qua mạng trước, đo riêng taiMs)
      if (may.bac === 'tat') { w.terminate(); return { tat: may.lyDo }; }
      return { w };
    } catch (err) {
      try { w.terminate(); } catch { /* đã đóng */ }
      if (err?.huy) return { huy: true };
      return err?.quaGio ? { mang: true } : { tat: 'loi' };
    }
  }

  // Lần đầu: chờ ngẫu nhiên (cả lớp không cùng tải ~45 MB), rồi tạo Worker. Trong lúc đó vòng màn hình gửi mẫu 'dang-tai'.
  // Lỗi mạng khi tải: vẫn 'dang-tai', thử lại sau 30 s, 60 s, 120 s… (tối đa 5 phút, cộng lệch ngẫu nhiên) — không tắt AI vì mạng chập chờn.
  // Bậc 'nhe': nạp xong thì đóng Worker ngay (mỗi mẫu tự tạo Worker mới); lần nạp này chỉ để kiểm thư viện + đo tạo phiên + làm ấm cache.
  function henTaiMan(treMs = null) {
    clearTimeout(henTai);
    if (may.bac === 'tat' || daTai) return;
    const toiDaMs = Math.min(30, soGiay(ch.chuKyManHinhGiay, 30)) * 1000;
    const lan = lanChay;
    henTai = setTimeout(async () => {
      henTai = null;
      if (!chay || lan !== lanChay) return;
      const r = await napWorkerMan();
      if (!chay || lan !== lanChay || r.huy) { try { r.w?.terminate(); } catch { /* đã đóng */ } return; }
      if (r.mang) {
        const sau = Math.min(300_000, 30_000 * 2 ** soLanTaiLoi++);
        henTaiMan(sau + Math.random() * toiDaMs);
        return;
      }
      soLanTaiLoi = 0;
      if (r.tat) may.tat(r.tat);
      else {
        daTai = true;
        if (may.bac === 'day-du' && !dangMau && !workerMan) workerMan = r.w;
        else r.w.terminate();
      }
      capNhatTinhTrang();
    }, treMs ?? Math.random() * toiDaMs);
  }

  // ---------- Vòng màn hình ----------
  function henVongMan(ms) {
    clearTimeout(henMan);
    henMan = setTimeout(vongMan, ms);
  }

  async function vongMan() {
    const lan = lanChay;
    if (!chay) return;
    let tiep = true;
    try {
      if (may.bac === 'tat') tiep = await guiMauTat(may.lyDo, lan);
      else if (!daTai) tiep = await guiMauTat('dang-tai', lan);
      else if (!conSongTrack(layManTrack())) tiep = await guiMauTat('khong-chia-se', lan);
      else tiep = await motMau(lan);
    } catch { /* lỗi chụp / mạng: bỏ lần này */ }
    if (lan !== lanChay || !chay) return;
    capNhatTinhTrang();
    if (tiep) henVongMan(may.chuKyGiay * 1000);
    else dung();
  }

  // Thân chung của mẫu. kq: kết quả Worker (đã rút gọn) hoặc null (bậc 'tat').
  function thanMau(maMau, bac, lyDo, chuKyGiay, kq) {
    return {
      maMau, tab: document.hidden ? 'an' : 'hien', bac, lyDo, chuKyGiay,
      nhan: kq ? kq.nhan : null, doTinCay: kq ? kq.doTinCay : null, luat: kq ? kq.luat : null,
      xacSuat: kq ? kq.xacSuat : null, tuKhoa: kq ? kq.tuKhoa : [], coOcr: kq ? !!kq.coOcr : false,
      doTre: kq ? kq.doTre : { anhMs: 0, ocrMs: 0, tongMs: 0 },
      moHinh: TEN_MO_HINH_MAN,
    };
  }

  // Trả false khi phải dừng (409 / 403 / 404 / 410).
  async function guiMauTat(lyDo, lan) {
    const maMau = maMauMoi();
    const { ma, json } = await guiTho('/ai/man-hinh', JSON.stringify(thanMau(maMau, 'tat', lyDo, may.chuKyGiay, null)), 'application/json');
    if (lan !== lanChay) return true;
    if (laMaDung(ma)) return false;
    if (ma === 200 && json?.canAnh) {
      // Mẫu 'tat' không có "khung của mẫu": chụp tươi (máy chủ đã tạo cảnh báo và xin ảnh).
      const t = layManTrack();
      if (conSongTrack(t)) {
        try {
          const anh = await chupKhung(t, soGiay(ch.rongAnh, 960), Math.min(0.95, soGiay(ch.chatLuongAnh, 0.7)));
          if (lan === lanChay) await guiAnh(maMau, anh);
        } catch { /* chụp lỗi: thôi */ }
      }
    }
    return true;
  }

  async function guiAnh(maMau, blob) {
    if (!blob) return;
    try { await guiTho('/ai/man-hinh/' + maMau + '/anh', blob, 'image/jpeg'); } catch { /* một lần, không thử lại */ }
  }

  // Một khung track màn hình thu về rộng ≤ rongAnh (ImageBitmap, để chuyển quyền sang Worker).
  async function layKhungMan(t, rong) {
    const mst = t.mediaStreamTrack;
    let nguon = null, v = null;
    try {
      if ('ImageCapture' in window) {
        try { nguon = await trongHan(new ImageCapture(mst).grabFrame()); } catch { nguon = null; }
      }
      if (!nguon) {
        v = taoTheTag('video', { playsinline: true });
        v.muted = true;
        v.srcObject = new MediaStream([mst]);
        await trongHan((async () => { await v.play(); if (v.readyState < 2) await new Promise((ok) => v.addEventListener('loadeddata', ok, { once: true })); })());
        nguon = v;
      }
      const w0 = nguon.width || nguon.videoWidth, h0 = nguon.height || nguon.videoHeight;
      if (!w0 || !h0) return null;
      const tuyChon = w0 > rong ? { resizeWidth: rong, resizeHeight: Math.max(1, Math.round((h0 * rong) / w0)), resizeQuality: 'medium' } : {};
      return await createImageBitmap(nguon, tuyChon);
    } finally {
      if (nguon && nguon !== v) nguon.close?.();
      if (v) { v.pause(); v.srcObject = null; }
    }
  }

  async function motMau(lan) {
    const bac = may.bac;
    const chuKyGiay = may.chuKyGiay;
    const anh = await layKhungMan(layManTrack(), soGiay(ch.rongAnh, 960));
    if (!anh) return true;
    if (lan !== lanChay) { anh.close(); return true; }
    dangMau = true;
    try {
      if (!workerMan) {
        const r = await napWorkerMan();
        if (lan !== lanChay || r.huy) { anh.close(); try { r.w?.terminate(); } catch { /* đã đóng */ } return true; }
        if (r.mang) { anh.close(); return true; }   // mạng lỗi lúc tải lại (bậc 'nhe'): bỏ mẫu này, lần sau thử lại
        if (r.tat) { anh.close(); may.tat(r.tat); return true; }
        workerMan = r.w;
      }
      const maMau = maMauMoi();
      let kq;
      try {
        // Một lần quá motLanToiDaMs (45 s × heSo) ⇒ máy yếu; cộng 5 s cho chuyển ảnh / nhắn tin.
        kq = await hoiWorker(workerMan, { loai: 'phan-loai', maMau, anh }, [anh],
          (d) => (d?.loai === 'kq' || d?.loai === 'loi') && d.maMau === maMau, may.ng.motLanToiDaMs + 5000);
      } catch (err) {
        // Lượt cũ (dung() đã huỷ / đã bật lại): không đụng Worker của lượt mới, không kết luận gì về sức máy.
        if (err.huy || lan !== lanChay) return true;
        dongWorkerMan();
        if (err.quaGio) may.tat('may-yeu'); else may.ghiMau({ loi: true });
        return true;
      }
      if (lan !== lanChay) return true;
      if (kq.loai === 'loi') {
        may.ghiMau({ loi: true });
        if (may.bac !== 'day-du') dongWorkerMan();
        return true;
      }
      const r = kq.kq;
      may.ghiMau({ anhMs: r.doTre.anhMs, ocrMs: r.doTre.ocrMs });
      let phanHoi;
      try {
        phanHoi = await guiTho('/ai/man-hinh', JSON.stringify(thanMau(maMau, bac, null, chuKyGiay, r)), 'application/json');
      } catch { phanHoi = { ma: 0, json: null }; }   // mạng lỗi / quá 15 s: bỏ mẫu và khung
      if (lan !== lanChay) return true;
      if (laMaDung(phanHoi.ma)) return false;
      if (phanHoi.ma === 200 && phanHoi.json?.canAnh && workerMan) {
        try {
          const j = await hoiWorker(workerMan, { loai: 'jpeg', maMau, chatLuong: Math.min(0.95, soGiay(ch.chatLuongAnh, 0.7)) }, null,
            (d) => d?.loai === 'jpeg' && d.maMau === maMau, 15_000);
          if (lan === lanChay) await guiAnh(maMau, j.blob);
        } catch { /* Worker lỗi lúc nén: thôi */ }
      }
      return true;
    } finally {
      // Lượt cũ: workerMan (nếu có) là của lượt mới — không bỏ khung / không đóng nó. dangMau của lượt mới do lượt mới quản.
      if (lan === lanChay) {
        dangMau = false;
        if (workerMan) {
          if (may.bac === 'day-du') workerMan.postMessage({ loai: 'bo-anh' });
          else dongWorkerMan();   // 'nhe': trả hết RAM sau mỗi mẫu; 'tat': không cần nữa
        }
      }
    }
  }

  // ---------- Theo dõi CPU (qualityLimitationReason của track gửi) ----------
  async function laGioiHanCpu() {
    for (const t of [layCamTrack(), layManTrack()]) {
      const s = t?.sender;
      if (!s?.getStats) continue;
      try {
        const bc = await s.getStats();
        for (const r of bc.values()) if (r.type === 'outbound-rtp' && r.qualityLimitationReason === 'cpu') return true;
      } catch { /* bỏ qua */ }
    }
    return false;
  }
  function henTheoDoiCpu() {
    clearTimeout(henCpu);
    const lan = lanChay;
    henCpu = setTimeout(async () => {
      if (!chay || lan !== lanChay) return;
      const laCpu = await laGioiHanCpu();
      if (!chay || lan !== lanChay) return;
      const luc = Date.now();
      may.ghiCpu(laCpu, luc);
      if (!dangMau && workerMan && may.bac !== 'day-du') dongWorkerMan();
      capNhatTinhTrang();
      if (wCam && !camTat) wCam.postMessage({ loai: 'cpu', laCpu, luc });
      henTheoDoiCpu();
    }, 5000);
  }

  // ---------- Vòng camera ----------
  function cuaSoMoi() {
    return { tu: new Date(), soMau: 0, coMat: 0, nhieuMat: 0, nhinNgoai: 0, nhamMat: 0, soMauMat: 0, soMauDienThoai: 0, dienThoai: 0, ms: [] };
  }

  function dongCam() {
    clearTimeout(henKhung); clearTimeout(choMauCam);
    henKhung = choMauCam = null;
    if (wCam) { try { wCam.postMessage({ loai: 'dong' }); } catch { /* đã đóng */ } setTimeout(((w) => () => w.terminate())(wCam), 2000); }
    wCam = null;
    if (videoDuPhong) { videoDuPhong.pause(); videoDuPhong.srcObject = null; videoDuPhong = null; }
  }

  function tatCam(lyDo) {
    if (!camTat) camTat = lyDo;
    dongCam();
  }

  function batDauCam(lan) {
    if (camTat) return;
    if (typeof Worker !== 'function' || typeof OffscreenCanvas !== 'function' || typeof createImageBitmap !== 'function') { camTat = 'khong-ho-tro'; return; }
    try { wCam = new Worker('/nhan-dien/worker-cam.js'); } catch { camTat = 'khong-ho-tro'; return; }
    const w = wCam;
    w.onerror = () => { if (lan === lanChay && w === wCam) tatCam('loi'); };
    w.onmessage = (e) => {
      if (lan !== lanChay || w !== wCam) return;
      const d = e.data || {};
      if (d.loai === 'da-nap') { soLanCamLoi = 0; camBac = d.bac; henKhungCam(300); }
      else if (d.loai === 'tat' && d.tat === 'mang') henCamThuLai(lan);
      else if (d.loai === 'tat') tatCam(d.tat || 'loi');
      else if (d.loai === 'mau') {
        clearTimeout(choMauCam); choMauCam = null;
        camBac = d.bac; camThieu = d.thieu || [];
        if (d.mau) ghiMauCam(d.mau);
        if (d.tat) tatCam(d.tat);
        else henKhungCam(d.henMs || soGiay(ch.mauCamGiay, 2.5) * 1000);
      }
    };
    w.postMessage({
      loai: 'nap', thuVien: THU_VIEN_CAM, batDau: Date.now(),
      ch: {
        mauCamGiay: ch.mauCamGiay, chuKyCamGiay: ch.chuKyCamGiay, nguongYawDo: ch.nguongYawDo, nguongCuiDo: ch.nguongCuiDo,
        nguongNgangDo: ch.nguongNgangDo, camMocChuanGiay: ch.camMocChuanGiay, heSoMayYeu: heSo(),
      },
      phanCung: { hardwareConcurrency: navigator.hardwareConcurrency ?? null, deviceMemory: navigator.deviceMemory ?? null },
    });
  }

  // Mạng lỗi lúc tải thư viện camera: đóng Worker, thử lại sau 30 s, 60 s… (tối đa 5 phút). Không đặt camTat (không gửi lý do tắt).
  function henCamThuLai(lan) {
    dongCam();
    clearTimeout(henCamLai);
    henCamLai = setTimeout(() => { henCamLai = null; if (chay && lan === lanChay) batDauCam(lan); },
      Math.min(300_000, 30_000 * 2 ** soLanCamLoi++) + Math.random() * 10_000);
  }

  function henKhungCam(ms) {
    clearTimeout(henKhung);
    henKhung = setTimeout(guiKhungCam, ms);
  }

  // Một khung cam thu nhỏ vừa trong 320×240, giữ tỉ lệ (ép méo làm sai góc đầu), không lật → ImageBitmap.
  async function layKhungCam(t) {
    const mst = t.mediaStreamTrack;
    let nguon = null, dong = null;
    if ('ImageCapture' in window) {
      try { nguon = await trongHan(new ImageCapture(mst).grabFrame()); dong = nguon; } catch { nguon = null; }
    }
    if (!nguon) {
      if (!videoDuPhong || videoDuPhong.srcObject?.getVideoTracks()[0] !== mst) {
        videoDuPhong ??= taoTheTag('video', { playsinline: true });
        videoDuPhong.muted = true;
        videoDuPhong.srcObject = new MediaStream([mst]);
        await videoDuPhong.play().catch(() => {});
      }
      if (videoDuPhong.readyState < 2) return null;
      nguon = videoDuPhong;
    }
    try {
      const w0 = nguon.width || nguon.videoWidth, h0 = nguon.height || nguon.videoHeight;
      if (!w0 || !h0) return null;
      const tiLe = Math.min(320 / w0, 240 / h0, 1);
      return await createImageBitmap(nguon, {
        resizeWidth: Math.max(1, Math.round(w0 * tiLe)), resizeHeight: Math.max(1, Math.round(h0 * tiLe)), resizeQuality: 'medium',
      });
    } finally { dong?.close?.(); }
  }

  async function guiKhungCam() {
    const lan = lanChay;
    if (!chay || camTat || !wCam) return;
    const t = layCamTrack();
    let anh = null;
    if (conSongTrack(t)) { try { anh = await layKhungCam(t); } catch { anh = null; } }
    if (lan !== lanChay || !wCam || camTat) { anh?.close(); return; }
    if (!anh) { henKhungCam(soGiay(ch.mauCamGiay, 2.5) * 1000); return; }
    wCam.postMessage({ loai: 'khung', anh, luc: Date.now() }, [anh]);
    // Worker treo (không trả lời trong 60 s × heSo) ⇒ coi như máy quá chậm. Mô hình nặng nạp nền trong Worker nên thời gian tải mạng
    // không nằm trong hạn này.
    clearTimeout(choMauCam);
    choMauCam = setTimeout(() => { if (lan === lanChay) tatCam('cham'); }, 60_000 * heSo());
  }

  function ghiMauCam(m) {
    const c = cuaSo;
    if (!c) return;
    c.soMau++;
    c.ms.push(m.ms || 0);
    if (m.soMat >= 1) {
      c.coMat++;
      if (m.soMat >= 2) c.nhieuMat++;
      if (m.nhinNgoai) c.nhinNgoai++;
    }
    if (m.coLm) { c.soMauMat++; if (m.nhamMat && m.soMat >= 1) c.nhamMat++; }
    if (m.coDt) { c.soMauDienThoai++; if (m.dienThoai) c.dienThoai++; }
  }

  const trungVi = (a) => { const s = [...a].sort((x, y) => x - y); return s.length ? s[Math.floor(s.length / 2)] : 0; };

  function henGuiCam(ms) {
    clearTimeout(henGui);
    henGui = setTimeout(guiCam, ms);
  }

  // Gửi tóm tắt cửa sổ vừa qua. Gửi lỗi thì bỏ (không dồn).
  async function guiCam() {
    const lan = lanChay;
    if (!chay) return;
    const chuKy = soGiay(ch.chuKyCamGiay, 12) * 1000;
    const c = cuaSo;
    cuaSo = cuaSoMoi();
    const den = new Date();
    // Tab bị bóp giờ có thể làm cửa sổ dài hơn 60 s: máy chủ chỉ nhận den − tu ≤ 60 s.
    const tu = new Date(Math.max(c.tu.getTime(), den.getTime() - 59_000));
    const soMau = Math.min(60, c.soMau);
    const soMauMat = Math.min(soMau, c.soMauMat);
    const tat = camTat || (conSongTrack(layCamTrack()) ? null : 'khong-cam');
    const body = {
      tu: tu.toISOString(), den: den.toISOString(), soMau,
      coMat: Math.min(soMau, c.coMat), nhieuMat: Math.min(soMau, c.nhieuMat), nhinNgoai: Math.min(soMau, c.nhinNgoai),
      nhamMat: Math.min(soMauMat, c.nhamMat), soMauMat,
      soMauDienThoai: Math.min(soMau, c.soMauDienThoai), dienThoai: Math.min(soMau, c.soMauDienThoai, c.dienThoai),
      msTrungVi: Math.round(trungVi(c.ms)), tat,
      bac: camBac || 'day-du', thieu: camThieu,
    };
    try {
      const { ma } = await guiTho('/ai/cam', JSON.stringify(body), 'application/json');
      if (laMaDung(ma)) { if (lan === lanChay) dung(); return; }   // như vòng màn hình
    } catch { /* mạng lỗi: bỏ cửa sổ này */ }
    if (chay && lan === lanChay) henGuiCam(chuKy);
  }

  // ---------- Điều khiển ----------
  async function batDau() {
    if (chay) return;
    chay = true;
    await layCauHinh(++lanChay, 0);
  }

  // Lấy GET /ai/cau-hinh rồi bắt đầu các vòng. Lỗi tạm (mạng, 5xx, 401 thoáng qua) → giữ `chay` và thử lại sau 10 s, 20 s,
  // rồi mỗi 30 s (dung() huỷ hẹn); 403 / 404 / 410 → thôi. Lớp không bật (bat: false) → thôi.
  async function layCauHinh(lan, lanThu) {
    let loi = null;
    try { ch = await api(apiLop('/ai/cau-hinh'), { chuyen401: false }); } catch (e) { ch = null; loi = e; }
    if (lan !== lanChay || !chay) return;
    if (loi && ![403, 404, 410].includes(loi.status)) {
      clearTimeout(henCauHinh);
      henCauHinh = setTimeout(() => { henCauHinh = null; layCauHinh(lan, lanThu + 1); }, Math.min(30_000, 10_000 * 2 ** lanThu));
      return;
    }
    if (!ch?.bat) { chay = false; return; }   // toàn cục tắt / lớp không bật
    try { bm ??= await import('/nhan-dien/bac-may.mjs'); } catch { bm = null; }
    if (lan !== lanChay || !chay) return;
    if (!may) {
      may = bm ? new bm.TheoDoiMay({ ramGB: navigator.deviceMemory ?? null, heSo: heSo(), chuKyDayDuGiay: ch.chuKyManHinhGiay, chuKyNheGiay: ch.chuKyNheGiay })
        : tamMayKhongModule(ch);
      const hoTro = bm ? bm.kiemTraHoTro() : 'thieu-thu-vien';
      if (hoTro) may.tat(hoTro);
      else if (typeof createImageBitmap !== 'function' || !globalThis.crypto?.getRandomValues) may.tat('khong-ho-tro');
    }
    daTai = false;
    capNhatTinhTrang();
    henTaiMan();
    henVongMan(Math.random() * Math.min(may.chuKyGiay, soGiay(ch.chuKyManHinhGiay, 30)) * 1000);   // lệch ngẫu nhiên: cả lớp không gửi cùng lúc
    cuaSo = cuaSoMoi();
    henGuiCam(soGiay(ch.chuKyCamGiay, 12) * 1000);
    // Camera cũng lệch ngẫu nhiên (0–min(15 s, chuKyCamGiay)): cả lớp không cùng tải wasm MediaPipe một lúc.
    clearTimeout(henCamLai);
    henCamLai = setTimeout(() => { henCamLai = null; if (chay && lan === lanChay) batDauCam(lan); },
      Math.random() * Math.min(15, soGiay(ch.chuKyCamGiay, 12)) * 1000);
    henTheoDoiCpu();
  }

  function dung() {
    if (!chay) return;
    chay = false;
    lanChay++;
    clearTimeout(henMan); clearTimeout(henTai); clearTimeout(henGui); clearTimeout(henCauHinh); clearTimeout(henCpu); clearTimeout(henCamLai);
    henMan = henTai = henGui = henCauHinh = henCpu = henCamLai = null;
    cuaSo = null;
    // Huỷ mọi lần chờ Worker (Worker bị terminate() không trả lời): mẫu đang dở của lượt này kết thúc ngay, không chờ hết giờ.
    for (const huy of [...choWorker]) huy();
    dongWorkerMan();
    dangMau = false;
    daTai = false;
    dongCam();
    // Bật lại trong cùng lần mở trang: camera thử lại từ đầu trừ khi đã tắt vì máy / trình duyệt không chạy được.
    if (camTat === 'loi') camTat = null;
  }

  return {
    batDau, dung,
    get dangChay() { return chay; },
    get camTat() { return camTat; },
    get bacMan() { return may ? { bac: may.bac, lyDo: may.lyDo } : null; },
  };
}

// Không nạp được bac-may.mjs (máy chủ thiếu file / mạng lỗi): bậc 'tat' cố định, vẫn gửi mẫu trạng thái.
function tamMayKhongModule(ch) {
  const nhe = Number.isFinite(+ch?.chuKyNheGiay) && +ch.chuKyNheGiay > 0 ? +ch.chuKyNheGiay : 60;
  return {
    bac: 'tat', lyDo: 'thieu-thu-vien', ng: { motLanToiDaMs: 45_000 },
    get chuKyGiay() { return nhe; }, get workerTheoMau() { return false; },
    tat() { return 'tat'; }, ghiNap() { return 'tat'; }, ghiCpu() { return 'tat'; }, ghiMau() { return 'tat'; },
  };
}

// Dùng ở phòng chờ: hỏi lớp có bật giám sát không (để hiện thông báo). Lỗi → false.
async function lopBatGiamSatAi(apiLop) {
  try { return !!(await api(apiLop('/ai/cau-hinh'), { chuyen401: false }))?.bat; } catch { return false; }
}
