import { escapeHtml, markdown, layJson, layToi, hienNguoiDung, thoiGian, TEN_TRANG_THAI } from "../app.js";
import { taoTrinhSoan } from "../trinh-soan.js";

let soanCu = null;   // trình xem code của câu hỏi đang mở (huỷ khi mở câu khác để không rò bộ nhớ)

const $ = id => document.getElementById(id);
const toi = await layToi();
if (!toi.dangNhap) location.href = `/dang-nhap.html?tiep=${encodeURIComponent("/thay-co/" + location.hash)}`;
hienNguoiDung($("nguoi-dung"));
$("link-qldt").href = toi.diaChiQldt ?? "#";
$("link-qldt").target = "_blank";
$("link-qldt").onclick = async e => {
  e.preventDefault();
  // Mở tab ngay lúc bấm (mở sau await dễ bị chặn popup), kiểm tra xong mới điều hướng tab đó.
  const tab = window.open("about:blank", "_blank");
  const kt = await layJson("/api/qldt/kiem-tra").catch(() => ({ chay: false, diaChi: toi.diaChiQldt }));
  if (kt.chay) { if (tab) { tab.opener = null; tab.location.href = kt.diaChi; } else window.open(kt.diaChi, "_blank", "noopener"); }
  else { tab?.close(); thongBao(`Web QLĐT chưa chạy ở ${kt.diaChi}.\nHãy bật web QLĐT (dự án CodeDream.Web) rồi bấm lại.\nĐịa chỉ này đổi được ở mục LienKetQldt.DiaChiWeb trong appsettings.json.`); }
};
if (toi.dangNhap && toi.vaiTro === "hoc-sinh") {
  document.querySelector("main").innerHTML = `<div class="trang"><p class="trong-giua">Trang này dành cho thầy cô. <a href="/">Về trang học bài</a></p></div>`;
  throw new Error("học sinh");
}

const ngonNgu = Object.fromEntries((await layJson("/api/ngon-ngu")).map(n => [n.id, n]));
const tenNgonNgu = id => ngonNgu[id]?.ten ?? id;
let loc = "moi", lopLoc = "", dangXem = location.hash.slice(1) || null;

// ---------- Danh sách câu hỏi ----------
document.querySelectorAll("[data-loc]").forEach(b => b.onclick = () => {
  loc = b.dataset.loc;
  document.querySelectorAll("[data-loc]").forEach(x => x.classList.toggle("chon", x === b));
  taiDanhSach();
});
$("loc-lop").onchange = e => { lopLoc = e.target.value; taiDanhSach(); };

