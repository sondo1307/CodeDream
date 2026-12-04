// Các kịch bản thử hoc-online bằng Chrome thật (mỗi người một browser context riêng).
// Chạy qua chay.mjs (tự bật QLĐT giả + máy chủ), hoặc: HOC_ONLINE_URL=http://localhost:3391 node chay.mjs
import { chromium } from 'playwright-core';
import fs from 'node:fs';
import path from 'node:path';
import { randomBytes } from 'node:crypto';
import { chupManHinhGia, manHinhCanvas } from './man-hinh-gia.mjs';

const LOP = '40000000-0000-0000-0000-000000000001';
const MAT_KHAU = 'matkhau1';
// POST /api gọi thẳng (không qua api() của trang) phải có header này, như api() trong chung.js (chống CSRF).
const CHONG_CSRF = { 'X-Requested-With': 'hoc-online' };
const HS = {
  hs1: { ten: 'Trần Bé An', danhTinh: 'hv-30000000000000000000000000000001' },
  hs2: { ten: 'Lê Minh Bình', danhTinh: 'hv-30000000000000000000000000000002' },
  hs3: { ten: 'Phạm Thu Chi', danhTinh: 'hv-30000000000000000000000000000003' },
};
const GUONG = 'matrix(-1, 0, 0, 1, 0, 0)';
const CHROME = process.env.CHROME || '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome';

const ngu = (ms) => new Promise((r) => setTimeout(r, ms));
function chac(dk, loi) { if (!dk) throw new Error(loi); }

