'use strict';
// (mục 57) Câu hỏi trắc nghiệm / bình chọn nhanh, dùng chung cho trang học sinh và người dạy.
// Máy chủ giữ dữ liệu (chỉ trong buổi), kiểm hợp lệ, phát qua LiveKit: `cau-hoi` (cả lớp, không đáp án khi đang mở),
// `cau-hoi-gv` (người dạy, đủ), `cau-hoi-tl` (người dạy, mỗi lần học sinh trả lời). Không dùng innerHTML: dựng bằng taoTheTag.

const CauHoiChung = {
  chu: (i) => String.fromCharCode(65 + i),
  // Đếm ngược tới hetLuc (ISO, giờ máy chủ). null = không hẹn giờ.
  conLai(hetLuc) {
    if (!hetLuc) return null;
    return Math.max(0, Math.ceil((Date.parse(hetLuc) - bayGio()) / 1000));
  },
  // Học sinh chọn đúng y tập đáp án đúng.
  dung(dapAn, chon) {
    if (!dapAn || !dapAn.length || !chon) return null;
    const a = [...dapAn].sort(), b = [...chon].sort();
    return a.length === b.length && a.every((x, i) => x === b[i]);
  },
  // Biểu đồ thanh (HTML thuần): dem[i] / tong, đánh dấu đáp án đúng, lựa chọn của mình.
  bieuDo(luaChon, dem, tong, { dapAn = null, cuaToi = null } = {}) {
    return taoTheTag('ol', { class: 'ch-bieu-do' }, luaChon.map((lc, i) => {
      const n = dem?.[i] || 0;
      const pt = tong > 0 ? Math.round((n * 100) / tong) : 0;
      const dung = dapAn?.includes(i), minh = cuaToi?.includes(i);
      const thanh = taoTheTag('span', { class: 'ch-thanh' });
      thanh.style.width = pt + '%';
      return taoTheTag('li', { class: 'ch-cot' + (dung ? ' dung' : '') + (minh ? ' minh' : ''), title: `${n} em (${pt}%)` },
        taoTheTag('span', { class: 'ch-nhan' }, `${CauHoiChung.chu(i)}. ${lc}`, dung ? ' ✓' : '', minh ? ' (bạn chọn)' : ''),
        taoTheTag('span', { class: 'ch-ray' }, thanh),
        taoTheTag('span', { class: 'ch-so' }, `${n} · ${pt}%`));
    }));
  },
  // (mục 59) Bảng xếp hạng thi đua: dong = [{ hang, hoTen, diem, soDung? }]; toi = danh tính của mình (tô đậm), hoặc null.
  bangXepHang(dong, { toi = null, soCau = null } = {}) {
    const huy = ['🥇', '🥈', '🥉'];
    return taoTheTag('ol', { class: 'ch-bxh' }, dong.map((d) => taoTheTag('li', { class: 'ch-bxh-dong' + (toi && d.danhTinh === toi ? ' minh' : '') },
      taoTheTag('span', { class: 'ch-bxh-hang' }, huy[d.hang - 1] || String(d.hang)),
      taoTheTag('span', { class: 'ch-bxh-ten' }, d.hoTen),
      d.soDung != null && soCau != null ? taoTheTag('span', { class: 'ch-so' }, `${d.soDung}/${soCau} đúng`) : null,
      taoTheTag('b', { class: 'ch-bxh-diem' }, CauHoiChung.diem(d.diem)))));
  },
  diem: (n) => `${(n || 0).toLocaleString('vi-VN')} điểm`,
};

