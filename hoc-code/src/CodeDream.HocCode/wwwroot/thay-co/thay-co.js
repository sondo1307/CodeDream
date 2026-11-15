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
  else { tab?.close(); alert(`Web QLĐT chưa chạy ở ${kt.diaChi}.\nHãy bật web QLĐT (dự án CodeDream.Web) rồi bấm lại.\nĐịa chỉ này đổi được ở mục LienKetQldt.DiaChiWeb trong appsettings.json.`); }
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
    } catch (err) { alert(err.message); e.submitter.disabled = false; }
  };
  henGio = setTimeout(() => veCauHoi(), 8000);
}

async function doiTrangThai(trangThai, ve = true) {
  await layJson(`/api/thay-co/cau-hoi/${encodeURIComponent(dangXem)}/trang-thai`, {
    method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ trangThai }),
  }).catch(e => alert(e.message));
  if (ve) { await veCauHoi(); taiDanhSach(); }
}

// ---------- Lớp và học viên (từ QLĐT) ----------
async function taiLop() {
  $("ds-lop").innerHTML = `<p class="trong">Đang tải từ QLĐT…</p>`;
  let ds;
  try { ds = await layJson("/api/thay-co/lop"); }
  catch (e) { $("ds-lop").innerHTML = `<p class="tin he-thong">${escapeHtml(e.message)}</p>`; return; }

  const chon = $("loc-lop").value;
  $("loc-lop").innerHTML = `<option value="">Mọi lớp</option>` + ds.map(l => `<option value="${l.id}">${escapeHtml(l.ten)}</option>`).join("");
  $("loc-lop").value = chon;

  $("ds-lop").innerHTML = ds.length === 0 ? `<p class="trong">Bạn chưa phụ trách lớp nào đang mở trên QLĐT.</p>` : ds.map(l => `
    <details class="lop" ${ds.length <= 2 ? "open" : ""}>
      <summary>${escapeHtml(l.ten)} <span class="huy-hieu">${l.hocVien?.length ?? 0} HS</span>
        <span class="phu-nho">${escapeHtml([l.khoaHoc, l.giaoVien && "GV " + l.giaoVien.hoTen].filter(Boolean).join(" · "))}</span></summary>
      ${(l.hocVien ?? []).length ? `<div class="hv"><button class="nut phu nho" data-in-lop="${l.id}">🖨 In tài khoản cả lớp</button></div>` : ""}
      ${(l.hocVien ?? []).map(h => `
        <div class="hv"><span class="ten">${escapeHtml(h.hoTen)}</span>
          ${h.taiKhoanHocCode ? `<span class="co-tk"><code>${escapeHtml(h.taiKhoanHocCode)}</code>${h.matKhauHocCode ? ` · MK <code>${escapeHtml(h.matKhauHocCode)}</code>` : ""}</span>`
            : h.userId ? `<span class="co-tk">✓ có tài khoản</span>` : `<span class="phu-nho">chưa có tài khoản</span>`}
        </div>`).join("") || `<p class="trong" style="padding:0 12px">Lớp chưa có học viên.</p>`}
    </details>`).join("");
  $("ds-lop").querySelectorAll("[data-in-lop]").forEach(b => b.onclick = () => inTaiKhoan(ds.find(l => l.id === b.dataset.inLop)));
}
$("tai-lai-lop").onclick = taiLop;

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