async function taiDanhSach() {
  try {
    const q = new URLSearchParams({ trangThai: loc, ...(lopLoc ? { lopId: lopLoc } : {}) });
    const ds = await layJson(`/api/thay-co/cau-hoi?${q}`);
    $("ds-cau").innerHTML = ds.length === 0
      ? `<p class="trong">${loc === "moi" ? "Không có câu hỏi nào đang chờ. 🎉" : "Chưa có câu hỏi nào."}</p>`
      : ds.map(c => `
        <button class="the-cau ${c.id === dangXem ? "chon" : ""}" data-id="${c.id}">
          <span class="dong1"><span class="ten">${escapeHtml(c.hocSinhTen)}</span>
            ${c.chuaDoc ? `<span class="huy-hieu dem">${c.chuaDoc}</span>` : ""}<span class="luc">${thoiGian(c.capNhatLuc)}</span></span>
          <span class="dong0"><span class="tt tt-${c.trangThai}">${TEN_TRANG_THAI[c.trangThai]}</span>${escapeHtml(c.lopTen)} · ${escapeHtml(c.baiTen)}</span>
          <span class="dong2">${c.tinCuoi ? (c.tinCuoi.tu === "thay-co" ? "Bạn: " : "") + escapeHtml(c.tinCuoi.noiDung) : ""}</span>
        </button>`).join("");
    $("ds-cau").querySelectorAll("[data-id]").forEach(b => b.onclick = () => moCauHoi(b.dataset.id));
    if (loc === "moi") { $("dem-moi").hidden = ds.length === 0; $("dem-moi").textContent = ds.length; }
  } catch (e) {
    $("ds-cau").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`;
  }
}

// ---------- Một câu hỏi ----------
let henGio = null;
// Câu đang xem tự tải lại mỗi 8 giây: giữ test đang chọn và trạng thái mở/đóng của đề bài, test.
const giuMo = { id: null, deBai: false, tests: true, testChon: null };
const deBaiCache = new Map(), deBaiDaTai = new Map();   // đề đã tải xong thì vẽ ngay, không làm trang nhảy khi tự tải lại
const layDeBai = id => {
  if (!deBaiCache.has(id)) deBaiCache.set(id, layJson(`/api/bai-hoc/${encodeURIComponent(id)}`)
    .then(b => { deBaiDaTai.set(id, b); return b; })
    .catch(e => { deBaiCache.delete(id); throw e; }));
  return deBaiCache.get(id);
};
const TEN_LOAI = { AC: "Đúng", WA: "Sai đáp án", TLE: "Quá thời gian", RE: "Lỗi khi chạy", CE: "Lỗi biên dịch", OK: "Đã chạy" };

function veDeBai(bai) {
  const viDu = bai.soTestAn > 0 ? bai.tests : bai.tests.slice(0, 2);
  return `${bai.maGoc ? `<p class="trong">Mã bài ${escapeHtml(bai.maGoc)}${bai.soTestAn ? ` · ${bai.soTestAn} test ẩn` : ""}${bai.coKiemTra ? " · nhiều đáp án đúng" : ""}</p>` : ""}
    <div class="noi-de">${markdown(bai.deBai)}</div>
    ${viDu.map((t, i) => `<div class="vi-du"><div><b>Ví dụ ${i + 1}</b></div>
      <div><b>Đầu vào:</b><pre>${escapeHtml(t.dauVao)}</pre></div>
      <div><b>Đầu ra:</b><pre>${escapeHtml(t.mongDoi)}</pre></div></div>`).join("")}`;
}

function veTests(tests, chon) {
  const t = tests[chon];
  const cat = [t.dauVao, t.dauRa, t.mongDoi].some(x => String(x ?? "").endsWith("..."));
  return `<div class="chip-hang">${tests.map((x, i) => `<button type="button" class="chip ${i === chon ? "chon" : ""}" data-test="${i}">
      <span class="cham ${x.loai === "AC" ? "dat" : x.loai === "OK" ? "" : "truot"}"></span>${escapeHtml(x.ten || `Test ${i + 1}`)}</button>`).join("")}</div>
    <p class="trong">${escapeHtml(TEN_LOAI[t.loai] ?? t.loai)}${t.an ? " · test ẩn" : ""}${cat ? " · test lớn nên chỉ giữ phần đầu" : ""}</p>
    ${t.dauVao == null ? `<p class="trong">Không có đầu vào của test này.</p>` : `<div class="nhan-o">Đầu vào</div><pre class="o-xem">${escapeHtml(t.dauVao)}</pre>`}
    ${t.loai === "CE" ? "" : `<div class="nhan-o">Đầu ra của em</div><pre class="o-xem">${escapeHtml(t.dauRa || "(không in gì)")}</pre>`}
    ${t.mongDoi != null ? `<div class="nhan-o">Mong đợi</div><pre class="o-xem">${escapeHtml(t.mongDoi)}</pre>` : ""}
    ${t.thongBaoLoi ? `<div class="nhan-o">Thông báo lỗi</div><pre class="o-xem loi">${escapeHtml(t.thongBaoLoi)}</pre>` : ""}`;
}
async function moCauHoi(id) {
  dangXem = id;
  history.replaceState(null, "", `#${id}`);
  $("ds-cau").querySelectorAll("[data-id]").forEach(b => b.classList.toggle("chon", b.dataset.id === id));
  await veCauHoi(true);
}

async function veCauHoi(cuonXuong = false) {
  clearTimeout(henGio);
  if (!dangXem) return;
  let c;
  try { c = await layJson(`/api/thay-co/cau-hoi/${encodeURIComponent(dangXem)}`); }
  catch (e) { $("chi-tiet").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }

  const nhap = $("o-tra-loi")?.value ?? "";
  if (giuMo.id !== c.id) Object.assign(giuMo, { id: c.id, deBai: false, tests: true, testChon: null });
  else {
    giuMo.deBai = $("tc-de-bai")?.open ?? giuMo.deBai;
    giuMo.tests = $("tc-tests")?.open ?? giuMo.tests;
  }
  const tests = c.tests ?? [];
  if (giuMo.testChon === null || giuMo.testChon >= tests.length)
    giuMo.testChon = Math.max(0, tests.findIndex(t => t.loai !== "AC" && t.loai !== "OK"));
  // Chỉ kéo xuống cuối khi mới mở câu hoặc thầy cô đang ở cuối; đang đọc đề/test ở trên thì giữ nguyên chỗ.
  const vung = $("chi-tiet"), cuonCu = vung.scrollTop;
  const oCuoi = cuonXuong || vung.scrollHeight - vung.scrollTop - vung.clientHeight < 40;
  $("chi-tiet").innerHTML = `
    <div class="dau-cau">
      <h2>${escapeHtml(c.hocSinhTen)}</h2>
      <span class="tt tt-${c.trangThai}">${TEN_TRANG_THAI[c.trangThai]}</span>
      <div class="phai">
        ${c.trangThai !== "da-xong" ? `<button class="nut xanh nho" data-tt="da-xong">✓ Đã xong</button>` : `<button class="nut phu nho" data-tt="dang-trao-doi">Mở lại</button>`}
      </div>
    </div>
    <dl class="thong-tin">
      <dt>Lớp</dt><dd>${escapeHtml(c.lopTen)}</dd>
      <dt>Bài</dt><dd><a href="/bai.html?id=${encodeURIComponent(c.baiId)}" target="_blank">${escapeHtml(c.baiTen)}</a> · ${escapeHtml(tenNgonNgu(c.ngonNgu))}</dd>
      <dt>Kết quả chấm</dt><dd>${escapeHtml(c.ketQuaCham || "chưa chạy")}</dd>
      <dt>Gửi lúc</dt><dd>${new Date(c.taoLuc).toLocaleString("vi-VN")}</dd>
    </dl>
    ${c.thongBaoLoi ? `<pre class="o-xem loi">${escapeHtml(c.thongBaoLoi)}</pre>` : ""}
    <details class="khoi-tc" id="tc-de-bai" ${giuMo.deBai ? "open" : ""}><summary>📄 Đề bài</summary><div id="tc-noi-de-bai">${deBaiDaTai.has(c.baiId) ? veDeBai(deBaiDaTai.get(c.baiId)) : `<p class="trong">Đang tải đề…</p>`}</div></details>
    <div class="nhan-o">Code hiện tại của em</div>
    <div class="code-hs" id="code-hs"></div>
    ${tests.length ? `<details class="khoi-tc" id="tc-tests" ${giuMo.tests ? "open" : ""}>
      <summary>🧪 Lần chạy gần nhất: ${tests.filter(t => t.loai === "AC").length}/${tests.length} test đúng</summary>
      <div id="tc-test">${veTests(tests, giuMo.testChon)}</div></details>`
      : `<p class="trong">Em chưa chạy code trước khi hỏi, nên chưa có đầu vào / đầu ra.</p>`}
    ${c.goiYCuaRobo?.length ? `<details class="goi-y-robo"><summary>🤖 Robo đã gợi ý ${c.goiYCuaRobo.length} lần trước khi em hỏi</summary>
      ${c.goiYCuaRobo.map(g => `<div class="tin robo" style="margin-top:8px">${markdown(g)}</div>`).join("")}</details>` : ""}
    <div class="dong-tin">${c.tinNhan.map(t => `
      <div class="tin ${t.tu === "thay-co" ? "tc" : "hs"}">
        <b>${escapeHtml(t.tenNguoiGui)}</b><br>${markdown(t.noiDung)}
        ${t.code ? `<span class="nhan">📎 em gửi kèm code mới (đã cập nhật ở khung code)</span>` : ""}
        <span class="nhan">${thoiGian(t.luc)}</span>
      </div>`).join("")}</div>
    <form id="form-tra-loi" class="form-tc">
      <textarea class="o-test" id="o-tra-loi" rows="3" maxlength="2000" placeholder="Trả lời ${escapeHtml(c.hocSinhTen)}… (gợi ý để em tự sửa nhé)"></textarea>
      <div class="hang-nut" style="margin:0"><button class="nut" type="submit">Gửi trả lời</button>
        <label class="trong"><input type="checkbox" id="xong-luon"> Đánh dấu đã xong sau khi gửi</label></div>
    </form>`;

  // Code của học sinh: Monaco chỉ đọc, màu giống VS Code như trang làm bài.
  const oCode = $("code-hs");
  oCode.style.height = Math.min(320, String(c.code).split("\n").length * 22 + 24) + "px";
  soanCu?.ed?.dispose();
  taoTrinhSoan(oCode, { value: c.code, ngonNgu: c.ngonNgu, chiDoc: true }).then(t => { soanCu = t; });

  if (!deBaiDaTai.has(c.baiId)) layDeBai(c.baiId).then(b => { if (giuMo.id === c.id && $("tc-noi-de-bai")) $("tc-noi-de-bai").innerHTML = veDeBai(b); })
    .catch(e => { if (giuMo.id === c.id && $("tc-noi-de-bai")) $("tc-noi-de-bai").innerHTML = `<p class="tin he-thong">Không tải được đề: ${escapeHtml(e.message)}</p>`; });
  $("tc-test")?.addEventListener("click", e => {
    const b = e.target.closest("[data-test]"); if (!b) return;
    giuMo.testChon = +b.dataset.test;
    $("tc-test").innerHTML = veTests(tests, giuMo.testChon);
  });

  $("o-tra-loi").value = nhap;
  vung.scrollTop = oCuoi ? vung.scrollHeight : cuonCu;

  $("chi-tiet").querySelectorAll("[data-tt]").forEach(b => b.onclick = () => doiTrangThai(b.dataset.tt));
  $("form-tra-loi").onsubmit = async e => {
    e.preventDefault();
    const noiDung = $("o-tra-loi").value.trim();
    if (!noiDung) return;
    e.submitter.disabled = true;
    try {
      await layJson(`/api/thay-co/cau-hoi/${encodeURIComponent(c.id)}/tin-nhan`, {
        method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ noiDung }),
      });
      $("o-tra-loi").value = "";
      if ($("xong-luon").checked) await doiTrangThai("da-xong", false);
      await veCauHoi(true);
      taiDanhSach();
    } catch (err) { thongBao(err.message); e.submitter.disabled = false; }
  };
  henGio = setTimeout(() => veCauHoi(), 8000);
}

