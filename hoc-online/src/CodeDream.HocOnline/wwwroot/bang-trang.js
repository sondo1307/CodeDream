'use strict';
// (v3) Bảng trắng dùng chung cho trang học sinh và người dạy (mục 15, 19.4 của docs/thiet-ke.md).
// Bảng 16:9, toạ độ chuẩn hoá 0..1. Mọi nét (của cả người dạy) gửi lên máy chủ bằng REST theo từng đoạn;
// máy chủ kiểm rồi phát tin `bang` xuống mọi phòng của lớp. Không dùng innerHTML: chữ vẽ bằng fillText.

const MAU_BANG = ['#111111', '#e53935', '#1e88e5', '#43a047', '#fdd835', '#fb8c00', '#8e24aa', '#ffffff'];
const CO_BUT = [2, 4, 8, 16];
const CO_TAY = [20, 40, 80];
const CO_CHU = [24, 36, 56];
const TEN_MAU = { '#111111': 'Đen', '#e53935': 'Đỏ', '#1e88e5': 'Xanh dương', '#43a047': 'Xanh lá', '#fdd835': 'Vàng', '#fb8c00': 'Cam', '#8e24aa': 'Tím', '#ffffff': 'Trắng' };

// apiLop: (đuôi) → đường dẫn API của lớp; banDanhTinh: () → danh tính của mình; coTheVe: () → bool.
function taoBangTrang({ apiLop, banDanhTinh, coTheVe }) {
  const net = new Map();            // `${tu}|${ma}` → Net (thứ tự chèn = thứ tự vẽ)
  let phienBanCuoi = -1;
  let dangTai = null, henTai = null, lanTaiCuoi = 0;
  const congCu = { loai: 'but', mau: MAU_BANG[0], co: 4 };

  const nen = taoTheTag('div', { class: 'bang-nen' });
  const canvas = taoTheTag('canvas', { class: 'bang-canvas', 'aria-label': 'Bảng trắng' });
  const khung = taoTheTag('div', { class: 'bang-khung' }, nen, canvas);
  const vung = taoTheTag('div', { class: 'bang-vung' }, khung);
  const ctx = canvas.getContext('2d');
  let W = 0, H = 0, dpr = 1;

  const khoa = (tu, ma) => `${tu}|${ma}`;

  // ---------- Vẽ ----------
  function datBut(n) {
    ctx.globalCompositeOperation = n.loai === 'tay' ? 'destination-out' : 'source-over';
    ctx.strokeStyle = n.loai === 'tay' ? '#000' : n.mau;
    ctx.fillStyle = ctx.strokeStyle;
    ctx.lineWidth = Math.max(1, (n.co / 1000) * W);
    ctx.lineCap = 'round';
    ctx.lineJoin = 'round';
  }
  function veChu(n) {
    const d = n.diem?.[0];
    if (!d || !n.chu) return;
    ctx.globalCompositeOperation = 'source-over';
    ctx.fillStyle = n.mau;
    ctx.textBaseline = 'top';
    ctx.font = `${Math.max(6, (n.co / 1000) * W)}px system-ui, -apple-system, "Segoe UI", Roboto, sans-serif`;
    ctx.fillText(String(n.chu), d[0] * W, d[1] * H);
  }
  // Vẽ các đoạn của nét từ điểm `tu` (0 = cả nét).
  function veDoan(n, tu = 0) {
    if (!W || !n.diem?.length) return;
    if (n.loai === 'chu') { if (tu === 0) veChu(n); return; }
    datBut(n);
    const ds = n.diem;
    if (ds.length === 1) {
      ctx.beginPath();
      ctx.arc(ds[0][0] * W, ds[0][1] * H, ctx.lineWidth / 2, 0, Math.PI * 2);
      ctx.fill();
      return;
    }
    const dau = Math.max(1, tu);
    ctx.beginPath();
    ctx.moveTo(ds[dau - 1][0] * W, ds[dau - 1][1] * H);
    for (let i = dau; i < ds.length; i++) ctx.lineTo(ds[i][0] * W, ds[i][1] * H);
    ctx.stroke();
  }
  function veLai() {
    if (!W) return;
    ctx.setTransform(1, 0, 0, 1, 0, 0);
    ctx.globalCompositeOperation = 'source-over';
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    for (const n of net.values()) veDoan(n, 0);
  }

  // Khung 16:9 vừa khít vùng chứa; điểm ảnh = kích thước CSS × devicePixelRatio. Đổi cỡ → vẽ lại toàn bộ.
  function vuaKhung() {
    const rong = vung.clientWidth, cao = vung.clientHeight;
    if (!rong || !cao) return;
    let w = rong, h = (rong * 9) / 16;
    if (h > cao) { h = cao; w = (cao * 16) / 9; }
    w = Math.floor(w); h = Math.floor(h);
    khung.style.width = w + 'px';
    khung.style.height = h + 'px';
    const d = window.devicePixelRatio || 1;
    if (w === W && h === H && d === dpr) return;
    W = w; H = h; dpr = d;
    canvas.width = Math.round(w * d);
    canvas.height = Math.round(h * d);
    veLai();
  }
  new ResizeObserver(vuaKhung).observe(vung);

  // ---------- Dữ liệu từ máy chủ ----------
  async function tai() {
    if (dangTai) return dangTai;
    lanTaiCuoi = Date.now();
    dangTai = (async () => {
      try {
        const kq = await api(apiLop('/bang'), { chuyen401: false });
        net.clear();
        for (const n of kq?.net || []) net.set(khoa(n.tu, n.ma), { ...n, diem: [...(n.diem || [])] });
        // Nét của mình đang vẽ dở (chưa gửi hết) vẫn giữ để không mất.
        for (const x of choGui) if (net.has(x.k) || x.daGui === 0) net.set(x.k, x.net);
        phienBanCuoi = Number(kq?.phienBan ?? -1);
        veLai();
        return kq;
      } catch { return null; } finally { dangTai = null; }
    })();
    return dangTai;
  }
  // Gộp: tối đa 1 lần tải / giây.
  function henTaiLai() {
    if (henTai) return;
    henTai = setTimeout(() => { henTai = null; tai(); }, Math.max(0, 1000 - (Date.now() - lanTaiCuoi)));
  }

  function nhanTin(tin) {
    if (!tin || typeof tin.phienBan !== 'number') return;
    if (tin.phienBan <= phienBanCuoi) return;
    if (tin.phienBan > phienBanCuoi + 1 || dangTai) { henTaiLai(); return; }
    if (tin.kieu === 'them' && tin.net) {
      const n = tin.net, k = khoa(n.tu, n.ma);
      const tuDiem = Number(tin.tuDiem) || 0;
      const moi = n.diem || [];
      let cu = net.get(k);
      if (!cu) {
        if (tuDiem > 0) { henTaiLai(); return; }   // lỡ phần đầu của nét
        cu = { ...n, diem: [] };
        net.set(k, cu);
      }
      const coSan = cu.diem.length;
      if (tuDiem > coSan) { henTaiLai(); return; }
      const bo = coSan - tuDiem;                     // phần trùng (nét của mình đã vẽ sẵn)
      if (bo < moi.length) {
        for (let i = bo; i < moi.length; i++) cu.diem.push(moi[i]);
        veDoan(cu, coSan);
      }
    } else if (tin.kieu === 'xoa-net') {
      const k = khoa(tin.tu, tin.ma);
      boGui(k);
      if (net.delete(k)) veLai();
    } else if (tin.kieu === 'xoa-het') {
      xoaCucBo(tin.chi);
    }
    phienBanCuoi = tin.phienBan;
  }

  function xoaCucBo(chi) {
    for (const [k, n] of net) if (chi !== 'hoc-sinh' || String(n.tu).startsWith('hv-')) { boGui(k); net.delete(k); }
    veLai();
  }

  // Nét đã bị xoá (hoàn tác, xoá nét học sinh, xoá hết) mà còn đoạn chưa gửi: thôi gửi, thôi vẽ tiếp vào nét đó
  // (gửi tiếp thì máy chủ tạo lại một mẩu của nét vừa xoá).
  function boGui(k) {
    for (let i = choGui.length - 1; i >= 0; i--) if (choGui[i].k === k) choGui.splice(i, 1);
    if (dangVe?.k === k) dangVe = null;
  }

  // ---------- Vẽ bằng chuột / bút / tay ----------
  const choGui = [];                // { k, net, daGui, xong, lanLoi }
  let dangGui = false, lanGuiCuoi = 0, henGui = null;
  let dangVe = null;                // { k, net, pointerId }

  const maMoi = () => {
    const b = new Uint8Array(12);
    crypto.getRandomValues(b);
    return [...b].map((x) => (x % 36).toString(36)).join('');
  };
  function toaDo(e) {
    const r = canvas.getBoundingClientRect();
    const kep = (v) => Math.round(Math.min(1, Math.max(0, v)) * 10000) / 10000;
    return [kep((e.clientX - r.left) / (r.width || 1)), kep((e.clientY - r.top) / (r.height || 1))];
  }

  function batDauNet(diem, chu = null) {
    const tu = banDanhTinh();
    const n = { tu, ma: maMoi(), loai: congCu.loai, mau: congCu.mau, co: congCu.co, diem: [diem], chu };
    const k = khoa(tu, n.ma);
    net.set(k, n);
    veDoan(n, 0);
    const x = { k, net: n, daGui: 0, xong: chu != null, lanLoi: 0 };
    choGui.push(x);
    henGuiSau(0);
    return x;
  }

  canvas.addEventListener('pointerdown', (e) => {
    if (e.button !== 0 || !coTheVe()) return;
    e.preventDefault();
    const d = toaDo(e);
    if (congCu.loai === 'chu') {
      // Hộp nhập trong trang (prompt của trình duyệt nhúng trả null ngay).
      nhapChu('Nhập chữ (tối đa 200 ký tự):').then((v) => {
        const chu = (v || '').trim().slice(0, 200);
        if (chu && coTheVe()) batDauNet(d, chu);
      });
      return;
    }
    try { canvas.setPointerCapture(e.pointerId); } catch { /* không sao */ }
    dangVe = { ...batDauNet(d), pointerId: e.pointerId };
  });
  canvas.addEventListener('pointermove', (e) => {
    if (!dangVe || e.pointerId !== dangVe.pointerId) return;
    const x = choGui.find((c) => c.k === dangVe.k);
    if (!x) { dangVe = null; return; }   // nét đã bị bỏ (POST lỗi)
    const ds = x.net.diem;
    const cu = ds.length;
    const gop = e.getCoalescedEvents?.() || [];
    for (const ev of gop.length ? gop : [e]) {
      const d = toaDo(ev), t = ds[ds.length - 1];
      if (Math.hypot(d[0] - t[0], d[1] - t[1]) < 0.002) continue;
      ds.push(d);
    }
    if (ds.length > cu) veDoan(x.net, cu);
    // Nét quá dài (máy chủ nhận tối đa 5000 điểm một nét): kết thúc nét này, vẽ tiếp bằng nét mới.
    if (ds.length >= 4990) {
      x.xong = true;
      dangVe = { ...batDauNet(ds[ds.length - 1]), pointerId: e.pointerId };
    }
    henGuiSau(150);
  });
  const ketThucVe = (e) => {
    if (!dangVe || e.pointerId !== dangVe.pointerId) return;
    const x = choGui.find((c) => c.k === dangVe.k);
    if (x) x.xong = true;
    dangVe = null;
    henGuiSau(0);
  };
  canvas.addEventListener('pointerup', ketThucVe);
  canvas.addEventListener('pointercancel', ketThucVe);

  function henGuiSau(ms) {
    if (henGui || dangGui) return;
    henGui = setTimeout(() => { henGui = null; guiTiep(); }, Math.max(ms, 150 - (Date.now() - lanGuiCuoi), 0));
  }

  // Gửi lần lượt (một yêu cầu một lúc, ≥ 150 ms giữa hai lần, ≤ 100 điểm mỗi lần) để máy chủ nối đúng thứ tự.
  async function guiTiep() {
    if (dangGui) return;
    while (choGui.length && choGui[0].xong && choGui[0].daGui >= choGui[0].net.diem.length) choGui.shift();
    const x = choGui[0];
    if (!x || x.daGui >= x.net.diem.length) return;
    const doi = 150 - (Date.now() - lanGuiCuoi);
    if (doi > 0) { henGuiSau(doi); return; }
    const n = x.net;
    const diem = n.diem.slice(x.daGui, x.daGui + 100);
    const than = { ma: n.ma, loai: n.loai, mau: n.mau, co: n.co, diem };
    if (n.loai === 'chu') than.chu = n.chu;
    dangGui = true;
    lanGuiCuoi = Date.now();
    let doiThem = 0;
    try {
      await api(apiLop('/bang/net'), { method: 'POST', body: than });
      x.daGui += diem.length;
      x.lanLoi = 0;
    } catch (err) {
      const conGui = choGui.includes(x);   // nét có thể vừa bị xoá trong lúc gửi
      // 429 (lớp đông người vẽ cùng lúc), lỗi mạng, 5xx: giữ nét, gửi lại đúng đoạn này sau một lúc.
      if (conGui && (err.status === 429 || err.status === 0 || err.status >= 500) && x.lanLoi < 8) {
        x.lanLoi++;
        doiThem = Math.min(3000, 300 * 2 ** (x.lanLoi - 1)) + Math.floor(Math.random() * 400);
      } else {
        // 400 / 403 / 413 (hoặc thử lại mãi không được): bỏ nét. Phần đầu đã gửi thì máy chủ còn giữ → tải lại cho khớp.
        boGui(x.k);
        if (net.delete(x.k)) veLai();
        if (x.daGui > 0) tai();
        if (err.status !== 401) thongBao(err.message, 'loi');
      }
    } finally {
      dangGui = false;
    }
    if (doiThem) { lanGuiCuoi = Date.now() + doiThem - 150; henGuiSau(doiThem); return; }
    if (choGui.length) henGuiSau(choGui[0].daGui < choGui[0].net.diem.length || !choGui[0].xong ? 150 : 0);
  }

  // Đợi gửi hết các nét đã vẽ xong (tối đa vài giây) trước khi hoàn tác, để hoàn tác đúng nét mới nhất trên máy chủ.
  async function doiGuiXong() {
    const het = Date.now() + 5000;
    while (Date.now() < het && (dangGui || choGui.some((x) => x.xong && x.daGui < x.net.diem.length))) {
      if (!dangGui && !henGui) henGuiSau(0);
      await new Promise((r) => setTimeout(r, 50));
    }
  }

  // ---------- Thao tác ----------
  async function hoanTac() {
    try {
      await doiGuiXong();
      const kq = await api(apiLop('/bang/hoan-tac'), { method: 'POST' });
      if (kq?.ma) {
        const k = khoa(banDanhTinh(), kq.ma);
        boGui(k);
        if (net.delete(k)) veLai();
      } else thongBao('Không còn nét nào của bạn để hoàn tác');
    } catch (err) { thongBao(err.message, 'loi'); }
  }
  async function xoa(chi) {
    try {
      const kq = await api(apiLop('/bang' + (chi === 'hoc-sinh' ? '?chi=hoc-sinh' : '')), { method: 'DELETE' });
      // Không xoá lại khi tin xoa-het đã tới trước (có thể đã có nét mới sau lần xoá): chỉ xoá nếu đây đúng là bản kế tiếp.
      const pb = Number(kq?.phienBan);
      if (Number.isFinite(pb) && pb > phienBanCuoi) {
        if (pb === phienBanCuoi + 1) { xoaCucBo(chi === 'hoc-sinh' ? 'hoc-sinh' : 'tat-ca'); phienBanCuoi = pb; }
        else henTaiLai();
      }
    } catch (err) { thongBao(err.message, 'loi'); }
  }

  return {
    vung, canvas, congCu, tai, nhanTin, hoanTac, xoa, veLai,
    capNhatVe() { vung.classList.toggle('ve-duoc', !!coTheVe()); },
    get soNet() { return net.size; },
    get coNetCuaToi() { const tu = banDanhTinh(); for (const n of net.values()) if (n.tu === tu) return true; return false; },
    get phienBan() { return phienBanCuoi; },
  };
}