export async function chayKichBan({ base, qldt, thuMucGhiHinh, thuMucKetQua, hienTrinhDuyet = false, chi = null, khoiDongLai = null,
  duLieu = null, coMoHinh = false }) {
  const log = (...a) => console.log('  ·', ...a);
  fs.mkdirSync(thuMucKetQua, { recursive: true });
  const browser = await chromium.launch({
    executablePath: CHROME,
    headless: !hienTrinhDuyet,
    args: ['--use-fake-device-for-media-stream', '--use-fake-ui-for-media-stream',
      '--auto-select-desktop-capture-source=Entire screen', '--autoplay-policy=no-user-gesture-required'],
  });

  // ---------- Lỗi trang / console ----------
  const loiTrang = [];                       // { trang, noiDung }
  let choPhep = [/\/api\/toi\b.*\b401\b|\b401\b.*\/api\/toi\b/];   // lỗi được phép (thêm tạm trong từng kịch bản)
  // (v7) Giám sát AI tự bật ở mọi lớp: mẫu / tín hiệu cam đang bay đúng lúc lớp kết thúc hoặc vừa tắt giám sát nhận 410 / 409
  // (thiết kế mục 30.1: tín hiệu dừng vòng), Chrome tự ghi "Failed to load resource" lên console.
  choPhep.push(/\b(409|410)\b.*\/ai\/(man-hinh|cam)\b|\/ai\/(man-hinh|cam)\b.*\b(409|410)\b/);
  const trangs = [];
  let traLoiPrompt = null;   // chữ trả lời hộp prompt() (bảng trắng: công cụ Chữ)

  // (v4) manGia: màn hình chia sẻ là canvas vẽ trang giả (man-hinh-gia.mjs) thay cho "Entire screen" giả của Chrome;
  // choPhepRieng: lỗi console được phép riêng trang này.
  async function moTrang(ten, { manGia = false, choPhepRieng = [] } = {}) {
    const ctx = await browser.newContext({ permissions: ['camera', 'microphone'], viewport: { width: 1440, height: 900 }, baseURL: base });
    await ctx.addInitScript(() => {
      window.__dem = { gdm: 0, gum: 0 };
      const md = navigator.mediaDevices;
      if (!md) return;
      const g = md.getDisplayMedia?.bind(md), u = md.getUserMedia.bind(md);
      if (g) md.getDisplayMedia = (...a) => { window.__dem.gdm++; return g(...a); };
      md.getUserMedia = (...a) => { window.__dem.gum++; return u(...a); };
    });
    // Hộp xác nhận trong trang (xac-nhan.js) thay confirm(): tự bấm "Đồng ý"; hộp nhập chữ để kịch bản tự điền.
    await ctx.addInitScript(() => {
      new MutationObserver(() => {
        for (const n of document.querySelectorAll('.hop-thoai-nen:not([data-tu-bam])')) {
          if (n.querySelector('input')) continue;
          n.dataset.tuBam = '1';
          setTimeout(() => n.querySelector('.dong-y')?.click(), 0);
        }
      }).observe(document, { childList: true, subtree: true });
    });
    if (manGia) await ctx.addInitScript(manHinhCanvas);
    const page = await ctx.newPage();
    page.on('pageerror', (e) => loiTrang.push({ trang: ten, noiDung: 'pageerror: ' + e.message }));
    page.on('console', (m) => {
      if (m.type() !== 'error') return;
      const noiDung = `${m.text()} @ ${m.location()?.url || ''}`;
      if (choPhep.some((re) => re.test(noiDung)) || choPhepRieng.some((re) => re.test(noiDung))) return;
      loiTrang.push({ trang: ten, noiDung });
    });
    page.on('dialog', (d) => (d.type() === 'prompt' ? d.accept(traLoiPrompt ?? '') : d.accept()).catch(() => {}));
    // (v6) Không yêu cầu nào của trang / Worker được đi ra ngoài máy chủ thử + LiveKit (vd thống kê MediaPipe tới
    // odml.pa.googleapis.com — đã chặn trong worker-cam.js): tính là lỗi trang (kịch bản 15, 29, 39, 49 bắt). LiveKit có thể ở máy khác
    // (LiveKit:UrlTrinhDuyet, vd VPS): chỉ cho đường báo hiệu /rtc của nó.
    ctx.on('request', (q) => {
      let u;
      try { u = new URL(q.url()); } catch { return; }
      if (/^(https?|wss?):$/.test(u.protocol) && !['localhost', '127.0.0.1', '[::1]'].includes(u.hostname)
        && !/^\/rtc(\/|$)/.test(u.pathname)) {
        loiTrang.push({ trang: ten, noiDung: `yêu cầu ra ngoài máy: ${q.method()} ${u.origin}${u.pathname}` });
      }
    });
    const t = { ten, ctx, page };
    trangs.push(t);
    return t;
  }

  async function dangNhap(page, taiKhoan, { ghiNho = true, matKhau = MAT_KHAU } = {}) {
    await page.waitForSelector('#f-dn');
    await page.fill('#tai-khoan', taiKhoan);
    await page.fill('#mat-khau', matKhau);
    await page.setChecked('#f-dn [name=ghiNho]', ghiNho);
    await page.click('#nut-dn');
  }
  const cookieDn = async (ctx) => (await ctx.cookies()).find((c) => c.name.startsWith('hoc-online-'));

  // Thẻ học sinh trên trang giáo viên.
  const the = (page, ten) => page.locator('.the-hv', { has: page.locator('header b', { hasText: new RegExp(`^${ten}$`) }) });
  const nutThe = (page, ten, chu) => the(page, ten).locator('button', { hasText: chu });
  // Thanh dưới của giáo viên: các mục ít dùng (Hiện cam / Khoá mic cả lớp, Bản ghi…) nằm trong menu "Thêm".
  async function moThem(page) { if (await page.isHidden('#menu-them')) await page.click('#nut-them'); }
  async function dongThem(page) { if (await page.isVisible('#menu-them')) await page.keyboard.press('Escape'); }
  // (v7) Ba công tắc giám sát AI nằm trong bảng nổi của nút "AI" (#nut-ai / #menu-ai), không còn ở menu "Thêm".
  async function moBangAi(page) { if (await page.isHidden('#menu-ai')) await page.click('#nut-ai'); }
  async function dongBangAi(page) { if (await page.isVisible('#menu-ai')) await page.keyboard.press('Escape'); }
  // Ảnh chụp màn hình để người xem đối chiếu (bản 7): ANH=<thư mục> (mặc định ket-qua), tên 7m-*.png.
  const THU_MUC_ANH = process.env.ANH || thuMucKetQua;
  async function chup7m(page, ten, sel = null) {
    try {
      fs.mkdirSync(THU_MUC_ANH, { recursive: true });
      const f = path.join(THU_MUC_ANH, `7m-${ten}.png`);
      if (sel) await page.locator(sel).screenshot({ path: f }); else await page.screenshot({ path: f });
    } catch (e) { log('không chụp được 7m-' + ten + ': ' + e.message); }
  }
  // Tâm biểu tượng (::before, vẽ bằng mask SVG) so với tâm nút tròn ở thanh nổi; trả các nút lệch quá 1px.
  async function bieuTuongLech(page) {
    return page.evaluate(() => [...document.querySelectorAll('#thanh-duoi .nut-tron')]
      .filter((n) => n.offsetWidth > 0 && !n.closest('.menu-them')).map((n) => {
        const b = getComputedStyle(n, '::before'), r = n.getBoundingClientRect();
        const bt = parseFloat(getComputedStyle(n).borderTopWidth) || 0, bl = parseFloat(getComputedStyle(n).borderLeftWidth) || 0;
        const x = bl + parseFloat(b.marginLeft) + parseFloat(b.width) / 2 - r.width / 2;
        const y = bt + parseFloat(b.marginTop) + parseFloat(b.height) / 2 - r.height / 2;
        return { id: n.id, x: Math.round(x * 10) / 10, y: Math.round(y * 10) / 10, w: b.width, pos: b.position };
      }));
  }

  async function vaoLopHocSinh(page) {
    await page.waitForSelector('#nut-cam:not([disabled])');
    await page.click('#nut-cam');
    await page.waitForSelector('#nut-cam.xong');
    await page.click('#nut-man');
    await page.waitForSelector('#nut-man.xong', { timeout: 10000 });
    await page.click('#nut-vao');
    await page.waitForSelector('#lop:not([hidden])', { timeout: 20000 });
    await page.waitForFunction(() => room?.state === 'connected'
      && !!room.localParticipant.getTrackPublication('screen_share')?.track
      && !!room.localParticipant.getTrackPublication('camera')?.track, null, { timeout: 20000 });
  }

  // Byte màn hình học sinh đã gửi (cộng mọi outbound-rtp của sender màn hình).
  const byteMan = (page) => page.evaluate(async () => {
    const t = room?.localParticipant.getTrackPublication('screen_share')?.track;
    if (!t?.sender) return 0;
    let b = 0;
    (await t.sender.getStats()).forEach((r) => { if (r.type === 'outbound-rtp') b += r.bytesSent || 0; });
    return b;
  });
  async function tocDoMan(page, giay = 3) {
    const a = await byteMan(page); await ngu(giay * 1000); const b = await byteMan(page);
    return (b - a) / giay / 1024;   // KB/s
  }

  // Thẻ học sinh trên trang giáo viên có đủ Cam + Màn hình (đang phát, không tắt tiếng). Hỏng thì in trạng thái track hai bên.
  async function theDuCamMan(k, ms = 15000) {
    try {
      for (const nguon of ['Cam', 'Màn hình'])
        await the(gv.page, HS[k].ten).locator('.huy-hieu .ok', { hasText: new RegExp(`^${nguon}$`) }).waitFor({ timeout: ms });
    } catch (e) {
      const ben = await gv.page.evaluate((d) => [...phongs.values()].map((ph) => {
        const p = ph.room.remoteParticipants.get(d);
        return p ? `${ph.key}(${p.sid}): ` + [...p.trackPublications.values()].map((x) => x.source + (x.isMuted ? '(tắt)' : '')).join(',') : null;
      }).filter(Boolean).join(' | ') || 'không có mặt', HS[k].danhTinh);
      const hsTrang = { hs1, hs2, hs3 }[k]?.page;
      const minh = hsTrang ? await hsTrang.evaluate(async () => {
        const ds = [];
        for (const x of room?.localParticipant.trackPublications.values() || []) {
          const se = x.track?.sender;
          let by = 0;
          if (se) (await se.getStats()).forEach((v) => { if (v.type === 'outbound-rtp') by += v.bytesSent || 0; });
          ds.push(`${x.source}${x.isMuted ? '(tắt)' : ''}[sid=${x.trackSid} act=${se ? se.getParameters().encodings.map((e) => e.active).join('/') : '-'} byte=${by} ${x.track?.mediaStreamTrack.readyState}]`);
        }
        return `${room?.name} ${room?.state} sid=${room?.localParticipant.sid} nhom=${phien?.nhomSo} ` + ds.join(',');
      }).catch((e) => '? ' + e.message) : '?';
      throw new Error(`thẻ ${k} thiếu Cam/Màn hình: giáo viên thấy [${ben}], học sinh phát [${minh}]`);
    }
  }

  const transform = (page, sel) => page.$eval(sel, (e) => getComputedStyle(e).transform);
  // (bản 7) Video xem trực tiếp trong thẻ học sinh (trang giáo viên). nguon: 'camera' | 'screen_share' | null (bất kỳ).
  const doiVideoThe = (page, danhTinh, nguon = null, ms = 20000) => page.waitForFunction(([d, n]) => {
    const o = hv.get(d)?.the.querySelector('.xem-the' + (n ? `[data-nguon="${n}"]` : '') + ' .video-chinh video');
    return !!o && o.videoWidth > 0 && !o.paused;
  }, [danhTinh, nguon], { timeout: ms });
  const kichThuocVideoThe = (page, danhTinh) => page.evaluate((d) => {
    const v = hv.get(d)?.the.querySelector('.xem-the .video-chinh video');
    return v ? { rong: v.videoWidth, cao: v.videoHeight, w: Math.round(v.getBoundingClientRect().width), transform: getComputedStyle(v).transform } : null;
  }, danhTinh);

  // ---------- Chạy từng kịch bản ----------
  const ketQua = [];
  async function kichBan(so, ten, fn) {
    if (chi && !chi.includes(String(so))) return;
    const dau = loiTrang.length;
    console.log(`\n[${so}] ${ten}`);
    const t0 = Date.now();
    try {
      await fn();
      ketQua.push({ so, ten, ok: true, giay: (Date.now() - t0) / 1000 });
      console.log(`  ✔ ĐẠT (${((Date.now() - t0) / 1000).toFixed(1)}s)`);
    } catch (e) {
      ketQua.push({ so, ten, ok: false, loi: e.message.split('\n')[0], giay: (Date.now() - t0) / 1000 });
      console.log(`  ✘ HỎNG: ${e.message.split('\n').slice(0, 3).join(' | ')}`);
      for (const t of trangs) await t.page.screenshot({ path: path.join(thuMucKetQua, `${so}-${t.ten}.png`) }).catch(() => {});
    }
    for (const l of loiTrang.slice(dau)) console.log(`  ! [${l.trang}] ${l.noiDung}`);
  }

  const urlLop = `/lop/${LOP}`;
  let hs1, hs2, hs3, gv;
  const idManHs = {};   // id MediaStreamTrack màn hình lúc vào lớp

  // 1. Đăng nhập
  await kichBan(1, 'Đăng nhập, ghi nhớ, vai trò khác, quay lại lớp sau khi đăng nhập', async () => {
    choPhep.push(/dang-nhap.*\b(401|403)\b|\b(401|403)\b.*dang-nhap/);
    const thu = await moTrang('thu-dn');
    // Sai mật khẩu
    await thu.page.goto('/dang-nhap.html');
    await dangNhap(thu.page, 'hs1', { matKhau: 'sai-mat-khau' });
    await thu.page.waitForFunction(() => /Sai tài khoản hoặc mật khẩu/.test(document.querySelector('#loi').textContent));
    chac(!(await cookieDn(thu.ctx)), 'sai mật khẩu mà vẫn có cookie');
    log('sai mật khẩu → báo lỗi, không có cookie');
    // Không ghi nhớ → cookie phiên
    await dangNhap(thu.page, 'hs1', { ghiNho: false });
    await thu.page.waitForURL((u) => u.pathname === '/');
    let c = await cookieDn(thu.ctx);
    chac(c && c.expires === -1, `không ghi nhớ mà cookie có hạn: ${c?.expires}`);
    chac(c.httpOnly && c.sameSite === 'Lax', `cookie thiếu HttpOnly/SameSite=Lax: ${JSON.stringify(c)}`);
    log('không ghi nhớ → cookie phiên, HttpOnly, SameSite=Lax');
    // Đợi trang "Lớp của tôi" gọi xong /api/lop + /lich rồi mới xoá cookie (không thì /lich đang chạy nhận 401).
    await thu.page.waitForLoadState('networkidle').catch(() => {});
    await thu.ctx.clearCookies();
    // Phụ huynh → 403
    await thu.page.goto('/dang-nhap.html');
    await dangNhap(thu.page, 'ph1');
    await thu.page.waitForFunction(() => /không dùng cho lớp học online/.test(document.querySelector('#loi').textContent));
    chac(!(await cookieDn(thu.ctx)), 'phụ huynh vẫn có cookie');
    const r403 = await thu.ctx.request.post('/api/dang-nhap', { data: { taiKhoan: 'ph1', matKhau: MAT_KHAU, ghiNho: true }, headers: CHONG_CSRF });
    chac(r403.status() === 403, `phụ huynh: mong 403, nhận ${r403.status()}`);
    log('phụ huynh → 403 "Tài khoản này không dùng cho lớp học online"');
    // API chưa đăng nhập → 401 JSON
    const r401 = await thu.ctx.request.post(`/api/lop/${LOP}/vao`);
    chac(r401.status() === 401, `API chưa đăng nhập: mong 401, nhận ${r401.status()}`);
    await thu.ctx.close();
    trangs.splice(trangs.indexOf(thu), 1);

    // hs1: mở link lớp khi chưa đăng nhập → trang đăng nhập → đăng nhập (ghi nhớ) → về đúng lớp
    hs1 = await moTrang('hs1');
    await hs1.page.goto(urlLop);
    await hs1.page.waitForURL(/\/dang-nhap\.html\?tiep=/);
    chac(decodeURIComponent(new URL(hs1.page.url()).search).includes(urlLop), 'tiep= không chứa link lớp: ' + hs1.page.url());
    await dangNhap(hs1.page, 'hs1', { ghiNho: true });
    await hs1.page.waitForURL((u) => u.pathname === '/hoc-vien.html' && u.searchParams.get('lop') === LOP);
    c = await cookieDn(hs1.ctx);
    const ngay = (c.expires - Date.now() / 1000) / 86400;
    chac(ngay > 29 && ngay < 31, `ghi nhớ: cookie phải hạn ~30 ngày, đang ${ngay.toFixed(2)} ngày`);
    log(`ghi nhớ → cookie bền ${ngay.toFixed(1)} ngày; /lop/{id} → đăng nhập → ${new URL(hs1.page.url()).pathname}`);
    choPhep.pop();
  });

  // 2. Tên lấy từ QLĐT
  await kichBan(2, 'Tên học sinh lấy từ QLĐT, không sửa được', async () => {
    const p = hs1.page;
    await p.waitForFunction((t) => document.querySelector('#ban-la')?.textContent === 'Bạn: ' + t, HS.hs1.ten);
    const oNhap = await p.$$eval('input, textarea, [contenteditable]', (ds) => ds.filter((e) => e.id !== 'o-nhap').map((e) => e.id || e.name || e.tagName));
    chac(oNhap.length === 0, 'trang học sinh có ô nhập: ' + oNhap.join(','));
    const toi = await (await hs1.ctx.request.get('/api/toi')).json();
    chac(toi.hoTen === HS.hs1.ten, 'api/toi hoTen = ' + toi.hoTen);
    log(`phòng chờ: "Bạn: ${HS.hs1.ten}" (hồ sơ học viên, không phải tên tài khoản), không có ô nhập tên`);
  });

  // 3. Phòng chờ
  await kichBan(3, 'Phòng chờ: phải bật cam + toàn màn hình mới vào được', async () => {
    const p = hs1.page;
    await p.waitForSelector('#nut-cam:not([disabled])');
    chac(await p.isDisabled('#nut-vao'), 'chưa bật gì mà Vào lớp đã bấm được');
    await p.click('#nut-cam');
    await p.waitForSelector('#nut-cam.xong');
    chac(await p.isDisabled('#nut-vao'), 'mới bật cam mà Vào lớp đã bấm được');
    await p.click('#nut-man');
    await p.waitForSelector('#nut-man.xong', { timeout: 10000 });
    const mat = await p.evaluate(() => manTrack.mediaStreamTrack.getSettings().displaySurface);
    chac(mat === 'monitor', 'displaySurface = ' + mat);
    chac(!(await p.isDisabled('#nut-vao')), 'đã bật cả hai mà Vào lớp vẫn khoá');
    // 14 (một phần): xem trước ở phòng chờ như gương
    chac((await transform(p, '#xem-cam')) === GUONG, 'ô xem trước cam ở phòng chờ không lật gương: ' + await transform(p, '#xem-cam'));
    chac((await transform(p, '#xem-man')) === 'none', 'ô xem trước màn hình bị lật');
    await p.click('#nut-vao');
    await p.waitForSelector('#lop:not([hidden])', { timeout: 20000 });
    await p.waitForFunction(() => room?.state === 'connected' && !!room.localParticipant.getTrackPublication('screen_share')?.track);
    idManHs.hs1 = await p.evaluate(() => manTrack.mediaStreamTrack.id);
    log('khoá Vào lớp cho tới khi có cam + toàn màn hình (displaySurface=monitor); đã vào phòng', await p.evaluate(() => room.name));
  });

  // 4. Giáo viên vào, danh sách học sinh
  await kichBan(4, 'Giáo viên vào lớp; thẻ đủ 3 học sinh, "Chưa vào lớp"; thẻ cập nhật khi vào', async () => {
    gv = await moTrang('gv1');
    await gv.page.goto(urlLop);
    await gv.page.waitForURL(/dang-nhap/);
    await dangNhap(gv.page, 'gv1');
    await gv.page.waitForURL((u) => u.pathname === '/giao-vien.html');
    await gv.page.waitForSelector('#lop:not([hidden])', { timeout: 20000 });
    await gv.page.waitForFunction(() => document.querySelectorAll('.the-hv').length === 3);
    await gv.page.waitForFunction(() => document.querySelectorAll('.the-hv.vang').length === 2);
    for (const k of ['hs2', 'hs3']) chac((await the(gv.page, HS[k].ten).textContent()).includes('Chưa vào lớp'), `${k} không hiện "Chưa vào lớp"`);
    await the(gv.page, HS.hs1.ten).locator('.huy-hieu .ok', { hasText: 'Màn hình' }).waitFor();
    chac((await gv.page.textContent('#dem')).startsWith('1/3'), 'đếm: ' + await gv.page.textContent('#dem'));
    log('3 thẻ; hs2, hs3 "Chưa vào lớp"; hs1 có Cam + Màn hình;', await gv.page.textContent('#dem'));

    hs2 = await moTrang('hs2');
    await hs2.page.goto(urlLop);
    await dangNhap(hs2.page, 'hs2');
    await hs2.page.waitForURL((u) => u.pathname === '/hoc-vien.html');
    await vaoLopHocSinh(hs2.page);
    idManHs.hs2 = await hs2.page.evaluate(() => manTrack.mediaStreamTrack.id);
    await the(gv.page, HS.hs2.ten).locator('.huy-hieu .ok', { hasText: 'Màn hình' }).waitFor({ timeout: 15000 });
    await the(gv.page, HS.hs2.ten).locator('.huy-hieu .ok', { hasText: 'Cam' }).waitFor();
    chac(!(await the(gv.page, HS.hs2.ten).textContent()).includes('Chưa vào lớp'), 'thẻ hs2 vẫn "Chưa vào lớp"');
    hs3 = await moTrang('hs3');
    await hs3.page.goto(urlLop);
    await dangNhap(hs3.page, 'hs3');
    await hs3.page.waitForURL((u) => u.pathname === '/hoc-vien.html');
    await vaoLopHocSinh(hs3.page);
    idManHs.hs3 = await hs3.page.evaluate(() => manTrack.mediaStreamTrack.id);
    await the(gv.page, HS.hs3.ten).locator('.huy-hieu .ok', { hasText: 'Màn hình' }).waitFor({ timeout: 15000 });
    await gv.page.waitForFunction(() => document.querySelector('#dem').textContent.startsWith('3/3'));
    log('hs2, hs3 vào → thẻ chuyển sang có mặt;', await gv.page.textContent('#dem'));
  });

  // 2 (tiếp): giáo viên thấy đúng tên; học sinh không tự đổi tên được
  await kichBan('2b', 'Giáo viên thấy đúng tên QLĐT; học sinh tự đổi tên LiveKit bị chặn', async () => {
    chac((await the(gv.page, HS.hs1.ten).count()) === 1, 'không có thẻ tên ' + HS.hs1.ten);
    const tenLk = await gv.page.evaluate((d) => viTri(d)?.p.name, HS.hs1.danhTinh);
    chac(tenLk === HS.hs1.ten, 'tên LiveKit giáo viên thấy: ' + tenLk);
    choPhep.push(/permission|denied|not allowed|UpdateParticipant|metadata|timeout/i);
    const kq = await hs1.page.evaluate(async () => {
      try { await Promise.race([room.localParticipant.setName('Tên giả'), new Promise((_, l) => setTimeout(() => l(new Error('timeout')), 6000))]); return 'ok'; }
      catch (e) { return 'loi: ' + e.message; }
    });
    await ngu(1500);
    choPhep.pop();
    const sau = await gv.page.evaluate((d) => viTri(d)?.p.name, HS.hs1.danhTinh);
    chac(sau === HS.hs1.ten, `học sinh tự đổi được tên thành "${sau}"`);
    log(`setName("Tên giả") → ${kq}; giáo viên vẫn thấy "${sau}"`);
  });

  // 5. Kiểm tra đột xuất
  await kichBan(5, 'Kiểm tra cả lớp (ảnh), xem trực tiếp màn hình, dynacast dừng gửi khi đóng', async () => {
    const p = gv.page;
    // LiveKit chỉ báo "không ai nhận" sau ~10 giây kể từ lúc phát, nên đợi tối đa 20 giây.
    let truoc = Infinity;
    for (const het = Date.now() + 20000; Date.now() < het;) { truoc = await tocDoMan(hs1.page, 2); if (truoc < 2) break; }
    log(`hs1 gửi màn hình khi không ai xem: ${truoc.toFixed(2)} KB/s`);
    chac(truoc < 2, `không ai xem mà học sinh vẫn gửi màn hình ${truoc.toFixed(1)} KB/s`);
    await p.click('#chup-ca-lop');
    await p.waitForFunction(() => {
      const anh = [...document.querySelectorAll('.the-hv .anh-chup img')];
      return anh.length >= 6 && anh.every((i) => i.complete && i.naturalWidth > 0);
    }, null, { timeout: 20000 });
    const anh = await p.$$eval('.the-hv .anh-chup img', (ds) => ds.map((i) => `${i.alt}:${i.naturalWidth}x${i.naturalHeight}`));
    log('ảnh chụp:', anh.join(', '));
    await nutThe(p, HS.hs1.ten, '🖥 Xem').click();
    // (bản 7) Xem trực tiếp phát ngay trong thẻ của học sinh, không mở hộp to.
    await doiVideoThe(p, HS.hs1.danhTinh, 'screen_share');
    chac(await p.isHidden('#hop-xem'), 'bấm 🖥 Xem mà vẫn mở hộp xem to');
    const kt = await kichThuocVideoThe(p, HS.hs1.danhTinh);
    const dangXem = await tocDoMan(hs1.page);
    log(`xem trực tiếp màn hình hs1 trong thẻ: ${kt.rong}x${kt.cao} (ô ${kt.w}px); hs1 gửi ${dangXem.toFixed(1)} KB/s`);
    chac(dangXem > 5, 'đang xem mà học sinh gần như không gửi màn hình');
    chac((await nutThe(p, HS.hs1.ten, '🖥 Xem').getAttribute('aria-pressed')) === 'true', 'nút 🖥 Xem không ở trạng thái đang xem');
    // Bấm video trong thẻ → phóng to; đóng phóng to → thẻ vẫn phát
    await the(p, HS.hs1.ten).locator('.xem-the .video-chinh').click();
    await p.waitForFunction(() => { const v = document.querySelector('#hop-xem:not([hidden]) #noi-xem video'); return v && v.videoWidth > 0; }, null, { timeout: 20000 });
    await p.click('#dong-xem');
    await doiVideoThe(p, HS.hs1.danhTinh, 'screen_share', 5000);
    log('bấm video trong thẻ → phóng to; đóng → thẻ vẫn phát');
    await the(p, HS.hs1.ten).locator('.xem-the .dong-xem-the').click();
    await p.waitForFunction((d) => !hv.get(d).the.querySelector('.xem-the') && !!hv.get(d).the.querySelector('.anh-chup'), HS.hs1.danhTinh, { timeout: 5000 });
    let sau = Infinity;
    const het = Date.now() + 15000;
    while (Date.now() < het) { sau = await tocDoMan(hs1.page, 2); if (sau < 2) break; }
    log(`sau khi đóng xem: ${sau.toFixed(2)} KB/s`);
    chac(sau < 2, `đóng xem 15 giây mà học sinh vẫn gửi màn hình ${sau.toFixed(1)} KB/s`);
    for (const k of ['hs1', 'hs2', 'hs3']) await theDuCamMan(k);
  });

  // 5b (bản 7). Hiện màn hình cả lớp, khung phóng to ảnh (sao chép / tải / ⭐ lưu), Thư mục lớp, biểu tượng giữa nút tròn
  await kichBan('5b', 'Hiện màn hình cả lớp (lớp thấp) + cam góc; ảnh: sao chép, tải, ⭐ lưu thư mục lớp; trang Thư mục lớp; nút tròn căn giữa', async () => {
    const p = gv.page;
    const ds = ['hs1', 'hs2', 'hs3'].map((k) => HS[k].danhTinh);
    // --- Hiện màn hình cả lớp ---
    await moThem(p);
    await p.check('#hien-man');
    await dongThem(p);
    for (const d of ds) await doiVideoThe(p, d, 'screen_share');
    let rong = [];
    for (const het = Date.now() + 20000; Date.now() < het; await ngu(1000)) {
      rong = await Promise.all(ds.map((d) => kichThuocVideoThe(p, d).then((x) => x?.rong || 0)));
      if (rong.every((r) => r > 0 && r <= 640)) break;
    }
    log('hiện màn hình cả lớp: độ rộng video nhận', rong.join(', '));
    chac(rong.every((r) => r > 0 && r <= 640), 'màn hình cả lớp không ở lớp thấp (≤ 640px): ' + rong.join(', '));
    chac(await p.isHidden('#hop-xem'), 'hiện màn hình cả lớp mà mở hộp to');
    await chup7m(p, 'gv-man-ca-lop');
    // Bật thêm cam cả lớp → màn hình to + cam nhỏ ở góc
    await moThem(p);
    await p.check('#hien-cam');
    await dongThem(p);
    await p.waitForFunction((ds) => ds.every((d) => { const v = hv.get(d)?.the.querySelector('.xem-the[data-nguon="screen_share"] .goc-cam video'); return v && v.videoWidth > 0; }), ds, { timeout: 20000 });
    log('bật cả cam cả lớp: mỗi thẻ màn hình to + cam ở góc');
    await p.screenshot({ path: path.join(thuMucKetQua, '5b-gv-man-ca-lop.png') }).catch(() => {});
    await moThem(p);
    await p.uncheck('#hien-man');
    await p.uncheck('#hien-cam');
    await dongThem(p);
    await p.waitForFunction(() => !document.querySelector('.the-hv .xem-the'), null, { timeout: 5000 });
    let sau = Infinity;
    for (const het = Date.now() + 20000; Date.now() < het;) { sau = await tocDoMan(hs1.page, 2); if (sau < 2) break; }
    log(`tắt hiện màn hình cả lớp → hs1 gửi màn hình ${sau.toFixed(2)} KB/s`);
    chac(sau < 2, `tắt hiện màn hình cả lớp mà học sinh vẫn gửi ${sau.toFixed(1)} KB/s`);

    // --- Biểu tượng nằm chính giữa nút tròn (kể cả nút đỏ / xanh, viên thuốc Rời lớp) ---
    for (const [ten, trang, toiThieu] of [['gv', p, 8], ['hs1', hs1.page, 5]]) {
      const lech = await bieuTuongLech(trang);
      const sai = lech.filter((l) => !(Math.abs(l.x) <= 1 && Math.abs(l.y) <= 1) || l.pos !== 'absolute');
      chac(lech.length >= toiThieu && !sai.length, `${ten}: biểu tượng lệch tâm nút (>1px): ` + JSON.stringify(sai.length ? sai : lech));
      log(`${ten}: ${lech.length} nút tròn ở thanh nổi, tâm biểu tượng trùng tâm nút (≤ 1px)`);
    }
    await chup7m(p, 'thanh-noi-gv', '#thanh-duoi');
    await chup7m(hs1.page, 'thanh-noi-hs', '#thanh-duoi');

    // --- Khung phóng to ảnh: Sao chép, Tải, ⭐ Lưu vào thư mục lớp ---
    // Cấp quyền theo origin THAY danh sách quyền cũ của origin đó: phải kèm camera / micro, không thì cam giáo viên bị tắt.
    await gv.ctx.grantPermissions(['camera', 'microphone', 'clipboard-read', 'clipboard-write'], { origin: base });
    await the(p, HS.hs1.ten).locator('.anh-chup img[alt="Màn hình"]').click();
    await p.waitForSelector('#xem-anh #sao-chep-anh');
    for (const id of ['#tai-anh', '#luu-thu-muc', '#dong-xem-anh']) chac(await p.isVisible('#xem-anh ' + id), 'khung ảnh thiếu ' + id);
    await p.waitForFunction(() => { const i = document.querySelector('#xem-anh img'); return i?.complete && i.naturalWidth > 0; });
    await chup7m(p, 'khung-anh');
    const [dl] = await Promise.all([p.waitForEvent('download', { timeout: 10000 }), p.click('#tai-anh')]);
    const tenTai = dl.suggestedFilename();
    chac(/^[A-Za-z0-9-]+-man-hinh-\d{8}-\d{4}\.jpg$/.test(tenTai), 'tên file tải về: ' + tenTai);
    const fileTai = path.join(thuMucKetQua, tenTai);
    await dl.saveAs(fileTai);
    chac(fs.statSync(fileTai).size > 1000, 'file tải về quá nhỏ');
    fs.rmSync(fileTai, { force: true });
    await p.click('#sao-chep-anh');
    await p.locator('#thong-bao .tb', { hasText: 'Đã sao chép ảnh' }).waitFor({ timeout: 10000 });
    const kieu = await p.evaluate(async () => { try { return (await navigator.clipboard.read()).flatMap((x) => x.types).join(','); } catch (e) { return 'loi: ' + e.message; } });
    chac(kieu.includes('image/png'), 'bộ nhớ tạm không có ảnh PNG: ' + kieu);
    log(`tải ảnh "${tenTai}"; sao chép → bộ nhớ tạm ${kieu}`);
    const tenAnh = await p.evaluate((d) => hv.get(d).anh['man-hinh'].ten, HS.hs1.danhTinh);
    await p.click('#luu-thu-muc');
    await p.waitForFunction(() => document.querySelector('#luu-thu-muc')?.textContent.includes('Đã lưu'), null, { timeout: 10000 });
    const tm = await (await gv.ctx.request.get(`/api/lop/${LOP}/thu-muc`)).json();
    const buoiCo = (tm.buoi || []).find((b) => (b.anh || []).some((a) => a.ten === tenAnh));
    chac(buoiCo, 'ảnh đã lưu không có trong GET /thu-muc: ' + JSON.stringify(tm).slice(0, 300));
    const lai = await gv.ctx.request.post(`/api/lop/${LOP}/thu-muc/anh`, { headers: CHONG_CSRF, data: { ten: tenAnh } });
    chac(lai.ok() && (await lai.json()).daCo === true, 'lưu lại lần 2 không idempotent: ' + lai.status());
    await p.keyboard.press('Escape');
    chac(await p.locator('#xem-anh').count() === 0, 'Esc không đóng khung ảnh');
    log(`⭐ lưu → thư mục "${buoiCo.nhan}" (${buoiCo.khoa}); lưu lại → daCo`);
    // Học sinh không xem được thư mục lớp; tên đường dẫn lạ bị từ chối
    const hsTm = await hs1.ctx.request.get(`/api/lop/${LOP}/thu-muc`);
    chac(hsTm.status() === 403, 'học sinh GET /thu-muc: ' + hsTm.status());
    const la = await gv.ctx.request.get(`/api/lop/${LOP}/thu-muc/anh/..%2F..%2Fbi-mat.json`);
    chac([400, 404].includes(la.status()), 'đường dẫn lạ: ' + la.status());

    // --- Trang Thư mục lớp: link ở trang chủ, ảnh đã lưu, phóng to, xoá ---
    const tp = await gv.ctx.newPage();
    tp.on('dialog', (d) => d.accept().catch(() => {}));
    tp.on('console', (m) => { if (m.type() === 'error' && !choPhep.some((re) => re.test(m.text()))) loiTrang.push({ trang: 'gv1-thu-muc', noiDung: m.text() }); });
    try {
      await tp.goto('/');
      const link = tp.locator(`#cac-lop li[data-lop="${LOP}"] a.thu-muc-lop`);
      await link.waitFor({ timeout: 10000 });
      await link.click();
      await tp.waitForURL((u) => u.pathname === '/thu-muc.html');
      const o = tp.locator(`.o-anh[data-ten="${tenAnh}"]`);
      await o.waitFor({ timeout: 10000 });
      await tp.waitForFunction((t) => { const i = document.querySelector(`.o-anh[data-ten="${t}"] img`); return i?.complete && i.naturalWidth > 0; }, tenAnh);
      chac((await o.locator('xpath=ancestor::section[contains(@class,"buoi-tm")]/header/h2').textContent()) === buoiCo.nhan, 'nhãn buổi trên trang khác API');
      await tp.screenshot({ path: path.join(thuMucKetQua, '5b-thu-muc.png'), fullPage: true }).catch(() => {});
      await chup7m(tp, 'thu-muc');
      await o.locator('button.mo-anh').click();
      await tp.waitForSelector('#xem-anh #xoa-anh');
      await tp.screenshot({ path: path.join(thuMucKetQua, '5b-thu-muc-anh.png') }).catch(() => {});
      chac(await tp.isVisible('#xem-anh #sao-chep-anh') && await tp.isVisible('#xem-anh #tai-anh'), 'khung ảnh thư mục thiếu nút');
      await tp.click('#xoa-anh');   // confirm() tự đồng ý
      await o.waitFor({ state: 'detached', timeout: 10000 });
      const sauXoa = await (await gv.ctx.request.get(`/api/lop/${LOP}/thu-muc`)).json();
      chac(!(sauXoa.buoi || []).some((b) => (b.anh || []).some((a) => a.ten === tenAnh)), 'xoá rồi mà API còn ảnh');
      log('trang chủ → 📁 Thư mục lớp → thấy ảnh trong đúng buổi, phóng to, xoá được');
    } finally { await tp.close(); }
    const hp = await hs1.ctx.newPage();
    try {
      await hp.goto('/');
      await hp.waitForSelector(`#cac-lop li[data-lop="${LOP}"]`);
      chac(await hp.locator('a.thu-muc-lop').count() === 0, 'học sinh thấy link Thư mục lớp');
    } finally { await hp.close(); }
  });

  // 14. Gương
  await kichBan(14, 'Cam của mình như gương; giáo viên thấy cam học sinh đúng chiều', async () => {
    chac((await transform(hs1.page, '#cam-minh')) === GUONG, 'ô "Bạn" của học sinh không lật: ' + await transform(hs1.page, '#cam-minh'));
    chac((await transform(gv.page, '#cam-minh')) === GUONG, 'ô "Bạn" của giáo viên không lật');
    await gv.page.waitForFunction(() => !!minh.cam, null, { timeout: 10000 });
    await nutThe(gv.page, HS.hs1.ten, '📷 Cam').click();
    await doiVideoThe(gv.page, HS.hs1.danhTinh, 'camera');
    chac((await kichThuocVideoThe(gv.page, HS.hs1.danhTinh)).transform === 'none', 'giáo viên thấy cam học sinh bị lật');
    chac(await gv.page.isHidden('#hop-xem'), 'bấm 📷 Cam mà vẫn mở hộp xem to');
    await chup7m(gv.page, 'gv-cam-trong-the');
    await nutThe(gv.page, HS.hs1.ten, '📷 Cam').click();   // bấm lần nữa = đóng
    await gv.page.waitForFunction((d) => !hv.get(d).the.querySelector('.xem-the'), HS.hs1.danhTinh, { timeout: 5000 });
    // Hiện cam cả lớp: video trong thẻ không lật
    await moThem(gv.page);
    await gv.page.check('#hien-cam');
    await dongThem(gv.page);
    await gv.page.waitForFunction(() => { const v = document.querySelector('.the-hv video'); return v && v.videoWidth > 0; }, null, { timeout: 20000 });
    chac((await gv.page.$eval('.the-hv video', (v) => getComputedStyle(v).transform)) === 'none', 'cam học sinh trong thẻ bị lật');
    await moThem(gv.page);
    await gv.page.uncheck('#hien-cam');
    await dongThem(gv.page);
    // Học sinh thấy cam giáo viên đúng chiều
    await hs1.page.waitForFunction(() => document.querySelector('#cam-gv')?.videoWidth > 0, null, { timeout: 15000 });
    chac((await transform(hs1.page, '#cam-gv')) === 'none', 'học sinh thấy cam giáo viên bị lật');
    log('phòng chờ + "Bạn" (hs, gv) lật gương; xem cam / thẻ / cam giáo viên không lật');
  });

  // 6. Riêng tư
  await kichBan(6, 'Học sinh không xem được màn hình / cam của bạn ở lớp chính', async () => {
    choPhep.push(/permission|not allowed|subscri/i);
    const kq = await hs2.page.evaluate(async (d) => {
      const p = room.remoteParticipants.get(d);
      const ra = {};
      for (const nguon of ['screen_share', 'camera']) {
        const pub = p.getTrackPublication(nguon);
        if (!pub) { ra[nguon] = 'không có'; continue; }
        pub.setSubscribed(true);
        await new Promise((r) => setTimeout(r, 3000));
        ra[nguon] = { quyen: pub.permissionStatus, coTrack: !!pub.track, daNhan: pub.isSubscribed };
        pub.setSubscribed(false);
      }
      const mic = [...room.remoteParticipants.values()].map((x) => x.identity);
      return { ra, nguoi: mic };
    }, HS.hs1.danhTinh);
    choPhep.pop();
    log(JSON.stringify(kq.ra));
    for (const nguon of ['screen_share', 'camera']) {
      const x = kq.ra[nguon];
      chac(typeof x === 'object', `hs1 không phát ${nguon}`);
      chac(x.quyen === 'not_allowed' && !x.coTrack, `hs2 nhận được ${nguon} của hs1: ${JSON.stringify(x)}`);
    }
  });

  // 7. Mic
  await kichBan(7, 'Mic: bật, giáo viên tắt, mời nói, khoá mic', async () => {
    const p = gv.page, h = hs1.page;
    await h.click('#nut-mic');
    await the(p, HS.hs1.ten).getByText('🎤 Đang mở mic').waitFor({ timeout: 10000 });
    log('hs1 bật mic → thẻ "Đang mở mic"');
    await nutThe(p, HS.hs1.ten, '🔇 Tắt mic').click();
    await h.waitForFunction(() => room.localParticipant.getTrackPublication('microphone')?.isMuted === true, null, { timeout: 10000 });
    await h.waitForFunction(() => document.querySelector('#nut-mic').textContent.includes('Bật mic'));
    await the(p, HS.hs1.ten).getByText('Mic tắt').waitFor();
    log('giáo viên Tắt mic → mic hs1 bị tắt, nút về "Bật mic"');
    await nutThe(p, HS.hs1.ten, '🎤 Mời nói').click();
    await h.waitForSelector('#hop-moi-mic:not([hidden])', { timeout: 10000 });
    await h.click('#nhan-mic');
    await the(p, HS.hs1.ten).getByText('🎤 Đang mở mic').waitFor({ timeout: 10000 });
    log('Mời nói → hs1 thấy hộp mời, nhận → mic mở');
    await moThem(p);
    await p.check('#khoa-mic');
    await dongThem(p);
    await h.waitForFunction(() => { const n = document.querySelector('#nut-mic'); return n.disabled && n.textContent.includes('khoá'); }, null, { timeout: 10000 });
    await h.waitForFunction(() => !room.localParticipant.isMicrophoneEnabled, null, { timeout: 10000 });
    await the(p, HS.hs1.ten).getByText('Mic tắt').waitFor({ timeout: 10000 });
    chac(await nutThe(p, HS.hs1.ten, '🎤 Mời nói').isDisabled(), 'khoá mic mà nút Mời nói vẫn bấm được');
    log('Khoá mic → nút mic hs1 bị khoá, mic tắt');
    await moThem(p);
    await p.uncheck('#khoa-mic');
    await dongThem(p);
    await h.waitForFunction(() => !document.querySelector('#nut-mic').disabled, null, { timeout: 10000 });
    log('mở khoá → nút mic bấm lại được');
    for (const k of ['hs1', 'hs2', 'hs3']) await theDuCamMan(k);
  });

  // 8. Chuyển tab + giơ tay
  await kichBan(8, 'Chuyển tab, giơ tay hiện trên thẻ + nhật ký; Hạ tay', async () => {
    const p = gv.page, h = hs1.page;
    const nk = () => p.textContent('#nhat-ky');
    await h.evaluate(() => api(apiLop('/trang-thai'), { method: 'POST', body: { tab: 'an' } }));
    await the(p, HS.hs1.ten).getByText(/Ở tab khác/).waitFor({ timeout: 10000 });
    chac(/canh/.test(await the(p, HS.hs1.ten).getAttribute('class')), 'thẻ không đổi màu cảnh báo');
    await p.waitForFunction((t) => document.querySelector('#nhat-ky').textContent.includes(t + ' chuyển sang tab'), HS.hs1.ten);
    await h.evaluate(() => api(apiLop('/trang-thai'), { method: 'POST', body: { tab: 'hien' } }));
    await p.waitForFunction((t) => document.querySelector('#nhat-ky').textContent.includes(t + ' quay lại lớp'), HS.hs1.ten, { timeout: 10000 });
    chac(!(await the(p, HS.hs1.ten).textContent()).includes('Ở tab khác'), 'quay lại mà thẻ vẫn "Ở tab khác"');
    log('tab ẩn/hiện → thẻ + nhật ký');
    await h.click('#nut-tay');
    await the(p, HS.hs1.ten).locator('.tay').waitFor({ timeout: 10000 });
    chac((await nk()).includes('✋ ' + HS.hs1.ten + ' giơ tay'), 'nhật ký không có giơ tay');
    await nutThe(p, HS.hs1.ten, 'Hạ tay').click();
    await the(p, HS.hs1.ten).locator('.tay').waitFor({ state: 'detached', timeout: 10000 });
    await h.waitForFunction(() => document.querySelector('#nut-tay').textContent.includes('Giơ tay'), null, { timeout: 10000 });
    log('giơ tay → ✋ trên thẻ + nhật ký; Hạ tay → hết, nút học sinh về "Giơ tay"');
  });

  // 9. Chat
  await kichBan(9, 'Chat: cả lớp / chỉ giáo viên / riêng / tắt; không trùng; XSS', async () => {
    try { await kiemChat(); } finally {
      await gv.page.selectOption('#che-do-chat', 'ca-lop').catch(() => {});
      await gv.page.selectOption('#gui-toi', '').catch(() => {});
    }
  });
  async function kiemChat() {
    const p = gv.page, a = hs1.page, b = hs2.page;
    const guiHs = async (page, chu) => { await page.fill('#o-nhap', chu); await page.click('#nut-gui'); await page.waitForFunction(() => document.querySelector('#o-nhap').value === ''); };
    const coTin = (page, chu, ms = 10000) => page.waitForFunction((c) => [...document.querySelectorAll('#ds-tin li p')].some((e) => e.textContent === c), chu, { timeout: ms });
    const demTin = (page, chu) => page.$$eval('#ds-tin li p', (ds, c) => ds.filter((e) => e.textContent === c).length, chu);
    const chonCheDo = async (v) => {
      await p.selectOption('#che-do-chat', v);
      await a.waitForFunction((x) => tt.cheDoChat === x, v, { timeout: 10000 });
      await b.waitForFunction((x) => tt.cheDoChat === x, v, { timeout: 10000 });
    };
    // Cả lớp
    await chonCheDo('ca-lop');
    chac((await b.getAttribute('#o-nhap', 'placeholder')) === 'Gửi cả lớp', 'placeholder ca-lop');
    const t1 = 'Chào cả lớp ' + Date.now();
    await guiHs(a, t1);
    await coTin(b, t1); await coTin(p, t1);
    log('ca-lop: tin hs1 tới hs2 + giáo viên');
    // XSS
    const xss = `<img src=x onerror="window.__xss=1"><script>window.__xss=2</script> ${Date.now()}`;
    await guiHs(a, xss);
    await coTin(b, xss); await coTin(p, xss);
    for (const pg of [a, b, p]) {
      chac(!(await pg.evaluate(() => window.__xss)), 'XSS chạy được');
      chac((await pg.$$('#ds-tin img, #ds-tin script')).length === 0, 'tin nhắn tạo thẻ HTML');
    }
    log('XSS hiện thành chữ');
    // Chỉ giáo viên
    await chonCheDo('chi-gv');
    chac((await b.getAttribute('#o-nhap', 'placeholder')) === 'Gửi cho giáo viên', 'placeholder chi-gv: ' + await b.getAttribute('#o-nhap', 'placeholder'));
    const t2 = 'Hỏi riêng thầy ' + Date.now();
    await guiHs(a, t2);
    await coTin(p, t2);
    await ngu(2500);
    chac((await demTin(b, t2)) === 0, 'chi-gv: hs2 vẫn thấy tin của hs1');
    chac(await p.locator('#ds-tin li.rieng', { hasText: t2 }).count() === 1, 'tin chi-gv không đánh dấu riêng ở giáo viên');
    log('chi-gv: chỉ giáo viên thấy, hs2 không; placeholder "Gửi cho giáo viên"');
    // Giáo viên trả lời riêng hs1
    await p.selectOption('#gui-toi', HS.hs1.danhTinh);
    const t3 = 'Thầy trả lời riêng ' + Date.now();
    await p.fill('#o-nhap', t3); await p.click('#nut-gui');
    await coTin(a, t3);
    await ngu(2500);
    chac((await demTin(b, t3)) === 0, 'tin riêng giáo viên → hs1 lộ cho hs2');
    chac(await a.locator('#ds-tin li.rieng', { hasText: t3 }).count() === 1, 'tin riêng không có nhãn ở hs1');
    await p.selectOption('#gui-toi', '');
    log('giáo viên nhắn riêng hs1: chỉ hs1 thấy');
    // Tắt
    await chonCheDo('tat');
    chac(await b.isDisabled('#o-nhap') && await a.isDisabled('#nut-gui'), 'tắt chat mà ô nhập vẫn dùng được');
    chac((await b.getAttribute('#o-nhap', 'placeholder')) === 'Giáo viên đã tắt chat', 'placeholder tat');
    const r = await hs1.ctx.request.post(`/api/lop/${LOP}/chat`, { data: { noiDung: 'lén gửi' }, headers: CHONG_CSRF });
    chac(r.status() === 403, 'tắt chat mà máy chủ nhận tin: ' + r.status());
    const rCsrf = await hs1.ctx.request.post(`/api/lop/${LOP}/trang-thai`, { data: { tab: 'hien' } });
    chac(rCsrf.status() === 403, 'POST /api thiếu X-Requested-With mà máy chủ vẫn nhận: ' + rCsrf.status());
    log('tắt: ô nhập khoá, máy chủ trả 403');
    // Không trùng
    for (const [ten, pg] of [['hs1', a], ['hs2', b], ['gv', p]])
      for (const t of [t1, xss]) chac((await demTin(pg, t)) === 1, `${ten}: tin "${t.slice(0, 20)}" hiện ${await demTin(pg, t)} lần`);
    chac((await demTin(p, t2)) === 1 && (await demTin(a, t3)) === 1, 'tin riêng bị trùng');
    await chonCheDo('ca-lop');
    log('không có tin trùng');
    for (const k of ['hs1', 'hs2', 'hs3']) await theDuCamMan(k);
  }

  // 10. Chia nhóm
  await kichBan(10, 'Chia nhóm: chuyển phòng giữ track, xem cam bạn cùng nhóm, giáo viên đổi tab + kiểm tra ở phòng nhóm, kết thúc', async () => {
    const p = gv.page;
    const hsAll = { hs1, hs2, hs3 };
    const gdmTruoc = {};
    for (const [k, t] of Object.entries(hsAll)) gdmTruoc[k] = await t.page.evaluate(() => window.__dem.gdm);
    await p.click('#nut-nhom');
    await p.waitForSelector('#hop-nhom:not([hidden]) #so-nhom');
    await p.selectOption(`select[aria-label="Nhóm của ${HS.hs1.ten}"]`, '1');
    await p.selectOption(`select[aria-label="Nhóm của ${HS.hs2.ten}"]`, '1');
    await p.selectOption(`select[aria-label="Nhóm của ${HS.hs3.ten}"]`, '2');
    await p.fill('#phut-nhom', '1');
    await p.locator('#hop-nhom button', { hasText: 'Bắt đầu chia nhóm' }).click();
    const nhom = { hs1: 1, hs2: 1, hs3: 2 };
    for (const [k, t] of Object.entries(hsAll)) {
      await t.page.waitForFunction((so) => phien?.nhomSo === so && room?.state === 'connected' && room.name.endsWith('-n' + so)
        && room.localParticipant.getTrackPublication('screen_share')?.track && room.localParticipant.getTrackPublication('camera')?.track,
        nhom[k], { timeout: 20000 });
      const x = await t.page.evaluate(() => ({
        gdm: window.__dem.gdm, man: manTrack.mediaStreamTrack.id,
        pub: room.localParticipant.getTrackPublication('screen_share').track.mediaStreamTrack.id,
        song: manTrack.mediaStreamTrack.readyState, nhan: document.querySelector('#tt-nhom').textContent,
      }));
      chac(x.gdm === gdmTruoc[k], `${k}: chuyển phòng lại gọi getDisplayMedia (${gdmTruoc[k]} → ${x.gdm})`);
      chac(x.man === idManHs[k] && x.pub === idManHs[k] && x.song === 'live', `${k}: track màn hình đổi / chết ${JSON.stringify(x)}`);
      chac(/Nhóm \d · còn \d\d:\d\d/.test(x.nhan), `${k}: thanh trên không có nhóm + đếm ngược: "${x.nhan}"`);
      log(`${k} → ${x.nhan}; cùng track màn hình, không hỏi lại quyền`);
    }
    // Cùng nhóm thấy cam nhau (không lật)
    const camBan = (page, ten) => page.waitForFunction((t) => {
      const o = [...document.querySelectorAll('#khung-chinh.luoi-nhom .o-xem')].find((x) => x.textContent.includes(t));
      return o?.querySelector('video')?.videoWidth > 0;
    }, ten, { timeout: 20000 });
    for (const [k, ban] of [['hs1', 'hs2'], ['hs2', 'hs1']]) {
      try { await camBan(hsAll[k].page, HS[ban].ten); }
      catch (e) { await theDuCamMan(ban, 1000); throw new Error(`${k} không thấy cam ${ban}: ${e.message.split('\n')[0]}`); }
    }
    const tf = await hs1.page.evaluate((t) => getComputedStyle([...document.querySelectorAll('#khung-chinh .o-xem')].find((x) => x.textContent.includes(t)).querySelector('video')).transform, HS.hs2.ten);
    chac(tf === 'none', 'cam bạn cùng nhóm bị lật');
    await hs3.page.waitForFunction(() => document.querySelector('#khung-chinh').textContent.includes('Chưa có bạn nào khác'), null, { timeout: 10000 });
    log('nhóm 1: hs1 ↔ hs2 thấy cam nhau; nhóm 2: hs3 một mình');
    for (const k of ['hs1', 'hs2', 'hs3']) await theDuCamMan(k);
    // Vẫn không xem được màn hình của bạn cùng nhóm
    choPhep.push(/permission|not allowed|subscri/i);
    const man = await hs2.page.evaluate(async (d) => {
      const pub = room.remoteParticipants.get(d)?.getTrackPublication('screen_share');
      if (!pub) return 'không có';
      pub.setSubscribed(true); await new Promise((r) => setTimeout(r, 3000));
      const kq = { quyen: pub.permissionStatus, coTrack: !!pub.track }; pub.setSubscribed(false); return kq;
    }, HS.hs1.danhTinh);
    choPhep.pop();
    chac(man.quyen === 'not_allowed' && !man.coTrack, 'phòng nhóm: hs2 xem được màn hình hs1 ' + JSON.stringify(man));
    // Giáo viên: tab phòng, đổi sang Nhóm 1
    await p.waitForFunction(() => phongs.get('1')?.daNoi && phongs.get('2')?.daNoi, null, { timeout: 20000 });
    await p.locator('#tab-phong button:not([disabled])', { hasText: /^Nhóm 1/ }).click();
    await p.waitForFunction(() => phongDung === '1' && !!phongs.get('1').room.localParticipant.getTrackPublication('camera')
      && !phongs.get('chinh').room.localParticipant.getTrackPublication('camera'), null, { timeout: 15000 });
    await hs1.page.waitForFunction(() => document.querySelector('#khung-chinh .o-xem.gv video')?.videoWidth > 0, null, { timeout: 20000 });
    log('giáo viên đứng ở Nhóm 1 → cam phát ở phòng nhóm 1, hs1 thấy giáo viên');
    // Kiểm tra hs3 ở nhóm 2
    const anhCu = await p.evaluate((d) => hv.get(d).anh['man-hinh']?.ten, HS.hs3.danhTinh);
    await nutThe(p, HS.hs3.ten, '📸 Chụp').click();
    await p.waitForFunction(([d, cu]) => { const a = hv.get(d).anh; return a['man-hinh']?.ten && a['man-hinh'].ten !== cu && a.cam; }, [HS.hs3.danhTinh, anhCu], { timeout: 20000 });
    await nutThe(p, HS.hs3.ten, '🖥 Xem').click();
    await doiVideoThe(p, HS.hs3.danhTinh, 'screen_share');
    const kt3 = await kichThuocVideoThe(p, HS.hs3.danhTinh);
    log('chụp + xem trực tiếp màn hình hs3 (nhóm 2) trong thẻ được:', `${kt3.rong}x${kt3.cao}`);
    await the(p, HS.hs3.ten).locator('.xem-the .dong-xem-the').click();
    // Kết thúc nhóm
    await p.click('#nut-nhom');
    await p.locator('#hop-nhom button', { hasText: 'Kết thúc chia nhóm' }).click();
    for (const [k, t] of Object.entries(hsAll)) {
      await t.page.waitForFunction(() => phien?.nhomSo == null && room?.state === 'connected' && !/-n\d+$/.test(room.name)
        && room.localParticipant.getTrackPublication('screen_share')?.track, null, { timeout: 20000 });
      const x = await t.page.evaluate(() => ({ gdm: window.__dem.gdm, man: manTrack.mediaStreamTrack.id }));
      chac(x.gdm === gdmTruoc[k] && x.man === idManHs[k], `${k}: về lớp chính phải xin lại màn hình`);
    }
    await p.waitForFunction(() => phongDung === 'chinh' && !phongs.has('1') && !phongs.has('2')
      && !!phongs.get('chinh').room.localParticipant.getTrackPublication('camera'), null, { timeout: 20000 });
    await p.waitForFunction(() => document.querySelector('#dem').textContent.startsWith('3/3'), null, { timeout: 10000 });
    for (const k of ['hs1', 'hs2', 'hs3']) await theDuCamMan(k);
    log('kết thúc chia nhóm → cả 3 về lớp chính (không hỏi lại quyền), giáo viên về lớp chính');
  });

  // 10b. Hết giờ chia nhóm thì máy chủ tự gom về
  await kichBan('10b', 'Chia nhóm 1 phút: hết giờ tự gom về lớp chính', async () => {
    const p = gv.page;
    await p.evaluate(([a, b]) => api(apiLop('/nhom'), { method: 'POST', body: { ds: [{ ten: 'Nhóm A', hocVien: [a] }, { ten: 'Nhóm B', hocVien: [b] }], phut: 1 } }),
      [HS.hs1.danhTinh, HS.hs2.danhTinh]);
    await hs1.page.waitForFunction(() => phien?.nhomSo === 1 && room?.state === 'connected', null, { timeout: 20000 });
    await hs2.page.waitForFunction(() => phien?.nhomSo === 2 && room?.state === 'connected', null, { timeout: 20000 });
    chac(/^Nhóm A · còn 0[01]:\d\d$/.test(await hs1.page.textContent('#tt-nhom')), 'tên nhóm / đếm ngược: ' + await hs1.page.textContent('#tt-nhom'));
    chac(await hs3.page.evaluate(() => phien?.nhomSo == null && !/-n\d+$/.test(room.name)), 'hs3 không có trong ds mà bị chuyển phòng');
    log('đã chia 2 nhóm 1 phút (hs3 ở lại lớp chính), đợi hết giờ…');
    await ngu(35000);   // ở phòng nhóm lâu (quá thời gian dynacast tạm dừng) mà giáo viên vẫn thấy đủ cam / màn hình
    for (const k of ['hs1', 'hs2', 'hs3']) await theDuCamMan(k, 3000);
    log('sau 35 giây trong nhóm, thẻ giáo viên vẫn đủ Cam + Màn hình');
    for (const t of [hs1, hs2])
      await t.page.waitForFunction(() => phien?.nhomSo == null && room?.state === 'connected' && !/-n\d+$/.test(room.name), null, { timeout: 80000 });
    await p.waitForFunction(() => !tt.nhom && phongDung === 'chinh' && document.querySelector('#tab-phong').hidden, null, { timeout: 15000 });
    for (const k of ['hs1', 'hs2', 'hs3']) await theDuCamMan(k);
    log('hết giờ → hs1, hs2 tự về lớp chính; giáo viên hết tab nhóm');
  });

  // 11. Ghi hình
  await kichBan(11, 'Ghi hình: banner, dừng, file MP4 tải được, xoá file thử', async () => {
    const p = gv.page;
    const thuMucLop = path.join(thuMucGhiHinh, LOP.replaceAll('-', ''));
    const coSan = fs.existsSync(thuMucLop) ? new Set(fs.readdirSync(thuMucLop)) : null;
    const thuMucThuongHieuCoSan = fs.existsSync(thuMucGhiHinh);
    await p.click('#nut-ghi');
    for (const t of [hs1, hs2, hs3]) await t.page.waitForSelector('#tt-ghi:not([hidden])', { timeout: 20000 });
    await p.waitForSelector('#tt-ghi:not([hidden])');
    log('học sinh thấy "Đang ghi hình"');
    await ngu(15000);
    await p.click('#nut-ghi');
    for (const t of [hs1, hs2, hs3]) await t.page.waitForSelector('#tt-ghi', { state: 'hidden', timeout: 20000 });
    let file = null, coCu = -1;
    const het = Date.now() + 90000;
    while (Date.now() < het) {
      const kq = await (await gv.ctx.request.get(`/api/lop/${LOP}/ghi-hinh`)).json();
      const moi = (kq.files || []).filter((f) => !coSan?.has(f.ten));
      if (!kq.dangGhi && moi.length) {
        file = moi[0];
        if (file.coByte > 100 * 1024 && file.coByte === coCu) break;
        coCu = file.coByte;
      }
      await ngu(2000);
    }
    chac(file, 'không thấy file ghi hình mới');
    chac(file.coByte > 100 * 1024, 'file ghi hình quá nhỏ: ' + file.coByte);
    const r = await gv.ctx.request.get(`/api/lop/${LOP}/ghi-hinh/${encodeURIComponent(file.ten)}`);
    const than = await r.body();
    chac(r.status() === 200 && r.headers()['content-type'] === 'video/mp4', `tải file: ${r.status()} ${r.headers()['content-type']}`);
    chac(than.length > 100 * 1024 && than.subarray(4, 8).toString() === 'ftyp', `file không phải MP4 hợp lệ (${than.length} byte)`);
    const range = await gv.ctx.request.get(`/api/lop/${LOP}/ghi-hinh/${encodeURIComponent(file.ten)}`, { headers: { Range: 'bytes=0-99' } });
    chac(range.status() === 206, 'không hỗ trợ Range: ' + range.status());
    const rHs = await hs1.ctx.request.get(`/api/lop/${LOP}/ghi-hinh/${encodeURIComponent(file.ten)}`);
    chac(rHs.status() === 403, 'học sinh tải được bản ghi: ' + rHs.status());
    await moThem(p);
    await p.click('#nut-ban-ghi');
    await p.locator('#noi-ban-ghi li', { hasText: file.ten }).waitFor({ timeout: 10000 });
    await p.locator('#hop-ban-ghi .dong-hop').click();
    log(`file ${file.ten}: ${(than.length / 1024).toFixed(0)} KB video/mp4, Range 206, học sinh 403, có trong danh sách`);
    // (bản 7) Bản ghi có trong Thư mục lớp (đúng một buổi), trang thu-muc.html có trình phát + link tải; học sinh 403.
    const tm = await (await gv.ctx.request.get(`/api/lop/${LOP}/thu-muc`)).json();
    const buoiVideo = (tm.buoi || []).filter((b) => (b.video || []).some((v) => v.ten === file.ten));
    chac(buoiVideo.length === 1, `bản ghi ${file.ten} ở ${buoiVideo.length} buổi của Thư mục lớp: ` + JSON.stringify(tm).slice(0, 300));
    const vTm = buoiVideo[0].video.find((v) => v.ten === file.ten);
    chac(vTm.coByte > 100 * 1024 && /\/ghi-hinh\//.test(vTm.url), 'video trong thư mục lớp: ' + JSON.stringify(vTm));
    chac((await hs1.ctx.request.get(`/api/lop/${LOP}/thu-muc`)).status() === 403, 'học sinh xem được thư mục lớp');
    const tp = await gv.ctx.newPage();
    try {
      await tp.goto(`/thu-muc.html?lop=${encodeURIComponent(LOP)}`);
      const o = tp.locator(`.o-video[data-ten="${file.ten}"]`);
      await o.waitFor({ timeout: 10000 });
      chac((await o.locator('xpath=ancestor::section[contains(@class,"buoi-tm")]/header/h2').textContent()) === buoiVideo[0].nhan, 'nhãn buổi của video trên trang khác API');
      chac(await o.locator('video').count() === 1 && await o.locator('a[download]').count() === 1, 'ô video thiếu trình phát / link tải');
      await tp.waitForFunction((t) => { const v = document.querySelector(`.o-video[data-ten="${t}"] video`); return v && v.readyState >= 1 && v.duration > 0; }, file.ten, { timeout: 15000 });
      await chup7m(tp, 'thu-muc-video');
      log(`Thư mục lớp: bản ghi ở buổi "${buoiVideo[0].nhan}", trang thu-muc.html phát được (metadata tải xong)`);
    } finally { await tp.close(); }
    // Xoá file thử. Egress ghi file kê khai EG_*.json sau cùng: đợi có nó (tối đa 30 giây) rồi mới xoá, xoá thêm lần nữa cho chắc.
    const moi = () => (fs.existsSync(thuMucLop) ? fs.readdirSync(thuMucLop) : []).filter((ten) => !coSan?.has(ten));
    for (const het = Date.now() + 30000; Date.now() < het && !moi().some((ten) => ten.endsWith('.json'));) await ngu(1000);
    for (let lan = 0; lan < 2; lan++) {
      for (const ten of moi()) fs.rmSync(path.join(thuMucLop, ten), { force: true });
      await ngu(3000);
    }
    if (!coSan && fs.existsSync(thuMucLop) && fs.readdirSync(thuMucLop).length === 0) fs.rmdirSync(thuMucLop);
    if (!thuMucThuongHieuCoSan && fs.existsSync(thuMucGhiHinh) && fs.readdirSync(thuMucGhiHinh).length === 0) fs.rmdirSync(thuMucGhiHinh);
    chac(moi().length === 0, 'còn file ghi hình thử: ' + moi().join(', '));
    log('đã xoá file ghi hình thử');
  });

  // 12. Mời ra / cho vào lại
  await kichBan(12, 'Mời ra → không vào lại được; Cho vào lại → vào được', async () => {
    const p = gv.page, h = hs3.page;
    // (v4) Phòng chờ của học sinh bị mời ra cũng hỏi /ai/cau-hinh → 403 (mục 28.1).
    choPhep.push(/\/(vao|ai\/cau-hinh)\b.*\b403\b|\b403\b.*\/(vao|ai\/cau-hinh)\b/);
    // Đang xem cam hs3 trong thẻ lúc hs3 rời lớp → bỏ xem; vào lại không tự phát video trong thẻ.
    await nutThe(p, HS.hs3.ten, '📷 Cam').click();
    await doiVideoThe(p, HS.hs3.danhTinh, 'camera');
    await nutThe(p, HS.hs3.ten, 'Mời ra').click();
    await h.waitForSelector('#ket-thuc:not([hidden])', { timeout: 15000 });
    const chu = await h.textContent('#ket-thuc-chu');
    chac(/mời bạn ra/.test(chu), 'học sinh bị mời ra thấy: ' + chu);
    log('hs3 thấy:', chu);
    await the(p, HS.hs3.ten).getByText('Đã mời ra').waitFor({ timeout: 10000 });
    await h.reload();
    await h.waitForSelector('#nut-cam:not([disabled])');
    await h.click('#nut-cam'); await h.waitForSelector('#nut-cam.xong');
    await h.click('#nut-man'); await h.waitForSelector('#nut-man.xong');
    await h.click('#nut-vao');
    await h.waitForFunction(() => /mời bạn ra/.test(document.querySelector('#loi-cho').textContent), null, { timeout: 10000 });
    chac(await h.isHidden('#lop'), 'bị mời ra mà vẫn vào được');
    log('vào lại → bị chặn:', await h.textContent('#loi-cho'));
    await p.waitForFunction((d) => !xemThe.has(d), HS.hs3.danhTinh, { timeout: 10000 });
    await nutThe(p, HS.hs3.ten, 'Cho vào lại').click();
    await the(p, HS.hs3.ten).getByText('Chưa vào lớp').waitFor({ timeout: 10000 });
    await h.waitForSelector('#nut-vao:not([disabled])');
    await h.click('#nut-vao');
    await h.waitForSelector('#lop:not([hidden])', { timeout: 20000 });
    await the(p, HS.hs3.ten).locator('.huy-hieu .ok', { hasText: 'Màn hình' }).waitFor({ timeout: 15000 });
    await theDuCamMan('hs3');
    await ngu(3000);
    chac(!(await p.evaluate((d) => !!hv.get(d).the.querySelector('.xem-the') || xemThe.has(d), HS.hs3.danhTinh)),
      'hs3 rời lớp rồi vào lại mà thẻ tự phát lại cam (xem trực tiếp chưa được bỏ)');
    chac((await nutThe(p, HS.hs3.ten, '📷 Cam').getAttribute('aria-pressed')) === 'false', 'nút 📷 Cam của hs3 vẫn ở trạng thái đang xem');
    choPhep.pop();
    log('Cho vào lại → hs3 vào lại được; không tự xem lại cam trong thẻ');
  });

  // 13. Kết thúc lớp
  await kichBan(13, 'Kết thúc lớp: mọi học sinh bị ngắt, thấy thông báo kết thúc', async () => {
    await gv.page.click('#dong-lop');
    for (const t of [hs1, hs2, hs3]) {
      await t.page.waitForSelector('#ket-thuc:not([hidden])', { timeout: 15000 });
      const chu = await t.page.textContent('#ket-thuc-chu');
      chac(chu === 'Lớp học đã kết thúc', `${t.ten}: "${chu}"`);
      chac(await t.page.evaluate(() => room === null && camTrack.mediaStreamTrack.readyState === 'ended'), `${t.ten}: chưa ngắt / chưa tắt cam`);
    }
    await gv.page.waitForSelector('#ket-thuc:not([hidden])', { timeout: 10000 });
    log('3 học sinh + giáo viên: "Lớp học đã kết thúc", cam đã tắt');
  });

  // 15. Lỗi trang
  await kichBan(15, 'Không có lỗi trang / lỗi console (trừ 401 đầu tiên của /api/toi)', async () => {
    chac(loiTrang.length === 0, `${loiTrang.length} lỗi: ` + loiTrang.map((l) => `[${l.trang}] ${l.noiDung}`).join(' || ').slice(0, 1500));
  });

  await chayKichBanV3();

  // ======================================================================
  // Bản 3 (docs/thiet-ke.md mục 20.3): lịch học, điểm danh, tự ghi hình, tự kết thúc, bảng trắng, sân khấu, trình chiếu, dạy thay.
  // Mỗi kịch bản tự đặt buổi ở QLĐT giả (/_thu/buoi) rồi kết thúc lớp. Chạy được riêng (CHI=16,25…): tự đăng nhập.
  // ======================================================================
  async function chayKichBanV3() {
    const KHOA_QLDT = { 'X-Tich-Hop-Key': 'khoa-gia', 'Content-Type': 'application/json' };
    const GV2 = '10000000-0000-0000-0000-000000000004';
    const hvId = (k) => HS[k].danhTinh.slice(3).replace(/^(.{8})(.{4})(.{4})(.{4})(.{12})$/, '$1-$2-$3-$4-$5');
    const thuMucLop = path.join(thuMucGhiHinh, LOP.replaceAll('-', ''));
    const fileGhi = () => (fs.existsSync(thuMucLop) ? fs.readdirSync(thuMucLop) : []);
    const ghiCoSan = new Set(fileGhi());
    const dauV3 = loiTrang.length;

    async function qldtThu(method, duong, body) {
      const r = await fetch(qldt + '/_thu' + duong, { method, headers: KHOA_QLDT, body: body ? JSON.stringify(body) : undefined });
      const j = await r.json();
      if (!r.ok) throw new Error(`QLĐT giả ${method} ${duong}: ${r.status} ${j.message}`);
      return j.data;
    }
    const datBuoi = async (ds) => (await qldtThu('POST', '/buoi', { lop_id: LOP, buoi: ds })).buoi;
    const ddQldt = (buoiId) => qldtThu('GET', '/diem-danh?buoi_id=' + buoiId);
    const dongQldt = async (buoiId, k) => (await ddQldt(buoiId)).diem_danh.find((d) => d.hoc_vien_id === hvId(k)) || null;
    async function doiQldt(buoiId, dk, moTa, ms = 15000) {
      let kq;
      for (const het = Date.now() + ms; Date.now() < het; await ngu(300)) { kq = await ddQldt(buoiId); if (dk(kq)) return kq; }
      throw new Error(`QLĐT giả: hết ${ms / 1000} giây mà chưa ${moTa}: ${JSON.stringify(kq?.diem_danh)}`);
    }

    // Nhãn buổi tự tính từ ngay_gio / ket_thuc (giờ +07): "Thứ hai 23/11 · 19:30–21:00".
    const THU = ['Chủ nhật', 'Thứ hai', 'Thứ ba', 'Thứ tư', 'Thứ năm', 'Thứ sáu', 'Thứ bảy'];
    const hai = (n) => String(n).padStart(2, '0');
    const vn = (iso) => new Date(Date.parse(iso) + 7 * 3600e3);
    const hhmm = (d) => `${hai(d.getUTCHours())}:${hai(d.getUTCMinutes())}`;
    const nhanBuoi = (b) => { const s = vn(b.ngay_gio), e = vn(b.ket_thuc); return `${THU[s.getUTCDay()]} ${hai(s.getUTCDate())}/${hai(s.getUTCMonth() + 1)} · ${hhmm(s)}–${hhmm(e)}`; };
    const ngayVn = (ms) => new Date(ms + 7 * 3600e3).toISOString().slice(0, 10);

    // Trang đã đăng nhập (chạy riêng kịch bản bản 3 thì tự mở + đăng nhập).
    async function trang(k) {
      const cu = { gv, hs1, hs2, hs3 }[k];
      if (cu && !cu.page.isClosed()) return cu;
      const t = await moTrang(k === 'gv' ? 'gv1' : k);
      await t.page.goto('/dang-nhap.html');
      await dangNhap(t.page, k === 'gv' ? 'gv1' : k);
      await t.page.waitForURL((u) => u.pathname === '/');
      if (k === 'gv') gv = t; else if (k === 'hs1') hs1 = t; else if (k === 'hs2') hs2 = t; else hs3 = t;
      return t;
    }
    async function chuanBi(...ds) { for (const k of ds) await trang(k); }
    async function moTrangDangNhap(ten) {
      const t = await moTrang(ten);
      await t.page.goto('/dang-nhap.html');
      await dangNhap(t.page, ten);
      await t.page.waitForURL((u) => u.pathname === '/');
      return t;
    }
    async function dongTrang(t) { trangs.splice(trangs.indexOf(t), 1); await t.ctx.close().catch(() => {}); }

    async function gvVao(t = gv) {
      await t.page.goto(urlLop);
      await t.page.waitForSelector('#lop:not([hidden])', { timeout: 30000 });
      await t.page.waitForFunction(() => phongs.get('chinh')?.daNoi && phongDung === 'chinh', null, { timeout: 20000 });
    }
    async function hsVao(t) {
      await t.page.goto(urlLop);
      await t.page.waitForURL((u) => u.pathname === '/hoc-vien.html');
      await vaoLopHocSinh(t.page);
    }
    // Người dạy đã "tự dừng ghi" trong buổi → không tự ghi hình (để các kịch bản không phải về ghi hình khỏi tạo file).
    async function khongTuGhi() {
      await gv.ctx.request.get(`/api/lop/${LOP}/diem-danh`);   // đặt buổi hiện tại cho lớp
      const r = await gv.ctx.request.delete(`/api/lop/${LOP}/ghi-hinh`, { headers: CHONG_CSRF });
      chac(r.ok(), 'DELETE /ghi-hinh: ' + r.status());
    }
    async function moBenDiemDanh() {
      await gv.page.click('.tab-ben button[data-ben="diem-danh"]');
      await gv.page.waitForSelector('#ben-diem-danh:not([hidden])');
    }
    const dongDd = (k) => gv.page.locator(`#dd-ds li[data-danh-tinh="${HS[k].danhTinh}"]`);
    // Bấm "Kết thúc lớp" ở trang người dạy; đợi mọi trang trong lớp thấy kết thúc. Trả diemDanh của /ket-thuc.
    async function ketThucLopV3(hsTrong = [], tg = gv) {
      // Lớp vừa kết thúc mà trang học sinh còn đang gọi API (đang nối lại sau chia nhóm…) thì nhận 410 —
      // đó là thiết kế (hoc-vien.js: 410 → "Lớp học đã kết thúc"), trình duyệt vẫn ghi lỗi tải tài nguyên: cho phép lúc này.
      const re410 = /\b410\b.*\/api\/lop\/|\/api\/lop\/.*\b410\b/;
      choPhep.push(re410);
      try {
        const doiKq = tg.page.waitForResponse((r) => r.url().endsWith('/ket-thuc') && r.request().method() === 'POST', { timeout: 30000 });
        await tg.page.click('#dong-lop');
        const kq = await (await doiKq).json();
        await tg.page.waitForSelector('#ket-thuc:not([hidden])', { timeout: 15000 });
        for (const t of hsTrong) await t.page.waitForSelector('#ket-thuc:not([hidden])', { timeout: 15000 });
        await ngu(1500);
        return kq.diemDanh;
      } finally { choPhep.splice(choPhep.indexOf(re410), 1); }
    }
    // Xoá file ghi hình mới (đợi egress ghi xong file kê khai .json).
    async function xoaFileGhiMoi(coSan, ms = 30000) {
      const moi = () => fileGhi().filter((ten) => !coSan.has(ten));
      for (const het = Date.now() + ms; Date.now() < het;) {
        const ds = moi();
        if (ds.filter((t) => t.endsWith('.json')).length >= ds.filter((t) => t.endsWith('.mp4')).length) break;
        await ngu(1000);
      }
      for (let lan = 0; lan < 2; lan++) { for (const ten of moi()) fs.rmSync(path.join(thuMucLop, ten), { force: true }); await ngu(2000); }
      return moi();
    }
    // File ghi hình mới đã ghi xong (kích thước không đổi), qua GET /ghi-hinh.
    async function doiFileGhi(coSan, dk = () => true, ms = 90000) {
      let file = null, coCu = -1;
      for (const het = Date.now() + ms; Date.now() < het; await ngu(2000)) {
        const kq = await (await gv.ctx.request.get(`/api/lop/${LOP}/ghi-hinh`)).json();
        const moi = (kq.files || []).filter((f) => !coSan.has(f.ten) && dk(f));
        if (!kq.dangGhi && moi.length) {
          file = moi[0];
          if (file.coByte > 100 * 1024 && file.coByte === coCu) return file;
          coCu = file.coByte;
        }
      }
      return file;
    }
    // Điểm ảnh của bảng trắng tại toạ độ chuẩn hoá (x, y) → [r, g, b, a] (null khi chưa có canvas).
    const diemAnh = (page, sel, x, y) => page.evaluate(([sel, x, y]) => {
      const c = document.querySelector(sel);
      if (!c || !c.width) return null;
      return [...c.getContext('2d').getImageData(Math.floor(x * c.width), Math.floor(y * c.height), 1, 1).data];
    }, [sel, x, y]);
    const BANG_HS = '#khung-chinh canvas.bang-canvas', BANG_GV = '#noi-san-khau canvas.bang-canvas';
    const laMau = (p, mau) => !!p && p[3] > 150 && ({
      do: p[0] > 180 && p[1] < 110 && p[2] < 110,
      xanh: p[2] > 160 && p[0] < 110,
    })[mau];
    async function doiMau(page, sel, x, y, mau, ms = 10000) {
      try {
        await page.waitForFunction(([sel, x, y, mau]) => {
          const c = document.querySelector(sel);
          if (!c || !c.width) return false;
          const p = c.getContext('2d').getImageData(Math.floor(x * c.width), Math.floor(y * c.height), 1, 1).data;
          if (mau === 'trong') return p[3] < 30;
          if (p[3] <= 150) return false;
          return mau === 'do' ? p[0] > 180 && p[1] < 110 && p[2] < 110 : p[2] > 160 && p[0] < 110;
        }, [sel, x, y, mau], { timeout: ms, polling: 200 });
      } catch {
        throw new Error(`${sel} tại (${x}, ${y}) không ${mau === 'trong' ? 'trống' : 'có màu ' + mau}: ${JSON.stringify(await diemAnh(page, sel, x, y))}`);
      }
    }
    // Kéo chuột trên canvas từ (x0, y0) tới (x1, y1) (toạ độ chuẩn hoá).
    async function ve(page, sel, x0, y0, x1, y1, buoc = 12) {
      const h = await page.locator(sel).boundingBox();
      chac(h && h.width > 50, `${sel} chưa có kích thước`);
      await page.mouse.move(h.x + x0 * h.width, h.y + y0 * h.height);
      await page.mouse.down();
      for (let i = 1; i <= buoc; i++) await page.mouse.move(h.x + (x0 + ((x1 - x0) * i) / buoc) * h.width, h.y + (y0 + ((y1 - y0) * i) / buoc) * h.height);
      await page.mouse.up();
    }
    const postBang = (page, body) => page.evaluate((b) => api(apiLop('/bang/net'), { method: 'POST', body: b }).then(() => 200, (e) => e.status), body);
    // Video ở sân khấu đang phát đúng track (id MediaStreamTrack) không.
    const videoSanKhau = (page, sel) => page.evaluate((sel) => {
      const v = document.querySelector(sel + ' video');
      return v ? { rong: v.videoWidth, id: v.srcObject?.getVideoTracks?.()[0]?.id || null, w: v.getBoundingClientRect().width } : null;
    }, sel);

    // Video (phần tử khớp sel) đang chạy thật: không tạm dừng và số khung hình / currentTime tăng trong `ms` (không đứng hình).
    async function videoDangChay(page, sel, ms = 3000) {
      const dau = await page.$eval(sel, (v) => ({ khung: v.getVideoPlaybackQuality?.().totalVideoFrames ?? 0, gio: v.currentTime, dung: v.paused }));
      await ngu(ms);
      const sau = await page.$eval(sel, (v) => ({ khung: v.getVideoPlaybackQuality?.().totalVideoFrames ?? 0, gio: v.currentTime, dung: v.paused, rong: v.videoWidth }));
      return { ok: !sau.dung && sau.khung > dau.khung + 3 && sau.gio > dau.gio + 0.5, dau, sau };
    }
    async function chacVideoChay(page, sel, ten, ms = 10000) {
      let kq;
      for (const het = Date.now() + ms; Date.now() < het;) { kq = await videoDangChay(page, sel, 2000); if (kq.ok) return kq; }
      throw new Error(`${ten}: video ${sel} đứng hình ${JSON.stringify(kq)}`);
    }

    // ---------- 16. Khoá lớp ----------
    await kichBan(16, 'Khoá lớp trước giờ mở (423, đếm ngược, tự mở); quản trị vào được ngoài giờ', async () => {
      choPhep.push(/\b423\b/);
      let ad = null;
      try {
        await chuanBi('gv', 'hs1');
        const [b] = await datBuoi([{ bat_dau_sau_giay: 15 * 60 + 25, thoi_luong: 60 }]);
        const moLuc = Date.parse(b.ngay_gio) - 15 * 60e3;
        const r = await hs1.ctx.request.post(`/api/lop/${LOP}/vao`, { headers: CHONG_CSRF });
        const j = await r.json();
        chac(r.status() === 423 && j.lich?.moCua === 'chua-mo', `hs1 /vao: mong 423 chua-mo, nhận ${r.status()} ${JSON.stringify(j).slice(0, 200)}`);
        const loi = `Lớp mở lúc ${hhmm(vn(new Date(moLuc).toISOString()))} ${hai(vn(new Date(moLuc).toISOString()).getUTCDate())}/${hai(vn(new Date(moLuc).toISOString()).getUTCMonth() + 1)} (15 phút trước giờ học).`;
        chac(j.title === loi && j.lich.loi === loi, `lời khoá "${j.title}", mong "${loi}"`);
        const rGv = await gv.ctx.request.post(`/api/lop/${LOP}/vao`, { headers: CHONG_CSRF });
        chac(rGv.status() === 423, 'gv1 /vao trước giờ mở: ' + rGv.status());
        log(`/vao → 423 cho hs1 và gv1: "${j.title}"`);
        // Phòng chờ học sinh
        const p = hs1.page;
        await p.goto(urlLop);
        await p.waitForSelector('#khoa-chu:not([hidden])');
        chac((await p.textContent('#khoa-chu')) === loi, '#khoa-chu: ' + await p.textContent('#khoa-chu'));
        chac((await p.textContent('#buoi-nhan')) === 'Buổi học: ' + nhanBuoi(b), '#buoi-nhan: ' + await p.textContent('#buoi-nhan'));
        await p.waitForFunction(() => /^Lớp mở sau 00:\d\d$/.test(document.querySelector('#dem-mo').textContent));
        const dem1 = await p.textContent('#dem-mo');
        await p.click('#nut-cam'); await p.waitForSelector('#nut-cam.xong');
        await p.click('#nut-man'); await p.waitForSelector('#nut-man.xong', { timeout: 10000 });
        chac(await p.isDisabled('#nut-vao') && (await p.textContent('#nut-vao')) === 'Lớp chưa mở', 'đã bật cam + màn hình mà nút Vào lớp không khoá "Lớp chưa mở"');
        await ngu(1200);
        chac((await p.textContent('#dem-mo')) !== dem1, '#dem-mo không đếm ngược');
        log(`phòng chờ: "${dem1}", nút "Lớp chưa mở" khoá cả khi đã bật cam + màn hình`);
        // Giáo viên: trang khoá, đếm ngược
        await gv.page.goto(urlLop);
        await gv.page.waitForSelector('#dang-tai #khoa-lop:not([hidden]) #dem-mo:not([hidden])', { timeout: 15000 });
        chac((await gv.page.textContent('#tieu-de-tai')) === 'Lớp chưa mở', 'trang giáo viên: ' + await gv.page.textContent('#tieu-de-tai'));
        // Quản trị vào được trước giờ
        ad = await moTrangDangNhap('admin1');
        await gvVao(ad);
        await ad.page.waitForFunction(() => document.querySelector('#tt-mo').textContent === 'Ngoài giờ học (quản trị)');
        log('admin1 vào được trước giờ mở: "Ngoài giờ học (quản trị)"');
        // Tới giờ mở: giáo viên tự vào, nút học sinh tự mở
        const conMs = moLuc - Date.now();
        await gv.page.waitForSelector('#lop:not([hidden])', { timeout: conMs + 20000 });
        const vaoLuc = Date.now();
        chac(vaoLuc >= moLuc - 2000, `giáo viên vào sớm ${(moLuc - vaoLuc) / 1000} giây trước giờ mở`);
        await p.waitForSelector('#nut-vao:not([disabled])', { timeout: 15000 });
        chac((await p.textContent('#nut-vao')) === 'Vào lớp', 'nút: ' + await p.textContent('#nut-vao'));
        await p.waitForFunction(() => [...document.querySelectorAll('#thong-bao .tb')].some((e) => e.textContent === 'Lớp đã mở, bạn vào được rồi'), null, { timeout: 5000 });
        log(`tới giờ mở (+${((vaoLuc - moLuc) / 1000).toFixed(1)} giây): gv1 tự vào lớp, nút của hs1 tự mở + thông báo`);
        await p.click('#nut-vao');
        await p.waitForSelector('#lop:not([hidden])', { timeout: 20000 });
        await ad.page.waitForFunction(() => document.querySelector('#tt-buoi').textContent.startsWith('Buổi học: '), null, { timeout: 10000 });
        await ketThucLopV3([hs1]);
      } finally {
        choPhep.pop();
        if (ad) await dongTrang(ad);
      }
    });

    // ---------- 17. Không có buổi / hết buổi ----------
    await kichBan(17, 'Không có buổi hôm nay; buổi hôm nay đã hết → khoá với lời đúng ở cả hai trang', async () => {
      choPhep.push(/\b423\b/);
      try {
        await chuanBi('gv', 'hs1');
        const ds = await datBuoi([{ bat_dau_sau_giay: 86400 + 3600, thoi_luong: 90 }, { bat_dau_sau_giay: 1800, trang_thai: 'huy' }]);
        const mai = ds.find((b) => b.trang_thai !== 'huy');
        const mong = `Hôm nay lớp không có buổi học. Buổi tiếp theo: ${nhanBuoi(mai)}.`;
        const kiem = async (mong) => {
          await hs1.page.goto(urlLop);
          await hs1.page.waitForSelector('#khoa-chu:not([hidden])');
          chac((await hs1.page.textContent('#khoa-chu')) === mong, 'học sinh: ' + await hs1.page.textContent('#khoa-chu'));
          chac(await hs1.page.isDisabled('#nut-vao') && await hs1.page.isHidden('#dem-mo'), 'nút Vào lớp phải khoá, không đếm ngược');
          await gv.page.goto(urlLop);
          await gv.page.waitForSelector('#dang-tai #khoa-chu:not([hidden])', { timeout: 15000 });
          chac((await gv.page.textContent('#khoa-chu')) === mong, 'giáo viên: ' + await gv.page.textContent('#khoa-chu'));
          chac((await gv.page.textContent('#tieu-de-tai')) === 'Lớp đang đóng', 'tiêu đề: ' + await gv.page.textContent('#tieu-de-tai'));
        };
        await kiem(mong);
        log('chỉ có buổi ngày mai (+ một buổi hủy hôm nay):', mong);
        const ds2 = await datBuoi([{ bat_dau_sau_giay: -300, thoi_luong: 2 }, { bat_dau_sau_giay: 86400 + 3600, thoi_luong: 90 }]);
        if (ngayVn(Date.parse(ds2[0].ngay_gio)) !== ngayVn(Date.now())) { log('(vừa qua nửa đêm giờ VN: bỏ phần "đã hết buổi")'); return; }
        const mong2 = `Buổi học hôm nay đã kết thúc. Buổi tiếp theo: ${nhanBuoi(ds2[1])}.`;
        await kiem(mong2);
        log('buổi hôm nay đã qua giờ tự kết thúc:', mong2);
      } finally {
        choPhep.pop();
        for (const t of [gv, hs1]) await t.page.goto('/').catch(() => {});
      }
    });

    // ---------- 17b. Chế độ thử (bỏ qua giờ học, thiet-ke.md mục 12.5) ----------
    await kichBan('17b', 'Chế độ thử: chỉ quản trị bật / tắt; bật → vào lớp ngoài giờ, không ghi điểm danh, không tự kết thúc; tắt → khoá lại', async () => {
      choPhep.push(/\b(403|423)\b/);
      let ad = null;
      const datThu = (t, bat, csrf = true) => t.ctx.request.put('/api/che-do-thu', { headers: csrf ? CHONG_CSRF : {}, data: { bat } });
      const tongGhi = async () => (await (await fetch(qldt + '/_thu/tong-ghi', { headers: KHOA_QLDT })).json()).data.theo_lop[LOP] || 0;
      const vao = (t) => t.ctx.request.post(`/api/lop/${LOP}/vao`, { headers: CHONG_CSRF });
      try {
        await chuanBi('gv', 'hs1');
        // Hôm nay không có buổi (chỉ buổi ngày mai + một buổi hủy hôm nay).
        await datBuoi([{ bat_dau_sau_giay: 86400 + 3600, thoi_luong: 90 }, { bat_dau_sau_giay: 1800, trang_thai: 'huy' }]);
        const ghiTruoc = await tongGhi();
        // Ai cũng đọc được; người không phải quản trị không đổi được (403); thiếu header chống CSRF cũng 403.
        const tt0 = await (await hs1.ctx.request.get('/api/che-do-thu')).json();
        chac(tt0.bat === false, 'chế độ thử phải tắt lúc đầu: ' + JSON.stringify(tt0));
        for (const t of [gv, hs1]) {
          const r1 = await datThu(t, true);
          chac(r1.status() === 403, `${t.ten} PUT /api/che-do-thu → ${r1.status()}`);
          const r2 = await t.ctx.request.post('/api/che-do-thu', { headers: CHONG_CSRF, data: { bat: true } });
          chac(r2.status() === 403, `${t.ten} POST /api/che-do-thu → ${r2.status()}`);
        }
        ad = await moTrangDangNhap('admin1');
        chac((await datThu(ad, true, false)).status() === 403, 'admin PUT thiếu X-Requested-With phải 403');
        chac(!(await (await hs1.ctx.request.get('/api/che-do-thu')).json()).bat, 'người không phải quản trị đã bật được chế độ thử');
        const rKhoa = await vao(hs1);
        chac(rKhoa.status() === 423 && (await rKhoa.json()).lich?.moCua === 'khong-co-buoi', 'hs1 /vao khi chưa bật: ' + rKhoa.status());
        log('gv1, hs1 PUT/POST → 403; admin thiếu CSRF → 403; chưa bật: hs1 /vao → 423 khong-co-buoi');

        // Quản trị bật ở "Lớp của tôi" (học sinh / thầy cô không thấy công tắc).
        chac(await gv.page.isHidden('#khung-che-do-thu') && await hs1.page.isHidden('#khung-che-do-thu'), 'người không phải quản trị thấy công tắc chế độ thử');
        await ad.page.waitForSelector('#khung-che-do-thu:not([hidden])');
        const doiPut = ad.page.waitForResponse((r) => r.url().endsWith('/api/che-do-thu') && r.request().method() === 'PUT');
        await ad.page.check('#che-do-thu');
        chac((await doiPut).ok(), 'admin bật chế độ thử lỗi');
        await ad.page.waitForSelector('.bao-che-do-thu:not([hidden])');
        chac((await ad.page.textContent('.bao-che-do-thu')) === 'Chế độ thử: bỏ qua giờ học', 'dải vàng ở Lớp của tôi');
        log('admin1 bật "Chế độ thử" ở Lớp của tôi → dải vàng');

        // Học sinh: phòng chờ có dải vàng, nút Vào lớp mở; vào lớp được.
        await hs1.page.goto(urlLop);
        await hs1.page.waitForURL((u) => u.pathname === '/hoc-vien.html');
        await hs1.page.waitForSelector('#buoc-cho .bao-che-do-thu:not([hidden])');
        await vaoLopHocSinh(hs1.page);
        chac(await hs1.page.isVisible('#lop .bao-che-do-thu'), 'trong lớp học sinh không có dải "Chế độ thử"');
        // Giáo viên: vào được, thanh trên "Ngoài giờ học (chế độ thử)", có dải vàng.
        await gvVao();
        await gv.page.waitForFunction(() => document.querySelector('#tt-mo').textContent === 'Ngoài giờ học (chế độ thử)', null, { timeout: 5000 });
        chac(await gv.page.isVisible('#lop .bao-che-do-thu') && await gv.page.isHidden('#tt-buoi'), 'trang giáo viên: thiếu dải vàng / có "Buổi học"');
        log('hs1 + gv1 vào lớp không có buổi hôm nay; gv1: "Ngoài giờ học (chế độ thử)"');

        // Vài chu kỳ hẹn giờ (1 giây): không bị tự kết thúc, không có buổi → không điểm danh, không ghi sang QLĐT.
        await ngu(5000);
        chac(await hs1.page.isHidden('#ket-thuc') && await gv.page.isHidden('#ket-thuc'), 'lượt thử ngoài giờ bị tự kết thúc');
        const dd = await (await gv.ctx.request.get(`/api/lop/${LOP}/diem-danh`)).json();
        chac(dd.buoi === null && dd.lyDo === 'khong-co-buoi', 'điểm danh lúc thử: ' + JSON.stringify(dd).slice(0, 200));
        const tt = await (await gv.ctx.request.get(`/api/lop/${LOP}/ghi-hinh`)).json();
        chac(!tt.dangGhi, 'lượt thử ngoài giờ tự ghi hình');
        chac((await tongGhi()) === ghiTruoc, `QLĐT nhận ${(await tongGhi()) - ghiTruoc} yêu cầu ghi điểm danh lúc thử`);
        log('sau 5 giây: không tự kết thúc, điểm danh "khong-co-buoi", không tự ghi, QLĐT không nhận yêu cầu ghi nào');

        // Kết thúc lượt thử → vào lại lượt mới được (dấu "đã kết thúc" không chặn trong chế độ thử ngoài giờ).
        await ketThucLopV3([hs1]);
        const rLai = await vao(hs1);
        chac(rLai.ok(), 'hs1 vào lại sau khi kết thúc lượt thử: ' + rLai.status());
        chac((await rLai.json()).lich?.cheDoThu === true, '/vao không báo lich.cheDoThu');
        const rGv = await vao(gv);
        chac(rGv.ok(), 'gv1 /vao lượt mới: ' + rGv.status());
        const rKt = await gv.ctx.request.post(`/api/lop/${LOP}/ket-thuc`, { headers: CHONG_CSRF });
        chac(rKt.ok(), 'kết thúc lượt thử thứ hai: ' + rKt.status());
        log('kết thúc lượt thử → hs1, gv1 vào lại lượt mới được');

        // Quản trị tắt → khoá lại như thường.
        const doiTat = ad.page.waitForResponse((r) => r.url().endsWith('/api/che-do-thu') && r.request().method() === 'PUT');
        await ad.page.uncheck('#che-do-thu');
        chac((await doiTat).ok(), 'admin tắt chế độ thử lỗi');
        await ad.page.waitForSelector('.bao-che-do-thu', { state: 'hidden' });
        for (const t of [hs1, gv]) {
          const r = await vao(t);
          const j = await r.json();
          chac(r.status() === 423 && j.lich?.moCua === 'khong-co-buoi' && j.lich?.cheDoThu === false, `${t.ten} /vao sau khi tắt: ${r.status()} ${JSON.stringify(j).slice(0, 160)}`);
        }
        await hs1.page.goto(urlLop);
        await hs1.page.waitForSelector('#khoa-chu:not([hidden])');
        chac(await hs1.page.isDisabled('#nut-vao') && await hs1.page.isHidden('#buoc-cho .bao-che-do-thu'), 'tắt rồi mà phòng chờ vẫn mở / còn dải vàng');
        chac((await tongGhi()) === ghiTruoc, 'QLĐT nhận yêu cầu ghi điểm danh trong lúc thử');
        log('admin1 tắt → hs1, gv1 /vao 423 khong-co-buoi; QLĐT không có yêu cầu ghi nào');
      } finally {
        choPhep.pop();
        if (ad) { await datThu(ad, false).catch(() => {}); await dongTrang(ad); }
        for (const t of [gv, hs1]) await t?.page.goto('/').catch(() => {});
      }
    });

    // ---------- 18. Giờ học hiện rõ + có mặt đúng giờ ----------
    let buoi18 = null;
    await kichBan(18, 'Giờ học theo QLĐT ở phòng chờ + thanh trên; vào đúng giờ → co_mat sang QLĐT', async () => {
      await chuanBi('gv', 'hs2');
      [buoi18] = await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 90 }]);
      const nhan = nhanBuoi(buoi18);
      await hs2.page.goto(urlLop);
      await hs2.page.waitForSelector('#buoi-nhan:not([hidden])');
      chac((await hs2.page.textContent('#buoi-nhan')) === 'Buổi học: ' + nhan, 'phòng chờ: ' + await hs2.page.textContent('#buoi-nhan'));
      chac(await hs2.page.isHidden('#khoa-chu'), 'lớp đang mở mà phòng chờ vẫn hiện lời khoá');
      await gvVao();
      await gv.page.waitForFunction((n) => document.querySelector('#tt-buoi').textContent === 'Buổi học: ' + n, nhan, { timeout: 10000 });
      chac(/^Còn \d\d:\d\d tới giờ học$/.test(await gv.page.textContent('#tt-mo')), '#tt-mo: ' + await gv.page.textContent('#tt-mo'));
      await vaoLopHocSinh(hs2.page);
      const vao = Date.now();
      await hs2.page.waitForFunction((n) => document.querySelector('#tt-buoi').textContent === 'Buổi học: ' + n, nhan, { timeout: 10000 });
      log(`"Buổi học: ${nhan}" ở phòng chờ, thanh trên học sinh + giáo viên; giáo viên: "${await gv.page.textContent('#tt-mo')}"`);
      const kq = await doiQldt(buoi18.id, (d) => d.diem_danh.some((x) => x.hoc_vien_id === hvId('hs2')), 'có dòng của hs2');
      const d = kq.diem_danh.find((x) => x.hoc_vien_id === hvId('hs2'));
      chac(d.trang_thai === 'co_mat' && d.ghi_chu === 'Có mặt (lớp online)' && d.tu_lop_online, 'QLĐT: ' + JSON.stringify(d));
      chac(Math.abs(Date.parse(d.gio_vao) - vao) < 20000, `gio_vao ${d.gio_vao} lệch lúc vào ${new Date(vao).toISOString()}`);
      chac(kq.diem_danh.length === 1, 'QLĐT có dòng của em chưa vào: ' + JSON.stringify(kq.diem_danh));
      await moBenDiemDanh();
      await dongDd('hs2').and(gv.page.locator('[data-trang-thai="co-mat"]')).waitFor({ timeout: 10000 });
      const chu = await dongDd('hs2').locator('.nhan-dd').textContent();
      chac(chu === 'Có mặt ' + hhmm(vn(d.gio_vao)), 'bảng điểm danh: ' + chu);
      log(`QLĐT: hs2 co_mat "${d.ghi_chu}" vào ${d.gio_vao}; bảng Điểm danh: "${chu}"`);
      const dd = await ketThucLopV3([hs2]);
      chac(dd && dd.daChot === false, 'kết thúc trước giờ học mà vẫn chốt: ' + JSON.stringify(dd));
      chac((await ddQldt(buoi18.id)).diem_danh.length === 1, 'kết thúc trước giờ học mà QLĐT có thêm dòng vắng');
    });

    // ---------- 19. Vào muộn ----------
    await kichBan(19, 'Vào muộn 3 phút → tre "Muộn 3 phút"; vào lại giữ giờ vào sớm nhất; bảng Điểm danh ✓', async () => {
      await chuanBi('gv', 'hs1');
      const [b] = await datBuoi([{ bat_dau_sau_giay: -185, thoi_luong: 60 }]);
      await khongTuGhi();
      await gvVao();
      await moBenDiemDanh();
      await hsVao(hs1);
      const vao = Date.now();
      const kq = await doiQldt(b.id, (d) => d.diem_danh.some((x) => x.hoc_vien_id === hvId('hs1')), 'có dòng của hs1');
      const thay = Date.now();
      const d = kq.diem_danh.find((x) => x.hoc_vien_id === hvId('hs1'));
      chac(d.trang_thai === 'tre' && d.ghi_chu === 'Muộn 3 phút (lớp online)', 'QLĐT: ' + JSON.stringify(d));
      chac(Math.abs(Date.parse(d.gio_vao) - vao) < 20000, `gio_vao ${d.gio_vao} lệch lúc vào`);
      log(`QLĐT: tre "${d.ghi_chu}", gio_vao ${d.gio_vao}`);
      await dongDd('hs1').and(gv.page.locator('[data-trang-thai="muon"]')).locator('.dong-bo', { hasText: '✓' }).waitFor({ timeout: 4000 });
      const chu = await dongDd('hs1').locator('.nhan-dd').textContent();
      chac(chu === `Muộn 3 phút (${hhmm(vn(d.gio_vao))})`, 'bảng điểm danh: ' + chu);
      await the(gv.page, HS.hs1.ten).locator('.muon', { hasText: "Muộn 3'" }).waitFor({ timeout: 5000 });
      log(`bảng Điểm danh: "${chu}" ✓ sau ${((Date.now() - thay) / 1000).toFixed(1)} giây; thẻ "Muộn 3'"`);
      // Thoát rồi vào lại: giờ vào giữ nguyên, không có lần ghi đổi dòng nào thêm
      const lan = kq.so_lan_ghi_online;
      await hsVao(hs1);
      await ngu(4000);
      const sau = await ddQldt(b.id);
      const d2 = sau.diem_danh.find((x) => x.hoc_vien_id === hvId('hs1'));
      chac(d2.gio_vao === d.gio_vao && d2.ghi_chu === d.ghi_chu, `vào lại mà QLĐT đổi: ${JSON.stringify(d2)}`);
      chac(sau.so_lan_ghi_online === lan, `vào lại mà QLĐT có thêm lần ghi đổi dòng (${lan} → ${sau.so_lan_ghi_online})`);
      log('hs1 vào lại: giờ vào và ghi chú giữ nguyên, không ghi đổi gì thêm');
      await ketThucLopV3([hs1]);
    });

    // ---------- 20. Có phép + chốt ----------
    await kichBan(20, 'Có phép (tích / bỏ tích), có phép do người ghi giữ nguyên; kết thúc → vắng, báo vắng một lần, đã dạy', async () => {
      await chuanBi('gv', 'hs1');
      const [b] = await datBuoi([{ bat_dau_sau_giay: -60, thoi_luong: 60 }]);
      await qldtThu('POST', '/diem-danh', { buoi_id: b.id, hoc_vien_id: hvId('hs3'), trang_thai: 'co_phep', ghi_chu: 'Phụ huynh xin nghỉ' });
      await khongTuGhi();
      await gvVao();
      await moBenDiemDanh();
      const d3 = dongDd('hs3');
      await d3.and(gv.page.locator('[data-trang-thai="co-phep"]')).waitFor({ timeout: 10000 });
      chac((await d3.locator('.nhan-dd').textContent()) === 'Có phép (QLĐT)', 'hs3: ' + await d3.locator('.nhan-dd').textContent());
      chac(await d3.locator('input.co-phep').isDisabled(), 'ô Có phép của dòng QLĐT đã có không khoá');
      log('hs3 có phép do người ghi: "Có phép (QLĐT)", ô khoá');
      await hsVao(hs1);
      await doiQldt(b.id, (d) => d.diem_danh.some((x) => x.hoc_vien_id === hvId('hs1')), 'có dòng của hs1');
      const tich = async (coPhep) => {
        await dongDd('hs2').locator('input.co-phep:not([disabled])').click();
        if (coPhep) await doiQldt(b.id, (d) => d.diem_danh.some((x) => x.hoc_vien_id === hvId('hs2') && x.trang_thai === 'co_phep' && x.ghi_chu === 'Có phép (lớp online)'), 'hs2 co_phep');
        else await doiQldt(b.id, (d) => !d.diem_danh.some((x) => x.hoc_vien_id === hvId('hs2')), 'xoá dòng hs2');
        await dongDd('hs2').and(gv.page.locator(`[data-trang-thai="${coPhep ? 'co-phep' : 'chua-vao'}"]`)).waitFor({ timeout: 5000 });
      };
      await tich(true); log('tích Có phép hs2 → QLĐT co_phep "Có phép (lớp online)"');
      await tich(false); log('bỏ tích → QLĐT xoá dòng');
      await tich(true); await tich(false); log('tích lại rồi bỏ lần nữa (hs2 sẽ vắng)');
      const dd = await ketThucLopV3([hs1]);
      chac(dd?.daChot === true && !dd.loi, 'Kết thúc lớp: ' + JSON.stringify(dd));
      const kq = await doiQldt(b.id, (d) => d.trang_thai_buoi === 'da_day', 'buổi da_day');
      const theo = Object.fromEntries(kq.diem_danh.map((x) => [x.hoc_vien_id, x]));
      chac(theo[hvId('hs2')]?.trang_thai === 'vang' && theo[hvId('hs2')].ghi_chu === 'Không vào lớp (lớp online)', 'hs2: ' + JSON.stringify(theo[hvId('hs2')]));
      chac(theo[hvId('hs3')]?.trang_thai === 'co_phep' && theo[hvId('hs3')].ghi_chu === 'Phụ huynh xin nghỉ', 'hs3 (người ghi) bị đổi: ' + JSON.stringify(theo[hvId('hs3')]));
      chac(['co_mat', 'tre'].includes(theo[hvId('hs1')]?.trang_thai), 'hs1: ' + JSON.stringify(theo[hvId('hs1')]));
      chac(JSON.stringify(kq.bao_vang) === JSON.stringify({ [hvId('hs2')]: 1 }), 'báo vắng: ' + JSON.stringify(kq.bao_vang));
      log(`chốt: hs2 vang "${theo[hvId('hs2')].ghi_chu}", hs3 giữ co_phep "${theo[hvId('hs3')].ghi_chu}", báo vắng ${JSON.stringify(kq.bao_vang)}, buổi da_day`);
      // Mở lại rồi kết thúc lần nữa: chốt lại, không báo vắng thêm
      await gvVao();
      const dd2 = await ketThucLopV3();
      const kq2 = await ddQldt(b.id);
      chac(dd2?.daChot === true, 'chốt lần 2: ' + JSON.stringify(dd2));
      chac(JSON.stringify(kq2.bao_vang) === JSON.stringify(kq.bao_vang) && JSON.stringify(kq2.diem_danh) === JSON.stringify(kq.diem_danh), 'chốt lại mà QLĐT đổi: ' + JSON.stringify(kq2));
      log('mở lại + kết thúc lần nữa: QLĐT không đổi, không báo vắng thêm');
    });

    // ---------- 21. Thử lại ----------
    await kichBan(21, 'QLĐT lỗi 503 → ⏳ rồi tự ✓; lỗi 409 → ⚠ lời QLĐT, "Ghi lại sang QLĐT" → ✓', async () => {
      await chuanBi('gv', 'hs1');
      const [b] = await datBuoi([{ bat_dau_sau_giay: -60, thoi_luong: 60 }]);
      await khongTuGhi();
      await gvVao();
      await moBenDiemDanh();
      await qldtThu('POST', '/loi', { duong: 'diem-danh-online', so_lan: 2, ma: 503 });
      await hsVao(hs1);
      await dongDd('hs1').locator('.dong-bo', { hasText: '⏳' }).waitFor({ timeout: 10000 });
      const t0 = Date.now();
      await dongDd('hs1').locator('.dong-bo', { hasText: '✓' }).waitFor({ timeout: 45000 });
      chac(await dongQldt(b.id, 'hs1'), 'đã ✓ mà QLĐT chưa có dòng hs1');
      log(`503 hai lần: ⏳ rồi tự ✓ sau ${((Date.now() - t0) / 1000).toFixed(0)} giây`);
      await qldtThu('POST', '/loi', { duong: 'diem-danh-online', so_lan: 1, ma: 409 });
      await dongDd('hs2').locator('input.co-phep:not([disabled])').click();
      const canh = dongDd('hs2').locator('.dong-bo', { hasText: '⚠' });
      await canh.waitFor({ timeout: 10000 });
      const title = await canh.getAttribute('title');
      chac(/Lỗi giả 409/.test(title || ''), '⚠ không mang lời QLĐT: ' + title);
      chac(!(await dongQldt(b.id, 'hs2')), 'lỗi 409 mà QLĐT vẫn có dòng hs2');
      await gv.page.waitForSelector('#dd-ghi-lai:not([hidden])', { timeout: 5000 });
      await ngu(3000);
      chac(!(await dongQldt(b.id, 'hs2')), 'lỗi 409 (cố định) mà máy chủ vẫn tự gửi lại');
      log(`409: ⚠ "${title}", không tự gửi lại; hiện nút "Ghi lại sang QLĐT"`);
      await gv.page.click('#dd-ghi-lai');
      await dongDd('hs2').locator('.dong-bo', { hasText: '✓' }).waitFor({ timeout: 10000 });
      chac((await dongQldt(b.id, 'hs2'))?.trang_thai === 'co_phep', 'Ghi lại xong mà QLĐT chưa có co_phep');
      await gv.page.waitForSelector('#dd-ghi-lai', { state: 'hidden', timeout: 5000 });
      log('bấm "Ghi lại sang QLĐT" → ✓, QLĐT co_phep');
      await ketThucLopV3([hs1]);
    });

    // ---------- 22. Khởi động lại máy chủ ----------
    await kichBan(22, 'Khởi động lại máy chủ: dòng chờ được gửi lại, giờ vào giữ nguyên; lớp đã kết thúc vẫn 410', async () => {
      if (!khoiDongLai) throw new Error('không khởi động lại được máy chủ (đang dùng HOC_ONLINE_URL)');
      await chuanBi('gv', 'hs1', 'hs2');
      choPhep.push(/ERR_CONNECTION|ERR_EMPTY_RESPONSE|Failed to fetch|NetworkError|\b50[23]\b|net::/i);
      try {
        const [b] = await datBuoi([{ bat_dau_sau_giay: -60, thoi_luong: 60 }]);
        await khongTuGhi();
        await gvVao();
        await moBenDiemDanh();
        await hsVao(hs1);
        const d1 = await doiQldt(b.id, (d) => d.diem_danh.some((x) => x.hoc_vien_id === hvId('hs1')), 'có dòng của hs1')
          .then((d) => d.diem_danh.find((x) => x.hoc_vien_id === hvId('hs1')));
        await qldtThu('POST', '/loi', { duong: 'diem-danh-online', so_lan: 100000, ma: 503 });
        await hsVao(hs2);
        await dongDd('hs2').locator('.dong-bo', { hasText: '⏳' }).waitFor({ timeout: 10000 });
        await khoiDongLai();
        log('hs2 đang chờ ghi (QLĐT 503) → đã khởi động lại máy chủ');
        await qldtThu('POST', '/loi', { duong: 'diem-danh-online', so_lan: 0, ma: 503 });
        const kq = await doiQldt(b.id, (d) => d.diem_danh.some((x) => x.hoc_vien_id === hvId('hs2')), 'gửi lại dòng hs2 sau khi khởi động lại', 45000);
        const d1b = kq.diem_danh.find((x) => x.hoc_vien_id === hvId('hs1'));
        chac(d1b.gio_vao === d1.gio_vao && d1b.ghi_chu === d1.ghi_chu, `giờ vào hs1 đổi sau khởi động lại: ${d1.gio_vao} → ${d1b.gio_vao}`);
        log('sau khởi động lại: dòng hs2 được gửi lại, giờ vào hs1 giữ nguyên');
        await ngu(2500);   // chu kỳ đầu dựng lại trạng thái lớp
        const dd = await ketThucLopV3([hs1, hs2]);
        chac(dd?.daChot === true, 'kết thúc lớp sau khởi động lại: ' + JSON.stringify(dd));
        const chot = await doiQldt(b.id, (d) => d.trang_thai_buoi === 'da_day' && d.diem_danh.length === 3, 'chốt sau khởi động lại');
        chac(chot.diem_danh.find((x) => x.hoc_vien_id === hvId('hs3'))?.trang_thai === 'vang', 'hs3 không vào mà chưa vắng');
        await khoiDongLai();
        const r = await hs1.ctx.request.post(`/api/lop/${LOP}/vao`, { headers: CHONG_CSRF });
        chac(r.status() === 410, 'lớp đã kết thúc, khởi động lại máy chủ: hs1 /vao → ' + r.status());
        log('kết thúc lớp, khởi động lại: hs1 /vao vẫn 410');
      } finally {
        choPhep.pop();
        await qldtThu('POST', '/loi', { duong: 'diem-danh-online', so_lan: 0, ma: 503 }).catch(() => {});
      }
    });

    // ---------- 23. Tự ghi hình ----------
    await kichBan(23, 'Tự ghi hình lúc bắt đầu giờ học; người dạy dừng → không tự bật lại; tên file theo buổi', async () => {
      await chuanBi('gv', 'hs1');
      const coSan = new Set((await (await (await trang('gv')).ctx.request.get(`/api/lop/${LOP}/ghi-hinh`)).json()).files?.map((f) => f.ten) || []);
      const coSanDia = new Set(fileGhi());
      const [b] = await datBuoi([{ bat_dau_sau_giay: 25, thoi_luong: 60 }]);
      const S = Date.parse(b.ngay_gio);
      await gvVao();
      await hsVao(hs1);
      chac(Date.now() < S - 1500, 'vào lớp chậm quá, đã tới giờ học');
      chac(!(await gv.page.evaluate(() => !!tt.ghiHinh)), 'chưa tới giờ học mà đã ghi hình');
      await gv.page.waitForFunction(() => tt.ghiHinh && tt.ghiTuDong, null, { timeout: S - Date.now() + 20000, polling: 200 });
      const batLuc = Date.now();
      chac(batLuc >= S - 1000, `tự ghi sớm ${(S - batLuc) / 1000} giây trước giờ học`);
      await hs1.page.waitForFunction(() => { const e = document.querySelector('#tt-ghi'); return !e.hidden && e.textContent === 'Đang ghi hình (tự động)'; }, null, { timeout: 10000 });
      log(`tự ghi hình sau giờ học ${((batLuc - S) / 1000).toFixed(1)} giây; hs1 thấy "Đang ghi hình (tự động)"`);
      await ngu(15000);
      await gv.page.click('#nut-ghi');
      await gv.page.waitForFunction(() => !tt.ghiHinh, null, { timeout: 15000 });
      await ngu(4500);
      chac(!(await gv.page.evaluate(() => !!tt.ghiHinh)), 'người dạy đã dừng mà lớp tự ghi lại');
      log('gv1 dừng ghi → 4 chu kỳ sau vẫn không tự bật lại');
      const s = vn(b.ngay_gio);
      const tien = `buoi-${s.getUTCFullYear()}${hai(s.getUTCMonth() + 1)}${hai(s.getUTCDate())}-${hai(s.getUTCHours())}${hai(s.getUTCMinutes())}_`;
      const file = await doiFileGhi(coSan, (f) => f.ten.startsWith(tien));
      chac(file, `không thấy file ghi hình mới tên "${tien}…"`);
      chac(file.coByte > 100 * 1024 && /\.mp4$/.test(file.ten), `file ${file.ten} ${file.coByte} byte`);
      chac(file.buoiLuc && Date.parse(file.buoiLuc) === Math.floor(S / 60000) * 60000, 'buoiLuc (giờ bắt đầu buổi, tới phút): ' + file.buoiLuc);
      log(`file ${file.ten} ${(file.coByte / 1024).toFixed(0)} KB, buoiLuc ${file.buoiLuc}`);
      await ketThucLopV3([hs1]);
      const con = await xoaFileGhiMoi(coSanDia);
      chac(con.length === 0, 'còn file ghi hình thử: ' + con.join(', '));
    });

    await kichBan('23b', 'Người dạy vào sau giờ bắt đầu → tự ghi ngay; kết thúc lớp → dừng ghi', async () => {
      await chuanBi('gv');
      const coSanDia = new Set(fileGhi());
      await datBuoi([{ bat_dau_sau_giay: -30, thoi_luong: 60 }]);
      await gvVao();
      const vao = Date.now();
      await gv.page.waitForFunction(() => tt.ghiHinh && tt.ghiTuDong, null, { timeout: 10000, polling: 200 });
      const sau = (Date.now() - vao) / 1000;
      chac(sau <= 6, `tự ghi sau ${sau} giây`);
      log(`gv1 vào sau giờ bắt đầu → tự ghi sau ${sau.toFixed(1)} giây`);
      await ngu(6000);
      await ketThucLopV3();
      // Dừng ghi: file thôi lớn, egress ghi file kê khai .json
      let kt = -1;
      for (const het = Date.now() + 40000; Date.now() < het; await ngu(2000)) {
        const moi = fileGhi().filter((t) => !coSanDia.has(t));
        const mp4 = moi.find((t) => t.endsWith('.mp4'));
        if (mp4 && moi.some((t) => t.endsWith('.json'))) { kt = fs.statSync(path.join(thuMucLop, mp4)).size; break; }
      }
      chac(kt > 0, 'kết thúc lớp mà egress chưa dừng / không có file');
      log(`kết thúc lớp → egress dừng, file ${(kt / 1024).toFixed(0)} KB`);
      const con = await xoaFileGhiMoi(coSanDia);
      chac(con.length === 0, 'còn file ghi hình thử: ' + con.join(', '));
    });

    // ---------- 24. Tự kết thúc ----------
    await kichBan(24, 'Hết giờ: báo sắp tự kết thúc, tự kết thúc "(hết giờ học)", chốt điểm danh, /vao → 423 het-buoi', async () => {
      await chuanBi('gv', 'hs1');
      const [b] = await datBuoi([{ bat_dau_sau_giay: -50, thoi_luong: 1 }]);
      const D = Date.parse(b.ket_thuc) + 30000;
      await khongTuGhi();
      await gvVao();
      await hsVao(hs1);
      for (const t of [gv, hs1]) {
        await t.page.waitForSelector('#bao-sap-ket-thuc:not([hidden])', { timeout: D - Date.now() + 5000 });
        const chu = await t.page.textContent('#bao-sap-ket-thuc');
        chac(new RegExp(`^Lớp sẽ tự kết thúc lúc ${hhmm(vn(new Date(D).toISOString()))} \\(còn 00:\\d\\d\\)$`).test(chu), `${t.ten}: "${chu}"`);
      }
      chac(Date.now() >= D - 17000, `báo sắp kết thúc sớm (${(D - Date.now()) / 1000} giây trước)`);
      log('dải sắp tự kết thúc ở cả hai trang:', await hs1.page.textContent('#bao-sap-ket-thuc'));
      for (const t of [hs1, gv]) {
        await t.page.waitForSelector('#ket-thuc:not([hidden])', { timeout: D - Date.now() + 15000 });
        chac((await t.page.textContent('#ket-thuc-chu')) === 'Lớp học đã kết thúc (hết giờ học)', `${t.ten}: "${await t.page.textContent('#ket-thuc-chu')}"`);
      }
      chac(Date.now() >= D - 1500, 'tự kết thúc trước giờ');
      log(`tự kết thúc sau giờ tự kết thúc ${((Date.now() - D) / 1000).toFixed(1)} giây: "Lớp học đã kết thúc (hết giờ học)"`);
      const kq = await doiQldt(b.id, (d) => d.trang_thai_buoi === 'da_day' && d.diem_danh.length === 3, 'chốt điểm danh');
      const theo = Object.fromEntries(kq.diem_danh.map((x) => [x.hoc_vien_id, x.trang_thai]));
      chac(['co_mat', 'tre'].includes(theo[hvId('hs1')]) && theo[hvId('hs2')] === 'vang' && theo[hvId('hs3')] === 'vang', 'chốt: ' + JSON.stringify(theo));
      const r = await gv.ctx.request.post(`/api/lop/${LOP}/vao`, { headers: CHONG_CSRF });
      const j = await r.json();
      chac(r.status() === 423 && j.lich?.moCua === 'het-buoi', `gv1 /vao sau giờ: ${r.status()} ${JSON.stringify(j).slice(0, 200)}`);
      log(`điểm danh đã chốt ${JSON.stringify(Object.values(theo))}; gv1 /vao → 423 "${j.title}"`);
    });

    // ---------- 25. Bảng trắng ----------
    await kichBan(25, 'Bảng trắng: gv vẽ → hs thấy đúng toạ độ (khác cỡ màn hình), vào sau thấy đủ, quyền vẽ, hoàn tác, tẩy, xoá, chữ, 413', async () => {
      await chuanBi('gv', 'hs1', 'hs2', 'hs3');
      choPhep.push(/\b(403|413|429)\b/);
      try {
        await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60 }]);
        await hs1.page.setViewportSize({ width: 1280, height: 720 });
        await hs2.page.setViewportSize({ width: 800, height: 600 });
        await gvVao();
        await hsVao(hs1);
        await hsVao(hs2);
        const p = gv.page;
        await p.click('#nut-bang');
        await p.waitForSelector('#san-khau[data-noi-dung="bang"]:not([hidden]) canvas.bang-canvas');
        for (const t of [hs1, hs2]) await t.page.waitForSelector('#khung-chinh[data-noi-dung="bang"] canvas.bang-canvas', { timeout: 10000 });
        const kt = async (t, sel) => t.page.$eval(sel, (c) => `${c.width}x${c.height}`);
        log(`bảng hiện ở sân khấu: gv ${await kt(gv, BANG_GV)}, hs1 ${await kt(hs1, BANG_HS)}, hs2 ${await kt(hs2, BANG_HS)} (điểm ảnh)`);
        // Giáo viên vẽ nét đỏ ngang y = 0.3
        await p.click('#thanh-bang .o-mau[data-mau="#e53935"]');
        await p.click('#thanh-bang .co[data-co="16"]');
        await ve(p, BANG_GV, 0.15, 0.3, 0.65, 0.3);
        for (const t of [hs1, hs2]) { await doiMau(t.page, BANG_HS, 0.4, 0.3, 'do'); await doiMau(t.page, BANG_HS, 0.2, 0.3, 'do'); }
        await doiMau(hs2.page, BANG_HS, 0.4, 0.5, 'trong');
        log('nét đỏ của gv1 hiện ở hs1 (1280×720) và hs2 (800×600) tại cùng toạ độ chuẩn hoá');
        // Vào sau thấy đủ
        await hsVao(hs3);
        await hs3.page.waitForSelector('#khung-chinh[data-noi-dung="bang"] canvas.bang-canvas', { timeout: 10000 });
        await doiMau(hs3.page, BANG_HS, 0.4, 0.3, 'do');
        log('hs3 vào sau thấy đủ nét');
        // Học sinh chưa được vẽ
        const net = { ma: 'hs1thu0001', loai: 'but', mau: '#1e88e5', co: 8, diem: [[0.5, 0.5], [0.6, 0.5]] };
        chac((await postBang(hs1.page, net)) === 403, 'chưa cho vẽ mà học sinh POST nét được');
        chac(await hs1.page.isHidden('#thanh-bang-hs-cho'), 'chưa cho vẽ mà học sinh có thanh công cụ');
        await p.check('#cho-hs-ve');
        await hs1.page.waitForSelector('#thanh-bang-hs-cho:not([hidden]) #thanh-bang-hs', { timeout: 10000 });
        chac((await hs1.page.$$('#thanh-bang-hs [data-loai="tay"], #thanh-bang-hs [data-loai="chu"], #thanh-bang-hs .xoa-het')).length === 0, 'học sinh có Tẩy / Chữ / Xoá hết');
        await hs1.page.click('#thanh-bang-hs .o-mau[data-mau="#1e88e5"]');
        await hs1.page.click('#thanh-bang-hs .co[data-co="16"]');
        await ve(hs1.page, BANG_HS, 0.15, 0.6, 0.65, 0.6);
        await doiMau(p, BANG_GV, 0.4, 0.6, 'xanh');
        await doiMau(hs2.page, BANG_HS, 0.4, 0.6, 'xanh');
        log('bật "Cho học sinh vẽ": 403 → hs1 vẽ nét xanh, gv1 + hs2 thấy');
        chac((await postBang(hs1.page, { ...net, ma: 'hs1thu0002', loai: 'tay', co: 20 })) === 403, 'học sinh dùng tẩy được');
        chac((await postBang(hs1.page, { ma: 'hs1thu0003', loai: 'chu', mau: '#111111', co: 16, diem: [[0.5, 0.5]], chu: 'x' })) === 403, 'học sinh viết chữ được');
        // Hoàn tác: chỉ nét của mình
        await hs1.page.click('#thanh-bang-hs .hoan-tac');
        await doiMau(hs2.page, BANG_HS, 0.4, 0.6, 'trong');
        await doiMau(p, BANG_GV, 0.4, 0.6, 'trong');
        await doiMau(hs2.page, BANG_HS, 0.4, 0.3, 'do', 2000);
        log('hs1 Hoàn tác → nét xanh mất ở mọi người, nét đỏ của gv1 còn; học sinh gửi tẩy / chữ → 403');
        // Tẩy của giáo viên
        await p.click('#thanh-bang button[data-loai="tay"]');
        await p.click('#thanh-bang .co[data-co="40"]');
        await ve(p, BANG_GV, 0.35, 0.3, 0.45, 0.3, 6);
        await doiMau(hs2.page, BANG_HS, 0.4, 0.3, 'trong');
        await doiMau(hs2.page, BANG_HS, 0.2, 0.3, 'do', 2000);
        log('gv1 tẩy giữa nét đỏ → hs2 thấy chỗ tẩy trống, phần còn lại vẫn đỏ');
        // Xoá nét học sinh
        await ve(hs1.page, BANG_HS, 0.15, 0.75, 0.65, 0.75);
        await doiMau(hs2.page, BANG_HS, 0.4, 0.75, 'xanh');
        await p.click('#thanh-bang .xoa-hs');
        await doiMau(hs2.page, BANG_HS, 0.4, 0.75, 'trong');
        await doiMau(hs1.page, BANG_HS, 0.4, 0.75, 'trong');
        await doiMau(hs2.page, BANG_HS, 0.2, 0.3, 'do', 2000);
        log('"Xoá nét học sinh" → nét hs1 mất, nét gv1 còn');
        // Tắt "Cho học sinh vẽ": hs1 còn nét thì vẫn hoàn tác được (thanh chỉ còn nút Hoàn tác)
        await ve(hs1.page, BANG_HS, 0.15, 0.7, 0.65, 0.7);
        await doiMau(hs2.page, BANG_HS, 0.4, 0.7, 'xanh');
        await p.uncheck('#cho-hs-ve');
        await hs1.page.waitForSelector('#thanh-bang-hs-cho:not([hidden]) #thanh-bang-hs.chi-hoan-tac', { timeout: 10000 });
        chac(await hs1.page.isVisible('#thanh-bang-hs .hoan-tac') && !(await hs1.page.isVisible('#thanh-bang-hs .o-mau')),
          'tắt cho vẽ: thanh của hs1 không phải chỉ còn Hoàn tác');
        await hs1.page.click('#thanh-bang-hs .hoan-tac');
        await doiMau(hs2.page, BANG_HS, 0.4, 0.7, 'trong');
        await p.check('#cho-hs-ve');
        await hs1.page.waitForSelector('#thanh-bang-hs:not(.chi-hoan-tac) .o-mau', { state: 'visible', timeout: 10000 });
        log('tắt "Cho học sinh vẽ" → hs1 chỉ còn nút Hoàn tác, hoàn tác được nét của mình; bật lại → đủ công cụ');
        // Chữ có HTML hiện thành chữ
        const chu = '<img src=x onerror="window.__xss=7">Chào cả lớp';
        traLoiPrompt = chu;
        await p.click('#thanh-bang button[data-loai="chu"]');
        await p.click('#thanh-bang .o-mau[data-mau="#e53935"]');
        await p.click('#thanh-bang button[data-loai="chu"]');
        const h = await p.locator(BANG_GV).boundingBox();
        await p.mouse.click(h.x + 0.1 * h.width, h.y + 0.85 * h.height);
        // Hộp nhập chữ trong trang (thay prompt)
        await p.fill('.hop-thoai input', chu);
        await p.click('.hop-thoai .dong-y');
        traLoiPrompt = null;
        let coChu = false;
        for (const het = Date.now() + 10000; !coChu && Date.now() < het; await ngu(300))
          coChu = (await (await gv.ctx.request.get(`/api/lop/${LOP}/bang`)).json()).net.some((n) => n.loai === 'chu' && n.chu === chu);
        chac(coChu, 'máy chủ không có nét chữ');
        await hs2.page.waitForFunction(() => bang && bang.soNet >= 2, null, { timeout: 10000 });
        for (const t of [gv, hs1, hs2, hs3]) {
          chac(!(await t.page.evaluate(() => window.__xss)), 'chữ trên bảng chạy được script');
          chac((await t.page.$$('#khung-chinh img, #noi-san-khau img')).length === 0, `${t.ten}: chữ trên bảng tạo thẻ <img>`);
        }
        log('Chữ có <img onerror> → vẽ bằng fillText, không tạo thẻ, không chạy script');
        // Xoá hết
        await p.click('#thanh-bang .xoa-het');
        for (const t of [hs1, hs2, hs3]) await doiMau(t.page, BANG_HS, 0.2, 0.3, 'trong');
        const sau = await (await gv.ctx.request.get(`/api/lop/${LOP}/bang`)).json();
        chac(sau.net.length === 0, 'Xoá hết mà máy chủ còn ' + sau.net.length + ' nét');
        log('"Xoá hết" → bảng trống ở mọi người');
        // Đầy bảng → 413 (bộ thử đặt BangTrang:NetToiDa = 40)
        const ma413 = await p.evaluate(async () => {
          for (let i = 0; i < 80; i++) {
            const st = await api(apiLop('/bang/net'), { method: 'POST', body: { ma: 'day' + String(i).padStart(6, '0'), loai: 'but', mau: '#111111', co: 2, diem: [[0.01 * (i % 90), 0.95]] } })
              .then(() => 200, (e) => ({ st: e.status, loi: e.message }));
            if (st !== 200) return { i, ...st };
            await new Promise((r) => setTimeout(r, 140));
          }
          return null;
        });
        chac(ma413?.st === 413 && /Bảng trắng đã đầy/.test(ma413.loi), 'không nhận 413 khi bảng đầy: ' + JSON.stringify(ma413));
        log(`nét thứ ${ma413.i + 1} → 413 "${ma413.loi}"`);
        await p.click('#thanh-bang .xoa-het');
        // Tắt bảng → sân khấu học sinh về cam giáo viên
        await p.uncheck('#cho-hs-ve');
        await p.click('#nut-bang');
        await p.waitForSelector('#san-khau', { state: 'hidden', timeout: 10000 });
        for (const t of [hs1, hs2]) await t.page.waitForSelector('#khung-chinh[data-noi-dung="cam-gv"] video', { timeout: 15000 });
        log('tắt bảng → sân khấu học sinh về cam-gv');
        await ketThucLopV3([hs1, hs2, hs3]);
      } finally {
        choPhep.pop();
        traLoiPrompt = null;
        for (const t of [hs1, hs2]) await t?.page.setViewportSize({ width: 1400, height: 900 }).catch(() => {});
      }
    });

    // ---------- 26. Sân khấu: màn hình người dạy ----------
    await kichBan(26, 'Sân khấu: gv chia sẻ màn hình → video lớn ở học sinh (đúng track), cam gv ở dải bên; màn hình > bảng > cam', async () => {
      await chuanBi('gv', 'hs1', 'hs2', 'hs3');
      await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60 }]);
      await gvVao();
      for (const t of [hs1, hs2, hs3]) await hsVao(t);
      const p = gv.page, h = hs1.page;
      await h.waitForSelector('#khung-chinh[data-noi-dung="cam-gv"] video', { timeout: 15000 });
      await p.click('#nut-man');
      await p.waitForFunction(() => { const v = document.querySelector('#san-khau[data-noi-dung="man-hinh-gv"]:not([hidden]) video'); return v && v.videoWidth > 0; }, null, { timeout: 20000 });
      chac((await p.textContent('#chu-san-khau')) === 'Bạn đang chia sẻ màn hình', '#chu-san-khau: ' + await p.textContent('#chu-san-khau'));
      const idManGv = await p.evaluate(() => minh.man.find((t) => t.kind === 'video').mediaStreamTrack.id);
      chac((await videoSanKhau(p, '#noi-san-khau')).id === idManGv, 'sân khấu giáo viên không phải màn hình của mình');
      for (const t of [hs1, hs2]) {
        await t.page.waitForFunction(() => document.querySelector('#khung-chinh[data-noi-dung="man-hinh-gv"] video')?.videoWidth > 0, null, { timeout: 20000 });
        const v = await videoSanKhau(t.page, '#khung-chinh');
        const nhan = await t.page.evaluate((gvId) => {
          const p = [...room.remoteParticipants.values()].find((x) => x.identity.startsWith('gv-'));
          return p?.getTrackPublication('screen_share')?.track?.mediaStreamTrack.id || null;
        });
        chac(v.id && v.id === nhan, `${t.ten}: video sân khấu (${v.id}) không phải track màn hình giáo viên (${nhan})`);
        await t.page.waitForFunction(() => !document.querySelector('#o-cam-gv').hidden && document.querySelector('#cam-gv').videoWidth > 0, null, { timeout: 10000 });
        const camW = await t.page.$eval('#cam-gv', (e) => e.getBoundingClientRect().width);
        chac(v.w > camW * 1.5, `${t.ten}: sân khấu (${v.w}px) không lớn hơn ô cam (${camW}px)`);
        chac((await t.page.$eval('#khung-chinh video', (e) => getComputedStyle(e).transform)) === 'none', 'màn hình giáo viên bị lật');
      }
      log(`hs1, hs2: sân khấu man-hinh-gv ${(await videoSanKhau(h, '#khung-chinh')).rong}px, đúng track màn hình gv1; cam gv1 ở dải bên`);
      await chup7m(p, 'gv-chia-se-man-hinh');
      await chup7m(h, 'hs-xem-man-hinh-gv');
      // (bản 7) Màn hình chia sẻ hiện TRỌN trong khung (không bị cắt đáy), khung nằm trên thanh nổi; nút ⛶ toàn màn hình.
      for (const [t, khung] of [[h, '#khung-chinh'], [p, '#noi-san-khau']]) {
        const r = await t.evaluate((sel) => {
          const k = document.querySelector(sel), v = k.querySelector('video'), td = document.querySelector('#thanh-duoi');
          const a = k.getBoundingClientRect(), b = v.getBoundingClientRect(), c = td.getBoundingClientRect();
          return { kTren: a.top, kDay: a.bottom, kTrai: a.left, kPhai: a.right, vTren: b.top, vDay: b.bottom, vTrai: b.left, vPhai: b.right, tdTren: c.top, fit: getComputedStyle(v).objectFit };
        }, khung);
        chac(r.fit === 'contain', `${khung}: object-fit ${r.fit}`);
        chac(r.vDay <= r.kDay + 1 && r.vTren >= r.kTren - 1 && r.vTrai >= r.kTrai - 1 && r.vPhai <= r.kPhai + 1, `${khung}: video tràn khung (bị cắt) ${JSON.stringify(r)}`);
        if (khung === '#khung-chinh') chac(r.kDay <= r.tdTren + 1, `${khung}: thanh nổi che đáy sân khấu ${JSON.stringify(r)}`);
      }
      // Chrome không giao diện có thể từ chối toàn màn hình: ghi lại phần tử được xin toàn màn hình.
      await h.evaluate(() => {
        const goc = Element.prototype.requestFullscreen;
        Element.prototype.requestFullscreen = function (...a) { window.__toanMan = this.id; return goc.apply(this, a).catch(() => {}); };
      });
      await h.click('#toan-man-hs');
      await h.waitForFunction(() => window.__toanMan === 'khung-chinh', null, { timeout: 5000 });
      await h.evaluate(() => (document.fullscreenElement ? document.exitFullscreen() : null));
      chac(await p.isVisible('#toan-man-san-khau'), 'sân khấu giáo viên thiếu nút ⛶');
      log('màn hình chia sẻ nằm trọn trong khung (hs + gv), ⛶ mở toàn màn hình');
      // Màn hình > bảng
      await p.click('#nut-bang');
      await p.waitForFunction(() => tt.bang?.hien);
      await ngu(1500);
      chac((await h.getAttribute('#khung-chinh', 'data-noi-dung')) === 'man-hinh-gv', 'bảng đè lên màn hình giáo viên: ' + await h.getAttribute('#khung-chinh', 'data-noi-dung'));
      chac((await p.getAttribute('#san-khau', 'data-noi-dung')) === 'man-hinh-gv', 'sân khấu gv: bảng đè màn hình');
      await p.click('#nut-man');
      for (const t of [hs1, hs2]) await t.page.waitForSelector('#khung-chinh[data-noi-dung="bang"] canvas', { timeout: 15000 });
      await p.waitForSelector('#san-khau[data-noi-dung="bang"]', { timeout: 10000 });
      log('bảng bật + đang chia sẻ → vẫn màn hình; dừng chia sẻ → bảng');
      await p.click('#nut-bang');
      for (const t of [hs1, hs2]) await t.page.waitForSelector('#khung-chinh[data-noi-dung="cam-gv"] video', { timeout: 15000 });
      chac(await h.isHidden('#o-cam-gv'), 'cam gv ở sân khấu mà ô cam bên vẫn hiện');
      for (const t of [hs1, hs2]) await chacVideoChay(t.page, '#khung-chinh[data-noi-dung="cam-gv"] video', t.ten + ' cam gv sau bảng');
      log('tắt bảng → cam-gv (ô cam bên ẩn), cam gv vẫn chạy');
    });

    // ---------- 26b. Dừng chia sẻ màn hình → cam giáo viên ở học sinh không đứng hình ----------
    await kichBan('26b', 'Gv chia sẻ rồi dừng chia sẻ màn hình → cam gv ở sân khấu học sinh vẫn chạy (không đứng hình)', async () => {
      await chuanBi('gv', 'hs1', 'hs2');
      const p = gv.page;
      if (!(await p.evaluate(() => typeof phongs !== 'undefined' && phongs.get('chinh')?.daNoi).catch(() => false))) {
        await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60 }]);
        await gvVao();
        for (const t of [hs1, hs2]) await hsVao(t);
      }
      await p.waitForFunction(() => !!minh.cam, null, { timeout: 15000 });
      const SK = '#khung-chinh[data-noi-dung="cam-gv"] video';
      for (const t of [hs1, hs2]) { await t.page.waitForSelector(SK, { timeout: 15000 }); await chacVideoChay(t.page, SK, t.ten + ' cam gv lúc đầu'); }
      for (let lan = 1; lan <= 2; lan++) {
        await p.click('#nut-man');
        for (const t of [hs1, hs2]) {
          await t.page.waitForFunction(() => document.querySelector('#khung-chinh[data-noi-dung="man-hinh-gv"] video')?.videoWidth > 0, null, { timeout: 20000 });
          await chacVideoChay(t.page, '#cam-gv', t.ten + ' ô cam gv lúc chia sẻ');
        }
        await ngu(1500);
        if (lan === 1) {
          // ⛶ toàn màn hình sân khấu rồi dừng chia sẻ → tự thoát, không đen. Chrome không giao diện từ chối toàn màn hình
          // thật nên giả Fullscreen API (requestFullscreen / fullscreenElement / exitFullscreen) trên trang người dạy.
          await p.evaluate(() => {
            window.__toanMan = null;
            Element.prototype.requestFullscreen = function () { window.__toanMan = this; return Promise.resolve(); };
            Object.defineProperty(document, 'fullscreenElement', { configurable: true, get: () => window.__toanMan });
            document.exitFullscreen = () => { window.__toanMan = null; return Promise.resolve(); };
          });
          await p.click('#toan-man-san-khau');
          await p.waitForFunction(() => document.fullscreenElement?.id === 'noi-san-khau', null, { timeout: 5000 });
          await p.click('#nut-man');
          await p.waitForFunction(() => !document.fullscreenElement, null, { timeout: 5000 })
            .catch(async () => { throw new Error('dừng chia sẻ mà sân khấu vẫn toàn màn hình: ' + await p.evaluate(() => document.fullscreenElement?.id)); });
          log('dừng chia sẻ lúc sân khấu đang toàn màn hình → tự thoát toàn màn hình');
        } else await p.click('#nut-man');
        await p.waitForFunction(() => !minh.man.length, null, { timeout: 10000 });
        for (const t of [hs1, hs2]) {
          await t.page.waitForSelector(SK, { timeout: 15000 });
          const kq = await chacVideoChay(t.page, SK, `${t.ten} cam gv sau lần dừng chia sẻ thứ ${lan}`);
          log(`${t.ten} lần ${lan}: cam gv sau khi dừng chia sẻ chạy ${kq.dau.khung}→${kq.sau.khung} khung, ${kq.sau.rong}px`);
        }
      }
    });

    // ---------- 27. Trình chiếu màn hình học sinh ----------
    await kichBan(27, 'Trình chiếu màn hình hs1 cho cả lớp, dừng → riêng tư lại; trình chiếu > màn hình gv; chia nhóm bỏ trình chiếu; 409', async () => {
      choPhep.push(/permission|not allowed|subscri|\b409\b/i);
      try {
        const p = gv.page;
        chac(await p.evaluate(() => !!phongs.get('chinh')?.daNoi), 'kịch bản 26 chưa để lớp mở');
        await nutThe(p, HS.hs1.ten, '📽 Trình chiếu').click();
        const idMan1 = await hs1.page.evaluate(() => manTrack.mediaStreamTrack.id);
        await hs2.page.waitForFunction(() => document.querySelector('#khung-chinh[data-noi-dung="trinh-chieu"] video')?.videoWidth > 0, null, { timeout: 20000 });
        const v2 = await videoSanKhau(hs2.page, '#khung-chinh');
        const nhan2 = await hs2.page.evaluate((d) => room.remoteParticipants.get(d)?.getTrackPublication('screen_share')?.track?.mediaStreamTrack.id, HS.hs1.danhTinh);
        chac(v2.id && v2.id === nhan2, 'sân khấu hs2 không phải màn hình hs1');
        chac((await hs2.page.textContent('#tt-trinh-chieu')) === '📽 Đang trình chiếu: ' + HS.hs1.ten, '#tt-trinh-chieu: ' + await hs2.page.textContent('#tt-trinh-chieu'));
        await hs1.page.waitForSelector('#dang-duoc-chieu:not([hidden])', { timeout: 10000 });
        chac((await videoSanKhau(hs1.page, '#khung-chinh[data-noi-dung="trinh-chieu"]'))?.id === idMan1, 'hs1 không thấy màn hình của mình trên sân khấu');
        await p.waitForFunction(() => document.querySelector('#san-khau[data-noi-dung="trinh-chieu"]:not([hidden]) video')?.videoWidth > 0, null, { timeout: 20000 });
        chac(await p.isVisible('#dung-trinh-chieu'), 'không có nút Dừng trình chiếu');
        await nutThe(p, HS.hs1.ten, '⏹ Dừng trình chiếu').waitFor({ timeout: 5000 });
        log(`hs2 sân khấu trinh-chieu ${v2.rong}px = màn hình hs1; hs1 thấy dải "đang được chiếu"; gv1 sân khấu trinh-chieu`);
        // Riêng tư phần còn lại
        const thuNhan = (page, d, nguon) => page.evaluate(async ([d, nguon]) => {
          const pub = room.remoteParticipants.get(d)?.getTrackPublication(nguon);
          if (!pub) return 'không có';
          pub.setSubscribed(true);
          await new Promise((r) => setTimeout(r, 3000));
          const kq = { quyen: pub.permissionStatus, coTrack: !!pub.track };
          pub.setSubscribed(false);
          return kq;
        }, [d, nguon]);
        for (const [d, nguon] of [[HS.hs1.danhTinh, 'camera'], [HS.hs3.danhTinh, 'screen_share']]) {
          const x = await thuNhan(hs2.page, d, nguon);
          chac(x.quyen === 'not_allowed' && !x.coTrack, `đang trình chiếu hs1: hs2 nhận được ${nguon} của ${d}: ${JSON.stringify(x)}`);
        }
        log('hs2 vẫn not_allowed với cam hs1 và màn hình hs3');
        // Trình chiếu > màn hình giáo viên
        await p.click('#nut-man');
        await hs2.page.waitForFunction(() => [...room.remoteParticipants.values()].some((x) => x.identity.startsWith('gv-') && x.getTrackPublication('screen_share')), null, { timeout: 15000 });
        await ngu(1500);
        chac((await hs2.page.getAttribute('#khung-chinh', 'data-noi-dung')) === 'trinh-chieu', 'màn hình gv đè trình chiếu');
        chac((await p.getAttribute('#san-khau', 'data-noi-dung')) === 'trinh-chieu', 'sân khấu gv: màn hình mình đè trình chiếu');
        await p.click('#nut-man');
        log('gv1 chia sẻ màn hình trong lúc trình chiếu → học sinh vẫn thấy trình chiếu');
        // Dừng trình chiếu
        await p.click('#dung-trinh-chieu');
        await hs2.page.waitForSelector('#khung-chinh[data-noi-dung="cam-gv"]', { timeout: 15000 });
        await hs1.page.waitForSelector('#dang-duoc-chieu', { state: 'hidden', timeout: 10000 });
        await ngu(1000);
        const sau = await thuNhan(hs2.page, HS.hs1.danhTinh, 'screen_share');
        chac(sau.quyen === 'not_allowed' && !sau.coTrack, 'dừng trình chiếu mà hs2 vẫn nhận màn hình hs1: ' + JSON.stringify(sau));
        log('Dừng trình chiếu → sân khấu hs2 về cam-gv, màn hình hs1 lại not_allowed');
        // Chia nhóm bỏ trình chiếu
        await nutThe(p, HS.hs1.ten, '📽 Trình chiếu').click();
        await p.waitForFunction(() => tt.trinhChieu?.danhTinh, null, { timeout: 10000 });
        await p.evaluate(([a, b]) => api(apiLop('/nhom'), { method: 'POST', body: { ds: [{ ten: 'Nhóm A', hocVien: [a] }, { ten: 'Nhóm B', hocVien: [b] }], phut: null } }), [HS.hs1.danhTinh, HS.hs2.danhTinh]);
        await p.waitForFunction(() => tt.nhom && !tt.trinhChieu, null, { timeout: 10000 });
        await hs1.page.waitForFunction(() => phien?.nhomSo === 1 && room?.state === 'connected', null, { timeout: 20000 });
        chac(await hs1.page.isHidden('#dang-duoc-chieu'), 'chia nhóm rồi mà hs1 vẫn "đang được chiếu"');
        await p.evaluate(() => api(apiLop('/nhom'), { method: 'DELETE' }));
        for (const t of [hs1, hs2]) await t.page.waitForFunction(() => phien?.nhomSo == null && room?.state === 'connected' && !/-n\d+$/.test(room.name), null, { timeout: 20000 });
        log('trình chiếu rồi chia nhóm → trinhChieu = null');
        // Học sinh không chia sẻ màn hình ở lớp chính → 409
        await hs3.page.click('#nut-roi');
        let r409 = null;
        for (const het = Date.now() + 10000; Date.now() < het; await ngu(700)) {
          r409 = await p.evaluate((d) => api(apiLop('/trinh-chieu'), { method: 'POST', body: { danhTinh: d } }).then(() => ({ st: 200 }), (e) => ({ st: e.status, loi: e.message })), HS.hs3.danhTinh);
          if (r409.st === 409) break;
          await p.evaluate(() => api(apiLop('/trinh-chieu'), { method: 'DELETE' })).catch(() => {});
        }
        chac(r409?.st === 409 && r409.loi === 'Học sinh này chưa chia sẻ màn hình ở lớp chính', 'trình chiếu học sinh không ở lớp: ' + JSON.stringify(r409));
        log('trình chiếu hs3 (đã rời lớp) → 409 "' + r409.loi + '"');
        await ketThucLopV3([hs1, hs2]);
      } finally { choPhep.pop(); }
    });

    // ---------- 28. Dạy thay ----------
    await kichBan(28, 'Dạy thay: gv2 thấy lớp, vào bằng giao diện giáo viên, điều khiển lớp; bỏ dạy thay → 404', async () => {
      await chuanBi('hs1');
      const [b] = await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60, giao_vien_thay: GV2 }]);
      const g2 = await moTrangDangNhap('gv2');
      try {
        const li = g2.page.locator(`#cac-lop li[data-lop="${LOP}"]`);
        await li.waitFor({ timeout: 10000 });
        await li.locator('.buoi', { hasText: 'Đang học · ' + nhanBuoi(b) }).waitFor({ timeout: 10000 });
        log('"Lớp của tôi" của gv2 có lớp, dòng "' + await li.locator('.buoi').textContent() + '"');
        await li.locator('a', { hasText: 'Vào lớp' }).click();
        await g2.page.waitForURL((u) => u.pathname === '/giao-vien.html');
        await g2.page.waitForSelector('#lop:not([hidden])', { timeout: 30000 });
        await hsVao(hs1);
        await the(g2.page, HS.hs1.ten).locator('.huy-hieu .ok', { hasText: 'Màn hình' }).waitFor({ timeout: 15000 });
        await moThem(g2.page);
        await g2.page.check('#khoa-mic');
        await dongThem(g2.page);
        await hs1.page.waitForFunction(() => { const n = document.querySelector('#nut-mic'); return n.disabled && n.textContent.includes('khoá'); }, null, { timeout: 10000 });
        await moThem(g2.page);
        await g2.page.uncheck('#khoa-mic');
        await dongThem(g2.page);
        await hs1.page.waitForFunction(() => !document.querySelector('#nut-mic').disabled, null, { timeout: 10000 });
        log('gv2 vào lớp bằng giao diện giáo viên, khoá / mở mic → hs1 làm theo');
        await ketThucLopV3([hs1], g2);
        // Buổi đang mở không phải buổi gv2 dạy thay (gv2 chỉ dạy thay buổi tối nay): vẫn thấy lớp nhưng /vao → 403.
        await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60 }, { bat_dau_sau_giay: 4 * 3600, thoi_luong: 60, giao_vien_thay: GV2 }]);
        await ngu(3500);
        const r403 = await g2.ctx.request.post(`/api/lop/${LOP}/vao`, { headers: CHONG_CSRF });
        chac(r403.status() === 403, 'gv2 vào buổi mình không dạy thay → ' + r403.status());
        log('gv2 vào buổi không phải buổi mình dạy thay → 403 "' + (await r403.json()).title + '"');
        await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60 }]);
        await ngu(3500);   // bộ thử: danh sách lớp giữ 3 giây
        const ds = await (await g2.ctx.request.get('/api/lop')).json();
        chac(!ds.some((l) => l.id === LOP), 'bỏ dạy thay mà gv2 vẫn thấy lớp');
        const r = await g2.ctx.request.post(`/api/lop/${LOP}/vao`, { headers: CHONG_CSRF });
        chac(r.status() === 404, 'bỏ dạy thay: gv2 /vao → ' + r.status());
        log('bỏ dạy thay → gv2 không còn lớp, /vao 404');
      } finally { await dongTrang(g2); }
    });

    // ---------- 29. Lỗi trang ----------
    await kichBan(29, 'Bản 3: không có lỗi trang / lỗi console (trừ lỗi cố ý 423 / 409 / 403 / 413)', async () => {
      const ds = loiTrang.slice(dauV3);
      chac(ds.length === 0, `${ds.length} lỗi: ` + ds.map((l) => `[${l.trang}] ${l.noiDung}`).join(' || ').slice(0, 1500));
    });

    await chayKichBanV4();
    await chayKichBanV5();

    // ======================================================================
    // Bản 4 + Bản 6 (docs/thiet-ke.md mục 32.4, 50.2): giám sát AI. Mọi mô hình chạy trong trình duyệt học sinh; máy chủ chỉ nhận
    // nhãn + số (JSON) và xin MỘT ảnh bằng chứng khi đã tạo cảnh báo. Không còn sidecar.
    // - hs1 chia sẻ "màn hình" là canvas vẽ trang giả (code / game / video, man-hinh-gia.mjs). Camera hs1 bị chặn thư viện MediaPipe
    //   (tat = thieu-thu-vien, bỏ luật camera) để trạng thái chỉ theo màn hình.
    // - Kịch bản cần nhãn có kiểm soát chặn /ai/man-hinh của trang (fulfill {xuLy:'bo-qua'}) rồi gửi mẫu JSON tay bằng cookie học sinh;
    //   kịch bản 32, 45 (và phần "nhẹ" của 48) dùng mô hình thật trên trang (BỎ QUA nếu chưa tải wwwroot/lib).
    // - hs2 dùng camera giả của Chrome (không có mặt) cho luật vắng mặt.
    // ======================================================================
    async function chayKichBanV4() {
      const dauV4 = loiTrang.length;
      const RE_MP = /mediapipe-tasks-vision/;
      const RE_ORT = /onnxruntime-web/;
      const coThuVienMp = fs.existsSync(path.join(path.dirname(new URL(import.meta.url).pathname), '../../src/CodeDream.HocOnline/wwwroot/lib/mediapipe-tasks-vision-1.2.2/vision_bundle.mjs'));
      const THU_AI = duLieu ? path.join(duLieu, 'nhan-dien') : null;
      const anhGia = {};                  // loai → data URL PNG
      const apiAi = (duoi = '') => `/api/lop/${LOP}/ai${duoi}`;
      const aiGv = async () => (await gv.ctx.request.get(apiAi())).json();
      const dongAi = async (k) => (await aiGv()).hocVien?.find((d) => d.danhTinh === HS[k].danhTinh) || null;
      let hsAi = null;                    // hs1 (trang màn hình giả)

      // ----- Hợp đồng mẫu màn hình (mục 43.1) -----
      const NHAN = ['code', 'hoc-code', 'tai-lieu', 'game', 'video', 'mang-xa-hoi', 'khac'];
      const HOC = ['code', 'hoc-code', 'tai-lieu'];
      const KHOA_MAU = ['maMau', 'tab', 'bac', 'lyDo', 'chuKyGiay', 'nhan', 'doTinCay', 'luat', 'xacSuat', 'tuKhoa', 'coOcr', 'doTre', 'moHinh'];
      const KHOA_CAM = ['tu', 'den', 'soMau', 'coMat', 'nhieuMat', 'nhinNgoai', 'nhamMat', 'soMauDienThoai', 'dienThoai', 'msTrungVi', 'tat',
        'bac', 'soMauMat', 'thieu'];
      // Danh sách từ được phép (cau-hinh.json bản chuẩn duy nhất ở wwwroot/nhan-dien/): tuKhoa + giaoDien.
      const TU_DUOC_PHEP = (() => {
        const f = path.join(path.dirname(new URL(import.meta.url).pathname), '../../src/CodeDream.HocOnline/wwwroot/nhan-dien/cau-hinh.json');
        try {
          const c = JSON.parse(fs.readFileSync(f, 'utf8'));
          return new Set([...Object.values(c.tuKhoa || {}), ...Object.values(c.giaoDien || {})].flat());
        } catch { return null; }
      })();
      const maMauMoi = () => randomBytes(8).toString('hex');
      // Mẫu JSON tay: nhãn `nhan` với độ tin `doTinCay`, xác suất còn lại chia đều (tổng = 1, 3 chữ số).
      function mauJson(nhan, { tuKhoa = [], doTinCay = 0.93, luat = 'tu-khoa', tab = 'hien', bac = 'day-du', lyDo = null, chuKyGiay = 3 } = {}) {
        const maMau = maMauMoi();
        if (bac === 'tat') {
          return { maMau, tab, bac, lyDo, chuKyGiay, nhan: null, doTinCay: null, luat: null, xacSuat: null, tuKhoa: [], coOcr: false,
            doTre: { anhMs: 0, ocrMs: 0, tongMs: 0 }, moHinh: 'mobileclip-s0-fp16+ppocrv4-det544' };   // như giam-sat-ai.js thanMau
        }
        const conLai = Math.floor(((1 - doTinCay) / 6) * 1000) / 1000;
        const xacSuat = Object.fromEntries(NHAN.map((n) => [n, n === nhan ? 0 : conLai]));
        xacSuat[nhan] = Math.round((1 - conLai * 6) * 1000) / 1000;
        return { maMau, tab, bac, lyDo, chuKyGiay, nhan, doTinCay, luat, xacSuat, tuKhoa, coOcr: tuKhoa.length > 0,
          doTre: { anhMs: 800, ocrMs: tuKhoa.length ? 6000 : 0, tongMs: tuKhoa.length ? 6900 : 820 }, moHinh: 'mobileclip-s0-fp16+ppocrv4-det544' };
      }
      const MAU = {
        code: (o) => mauJson('code', { tuKhoa: ['visualstudiocode'].filter((t) => !TU_DUOC_PHEP || TU_DUOC_PHEP.has(t)), luat: 'clip', ...o }),
        game: (o) => mauJson('game', { tuKhoa: ['roblox'], ...o }),
        video: (o) => mauJson('video', { tuKhoa: ['youtube'], ...o }),
      };
      // Gửi mẫu JSON tay bằng cookie của học sinh (cách mẫu trước ≥ 1,7 s: 429 khi sớm hơn 0,5 × ChuKyManHinhGiay = 1,5 s).
      const lanGuiCuoi = new Map();
      async function guiMau(t, mau) {
        const cho = (lanGuiCuoi.get(t) || 0) + 1700 - Date.now();
        if (cho > 0) await ngu(cho);
        lanGuiCuoi.set(t, Date.now());
        const r = await t.ctx.request.post(apiAi('/man-hinh'), { headers: { ...CHONG_CSRF, 'Content-Type': 'application/json' }, data: JSON.stringify(mau) });
        let kq = null;
        try { kq = await r.json(); } catch { /* không phải JSON */ }
        return { ma: r.status(), kq, maMau: mau.maMau };
      }
      // Ảnh JPEG nhỏ vẽ bằng canvas (trên trang người dạy, không tải gì từ mạng).
      async function jpegNho(rong = 320, cao = 180) {
        const b64 = await gv.page.evaluate(async ([w, h]) => {
          const c = new OffscreenCanvas(w, h), x = c.getContext('2d');
          x.fillStyle = '#4aa8ff'; x.fillRect(0, 0, w, h); x.fillStyle = '#e53935'; x.fillRect(w / 4, h / 4, w / 2, h / 2);
          const b = new Uint8Array(await (await c.convertToBlob({ type: 'image/jpeg', quality: 0.8 })).arrayBuffer());
          let s = ''; for (const v of b) s += String.fromCharCode(v);
          return btoa(s);
        }, [rong, cao]);
        return Buffer.from(b64, 'base64');
      }
      const guiAnh = (t, maMau, body) => t.ctx.request.post(apiAi(`/man-hinh/${maMau}/anh`),
        { headers: { ...CHONG_CSRF, 'Content-Type': 'image/jpeg' }, data: body });

      // Rộng ảnh JPEG (đọc đoạn SOF).
      function rongJpeg(b) {
        for (let i = 2; i + 9 < b.length;) {
          if (b[i] !== 0xFF) return null;
          const m = b[i + 1], dai = b.readUInt16BE(i + 2);
          if (m >= 0xC0 && m <= 0xC3) return b.readUInt16BE(i + 7);
          i += 2 + dai;
        }
        return null;
      }

      // ----- Chặn / ghi mẫu màn hình của trang học sinh -----
      // cheDo theo trang: 'chan' (fulfill {xuLy:'bo-qua', canAnh:false}, máy chủ không nhận), 'qua' (gửi thật),
      // 'sua' (gửi thật; mẫu có nhãn đầu tiên được sửa phản hồi thành canAnh:true rồi về 'qua').
      const mauTrang = new Map();         // t → [{ luc, json, kieu, kichThuoc, ma, kq, canAnh }]
      const anhTrang = new Map();         // t → [{ luc, maMau, kieu, rong, dau, kichThuoc }]
      const cheDo = new Map();            // t → 'chan' | 'qua' | 'sua'
      const dsMau = (t) => mauTrang.get(t) || [];
      async function ghiManTrang(t, cd = 'chan') {
        cheDo.set(t, cd);
        if (mauTrang.has(t)) return;
        mauTrang.set(t, []); anhTrang.set(t, []);
        await t.ctx.route('**/ai/man-hinh', async (r) => {
          if (r.request().method() !== 'POST') return r.continue();
          const tho = r.request().postData() || '';
          let json = null;
          try { json = JSON.parse(tho); } catch { /* sai dạng: kiểm ở kịch bản */ }
          const muc = { luc: Date.now(), json, kieu: r.request().headers()['content-type'] || '', kichThuoc: Buffer.byteLength(tho), ma: null, kq: null };
          dsMau(t).push(muc);
          const cd2 = cheDo.get(t);
          if (cd2 === 'chan') {
            muc.ma = 200; muc.kq = { xuLy: 'bo-qua', canAnh: false };
            return r.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify(muc.kq) });
          }
          try {
            const tl = await r.fetch();
            muc.ma = tl.status();
            let kq = null;
            try { kq = await tl.json(); } catch { /* không phải JSON */ }
            if (cd2 === 'sua' && tl.status() === 200 && json?.bac !== 'tat' && json?.nhan) {
              cheDo.set(t, 'qua');
              muc.suaCanAnh = true;
              kq = { ...(kq || { xuLy: 'da-nhan' }), canAnh: true };
              muc.kq = kq;
              return r.fulfill({ response: tl, body: JSON.stringify(kq), contentType: 'application/json' });
            }
            muc.kq = kq;
            await r.fulfill({ response: tl });
          } catch { await r.abort().catch(() => {}); }
        });
        await t.ctx.route('**/ai/man-hinh/*/anh', async (r) => {
          const body = r.request().postDataBuffer() || Buffer.alloc(0);
          const maMau = new URL(r.request().url()).pathname.split('/').at(-2);
          anhTrang.get(t).push({ luc: Date.now(), maMau, kieu: r.request().headers()['content-type'] || '', rong: rongJpeg(body),
            dau: body.subarray(0, 3).toString('hex'), kichThuoc: body.length });
          // Ảnh xin bằng phản hồi bị sửa (kịch bản 45): máy chủ không chờ ảnh này → bộ thử tự trả 200 (tránh 404 trên console).
          const sua = dsMau(t).some((m) => m.suaCanAnh && m.json?.maMau === maMau);
          if (sua || cheDo.get(t) === 'chan') return r.fulfill({ status: 200, contentType: 'application/json', body: '{"canhBao":[]}' });
          return r.continue();
        });
      }

      async function datManHinh(loai) {
        anhGia[loai] ??= await chupManHinhGia(browser, loai);
        await hsAi.page.evaluate((u) => window.__manGia.dat(u), anhGia[loai]);
      }
      // hs1: context mới có màn hình giả; chặn thư viện MediaPipe (camera hs1 báo thieu-thu-vien).
      async function moHsAi() {
        if (hs1) await dongTrang(hs1);
        hs1 = null;
        const t = await moTrang('hs1', { manGia: true, choPhepRieng: [RE_MP, /Failed to fetch dynamically imported module/] });
        await t.ctx.route('**/lib/mediapipe-tasks-vision-1.2.2/**', (r) => r.fulfill({ status: 404, body: 'không có (bộ thử)' }));
        await ghiManTrang(t, 'chan');
        await t.page.goto('/dang-nhap.html');
        await dangNhap(t.page, 'hs1');
        await t.page.waitForURL((u) => u.pathname === '/');
        hs1 = hsAi = t;
        return t;
      }
      async function doiDk(dk, moTa, ms = 30000, buoc = 500) {
        let cuoi;
        for (const het = Date.now() + ms; Date.now() < het; await ngu(buoc)) { cuoi = await dk(); if (cuoi) return cuoi; }
        throw new Error(`hết ${ms / 1000} giây mà chưa ${moTa}`);
      }
      const huyHieu = (k) => the(gv.page, HS[k].ten).locator('.ai-nhan');
      async function doiHuyHieu(k, trangThai, ms = 30000) {
        try { await the(gv.page, HS[k].ten).locator(`.ai-nhan[data-trang-thai="${trangThai}"]`).waitFor({ timeout: ms }); }
        catch {
          const d = await dongAi(k).catch(() => null);
          throw new Error(`thẻ ${k} không thành "${trangThai}" (huy hiệu: ${await huyHieu(k).getAttribute('data-trang-thai').catch(() => '-')}, `
            + `GET /ai: ${JSON.stringify({ trangThai: d?.trangThai, manHinh: d?.manHinh, cam: d?.cam, may: d?.may })})`);
        }
      }
      const canhBaoLi = (sel = '') => gv.page.locator(`#ai-ds li.ai-canh-bao${sel}`);
      const tinAi = (sel = '') => gv.page.locator(`#ds-tin li.tin.tin-ai${sel}`);
      async function moBenAi() {
        await gv.page.click('.tab-ben button[data-ben="ai"]');
        await gv.page.waitForSelector('#ben-ai:not([hidden])');
      }
      async function moBenChat() {
        await gv.page.click('.tab-ben button[data-ben="chat"]');
        await gv.page.waitForSelector('#ben-chat:not([hidden])');
      }
      async function datCongTac(id, bat) {
        await moBangAi(gv.page);
        const o = gv.page.locator('#' + id);
        if ((await o.isChecked()) !== bat) {
          const doiPut = gv.page.waitForResponse((r) => r.url().endsWith('/ai/cai-dat') && r.request().method() === 'PUT');
          if (bat) await o.check(); else await o.uncheck();
          chac((await doiPut).ok(), `PUT /ai/cai-dat ${id}=${bat} lỗi`);
        }
        await dongBangAi(gv.page);
      }
      // Gửi mẫu `loai` (JSON tay) của học sinh t tới khi có cảnh báo mới loại `loaiCb` của học sinh k. Trả { canhBao, mau: [kết quả guiMau] }.
      async function taoCanhBao(t, k, { mau = MAU.game, loaiCb = 'man-hinh-choi', ms = 40000 } = {}) {
        const truoc = new Set((await aiGv()).canhBao.map((c) => c.id));
        const daGui = [];
        for (const het = Date.now() + ms; Date.now() < het;) {
          const g = await guiMau(t, mau());
          daGui.push(g);
          chac(g.ma === 200, `mẫu ${k} → ${g.ma} ${JSON.stringify(g.kq)}`);
          const cb = (await aiGv()).canhBao.find((c) => !truoc.has(c.id) && c.danhTinh === HS[k].danhTinh && c.loai === loaiCb);
          if (cb) return { canhBao: cb, mau: daGui };
        }
        throw new Error(`hết ${ms / 1000} giây mà ${k} chưa có cảnh báo ${loaiCb} (đã gửi ${daGui.length} mẫu)`);
      }
      const manifest = () => {
        const f = path.join(THU_AI, 'nhan', 'manifest.jsonl');
        return fs.existsSync(f) ? fs.readFileSync(f, 'utf8').split('\n').filter(Boolean).map((d) => JSON.parse(d)) : [];
      };
      const mauNhan = (nhan) => { const d = path.join(THU_AI, 'nhan', nhan); return fs.existsSync(d) ? fs.readdirSync(d) : []; };
      // Mẫu trang gửi đúng hợp đồng 43.1: JSON ≤ 4096 B, khoá ⊆ danh sách, không có chữ OCR, tuKhoa ⊆ cau-hinh.json.
      function kiemMauTrang(m) {
        const j = m.json;
        chac(j && /application\/json/.test(m.kieu), 'mẫu trang không phải JSON: ' + m.kieu);
        chac(m.kichThuoc <= 4096, 'mẫu trang ' + m.kichThuoc + ' B > 4096');
        const la = Object.keys(j).filter((k) => !KHOA_MAU.includes(k));
        chac(la.length === 0, 'mẫu trang có trường lạ (có thể là chữ OCR): ' + la.join(', '));
        chac(/^[0-9a-f]{16}$/.test(j.maMau), 'maMau sai dạng: ' + j.maMau);
        chac(['day-du', 'nhe', 'tat'].includes(j.bac), 'bac: ' + j.bac);
        chac(Array.isArray(j.tuKhoa) && j.tuKhoa.length <= 5, 'tuKhoa: ' + JSON.stringify(j.tuKhoa));
        if (TU_DUOC_PHEP) chac(j.tuKhoa.every((x) => TU_DUOC_PHEP.has(x)), 'tuKhoa ngoài cau-hinh.json: ' + JSON.stringify(j.tuKhoa));
      }
      let canhBaoGame = null;
      const tenHs = (k) => HS[k].ten;

      // ---------- 30. (v7) Mặc định bật; nút "AI" ----------
      await kichBan(30, '(v7) Lớp chưa cài đặt → giám sát AI tự bật, học sinh thấy thông báo; nút "AI" xanh, bảng AI có 3 công tắc (không còn ở menu ⋯); người dạy tắt → hết thông báo, không gửi mẫu, POST tay → 409', async () => {
        choPhep.push(/\b409\b/);
        try {
          log(coMoHinh ? 'có mô hình AI màn hình (wwwroot/lib)' : 'CHƯA tải mô hình AI màn hình: kịch bản 32, 45 sẽ BỎ QUA');
          await moHsAi();
          await chuanBi('gv', 'hs2');
          await ghiManTrang(hs2, 'chan');
          await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60 }]);
          await gvVao();
          await khongTuGhi();
          await hsVao(hs1);
          await datManHinh('code');   // sau khi vào trang lớp (canvas thuộc từng trang)
          const ttAi = await hs1.page.evaluate(() => tt.ai);
          chac(ttAi && ttAi.giamSat === true, 'tt.ai của học sinh (phải tự bật): ' + JSON.stringify(ttAi));
          chac(!('baoChat' in ttAi), 'metadata học sinh có baoChat: ' + JSON.stringify(ttAi));
          await hs1.page.waitForSelector('#dai-ai:not([hidden])', { timeout: 10000 });
          const chuDai = await hs1.page.textContent('#dai-ai');
          chac(/Lớp có bật giám sát AI/.test(chuDai), 'chữ #dai-ai sai: ' + chuDai);
          const ch = await (await hs1.ctx.request.get(apiAi('/cau-hinh'))).json();
          chac(ch.bat === true, '/ai/cau-hinh: ' + JSON.stringify(ch));
          // Nút "AI" trên thanh nổi: hiện, xanh (đang giám sát); menu ⋯ không còn công tắc AI.
          await gv.page.waitForSelector('#nut-ai.bat', { timeout: 10000 });
          chac(await gv.page.getAttribute('#nut-ai', 'aria-label') === 'AI', 'aria-label #nut-ai: ' + await gv.page.getAttribute('#nut-ai', 'aria-label'));
          await moThem(gv.page);
          chac(await gv.page.locator('#menu-them input[id^="ai-"]').count() === 0, 'menu ⋯ vẫn còn công tắc AI');
          await dongThem(gv.page);
          await moBangAi(gv.page);
          chac(await gv.page.isVisible('#ai-giam-sat') && await gv.page.isChecked('#ai-giam-sat'), 'bảng AI: "Giám sát AI" phải hiện và bật sẵn');
          chac(await gv.page.isVisible('#ai-lam-game') && !(await gv.page.isChecked('#ai-lam-game')), 'bảng AI: "Lớp học làm game" phải hiện và tắt');
          chac(await gv.page.isEnabled('#ai-bao-chat') && await gv.page.isChecked('#ai-bao-chat'), 'bảng AI: "Báo cảnh báo AI vào chat" phải bật sẵn, mở khoá');
          const ttNut = await gv.page.textContent('#ai-tinh-trang-nut');
          chac(/Đang giám sát/.test(ttNut), 'dòng tình trạng trong bảng AI: ' + ttNut);
          await gv.page.keyboard.press('Escape');
          chac(await gv.page.isHidden('#menu-ai'), 'Escape không đóng bảng AI');
          await moBangAi(gv.page);
          await moThem(gv.page);   // mở menu ⋯ (bấm ngoài bảng AI) → bảng AI đóng
          chac(await gv.page.isHidden('#menu-ai') && await gv.page.isVisible('#menu-them'), 'mở menu ⋯ mà bảng AI không đóng');
          await dongThem(gv.page);
          // Bàn phím (Enter không có pointerdown): mở bảng AI rồi mở menu ⋯ → chỉ còn menu ⋯; Escape → focus về nút ⋯.
          await gv.page.focus('#nut-ai');
          await gv.page.keyboard.press('Enter');
          chac(await gv.page.isVisible('#menu-ai'), 'Enter trên #nut-ai không mở bảng AI');
          await gv.page.focus('#nut-them');
          await gv.page.keyboard.press('Enter');
          chac(await gv.page.isHidden('#menu-ai') && await gv.page.isVisible('#menu-them'), 'mở menu ⋯ bằng bàn phím mà bảng AI không đóng');
          await gv.page.keyboard.press('Escape');
          chac(await gv.page.isHidden('#menu-them') && await gv.page.evaluate(() => document.activeElement?.id) === 'nut-them',
            'Escape phải đóng menu ⋯ và trả focus về nút ⋯');
          await gv.page.focus('#nut-them');
          await gv.page.keyboard.press('Enter');
          await gv.page.focus('#nut-ai');
          await gv.page.keyboard.press('Enter');
          chac(await gv.page.isHidden('#menu-them') && await gv.page.isVisible('#menu-ai'), 'mở bảng AI bằng bàn phím mà menu ⋯ không đóng');
          await gv.page.keyboard.press('Escape');
          await chup7m(gv.page, 'ai-nut', '#thanh-duoi');
          await moBangAi(gv.page);
          await chup7m(gv.page, 'ai-bang');
          await dongBangAi(gv.page);
          // Màn hẹp (~390 px): nút "AI" không bị dồn vào menu ⋯, bảng AI nằm gọn trong màn hình.
          const coCu = gv.page.viewportSize();
          try {
            await gv.page.setViewportSize({ width: 390, height: 844 });
            await ngu(500);
            chac(await gv.page.isVisible('#nut-ai') && !(await gv.page.locator('#menu-them #nut-ai').count()), 'màn hẹp: #nut-ai bị ẩn / bị dồn vào menu ⋯');
            await chup7m(gv.page, 'ai-nut-hep');
            await moBangAi(gv.page);
            const r = await gv.page.locator('#menu-ai').boundingBox();
            chac(r && r.x >= 0 && r.x + r.width <= 390, 'màn hẹp: bảng AI tràn ra ngoài: ' + JSON.stringify(r));
            await chup7m(gv.page, 'ai-bang-hep');
            await dongBangAi(gv.page);
          } finally { if (coCu) await gv.page.setViewportSize(coCu); }
          // Người dạy tắt → học sinh hết thông báo, ngừng gửi mẫu, POST tay → 409.
          await datCongTac('ai-giam-sat', false);
          await gv.page.waitForSelector('#nut-ai:not(.bat)', { timeout: 5000 });
          await hs1.page.waitForSelector('#dai-ai', { state: 'hidden', timeout: 10000 });
          await moBangAi(gv.page);
          chac(await gv.page.isDisabled('#ai-bao-chat'), '#ai-bao-chat không bị khoá khi tắt giám sát');
          chac(/đang tắt/.test(await gv.page.textContent('#ai-tinh-trang-nut')), 'tình trạng bảng AI khi tắt: ' + await gv.page.textContent('#ai-tinh-trang-nut'));
          await dongBangAi(gv.page);
          await ngu(1000);
          const dau = dsMau(hs1).length;
          await ngu(7000);
          chac(dsMau(hs1).length === dau, `lớp tắt mà trang hs1 vẫn gửi ${dsMau(hs1).length - dau} mẫu`);
          const g = await guiMau(hs1, MAU.code());
          chac(g.ma === 409, 'POST /ai/man-hinh (JSON) khi lớp tắt → ' + g.ma);
          log('tự bật: tt.ai.giamSat = true (không có baoChat), #dai-ai hiện, #nut-ai xanh, 3 công tắc trong #menu-ai; tắt → #dai-ai ẩn, 7 giây không gửi mẫu, POST tay → 409');
        } finally { choPhep.pop(); }
      });

      // ---------- 31. Bật → thông báo; mẫu JSON đúng hợp đồng ----------
      await kichBan(31, 'Người dạy bật lại "Giám sát AI" → học sinh thấy thông báo mới (trong lớp + phòng chờ); trang gửi mẫu JSON (không chữ OCR)', async () => {
        await datCongTac('ai-giam-sat', true);
        await moBangAi(gv.page);
        chac(await gv.page.isEnabled('#ai-bao-chat') && await gv.page.isChecked('#ai-bao-chat'), '#ai-bao-chat phải bật sẵn và mở khoá khi giám sát');
        await dongBangAi(gv.page);
        await hs1.page.waitForSelector('#dai-ai:not([hidden])', { timeout: 10000 });
        const chuDai = await hs1.page.textContent('#dai-ai');
        chac(/Lớp có bật giám sát AI \(camera và màn hình\)/.test(chuDai) && /AI chạy ngay trên máy của bạn/.test(chuDai), 'chữ #dai-ai sai: ' + chuDai);
        await hs2.page.goto(urlLop);
        await hs2.page.waitForURL((u) => u.pathname === '/hoc-vien.html');
        await hs2.page.waitForSelector('#bao-ai:not([hidden])', { timeout: 10000 });
        const chuBao = await hs2.page.textContent('#bao-ai');
        chac(/Lớp có bật giám sát AI \(camera và màn hình\)/.test(chuBao), 'chữ #bao-ai sai: ' + chuBao);
        chac(/AI chạy ngay trên máy của bạn/.test(chuBao) && /hình camera và màn hình không được gửi đi/.test(chuBao)
          && /Thầy cô là người xem và quyết định/.test(chuBao), 'chữ #bao-ai thiếu lời riêng tư bản 6: ' + chuBao);
        log('hs1 trong lớp thấy #dai-ai, hs2 ở phòng chờ thấy #bao-ai (chữ bản 6)');
        const dau = dsMau(hs1).length;
        // Lần đầu trang chờ ngẫu nhiên 0–30 s rồi mới tải; trong lúc tải gửi mẫu `tat / dang-tai` mỗi ChuKyNheGiay (6 s).
        await doiDk(() => dsMau(hs1).length - dau >= 2, 'hs1 gửi 2 mẫu màn hình', 50000);
        const ds = dsMau(hs1).slice(dau);
        for (const m of ds) kiemMauTrang(m);
        chac(!(await hs1.page.evaluate(() => performance.getEntriesByType('resource').some((r) => /\/ai\/man-hinh\/[^/]+\/anh/.test(r.name)))),
          'trang hs1 đã gửi ảnh /anh khi máy chủ chưa xin');
        log(`hs1 gửi ${ds.length} mẫu JSON (${ds.map((m) => `${m.json.bac}${m.json.lyDo ? '/' + m.json.lyDo : ''} ${m.json.nhan ?? '-'} ${m.kichThuoc} B`).join(', ')})`);
      });

      // ---------- 32. Mô hình thật trên trang: màn hình code → học, không ảnh ----------
      await kichBan(32, 'Mô hình thật trên máy hs1: màn hình VS Code giả → nhãn học, thẻ "Đang học"; không gửi ảnh nào', async () => {
        if (!coMoHinh) { log('BỎ QUA: chưa tải mô hình AI màn hình (node hoc-online/nhan-dien-web/tai-mo-hinh.mjs)'); return; }
        // (v7) Giám sát tự bật từ các kịch bản trước → trong 24 giờ có thể đã có cảnh báo cũ: chỉ xét cảnh báo mới.
        const cbCu = new Set((await aiGv()).canhBao.map((c) => c.id));
        await datManHinh('code');
        cheDo.set(hs1, 'qua');
        const dauAnh = anhTrang.get(hs1).length;
        const t0 = Date.now();
        const m = await doiDk(() => dsMau(hs1).find((x) => x.luc >= t0 && x.json?.bac !== 'tat' && x.json?.nhan && x.ma === 200),
          'trang hs1 gửi mẫu có nhãn (mô hình đã nạp)', 120000, 1000);
        kiemMauTrang(m);
        chac(HOC.includes(m.json.nhan), 'màn hình code mà nhãn: ' + JSON.stringify({ nhan: m.json.nhan, luat: m.json.luat, xacSuat: m.json.xacSuat }));
        log(`mẫu đầu có nhãn sau ${((m.luc - t0) / 1000).toFixed(1)} s: ${m.json.nhan} ${m.json.doTinCay} (${m.json.luat}, bậc ${m.json.bac}, ${m.json.moHinh}, ${m.json.doTre?.tongMs} ms)`);
        await doiHuyHieu('hs1', 'hoc', 30000);
        const d = await dongAi('hs1');
        chac(HOC.includes(d.manHinh?.nhan), 'nhãn màn hình máy chủ: ' + JSON.stringify(d.manHinh));
        await the(gv.page, tenHs('hs1')).locator('.ai-dai span[data-trang-thai="hoc"]').first().waitFor({ timeout: 5000 });
        const choiMoi = (await aiGv()).canhBao.filter((c) => !cbCu.has(c.id) && c.danhTinh === HS.hs1.danhTinh && c.loai === 'man-hinh-choi');
        chac(choiMoi.length === 0, 'có cảnh báo chơi khi đang code: ' + JSON.stringify(choiMoi.map((c) => c.lyDo)));
        chac(anhTrang.get(hs1).length === dauAnh, 'đang học mà trang hs1 gửi ảnh /anh');
        log(`hs1 → hoc (máy chủ: ${d.manHinh.nhan} ${Math.round(d.manHinh.doTinCay * 100)}%), không có yêu cầu /anh`);
      });

      // ---------- 33. Hai mẫu game → cảnh báo, xin ảnh đúng mẫu thứ 2 ----------
      await kichBan(33, '2 mẫu "game" → mẫu 2 canAnh; cảnh báo "Đang chờ ảnh…" rồi có ảnh; hs1 403; upload lần 2 / maMau lạ → 404', async () => {
        choPhep.push(/\b403\b/);
        try {
          cheDo.set(hs1, 'chan');
          await moBenAi();
          await ngu(2500);   // mẫu trang đang bay (kịch bản 32 gửi thật) không làm mẫu tay bị 429
          const truoc = new Set((await aiGv()).canhBao.map((c) => c.id));
          const g1 = await guiMau(hs1, MAU.game());
          const g2 = await guiMau(hs1, MAU.game());
          chac(g1.ma === 200 && g2.ma === 200, `mẫu game → ${g1.ma}, ${g2.ma}`);
          chac(g1.kq?.canAnh === false, 'mẫu 1 phải canAnh false: ' + JSON.stringify(g1.kq));
          chac(g2.kq?.canAnh === true, 'mẫu 2 (bật cảnh báo) phải canAnh true: ' + JSON.stringify(g2.kq));
          chac(!('nhan' in (g2.kq || {})), 'phản hồi trả nhãn cho học sinh: ' + JSON.stringify(g2.kq));
          const li = canhBaoLi('[data-loai="man-hinh-choi"]').first();
          await li.waitFor({ timeout: 5000 });
          const id = await li.getAttribute('data-id');
          chac(!truoc.has(id), 'cảnh báo không mới');
          await li.locator('span.ai-cho-anh', { hasText: 'Đang chờ ảnh…' }).waitFor({ timeout: 3000 });
          // Mẫu còn hiệu lực 2 × chuKyGiay (6 s): kiểm thẻ đỏ ngay.
          await doiHuyHieu('hs1', 'choi', 4000);
          chac(await the(gv.page, tenHs('hs1')).evaluate((e) => e.classList.contains('ai-choi')), 'thẻ hs1 không có lớp ai-choi');
          const c0 = (await aiGv()).canhBao.find((c) => c.id === id);
          chac(c0?.choAnh === true && c0.anh == null, 'cảnh báo trước khi có ảnh: ' + JSON.stringify(c0));
          log(`cảnh báo "${await li.locator('.ai-ly-do').textContent()}" hiện ngay với "Đang chờ ảnh…"`);
          const jpg = await jpegNho();
          const rAnh = await guiAnh(hs1, g2.maMau, jpg);
          chac(rAnh.status() === 200, 'upload ảnh bằng chứng → ' + rAnh.status());
          const kqAnh = await rAnh.json();
          chac(Array.isArray(kqAnh.canhBao) && kqAnh.canhBao.includes(id), 'phản hồi upload: ' + JSON.stringify(kqAnh));
          await gv.page.waitForFunction((id) => document.querySelector(`li.ai-canh-bao[data-id="${id}"] img.ai-anh`)?.naturalWidth > 0, id, { timeout: 10000 });
          canhBaoGame = (await aiGv()).canhBao.find((c) => c.id === id);
          chac(canhBaoGame?.nhan === 'game' && canhBaoGame.anh && canhBaoGame.choAnh === false, 'cảnh báo sau ảnh: ' + JSON.stringify(canhBaoGame));
          const rTai = await gv.ctx.request.get(apiAi('/anh/' + canhBaoGame.anh));
          chac(rTai.status() === 200 && rTai.headers()['content-type'] === 'image/jpeg', 'gv tải ảnh: ' + rTai.status() + ' ' + rTai.headers()['content-type']);
          if (THU_AI) chac(fs.existsSync(path.join(THU_AI, 'bang-chung', LOP.replaceAll('-', ''), canhBaoGame.anh)), 'không có file bằng chứng trên đĩa');
          log('upload → 200 {canhBao:[id]}, thẻ cảnh báo thay "Đang chờ ảnh…" bằng ảnh (gv tải 200 image/jpeg)');
          const r2 = await guiAnh(hs1, g2.maMau, jpg);
          const r3 = await guiAnh(hs1, maMauMoi(), jpg);
          const r4 = await guiAnh(hs1, g1.maMau, jpg);
          chac(r2.status() === 404 && r3.status() === 404 && r4.status() === 404, `upload lần 2 ${r2.status()}, maMau lạ ${r3.status()}, mẫu không xin ${r4.status()} (phải 404)`);
          for (const [duoi, ten] of [['/anh/' + canhBaoGame.anh, 'ảnh bằng chứng'], ['', 'GET /ai'], [`/canh-bao/${id}/danh-gia`, 'đánh giá']]) {
            const r = duoi.includes('danh-gia')
              ? await hs1.ctx.request.post(apiAi(duoi), { headers: CHONG_CSRF, data: { dung: true } })
              : await hs1.ctx.request.get(apiAi(duoi));
            chac(r.status() === 403, `hs1 ${ten} → ${r.status()}`);
          }
          const rCd = await hs1.ctx.request.put(apiAi('/cai-dat'), { headers: CHONG_CSRF, data: { baoChat: false } });
          chac(rCd.status() === 403, 'hs1 PUT /ai/cai-dat → ' + rCd.status());
          log('upload lần 2 / maMau lạ / mẫu không xin → 404; thẻ hs1 đỏ; hs1: ảnh / GET /ai / đánh giá / cài đặt → 403');
        } finally { choPhep.pop(); }
      });

      // ---------- 34. Đúng / Sai ----------
      await kichBan(34, 'Đúng / Sai → lưu mẫu có nhãn (nhan/{nhãn}/) + manifest (có moHinh); sửa thành Sai → chuyển thư mục', async () => {
        chac(canhBaoGame, 'không có cảnh báo trò chơi từ kịch bản 33');
        chac(THU_AI, 'cần thư mục dữ liệu của bộ thử (chay.mjs tự bật máy chủ)');
        await moBenAi();
        const li = canhBaoLi(`[data-id="${canhBaoGame.id}"]`);
        const tenMau = `${LOP.replaceAll('-', '')}-${canhBaoGame.id}.jpg`;
        const dau = manifest().length;
        await li.locator('button.ai-dung').click();
        await li.locator('.ai-da-danh-gia').waitFor({ timeout: 10000 });
        await doiDk(() => mauNhan('game').includes(tenMau), 'có nhan/game/' + tenMau, 5000, 200);
        let m = manifest().slice(dau);
        chac(m.length === 1 && m[0].dung === true && m[0].nhan === 'game' && m[0].tep === `game/${tenMau}` && !('hoTen' in m[0]),
          'manifest sau Đúng: ' + JSON.stringify(m));
        chac('moHinh' in m[0], 'manifest thiếu moHinh: ' + JSON.stringify(m[0]));
        log(`Đúng → nhan/game/${tenMau}, manifest ${JSON.stringify({ nhan: m[0].nhan, nhanAi: m[0].nhanAi, luat: m[0].luat, moHinh: m[0].moHinh, dung: m[0].dung })}`);
        await li.locator('.ai-da-danh-gia').click();
        await li.locator('button.ai-sai').click();
        await li.locator('select.ai-nhan-dung').selectOption('code');
        await li.locator('button.ai-luu').click();
        await doiDk(async () => /Sai/.test(await li.locator('.ai-da-danh-gia').textContent().catch(() => '')), 'hiện "✗ Sai"', 10000, 200);
        await doiDk(() => mauNhan('code').includes(tenMau) && !mauNhan('game').includes(tenMau), 'mẫu chuyển sang nhan/code/', 5000, 200);
        m = manifest().slice(dau);
        chac(m.length === 2 && m[1].dung === false && m[1].nhan === 'code' && m[1].nhanAi === 'game', 'manifest sau Sai: ' + JSON.stringify(m[1]));
        log(`Sai → "${(await li.locator('.ai-da-danh-gia').textContent()).trim()}", mẫu chuyển sang nhan/code/, manifest thêm dòng`);
      });

      // ---------- 35. Lớp học làm game ----------
      await kichBan(35, '"Lớp học làm game": trò chơi không bị báo (trạng thái học); xem video vẫn báo', async () => {
        await datCongTac('ai-lam-game', true);
        await gv.page.waitForFunction(() => /lớp làm game/.test(document.querySelector('#ai-tinh-trang')?.textContent || ''), null, { timeout: 5000 });
        const truoc = new Set((await aiGv()).canhBao.map((c) => c.id));
        // Chặn lặp 12 s (ChanLapPhut 0,2) + 2 mẫu: nếu lamGame không có tác dụng thì đã có cảnh báo game mới.
        for (const het = Date.now() + 16000; Date.now() < het;) chac((await guiMau(hs1, MAU.game())).ma === 200, 'mẫu game lỗi');
        await doiHuyHieu('hs1', 'hoc', 5000);
        const moi = (await aiGv()).canhBao.filter((c) => !truoc.has(c.id) && c.danhTinh === HS.hs1.danhTinh);
        chac(!moi.some((c) => c.loai === 'man-hinh-choi'), 'lớp làm game mà vẫn báo: ' + JSON.stringify(moi.map((c) => c.lyDo)));
        log('lớp làm game: 16 giây mẫu "game" → không cảnh báo, "Đang học"');
        const { canhBao: cb } = await taoCanhBao(hs1, 'hs1', { mau: MAU.video });
        chac(cb.nhan === 'video', 'cảnh báo video: ' + JSON.stringify(cb));
        await canhBaoLi(`[data-id="${cb.id}"]`).waitFor({ timeout: 5000 });
        log(`mẫu "video" vẫn báo: "${cb.lyDo}"`);
        await datCongTac('ai-lam-game', false);
      });

      // ---------- 36. Camera không có mặt (Worker trên máy học sinh) ----------
      await kichBan(36, 'Camera giả (không có mặt) + MediaPipe trong Worker trên máy học sinh → cảnh báo "không thấy mặt", thẻ vắng mặt', async () => {
        if (!coThuVienMp) { log('BỎ QUA: thiếu wwwroot/lib/mediapipe-tasks-vision-1.2.2 (node hoc-online/nhan-dien-web/tai-mo-hinh.mjs)'); return; }
        const cam = [];
        const ghi = (r) => { if (r.url().includes('/ai/cam') && r.request().method() === 'POST') cam.push(r.request().postDataJSON()); };
        hs2.page.on('response', ghi);
        // (v7) Giám sát tự bật từ các kịch bản trước → có thể đã có cảnh báo "không thấy mặt" cũ của hs2: chỉ xét cảnh báo mới.
        const cbCu = new Set((await aiGv()).canhBao.map((c) => c.id));
        try {
          await vaoLopHocSinh(hs2.page);
          await hs2.page.waitForSelector('#dai-ai:not([hidden])', { timeout: 10000 });
          const t0 = Date.now();
          const li = await doiDk(async () => (await aiGv()).canhBao.find((c) => !cbCu.has(c.id) && c.danhTinh === HS.hs2.danhTinh && c.loai === 'khong-thay-mat'),
            'có cảnh báo không thấy mặt của hs2', 60000, 1000);
          log(`"${li.lyDo}" sau ${((Date.now() - t0) / 1000).toFixed(1)} s (choAnh: ${li.choAnh}, ảnh: ${li.anh ? 'có' : 'không'})`);
          await canhBaoLi(`[data-id="${li.id}"]`).waitFor({ timeout: 5000 });
          await doiHuyHieu('hs2', 'vang-mat', 10000);
          chac(cam.length >= 2, 'hs2 gửi ' + cam.length + ' tín hiệu cam');
          const cuoi = cam.at(-1);
          chac(cuoi.tat == null && cuoi.soMau >= 1 && cuoi.coMat === 0, 'tín hiệu cam cuối: ' + JSON.stringify(cuoi));
          chac(cam.every((c) => Object.keys(c).every((k) => KHOA_CAM.includes(k))), 'tín hiệu cam có trường lạ: ' + JSON.stringify(cam.at(-1)));
          chac(cam.every((c) => c.bac == null || ['day-du', 'nhe', 'toi-thieu'].includes(c.bac)), 'bac cam sai');
          log(`hs2 gửi ${cam.length} tín hiệu cam (chỉ số đếm, không ảnh), cuối: ${JSON.stringify(cuoi)}`);
        } finally { hs2.page.off('response', ghi); }
      });

      // ---------- 37. Thiếu thư viện ORT → AI màn hình tắt, lớp vẫn chạy ----------
      await kichBan(37, 'Chặn /lib/onnxruntime-web (404) → mẫu tat/thieu-thu-vien; thẻ "Máy chủ thiếu mô hình AI"; lớp vẫn chạy', async () => {
        const t = await (async () => {
          if (hs3) await dongTrang(hs3);
          hs3 = null;
          const x = await moTrang('hs3', { choPhepRieng: [RE_ORT, /\b404\b/, /Failed to fetch dynamically imported module/] });
          await x.ctx.route('**/lib/onnxruntime-web-1.31.1/**', (r) => r.fulfill({ status: 404, body: 'không có (bộ thử)' }));
          await ghiManTrang(x, 'qua');
          await x.page.goto('/dang-nhap.html');
          await dangNhap(x.page, 'hs3');
          await x.page.waitForURL((u) => u.pathname === '/');
          hs3 = x;
          return x;
        })();
        await hsVao(t);
        const m = await doiDk(() => dsMau(t).find((x) => x.json?.bac === 'tat' && x.json?.lyDo === 'thieu-thu-vien' && x.ma === 200),
          'hs3 gửi mẫu tat/thieu-thu-vien', 60000, 1000);
        kiemMauTrang(m);
        chac(m.json.nhan == null && m.json.xacSuat == null, 'mẫu tat có nhãn: ' + JSON.stringify(m.json));
        const the3 = the(gv.page, tenHs('hs3'));
        await the3.locator('span.ai-may[data-loai="man-hinh"][data-ly-do="thieu-thu-vien"]', { hasText: 'Máy chủ thiếu mô hình AI' }).waitFor({ timeout: 15000 });
        chac(await t.page.evaluate(() => room?.state === 'connected'), 'hs3 rớt lớp');
        await theDuCamMan('hs3', 10000);
        const d = await dongAi('hs3');
        chac(d?.may?.manHinh?.bac === 'tat' && d.may.manHinh.lyDo === 'thieu-thu-vien', 'DongAi.may hs3: ' + JSON.stringify(d?.may));
        chac(!(await aiGv()).canhBao.some((c) => c.danhTinh === HS.hs3.danhTinh && c.loai === 'tab-an'), 'mẫu tat mà có cảnh báo tab-an');
        log('hs3: mẫu tat/thieu-thu-vien, thẻ "Máy chủ thiếu mô hình AI", vẫn trong lớp đủ Cam + Màn hình');
      });

      // ---------- 45. Đường ảnh bằng chứng thật trên trang ----------
      await kichBan(45, 'Trang hs1 (mô hình thật): phản hồi canAnh:true → POST /anh cùng maMau, JPEG ≤ 960; canAnh:false → không gửi', async () => {
        if (!coMoHinh) { log('BỎ QUA: chưa tải mô hình AI màn hình'); return; }
        await datManHinh('code');
        const dauAnh = anhTrang.get(hs1).length;
        const t0 = Date.now();
        cheDo.set(hs1, 'sua');
        const m = await doiDk(() => dsMau(hs1).find((x) => x.luc >= t0 && x.suaCanAnh), 'trang hs1 gửi mẫu có nhãn (được sửa canAnh:true)', 60000, 500);
        const a = await doiDk(() => anhTrang.get(hs1).slice(dauAnh).find((x) => x.luc >= m.luc), 'trang hs1 gửi ảnh /anh', 20000, 250);
        chac(a.maMau === m.json.maMau, `ảnh gửi maMau ${a.maMau} ≠ mẫu ${m.json.maMau}`);
        chac(/image\/jpeg/.test(a.kieu) && a.dau === 'ffd8ff', 'ảnh không phải JPEG: ' + JSON.stringify(a));
        chac(a.rong > 0 && a.rong <= 960, 'ảnh rộng ' + a.rong);
        chac(a.kichThuoc <= 1024 * 1024, 'ảnh ' + a.kichThuoc + ' B > 1 MB');
        log(`canAnh:true → /anh sau ${((a.luc - m.luc) / 1000).toFixed(1)} s, cùng maMau, JPEG ${a.rong}px ${(a.kichThuoc / 1024).toFixed(0)} KB`);
        const dau2 = anhTrang.get(hs1).length, dauMau = dsMau(hs1).length;
        await doiDk(() => dsMau(hs1).slice(dauMau).filter((x) => x.ma === 200 && x.kq?.canAnh === false).length >= 2, '2 mẫu canAnh:false', 30000);
        await ngu(1500);
        chac(anhTrang.get(hs1).length === dau2, 'canAnh:false mà trang vẫn gửi ảnh');
        log('2 mẫu canAnh:false → không có ảnh nào');
        cheDo.set(hs1, 'chan');
      });

      // ---------- 46. Cảnh báo vào chat, chỉ người dạy thấy ----------
      await kichBan(46, 'Cảnh báo → tin "Trợ lý AI" trong chat gv1 (≤ 5 s); hs1, hs2 không thấy (API, DOM, gói LiveKit); bấm → mở cảnh báo', async () => {
        cheDo.set(hs1, 'chan');
        if (!(await hs2.page.isVisible('#lop'))) await vaoLopHocSinh(hs2.page);
        cheDo.set(hs2, 'chan');
        // Ghi mọi gói `chat` LiveKit hai học sinh nhận được (mọi phòng của trang).
        for (const t of [hs1, hs2]) {
          await t.page.evaluate(() => {
            window.__goiChat = [];
            const nghe = (r) => {
              if (!r || r.__ngheChat) return;
              r.__ngheChat = true;
              r.on(LivekitClient.RoomEvent.DataReceived, (payload, _p, _k, topic) => {
                let tin = null;
                try { tin = JSON.parse(new TextDecoder().decode(payload)); } catch { /* không phải JSON */ }
                window.__goiChat.push({ topic, pham: tin?.pham ?? null, tu: tin?.tu?.danhTinh ?? null });
              });
            };
            nghe(room);
            setInterval(() => nghe(room), 300);
          });
        }
        await moBenChat();
        await ngu(13000);   // chặn lặp 12 s (ChanLapPhut 0,2) kể từ cảnh báo game trước của hs1
        const t0 = Date.now();
        const { canhBao: cb } = await taoCanhBao(hs1, 'hs1');
        const tin = tinAi(`[data-canh-bao~="${cb.id}"]`);
        await tin.waitFor({ timeout: 5000 });
        const chu = await tin.locator('p').textContent();
        chac(chu.includes(tenHs('hs1')), 'tin AI thiếu tên hs1: ' + chu);
        chac(/trò chơi/.test(chu) || chu.includes(cb.lyDo || '¤'), 'tin AI thiếu lý do: ' + chu);
        chac((await tin.locator('.nhan-rieng').textContent()).includes('Chỉ người dạy thấy'), 'tin AI thiếu nhãn "Chỉ người dạy thấy"');
        chac(/Trợ lý AI/.test(await tin.locator('.dau-tin b').textContent()), 'tin AI không ghi "Trợ lý AI"');
        chac((await tin.locator('button.tra-loi').count()) === 0, 'tin AI có nút trả lời');
        log(`gv1 thấy tin AI sau ${((Date.now() - t0) / 1000).toFixed(1)} s: "${chu}"`);
        await ngu(2000);
        for (const k of ['hs1', 'hs2']) {
          const t = { hs1, hs2 }[k];
          const ls = await (await t.ctx.request.get(`/api/lop/${LOP}/chat`)).json();
          chac(Array.isArray(ls) && !ls.some((x) => x.pham === 'nguoi-day' || x.tu?.danhTinh === 'tro-ly-ai'), `${k} GET /chat có tin nguoi-day`);
          chac((await t.page.locator('#ds-tin li.tin-ai, #ds-tin [data-canh-bao]').count()) === 0, `${k} DOM chat có tin AI`);
          const goi = await t.page.evaluate(() => window.__goiChat || []);
          chac(!goi.some((g) => g.pham === 'nguoi-day' || g.tu === 'tro-ly-ai'), `${k} nhận gói LiveKit tin AI: ` + JSON.stringify(goi.slice(-5)));
          log(`${k}: GET /chat ${ls.length} tin, ${goi.filter((g) => g.topic === 'chat').length} gói chat LiveKit — không có tin AI`);
        }
        // Bấm "Xem bằng chứng" → mở bảng Cảnh báo AI, tô nổi đúng cảnh báo.
        await tin.locator(`button.mo-canh-bao[data-id="${cb.id}"]`).click();
        await gv.page.waitForSelector('#ben-ai:not([hidden])', { timeout: 3000 });
        await gv.page.waitForSelector(`#ai-ds li.ai-canh-bao.ai-noi-bat[data-id="${cb.id}"]`, { timeout: 3000 });
        log('bấm "Xem bằng chứng" → #ben-ai mở, li.ai-canh-bao có ai-noi-bat');
      });

      // ---------- 47. Công tắc baoChat + gộp ----------
      await kichBan(47, 'Tắt #ai-bao-chat → cảnh báo chỉ ở bảng AI; ai-cai-dat đồng bộ công tắc; bật lại → có; 3 cảnh báo trong 1 s → 1 tin gộp', async () => {
        cheDo.set(hs1, 'chan'); cheDo.set(hs2, 'chan');
        if (hs3 && !hs3.page.isClosed()) cheDo.set(hs3, 'chan');
        await datCongTac('ai-bao-chat', false);
        await moBenChat();
        await ngu(13000);
        const dem0 = await tinAi().count();
        const { canhBao: cb1 } = await taoCanhBao(hs1, 'hs1');
        await canhBaoLi(`[data-id="${cb1.id}"]`).waitFor({ state: 'attached', timeout: 5000 });   // bảng AI đang ẩn (đang mở Chat)
        await ngu(4000);
        chac((await tinAi().count()) === dem0, 'baoChat tắt mà chat vẫn có tin AI mới');
        chac((await tinAi(`[data-canh-bao~="${cb1.id}"]`).count()) === 0, 'baoChat tắt mà cảnh báo vào chat');
        log('baoChat tắt: cảnh báo mới chỉ ở bảng "Cảnh báo AI"');
        // Đổi bằng API (như người dạy khác) → trang gv1 nhận topic ai-cai-dat, công tắc bật lại.
        const r = await gv.ctx.request.put(apiAi('/cai-dat'), { headers: CHONG_CSRF, data: { baoChat: true } });
        chac(r.ok(), 'PUT /ai/cai-dat {baoChat:true} → ' + r.status());
        const kq = await r.json();
        chac(kq.baoChat === true && kq.giamSat === true, 'PUT /ai/cai-dat trả: ' + JSON.stringify(kq));
        await gv.page.waitForFunction(() => document.querySelector('#ai-bao-chat')?.checked === true, null, { timeout: 5000 });
        chac((await aiGv()).lop.baoChat === true, 'GET /ai lop.baoChat');
        log('PUT ngoài trang → topic ai-cai-dat → #ai-bao-chat tự bật');
        await ngu(13000);
        const { canhBao: cb2 } = await taoCanhBao(hs1, 'hs1');
        await tinAi(`[data-canh-bao~="${cb2.id}"]`).waitFor({ timeout: 5000 });
        log('bật lại → cảnh báo mới vào chat');
        // 3 cảnh báo cùng lúc (3 học sinh, mỗi em 2 mẫu game) → một tin gộp "n cảnh báo AI: …".
        const ba = ['hs1', 'hs2', 'hs3'].filter((k) => { const t = { hs1, hs2, hs3 }[k]; return t && !t.page.isClosed(); });
        chac(ba.length === 3, 'cần hs1, hs2, hs3 trong lớp (kịch bản 37 đưa hs3 vào)');
        await ngu(13000);
        const truoc = new Set((await aiGv()).canhBao.map((c) => c.id));
        const tr = { hs1, hs2, hs3 };
        // Một mẫu "code" trước để đếm "liên tiếp" của cả ba về 0 (hs1 vừa chơi ở trên): cảnh báo bật cùng lúc ở mẫu game thứ 2.
        await Promise.all(ba.map((k) => guiMau(tr[k], MAU.code())));
        await Promise.all(ba.map((k) => guiMau(tr[k], MAU.game())));
        const g2 = await Promise.all(ba.map((k) => guiMau(tr[k], MAU.game())));
        chac(g2.every((g) => g.ma === 200), 'mẫu game thứ 2: ' + JSON.stringify(g2.map((g) => [g.ma, g.kq])));
        let moi;
        try {
          moi = await doiDk(async () => {
            const ds = (await aiGv()).canhBao.filter((c) => !truoc.has(c.id) && c.loai === 'man-hinh-choi');
            return ba.every((k) => ds.some((c) => c.danhTinh === HS[k].danhTinh)) ? ds : null;
          }, 'có cảnh báo chơi của cả 3 học sinh', 5000, 300);
        } catch (e) {
          const g = await aiGv();
          throw new Error(e.message + ': ' + JSON.stringify({ phanHoi: g2.map((x) => x.kq), moi: g.canhBao.filter((c) => !truoc.has(c.id)).map((c) => [c.danhTinh, c.loai]),
            dong: g.hocVien.filter((d) => ba.some((k) => HS[k].danhTinh === d.danhTinh)).map((d) => [d.danhTinh, d.trangThai, d.manHinh?.nhan]) }));
        }
        const ids = ba.map((k) => moi.find((c) => c.danhTinh === HS[k].danhTinh).id);
        const tinGop = tinAi(ids.map((id) => `[data-canh-bao~="${id}"]`).join(''));
        await tinGop.waitFor({ timeout: 5000 });
        chac((await tinGop.count()) === 1, 'không gộp thành đúng 1 tin');
        const chuGop = await tinGop.locator('p').textContent();
        const n = Number(/^(\d+) cảnh báo AI: /.exec(chuGop)?.[1]);
        chac(n >= 3 && ba.every((k) => chuGop.includes(tenHs(k))), 'tin gộp: ' + chuGop);
        chac((await tinGop.locator('button.mo-canh-bao').count()) === Math.min(n, 5), 'số nút "Xem: …" sai');
        chac(/^Xem: /.test(await tinGop.locator('button.mo-canh-bao').first().textContent()), 'nút tin gộp phải là "Xem: {họ tên}"');
        log(`3 cảnh báo cùng lúc → 1 tin: "${chuGop.slice(0, 160)}"`);
      });

      // ---------- 48. Máy yếu ----------
      await kichBan(48, 'hs2 deviceMemory = 1 → mẫu tat/may-yeu, thẻ "Máy yếu — tắt AI màn hình", #ai-tinh-trang đếm; deviceMemory = 2 → bậc nhẹ, chu kỳ 6', async () => {
        const datBoNho = (gb) => hs2.ctx.addInitScript((v) => {
          Object.defineProperty(Navigator.prototype, 'deviceMemory', { configurable: true, get: () => v });
        }, gb);
        const vaoLai = async () => {
          await hs2.page.goto(urlLop);
          await hs2.page.waitForURL((u) => u.pathname === '/hoc-vien.html');
          await vaoLopHocSinh(hs2.page);
        };
        cheDo.set(hs2, 'qua');
        await datBoNho(1);
        await vaoLai();
        chac(await hs2.page.evaluate(() => navigator.deviceMemory) === 1, 'không giả được deviceMemory');
        const t0 = Date.now();
        const m = await doiDk(() => dsMau(hs2).find((x) => x.luc >= t0 && x.json?.bac === 'tat' && x.json?.lyDo === 'may-yeu' && x.ma === 200),
          'hs2 gửi mẫu tat/may-yeu', 60000, 1000);
        kiemMauTrang(m);
        await the(gv.page, tenHs('hs2')).locator('span.ai-may[data-loai="man-hinh"][data-bac="tat"][data-ly-do="may-yeu"]',
          { hasText: 'Máy yếu — tắt AI màn hình' }).waitFor({ timeout: 15000 });
        await moBenAi();
        const kTinh = async () => {
          const g = await aiGv();
          const trong = await gv.page.evaluate(() => [...hv.keys()].filter((k) => viTri(k)));
          return g.hocVien.filter((d) => trong.includes(d.danhTinh) && d.may?.manHinh?.bac === 'tat' && d.may.manHinh.lyDo !== 'dang-tai').length;
        };
        await doiDk(async () => {
          const k = await kTinh();
          const chu = await gv.page.textContent('#ai-tinh-trang');
          return k >= 1 && chu.includes(`${k} máy tắt AI màn hình`);
        }, '#ai-tinh-trang hiện số máy tắt AI màn hình', 15000, 500);
        log(`deviceMemory 1 → tat/may-yeu sau ${((m.luc - t0) / 1000).toFixed(1)} s; "${await gv.page.textContent('#ai-tinh-trang')}"`);
        if (!coMoHinh) { log('BỎ QUA phần bậc nhẹ: chưa tải mô hình AI màn hình'); return; }
        await datBoNho(2);
        await vaoLai();
        const t1 = Date.now();
        const m2 = await doiDk(() => dsMau(hs2).find((x) => x.luc >= t1 && x.json?.bac === 'nhe' && x.ma === 200),
          'hs2 gửi mẫu bậc nhẹ', 120000, 1000);
        kiemMauTrang(m2);
        chac(m2.json.chuKyGiay === 6, 'bậc nhẹ chuKyGiay ' + m2.json.chuKyGiay);
        await the(gv.page, tenHs('hs2')).locator('span.ai-may[data-loai="man-hinh"][data-bac="nhe"]', { hasText: 'AI nhẹ' }).waitFor({ timeout: 15000 });
        log(`deviceMemory 2 → bậc nhẹ, chuKyGiay ${m2.json.chuKyGiay}, thẻ "AI nhẹ"`);
      });

      // ---------- 49. Lỗi trang (bản 6) ----------
      await kichBan(49, 'Bản 6: không có lỗi trang / lỗi console (trừ lỗi cố ý 409 / 403 / 404)', async () => {
        const ds = loiTrang.slice(dauV4);
        chac(ds.length === 0, `${ds.length} lỗi: ` + ds.map((l) => `[${l.trang}] ${l.noiDung}`).join(' || ').slice(0, 1500));
      });

      // Tắt giám sát (cài đặt lưu trên đĩa theo lớp), kết thúc lớp.
      await kichBan('37b', 'Tắt "Giám sát AI" → học sinh hết thông báo, ngừng gửi mẫu; #ai-bao-chat bị khoá; kết thúc lớp', async () => {
        // Mẫu / tín hiệu cam đang gửi đúng lúc tắt nhận 409 (thiết kế: vòng dừng).
        choPhep.push(/\b409\b.*\/ai\/|\/ai\/.*\b409\b/);
        try {
          await datCongTac('ai-giam-sat', false);
          await hs1.page.waitForSelector('#dai-ai', { state: 'hidden', timeout: 10000 });
          await moBangAi(gv.page);
          chac(await gv.page.isDisabled('#ai-bao-chat'), '#ai-bao-chat không bị khoá khi tắt giám sát');
          await dongBangAi(gv.page);
          await ngu(1000);
          const dau = [hs1, hs2, hs3].filter(Boolean).map((t) => dsMau(t).length);
          await ngu(8000);
          const sau = [hs1, hs2, hs3].filter(Boolean).map((t) => dsMau(t).length);
          chac(sau.every((v, i) => v === dau[i]), 'tắt rồi mà trang học sinh vẫn gửi mẫu: ' + JSON.stringify({ dau, sau }));
          const d = await aiGv();
          chac(d.lop.giamSat === false && d.hocVien.length === 0, 'GET /ai sau khi tắt: ' + JSON.stringify(d.lop) + ' ' + d.hocVien.length + ' dòng');
          log('tắt → #dai-ai ẩn, 8 giây không gửi mẫu, GET /ai không còn dòng học sinh');
          const trong = [];
          for (const t of [hs1, hs2, hs3]) if (t && !t.page.isClosed() && (await t.page.isVisible('#lop'))) trong.push(t);
          await ketThucLopV3(trong);
        } finally { choPhep.pop(); }
      });

      // ---------- 38. Toàn cục tắt ----------
      await kichBan(38, 'NhanDien:Bat=false (khởi động lại máy chủ): menu không có "Giám sát AI" / "Báo cảnh báo AI vào chat", /ai/* 404', async () => {
        if (!khoiDongLai) throw new Error('không khởi động lại được máy chủ (đang dùng HOC_ONLINE_URL)');
        choPhep.push(/\b404\b/, /ERR_CONNECTION_REFUSED|ERR_CONNECTION_RESET|ERR_EMPTY_RESPONSE|Failed to fetch|WebSocket|websocket|\b50[234]\b/);
        try {
          for (const t of [hs1, hs2, hs3]) if (t && !t.page.isClosed()) await t.page.goto('about:blank');
          await gv.page.goto('about:blank');
          await khoiDongLai(['--NhanDien:Bat=false']);
          await datBuoi([{ bat_dau_sau_giay: 150, thoi_luong: 60 }]);
          await gvVao();
          await khongTuGhi();
          await gv.page.waitForFunction(() => !document.querySelector('#ai-giam-sat') && !document.querySelector('#ai-bao-chat')
            && !document.querySelector('#nut-ai') && !document.querySelector('#menu-ai')
            && !document.querySelector('[data-ben="ai"]'), null, { timeout: 10000 });
          const ch = await (await hs1.ctx.request.get(apiAi('/cau-hinh'))).json();
          chac(JSON.stringify(ch) === '{"bat":false}', '/ai/cau-hinh: ' + JSON.stringify(ch));
          const g = await aiGv();
          chac(g.bat === false, 'GET /ai: ' + JSON.stringify(g));
          const r1 = await guiMau(hs1, MAU.code());
          const r2 = await gv.ctx.request.put(apiAi('/cai-dat'), { headers: CHONG_CSRF, data: { baoChat: true } });
          const r3 = await guiAnh(hs1, maMauMoi(), await jpegNho());
          chac(r1.ma === 404 && r2.status() === 404 && r3.status() === 404, `/ai/man-hinh ${r1.ma}, /ai/cai-dat ${r2.status()}, /anh ${r3.status()}`);
          log('không có nút "AI" / #ai-giam-sat / #ai-bao-chat, tab "Cảnh báo AI" bị gỡ; /ai/cau-hinh {bat:false}; /ai/man-hinh, /anh, /ai/cai-dat → 404');
          await ketThucLopV3([]);
        } finally {
          await khoiDongLai([]).catch((e) => log('khởi động lại lần 2 lỗi: ' + e.message));
          choPhep.pop(); choPhep.pop();
        }
      });

      // ---------- 39. Lỗi trang ----------
      await kichBan(39, 'Bản 4 + 6: không có lỗi trang / lỗi console (trừ lỗi cố ý 409 / 403 / 404)', async () => {
        const ds = loiTrang.slice(dauV4);
        chac(ds.length === 0, `${ds.length} lỗi: ` + ds.map((l) => `[${l.trang}] ${l.noiDung}`).join(' || ').slice(0, 1500));
      });
    }

    // ======================================================================
    // Bản 5 (docs/thiet-ke.md mục 38.3): giờ vào lớp của người dạy gửi QLĐT (A6) để quản lý / trừ lương.
    // ======================================================================
    async function chayKichBanV5() {
      const dauV5 = loiTrang.length;
      const GV1_ID = '10000000-0000-0000-0000-000000000001', ADMIN1_ID = '10000000-0000-0000-0000-000000000002';
      const gvVaoQldt = (buoiId) => qldtThu('GET', '/gv-vao-lop?buoi_id=' + buoiId);
      const dongGvVao = async (buoiId, id) => (await gvVaoQldt(buoiId)).gv_vao.find((d) => d.nguoi_dung_id === id) || null;
      async function doiGvVao(buoiId, id, moTa, ms = 15000) {
        let kq;
        for (const het = Date.now() + ms; Date.now() < het; await ngu(250)) {
          kq = await gvVaoQldt(buoiId);
          const d = kq.gv_vao.find((x) => x.nguoi_dung_id === id);
          if (d) return { d, kq };
        }
        throw new Error(`QLĐT giả: hết ${ms / 1000} giây mà chưa ${moTa}: ${JSON.stringify(kq)}`);
      }
      const daiMuon = (t = gv) => t.page.locator('#bao-vao-muon');

      // ---------- 40. Đúng giờ ----------
      await kichBan(40, 'Người dạy vào đúng giờ → QLĐT có giờ vào (≤ 3 giây), phut_muon 0, nguoi_day; không có dải "vào muộn"', async () => {
        await chuanBi('gv');
        const [b] = await datBuoi([{ bat_dau_sau_giay: 60, thoi_luong: 60 }]);
        const t0 = Date.now();
        await gvVao();
        const t1 = Date.now();
        const { d } = await doiGvVao(b.id, GV1_ID, 'có giờ vào của gv1', 3000);
        const tre = Date.now() - t1;
        const gioVao = Date.parse(d.gio_vao);
        chac(gioVao >= t0 - 5000 && gioVao <= t1 + 2000, `gio_vao ${d.gio_vao} không khớp lúc vào ${new Date(t0).toISOString()}–${new Date(t1).toISOString()}`);
        chac(d.phut_muon === 0 && d.vai_tro === 'nguoi_day', 'QLĐT: ' + JSON.stringify(d));
        await ngu(1000);
        chac(await daiMuon().isHidden(), 'vào đúng giờ mà vẫn hiện dải vào muộn');
        log(`QLĐT: gv1 vào ${d.gio_vao}, phut_muon 0, nguoi_day (sau ${(tre / 1000).toFixed(1)} giây); không có dải vào muộn`);
        await ketThucLopV3([]);
      });

      // ---------- 41. Muộn ----------
      await kichBan(41, 'Người dạy vào muộn 3 phút → QLĐT phut_muon 3 + khoản trừ; dải "Bạn vào lớp muộn 3 phút…", Đã hiểu; vào lại không đổi', async () => {
        await chuanBi('gv');
        const [b] = await datBuoi([{ bat_dau_sau_giay: -185, thoi_luong: 60 }]);
        await khongTuGhi();
        const t0 = Date.now();
        await gvVao();
        const { d, kq } = await doiGvVao(b.id, GV1_ID, 'có giờ vào của gv1');
        chac(d.phut_muon === 3 && d.vai_tro === 'nguoi_day', 'QLĐT: ' + JSON.stringify(d));
        chac(Math.abs(Date.parse(d.gio_vao) - t0) < 15000, `gio_vao ${d.gio_vao} lệch lúc vào`);
        chac(d.khoan_tru?.so_tien === 20000 && d.khoan_tru?.trang_thai === 'ap_dung', 'khoản trừ: ' + JSON.stringify(d.khoan_tru));
        await daiMuon().waitFor({ state: 'visible', timeout: 5000 });
        const chu = (await gv.page.textContent('#bao-vao-muon-chu')).trim();
        const mong = `Bạn vào lớp muộn 3 phút so với giờ học (${hhmm(vn(b.ngay_gio))}).`;
        chac(chu === mong, `dải vào muộn: "${chu}" (mong "${mong}")`);
        await gv.page.click('#bao-vao-muon-dong');
        chac(await daiMuon().isHidden(), 'bấm "Đã hiểu" mà dải chưa ẩn');
        log(`QLĐT: gv1 vào ${d.gio_vao}, muộn 3 phút, trừ 20.000đ; dải: "${chu}"`);
        // Thoát rồi vào lại: giờ vào giữ nguyên, không có lần đổi nào thêm, dải không hiện lại.
        await gv.page.goto('about:blank');
        await ngu(1500);
        await gvVao();
        await ngu(4000);
        const sau = await gvVaoQldt(b.id);
        const d2 = sau.gv_vao.find((x) => x.nguoi_dung_id === GV1_ID);
        chac(d2.gio_vao === d.gio_vao, `vào lại mà giờ vào đổi: ${d.gio_vao} → ${d2.gio_vao}`);
        chac(sau.so_lan_doi === 1 && kq.so_lan_doi === 1, `số lần đổi ${kq.so_lan_doi} → ${sau.so_lan_doi}`);
        chac(await daiMuon().isHidden(), 'vào lại mà dải vào muộn hiện lại');
        log(`vào lại: giờ vào giữ nguyên, so_lan_doi = 1 (so_lan_goi = ${sau.so_lan_goi}), dải không hiện lại`);
        await ketThucLopV3([]);
      });

      // ---------- 42. Thử lại + khởi động lại ----------
      await kichBan(42, 'QLĐT lỗi 503 → tự thử lại; khởi động lại máy chủ giữa chừng → giờ vào ban đầu vẫn được gửi', async () => {
        if (!khoiDongLai) throw new Error('không khởi động lại được máy chủ (đang dùng HOC_ONLINE_URL)');
        await chuanBi('gv');
        choPhep.push(/ERR_CONNECTION|ERR_EMPTY_RESPONSE|Failed to fetch|NetworkError|WebSocket|websocket|\b50[234]\b|net::/i);
        try {
          // a) Lỗi tạm hai lần: lần thử thứ ba (sau 5 s + 15 s) ghi được.
          await qldtThu('POST', '/loi', { duong: 'gv-vao-lop', so_lan: 2, ma: 503 });
          const [b] = await datBuoi([{ bat_dau_sau_giay: -60, thoi_luong: 60 }]);
          await khongTuGhi();
          const t0 = Date.now();
          await gvVao();
          const { d, kq } = await doiGvVao(b.id, GV1_ID, 'ghi được sau hai lần 503', 45000);
          chac(kq.so_lan_goi >= 3, 'số lần gọi A6: ' + kq.so_lan_goi);
          chac(Math.abs(Date.parse(d.gio_vao) - t0) < 15000 && d.phut_muon >= 1 && d.khoan_tru?.so_tien === 20000, 'QLĐT: ' + JSON.stringify(d));
          log(`503 hai lần → ghi được sau ${((Date.now() - t0) / 1000).toFixed(0)} giây (${kq.so_lan_goi} lần gọi), gio_vao ${d.gio_vao}`);
          await ketThucLopV3([]);

          // b) Lỗi kéo dài, người dạy vào rồi rời lớp, khởi động lại máy chủ, bỏ lỗi → hàng đợi (file buổi) gửi đúng giờ vào ban đầu.
          await qldtThu('POST', '/loi', { duong: 'gv-vao-lop', so_lan: 100000, ma: 503 });
          const [b2] = await datBuoi([{ bat_dau_sau_giay: -60, thoi_luong: 60 }]);
          await khongTuGhi();
          const t2 = Date.now();
          await gvVao();
          for (const het = Date.now() + 10000; Date.now() < het && (await gvVaoQldt(b2.id)).so_lan_goi < 1;) await ngu(250);
          chac((await gvVaoQldt(b2.id)).so_lan_goi >= 1, 'máy chủ chưa gửi A6 lần nào');
          await gv.page.goto('about:blank');      // người dạy rời lớp: sau khởi động lại không còn ai trong phòng để quét lại
          await ngu(1000);
          await khoiDongLai();
          log('A6 đang lỗi 503, người dạy đã rời lớp → đã khởi động lại máy chủ');
          await qldtThu('POST', '/loi', { duong: 'gv-vao-lop', so_lan: 0, ma: 503 });
          const { d: d2 } = await doiGvVao(b2.id, GV1_ID, 'gửi lại giờ vào sau khởi động lại', 90000);
          chac(Math.abs(Date.parse(d2.gio_vao) - t2) < 15000, `gio_vao ${d2.gio_vao} không phải lúc vào ban đầu ${new Date(t2).toISOString()}`);
          log(`sau khởi động lại: QLĐT nhận gio_vao ${d2.gio_vao} (lúc vào ban đầu)`);
          await gvVao();
          await ngu(2000);
          chac((await dongGvVao(b2.id, GV1_ID)).gio_vao === d2.gio_vao, 'vào lại sau khởi động lại mà giờ vào đổi');
          await ketThucLopV3([]);
        } finally {
          choPhep.pop();
          await qldtThu('POST', '/loi', { duong: 'gv-vao-lop', so_lan: 0, ma: 503 }).catch(() => {});
        }
      });

      // ---------- 43. Người khác ----------
      await kichBan(43, 'Quản trị vào lớp trong giờ (gv1 là người dạy) → QLĐT ghi vai_tro "khac", không khoản trừ; học sinh không tạo dòng', async () => {
        await chuanBi('gv', 'hs2');
        const [b] = await datBuoi([{ bat_dau_sau_giay: -125, thoi_luong: 60 }]);
        await khongTuGhi();
        const ad = await moTrangDangNhap('admin1');
        try {
          await gvVao(ad);
          await hsVao(hs2);
          const { d } = await doiGvVao(b.id, ADMIN1_ID, 'có giờ vào của admin1');
          await ngu(2500);
          const kq = await gvVaoQldt(b.id);
          chac(d.vai_tro === 'khac' && d.khoan_tru === null && d.phut_muon >= 2, 'QLĐT admin1: ' + JSON.stringify(d));
          chac(kq.gv_vao.length === 1, 'QLĐT có dòng khác ngoài admin1: ' + JSON.stringify(kq.gv_vao));
          log(`QLĐT: admin1 vai_tro khac, muộn ${d.phut_muon} phút, không khoản trừ; hs2 vào không tạo dòng`);
          await ketThucLopV3([hs2], ad);
        } finally { await dongTrang(ad); }
      });

      // ---------- 44. Lỗi trang ----------
      await kichBan(44, 'Bản 5: không có lỗi trang / lỗi console (trừ lỗi cố ý lúc khởi động lại)', async () => {
        const ds = loiTrang.slice(dauV5);
        chac(ds.length === 0, `${ds.length} lỗi: ` + ds.map((l) => `[${l.trang}] ${l.noiDung}`).join(' || ').slice(0, 1500));
      });
    }

    const con = await xoaFileGhiMoi(ghiCoSan, 5000);
    if (con.length) console.log('  ! còn file ghi hình thử:', con.join(', '));
  }

  await browser.close();
  return ketQua;
}