async function doiTrangThai(trangThai, ve = true) {
  await layJson(`/api/thay-co/cau-hoi/${encodeURIComponent(dangXem)}/trang-thai`, {
    method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ trangThai }),
  }).catch(e => thongBao(e.message));
  if (ve) { await veCauHoi(); taiDanhSach(); }
}

// ---------- Lớp và học viên (từ QLĐT) ----------
// Quản trị (admin QLĐT) thấy mọi lớp đang mở; bật ô "Hiện cả lớp đã kết thúc" để xem thêm lớp đã hoàn thành (nhớ trong trình duyệt).
const laQuanTri = toi.vaiTro === "quan-tri";
const LOP_KET_THUC = "hoan_thanh";
const SO_LOP_CAN_TIM = 6;   // nhiều hơn số lớp này thì hiện ô tìm lớp
const boDau = s => String(s ?? "").normalize("NFD").replace(/\p{Mn}/gu, "").replace(/đ/g, "d").replace(/Đ/g, "D").toLowerCase();
let dsLop = [];
if (laQuanTri) {
  $("loc-lop-phai").hidden = false;
  $("nhan-ca-ket-thuc").hidden = false;
  try { $("ca-ket-thuc").checked = localStorage.getItem("thay-co-ca-ket-thuc") === "1"; } catch { }
  $("ca-ket-thuc").onchange = e => {
    try { localStorage.setItem("thay-co-ca-ket-thuc", e.target.checked ? "1" : "0"); } catch { }
    taiLop();
  };
}
$("tim-lop").oninput = () => veLop();

async function taiLop() {
  $("ds-lop").innerHTML = `<p class="trong">Đang tải từ QLĐT…</p>`;
  let ds;
  const caKetThuc = laQuanTri && $("ca-ket-thuc").checked;
  try { ds = await layJson("/api/thay-co/lop" + (caKetThuc ? "?caKetThuc=1" : "")); }
  catch (e) { $("ds-lop").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }
  // Lớp đang mở trước, lớp đã kết thúc xuống cuối.
  dsLop = ds.map((l, i) => ({ l, i })).sort((a, b) => (a.l.trangThai === LOP_KET_THUC) - (b.l.trangThai === LOP_KET_THUC) || a.i - b.i).map(x => x.l);

  const chon = $("loc-lop").value;
  $("loc-lop").innerHTML = `<option value="">Mọi lớp</option>` + dsLop.map(l =>
    `<option value="${l.id}">${escapeHtml(l.ten)}${l.trangThai === LOP_KET_THUC ? " (đã kết thúc)" : ""}</option>`).join("");
  $("loc-lop").value = [...$("loc-lop").options].some(o => o.value === chon) ? chon : "";
  if ($("loc-lop").value !== chon) { lopLoc = ""; taiDanhSach(); }

  const canTim = dsLop.length > SO_LOP_CAN_TIM;
  $("tim-lop").hidden = !canTim;
  if (!canTim) $("tim-lop").value = "";
  if (canTim) $("loc-lop-phai").hidden = false;
  else if (!laQuanTri) $("loc-lop-phai").hidden = true;
  veLop();
}