// Thanh công cụ của bảng. nguoiDay: thêm Tẩy, Chữ, Xoá nét học sinh, Xoá hết, "Cho học sinh vẽ".
// Trả { el, capNhat(bangTT) } — bangTT = trangThai.bang.
function taoThanhBang(bang, { nguoiDay, apiLop, id }) {
  const el = taoTheTag('div', { class: 'thanh-bang', id, role: 'toolbar', 'aria-label': 'Công cụ bảng trắng' });
  const nhomCo = taoTheTag('span', { class: 'nhom-cong-cu co-net' });
  const nutLoai = {};
  const nutMau = [];

  const coCua = (loai) => (loai === 'tay' ? CO_TAY : loai === 'chu' ? CO_CHU : CO_BUT);
  function veCo() {
    const ds = coCua(bang.congCu.loai);
    if (!ds.includes(bang.congCu.co)) bang.congCu.co = ds[Math.min(1, ds.length - 1)];
    thayCon(nhomCo, ds.map((co) => taoTheTag('button', {
      type: 'button', class: 'co' + (co === bang.congCu.co ? ' dang' : ''), 'data-co': String(co), title: 'Cỡ ' + co,
      onclick: () => { bang.congCu.co = co; veCo(); },
    }, taoTheTag('span', { class: 'cham' }))));
    nhomCo.querySelectorAll('.cham').forEach((c, i) => {
      const px = Math.min(18, Math.max(3, ds[i] / (bang.congCu.loai === 'but' ? 1 : 4.5)));
      c.style.width = px + 'px'; c.style.height = px + 'px';
    });
  }
  function chonLoai(loai) {
    bang.congCu.loai = loai;
    for (const [k, b] of Object.entries(nutLoai)) b.classList.toggle('dang', k === loai);
    veCo();
  }
  function chonMau(mau) {
    bang.congCu.mau = mau;
    if (bang.congCu.loai === 'tay') chonLoai('but');
    nutMau.forEach((b) => b.classList.toggle('dang', b.dataset.mau === mau));
  }

  const loai = nguoiDay ? [['but', '✏️ Bút'], ['tay', '🧽 Tẩy'], ['chu', '🔤 Chữ']] : [['but', '✏️ Bút']];
  const nhomLoai = taoTheTag('span', { class: 'nhom-cong-cu' }, loai.map(([k, ten]) => (nutLoai[k] = taoTheTag('button', {
    type: 'button', 'data-loai': k, onclick: () => chonLoai(k),
  }, ten))));
  const nhomMau = taoTheTag('span', { class: 'nhom-cong-cu mau' }, MAU_BANG.map((mau) => {
    const b = taoTheTag('button', { type: 'button', class: 'o-mau', 'data-mau': mau, title: TEN_MAU[mau] || mau, 'aria-label': 'Màu ' + (TEN_MAU[mau] || mau), onclick: () => chonMau(mau) });
    b.style.background = mau;
    nutMau.push(b);
    return b;
  }));
  const nutHoanTac = taoTheTag('button', { type: 'button', class: 'hoan-tac', title: 'Xoá nét mới nhất của bạn', onclick: () => bang.hoanTac() }, '↶ Hoàn tác');

  let oChoVe = null;
  const phanGv = [];
  if (nguoiDay) {
    oChoVe = taoTheTag('input', { type: 'checkbox', id: 'cho-hs-ve' });
    oChoVe.onchange = async () => {
      const hocSinhVe = oChoVe.checked;
      try { await api(apiLop('/bang/che-do'), { method: 'PUT', body: { hocSinhVe } }); }
      catch (err) { oChoVe.checked = !hocSinhVe; thongBao(err.message, 'loi'); }
    };
    phanGv.push(
      taoTheTag('button', { type: 'button', class: 'xoa-hs', onclick: () => bang.xoa('hoc-sinh') }, 'Xoá nét học sinh'),
      taoTheTag('button', { type: 'button', class: 'nguy xoa-het', onclick: async () => { if (await xacNhan('Xoá hết bảng trắng? Mọi người sẽ mất các nét đã vẽ.')) bang.xoa(); } }, 'Xoá hết'),
      taoTheTag('label', { class: 'cong-tac' }, oChoVe, ' Cho học sinh vẽ'));
  }
  thayCon(el, nhomLoai, nhomMau, nhomCo, nutHoanTac, phanGv);
  chonLoai('but');
  chonMau(bang.congCu.mau);

  return {
    el,
    capNhat(bangTT) { if (oChoVe) oChoVe.checked = !!bangTT?.hocSinhVe; },
  };
}