// ---------------- Học sinh ----------------
// goc: phần tử chứa thẻ nổi (thẻ tự ẩn khi không có câu hỏi).
function taoCauHoiHocSinh({ apiLop, goc }) {
  let cau = null;          // CauHoiHsDto mới nhất
  let chon = new Set();    // đang chọn (chưa gửi)
  let anId = null;         // đã bấm ✕ ẩn kết quả của câu này
  let thuNho = false;
  let dangGui = false;
  let loi = '';
  let hoiDiemId = null;    // (mục 59) đã hỏi máy chủ điểm / hạng của câu thi đua này
  let hoiXongId = null;    // đã có bản riêng (biết hạng, hoặc biết em chưa có điểm) của câu này

  const the = taoTheTag('section', { class: 'ch-the', role: 'dialog', 'aria-label': 'Câu hỏi của thầy cô', hidden: true });
  goc.append(the);
  setInterval(() => { if (cau && !cau.dong && cau.hetLuc && !the.hidden) veDemNguoc(); }, 1000);

  // rieng = dữ liệu từ GET / POST của chính em (có phần riêng: lựa chọn, điểm, hạng); tin LiveKit phát cả lớp thì không.
  function datCau(moi, rieng = false) {
    if (!moi) return;
    if (cau && moi.id !== cau.id && moi.stt < cau.stt) return;   // tin cũ tới trễ
    if (!cau || moi.id !== cau.id) {
      chon = new Set(moi.cuaToi || []);
      thuNho = false;
      loi = '';
      cau = moi;
    } else {
      // Tin phát cả lớp không có phần riêng: giữ lựa chọn, điểm, hạng của mình đã biết.
      const cuaToi = moi.cuaToi ?? cau.cuaToi ?? null;
      const bxh = moi.bangXepHang ? { ...moi.bangXepHang, toi: moi.bangXepHang.toi ?? cau.bangXepHang?.toi ?? null } : null;
      cau = { ...moi, cuaToi, dung: moi.dung ?? (moi.dong ? CauHoiChung.dung(moi.dapAnDung, cuaToi) : null),
        diem: moi.diem ?? cau.diem ?? null, bangXepHang: bxh };
      if (!cau.dong && cuaToi && !chon.size) chon = new Set(cuaToi);
    }
    // (mục 59) Câu thi đua vừa đóng qua tin cả lớp: chưa biết điểm / hạng của mình → hỏi máy chủ một lần, rải trong 1,5 s để cả lớp
    // không gọi cùng lúc. Bản riêng mà `toi` = null nghĩa là em chưa có điểm thi đua nào.
    if (cau.dong && cau.thiDua) {
      if (rieng) hoiXongId = cau.id;
      else if (cau.bangXepHang && !cau.bangXepHang.toi && hoiDiemId !== cau.id && hoiXongId !== cau.id) {
        hoiDiemId = cau.id;
        setTimeout(tai, Math.random() * 1500);
      }
    }
    if (cau.dong && cau.id !== anId) thuNho = false;   // công bố kết quả: mở ra cho em thấy
    ve();
  }

  async function tai() {
    try { const r = await api(apiLop('/cau-hoi'), { chuyen401: false }); if (r?.hienTai) datCau(r.hienTai, true); }
    catch { /* chưa có câu hỏi cũng được */ }
  }

  async function gui() {
    if (!cau || cau.dong || !chon.size || dangGui) return;
    dangGui = true; loi = ''; ve();
    try {
      const r = await api(apiLop(`/cau-hoi/${encodeURIComponent(cau.id)}/tra-loi`), { method: 'POST', body: { chon: [...chon] } });
      datCau(r, true);
    } catch (err) {
      loi = err.message;
      if (err.status === 409) tai();   // câu đã đóng: lấy kết quả
    } finally { dangGui = false; ve(); }
  }

  function veDemNguoc() {
    const e = $('.ch-dem', the);
    const s = CauHoiChung.conLai(cau?.hetLuc);
    if (e && s != null) e.textContent = s > 0 ? `⏱ ${dinhDangGiay(s)}` : '⏱ Hết giờ';
  }

  function ve() {
    if (!cau || (cau.dong && cau.id === anId)) { the.hidden = true; return; }
    the.hidden = false;
    the.classList.toggle('thu-nho', thuNho);
    const tieuDe = cau.dong ? (cau.binhChon ? 'Kết quả bình chọn' : 'Kết quả câu hỏi') : (cau.binhChon ? 'Bình chọn' : 'Câu hỏi');
    const dau = taoTheTag('header', { class: 'ch-dau' },
      taoTheTag('b', {}, `❓ ${tieuDe} ${cau.stt}`),
      !cau.dong && cau.hetLuc ? taoTheTag('span', { class: 'ch-dem', role: 'timer' }) : null,
      taoTheTag('span', { class: 'gian' }),
      taoTheTag('button', { type: 'button', class: 'ch-nut-nho', title: thuNho ? 'Mở câu hỏi' : 'Thu nhỏ', 'aria-label': thuNho ? 'Mở câu hỏi' : 'Thu nhỏ',
        onclick: () => { thuNho = !thuNho; ve(); } }, thuNho ? '▢' : '–'),
      cau.dong ? taoTheTag('button', { type: 'button', class: 'ch-nut-nho', title: 'Đóng', 'aria-label': 'Đóng', onclick: () => { anId = cau.id; ve(); } }, '✕') : null);
    if (thuNho) { thayCon(the, dau); veDemNguoc(); return; }
    const noiDung = taoTheTag('p', { class: 'ch-noi-dung' }, cau.noiDung);
    let than;
    if (!cau.dong) {
      const kieu = cau.nhieuDapAn ? 'checkbox' : 'radio';
      const khoa = cau.thiDua && !!cau.cuaToi;   // (mục 59) câu thi đua: gửi một lần
      than = [
        cau.thiDua ? taoTheTag('p', { class: 'ch-thi-dua' }, '🏆 Thi đua: đúng và càng nhanh càng nhiều điểm (tối đa 1.000). Chỉ gửi được một lần.') : null,
        cau.nhieuDapAn ? taoTheTag('p', { class: 'phu nho' }, 'Chọn một hoặc nhiều đáp án') : null,
        taoTheTag('div', { class: 'ch-lua-chon', role: cau.nhieuDapAn ? 'group' : 'radiogroup' }, cau.luaChon.map((lc, i) => {
          const o = taoTheTag('input', { type: kieu, name: 'ch-' + cau.id, value: String(i), checked: chon.has(i), disabled: khoa,
            onchange: (e) => {
              if (!cau.nhieuDapAn) chon = new Set();
              if (e.target.checked) chon.add(i); else chon.delete(i);
              ve();
            } });
          return taoTheTag('label', { class: 'ch-chon' + (chon.has(i) ? ' dang' : '') }, o, taoTheTag('b', {}, CauHoiChung.chu(i) + '.'), ' ', lc);
        })),
        taoTheTag('div', { class: 'hang-nut' },
          khoa ? null : taoTheTag('button', { type: 'button', class: 'chinh', disabled: !chon.size || dangGui, onclick: gui },
            cau.cuaToi ? 'Đổi đáp án' : 'Gửi'),
          taoTheTag('span', { class: 'phu nho' }, !cau.cuaToi ? ''
            : 'Đã gửi: ' + cau.cuaToi.map(CauHoiChung.chu).join(', ') + (khoa ? ' — chờ thầy cô công bố kết quả' : ' (đổi được tới khi đóng)'))),
      ];
    } else {
      const ketLuan = cau.binhChon ? (cau.cuaToi ? 'Bạn đã chọn ' + cau.cuaToi.map(CauHoiChung.chu).join(', ') : 'Bạn chưa trả lời')
        : !cau.cuaToi ? 'Bạn chưa trả lời câu này'
          : (cau.dung ? '✓ Bạn trả lời đúng!' : '✗ Chưa đúng')
            + (cau.thiDua && cau.diem != null ? ` +${CauHoiChung.diem(cau.diem)}` : '');
      const bxh = cau.thiDua ? cau.bangXepHang : null;
      than = [
        taoTheTag('p', { class: 'ch-ket-luan' + (cau.dung === true ? ' dung' : cau.dung === false ? ' sai' : '') }, ketLuan),
        // (mục 59) Bảng xếp hạng buổi sau câu thi đua: top cả lớp (trừ khi thầy cô ẩn kết quả) + hạng của mình.
        bxh ? taoTheTag('div', { class: 'ch-bxh-khung' },
          taoTheTag('b', {}, `🏆 Bảng xếp hạng (${bxh.soCau} câu thi đua)`),
          // Top không có danh tính bạn khác: nhận ra dòng của mình qua hạng + tên.
          bxh.top?.length ? CauHoiChung.bangXepHang(bxh.top.map((d) => (bxh.toi && d.hang === bxh.toi.hang && d.hoTen === bxh.toi.hoTen
            ? { ...d, danhTinh: bxh.toi.danhTinh } : d)), { toi: bxh.toi?.danhTinh }) : null,
          taoTheTag('p', { class: 'ch-bxh-toi' }, bxh.toi
            ? `Bạn: hạng ${bxh.toi.hang}/${bxh.soNguoi} · ${CauHoiChung.diem(bxh.toi.diem)}`
            : hoiXongId === cau.id ? 'Bạn chưa có điểm thi đua' : 'Đang lấy hạng của bạn…')) : null,
        cau.ketQua ? CauHoiChung.bieuDo(cau.luaChon, cau.ketQua.dem, cau.ketQua.soTraLoi, { dapAn: cau.dapAnDung, cuaToi: cau.cuaToi })
          : taoTheTag('ol', { class: 'ch-dap-an' }, cau.luaChon.map((lc, i) => taoTheTag('li', {
            class: (cau.dapAnDung?.includes(i) ? 'dung' : '') + (cau.cuaToi?.includes(i) ? ' minh' : '') },
          `${CauHoiChung.chu(i)}. ${lc}`, cau.dapAnDung?.includes(i) ? ' ✓' : '', cau.cuaToi?.includes(i) ? ' (bạn chọn)' : ''))),
        cau.ketQua ? taoTheTag('p', { class: 'phu nho' }, `${cau.ketQua.soTraLoi} bạn đã trả lời`) : null,
      ];
    }
    thayCon(the, dau, noiDung, than, loi ? taoTheTag('p', { class: 'loi nho', role: 'alert' }, loi) : null);
    veDemNguoc();
  }

  return {
    tai,
    nhan: (tin) => datCau(tin),
    // Kết thúc lớp: bỏ thẻ.
    xoa: () => { cau = null; ve(); },
  };
}