function veLop() {
  const q = boDau($("tim-lop").value.trim());
  const ds = dsLop.filter(l => !q || boDau(l.ten).includes(q) || boDau(l.maLop).includes(q));
  const ketThuc = l => l.trangThai === LOP_KET_THUC;
  $("ds-lop").innerHTML = dsLop.length === 0
    ? `<p class="trong">${laQuanTri ? "QLĐT chưa có lớp nào đang mở." : "Bạn chưa phụ trách lớp nào đang mở trên QLĐT."}</p>`
    : ds.length === 0 ? `<p class="trong">Không có lớp nào khớp "${escapeHtml($("tim-lop").value.trim())}".</p>` : ds.map(l => `
    <details class="lop ${ketThuc(l) ? "da-ket-thuc" : ""}" ${ds.length <= 2 ? "open" : ""}>
      <summary>${escapeHtml(l.ten)}${l.maLop ? ` <code>${escapeHtml(l.maLop)}</code>` : ""} <span class="huy-hieu">${l.hocVien?.length ?? 0} HS</span>
        ${ketThuc(l) ? `<span class="huy-hieu ket-thuc">Đã kết thúc</span>` : ""}
        <span class="phu-nho">${escapeHtml([l.khoaHoc, l.giaoVien && "GV " + l.giaoVien.hoTen].filter(Boolean).join(" · "))}</span></summary>
      ${(l.hocVien ?? []).length ? `<div class="hv"><button class="nut nho" data-tien-do="${l.id}">📊 Tiến độ làm bài</button><button class="nut phu nho" data-xep-hang="${l.id}">🏆 Xếp hạng</button><button class="nut phu nho" data-in-lop="${l.id}">🖨 In tài khoản</button></div>` : ""}
      ${(l.hocVien ?? []).map(h => `
        <div class="hv"><span class="ten">${escapeHtml(h.hoTen)}</span>
          ${h.taiKhoanHocCode ? `<span class="co-tk"><code>${escapeHtml(h.taiKhoanHocCode)}</code>${h.matKhauHocCode ? ` · MK <code>${escapeHtml(h.matKhauHocCode)}</code>` : ""}</span>`
            : h.userId ? `<span class="co-tk">✓ có tài khoản</span>` : `<span class="phu-nho">chưa có tài khoản</span>`}
        </div>`).join("") || `<p class="trong" style="padding:0 12px">Lớp chưa có học viên.</p>`}
    </details>`).join("");
  $("ds-lop").querySelectorAll("[data-in-lop]").forEach(b => b.onclick = () => inTaiKhoan(dsLop.find(l => l.id === b.dataset.inLop)));
  $("ds-lop").querySelectorAll("[data-tien-do]").forEach(b => b.onclick = () => moTienDo(b.dataset.tienDo));
  $("ds-lop").querySelectorAll("[data-xep-hang]").forEach(b => b.onclick = () => moXepHang(b.dataset.xepHang));
}
$("tai-lai-lop").onclick = taiLop;

// ---------- Tiến độ làm bài của lớp ----------
// Mọi lần "Nộp" của học sinh được máy chủ chấm và lưu; thầy cô xem theo học viên hoặc theo bài, bấm vào để xem từng lần nộp kèm code.
let baiHoc = null;   // { bai: Map(id -> bài), chuong: [...] } tải một lần
const layBaiHoc = async () => {
  if (!baiHoc) {
    const [bai, chuong] = await Promise.all([layJson("/api/bai-hoc"), layJson("/api/chuong")]);
    baiHoc = { bai: new Map(bai.map(b => [b.id, b])), chuong: chuong.sort((a, b) => a.thuTu - b.thuTu) };
  }
  return baiHoc;
};
// td.xem: "hv" (cả lớp theo học viên) | "bai" (cả lớp theo bài) | "mot-hv" | "mot-bai" | "nop" (các lần nộp một bài của một em)
let td = null;
const NHAN_TT = { dung: `<span class="tt-td dung">✓ Đúng</span>`, sai: `<span class="tt-td sai">✗ Chưa đúng</span>`, chua: `<span class="tt-td chua">Chưa làm</span>` };
const BAY_NGAY = 7 * 24 * 3600 * 1000;
// Tên bài kèm số thứ tự như học sinh thấy (theo sách nếu chương có số bài đầu, không thì thứ tự trong chương).
const tenBai = id => {
  const b = baiHoc?.bai.get(id);
  if (!b) return id;
  const so = b.soHienThi || b.thuTu;
  return so ? `${so}. ${b.tieuDe}` : b.tieuDe;
};
const tenChuong = id => baiHoc?.chuong.find(c => c.id === id)?.ten ?? "";
const hoatDong = iso => iso ? `<span class="${Date.now() - new Date(iso) > BAY_NGAY ? "cu" : ""}" title="${new Date(iso).toLocaleString("vi-VN")}">${thoiGian(iso)}</span>` : `<span class="cu">chưa nộp bài nào</span>`;

async function moTienDo(lopId, giuXem = false) {
  dangXem = null;
  history.replaceState(null, "", location.pathname);
  clearTimeout(henGio);
  document.querySelectorAll(".the-cau.chon").forEach(x => x.classList.remove("chon"));
  if (!giuXem) $("chi-tiet").innerHTML = `<p class="trong">Đang tải tiến độ của lớp…</p>`;
  try {
    const [lop] = await Promise.all([layJson(`/api/thay-co/lop/${encodeURIComponent(lopId)}/tien-do`), layBaiHoc()]);
    if (dangXem) return;   // thầy cô đã mở một câu hỏi trong lúc chờ
    td = giuXem && td?.lop.lopId === lop.lopId ? { ...td, lop } : { lop, xem: "hv", hv: null, bai: null, nopChon: 0 };
    veTienDo();
  } catch (e) { if (!dangXem) $("chi-tiet").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; }
}

function veTienDo() {
  soanCu?.ed?.dispose(); soanCu = null;
  const { lop } = td;
  const theo = td.xem === "bai" || td.xem === "mot-bai" ? "bai" : "hv";
  let than = "";
  if (td.xem === "hv") than = veCaLopTheoHv(lop);
  else if (td.xem === "bai") than = veCaLopTheoBai(lop);
  else if (td.xem === "mot-hv") than = veMotHv(lop);
  else if (td.xem === "mot-bai") than = veMotBai(lop);
  else if (td.xem === "nop") than = `<p class="trong">Đang tải các lần nộp…</p>`;
  $("chi-tiet").innerHTML = `
    <div class="dau-cau"><h2>📊 Tiến độ · ${escapeHtml(lop.ten)}</h2>
      <div class="phai">
        <button class="nut nho ${theo === "hv" ? "" : "phu"}" data-td-xem="hv">Theo học viên</button>
        <button class="nut nho ${theo === "bai" ? "" : "phu"}" data-td-xem="bai">Theo bài</button>
        <button class="nut phu nho" id="td-tai-lai" title="Tải lại">↻</button>
      </div></div>
    <div id="td-than">${than}</div>`;
  $("td-tai-lai").onclick = () => moTienDo(lop.lopId, true);
  $("chi-tiet").onclick = e => {
    const b = e.target.closest("[data-td-xem],[data-td-hv],[data-td-bai],[data-td-nop],[data-td-lan]");
    if (!b || !td) return;
    if (b.dataset.tdXem) { td.xem = b.dataset.tdXem; td.hv = td.bai = null; }
    else if (b.dataset.tdHv) { td.xem = "mot-hv"; td.hv = b.dataset.tdHv; }
    else if (b.dataset.tdBai) { td.xem = "mot-bai"; td.bai = b.dataset.tdBai; }
    else if (b.dataset.tdNop) { const [hv, bai] = b.dataset.tdNop.split("|"); td.truoc = td.xem; td.xem = "nop"; td.hv = hv; td.bai = bai; td.nopChon = 0; }
    else if (b.dataset.tdLan) { td.nopChon = +b.dataset.tdLan; veCacLanNop(); return; }
    veTienDo();
  };
  if (td.xem === "nop") taiCacLanNop();
}

function veCaLopTheoHv(lop) {
  const ds = lop.hocVien;
  if (!ds.length) return `<p class="trong">Lớp chưa có học viên.</p>`;
  const tuanNay = ds.filter(h => h.lanCuoi && Date.now() - new Date(h.lanCuoi) <= BAY_NGAY).length;
  return `<p class="trong">${tuanNay}/${ds.length} em có nộp bài trong 7 ngày qua. Bấm vào một em để xem chi tiết.</p>
    <table class="ds-nop bang-td"><thead><tr><th>#</th><th>Học sinh</th><th>Đã đúng</th><th>Chưa đúng</th><th>Lần nộp</th><th title="Số lần bấm Phân tích lỗi sai (AI)">AI phân tích</th><th>Nộp gần nhất</th></tr></thead>
    <tbody>${ds.map((h, i) => `<tr ${h.userId ? `class="bam" data-td-hv="${h.userId}"` : ""}>
      <td>${i + 1}</td><td>${escapeHtml(h.hoTen)}${h.userId ? "" : ` <span class="trong">(chưa có tài khoản)</span>`}</td>
      <td><b class="so-dung">${h.soDung}</b></td><td>${h.soSai ? `<span class="so-sai">${h.soSai}</span>` : "0"}</td>
      <td>${h.soLanNop}</td><td>${soPt(h.soLanPhanTich)}</td><td>${hoatDong(h.lanCuoi)}</td></tr>`).join("")}</tbody></table>`;
}

// Số lần học sinh bấm "Phân tích lỗi sai" (Robo AI đọc code), kể cả lần Robo nhắc lại phân tích cũ.
const soPt = n => n ? `<span class="so-pt" title="Số lần dùng AI phân tích lỗi">🤖 ${n}</span>` : `<span class="cu">0</span>`;

function thongKeBai(lop) {
  const m = new Map();
  const lay = id => m.get(id) ?? (m.set(id, { id, dung: 0, sai: 0, pt: 0, lanCuoi: null }), m.get(id));
  for (const h of lop.hocVien) {
    for (const [id, b] of Object.entries(h.bai ?? {})) {
      const x = lay(id);
      x[b.trangThai === "dung" ? "dung" : "sai"]++;
      if (!x.lanCuoi || b.lanCuoi > x.lanCuoi) x.lanCuoi = b.lanCuoi;
    }
    for (const [id, n] of Object.entries(h.phanTich ?? {})) lay(id).pt += n;
  }
  return [...m.values()].sort((a, b) => (b.lanCuoi ?? "").localeCompare(a.lanCuoi ?? ""));
}

function veCaLopTheoBai(lop) {
  const ds = thongKeBai(lop), si = lop.hocVien.length;
  if (!ds.length) return `<p class="trong">Chưa em nào nộp bài.</p>`;
  return `<p class="trong">${ds.length} bài đã có em nộp, bài có người nộp gần đây nhất ở trên cùng. Bấm vào một bài để xem từng em.</p>
    <table class="ds-nop bang-td"><thead><tr><th>Bài</th><th>Đúng</th><th>Chưa đúng</th><th>Chưa làm</th><th title="Tổng số lần cả lớp bấm Phân tích lỗi sai (AI)">AI phân tích</th><th>Nộp gần nhất</th></tr></thead>
    <tbody>${ds.map(x => `<tr class="bam" data-td-bai="${escapeHtml(x.id)}">
      <td>${escapeHtml(tenBai(x.id))}<div class="trong">${escapeHtml(tenChuong(baiHoc.bai.get(x.id)?.chuong))}</div></td>
      <td><b class="so-dung">${x.dung}</b></td><td>${x.sai ? `<span class="so-sai">${x.sai}</span>` : "0"}</td>
      <td>${si - x.dung - x.sai}</td><td>${soPt(x.pt)}</td><td>${hoatDong(x.lanCuoi)}</td></tr>`).join("")}</tbody></table>`;
}