// ---------------- Người dạy ----------------
// vung: phần tử bảng bên "Câu hỏi"; layHocVien: () → [{ danhTinh, hoTen }] (danh sách lớp, để biết ai chưa trả lời).
const MAU_CAU_HOI = [
  { ten: 'Đúng / Sai', noiDung: '', luaChon: ['Đúng', 'Sai'] },
  { ten: 'A / B / C / D', noiDung: '', luaChon: ['A', 'B', 'C', 'D'] },
  { ten: 'Em hiểu chưa?', noiDung: 'Em hiểu bài chưa?', luaChon: ['Hiểu rồi', 'Chưa hiểu'], binhChon: true },
  { ten: '🏆 Thi đua A/B/C/D', noiDung: '', luaChon: ['A', 'B', 'C', 'D'], thiDua: true },
];

function taoCauHoiNguoiDay({ apiLop, vung, layHocVien, baoMoi }) {
  const ds = new Map();   // id → CauHoiGvDto (thứ tự chèn = stt)
  let bxh = [];           // (mục 59) bảng xếp hạng thi đua cả buổi, máy chủ tính (GET /cau-hoi)
  let form = moiForm();
  let dangGui = false;

  function moiForm(mau) {
    return { noiDung: mau?.noiDung || '', luaChon: [...(mau?.luaChon || ['', ''])], dung: new Set(), nhieu: false,
      hen: mau?.thiDua ? 30 : 0, an: false, thiDua: !!mau?.thiDua };
  }

  setInterval(() => {
    const c = hienTai();
    if (c && !c.dong && c.hetLuc && !vung.hidden) { const e = $('.ch-dem', vung); const s = CauHoiChung.conLai(c.hetLuc); if (e && s != null) e.textContent = s > 0 ? `⏱ ${dinhDangGiay(s)}` : '⏱ Hết giờ'; }
  }, 1000);

  const hienTai = () => [...ds.values()].at(-1) || null;
  const dangMo = () => { const c = hienTai(); return !!c && !c.dong; };

  function datCau(c) {
    if (!c?.id) return;
    const cu = ds.get(c.id);
    // Giữ câu trả lời tới qua cau-hoi-tl sau khi bản này được dựng (tin tới không theo thứ tự).
    if (cu && !c.dong) for (const t of cu.traLoi) if (!c.traLoi.some((x) => x.danhTinh === t.danhTinh)) c.traLoi.push(t);
    ds.set(c.id, c);
    tinhLai(c);
    ve();
    if (c.dong && c.thiDua && !cu?.dong) tai();   // (mục 59) vừa đóng câu thi đua: lấy bảng xếp hạng mới
  }

  function tinhLai(c) {
    const dem = c.luaChon.map(() => 0);
    for (const t of c.traLoi) for (const i of t.chon) dem[i]++;
    c.ketQua = { soTraLoi: c.traLoi.length, dem };
  }

  function nhanTraLoi({ id, traLoi }) {
    const c = ds.get(id);
    if (!c || !traLoi || c.dong) return;
    const i = c.traLoi.findIndex((x) => x.danhTinh === traLoi.danhTinh);
    if (i >= 0) c.traLoi[i] = traLoi; else c.traLoi.push(traLoi);
    tinhLai(c);
    ve();
  }

  async function tai() {
    try {
      const r = await api(apiLop('/cau-hoi'), { chuyen401: false });
      ds.clear();
      for (const c of r?.ds || []) { tinhLai(c); ds.set(c.id, c); }
      bxh = r?.bangXepHang || [];
      ve();
    } catch { /* thử lại khi kết nối lại */ }
  }

  async function guiCauHoi() {
    if (dangGui) return;
    const luaChon = form.luaChon.map((x) => x.trim());
    const body = {
      noiDung: form.noiDung.trim(), luaChon, nhieuDapAn: form.nhieu, dapAnDung: [...form.dung].sort(),
      henGiay: form.hen || null, anKetQua: form.an, tinhDiem: form.thiDua,
    };
    dangGui = true; ve();
    try {
      datCau(await api(apiLop('/cau-hoi'), { method: 'POST', body }));
      form = moiForm();
      baoMoi?.(`Đã gửi câu hỏi cho cả lớp`);
    } catch (err) { thongBao(err.message, 'loi'); }
    finally { dangGui = false; ve(); }
  }

  async function dong(c) {
    try { datCau(await api(apiLop(`/cau-hoi/${encodeURIComponent(c.id)}/dong`), { method: 'POST' })); }
    catch (err) { thongBao(err.message, 'loi'); }
  }

  function veForm() {
    const f = form;
    const mau = taoTheTag('div', { class: 'ch-mau' }, taoTheTag('span', { class: 'phu nho' }, 'Mẫu nhanh:'),
      MAU_CAU_HOI.map((m) => taoTheTag('button', { type: 'button', onclick: () => { form = moiForm(m); ve(); } }, m.ten)));
    const o = taoTheTag('textarea', { class: 'ch-o-cau', rows: 2, maxlength: 300, placeholder: 'Nội dung câu hỏi',
      oninput: (e) => { f.noiDung = e.target.value; } });
    o.value = f.noiDung;
    const dongLc = f.luaChon.map((lc, i) => {
      const nhap = taoTheTag('input', { maxlength: 100, placeholder: 'Lựa chọn ' + CauHoiChung.chu(i), 'aria-label': 'Lựa chọn ' + CauHoiChung.chu(i),
        oninput: (e) => { f.luaChon[i] = e.target.value; } });
      nhap.value = lc;
      return taoTheTag('div', { class: 'ch-dong-lc' },
        taoTheTag('b', {}, CauHoiChung.chu(i)), nhap,
        taoTheTag('label', { class: 'ch-dung-lc', title: 'Đáp án đúng' }, taoTheTag('input', { type: 'checkbox', checked: f.dung.has(i),
          onchange: (e) => {
            if (!f.nhieu) f.dung.clear();
            if (e.target.checked) f.dung.add(i); else f.dung.delete(i);
            if (!f.dung.size) f.thiDua = false;   // thi đua cần đáp án đúng
            ve();
          } }), 'Đúng'),
        f.luaChon.length > 2 ? taoTheTag('button', { type: 'button', class: 'ch-nut-nho', title: 'Bỏ lựa chọn', 'aria-label': 'Bỏ lựa chọn ' + CauHoiChung.chu(i),
          onclick: () => {
            f.luaChon.splice(i, 1);
            f.dung = new Set([...f.dung].filter((x) => x !== i).map((x) => (x > i ? x - 1 : x)));
            if (!f.dung.size) f.thiDua = false;
            ve();
          } }, '✕') : null);
    });
    const hen = taoTheTag('select', { onchange: (e) => { f.hen = Number(e.target.value); } },
      [[0, 'Không hẹn giờ'], [15, '15 giây'], [30, '30 giây'], [60, '60 giây'], [120, '120 giây']].map(([v, t]) =>
        taoTheTag('option', { value: v, selected: f.hen === v, disabled: v === 0 && f.thiDua }, t)));
    // (mục 59) Thi đua kiểu Kahoot: cần đáp án đúng và hẹn giờ (điểm tính theo thời gian trả lời).
    const thiDua = taoTheTag('label', { class: 'ch-tuy-chon', title: f.dung.size ? '' : 'Chọn đáp án đúng trước' },
      taoTheTag('input', { type: 'checkbox', checked: f.thiDua, disabled: !f.dung.size && !f.thiDua,
        onchange: (e) => { f.thiDua = e.target.checked; if (f.thiDua && !f.hen) f.hen = 30; ve(); } }),
      '🏆 Thi đua: tính điểm theo tốc độ, mỗi em gửi một lần');
    return taoTheTag('form', { class: 'ch-form', onsubmit: (e) => { e.preventDefault(); guiCauHoi(); } },
      mau, o, dongLc,
      f.luaChon.length < 6 ? taoTheTag('button', { type: 'button', onclick: () => { f.luaChon.push(''); ve(); } }, '+ Thêm lựa chọn') : null,
      taoTheTag('label', { class: 'ch-tuy-chon' }, taoTheTag('input', { type: 'checkbox', checked: f.nhieu,
        onchange: (e) => { f.nhieu = e.target.checked; if (!f.nhieu && f.dung.size > 1) f.dung = new Set([[...f.dung][0]]); ve(); } }), 'Cho chọn nhiều đáp án'),
      taoTheTag('label', { class: 'ch-tuy-chon' }, taoTheTag('input', { type: 'checkbox', checked: f.an, onchange: (e) => { f.an = e.target.checked; } }),
        'Ẩn kết quả cả lớp với học sinh'),
      thiDua,
      taoTheTag('label', { class: 'ch-tuy-chon' }, 'Hẹn giờ ', hen),
      taoTheTag('p', { class: 'phu nho' }, f.thiDua && !f.dung.size ? 'Thi đua: đánh dấu đáp án "Đúng" trước khi gửi.' : f.thiDua ? 'Thi đua: đúng được 500–1.000 điểm (càng nhanh càng nhiều), sai 0 điểm; đóng câu thì cả lớp thấy bảng xếp hạng.'
        : f.dung.size ? 'Trắc nghiệm: học sinh thấy đáp án đúng khi đóng câu hỏi.' : 'Không chọn đáp án đúng = bình chọn.'),
      taoTheTag('button', { class: 'chinh', disabled: dangGui || dangMo() }, dangMo() ? 'Đóng câu đang mở trước' : 'Gửi câu hỏi'));
  }

  function veKetQua(c, mo) {
    const hs = layHocVien();
    const tong = Math.max(hs.length, c.traLoi.length);
    const daTl = new Set(c.traLoi.map((t) => t.danhTinh));
    const chua = hs.filter((h) => !daTl.has(h.danhTinh));
    const loai = (c.thiDua ? '🏆 Thi đua · ' : '') + (c.binhChon ? 'Bình chọn' : c.nhieuDapAn ? 'Nhiều đáp án' : 'Một đáp án');
    const ai = c.luaChon.map((lc, i) => {
      const ten = c.traLoi.filter((t) => t.chon.includes(i)).map((t) => (c.thiDua ? `${t.hoTen} (${t.diem ?? 0})` : t.hoTen));
      return ten.length ? taoTheTag('li', {}, taoTheTag('b', {}, `${CauHoiChung.chu(i)}: `), ten.join(', ')) : null;
    });
    return taoTheTag('details', { class: 'ch-ket-qua' + (c.dong ? '' : ' dang-mo'), open: mo },
      taoTheTag('summary', {}, taoTheTag('b', {}, `Câu ${c.stt}`), ` · ${loai}`, c.dong ? (c.tuDong ? ' · hết giờ' : ' · đã đóng') : ' · đang mở',
        ` · ${c.traLoi.length}/${tong} đã trả lời`),
      taoTheTag('p', { class: 'ch-noi-dung' }, c.noiDung),
      !c.dong ? taoTheTag('div', { class: 'hang-nut' },
        c.hetLuc ? taoTheTag('span', { class: 'ch-dem', role: 'timer' }) : null,
        taoTheTag('button', { type: 'button', class: 'nguy', onclick: () => dong(c) }, 'Đóng & công bố kết quả')) : null,
      c.anKetQua ? taoTheTag('p', { class: 'phu nho' }, 'Học sinh không thấy kết quả cả lớp (chỉ đáp án và đúng / sai của mình).') : null,
      CauHoiChung.bieuDo(c.luaChon, c.ketQua?.dem, c.traLoi.length, { dapAn: c.dapAnDung }),
      taoTheTag('ul', { class: 'ch-ai-chon' }, ai,
        chua.length ? taoTheTag('li', { class: 'phu' }, taoTheTag('b', {}, `Chưa trả lời (${chua.length}): `), chua.map((h) => h.hoTen).join(', ')) : null));
  }

  function ve() {
    const cac = [...ds.values()];
    const cuoi = cac.at(-1);
    thayCon(vung,
      taoTheTag('div', { class: 'hang-nut' }, taoTheTag('b', {}, 'Câu hỏi nhanh'), taoTheTag('span', { class: 'gian' }),
        cac.length ? taoTheTag('a', { href: apiLop('/cau-hoi/csv'), download: '' }, '⬇ Tải CSV') : null),
      cuoi && !cuoi.dong ? veKetQua(cuoi, true) : veForm(),
      // (mục 59) Bảng xếp hạng thi đua cả buổi (đủ mọi em có điểm); học sinh chỉ thấy top 5 + hạng của mình.
      bxh.length ? taoTheTag('details', { class: 'ch-ket-qua ch-bxh-khung', open: true },
        taoTheTag('summary', {}, taoTheTag('b', {}, '🏆 Bảng xếp hạng thi đua'),
          ` · ${cac.filter((c) => c.thiDua && c.dong).length} câu · ${bxh.length} em`),
        CauHoiChung.bangXepHang(bxh, { soCau: cac.filter((c) => c.thiDua && c.dong).length })) : null,
      cac.length ? taoTheTag('p', { class: 'phu nho' }, 'Kết quả chỉ giữ trong buổi: kết thúc lớp là xoá. Tải CSV trước khi kết thúc.') : null,
      [...cac].reverse().filter((c) => c !== cuoi || c.dong).map((c, i) => veKetQua(c, i === 0 && c === cuoi)));
  }

  ve();
  return {
    tai,
    nhan(topic, tin) {
      if (topic === 'cau-hoi-gv') datCau(tin);
      else if (topic === 'cau-hoi-tl') nhanTraLoi(tin);
    },
    veLai: ve,
  };
}

if (typeof module !== 'undefined') module.exports = { CauHoiChung };