function veMotHv(lop) {
  const h = lop.hocVien.find(x => x.userId === td.hv);
  if (!h) return `<p class="trong">Không thấy học viên này trong lớp.</p>`;
  const bai = h.bai ?? {};
  const theoChuong = new Map();
  const pt = h.phanTich ?? {};
  // Bài chưa nộp nhưng đã dùng AI phân tích cũng hiện (trạng thái "chưa làm").
  const ids = new Set([...Object.keys(bai), ...Object.keys(pt)]);
  for (const id of ids) {
    const c = baiHoc.bai.get(id)?.chuong ?? "";
    if (!theoChuong.has(c)) theoChuong.set(c, []);
    theoChuong.get(c).push({ id, trangThai: "chua", soLanNop: 0, ...bai[id], pt: pt[id] ?? 0 });
  }
  const chuong = [...theoChuong.keys()].sort((a, b) =>
    (baiHoc.chuong.find(c => c.id === a)?.thuTu ?? 1e9) - (baiHoc.chuong.find(c => c.id === b)?.thuTu ?? 1e9));
  return `<p class="thanh-quay-lai"><button class="nut phu nho" data-td-xem="hv">← Cả lớp</button></p>
    <h3 class="ten-td">${escapeHtml(h.hoTen)}</h3>
    <p class="trong">Đúng ${h.soDung} bài · chưa đúng ${h.soSai} bài · ${h.soLanNop} lần nộp · ${h.soLanPhanTich ?? 0} lần AI phân tích · nộp gần nhất: ${hoatDong(h.lanCuoi)}</p>
    ${chuong.length ? chuong.map(c => {
      const ds = theoChuong.get(c).sort((a, b) => (baiHoc.bai.get(a.id)?.thuTu ?? 0) - (baiHoc.bai.get(b.id)?.thuTu ?? 0));
      const tong = baiHoc.chuong.find(x => x.id === c)?.soBai ?? ds.length, dung = ds.filter(x => x.trangThai === "dung").length;
      return `<details class="khoi-tc" open><summary><b>${escapeHtml(tenChuong(c) || "Bài khác")}</b>
          <span class="trong"> · đúng ${dung}/${tong} bài</span><span class="thanh-td"><i style="width:${Math.round(100 * dung / Math.max(1, tong))}%"></i></span></summary>
        <table class="ds-nop bang-td"><tbody>${ds.map(x => `<tr class="bam" data-td-nop="${h.userId}|${escapeHtml(x.id)}">
          <td>${escapeHtml(tenBai(x.id))}</td><td>${NHAN_TT[x.trangThai]}</td>
          <td>${x.soLanNop ? `${x.soLanNop} lần · tốt nhất ${x.totNhat}/${x.tong} test` : "chưa nộp"}</td><td>${soPt(x.pt)}</td><td>${x.lanCuoi ? hoatDong(x.lanCuoi) : "—"}</td></tr>`).join("")}</tbody></table>
      </details>`;
    }).join("") : `<p class="trong">Em chưa nộp bài nào.</p>`}`;
}

function veMotBai(lop) {
  const id = td.bai;
  const ds = lop.hocVien.map(h => ({ h, b: h.bai?.[id], pt: h.phanTich?.[id] ?? 0 }))
    .sort((x, y) => (x.b ? 0 : 1) - (y.b ? 0 : 1) || (x.b?.trangThai === "sai" ? 0 : 1) - (y.b?.trangThai === "sai" ? 0 : 1));
  return `<p class="thanh-quay-lai"><button class="nut phu nho" data-td-xem="bai">← Mọi bài</button></p>
    <h3 class="ten-td"><a href="/bai.html?id=${encodeURIComponent(id)}" target="_blank">${escapeHtml(tenBai(id))}</a></h3>
    <p class="trong">${escapeHtml(tenChuong(baiHoc.bai.get(id)?.chuong))}. Em chưa đúng xếp trên cùng; bấm vào để xem các lần nộp.</p>
    <table class="ds-nop bang-td"><thead><tr><th>Học sinh</th><th>Kết quả</th><th>Lần nộp</th><th title="Số lần bấm Phân tích lỗi sai (AI)">AI phân tích</th><th>Nộp gần nhất</th></tr></thead>
    <tbody>${ds.map(({ h, b, pt }) => `<tr ${b && h.userId ? `class="bam" data-td-nop="${h.userId}|${escapeHtml(id)}"` : ""}>
      <td>${escapeHtml(h.hoTen)}</td><td>${NHAN_TT[b?.trangThai ?? "chua"]}</td>
      <td>${b ? `${b.soLanNop} lần · tốt nhất ${b.totNhat}/${b.tong} test` : "—"}</td><td>${soPt(pt)}</td><td>${b ? hoatDong(b.lanCuoi) : "—"}</td></tr>`).join("")}</tbody></table>`;
}

async function taiCacLanNop() {
  const { lop, hv, bai } = td;
  try {
    td.dsNop = await layJson(`/api/thay-co/lop/${encodeURIComponent(lop.lopId)}/hoc-vien/${encodeURIComponent(hv)}/bai-nop/${encodeURIComponent(bai)}`);
    if (dangXem || td?.xem !== "nop" || td.hv !== hv || td.bai !== bai) return;
    veCacLanNop();
  } catch (e) { if ($("td-than")) $("td-than").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; }
}

function veCacLanNop() {
  const { lop, hv, bai, dsNop = [] } = td;
  const h = lop.hocVien.find(x => x.userId === hv);
  const chon = dsNop[td.nopChon] ?? dsNop[0];
  const quayVe = td.truoc === "mot-bai" ? `data-td-bai="${escapeHtml(bai)}">← ${escapeHtml(tenBai(bai))}` : `data-td-hv="${hv}">← ${escapeHtml(h?.hoTen ?? "Học viên")}`;
  $("td-than").innerHTML = `<p class="thanh-quay-lai"><button class="nut phu nho" ${quayVe}</button></p>
    <h3 class="ten-td">${escapeHtml(h?.hoTen ?? "")} · <a href="/bai.html?id=${encodeURIComponent(bai)}" target="_blank">${escapeHtml(tenBai(bai))}</a></h3>
    ${dsNop.length ? `<p class="trong">${dsNop.length} lần nộp, mới nhất ở đầu. Bấm để xem code của lần đó.</p>
      <div class="lan-nop">${dsNop.map((n, i) => `<button class="the-lan ${n === chon ? "chon" : ""} ${n.loai === "AC" ? "dung" : "sai"}" data-td-lan="${i}">
        <b>${escapeHtml(TEN_LOAI[n.loai] ?? n.loai)}</b> ${n.soDung}/${n.tong}<br><span>${thoiGian(n.luc)} · ${escapeHtml(tenNgonNgu(n.ngonNgu))}</span></button>`).join("")}</div>
      <div class="nhan-o">Code lần nộp ${new Date(chon.luc).toLocaleString("vi-VN")} · ${escapeHtml(tenNgonNgu(chon.ngonNgu))} · ${chon.thoiGianMs} ms</div>
      <div class="code-hs" id="td-code"></div>`
      : `<p class="trong">Không có lần nộp nào.</p>`}`;
  if (!chon) return;
  const o = $("td-code");
  o.style.height = Math.min(420, String(chon.code).split("\n").length * 22 + 24) + "px";
  soanCu?.ed?.dispose(); soanCu = null;
  taoTrinhSoan(o, { value: chon.code, ngonNgu: chon.ngonNgu, chiDoc: true }).then(t => { soanCu = t; });
}

// ---------- Bảng xếp hạng của lớp và huy hiệu của từng em ----------
// Điểm = số bài đúng thuộc khoá của lớp. "Tuần này": bài làm đúng lần đầu từ thứ Hai; hoà điểm thì em đạt trước xếp trên.
// Học sinh chỉ thấy top 10 + hạng của mình, tên rút gọn; thầy cô tắt được bảng với học sinh của từng lớp.
let xh = null;   // { lop, bang: "tuanNay" | "tong", hv: userId đang xem huy hiệu | null, huyHieu }
async function moXepHang(lopId, giu = false) {
  dangXem = null;
  history.replaceState(null, "", location.pathname);
  clearTimeout(henGio);
  document.querySelectorAll(".the-cau.chon").forEach(x => x.classList.remove("chon"));
  soanCu?.ed?.dispose(); soanCu = null;
  if (!giu) $("chi-tiet").innerHTML = `<p class="trong">Đang tải bảng xếp hạng…</p>`;
  try {
    const lop = await layJson(`/api/thay-co/lop/${encodeURIComponent(lopId)}/xep-hang`);
    if (dangXem) return;
    xh = giu && xh?.lop.lopId === lop.lopId ? { ...xh, lop } : { lop, bang: "tuanNay", hv: null, huyHieu: null };
    veXepHang();
  } catch (e) { if (!dangXem) $("chi-tiet").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; }
}

function veXepHang() {
  const { lop } = xh;
  const huyChuong = h => ({ 1: "🥇", 2: "🥈", 3: "🥉" })[h] ?? h ?? "–";
  let than;
  if (xh.hv) {
    const h = lop.tong.find(d => d.userId === xh.hv);
    const ds = xh.huyHieu;
    than = `<p class="thanh-quay-lai"><button class="nut phu nho" data-xh-ve="1">← Bảng xếp hạng</button></p>
      <h3 class="ten-td">🎖️ Huy hiệu · ${escapeHtml(h?.hoTen ?? "")}</h3>
      ${!ds ? `<p class="trong">Đang tải…</p>` : `<p class="trong">Đã đạt ${ds.filter(x => x.dat).length}/${ds.length} huy hiệu.</p>
        <table class="ds-nop bang-td"><thead><tr><th></th><th>Huy hiệu</th><th>Tiến trình</th><th>Đạt ngày</th></tr></thead>
        <tbody>${ds.sort((a, b) => b.dat - a.dat).map(x => `<tr ${x.dat ? "" : `class="cu"`}><td style="font-size:20px${x.dat ? "" : ";filter:grayscale(1);opacity:.5"}">${x.bieuTuong}</td>
          <td><b>${escapeHtml(x.ten)}</b><div class="trong">${escapeHtml(x.moTa)}</div></td>
          <td>${Math.min(x.hienTai, x.moc)}/${x.moc}</td><td>${x.dat && x.datLuc ? new Date(x.datLuc).toLocaleDateString("vi-VN") : "—"}</td></tr>`).join("")}</tbody></table>`}`;
  } else {
    const ds = lop[xh.bang];
    const [y, m, d] = lop.tuan.split("-").map(Number);
    than = `<p class="trong">${xh.bang === "tuanNay"
        ? `Số bài làm đúng lần đầu trong tuần này (từ thứ Hai ${d}/${m}/${y}).` : "Tổng số bài đã làm đúng thuộc khoá học của lớp."}
      Bằng điểm thì em đạt trước xếp trên. Học sinh thấy top 10 và hạng của mình, tên dạng "${escapeHtml(ds[0]?.tenGon ?? "An N.")}".</p>
      ${ds.length ? `<table class="ds-nop bang-td"><thead><tr><th>Hạng</th><th>Học sinh</th><th>Học sinh thấy</th><th>Điểm</th><th>Đạt điểm lúc</th><th>Huy hiệu</th></tr></thead>
      <tbody>${ds.map(x => `<tr class="bam" data-xh-hv="${x.userId}">
        <td>${huyChuong(x.hang)}</td><td>${escapeHtml(x.hoTen)}</td><td class="trong">${escapeHtml(x.tenGon)}</td>
        <td><b class="so-dung">${x.diem}</b></td><td>${x.datLuc ? hoatDong(x.datLuc) : "—"}</td>
        <td>🎖️ ${lop.soHuyHieu?.[x.userId] ?? 0}</td></tr>`).join("")}</tbody></table>`
        : `<p class="trong">Lớp chưa có em nào có tài khoản web học code.</p>`}`;
  }
  $("chi-tiet").innerHTML = `
    <div class="dau-cau"><h2>🏆 Xếp hạng · ${escapeHtml(lop.ten)}</h2>
      <div class="phai">
        <button class="nut nho ${xh.bang === "tuanNay" ? "" : "phu"}" data-xh-bang="tuanNay">Tuần này</button>
        <button class="nut nho ${xh.bang === "tong" ? "" : "phu"}" data-xh-bang="tong">Tổng</button>
        <button class="nut phu nho" id="xh-tai-lai" title="Tải lại">↻</button>
      </div></div>
    <label class="trong" style="display:block;margin:0 0 10px"><input type="checkbox" id="xh-hien" ${lop.an ? "" : "checked"}>
      Hiện bảng xếp hạng cho học sinh lớp này${lop.an ? " (đang ẩn)" : ""}</label>
    <div id="xh-than">${than}</div>`;
  $("xh-tai-lai").onclick = () => moXepHang(lop.lopId, true);
  $("xh-hien").onchange = async e => {
    const an = !e.target.checked;
    try {
      await layJson(`/api/thay-co/lop/${encodeURIComponent(lop.lopId)}/xep-hang/an`, {
        method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ an }),
      });
      xh.lop.an = an;
      veXepHang();
    } catch (err) { e.target.checked = !e.target.checked; thongBao(err.message); }
  };
  $("chi-tiet").onclick = async e => {
    const b = e.target.closest("[data-xh-bang],[data-xh-hv],[data-xh-ve]");
    if (!b || !xh) return;
    if (b.dataset.xhBang) { xh.bang = b.dataset.xhBang; xh.hv = null; veXepHang(); return; }
    if (b.dataset.xhVe) { xh.hv = null; veXepHang(); return; }
    const hv = b.dataset.xhHv;
    xh.hv = hv; xh.huyHieu = null;
    veXepHang();
    try {
      const ds = await layJson(`/api/thay-co/lop/${encodeURIComponent(lop.lopId)}/hoc-vien/${encodeURIComponent(hv)}/huy-hieu`);
      if (xh?.hv !== hv) return;
      xh.huyHieu = ds;
      veXepHang();
    } catch (err) { if ($("xh-than")) $("xh-than").innerHTML = `<p class="tin he-thong">${escapeHtml(err.message)}</p>`; }
  };
}

// ---------- In danh sách tài khoản của lớp ----------
// Tài khoản do QLĐT tự cấp khi học viên vào trung tâm; quên mật khẩu thì cấp lại trong hồ sơ học viên bên QLĐT.
function inTaiKhoan(lop) {
  dangXem = null;
  history.replaceState(null, "", location.pathname);
  clearTimeout(henGio);
  const ds = lop.hocVien ?? [];
  $("chi-tiet").innerHTML = `
    <div class="ban-in">
      <div class="dau-cau"><h2>Tài khoản học sinh · ${escapeHtml(lop.ten)}</h2>
        <div class="phai khong-in"><button class="nut nho" id="in-ds">🖨 In</button><button class="nut phu nho" id="tai-csv">⬇ Tải CSV</button></div></div>
      <p class="trong">Đăng nhập tại <b>${escapeHtml(location.origin)}/dang-nhap.html</b>. Em nào quên mật khẩu thì cấp lại trong hồ sơ học viên bên QLĐT.</p>
      <table class="ds-nop">
        <thead><tr><th>#</th><th>Học sinh</th><th>Tài khoản</th><th>Mật khẩu</th></tr></thead>
        <tbody>${ds.map((x, i) => `<tr><td>${i + 1}</td><td>${escapeHtml(x.hoTen)}</td>
          <td><code>${escapeHtml(x.taiKhoanHocCode ?? "—")}</code></td><td><code>${escapeHtml(x.matKhauHocCode ?? "—")}</code></td></tr>`).join("")}</tbody>
      </table>
    </div>`;
  $("in-ds").onclick = () => window.print();
  $("tai-csv").onclick = () => {
    const dong = [["Học sinh", "Tài khoản", "Mật khẩu"], ...ds.map(x => [x.hoTen, x.taiKhoanHocCode ?? "", x.matKhauHocCode ?? ""])]
      .map(r => r.map(o => `"${String(o).replaceAll('"', '""')}"`).join(",")).join("\r\n");
    const a = Object.assign(document.createElement("a"), {
      href: URL.createObjectURL(new Blob(["\ufeff" + dong], { type: "text/csv;charset=utf-8" })),
      download: `tai-khoan-${lop.ten.replace(/[^\p{L}\p{N}]+/gu, "-")}.csv`,
    });
    a.click();
    URL.revokeObjectURL(a.href);
  };
}

// ---------- Kéo đổi kích thước cột (giống trang làm bài) ----------
const baCot = $("ba-cot");
document.querySelectorAll(".thanh-keo").forEach(thanh => {
  thanh.addEventListener("pointerdown", e => {
    e.preventDefault();
    thanh.setPointerCapture(e.pointerId);
    const keo = ev => {
      const r = baCot.getBoundingClientRect();
      if (thanh.dataset.keo === "trai") baCot.style.setProperty("--cot-trai", Math.min(Math.max(ev.clientX - r.left, 240), r.width * 0.45) + "px");
      else baCot.style.setProperty("--cot-phai", Math.min(Math.max(r.right - ev.clientX, 240), r.width * 0.4) + "px");
    };
    thanh.addEventListener("pointermove", keo);
    thanh.addEventListener("pointerup", () => thanh.removeEventListener("pointermove", keo), { once: true });
  });
});

await Promise.all([taiDanhSach(), taiLop()]);
if (dangXem) veCauHoi(true);
setInterval(taiDanhSach, 15000);
