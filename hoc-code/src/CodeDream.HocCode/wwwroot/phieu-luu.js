// Trang "Robo phiêu lưu": em viết code (Python, C++, C, Java, JavaScript, C#, Go: chọn như trang bài code) điều khiển
// Robo trên bản đồ ô vuông. Màn nằm trong lộ trình khoá học: máy chủ
// báo màn nào khoá/mở/đã xong (/api/phieu-luu/man), màn khoá thì không mở được.
// Python chạy ngay trong trình duyệt: phieu-luu-worker.js nạp Pyodide và luật chơi (PhieuLuu/luat_choi.py) rồi trả về
// danh sách sự kiện (đi, nhặt, đâm tường…). Trang này vẽ lại thành hoạt hình và tô dòng code đang chạy. Khi Nộp, máy chủ
// chạy lại code trong hộp cách ly rồi mới ghi sao (sao lưu theo tài khoản). Ngôn ngữ khác Python: Chạy và Nộp đều do
// máy chủ biên dịch (cùng thư viện robo của ngôn ngữ đó) và chạy. Code em đang viết lưu trong trình duyệt, mỗi ngôn ngữ một bản.
import { escapeHtml, markdown, layJson, hienNguoiDung, layToi } from "./app.js";
import { taoTrinhSoan } from "./trinh-soan.js";

const $ = id => document.getElementById(id);

// Lệnh của Robo: tab "Lệnh của Robo" và gợi ý khi gõ "robo.". Tên trang bị giống TRANG_BI trong luat_choi.py.
const LENH = [
  { ten: "di_len", mau: "robo.di_len()", chen: "di_len()", moTa: "Đi lên 1 ô. Thêm số để đi nhiều ô, ví dụ robo.di_len(2)." },
  { ten: "di_xuong", mau: "robo.di_xuong()", chen: "di_xuong()", moTa: "Đi xuống 1 ô (thêm số để đi nhiều ô)." },
  { ten: "di_trai", mau: "robo.di_trai()", chen: "di_trai()", moTa: "Đi sang trái 1 ô (thêm số để đi nhiều ô)." },
  { ten: "di_phai", mau: "robo.di_phai()", chen: "di_phai()", moTa: "Đi sang phải 1 ô (thêm số để đi nhiều ô)." },
  { ten: "nhat", mau: "robo.nhat()", chen: "nhat()", moTa: "Nhặt đá quý ở ô Robo đang đứng. Ô không có đá thì tốn 1 bước mà không được gì." },
  { ten: "den_dich", mau: "robo.den_dich()", chen: "den_dich()", moTa: "Đúng (True) nếu Robo đang đứng trên cờ.", trangBi: "Kính dò đường" },
  { ten: "co_tuong", mau: 'robo.co_tuong("phai")', chen: 'co_tuong("${1:phai}")', moTa: 'Đúng nếu ô bên cạnh theo hướng đó là tường. Hướng: "len", "xuong", "trai", "phai".', trangBi: "Kính dò đường" },
  { ten: "thay_da_quy", mau: "robo.thay_da_quy()", chen: "thay_da_quy()", moTa: "Đúng nếu ô Robo đang đứng có đá quý.", trangBi: "Kính dò đường" },
  { ten: "co_bay", mau: 'robo.co_bay("phai")', chen: 'co_bay("${1:phai}")', moTa: "Đúng nếu ô bên cạnh theo hướng đó có bẫy.", trangBi: "Kính dò đường" },
  { ten: "nhay", mau: 'robo.nhay("phai")', chen: 'nhay("${1:phai}")', moTa: "Nhảy qua 1 ô: qua được bẫy, không qua được tường. Tốn 2 bước.", trangBi: "Giày lò xo" },
  { ten: "doc_bang", mau: "robo.doc_bang()", chen: "doc_bang()", moTa: "Đọc giá trị trên bảng ở ô Robo đang đứng (số, chuỗi hoặc danh sách). Không tốn bước. Lưu vào biến để dùng: x = robo.doc_bang()", trangBi: "Bộ giải mã" },
  { ten: "mo_cua", mau: "robo.mo_cua(ma)", chen: "mo_cua(${1:ma})", moTa: "Mở cửa ngay cạnh Robo bằng mã. Mã sai là thua, nên tính cho đúng rồi mới mở. Tốn 1 bước.", trangBi: "Bộ giải mã" },
  // Lệnh của 4 kiểu chơi (kieu): chỉ hiện ở màn có lệnh đó, màn khác ẩn hẳn cho đỡ rối.
  { ten: "to_mau", kieu: "tranh", mau: 'robo.to_mau("do")', chen: 'to_mau("${1:do}")', moTa: 'Tô ô Robo đang đứng bằng một màu. Màu: "do", "cam", "vang", "xanh", "lam", "tim", "hong", "nau", "den", "trang". Tốn 1 bước.', trangBi: "Cọ vẽ" },
  { ten: "mau_o", kieu: "tranh", mau: "robo.mau_o()", chen: "mau_o()", moTa: 'Cho biết màu của ô Robo đang đứng, ví dụ "do". Ô chưa tô thì được chuỗi rỗng "". Không tốn bước.', trangBi: "Cọ vẽ" },
  { ten: "nhac_hop", kieu: "hop", mau: "robo.nhac_hop()", chen: "nhac_hop()", moTa: "Nhấc hộp trên cùng của chồng hộp ở ô Robo đang đứng. Tay chỉ cầm được 1 hộp. Tốn 1 bước.", trangBi: "Tay nâng" },
  { ten: "dat_hop", kieu: "hop", mau: "robo.dat_hop()", chen: "dat_hop()", moTa: "Đặt hộp đang cầm lên trên cùng chồng hộp ở ô Robo đang đứng. Tốn 1 bước.", trangBi: "Tay nâng" },
  { ten: "xem_hop", kieu: "hop", mau: "robo.xem_hop()", chen: "xem_hop()", moTa: "Số ghi trên hộp trên cùng ở ô Robo đang đứng (0 nếu không có hộp). Không tốn bước.", trangBi: "Tay nâng" },
  { ten: "so_hop", kieu: "hop", mau: "robo.so_hop()", chen: "so_hop()", moTa: "Chồng hộp ở ô Robo đang đứng cao mấy hộp (0 nếu trống). Không tốn bước.", trangBi: "Tay nâng" },
  { ten: "dang_cam", kieu: "hop", mau: "robo.dang_cam()", chen: "dang_cam()", moTa: "Số trên hộp Robo đang cầm (0 nếu tay không). Không tốn bước.", trangBi: "Tay nâng" },
  { ten: "doi", kieu: "quai", mau: "robo.doi()", chen: "doi()", moTa: "Robo đứng yên chờ 1 bước để quái đi qua. Tốn 1 bước.", trangBi: "Đồng hồ cát" },
  { ten: "co_quai", kieu: "quai", mau: 'robo.co_quai("phai")', chen: 'co_quai("${1:phai}")', moTa: "Đúng (True) nếu ô bên cạnh theo hướng đó đang có quái. Không tốn bước.", trangBi: "Kính dò đường" },
  { ten: "gieo", kieu: "trai", mau: "robo.gieo()", chen: "gieo()", moTa: "Gieo hạt xuống ô đất trồng Robo đang đứng. Tốn 1 bước.", trangBi: "Bộ làm vườn" },
  { ten: "tuoi", kieu: "trai", mau: "robo.tuoi()", chen: "tuoi()", moTa: "Tưới cây ở ô Robo đang đứng: tưới đủ số lần là cây chín. Tưới thừa thì phí 1 bước.", trangBi: "Bộ làm vườn" },
  { ten: "thu_hoach", kieu: "trai", mau: "robo.thu_hoach()", chen: "thu_hoach()", moTa: "Hái cây đã chín ở ô Robo đang đứng. Cây chưa chín mà hái là hỏng cây (thua)! Tốn 1 bước.", trangBi: "Bộ làm vườn" },
  { ten: "xem_dat", kieu: "trai", mau: "robo.xem_dat()", chen: "xem_dat()", moTa: "Xem ô Robo đang đứng: -2 không phải đất trồng, -1 đất trống, số k ≥ 0 là còn phải tưới k lần (0 = đã chín). Không tốn bước.", trangBi: "Bộ làm vườn" },
];
const THEO_TEN = Object.fromEntries(LENH.map(l => [l.ten, l]));
const ICON_TRANG_BI = { "Kính dò đường": "🔭", "Giày lò xo": "👟", "Bộ giải mã": "🔑", "Cọ vẽ": "🖌️", "Tay nâng": "🏗️",
  "Đồng hồ cát": "⏳", "Bộ làm vườn": "🌱" };
const SACH = { for: "Sách Vòng Lặp For", while: "Sách Vòng Lặp While", if: "Sách Điều Kiện If", def: "Sách Phép Thuật Def" };
const BIEU_TUONG = { thang: "🎉", "dam-tuong": "💥", "roi-bay": "🕳️", "chua-xong": "🚩", "khoa-lenh": "🔒", "khoa-cu-phap": "📕",
  "loi-cu-phap": "✏️", "loi-chay": "⚠️", "qua-so-buoc": "😵", "qua-lau": "⏳", "loi-he-thong": "⚠️", "sai-ma": "🔐",
  "bi-bat": "👾", "sai-hop": "📦", "hai-non": "🥀" };

let dsMan = [], man = null, toi = null, trinhSoan = null, dangBan = false, dangDoiMan = false;
let ketQuaNop = null;   // kết quả Nộp gần nhất của màn đang chơi ({ qua, gon, nhanh, soDong, banDo: [...] })
let ghiNhan = null;     // máy chủ đã ghi lần Nộp đó chưa: { ok, loi, vuaMo }
let banDoXem = 0;       // bản đồ đang vẽ (0 = bản đồ mẫu)
let dsNgonNgu = [{ id: "python", ten: "Python 3", coSan: true, trinhDuyet: true }];
let ngonNgu = "python";   // ngôn ngữ đang viết
const laPython = () => ngonNgu === "python";
const nnHienTai = () => dsNgonNgu.find(n => n.id === ngonNgu) ?? dsNgonNgu[0];
const huongDan = () => nnHienTai()?.huongDan ?? null;
/** Phần riêng của ngôn ngữ đang chọn trong màn (codeMau, goiY, moTa, gon); Python dùng các trường gốc. */
const rieng = () => (laPython() ? null : man?.theoNgonNgu?.[ngonNgu]) ?? null;
const codeMauMan = () => laPython() ? man?.codeMau ?? "" : rieng()?.codeMau ?? (huongDan()?.khung ?? "{{CODE}}").replace(/^[ \t]*\{\{CODE\}\}[ \t]*$/m, "").replace("{{CODE}}", "");
const goiYMan = () => rieng()?.goiY ?? man?.goiY ?? [];
const moTaMan = () => rieng()?.moTa ?? man?.moTa ?? "";
const nguongGon = () => rieng()?.gon ?? man?.sao?.gon;
const khoaCodeMan = id => laPython() ? id : `${id}:${ngonNgu}`;   // Python giữ khoá cũ để không mất code em đã viết

// ---------- Lưu trong trình duyệt (code đang viết, số gợi ý đã mở): theo tên người đăng nhập ----------
const khoa = (loai, id) => `phieu-luu:${toi?.hoTen ?? ""}:${loai}:${id}`;
function doc(loai, id, macDinh) {
  try { const v = localStorage.getItem(khoa(loai, id)); return v == null ? macDinh : JSON.parse(v); } catch { return macDinh; }
}
function ghi(loai, id, giaTri) { try { localStorage.setItem(khoa(loai, id), JSON.stringify(giaTri)); } catch { } }
/** Sao tốt nhất máy chủ đã ghi cho tài khoản này: [Qua màn, Gọn, Nhanh]. */
function saoCua(id) { const s = dsMan.find(m => m.id === id)?.sao; return Array.isArray(s) && s.length === 3 ? s : [false, false, false]; }
/** Về đúng chương trong danh sách bài (thầy cô mở trang chủ thì không bị chuyển sang trang thầy cô: cùng khoá app.js dùng). */
function veChuong(chuong) {
  try { sessionStorage.setItem("thayCoXemBaiTap", "1"); } catch { }
  location.href = chuong ? `/#ch-${encodeURIComponent(chuong)}` : "/";
}
const chuSao = s => `<span class="pl-sao">${s.map(x => `<span class="${x ? "" : "tat"}">★</span>`).join("")}</span>`;

// ---------- Python trong worker ----------
const GIOI_HAN_MS = { chay: 6000, cham: 15000 };
let worker = null, sanSang = null, demId = 0;
function taoWorker() {
  if (!laPython()) return;
  const w = worker = new Worker("phieu-luu-worker.js");
  datTrangThai("Đang tải Python…");
  sanSang = new Promise((xong, loi) => {
    w.addEventListener("message", function f(e) {
      if (e.data.loai !== "san-sang" && e.data.loai !== "loi-tai") return;
      w.removeEventListener("message", f);
      if (e.data.loai === "san-sang") xong(); else loi(new Error(e.data.thongBao));
    });
    w.addEventListener("error", e => loi(new Error(e.message || "Trình duyệt không chạy được Python.")));
  });
  sanSang.then(() => { if (laPython()) datTrangThai("Python sẵn sàng"); }, err => { if (laPython()) datTrangThai(err.message, true); });
}
/** Gửi việc cho worker. Quá giờ (vòng lặp vô hạn) thì dừng worker, lần sau tạo worker mới, trả null. */
async function guiWorker(viec, code) {
  if (!worker) taoWorker();
  const w = worker;
  try { await sanSang; } catch (err) { if (worker === w) worker = null; throw err; }
  const id = ++demId;
  return new Promise(xong => {
    const hetGio = setTimeout(() => {
      w.terminate();
      if (worker === w) taoWorker();   // tải lại Python ngay để lần chạy sau không phải chờ
      xong(null);
    }, GIOI_HAN_MS[viec]);
    w.addEventListener("message", function f(e) {
      if (e.data.loai !== "ket-qua" || e.data.id !== id) return;
      clearTimeout(hetGio);
      w.removeEventListener("message", f);
      xong(e.data.kq);
    });
    w.postMessage({ id, viec, code, man, chiSo: 0 });
  });
}
function datTrangThai(chu, loi = false) { const el = $("trang-thai"); el.textContent = chu; el.classList.toggle("thu", loi); }
const demDong = code => code.split("\n").filter(d => d.trim() && !d.trim().startsWith("#")).length;
const quaGio = code => ({ loai: "qua-lau", thongBao: "Code chạy quá lâu nên đã dừng: có thể vòng lặp không bao giờ dừng.",
  dong: null, o: null, soBuoc: 0, soDong: demDong(code), suKien: [], canhBao: [] });

// ---------- Vẽ bản đồ ----------
const canvas = $("ban-do"), ctxChinh = canvas.getContext("2d");
let ctx = ctxChinh;   // các hàm vẽ dùng ctx; veNen() tạm đổi sang canvas nền (vẽ một lần, mỗi khung hình chỉ chép lại)
const HUONG = { len: [-1, 0], xuong: [1, 0], trai: [0, -1], phai: [0, 1] };
const muot = t => t < 0.5 ? 2 * t * t : 1 - (-2 * t + 2) ** 2 / 2;
let kt = { o: 40, cot: 1, hang: 1 };   // cỡ ô (px), số cột, số hàng của bản đồ đang vẽ
let mau = {}, banMau = 0;              // banMau tăng mỗi lần đọc lại màu: nền vẽ sẵn phải vẽ lại

// ---------- Cảnh theo chương ----------
// Mỗi chương một cảnh: màu nền/ô cờ/tường đặt bằng biến --pl-* theo class canh-<id> trên khung bản đồ (phieu-luu.css),
// kiểu vẽ tường và trang trí ở veTuongCanh, veTrangTriNen. Màn ghi đè được bằng trường "canh" (một id trong CANH).
const CANH = {
  "lau-dai": "Lâu đài", rung: "Khu rừng", "sa-mac": "Sa mạc", "dai-duong": "Đáy đại dương", "vu-tru": "Vũ trụ",
  "nui-tuyet": "Núi tuyết", "nong-thon": "Nông thôn", "hang-dong": "Hang động", "thanh-pho": "Thành phố máy",
};
// Hai chương liền nhau (cả chỗ chuyển khoá) luôn khác cảnh.
const CANH_CHUONG = {
  "tp-a1": "lau-dai", "tp-a2": "rung", "tp-a3": "sa-mac", "tp-b1": "dai-duong", "tp-b2": "nui-tuyet",
  "tp-b3": "hang-dong", "tp-b4": "nong-thon", "tp-b5": "thanh-pho", "tp-b6": "vu-tru",
  "newbie-c1": "rung", "newbie-c2": "lau-dai", "newbie-c3": "nong-thon", "newbie-c4": "dai-duong",
  "newbie-c5": "sa-mac", "newbie-c6": "vu-tru",
  "basic-c01": "nui-tuyet", "basic-c02": "rung", "basic-c03": "thanh-pho", "basic-c04": "hang-dong",
  "basic-c05": "nong-thon", "basic-c06": "dai-duong", "basic-c07": "lau-dai", "basic-c08": "sa-mac",
  "basic-c09": "nui-tuyet", "basic-c10": "vu-tru",
};
let canh = "lau-dai";
function canhCuaMan() {
  if (man?.canh && CANH[man.canh]) return man.canh;
  return CANH_CHUONG[dsMan.find(m => m.id === man?.id)?.chuong] ?? "lau-dai";
}
function apDungCanh() {
  canh = canhCuaMan();
  const k = $("khung-ban-do");
  for (const c of [...k.classList]) if (c.startsWith("canh-")) k.classList.remove(c);
  k.classList.add(`canh-${canh}`);
  canvas.setAttribute("aria-label", `Bản đồ màn chơi: ${CANH[canh]}`);
  docMau();
}

function docMau() {
  const s = getComputedStyle($("khung-ban-do")), v = t => s.getPropertyValue(t).trim();
  mau = {
    nen: v("--pl-nen"), nen2: v("--pl-nen-2"), tuong: v("--pl-tuong"), tuongTren: v("--pl-tuong-tren"),
    tuong2: v("--pl-tuong-2"), trangTri: v("--pl-trang-tri"),
    da: v("--pl-da"), daSang: v("--pl-da-sang"), bay: v("--pl-bay"), bayVien: v("--pl-bay-vien"),
    co: v("--pl-co"), canCo: v("--pl-can-co"), manHinh: v("--pl-man-robo"), mat: v("--pl-mat-robo"),
    cua: v("--pl-cua"), bang: v("--pl-bang"), chuBang: v("--pl-chu-bang"),
    dat: v("--pl-dat"), datLuong: v("--pl-dat-luong"), la: v("--pl-la"), qua: v("--pl-qua"), nuoc: v("--pl-nuoc"),
    quai: v("--pl-quai"), quaiDam: v("--pl-quai-dam"), hop: v("--pl-hop"), hopVien: v("--pl-hop-vien"),
    chuHop: v("--pl-chu-hop"), dich: v("--pl-dich"),
    robo: v("--tim"), roboDam: v("--tim-dam"), do: v("--do"), vang: v("--vang"), xanh: v("--xanh"),
  };
  banMau++;
}

// Màu của Cọ vẽ (giống MAU trong luat_choi.py; bản đồ viết có dấu cũng được).
const MAU_TO = { do: "#ef4444", cam: "#f97316", vang: "#facc15", xanh: "#22c55e", lam: "#3b82f6", tim: "#a855f7",
  hong: "#f472b6", nau: "#92400e", den: "#1f2937", trang: "#f8fafc" };
const TEN_MAU = { do: "đỏ", cam: "cam", vang: "vàng", xanh: "xanh lá", lam: "xanh lam", tim: "tím", hong: "hồng",
  nau: "nâu", den: "đen", trang: "trắng" };
const BIET_DANH_MAU = { xanhla: "xanh", xanhlam: "lam", xanhduong: "lam", red: "do", yellow: "vang", green: "xanh",
  blue: "lam", black: "den", white: "trang", orange: "cam", purple: "tim", pink: "hong", brown: "nau" };
const boDau = s => String(s).normalize("NFD").replace(/[̀-ͯ]/g, "").replace(/[đĐ]/g, "d");
const chuanMau = m => { const x = boDau(m).toLowerCase().replace(/\s+/g, ""); return BIET_DANH_MAU[x] ?? x; };
const chuanO = k => String(k).split(",").map(s => Number(s.trim())).join(",");
const tachO = k => k.split(",").map(Number);
const trungO = (a, r, c) => !!a && a[0] === r && a[1] === c;

function doKichThuoc() {
  const bd = man?.banDo[banDoXem];
  if (!bd) return;
  const khung = $("khung-ban-do"), cot = bd.o[0].length, hang = bd.o.length;
  const o = Math.max(16, Math.min(64, Math.floor(Math.min((khung.clientWidth - 24) / cot, (khung.clientHeight - 24) / hang))));
  const dpr = window.devicePixelRatio || 1;
  canvas.width = Math.round(cot * o * dpr);
  canvas.height = Math.round(hang * o * dpr);
  canvas.style.width = `${cot * o}px`;
  canvas.style.height = `${hang * o}px`;
  ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  kt = { o, cot, hang };
  ve(performance.now());   // đổi cỡ canvas là bị xoá: vẽ lại ngay, không chờ khung hình sau
}

function tron(x, y, r) { ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.fill(); }
/** Số giả ngẫu nhiên 0..1 cố định theo ô: trang trí không nhảy lung tung mỗi lần vẽ. */
function hs(r, c, k = 0) {
  let h = Math.imul(r + 31, 73856093) ^ Math.imul(c + 17, 19349663) ^ Math.imul(Math.round(k * 7) + 7, 83492791);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  h ^= h >>> 16;
  return (h >>> 0) / 4294967296;
}

function veTuong(x, y, o, liTren) {
  ctx.fillStyle = mau.tuong;
  ctx.fillRect(x, y, o, o);
  if (!liTren) { ctx.fillStyle = mau.tuongTren; ctx.fillRect(x, y, o, Math.max(2, o * 0.16)); }
  ctx.strokeStyle = "rgb(0 0 0 / 14%)";
  ctx.lineWidth = 1;
  const lech = Math.round(y / o) % 2 ? 0.3 : 0.7;
  ctx.beginPath();
  ctx.moveTo(x, y + o * 0.55); ctx.lineTo(x + o, y + o * 0.55);
  ctx.moveTo(x + o * lech, y); ctx.lineTo(x + o * lech, y + o * 0.55);
  ctx.moveTo(x + o * (1 - lech), y + o * 0.55); ctx.lineTo(x + o * (1 - lech), y + o);
  ctx.stroke();
}

/** Tường theo cảnh. nb = ô kề là tường (ngoài bản đồ tính là tường), dinh = phía trên không phải tường (vẽ mặt trên). */
function veTuongCanh(r, c, x, y, o, nb, dinh) {
  if (canh === "lau-dai" || !CANH[canh]) return veTuong(x, y, o, !dinh);
  const h = hs(r, c, 5);
  ctx.save();
  ctx.beginPath(); ctx.rect(x, y, o, o); ctx.clip();
  ctx.lineCap = "round";
  switch (canh) {
    case "rung": {   // bụi cây rậm, gốc cây ở mép dưới
      ctx.fillStyle = mau.tuong; ctx.fillRect(x, y, o, o);
      const bui = [[0.27, 0.32, 0.27], [0.73, 0.3, 0.26], [0.5, 0.6, 0.3], [0.18, 0.76, 0.22], [0.84, 0.74, 0.22]];
      ctx.fillStyle = mau.tuongTren;
      for (const [a, b, k] of bui) tron(x + o * a, y + o * b, o * k * (0.88 + 0.24 * hs(r, c, a * 10)));
      ctx.fillStyle = "rgb(255 255 255 / 12%)";
      for (const [a, b, k] of bui.slice(0, 3)) tron(x + o * (a - 0.07), y + o * (b - 0.08), o * k * 0.42);
      if (!nb.b) {
        ctx.fillStyle = "rgb(0 0 0 / 20%)"; ctx.fillRect(x, y + o * 0.88, o, o * 0.12);
        ctx.fillStyle = mau.tuong2; ctx.fillRect(x + o * 0.45, y + o * 0.8, o * 0.1, o * 0.2);
      }
      if (h < 0.3) { ctx.fillStyle = mau.qua; for (const [a, b] of [[0.3, 0.45], [0.38, 0.38], [0.66, 0.52]]) tron(x + o * a, y + o * b, o * 0.04); }
      break;
    }
    case "sa-mac": {   // khối đá sa thạch có vân, thỉnh thoảng một cây xương rồng
      ctx.fillStyle = mau.tuong; ctx.fillRect(x, y, o, o);
      if (dinh) { ctx.fillStyle = mau.tuongTren; ctx.fillRect(x, y, o, o * 0.2); }
      ctx.strokeStyle = "rgb(0 0 0 / 14%)"; ctx.lineWidth = Math.max(1, o * 0.03);
      for (const yy of [0.45, 0.74]) {
        const lech = (hs(r, c, yy * 10) - 0.5) * 0.14;
        ctx.beginPath(); ctx.moveTo(x, y + o * yy); ctx.quadraticCurveTo(x + o * 0.5, y + o * (yy + lech), x + o, y + o * yy); ctx.stroke();
      }
      ctx.fillStyle = "rgb(0 0 0 / 12%)";
      tron(x + o * (0.2 + 0.5 * h), y + o * 0.6, o * 0.035); tron(x + o * (0.7 - 0.4 * h), y + o * 0.88, o * 0.03);
      if (dinh && h < 0.3) {
        const cx = x + o * (0.38 + 0.24 * hs(r, c, 6));
        ctx.fillStyle = mau.tuong2;
        ctx.beginPath();
        ctx.roundRect(cx - o * 0.06, y + o * 0.03, o * 0.12, o * 0.34, o * 0.06);
        ctx.roundRect(cx - o * 0.2, y + o * 0.1, o * 0.08, o * 0.15, o * 0.04);
        ctx.roundRect(cx + o * 0.12, y + o * 0.06, o * 0.08, o * 0.13, o * 0.04);
        ctx.fill();
        ctx.fillRect(cx - o * 0.17, y + o * 0.2, o * 0.13, o * 0.05);
        ctx.fillRect(cx + o * 0.04, y + o * 0.15, o * 0.12, o * 0.05);
      }
      break;
    }
    case "dai-duong": {   // đá ngầm, san hô hoặc rong biển
      ctx.fillStyle = mau.tuong; ctx.fillRect(x, y, o, o);
      ctx.fillStyle = mau.tuongTren;
      if (dinh) for (const a of [0.18, 0.5, 0.82]) tron(x + o * a, y + o * 0.06, o * 0.17);
      ctx.fillStyle = "rgb(0 0 0 / 16%)";
      tron(x + o * (0.25 + 0.5 * h), y + o * 0.72, o * 0.06); tron(x + o * (0.7 - 0.4 * h), y + o * 0.45, o * 0.04);
      ctx.lineWidth = Math.max(1.5, o * 0.07);
      if (h < 0.45) {
        const gx = x + o * (0.36 + 0.28 * hs(r, c, 7)), day = y + o * 0.96;
        const nhanh = [[0, 0, 0, -0.5], [0, -0.25, -0.2, -0.45], [0, -0.32, 0.18, -0.56], [-0.2, -0.45, -0.26, -0.62]];
        ctx.strokeStyle = ctx.fillStyle = mau.tuong2;
        ctx.beginPath();
        for (const [a, b, c2, d] of nhanh) { ctx.moveTo(gx + o * a, day + o * b); ctx.lineTo(gx + o * c2, day + o * d); }
        ctx.stroke();
        for (const [, , c2, d] of nhanh) tron(gx + o * c2, day + o * d, o * 0.05);
      } else if (h < 0.75) {
        ctx.strokeStyle = mau.la; ctx.lineWidth = Math.max(1.5, o * 0.05);
        for (const a of [0.36, 0.6]) {
          const gx = x + o * a;
          ctx.beginPath(); ctx.moveTo(gx, y + o * 0.98);
          ctx.bezierCurveTo(gx - o * 0.12, y + o * 0.76, gx + o * 0.12, y + o * 0.56, gx - o * 0.02, y + o * 0.34); ctx.stroke();
        }
      }
      break;
    }
    case "vu-tru": {   // thiên thạch: góc ngoài bo tròn, có miệng hố
      ctx.fillStyle = (r + c) % 2 ? mau.nen2 : mau.nen; ctx.fillRect(x, y, o, o);
      const R = o * 0.34, g = (a, b) => a || b ? 0 : R;
      ctx.fillStyle = mau.tuong;
      ctx.beginPath(); ctx.roundRect(x, y, o, o, [g(nb.t, nb.l), g(nb.t, nb.r), g(nb.b, nb.r), g(nb.b, nb.l)]); ctx.fill();
      ctx.lineWidth = Math.max(1, o * 0.03);
      for (let k = 0; k < 2; k++) if (hs(r, c, 10 + k) < 0.75) {
        const cx = x + o * (0.27 + 0.46 * hs(r, c, 12 + k)), cy = y + o * (0.27 + 0.46 * hs(r, c, 14 + k)), rr = o * (0.07 + 0.07 * hs(r, c, 16 + k));
        ctx.fillStyle = mau.tuong2; tron(cx, cy, rr);
        ctx.strokeStyle = mau.tuongTren; ctx.beginPath(); ctx.arc(cx, cy, rr, 0.2 * Math.PI, 0.9 * Math.PI); ctx.stroke();
      }
      if (!nb.t) {
        ctx.strokeStyle = mau.tuongTren; ctx.lineWidth = Math.max(1, o * 0.05);
        ctx.beginPath(); ctx.moveTo(x + (nb.l ? 0 : R), y + o * 0.07); ctx.lineTo(x + o - (nb.r ? 0 : R), y + o * 0.07); ctx.stroke();
      }
      break;
    }
    case "nui-tuyet": {   // khối băng có vệt sáng, vết nứt, tuyết phủ trên đỉnh
      ctx.fillStyle = mau.tuong; ctx.fillRect(x, y, o, o);
      ctx.strokeStyle = "rgb(255 255 255 / 40%)"; ctx.lineWidth = Math.max(1, o * 0.05);
      ctx.beginPath();
      ctx.moveTo(x + o * 0.16, y + o * 0.62); ctx.lineTo(x + o * 0.42, y + o * 0.36);
      ctx.moveTo(x + o * 0.26, y + o * 0.76); ctx.lineTo(x + o * 0.4, y + o * 0.62);
      ctx.stroke();
      ctx.strokeStyle = mau.tuong2; ctx.lineWidth = Math.max(1, o * 0.025);
      const kx = x + o * (0.55 + 0.25 * h);
      ctx.beginPath(); ctx.moveTo(kx, y + o); ctx.lineTo(kx - o * 0.08, y + o * 0.8); ctx.lineTo(kx + o * 0.04, y + o * 0.66); ctx.lineTo(kx - o * 0.02, y + o * 0.52); ctx.stroke();
      ctx.strokeStyle = "rgb(0 0 0 / 10%)"; ctx.lineWidth = 1; ctx.strokeRect(x + 0.5, y + 0.5, o - 1, o - 1);
      if (dinh) {
        ctx.fillStyle = mau.tuongTren;
        ctx.fillRect(x, y, o, o * 0.15);
        tron(x + o * 0.22, y + o * 0.15, o * 0.08); tron(x + o * 0.58, y + o * 0.17, o * 0.1); tron(x + o * 0.88, y + o * 0.13, o * 0.06);
      }
      break;
    }
    case "nong-thon": {   // bờ rào gỗ trước hàng cây xanh
      ctx.fillStyle = mau.tuong2; ctx.fillRect(x, y, o, o);
      ctx.fillStyle = "rgb(255 255 255 / 10%)";
      for (const [a, b] of [[0.2, 0.18], [0.6, 0.12], [0.86, 0.46], [0.36, 0.52], [0.7, 0.82], [0.14, 0.84]]) tron(x + o * a, y + o * b, o * 0.12);
      ctx.fillStyle = mau.tuong;
      ctx.fillRect(x, y + o * 0.36, o, o * 0.1); ctx.fillRect(x, y + o * 0.64, o, o * 0.1);
      ctx.fillStyle = mau.tuongTren;
      for (const a of [0.18, 0.68]) {
        ctx.beginPath();
        ctx.moveTo(x + o * a, y + o * 0.94); ctx.lineTo(x + o * a, y + o * 0.26); ctx.lineTo(x + o * (a + 0.07), y + o * 0.15);
        ctx.lineTo(x + o * (a + 0.14), y + o * 0.26); ctx.lineTo(x + o * (a + 0.14), y + o * 0.94); ctx.closePath(); ctx.fill();
      }
      ctx.strokeStyle = "rgb(0 0 0 / 18%)"; ctx.lineWidth = 1;
      ctx.beginPath(); ctx.moveTo(x, y + o * 0.46); ctx.lineTo(x + o, y + o * 0.46); ctx.moveTo(x, y + o * 0.74); ctx.lineTo(x + o, y + o * 0.74); ctx.stroke();
      if (h < 0.25) hoa(x + o * 0.47, y + o * 0.18, o, mau.trangTri);
      break;
    }
    case "hang-dong": {   // vách đá nhiều mặt, có pha lê
      ctx.fillStyle = mau.tuong; ctx.fillRect(x, y, o, o);
      ctx.fillStyle = mau.tuongTren;
      ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(x + o * (0.5 + 0.4 * h), y); ctx.lineTo(x + o * 0.3, y + o * (0.4 + 0.2 * h)); ctx.lineTo(x, y + o * 0.55); ctx.closePath(); ctx.fill();
      ctx.fillStyle = "rgb(0 0 0 / 18%)";
      ctx.beginPath(); ctx.moveTo(x + o, y + o); ctx.lineTo(x + o * 0.4, y + o); ctx.lineTo(x + o * 0.75, y + o * 0.55); ctx.lineTo(x + o, y + o * 0.4); ctx.closePath(); ctx.fill();
      if (h < 0.28) for (const [a, cao, ng] of [[0.36, 0.34, -0.3], [0.54, 0.46, 0.08], [0.68, 0.28, 0.42]]) {
        ctx.save(); ctx.translate(x + o * a, y + o * 0.94); ctx.rotate(ng);
        ctx.fillStyle = mau.tuong2;
        ctx.beginPath(); ctx.moveTo(-o * 0.06, 0); ctx.lineTo(-o * 0.06, -o * cao * 0.75); ctx.lineTo(0, -o * cao); ctx.lineTo(o * 0.06, -o * cao * 0.75); ctx.lineTo(o * 0.06, 0); ctx.closePath(); ctx.fill();
        ctx.fillStyle = "rgb(255 255 255 / 35%)"; ctx.fillRect(-o * 0.04, -o * cao * 0.7, o * 0.025, o * cao * 0.6);
        ctx.restore();
      }
      break;
    }
    case "thanh-pho": {   // tấm kim loại có đinh tán, đèn hoặc khe gió
      ctx.fillStyle = mau.tuong; ctx.fillRect(x, y, o, o);
      if (dinh) { ctx.fillStyle = mau.tuongTren; ctx.fillRect(x, y, o, o * 0.1); }
      ctx.strokeStyle = mau.tuongTren; ctx.lineWidth = Math.max(1, o * 0.035); ctx.strokeRect(x + o * 0.12, y + o * 0.18, o * 0.76, o * 0.7);
      ctx.fillStyle = mau.tuongTren;
      for (const [a, b] of [[0.2, 0.26], [0.8, 0.26], [0.2, 0.8], [0.8, 0.8]]) tron(x + o * a, y + o * b, o * 0.035);
      if (h < 0.4) {
        ctx.fillStyle = mau.tuong2; ctx.globalAlpha = 0.35;
        ctx.beginPath(); ctx.roundRect(x + o * 0.3, y + o * 0.47, o * 0.4, o * 0.12, o * 0.06); ctx.fill();
        nen.dong.push([x + o * 0.3, y + o * 0.47, hs(r, c, 8)]);   // đèn nhấp nháy (veHoatCanh)
      } else {
        ctx.strokeStyle = "rgb(0 0 0 / 28%)"; ctx.lineWidth = Math.max(1, o * 0.03);
        ctx.beginPath(); for (const b of [0.42, 0.53, 0.64]) { ctx.moveTo(x + o * 0.3, y + o * b); ctx.lineTo(x + o * 0.7, y + o * b); } ctx.stroke();
      }
      break;
    }
  }
  ctx.restore();
  if (canh === "hang-dong" && !nb.b) {   // nhũ đá thò xuống ô nền bên dưới
    ctx.fillStyle = mau.tuong;
    for (const a of [0.25 + 0.2 * h, 0.72]) {
      ctx.beginPath(); ctx.moveTo(x + o * (a - 0.07), y + o); ctx.lineTo(x + o * a, y + o * (1.1 + 0.08 * hs(r, c, a * 10))); ctx.lineTo(x + o * (a + 0.07), y + o); ctx.closePath(); ctx.fill();
    }
  }
}

function coCo(x, y, o, mauCo) {
  ctx.strokeStyle = mauCo; ctx.lineWidth = Math.max(1, o * 0.03); ctx.lineCap = "round";
  ctx.beginPath();
  ctx.moveTo(x, y); ctx.lineTo(x - o * 0.06, y - o * 0.09);
  ctx.moveTo(x, y); ctx.lineTo(x, y - o * 0.12);
  ctx.moveTo(x, y); ctx.lineTo(x + o * 0.06, y - o * 0.09);
  ctx.stroke();
}
function hoa(x, y, o, mauCanh) {
  ctx.fillStyle = mauCanh;
  for (let k = 0; k < 5; k++) { const g = k * Math.PI * 2 / 5; tron(x + Math.cos(g) * o * 0.04, y + Math.sin(g) * o * 0.04, o * 0.03); }
  ctx.fillStyle = "#facc15"; tron(x, y, o * 0.025);
}
function sao4(x, y, r) {
  ctx.beginPath(); ctx.moveTo(x, y - r);
  ctx.quadraticCurveTo(x, y, x + r, y); ctx.quadraticCurveTo(x, y, x, y + r);
  ctx.quadraticCurveTo(x, y, x - r, y); ctx.quadraticCurveTo(x, y, x, y - r); ctx.fill();
}

/** Trang trí nhỏ trên ô nền trống (vẽ một lần vào nền); chi tiết động thì ghi vào nen.dong cho veHoatCanh. */
function veTrangTriNen(r, c) {
  const o = kt.o, x = c * o, y = r * o, h = hs(r, c, 1), px = x + o * (0.2 + 0.6 * hs(r, c, 2)), py = y + o * (0.22 + 0.6 * hs(r, c, 3));
  ctx.save();
  ctx.fillStyle = ctx.strokeStyle = mau.trangTri;
  ctx.lineWidth = Math.max(1, o * 0.03); ctx.lineCap = "round";
  switch (canh) {
    case "lau-dai":
      if (h < 0.14) { ctx.beginPath(); ctx.roundRect(px - o * 0.1, py - o * 0.04, o * 0.13, o * 0.08, o * 0.03); ctx.roundRect(px + o * 0.05, py, o * 0.08, o * 0.06, o * 0.02); ctx.fill(); }
      break;
    case "rung": case "nong-thon":
      if (h < 0.3) coCo(px, py, o, canh === "rung" ? mau.trangTri : mau.tuong2);
      else if (h < 0.4) hoa(px, py, o, canh === "rung" ? "#ffffff" : mau.trangTri);
      break;
    case "sa-mac":
      if (h < 0.22) { ctx.beginPath(); ctx.arc(px, py + o * 0.1, o * 0.14, 1.15 * Math.PI, 1.85 * Math.PI); ctx.arc(px + o * 0.05, py + o * 0.2, o * 0.14, 1.15 * Math.PI, 1.85 * Math.PI); ctx.stroke(); }
      else if (h < 0.3) { tron(px, py, o * 0.04); tron(px + o * 0.07, py + o * 0.03, o * 0.025); }
      break;
    case "dai-duong":
      if (h < 0.18) { tron(px, py, o * 0.02); tron(px + o * 0.06, py + o * 0.04, o * 0.015); tron(px - o * 0.05, py + o * 0.05, o * 0.018); }
      else if (h < 0.25) {   // vỏ sò
        ctx.beginPath(); ctx.moveTo(px, py + o * 0.06); ctx.arc(px, py + o * 0.06, o * 0.08, 1.1 * Math.PI, 1.9 * Math.PI); ctx.closePath(); ctx.fill();
      }
      if (hs(r, c, 9) < 0.14) nen.dong.push([x + o * (0.3 + 0.4 * hs(r, c, 4)), y + o * 0.9, hs(r, c, 4)]);
      break;
    case "vu-tru":
      if (h < 0.5) { ctx.globalAlpha = 0.7; tron(px, py, o * (0.012 + 0.018 * hs(r, c, 4))); if (h < 0.2) nen.dong.push([px, py, hs(r, c, 4)]); }
      break;
    case "nui-tuyet":
      if (h < 0.22) { ctx.beginPath(); ctx.moveTo(px - o * 0.05, py); ctx.lineTo(px + o * 0.05, py); ctx.moveTo(px, py - o * 0.05); ctx.lineTo(px, py + o * 0.05); ctx.stroke(); }
      break;
    case "hang-dong":
      if (h < 0.2) { tron(px, py, o * 0.035); tron(px + o * 0.06, py + o * 0.02, o * 0.022); }
      else if (h < 0.26) {   // nấm nhỏ
        ctx.fillRect(px - o * 0.015, py - o * 0.02, o * 0.03, o * 0.07);
        ctx.fillStyle = mau.qua; ctx.beginPath(); ctx.arc(px, py - o * 0.02, o * 0.06, Math.PI, 0); ctx.fill();
      }
      break;
    case "thanh-pho":
      ctx.lineWidth = 1; ctx.strokeRect(x + 0.5, y + 0.5, o - 1, o - 1);
      if (h < 0.1) { ctx.globalAlpha = 0.8; for (let k = 0; k < 3; k++) tron(x + o * (0.35 + k * 0.15), y + o * 0.5, o * 0.025); }
      break;
  }
  ctx.restore();
}

/** Ô đất trồng (G): luống đất có rãnh. */
function veDatTrong(x, y, o) {
  ctx.fillStyle = mau.dat;
  ctx.beginPath(); ctx.roundRect(x + o * 0.06, y + o * 0.08, o * 0.88, o * 0.84, o * 0.14); ctx.fill();
  ctx.strokeStyle = mau.datLuong; ctx.lineWidth = Math.max(1, o * 0.05); ctx.lineCap = "round";
  ctx.beginPath();
  for (const yy of [0.3, 0.5, 0.7]) { ctx.moveTo(x + o * 0.18, y + o * yy); ctx.lineTo(x + o * 0.82, y + o * yy); }
  ctx.stroke();
  ctx.fillStyle = mau.datLuong;   // lấm tấm đất
  for (const [a, b] of [[0.26, 0.2], [0.62, 0.4], [0.4, 0.6], [0.74, 0.8], [0.2, 0.82]]) tron(x + o * a, y + o * b, o * 0.02);
}

// Nền vẽ sẵn: ô nền, tường, đất trồng, bảng số, trang trí. Chỉ vẽ lại khi đổi bản đồ, cỡ, cảnh hay màu sáng/tối.
const nen = { cv: document.createElement("canvas"), bd: null, o: 0, dpr: 0, canh: "", ban: -1, dong: [] };
function veNen(bd) {
  const { o, cot, hang } = kt, dpr = window.devicePixelRatio || 1;
  if (nen.bd === bd && nen.o === o && nen.dpr === dpr && nen.canh === canh && nen.ban === banMau
    && nen.cv.width === canvas.width && nen.cv.height === canvas.height) return nen.cv;
  Object.assign(nen, { bd, o, dpr, canh, ban: banMau, dong: [] });
  nen.cv.width = canvas.width;
  nen.cv.height = canvas.height;
  const c2 = nen.cv.getContext("2d");
  c2.setTransform(dpr, 0, 0, dpr, 0, 0);
  c2.clearRect(0, 0, cot * o, hang * o);
  ctx = c2;
  try {
    const laTuong = (r, c) => r < 0 || c < 0 || r >= hang || c >= cot || bd.o[r][c] === "#";
    const coVat = new Set([bd.tranh, bd.hop, bd.dichHop, bd.bang].flatMap(x => Object.keys(x ?? {})).map(chuanO));
    for (const q of bd.quai ?? []) coVat.add(`${q.o[0]},${q.o[1]}`);
    for (let r = 0; r < hang; r++) for (let c = 0; c < cot; c++) {
      if (bd.o[r][c] === "#") continue;
      ctx.fillStyle = (r + c) % 2 ? mau.nen2 : mau.nen;
      ctx.fillRect(c * o, r * o, o, o);
      if (bd.o[r][c] === "." && !coVat.has(`${r},${c}`)) veTrangTriNen(r, c);
    }
    for (let r = 0; r < hang; r++) for (let c = 0; c < cot; c++) if (bd.o[r][c] === "G") veDatTrong(c * o, r * o, o);
    for (let r = 0; r < hang; r++) for (let c = 0; c < cot; c++) if (bd.o[r][c] === "#")
      veTuongCanh(r, c, c * o, r * o, o, { t: laTuong(r - 1, c), b: laTuong(r + 1, c), l: laTuong(r, c - 1), r: laTuong(r, c + 1) },
        !(r > 0 && bd.o[r - 1][c] === "#"));
    for (let r = 0; r < hang; r++) for (let c = 0; c < cot; c++)
      if (bd.o[r][c] === "B") veBang(c * o, r * o, o, bd.bang?.[`${r},${c}`]);
    if (canh === "nui-tuyet") for (let k = 0; k < Math.max(8, Math.round(cot * hang / 5)); k++) nen.dong.push([hs(k, 3, 11), hs(k, 5, 12)]);
  } finally { ctx = ctxChinh; }
  return nen.cv;
}

/** Chi tiết động của cảnh: sao lấp lánh, bong bóng, tuyết rơi, đèn nhấp nháy. Ít hình, vẽ mỗi khung. */
function veHoatCanh(now) {
  const { o, cot, hang } = kt, ds = nen.dong;
  if (!ds.length) return;
  ctx.save();
  if (canh === "vu-tru") {
    ctx.fillStyle = mau.trangTri;
    for (const [x, y, ph] of ds) {
      const a = Math.sin(now / 700 + ph * 6.28);
      if (a <= 0.1) continue;
      ctx.globalAlpha = a * 0.9; sao4(x, y, o * 0.08 * a);
    }
  } else if (canh === "dai-duong") {
    ctx.strokeStyle = mau.trangTri; ctx.lineWidth = Math.max(1, o * 0.025);
    for (const [x, y, ph] of ds) {
      const t = (now / 2600 + ph) % 1;
      ctx.globalAlpha = Math.sin(t * Math.PI) * 0.7;
      ctx.beginPath(); ctx.arc(x + Math.sin(t * 6 + ph * 6) * o * 0.06, y - t * o * 1.3, o * (0.035 + 0.03 * ph), 0, Math.PI * 2); ctx.stroke();
    }
  } else if (canh === "nui-tuyet") {
    ctx.fillStyle = mau.trangTri; ctx.globalAlpha = 0.85;
    for (const [xf, ph] of ds) {
      const y = ((now / 9000 + ph) % 1) * hang * o, x = xf * cot * o + Math.sin(now / 900 + ph * 6) * o * 0.3;
      tron(x, y, o * (0.03 + 0.02 * ph));
    }
  } else if (canh === "thanh-pho") {
    ctx.fillStyle = mau.tuong2;
    for (const [x, y, ph] of ds) {
      ctx.globalAlpha = 0.3 + 0.5 * (0.5 + 0.5 * Math.sin(now / 420 + ph * 6.28));
      ctx.beginPath(); ctx.roundRect(x, y, o * 0.4, o * 0.12, o * 0.06); ctx.fill();
    }
  }
  ctx.restore();
}

function veBay(x, y, o) {
  const cx = x + o / 2, cy = y + o / 2;
  ctx.fillStyle = mau.bay;
  ctx.beginPath(); ctx.ellipse(cx, cy, o * 0.36, o * 0.3, 0, 0, Math.PI * 2); ctx.fill();
  ctx.fillStyle = mau.bayVien;
  for (let k = -2; k <= 2; k++) {   // gai nhọn trong hố
    const gx = cx + k * o * 0.12, day = cy + o * 0.15;
    ctx.beginPath(); ctx.moveTo(gx - o * 0.05, day); ctx.lineTo(gx, day - o * (0.22 - Math.abs(k) * 0.04)); ctx.lineTo(gx + o * 0.05, day); ctx.fill();
  }
  ctx.strokeStyle = mau.bayVien;
  ctx.lineWidth = Math.max(1, o * 0.04);
  ctx.beginPath(); ctx.ellipse(cx, cy, o * 0.36, o * 0.3, 0, 0, Math.PI * 2); ctx.stroke();
}

function veCo(x, y, o, now) {
  const can = x + o * 0.32, day = y + o * 0.84, dinh = y + o * 0.14, gio = Math.sin(now / 240) * o * 0.04;
  ctx.fillStyle = "rgb(0 0 0 / 15%)";
  ctx.beginPath(); ctx.ellipse(can, day, o * 0.16, o * 0.05, 0, 0, Math.PI * 2); ctx.fill();
  ctx.strokeStyle = mau.canCo;
  ctx.lineWidth = Math.max(1.5, o * 0.05);
  ctx.lineCap = "round";
  ctx.beginPath(); ctx.moveTo(can, day); ctx.lineTo(can, dinh); ctx.stroke();
  ctx.fillStyle = mau.co;
  ctx.beginPath();
  ctx.moveTo(can, dinh);
  ctx.quadraticCurveTo(can + o * 0.2, dinh - o * 0.04 + gio, can + o * 0.44, dinh + o * 0.06 + gio);
  ctx.lineTo(can + o * 0.44, dinh + o * 0.3 + gio);
  ctx.quadraticCurveTo(can + o * 0.2, dinh + o * 0.2 - gio, can, dinh + o * 0.3);
  ctx.closePath(); ctx.fill();
}

/** Đá quý; nhat (0..1) = đang được nhặt: bay lên và mờ dần. */
function veDa(x, y, o, now, nhat = 0) {
  const cx = x + o / 2, cy = y + o / 2 - nhat * o * 0.6, s = o * 0.2 * (1 + 0.06 * Math.sin(now / 300 + x * 0.7 + y));
  ctx.save();
  ctx.globalAlpha = 1 - nhat;
  ctx.fillStyle = mau.da;
  ctx.beginPath(); ctx.moveTo(cx, cy - s); ctx.lineTo(cx + s * 0.9, cy - s * 0.2); ctx.lineTo(cx, cy + s); ctx.lineTo(cx - s * 0.9, cy - s * 0.2); ctx.closePath(); ctx.fill();
  ctx.globalAlpha = (1 - nhat) * 0.85;
  ctx.fillStyle = mau.daSang;
  ctx.beginPath(); ctx.moveTo(cx, cy - s); ctx.lineTo(cx + s * 0.35, cy - s * 0.2); ctx.lineTo(cx, cy - s * 0.02); ctx.lineTo(cx - s * 0.45, cy - s * 0.2); ctx.closePath(); ctx.fill();
  ctx.restore();
}

function veRobo(cx, cy, o, { huong = "phai", co = 1, xoay = 0, mo = 1, nay = 0, doDo = false }) {
  const s = o * 0.33 * co, [dy, dx] = HUONG[huong] ?? [0, 1];
  ctx.save();
  ctx.globalAlpha = mo * 0.18 * Math.max(0, 1 - nay / o);
  ctx.fillStyle = "#000";
  ctx.beginPath(); ctx.ellipse(cx, cy + s * 1.05, s * 0.9, s * 0.22, 0, 0, Math.PI * 2); ctx.fill();
  ctx.globalAlpha = mo;
  ctx.translate(cx, cy - nay);
  ctx.rotate(xoay);
  ctx.strokeStyle = mau.roboDam;   // ăng-ten
  ctx.lineWidth = Math.max(1.5, s * 0.13);
  ctx.lineCap = "round";
  ctx.beginPath(); ctx.moveTo(0, -s * 0.85); ctx.lineTo(0, -s * 1.2); ctx.stroke();
  ctx.fillStyle = mau.vang;
  tron(0, -s * 1.28, s * 0.16);
  ctx.fillStyle = doDo ? mau.do : mau.robo;   // thân
  ctx.beginPath(); ctx.roundRect(-s, -s * 0.85, s * 2, s * 1.75, s * 0.4); ctx.fill();
  ctx.fillStyle = mau.manHinh;   // mặt
  ctx.beginPath(); ctx.roundRect(-s * 0.72, -s * 0.58, s * 1.44, s * 0.9, s * 0.26); ctx.fill();
  ctx.fillStyle = mau.mat;   // mắt nhìn theo hướng đi
  for (const ex of [-0.3, 0.3]) tron(s * (ex + dx * 0.13), s * (-0.13 + dy * 0.1), s * 0.13);
  ctx.strokeStyle = mau.mat;
  ctx.lineWidth = Math.max(1, s * 0.07);
  ctx.beginPath(); ctx.arc(s * dx * 0.1, s * 0.06, s * 0.16, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke();
  ctx.fillStyle = mau.roboDam;   // bánh xe
  ctx.beginPath(); ctx.roundRect(-s * 0.82, s * 0.82, s * 0.55, s * 0.24, s * 0.1); ctx.roundRect(s * 0.27, s * 0.82, s * 0.55, s * 0.24, s * 0.1); ctx.fill();
  ctx.restore();
}

/** Cửa khoá: cánh gỗ có ổ khoá; mo (0..1) = đang mở: mờ dần. */
function veCua(x, y, o, mo = 0) {
  ctx.save();
  ctx.globalAlpha = 1 - mo;
  ctx.fillStyle = mau.cua;
  ctx.beginPath(); ctx.roundRect(x + o * 0.12, y + o * 0.06, o * 0.76, o * 0.9, [o * 0.3, o * 0.3, o * 0.04, o * 0.04]); ctx.fill();
  ctx.strokeStyle = "rgb(0 0 0 / 25%)";
  ctx.lineWidth = Math.max(1, o * 0.03);
  ctx.beginPath(); ctx.moveTo(x + o * 0.5, y + o * 0.2); ctx.lineTo(x + o * 0.5, y + o * 0.92); ctx.stroke();
  ctx.fillStyle = mau.vang;
  tron(x + o * 0.5, y + o * 0.52, o * 0.09);
  ctx.fillStyle = "rgb(0 0 0 / 55%)";
  ctx.fillRect(x + o * 0.48, y + o * 0.52, o * 0.04, o * 0.1);
  ctx.restore();
}

/** Bảng số cắm trên nền: tấm gỗ ghi giá trị (chữ tự thu nhỏ cho vừa ô; dài quá thì xem đủ ở dòng "Bảng" dưới bản đồ). */
function veBang(x, y, o, giaTri) {
  ctx.fillStyle = mau.canCo;
  ctx.fillRect(x + o * 0.47, y + o * 0.55, o * 0.06, o * 0.35);
  ctx.fillStyle = mau.bang;
  ctx.beginPath(); ctx.roundRect(x + o * 0.06, y + o * 0.14, o * 0.88, o * 0.46, o * 0.08); ctx.fill();
  let chu = chuBang(giaTri), co = Math.round(o * 0.3);
  ctx.font = `700 ${co}px "JetBrains Mono", ui-monospace, monospace`;
  while (co > 8 && ctx.measureText(chu).width > o * 0.8) { co--; ctx.font = `700 ${co}px "JetBrains Mono", ui-monospace, monospace`; }
  while (chu.length > 2 && ctx.measureText(chu).width > o * 0.8) chu = chu.slice(0, -2) + "…";
  ctx.fillStyle = mau.chuBang;
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillText(chu, x + o / 2, y + o * 0.37);
}

function veBongNoi(cx, cy, o, chu, p) {
  ctx.save();
  ctx.globalAlpha = Math.sin(p * Math.PI);
  ctx.fillStyle = mau.manHinh;
  tron(cx, cy, o * 0.18);
  ctx.fillStyle = mau.mat;
  ctx.font = `700 ${Math.round(o * 0.26)}px "Be Vietnam Pro", system-ui, sans-serif`;
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillText(chu, cx, cy + 1);
  ctx.restore();
}

function veNoSao(cx, cy, o, p) {
  ctx.save();
  ctx.fillStyle = mau.vang;
  ctx.globalAlpha = 1 - p;
  for (let k = 0; k < 10; k++) {
    const g = k / 10 * Math.PI * 2 + 0.3, xa = o * (0.3 + 0.9 * muot(p)), r = o * 0.08 * (1 - p * 0.5);
    const x = cx + Math.cos(g) * xa, y = cy + Math.sin(g) * xa;
    ctx.beginPath();
    for (let d = 0; d < 8; d++) { const a = d * Math.PI / 4, rr = d % 2 ? r * 0.4 : r; ctx.lineTo(x + Math.cos(a) * rr, y + Math.sin(a) * rr); }
    ctx.closePath(); ctx.fill();
  }
  ctx.restore();
}

/** Dấu ✗ nhỏ (ô tô sai, hộp sai chỗ), viền sáng để nổi trên mọi nền. */
function veDauX(cx, cy, s) {
  ctx.save();
  ctx.lineCap = "round";
  for (const [mauNet, day] of [["rgb(255 255 255 / 85%)", s * 0.75], [mau.do, s * 0.4]]) {
    ctx.strokeStyle = mauNet; ctx.lineWidth = Math.max(1.2, day);
    ctx.beginPath(); ctx.moveTo(cx - s, cy - s); ctx.lineTo(cx + s, cy + s); ctx.moveTo(cx + s, cy - s); ctx.lineTo(cx - s, cy + s); ctx.stroke();
  }
  ctx.restore();
}
function veDauTich(cx, cy, s) {
  ctx.save();
  ctx.fillStyle = mau.xanh; tron(cx, cy, s);
  ctx.strokeStyle = "#fff"; ctx.lineWidth = Math.max(1.2, s * 0.3); ctx.lineCap = "round"; ctx.lineJoin = "round";
  ctx.beginPath(); ctx.moveTo(cx - s * 0.45, cy); ctx.lineTo(cx - s * 0.1, cy + s * 0.35); ctx.lineTo(cx + s * 0.5, cy - s * 0.35); ctx.stroke();
  ctx.restore();
}
function veGiot(cx, cy, s) {
  ctx.beginPath(); ctx.moveTo(cx, cy - s);
  ctx.bezierCurveTo(cx + s * 0.9, cy + s * 0.1, cx + s * 0.6, cy + s * 0.8, cx, cy + s * 0.8);
  ctx.bezierCurveTo(cx - s * 0.6, cy + s * 0.8, cx - s * 0.9, cy + s * 0.1, cx, cy - s);
  ctx.fill();
}

// ---------- Vẽ tranh ----------
/** Ô tranh chưa tô: viền nét đứt + chấm màu cần vẽ. Ô đã tô: màu đặc; sai màu hoặc tô thừa thì có ✗. */
function veTranh(st, ev, p) {
  const o = kt.o, tranh = phat.tranh;
  ctx.save();
  for (const [k, m] of tranh) {
    if (st.mau.has(k)) continue;
    const [r, c] = tachO(k), x = c * o, y = r * o;
    ctx.strokeStyle = ctx.fillStyle = MAU_TO[m] ?? "#888";
    ctx.lineWidth = Math.max(1.5, o * 0.05);
    ctx.setLineDash([o * 0.1, o * 0.07]);
    ctx.globalAlpha = 0.9;
    ctx.beginPath(); ctx.roundRect(x + o * 0.12, y + o * 0.12, o * 0.76, o * 0.76, o * 0.12); ctx.stroke();
    ctx.setLineDash([]);
    ctx.globalAlpha = 0.6; tron(x + o / 2, y + o / 2, o * 0.09);
    if (m === "trang" || m === "den") { ctx.globalAlpha = 0.5; ctx.strokeStyle = "rgb(127 127 127)"; ctx.lineWidth = 1; ctx.beginPath(); ctx.arc(x + o / 2, y + o / 2, o * 0.09, 0, Math.PI * 2); ctx.stroke(); }
    ctx.globalAlpha = 1;
  }
  const oTo = (x, y, m) => {
    ctx.fillStyle = MAU_TO[m] ?? "#888";
    ctx.beginPath(); ctx.roundRect(x + o * 0.05, y + o * 0.05, o * 0.9, o * 0.9, o * 0.12); ctx.fill();
    ctx.strokeStyle = "rgb(127 127 127 / 55%)"; ctx.lineWidth = 1; ctx.stroke();
  };
  for (const [k, m] of st.mau) {
    const [r, c] = tachO(k), x = c * o, y = r * o;
    if (ev?.loai === "to" && trungO(ev.o, r, c)) continue;   // đang tô lại: vẽ ở dưới
    oTo(x, y, m);
    if (tranh.size && tranh.get(k) !== m) {
      if (tranh.has(k)) { ctx.fillStyle = MAU_TO[tranh.get(k)]; tron(x + o * 0.2, y + o * 0.8, o * 0.08); }
      veDauX(x + o * 0.8, y + o * 0.2, o * 0.07);
    }
  }
  if (ev?.loai === "to") {   // màu loang dần từ giữa ô
    const [r, c] = ev.o, x = c * o, y = r * o, cu = st.mau.get(`${r},${c}`);
    if (cu) oTo(x, y, cu);
    ctx.save();
    ctx.beginPath(); ctx.roundRect(x + o * 0.05, y + o * 0.05, o * 0.9, o * 0.9, o * 0.12); ctx.clip();
    ctx.fillStyle = MAU_TO[ev.mau] ?? "#888";
    tron(x + o / 2, y + o * 0.6, o * 0.75 * muot(p));
    ctx.restore();
  }
  ctx.restore();
}

// ---------- Kho hộp ----------
const TOI_DA_HIEN = 4;   // chồng cao hơn: hiện 3 hộp trên cùng, phần dưới thu gọn + số đếm
let ganRobo = () => 0;   // (hàng, cột) → 0..1: Robo đang đứng gần ô đó cỡ nào (đồ vật nhường chỗ cho Robo)
const rongHop = so => kt.o * (phat.haNoi ? 0.3 + 0.55 * Math.min(1, so / phat.hopLon) : 0.62);
const soBoCuc = (k, n) => Math.max(n, phat.dichHop.get(k)?.length ?? 0);
/** Chân chồng hộp ở ô (r, c): tâm ngang, đáy, cao một hộp, tỉ lệ (nhỏ lại khi Robo đứng cùng ô). */
function chanChong(r, c, n) {
  const o = kt.o, f = ganRobo(r, c), co = 1 - 0.2 * f;
  return { giua: c * o + o / 2 + f * o * 0.24, day: r * o + o * 0.92, h: o * (n <= 3 ? 0.24 : 0.19) * co, co };
}
/** Chỗ vẽ hộp thứ i (0 = dưới cùng) của chồng n hộp ở ô (r, c); null = nằm trong phần thu gọn. */
function oHop(r, c, i, n, so) {
  const { giua, day, h, co } = chanChong(r, c, n), w = rongHop(so) * co;
  let khe = i;
  if (n > TOI_DA_HIEN) { if (i < n - 3) return null; khe = i - (n - 3) + 1; }
  return { x: giua - w / 2, y: day - (khe + 1) * h, w, h };
}
function veHop(b, so, ma = false) {
  const { x, y, w, h } = b;
  ctx.save();
  if (ma) {   // hộp mờ: chồng cần xếp
    ctx.globalAlpha = 0.75;
    ctx.strokeStyle = mau.dich; ctx.lineWidth = Math.max(1, h * 0.09); ctx.setLineDash([h * 0.25, h * 0.18]);
    ctx.fillStyle = "rgb(127 127 127 / 10%)";
    ctx.beginPath(); ctx.roundRect(x + 1, y + 1, w - 2, h - 2, h * 0.18); ctx.fill(); ctx.stroke();
    ctx.setLineDash([]);
  } else {
    ctx.fillStyle = mau.hop; ctx.strokeStyle = mau.hopVien; ctx.lineWidth = Math.max(1, h * 0.09);
    ctx.beginPath(); ctx.roundRect(x + 0.5, y + 0.5, w - 1, h - 1, h * 0.18); ctx.fill(); ctx.stroke();
    ctx.globalAlpha = 0.5; ctx.lineWidth = 1;
    ctx.beginPath(); ctx.moveTo(x + w * 0.16, y + h * 0.2); ctx.lineTo(x + w * 0.16, y + h * 0.8); ctx.moveTo(x + w * 0.84, y + h * 0.2); ctx.lineTo(x + w * 0.84, y + h * 0.8); ctx.stroke();
    ctx.globalAlpha = 1;
  }
  let co = Math.max(6, Math.round(h * 0.8));
  ctx.font = `700 ${co}px "JetBrains Mono", ui-monospace, monospace`;
  const chu = String(so);
  while (co > 6 && ctx.measureText(chu).width > w * 0.62) { co--; ctx.font = `700 ${co}px "JetBrains Mono", ui-monospace, monospace`; }
  ctx.fillStyle = ma ? mau.dich : mau.chuHop;
  ctx.textAlign = "center"; ctx.textBaseline = "middle";
  ctx.fillText(chu, x + w / 2, y + h / 2 + 1);
  ctx.restore();
}
/** Chồng hộp a ở ô (r, c), bố cục theo n hộp (n ≥ a.length: để khớp với chồng mờ cần xếp). */
function veChong(r, c, a, n = a.length) {
  const o = kt.o;
  if (!a.length) return;
  if (n > TOI_DA_HIEN) {   // các hộp dưới thu gọn thành lớp mỏng ở khe dưới cùng
    const { giua, day, h, co } = chanChong(r, c, n), w = rongHop(phat.hopLon) * co, lop = Math.min(a.length, n - 3, 4);
    ctx.fillStyle = mau.hop; ctx.strokeStyle = mau.hopVien; ctx.lineWidth = 1;
    for (let j = 0; j < lop; j++) { ctx.beginPath(); ctx.roundRect(giua - w / 2, day - (j + 1) * h / 4, w, h / 4, 2); ctx.fill(); ctx.stroke(); }
    const f = ganRobo(r, c), bx = c * o + o * (0.86 + 0.12 * f), by = r * o + o * 0.14;   // số hộp cả chồng
    ctx.fillStyle = mau.hopVien; tron(bx, by, o * 0.13);
    ctx.fillStyle = "#fff"; ctx.font = `700 ${Math.round(o * 0.15)}px "Be Vietnam Pro", system-ui, sans-serif`;
    ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(`${a.length}`, bx, by + 1);
  }
  for (let i = 0; i < a.length; i++) { const b = oHop(r, c, i, n, a[i]); if (b) veHop(b, a[i]); }
}
const cungChong = (a, b) => a.length === b.length && a.every((x, i) => x === b[i]);
function veKhoHop(st, ev) {
  const o = kt.o;
  for (const [k, dich] of phat.dichHop) {   // ô đích: thảm nét đứt + chồng mờ cần đạt
    const [r, c] = tachO(k), x = c * o, y = r * o, thuc = st.hop.get(k) ?? [], n = soBoCuc(k, thuc.length);
    ctx.save();
    ctx.fillStyle = ctx.strokeStyle = mau.dich;
    ctx.globalAlpha = 0.2;
    ctx.beginPath(); ctx.roundRect(x + o * 0.08, y + o * 0.84, o * 0.84, o * 0.12, o * 0.05); ctx.fill();
    ctx.globalAlpha = 0.9; ctx.lineWidth = Math.max(1, o * 0.03); ctx.setLineDash([o * 0.06, o * 0.05]); ctx.stroke();
    ctx.restore();
    dich.forEach((so, i) => { const b = thuc[i] !== so && oHop(r, c, i, n, so); if (b) veHop(b, so, true); });
  }
  for (const [k, chong] of st.hop) {
    const [r, c] = tachO(k);
    const a = ev?.loai === "nhac-hop" && trungO(ev.o, r, c) ? chong.slice(0, -1) : chong;
    veChong(r, c, a, soBoCuc(k, chong.length));
  }
  for (const [k, dich] of phat.dichHop) {
    const [r, c] = tachO(k), thuc = st.hop.get(k) ?? [], n = soBoCuc(k, thuc.length), f = ganRobo(r, c);
    if (cungChong(thuc, dich)) { veDauTich(c * o + o * (0.84 + 0.06 * f), r * o + o * 0.16, o * 0.11); continue; }
    thuc.forEach((so, i) => { const b = oHop(r, c, i, n, so); if (b && dich[i] !== so) veDauX(b.x + b.w - b.h * 0.3, b.y + b.h * 0.3, b.h * 0.22); });
  }
}
/** Hộp Robo đang cầm (trên đầu), hoặc đang nhấc lên / đặt xuống. */
function veHopCam(st, ev, p, cx, dau, co) {
  const o = kt.o;
  let so = st.cam, tu = null, den = null;
  if (ev?.loai === "nhac-hop") {
    so = ev.so;
    const k = ev.o.join(","), n = (st.hop.get(k) ?? []).length;
    tu = oHop(ev.o[0], ev.o[1], n - 1, soBoCuc(k, n), so);
  } else if (ev?.loai === "dat-hop") {
    so = ev.so;
    const k = ev.o.join(","), n = (st.hop.get(k) ?? []).length;
    den = oHop(ev.o[0], ev.o[1], n, soBoCuc(k, n + 1), so);
  }
  if (!so) return;
  const w = rongHop(so) * 0.8 * co, h = o * 0.17 * co, tren = { x: cx - w / 2, y: dau - o * 0.5 * co - h, w, h };
  const t = muot(p), lerp = (a, b, f) => ({ x: a.x + (b.x - a.x) * f, y: a.y + (b.y - a.y) * f, w: a.w + (b.w - a.w) * f, h: a.h + (b.h - a.h) * f });
  const b = tu ? lerp(tu, tren, t) : den ? lerp(tren, den, t) : tren;
  if ((!tu || t > 0.6) && (!den || t < 0.4)) {   // hai tay nâng
    ctx.save();
    ctx.strokeStyle = mau.roboDam; ctx.lineWidth = Math.max(1.5, o * 0.035 * co); ctx.lineCap = "round";
    ctx.beginPath();
    ctx.moveTo(cx - o * 0.3 * co, dau - o * 0.05 * co); ctx.lineTo(b.x + b.w * 0.12, b.y + b.h);
    ctx.moveTo(cx + o * 0.3 * co, dau - o * 0.05 * co); ctx.lineTo(b.x + b.w * 0.88, b.y + b.h);
    ctx.stroke();
    ctx.restore();
  }
  veHop(b, so);
}

// ---------- Nông trại ----------
/** Giai đoạn cây: -1 đất trống, 0 hạt, 1 mầm, 2 cây non, 3 chín (có quả). k = số lần còn phải tưới. */
function giaiDoan(k) {
  if (k == null || k < 0) return -1;
  if (k === 0) return 3;
  const f = 1 - k / Math.max(phat.soLanTuoi, k);
  return f <= 0 ? 0 : f <= 0.5 ? 1 : 2;
}
function veCay(x, y, o, gd, { co = 1, nghieng = 0, mo = 1, dy = 0, now = 0 } = {}) {
  if (gd < 0) return;
  ctx.save();
  ctx.globalAlpha = mo;
  ctx.translate(x + o * 0.5, y + o * 0.7 + dy);
  ctx.rotate(nghieng);
  ctx.scale(co, co);
  const s = o;
  if (gd === 0) {
    ctx.fillStyle = mau.datLuong; ctx.beginPath(); ctx.ellipse(0, 0, s * 0.17, s * 0.07, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = "#e8c48a";
    for (const dx of [-0.07, 0, 0.07]) { ctx.beginPath(); ctx.ellipse(s * dx, -s * 0.03, s * 0.025, s * 0.035, 0.3, 0, Math.PI * 2); ctx.fill(); }
  } else {
    const cao = gd === 1 ? 0.18 : gd === 2 ? 0.34 : 0.3;
    ctx.strokeStyle = ctx.fillStyle = mau.la; ctx.lineWidth = Math.max(1.2, s * 0.045); ctx.lineCap = "round";
    ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(s * 0.03, -s * cao * 0.5, 0, -s * cao); ctx.stroke();
    const la = (lx, ly, goc, kc) => { ctx.beginPath(); ctx.ellipse(s * lx, s * ly, s * kc, s * kc * 0.45, goc, 0, Math.PI * 2); ctx.fill(); };
    if (gd === 1) { la(-0.06, -cao, -0.5, 0.07); la(0.06, -cao, 0.5, 0.07); }
    else if (gd === 2) { la(-0.08, -0.14, -0.4, 0.09); la(0.08, -0.2, 0.4, 0.09); la(-0.07, -0.29, -0.6, 0.08); la(0.07, -0.33, 0.6, 0.08); }
    else {
      for (const [a, b, rr] of [[-0.12, -0.2, 0.13], [0.12, -0.22, 0.13], [0, -0.34, 0.14], [0, -0.14, 0.12]]) tron(s * a, s * b, s * rr);
      ctx.fillStyle = "rgb(255 255 255 / 15%)"; tron(-s * 0.05, -s * 0.38, s * 0.06);
      const nhun = 1 + 0.08 * Math.sin(now / 250);
      for (const [a, b] of [[-0.1, -0.2], [0.11, -0.27], [0.02, -0.1]]) {
        ctx.fillStyle = mau.qua; tron(s * a, s * b, s * 0.065 * nhun);
        ctx.fillStyle = "rgb(255 255 255 / 55%)"; tron(s * (a - 0.02), s * (b - 0.02), s * 0.02);
      }
    }
  }
  ctx.restore();
}
function veNongTrai(st, ev, p, now) {
  const o = kt.o;
  for (const [k, v] of st.dat) {
    const [r, c] = tachO(k), f = ganRobo(r, c), x = c * o + f * o * 0.26, y = r * o, nay = ev && trungO(ev.o, r, c) ? ev.loai : "";
    const gd = giaiDoan(v), co = 1 - 0.2 * f;
    if (nay === "gieo") {   // hạt rơi xuống luống
      if (p > 0.55) veCay(x, y, o, 0, { co: co * muot((p - 0.55) / 0.45) });
      else { ctx.fillStyle = "#e8c48a"; for (const dx of [-0.07, 0, 0.07]) tron(x + o * (0.5 + dx), y + o * (0.25 + 0.45 * p / 0.55), o * 0.03); }
    } else if (nay === "tuoi") {   // cây lớn lên sau khi tưới
      const gm = giaiDoan(ev.con);
      if (p < 0.6 || gm === gd) veCay(x, y, o, gd, { co, now });
      else veCay(x, y, o, gm, { co: co * (1 + 0.25 * Math.sin((p - 0.6) / 0.4 * Math.PI)), now });
    } else if (nay === "thu") veCay(x, y, o, gd, { co: co * (1 - 0.5 * p), dy: -o * 0.55 * muot(p), mo: 1 - p, now });
    else if (nay === "hai-non") veCay(x, y, o, gd, { co, nghieng: 0.7 * muot(p) });
    else veCay(x, y, o, gd, { co, nghieng: st.heo === k ? 0.7 : 0, now });
    if (nay === "tuoi" || nay === "tuoi-hut") {   // giọt nước rơi
      ctx.save(); ctx.fillStyle = mau.nuoc;
      for (const [dx, tre] of [[-0.14, 0], [0.02, 0.15], [0.16, 0.3]]) {
        const t = Math.min(1, Math.max(0, (p - tre) / 0.6));
        if (t <= 0 || t >= 1) continue;
        ctx.globalAlpha = 1 - t * 0.6; veGiot(x + o * (0.5 + dx), y + o * (0.02 + 0.6 * t), o * 0.06);
      }
      ctx.restore();
    }
    const conTuoi = nay === "tuoi" && p > 0.6 ? ev.con : v;
    if (conTuoi > 0 && nay !== "thu") {   // còn phải tưới mấy lần: giọt nhỏ ở góc
      ctx.save(); ctx.fillStyle = mau.nuoc;
      for (let i = 0; i < Math.min(conTuoi, 3); i++) veGiot(x + o * (0.2 + i * 0.12), y + o * 0.84, o * 0.05);
      if (conTuoi > 3) {
        ctx.font = `700 ${Math.round(o * 0.16)}px "Be Vietnam Pro", system-ui, sans-serif`; ctx.textBaseline = "middle";
        ctx.fillText(`×${conTuoi}`, x + o * 0.56, y + o * 0.86);
      }
      ctx.restore();
    }
  }
}

// ---------- Quái tuần tra ----------
function veQuai(cx, cy, o, d, now, { nay = 0, mo = 1 } = {}) {
  const s = o * 0.3, [dr, dc] = d ?? [0, 1], ph = now / 150 + cx * 0.05 + cy * 0.03;
  ctx.save();
  ctx.globalAlpha = mo * 0.18;
  ctx.fillStyle = "#000";
  ctx.beginPath(); ctx.ellipse(cx, cy + s * 1.0, s * 0.85, s * 0.2, 0, 0, Math.PI * 2); ctx.fill();
  ctx.globalAlpha = mo;
  ctx.translate(cx, cy - nay - Math.abs(Math.sin(ph)) * o * 0.03);
  const bop = 0.04 * Math.sin(ph * 2);
  ctx.scale(1 + bop, 1 - bop);
  ctx.beginPath();   // thân hình giọt, chân váy lượn sóng
  ctx.moveTo(-s, s * 0.75);
  ctx.lineTo(-s, -s * 0.05);
  ctx.arc(0, -s * 0.05, s, Math.PI, 0);
  ctx.lineTo(s, s * 0.75);
  const song = Math.sin(ph * 2) * s * 0.08;
  for (let k = 0; k < 3; k++) {
    const x0 = s - k * (2 * s / 3), x1 = x0 - 2 * s / 3;
    ctx.quadraticCurveTo((x0 + x1) / 2, s * 1.08 + (k % 2 ? -song : song), x1, s * 0.75);
  }
  ctx.closePath();
  ctx.fillStyle = mau.quai; ctx.fill();
  ctx.lineWidth = Math.max(1, s * 0.08); ctx.strokeStyle = mau.quaiDam; ctx.stroke();
  ctx.fillStyle = mau.quaiDam;   // sừng
  for (const h of [-1, 1]) { ctx.beginPath(); ctx.moveTo(h * s * 0.58, -s * 0.8); ctx.lineTo(h * s * 0.8, -s * 1.3); ctx.lineTo(h * s * 0.26, -s * 0.98); ctx.closePath(); ctx.fill(); }
  ctx.fillStyle = "rgb(255 255 255 / 30%)"; tron(-s * 0.5, -s * 0.55, s * 0.14);
  for (const ex of [-0.38, 0.38]) {   // mắt nhìn theo hướng đi
    ctx.fillStyle = "#fff"; tron(s * ex, -s * 0.18, s * 0.27);
    ctx.fillStyle = "#1e1b4b"; tron(s * (ex + dc * 0.11), s * (-0.18 + dr * 0.11), s * 0.13);
  }
  ctx.strokeStyle = "#1e1b4b"; ctx.lineWidth = Math.max(1, s * 0.08); ctx.lineCap = "round";
  ctx.beginPath(); ctx.arc(dc * s * 0.1, s * 0.22, s * 0.2, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke();
  ctx.fillStyle = "#fff";   // răng nanh
  ctx.beginPath(); ctx.moveTo(dc * s * 0.1 + s * 0.04, s * 0.4); ctx.lineTo(dc * s * 0.1 + s * 0.13, s * 0.39); ctx.lineTo(dc * s * 0.1 + s * 0.09, s * 0.52); ctx.closePath(); ctx.fill();
  ctx.restore();
}
function veQuaiLuc(st, ev, p, now) {
  if (!st.quai.length) return;
  const o = kt.o, duong = ev ? phat.trangThai[phat.i + 1]?.duongQuai : null, t = muot(p);
  st.quai.forEach((q, i) => {
    let [r, c] = q.o, d = q.d;
    const ds = duong?.[i];
    if (ds && ds.length > 1) {
      const u = t * (ds.length - 1), j = Math.min(ds.length - 2, Math.floor(u)), f = u - j, a = ds[j], b = ds[j + 1];
      r = a[0] + (b[0] - a[0]) * f; c = a[1] + (b[1] - a[1]) * f;
      const huong = [Math.sign(b[0] - a[0]), Math.sign(b[1] - a[1])];
      if (huong[0] || huong[1]) d = huong;
    }
    const nay = ev?.loai === "bi-bat" ? Math.abs(Math.sin(p * Math.PI * 3)) * o * 0.18 : 0;
    veQuai((c + 0.5) * o, (r + 0.5) * o, o, d, now, { nay });
  });
}

/** Bảng điểm nhỏ ở góc: số ô tranh đúng, số chồng hộp đúng, số cây đã thu. */
function veBangDiem(st) {
  const muc = [];
  if (phat.tranh.size) {
    const dung = [...phat.tranh].filter(([k, m]) => st.mau.get(k) === m).length;
    const thua = [...st.mau.keys()].filter(k => !phat.tranh.has(k)).length;
    muc.push(`🎨 ${dung}/${phat.tranh.size}${thua ? ` ✗${thua}` : ""}`);
  }
  if (phat.dichHop.size) muc.push(`📦 ${[...phat.dichHop].filter(([k, v]) => cungChong(st.hop.get(k) ?? [], v)).length}/${phat.dichHop.size}`);
  if (phat.canThu) muc.push(`🌾 ${st.daThu}/${phat.canThu}`);
  if (!muc.length) return;
  const chu = muc.join("  "), co = Math.max(11, Math.min(14, Math.round(kt.o * 0.26)));
  ctx.save();
  ctx.font = `600 ${co}px "Be Vietnam Pro", system-ui, sans-serif`;
  const w = ctx.measureText(chu).width + co;
  ctx.fillStyle = "rgb(15 23 42 / 62%)";
  ctx.beginPath(); ctx.roundRect(4, 4, w, co * 1.6, co * 0.8); ctx.fill();
  ctx.fillStyle = "#fff"; ctx.textBaseline = "middle";
  ctx.fillText(chu, 4 + co / 2, 4 + co * 0.82);
  ctx.restore();
}

const LOAI_THUA_O = new Set(["dam-tuong", "sai-ma", "sai-hop", "hai-non", "bi-bat"]);
function ve(now) {
  const st = phat.trangThai[phat.i] ?? phat.trangThai.at(-1);   // trạng thái trước sự kiện đang phát
  if (!man || !st) return;
  const bd = man.banDo[banDoXem], { o, cot, hang } = kt;
  ctx.clearRect(0, 0, cot * o, hang * o);
  const ev = phat.daBatDau ? phat.ds[phat.i] : null;
  const p = ev ? Math.min(1, phat.daChay / thoiGian(ev)) : 1;
  ctx.drawImage(veNen(bd), 0, 0, cot * o, hang * o);
  veHoatCanh(now);
  if (phat.tranh.size || st.mau.size) veTranh(st, ev, p);
  for (const k of st.bay) { const [r, c] = tachO(k); veBay(c * o, r * o, o); }
  for (const k of st.cua) {
    const [r, c] = tachO(k);
    veCua(c * o, r * o, o, ev?.loai === "mo-cua" && trungO(ev.o, r, c) ? p : 0);
  }
  if (st.co) veCo(st.co[1] * o, st.co[0] * o, o, now);
  for (const k of st.da) {
    const [r, c] = tachO(k);
    veDa(c * o, r * o, o, now, ev?.loai === "nhat" && trungO(ev.o, r, c) ? p : 0);
  }
  // Robo đứng trên ô có chồng hộp / đất trồng thì Robo lùi sang trái, đồ vật dịch sang phải: thấy được cả hai.
  const tt = tuTheRobo(st, ev, p, now);
  ganRobo = tt ? (r, c) => Math.max(0, 1 - Math.max(Math.abs(tt.r - r), Math.abs(tt.c - c))) : () => 0;
  let nhuong = 0;
  if (tt) for (const ds of [st.dat.keys(), st.hop.keys(), phat.dichHop.keys()]) for (const k of ds) nhuong = Math.max(nhuong, ganRobo(...tachO(k)));
  if (st.dat.size) veNongTrai(st, ev, p, now);
  if (st.hop.size || phat.dichHop.size) veKhoHop(st, ev);
  const dangDam = LOAI_THUA_O.has(ev?.loai);
  const dam = dangDam ? ev.o : st.dam;
  if (dam) {
    ctx.fillStyle = mau.do;
    ctx.globalAlpha = dangDam ? 0.2 + 0.4 * Math.sin(p * Math.PI) : 0.35;
    ctx.fillRect(dam[1] * o, dam[0] * o, o, o);
    ctx.globalAlpha = 1;
  }
  if (tt) veRoboLuc(st, ev, p, tt, nhuong);
  veQuaiLuc(st, ev, p, now);
  veBangDiem(st);
}

/** Vị trí, hướng, dáng của Robo lúc này (đang phát sự kiện ev được p phần). null = đã rơi xuống bẫy. */
function tuTheRobo(st, ev, p, now) {
  const { o } = kt;
  if (!st.robo || (st.roi && !ev)) return null;
  let [r, c] = st.robo, huong = st.huong, co = 1, xoay = 0, mo = 1, nay = 0, doDo = !!st.dam;
  switch (ev?.loai) {
    case "di": case "nhay": {
      const t = muot(p);
      r = ev.tu[0] + (ev.den[0] - ev.tu[0]) * t;
      c = ev.tu[1] + (ev.den[1] - ev.tu[1]) * t;
      huong = ev.huong;
      nay = Math.sin(p * Math.PI) * o * (ev.loai === "nhay" ? 0.75 : 0.08);
      break;
    }
    case "dam-tuong": {
      const [dr, dc] = HUONG[ev.huong] ?? [0, 0], tien = p < 0.35 ? p / 0.35 : Math.max(0, 1 - (p - 0.35) / 0.3);
      r += dr * 0.28 * tien;
      c += dc * 0.28 * tien + (p > 0.35 ? Math.sin(p * 60) * 0.04 * (1 - p) : 0);
      huong = ev.huong;
      doDo = p > 0.3;
      break;
    }
    case "sai-ma": case "sai-hop": case "hai-non": c += Math.sin(p * 50) * 0.05 * (1 - p); doDo = p > 0.3; break;
    case "bi-bat": c += Math.sin(p * 70) * 0.06 * (1 - p); xoay = Math.sin(p * 40) * 0.18 * (1 - p); doDo = p > 0.2; break;
    case "roi-bay": co = 1 - 0.85 * p; xoay = p * Math.PI * 1.5; mo = 1 - 0.7 * p; break;
    case "nhat": case "to": case "gieo": case "thu": case "nhac-hop": case "dat-hop": co = 1 - 0.12 * Math.sin(p * Math.PI); break;
    case "tuoi": case "tuoi-hut": co = 1 - 0.06 * Math.sin(p * Math.PI * 2); break;
    case "doi": nay = Math.abs(Math.sin(p * Math.PI)) * o * 0.04; break;
    case "thang": nay = Math.abs(Math.sin(p * Math.PI * 3)) * o * 0.22; break;
    default: nay = st.thang ? Math.abs(Math.sin(now / 260)) * o * 0.06 : Math.max(0, Math.sin(now / 420)) * o * 0.03;
  }
  return { r, c, huong, co, xoay, mo, nay, doDo };
}
const BONG_NOI = { "nhat-hut": "?", "sai-ma": "✗", "mo-cua": "✓", "tuoi-hut": "?", "sai-hop": "✗", "hai-non": "✗",
  "bi-bat": "!", doi: "⏳", thu: "+1" };
function veRoboLuc(st, ev, p, tt, nhuong) {
  const { o } = kt, co = tt.co * (1 - 0.15 * nhuong);
  const cx = (tt.c + 0.5) * o - nhuong * o * 0.21, cy = (tt.r + 0.5) * o;
  veRobo(cx, cy, o, { ...tt, co });
  if (st.cam || ev?.loai === "nhac-hop" || ev?.loai === "dat-hop") veHopCam(st, ev, p, cx, cy - tt.nay, co);
  const bong = BONG_NOI[ev?.loai];
  if (bong) veBongNoi(cx, cy - o * (st.cam ? 0.98 : 0.62), o, bong, p);
  if (ev?.loai === "thang") veNoSao(cx, cy, o, p);
}

// ---------- Phát lại các sự kiện ----------
const THOI_GIAN = { di: 280, nhay: 480, nhat: 320, "nhat-hut": 380, "dam-tuong": 600, "roi-bay": 760, thang: 1200, in: 80,
  "mo-cua": 480, "sai-ma": 700, to: 380, "nhac-hop": 420, "dat-hop": 420, "sai-hop": 700, doi: 300, gieo: 380, tuoi: 480,
  "tuoi-hut": 420, thu: 480, "hai-non": 700, "bi-bat": 800 };
const HE_SO_TOC_DO = [2.4, 1.6, 1, 0.55, 0.22];   // tốc độ 1 (chậm) … 5 (nhanh)
const thoiGian = ev => (THOI_GIAN[ev.loai] ?? 200) * HE_SO_TOC_DO[Number($("toc-do").value) - 1];
const phat = { ketQua: null, ds: [], trangThai: [], i: 0, daChay: 0, daBatDau: false, dangChay: false, lanTruoc: 0,
  tranh: new Map(), dichHop: new Map(), haNoi: false, hopLon: 1, soLanTuoi: 2, canThu: 0 };

/** Phần cố định của bản đồ cho các kiểu chơi mới (tranh mẫu, chồng hộp đích...), khoá ô viết chuẩn "hàng,cột". */
function thongTinBanDo(bd) {
  const tranh = new Map(Object.entries(bd.tranh ?? {}).map(([k, v]) => [chuanO(k), chuanMau(v)]));
  const dichHop = new Map(Object.entries(bd.dichHop ?? {}).map(([k, v]) => [chuanO(k), [...v]]));
  const so = [...Object.values(bd.hop ?? {}), ...dichHop.values()].flat().filter(Number.isFinite);
  return { tranh, dichHop, haNoi: !!bd.haNoi, hopLon: Math.max(1, ...so), soLanTuoi: Number.isFinite(Number(bd.soLanTuoi)) ? Number(bd.soLanTuoi) : 2, canThu: Number(bd.canThu ?? 0) || 0 };
}
function trangThaiDau(bd) {
  const st = { robo: null, huong: "phai", da: new Set(), bay: new Set(), cua: new Set(), co: null, dam: null, roi: false, thang: false,
    mau: new Map(), hop: new Map(), cam: 0, quai: [], dat: new Map(), daThu: 0, heo: null, duongQuai: null };
  bd.o.forEach((h, r) => [...h].forEach((x, c) => {
    if (x === "R") st.robo = [r, c];
    else if (x === "*") st.da.add(`${r},${c}`);
    else if (x === "^") st.bay.add(`${r},${c}`);
    else if (x === "D") st.cua.add(`${r},${c}`);
    else if (x === "C") st.co = [r, c];
    else if (x === "G") st.dat.set(`${r},${c}`, -1);
  }));
  for (const [k, v] of Object.entries(bd.dat ?? {})) st.dat.set(chuanO(k), v);
  for (const [k, v] of Object.entries(bd.hop ?? {})) st.hop.set(chuanO(k), [...v]);
  st.quai = (bd.quai ?? []).map(q => ({ o: [...q.o], d: HUONG[boDau(q.huong ?? "phai").trim().toLowerCase()] ?? [0, 1] }));
  return st;
}
function sau(st, ev, bd) {
  const m = { ...st, da: new Set(st.da), cua: new Set(st.cua), duongQuai: null };
  const k = ev.o?.join(",");
  if (ev.loai === "di" || ev.loai === "nhay") { m.robo = ev.den; m.huong = ev.huong; }
  else if (ev.loai === "nhat") m.da.delete(k);
  else if (ev.loai === "mo-cua") m.cua.delete(k);
  else if (ev.loai === "to") m.mau = new Map(st.mau).set(k, ev.mau);
  else if (ev.loai === "nhac-hop") { m.hop = new Map(st.hop).set(k, (st.hop.get(k) ?? []).slice(0, -1)); m.cam = ev.so; }
  else if (ev.loai === "dat-hop") { m.hop = new Map(st.hop).set(k, [...(st.hop.get(k) ?? []), ev.so]); m.cam = 0; }
  else if (ev.loai === "gieo" || ev.loai === "tuoi") m.dat = new Map(st.dat).set(k, ev.con);
  else if (ev.loai === "thu") { m.dat = new Map(st.dat).set(k, -1); m.daThu = ev.da; }
  else if (LOAI_THUA_O.has(ev.loai)) { if (ev.huong) m.huong = ev.huong; m.dam = ev.o; if (ev.loai === "hai-non") m.heo = k; }
  else if (ev.loai === "roi-bay") m.roi = true;
  else if (ev.loai === "thang") m.thang = true;
  if (Array.isArray(ev.quai) && st.quai.length) {
    // Quái đi cùng nhịp với Robo: tự đi lại từng bước theo luật (gặp tường/cửa thì quay đầu) để biết đường giữa chừng
    // (nhảy = 2 bước), khớp với vị trí luật chơi gửi về; không khớp thì đi thẳng tới chỗ đó.
    const laTuong = (r, c) => r < 0 || c < 0 || r >= bd.o.length || c >= bd.o[0].length || bd.o[r][c] === "#" || m.cua.has(`${r},${c}`);
    const soBuoc = ev.loai === "nhay" ? 2 : 1;
    m.duongQuai = [];
    m.quai = st.quai.map((q, i) => {
      const dich = ev.quai[i] ?? q.o, duong = [q.o];
      let o = q.o, d = q.d;
      for (let b = 0; b < soBuoc; b++) {
        let moi = [o[0] + d[0], o[1] + d[1]];
        if (laTuong(...moi)) { d = [-d[0], -d[1]]; moi = [o[0] + d[0], o[1] + d[1]]; if (laTuong(...moi)) moi = o; }
        o = moi; duong.push(o);
      }
      if (o[0] !== dich[0] || o[1] !== dich[1]) {
        duong.splice(0, duong.length, q.o, dich);
        const dr = Math.sign(dich[0] - q.o[0]), dc = Math.sign(dich[1] - q.o[1]);
        if (dr || dc) d = [dr, dc];
      }
      m.duongQuai.push(duong);
      return { o: [dich[0], dich[1]], d };
    });
  }
  return m;
}
/** Giá trị bảng hiện trên ô: số, chuỗi, danh sách viết gọn như Python. */
function chuBang(v) {
  if (Array.isArray(v)) return `[${v.map(chuBang).join(", ")}]`;
  return typeof v === "string" ? `"${v}"` : String(v);
}

/** Nạp kết quả chạy của bản đồ đang xem (null = chỉ vẽ bản đồ) và phát từ đầu. */
function napPhat(ketQua) {
  phat.ketQua = ketQua;
  phat.ds = ketQua?.suKien ?? [];
  const bd = man.banDo[banDoXem];
  Object.assign(phat, thongTinBanDo(bd));
  phat.trangThai = [trangThaiDau(bd)];
  for (const ev of phat.ds) phat.trangThai.push(sau(phat.trangThai.at(-1), ev, bd));
  Object.assign(phat, { i: 0, daChay: 0, daBatDau: false, dangChay: !!ketQua });
  // Giá trị các bảng của bản đồ đang xem, theo thứ tự đọc (trái sang phải, trên xuống dưới).
  const bang = Object.entries(man.banDo[banDoXem].bang ?? {}).map(([k, v]) => [...k.split(",").map(Number), v])
    .sort((a, b) => a[0] - b[0] || a[1] - b[1]);
  // Chồng hộp cần xếp (đọc từ dưới lên), cũng theo thứ tự đọc: trên bản đồ chỉ có hình mờ, chồng cao thì thu gọn.
  const dich = [...phat.dichHop].map(([k, v]) => [...tachO(k), v]).sort((a, b) => a[0] - b[0] || a[1] - b[1]);
  const dong = [
    bang.length ? `📋 Bảng: ${bang.map(([, , v], i) => `${bang.length > 1 ? `<span class="trong">${i + 1}.</span> ` : ""}<code>${escapeHtml(chuBang(v))}</code>`).join(" · ")}` : "",
    dich.length ? `📦 Chồng cần xếp <span class="trong">(dưới → trên)</span>: ${dich.map(([, , v], i) => `${dich.length > 1 ? `<span class="trong">${i + 1}.</span> ` : ""}<code>${v.length ? escapeHtml(v.join(", ")) : "trống"}</code>`).join(" · ")}` : "",
  ].filter(Boolean);
  $("bang-so").hidden = !dong.length;
  $("bang-so").innerHTML = dong.join("<br>");
  $("man-hinh").replaceChildren();
  toDong(null);
  capNhatDieuKhien();
}
function tienLen(dt) {
  phat.daChay += dt;
  while (phat.i < phat.ds.length) {
    const ev = phat.ds[phat.i];
    if (!phat.daBatDau) { batDauSuKien(ev); phat.daBatDau = true; }
    const T = thoiGian(ev);
    if (phat.daChay < T) return;
    phat.daChay -= T;
    phat.i++;
    phat.daBatDau = false;
  }
  phat.dangChay = false;
  phat.daChay = 0;
  xongPhat();
}
function batDauSuKien(ev) {
  if (ev.dong) toDong(ev.dong);
  $("dem-buoc").textContent = `Bước ${ev.buoc}/${phat.ketQua.soBuoc}`;
  if (ev.loai === "in") inRa(ev.chu);
}
function xongPhat() {
  capNhatDieuKhien();
  const kq = phat.ketQua;
  if (!kq) return;
  $("dem-buoc").textContent = `Bước ${kq.soBuoc}/${kq.soBuoc}`;
  toDong(kq.loai === "thang" ? null : kq.dong, true);
  hienKetLuan();
}
function inRa(chu) {
  const mh = $("man-hinh");
  if (!mh.firstChild) mh.append(Object.assign(document.createElement("span"), { className: "nhan", textContent: "Màn hình (print)" }));
  mh.append(`${chu}\n`);
  mh.scrollTop = mh.scrollHeight;
}
function buocMot() {
  phat.dangChay = false;
  if (phat.i < phat.ds.length) {
    do {   // dòng print đi liền sau thì hiện luôn
      if (!phat.daBatDau) batDauSuKien(phat.ds[phat.i]);
      phat.i++;
      phat.daBatDau = false;
      phat.daChay = 0;
    } while (phat.i < phat.ds.length && phat.ds[phat.i].loai === "in");
    if (phat.i >= phat.ds.length) return xongPhat();
  }
  capNhatDieuKhien();
}
function batTat() {
  if (!phat.ketQua) return;
  if (phat.dangChay) phat.dangChay = false;
  else if (phat.i >= phat.ds.length) napPhat(phat.ketQua);   // xem lại từ đầu
  else phat.dangChay = true;
  capNhatDieuKhien();
}
function khung(now) {
  const dt = phat.lanTruoc ? Math.min(80, now - phat.lanTruoc) : 0;
  phat.lanTruoc = now;
  if (phat.dangChay) tienLen(dt);
  ve(now);
  requestAnimationFrame(khung);
}

const DUONG_ICON = {
  tua: '<path d="M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8"/><path d="M3 3v5h5"/>',
  chay: '<path d="m6 3 14 9-14 9z"/>',
  dung: '<rect x="6" y="4" width="4" height="16" rx="1"/><rect x="14" y="4" width="4" height="16" rx="1"/>',
  buoc: '<path d="m5 4 10 8-10 8z"/><path d="M19 5v14"/>',
};
const svg = ten => `<svg class="icon" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${DUONG_ICON[ten]}</svg>`;
function capNhatDieuKhien() {
  const coKq = !!phat.ketQua, het = phat.i >= phat.ds.length;
  $("nut-tua").disabled = $("nut-phat").disabled = !coKq;
  $("nut-buoc").disabled = !coKq || het;
  $("nut-phat").innerHTML = svg(phat.dangChay ? "dung" : "chay");
  $("nut-phat").title = phat.dangChay ? "Dừng" : het ? "Xem lại" : "Chạy tiếp";
  if (!coKq) $("dem-buoc").textContent = "";
}

// ---------- Tô dòng code đang chạy ----------
let trangTri = null;
function toDong(dong, loi = false) {
  const ed = trinhSoan?.ed;
  if (!ed) return;
  trangTri ??= ed.createDecorationsCollection();
  trangTri.set(dong ? [{ range: new trinhSoan.monaco.Range(dong, 1, dong, 1), options: { isWholeLine: true, className: loi ? "pl-dong-loi" : "pl-dong-chay" } }] : []);
  if (dong) ed.revealLineInCenterIfOutsideViewport(dong);
}

function dangKyGoiYRobo(monaco) {
  for (const ngon of ["python", "cpp", "c", "java", "javascript", "csharp", "go"]) monaco.languages.registerCompletionItemProvider(ngon, {
    triggerCharacters: ["."],
    provideCompletionItems(model, pos) {
      const m = /\brobo\.(\w*)$/.exec(model.getLineContent(pos.lineNumber).slice(0, pos.column - 1));
      if (!m || !man) return { suggestions: [] };
      const duoc = new Set(man.lenh ?? LENH.map(l => l.ten));
      const range = new monaco.Range(pos.lineNumber, pos.column - m[1].length, pos.lineNumber, pos.column);
      return {
        suggestions: LENH.filter(l => duoc.has(l.ten)).map((l, i) => ({
          label: l.ten, kind: monaco.languages.CompletionItemKind.Method, detail: l.mau, documentation: l.moTa,
          insertText: l.chen, insertTextRules: monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet,
          range, sortText: String(i).padStart(2, "0"),
        })),
      };
    },
  });
}
/** Ví dụ gọi lệnh bằng ngôn ngữ đang chọn (tab "Lệnh của Robo"). */
const mauLenh = l => (!laPython() && huongDan()?.lenh?.[l.ten]) || l.mau;
/** Mô tả lệnh: câu ví dụ Python (True, x = robo.doc_bang()) chỉ hiện khi đang viết Python. */
const moTaLenh = l => laPython() ? l.moTa
  : l.moTa.replace(" (True)", "").replace(/ Lưu vào biến để dùng: .*$/, " Cách đọc từng kiểu giá trị: xem phần dưới.").replace(/, ví dụ robo\.di_len\(2\)\./, ".");

// ---------- Kết luận, nhiệm vụ, lệnh, gợi ý ----------
function moTa(kq) {
  const viTri = [kq.dong ? `Dòng ${kq.dong}` : "", kq.loai !== "thang" && kq.loai !== "chua-xong" && kq.soBuoc ? `bước ${kq.soBuoc}` : ""]
    .filter(Boolean).join(", ");
  return `${BIEU_TUONG[kq.loai] ?? ""} ${viTri ? `<b>${viTri}:</b> ` : ""}${escapeHtml(kq.thongBao ?? "")}`;
}
const canhBaoHtml = kq => (kq.canhBao ?? []).map(c => `<div class="pl-canh-bao">⚠️ ${escapeHtml(c.thongBao)}</div>`).join("");

function hienLoiBienDich(bd, laNop) {
  napPhat(null);
  doKichThuoc();
  toDong(bd.dong ?? null, true);
  $("ket-qua").innerHTML = `<div class="pl-tieu-ket truot">✏️ Code ${escapeHtml(nnHienTai().ten)} chưa biên dịch được</div>
    <p>${bd.dong ? `<b>Dòng ${bd.dong}:</b> ` : ""}Trình biên dịch báo lỗi bên dưới. Em sửa rồi ${laNop ? "Nộp" : "Chạy"} lại nhé${laNop ? " (lần này chưa tính lần nộp)" : ""}.</p>
    <pre class="pl-loi-bien-dich">${escapeHtml(bd.thongBao ?? "")}</pre>`;
}

function hienKetLuan() {
  const kq = phat.ketQua, n = man.banDo.length;
  if (!kq) return;
  if (!ketQuaNop) {   // Chạy: chỉ bản đồ mẫu
    const dat = kq.loai === "thang";
    $("ket-qua").innerHTML = `<div class="pl-tieu-ket ${dat ? "dat" : "truot"}">${dat ? "🎉 Qua bản đồ mẫu!" : "Chưa qua bản đồ mẫu"}</div>
      <p>${moTa(kq)} <small class="trong">(${kq.soBuoc} bước, ${kq.soDong} câu lệnh)</small></p>
      ${dat ? `<p>Bấm <b>☁ Nộp</b> để ${n > 1 ? `thử cả ${n} bản đồ (${n - 1} bản đồ ẩn) và ` : ""}nhận sao.</p>`
        : phat.ds.some(e => e.loai !== "in") ? `<p class="trong">Bấm ↺ để xem lại, hoặc ⏭ để đi từng bước: dòng code đang chạy được tô màu.</p>` : ""}
      ${canhBaoHtml(kq)}`;
    return;
  }
  const r = ketQuaNop, sao = [r.qua, r.gon, r.nhanh];
  veSaoMan(); veChonMan();   // sao máy chủ đã ghi: Robo chạy xong mới hiện
  const truot = r.banDo.map((b, i) => b.loai === "thang" ? 0 : i + 1).filter(Boolean);
  const i = dsMan.findIndex(m => m.id === man.id), tiep = dsMan[i + 1], cuaToi = dsMan[i];
  const tenMan = id => escapeHtml(dsMan.find(m => m.id === id)?.ten ?? id);
  const nutTiep = !r.qua ? ""
    : tiep && tiep.chuong === cuaToi?.chuong && tiep.trangThai !== "khoa" ? `<button class="nut" id="nut-man-tiep">Màn tiếp: ${escapeHtml(tiep.ten)} →</button>`
    : `<button class="nut" id="nut-ve-chuong">Về danh sách bài →</button>`;
  $("ket-qua").innerHTML = `<div class="pl-tieu-ket ${r.qua ? "dat" : "truot"}">${chuSao(sao)} ${r.qua ? "Qua màn!" : `Chưa qua bản đồ ${truot.join(", ")}`}</div>
    <ul class="pl-tieu-chi">
      <li class="${r.qua ? "dat" : ""}">Qua màn: thắng cả ${n} bản đồ</li>
      <li class="${r.gon ? "dat" : ""}">Gọn: code ≤ ${nguongGon()} câu lệnh <small>(em viết ${r.soDong} câu lệnh${r.qua ? "" : ", tính khi qua màn"})</small></li>
      <li class="${r.nhanh ? "dat" : ""}">Nhanh: không quá số bước tối đa <small>(${r.banDo.map((b, i) => `${b.soBuoc}/${man.banDo[i].buocToiDa}`).join(" · ")} bước)</small></li>
    </ul>
    <p><b>${banDoXem === 0 ? "Bản đồ mẫu" : `Bản đồ ${banDoXem + 1}`}:</b> ${moTa(kq)}</p>
    ${canhBaoHtml(kq)}
    ${r.quaGio ? `<div class="pl-canh-bao">⏳ Code chạy quá lâu trên máy chủ nên đã dừng: có thể vòng lặp không bao giờ dừng.</div>` : ""}
    ${ghiNhan?.vuaMo?.length ? `<p>🔓 Vừa mở: <b>${ghiNhan.vuaMo.map(tenMan).join(", ")}</b></p>` : ""}
    <div class="pl-hang-nut">${nutTiep}<span class="trong">Kỷ lục của em: ${chuSao(saoCua(man.id))}</span></div>`;
  $("nut-man-tiep")?.addEventListener("click", () => moMan(tiep.id));
  $("nut-ve-chuong")?.addEventListener("click", () => veChuong(cuaToi?.chuong));
}

function veChipBanDo() {
  const n = man.banDo.length, el = $("cac-ban-do");
  if (!ketQuaNop) { el.innerHTML = n > 1 ? `<span class="trong" style="font-size:13px">Bản đồ mẫu · khi Nộp thêm ${n - 1} bản đồ ẩn</span>` : ""; return; }
  el.innerHTML = ketQuaNop.banDo.map((b, i) => `<button class="chip ${i === banDoXem ? "chon" : ""}" data-ban-do="${i}">
    <span class="cham ${b.loai === "thang" ? "dat" : "truot"}"></span>${i === 0 ? "Mẫu" : `Bản đồ ${i + 1}`}</button>`).join("");
}

/** Màn thứ i cho trang bị, sách, lệnh nào mới so với màn trước. */
function moiOMan(i) {
  const nay = dsMan[i], truoc = dsMan[i - 1];
  const lenhCu = new Set(truoc?.lenh ?? []), cuPhapCu = new Set(truoc?.cuPhap ?? []);
  const lenhMoi = (nay.lenh ?? LENH.map(l => l.ten)).filter(t => !lenhCu.has(t) && THEO_TEN[t]);
  // Trang bị đã có từ màn trước (vd. Kính dò đường) mà thêm lệnh mới (co_quai) thì báo là lệnh mới, không báo trang bị lại.
  const trangBiCu = new Set([...lenhCu].map(t => THEO_TEN[t]?.trangBi).filter(Boolean));
  const coTrangBiMoi = t => THEO_TEN[t].trangBi && !trangBiCu.has(THEO_TEN[t].trangBi);
  return {
    trangBi: [...new Set(lenhMoi.filter(coTrangBiMoi).map(t => THEO_TEN[t].trangBi))],
    lenh: i === 0 ? [] : lenhMoi.filter(t => !coTrangBiMoi(t)),
    sach: (nay.cuPhap ?? Object.keys(SACH)).filter(t => !cuPhapCu.has(t) && SACH[t]).map(t => SACH[t]),
  };
}
function veNhiemVu() {
  const i = dsMan.findIndex(m => m.id === man.id), moi = moiOMan(i), n = man.banDo.length;
  const qua = [...moi.trangBi.map(t => `${ICON_TRANG_BI[t] ?? "🎁"} <b>${escapeHtml(t)}</b>`),
    ...moi.sach.map(s => `📘 <b>${escapeHtml(s)}</b>`), ...moi.lenh.map(t => `<code>${escapeHtml(mauLenh(THEO_TEN[t]))}</code>`)];
  const muc = man.mucTieu ?? { denDich: true }, bd0 = man.banDo[0] ?? {};
  const coQuai = man.banDo.some(b => b.quai?.length) || (man.lenh ?? []).includes("co_quai");   // bản đồ ẩn chỉ có quái sau khi Nộp
  const mucTieu = [
    muc.veTranh ? "🎨 Vẽ đúng bức tranh: ô viền nét đứt cần tô đúng màu của nó, không tô thừa ô khác" : "",
    muc.xepHop ? "📦 Xếp các chồng hộp: ô có thảm nét đứt cần chồng giống hình hộp mờ, rồi Robo để tay không" : "",
    muc.thuHoach ? `🌾 Thu hoạch ${bd0.canThu ?? ""} cây` + ((man.lenh ?? []).includes("gieo") || (man.lenh ?? []).includes("tuoi")
      ? ` (hạt mới gieo tưới ${bd0.soLanTuoi ?? 2} lần là chín, giọt nước nhỏ ở góc luống = số lần còn phải tưới)` : " (chỉ hái cây đã chín, hái non là hỏng)") : "",
    muc.denDich ? "🚩 Đưa Robo tới cờ" : "",
    muc.nhatHet ? "💎 Nhặt hết đá quý" : "",
    coQuai ? "👾 Có quái tuần tra: tránh bị bắt" : "",
    man.banDo.some(b => b.haNoi) ? "🗼 Luật tháp: không được đặt hộp số to lên hộp số nhỏ hơn" : "",
  ].filter(Boolean);
  const t = dsMan[i];
  $("nhiem-vu").innerHTML = `${t?.tenChuong ? `<p class="pl-thuoc"><a href="/" id="nut-ve-chuong-tren">← ${escapeHtml(tenChuongNgan(t.tenChuong))}</a>
      <span class="trong">· sau bài ${escapeHtml(t.tenBaiSau ?? t.sau)}</span></p>` : ""}
    <h2>Màn ${i + 1} · ${escapeHtml(man.ten)} <span class="huy-hieu">${escapeHtml(man.khaiNiem ?? "")}</span></h2>
    ${markdown(moTaMan())}
    ${qua.length ? `<div class="pl-qua-tang">🎁 <b>Mới ở màn này:</b> ${qua.join(", ")}</div>` : ""}
    <h3>Mục tiêu</h3><ul>${mucTieu.map(m => `<li>${m}</li>`).join("")}</ul>
    <h3>Ba sao</h3><ul>
      <li><b>Qua màn</b>: Robo thắng ở ${n > 1 ? `cả ${n} bản đồ (${n - 1} bản đồ ẩn chỉ chạy khi Nộp)` : "bản đồ"}</li>
      <li><b>Gọn</b>: code không quá ${nguongGon()} câu lệnh ${laPython() ? "(lệnh trong for/if/while cũng tính)" : "(lệnh trong for/if/while cũng tính; dòng include, import, main không tính)"}</li>
      <li><b>Nhanh</b>: không đi thừa bước (bản đồ mẫu: tối đa ${man.banDo[0].buocToiDa} bước)</li></ul>`;
  $("nut-ve-chuong-tren")?.addEventListener("click", e => { e.preventDefault(); veChuong(t.chuong); });
}
const tenChuongNgan = ten => ten.replace(/^Toán và Python · /, "").replace(/^Phần (A|B) · Chương (\d+)\. /, "$1$2. ")
  .replace(/^(Newbie|Basic) · Chương (\d+)\. /, "$1 $2. ");
function veLenh() {
  const duoc = new Set(man.lenh ?? LENH.map(l => l.ten)), cuPhap = new Set(man.cuPhap ?? Object.keys(SACH));
  const hd = laPython() ? null : huongDan();
  const TEN_CU_PHAP = { if: "if, else, switch, && || ? :", for: "vòng lặp for (cả forEach, map…)", while: "vòng lặp while, do", def: "tự viết hàm (ngoài main)" };
  $("ds-lenh").innerHTML = `${hd?.ghiChu ? `<div class="pl-qua-tang">${markdown(hd.ghiChu)}</div>` : ""}<h4>Lệnh</h4>${LENH.filter(l => !l.kieu || duoc.has(l.ten)).map(l => duoc.has(l.ten)
      ? `<div class="muc"><code>${escapeHtml(mauLenh(l))}</code><p>${escapeHtml(moTaLenh(l))}</p></div>`
      : `<div class="muc khoa"><code>${escapeHtml(mauLenh(l))}</code> 🔒 <small>${l.trangBi ? `cần ${ICON_TRANG_BI[l.trangBi] ?? ""} ${escapeHtml(l.trangBi)}` : "chưa mở"}</small></div>`).join("")}
    ${duoc.has("to_mau") ? `<h4>Màu của Cọ vẽ</h4><div class="muc pl-bang-mau">${Object.entries(MAU_TO).map(([k, m]) =>
      `<span><i style="background:${m}"></i><code>"${k}"</code> ${TEN_MAU[k]}</span>`).join("")}</div>` : ""}
    ${hd?.docBang && duoc.has("doc_bang") ? `<h4>Đọc bảng, mở cửa bằng ${escapeHtml(nnHienTai().ten)}</h4><div class="muc">${markdown(hd.docBang)}</div>` : ""}
    <h4>Sách cú pháp</h4>${Object.entries(SACH).map(([k, ten]) =>
      `<div class="muc ${cuPhap.has(k) ? "" : "khoa"}">📘 <b>${escapeHtml(ten)}</b> ${cuPhap.has(k) ? "" : "🔒"}<p>${cuPhap.has(k) ? "Đã có" : "Chưa có"}: <code>${laPython() ? k : escapeHtml(TEN_CU_PHAP[k])}</code></p></div>`).join("")}
    <p class="trong">Lúc nào cũng dùng được: biến, phép tính, ${laPython() ? "<code>print()</code>" : "lệnh in ra màn hình"} để xem giá trị.</p>`;
}
function veGoiY() {
  const ds = goiYMan(), daXem = Math.min(ds.length, Number(doc("goi-y", man.id, 0)) || 0);
  $("goi-y").innerHTML = !ds.length ? `<p class="trong">Màn này không có gợi ý.</p>`
    : `${daXem ? `<ol>${ds.slice(0, daXem).map(g => `<li>${markdown(g)}</li>`).join("")}</ol>`
               : `<p class="trong">Bí thì mở gợi ý. Mỗi lần mở rõ hơn một chút, không có lời giải.</p>`}
       ${daXem < ds.length ? `<button class="nut phu nho" id="nut-mo-goi-y">Mở gợi ý ${daXem + 1}/${ds.length}</button>` : ""}`;
  $("nut-mo-goi-y")?.addEventListener("click", () => { ghi("goi-y", man.id, daXem + 1); veGoiY(); });
}
/** Ô chọn màn: nhóm theo chương, màn khoá thì không chọn được. */
function veChonMan() {
  const nhom = [];
  dsMan.forEach((m, i) => {
    const ten = m.tenChuong ? tenChuongNgan(m.tenChuong) : "Màn chưa xếp vào khoá (chỉ thầy cô thấy)";
    if (nhom.at(-1)?.[0] !== ten) nhom.push([ten, []]);
    nhom.at(-1)[1].push(`<option value="${escapeHtml(m.id)}"${m.trangThai === "khoa" ? " disabled" : ""}>${m.trangThai === "khoa" ? "🔒 " : ""}${i + 1}. ${escapeHtml(m.ten)}  ${m.sao.map(x => x ? "★" : "☆").join("")}</option>`);
  });
  $("chon-man").innerHTML = nhom.map(([ten, ds]) => `<optgroup label="${escapeHtml(ten)}">${ds.join("")}</optgroup>`).join("");
  if (man) $("chon-man").value = man.id;
}
/** Màn chơi được gần nhất trước/sau màn đang mở (bỏ qua màn khoá). */
function canhBen(buoc) {
  for (let i = dsMan.findIndex(m => m.id === man?.id) + buoc; i >= 0 && i < dsMan.length; i += buoc)
    if (dsMan[i].trangThai !== "khoa") return dsMan[i];
  return null;
}
function veSaoMan() { $("sao-man").innerHTML = saoCua(man.id).map(x => `<span class="${x ? "" : "tat"}">★</span>`).join(""); }
function capNhatNut() { $("nut-chay").disabled = $("nut-nop").disabled = dangBan || !man || !trinhSoan; }

// ---------- Mở màn, chạy, nộp ----------
let lanMoMan = 0;
async function moMan(id) {
  phat.dangChay = false;
  const lan = ++lanMoMan;
  if (man && trinhSoan) ghi("code", khoaCodeMan(man.id), trinhSoan.getValue());
  let m;
  try { m = await layJson(`/api/phieu-luu/man/${encodeURIComponent(id)}`); }
  catch (err) {
    if (lan !== lanMoMan) return;
    const t = dsMan.find(x => x.id === id);
    $("ket-qua").innerHTML = `<p>${err.status === 403 ? "🔒" : "⚠️"} ${escapeHtml(err.message)}</p>
      <div class="pl-hang-nut"><button class="nut phu" id="nut-ve-chuong-khoa">Về danh sách bài</button></div>`;
    $("nut-ve-chuong-khoa").onclick = () => veChuong(t?.chuong);
    if (man) $("chon-man").value = man.id;
    return;
  }
  if (lan !== lanMoMan) return;   // em đã chọn màn khác trong lúc chờ
  soNop++;                        // kết quả Nộp của màn cũ (nếu đang chờ) không vẽ lên màn này
  dangBan = false;
  man = m;
  ketQuaNop = null;
  ghiNhan = null;
  banDoXem = 0;
  history.replaceState(null, "", `?man=${encodeURIComponent(m.id)}`);
  const i = dsMan.findIndex(x => x.id === m.id);
  $("man-truoc").disabled = !canhBen(-1);
  $("man-sau").disabled = !canhBen(1);
  $("ten-man").textContent = `Màn ${i + 1} · ${m.ten}`;
  apDungCanh();
  veChonMan(); veSaoMan(); veNhiemVu(); veLenh(); veGoiY(); veChipBanDo();
  dangDoiMan = true;
  trinhSoan.setValue(doc("code", khoaCodeMan(m.id), null) ?? codeMauMan());
  dangDoiMan = false;
  napPhat(null);
  doKichThuoc();
  $("ket-qua").innerHTML = `<p class="trong">Viết code rồi bấm <b>▶ Chạy</b> để xem Robo đi trên bản đồ mẫu, <b>☁ Nộp</b> để chạy trên ${m.banDo.length > 1 ? `cả ${m.banDo.length} bản đồ` : "bản đồ"} và nhận sao.</p>`;
  capNhatNut();
}

let soNop = 0;   // lần Nộp mới nhất: kết quả của lần cũ hơn (hoặc của màn khác) thì bỏ
async function chay(viec) {
  if (dangBan || !man) return;
  dangBan = true;
  capNhatNut();
  const code = trinhSoan.getValue(), id = man.id, nn = ngonNgu;
  ghi("code", khoaCodeMan(id), code);
  phat.dangChay = false;
  if (viec === "cham") return nop(code, id);
  const lan = ++soNop;
  $("ket-qua").innerHTML = `<p class="trong">${laPython() ? "Đang chạy…" : `Máy chủ đang biên dịch và chạy code ${escapeHtml(nnHienTai().ten)}…`}</p>`;
  let kq;
  try {
    kq = laPython() ? await guiWorker("chay", code)
      : await layJson("/api/phieu-luu/chay", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ manId: id, code, ngonNgu: nn }) });
  } catch (err) { if (lan === soNop) $("ket-qua").innerHTML = `<p>⚠️ ${escapeHtml(err.message)}</p>`; }
  if (lan !== soNop) return;   // em đã đổi màn / ngôn ngữ, hoặc bấm Nộp trong lúc chờ
  dangBan = false;
  capNhatNut();
  if (kq === undefined || man.id !== id || ngonNgu !== nn) return;   // lỗi, hoặc em đã đổi màn trong lúc chờ
  if (kq?.loiBienDich) return hienLoiBienDich(kq.loiBienDich, false);
  $("ket-qua").innerHTML = `<p class="trong">Robo đang đi…</p>`;
  ketQuaNop = null;
  banDoXem = 0;
  veChipBanDo();
  napPhat(kq ?? quaGio(code));
  doKichThuoc();
}

/** Nộp: máy chủ chạy code trên mọi bản đồ (cả bản đồ ẩn) trong hộp cách ly, ghi sao, trả từng bước để trang phát lại. */
async function nop(code, id) {
  const lan = ++soNop;
  ketQuaNop = null;
  ghiNhan = null;
  veChipBanDo();
  $("ket-qua").innerHTML = `<p class="trong">Máy chủ đang ${laPython() ? "" : "biên dịch và "}chấm trên ${man.banDo.length} bản đồ…</p>`;
  let r;
  try {
    r = await layJson("/api/phieu-luu/nop", { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ manId: id, code, ngonNgu }) });
  } catch (err) {
    if (lan === soNop && man?.id === id) $("ket-qua").innerHTML = `<p>⚠️ ${escapeHtml(err.message)}</p>`;
  }
  const ds = r ? await layJson("/api/phieu-luu/man").catch(() => null) : null;
  if (lan !== soNop) return;
  dangBan = false;
  capNhatNut();
  if (ds) dsMan = ds;
  if (man) { veChonMan(); $("man-truoc").disabled = !canhBen(-1); $("man-sau").disabled = !canhBen(1); }
  if (!r || man?.id !== id) return;
  if (r.loiBienDich) return hienLoiBienDich(r.loiBienDich, true);
  // Bản đồ ẩn: máy chủ chấm xong mới gửi hình để vẽ.
  man.banDo = man.banDo.map((bd, i) => r.hinh?.[i] ? { ...bd, ...r.hinh[i], an: false } : bd);
  ketQuaNop = r.banDo?.length ? r
    : { ...r, banDo: man.banDo.map(() => quaGio(code)) };   // quá giờ cả lần chạy: mọi bản đồ cùng kết quả
  ghiNhan = { ok: true, qua: r.qua, vuaMo: r.vuaMo ?? [] };
  $("ket-qua").innerHTML = `<p class="trong">Robo đang đi…</p>`;
  banDoXem = Math.max(0, ketQuaNop.banDo.findIndex(b => b.loai !== "thang"));
  veChipBanDo();
  napPhat(ketQuaNop.banDo[banDoXem]);
  doKichThuoc();
}

async function batDau() {
  hienNguoiDung($("nguoi-dung"));
  toi = await layToi();
  if (!toi.dangNhap) return;   // hienNguoiDung đã chuyển sang trang đăng nhập
  // Game chưa mở cho học viên (ThuongHieu:PhieuLuuChoHocVien tắt): về trang chủ.
  if (toi.vaiTro === "hoc-sinh" && !window.THUONG_HIEU?.phieuLuuChoHocVien) { location.replace("/"); return; }
  docMau();
  addEventListener("doi-giao-dien", docMau);
  matchMedia("(prefers-color-scheme: dark)").addEventListener("change", docMau);
  try { dsNgonNgu = (await layJson("/api/phieu-luu/ngon-ngu")).filter(n => n.coSan || n.id === "python"); } catch { }
  if (!dsNgonNgu.some(n => n.id === "python")) dsNgonNgu.unshift({ id: "python", ten: "Python 3", coSan: true, trinhDuyet: true });
  const daChon = (() => { try { return localStorage.getItem("ngon-ngu-game") ?? localStorage.getItem("ngon-ngu"); } catch { return null; } })();
  ngonNgu = dsNgonNgu.some(n => n.id === daChon) ? daChon : "python";
  $("chon-ngon-ngu").innerHTML = dsNgonNgu.map(n => `<option value="${escapeHtml(n.id)}">${escapeHtml(n.ten)}</option>`).join("");
  $("chon-ngon-ngu").value = ngonNgu;
  datTrangThai(laPython() ? "Đang tải Python…" : `${nnHienTai().ten} · chạy trên máy chủ`);
  taoWorker();   // tải Python sẵn trong lúc em đọc nhiệm vụ
  $("nut-tua").innerHTML = svg("tua");
  $("nut-buoc").innerHTML = svg("buoc");
  capNhatDieuKhien();
  try { dsMan = await layJson("/api/phieu-luu/man"); }
  catch (err) { $("ket-qua").innerHTML = `<p>⚠️ ${escapeHtml(err.message)}</p>`; return; }
  const dauTien = dsMan.find(m => m.trangThai === "mo") ?? dsMan.findLast(m => m.trangThai === "xong");
  if (!dauTien) {
    $("ket-qua").innerHTML = `<p><b>🔒 Em chưa mở màn Robo phiêu lưu nào.</b></p>
      <p class="trong">${dsMan.length ? "Màn game nằm xen giữa các bài trong khoá học: làm đúng hết các bài phía trên một màn là màn đó mở." : "Khoá học của em chưa có màn game."}</p>
      <div class="pl-hang-nut"><button class="nut" id="nut-ve-ds">Về danh sách bài</button></div>`;
    $("nut-ve-ds").onclick = () => veChuong(dsMan[0]?.chuong);
    return;
  }

  trinhSoan = await taoTrinhSoan($("vung-code"), { value: "", ngonNgu });
  if (trinhSoan.monaco) {
    dangKyGoiYRobo(trinhSoan.monaco);
    const { KeyMod, KeyCode } = trinhSoan.monaco;
    trinhSoan.ed.addCommand(KeyMod.CtrlCmd | KeyCode.Enter, () => chay("chay"));
  }
  let henLuu = 0;
  trinhSoan.on("change", () => {
    if (dangDoiMan || !man) return;
    const id = man.id, v = trinhSoan.getValue();
    clearTimeout(henLuu);
    const k = khoaCodeMan(id);
    henLuu = setTimeout(() => ghi("code", k, v), 400);
    if (!phat.dangChay) toDong(null);
  });

  $("nut-chay").onclick = () => chay("chay");
  $("nut-nop").onclick = () => chay("cham");
  addEventListener("keydown", e => { if ((e.ctrlKey || e.metaKey) && e.key === "Enter") { e.preventDefault(); chay("chay"); } });
  $("nut-tua").onclick = () => { if (phat.ketQua) napPhat(phat.ketQua); };
  $("nut-phat").onclick = batTat;
  $("nut-buoc").onclick = buocMot;
  $("nut-lam-lai").onclick = async () => {
    if (man && await xacNhan("Trả về code ban đầu của màn này? Code em đang viết sẽ mất.")) trinhSoan.setValue(codeMauMan());
  };
  $("chon-ngon-ngu").onchange = e => doiNgonNgu(e.target.value);
  $("chon-man").onchange = e => moMan(e.target.value);
  $("man-truoc").onclick = () => { const m = canhBen(-1); if (m) moMan(m.id); };
  $("man-sau").onclick = () => { const m = canhBen(1); if (m) moMan(m.id); };
  $("cac-ban-do").onclick = e => {
    const nut = e.target.closest("[data-ban-do]");
    if (!nut || !ketQuaNop) return;
    banDoXem = Number(nut.dataset.banDo);
    veChipBanDo();
    napPhat(ketQuaNop.banDo[banDoXem]);
    doKichThuoc();
  };
  document.querySelector('[data-nhom="phai"]').onclick = e => {
    const nut = e.target.closest("[data-tab]");
    if (!nut) return;
    document.querySelectorAll('[data-nhom="phai"] [data-tab]').forEach(t => t.classList.toggle("chon", t === nut));
    document.querySelectorAll(".pl-cot.phai [data-noi]").forEach(d => { d.hidden = d.dataset.noi !== nut.dataset.tab; });
  };
  new ResizeObserver(() => doKichThuoc()).observe($("khung-ban-do"));
  requestAnimationFrame(khung);

  const id = new URLSearchParams(location.search).get("man");
  await moMan(dsMan.some(m => m.id === id && m.trangThai !== "khoa") ? id : dauTien.id);
  const chon = dsMan.find(m => m.id === id);
  if (chon?.trangThai === "khoa" && id !== man?.id)   // mở link tới màn còn khoá: báo lý do
    $("ket-qua").insertAdjacentHTML("afterbegin", `<p>🔒 Màn em chọn còn khoá: ${escapeHtml(lyDoKhoa(chon))}</p>`);
}
/** Đổi ngôn ngữ: lưu code ngôn ngữ cũ, mở code (hoặc code mẫu) của ngôn ngữ mới, vẽ lại nhiệm vụ, lệnh, gợi ý. */
function doiNgonNgu(id) {
  if (!dsNgonNgu.some(n => n.id === id) || id === ngonNgu) return;
  if (man && trinhSoan) ghi("code", khoaCodeMan(man.id), trinhSoan.getValue());
  ngonNgu = id;
  try { localStorage.setItem("ngon-ngu-game", id); } catch { }
  soNop++;   // kết quả đang chờ của ngôn ngữ cũ thì bỏ
  dangBan = false;
  ketQuaNop = null; ghiNhan = null; banDoXem = 0;
  trinhSoan.setOption("mode", id);
  datTrangThai(laPython() ? "Đang tải Python…" : `${nnHienTai().ten} · chạy trên máy chủ`);
  if (laPython()) { if (!worker) taoWorker(); else sanSang?.then(() => datTrangThai("Python sẵn sàng"), () => { }); }
  if (man) {
    dangDoiMan = true;
    trinhSoan.setValue(doc("code", khoaCodeMan(man.id), null) ?? codeMauMan());
    dangDoiMan = false;
    veNhiemVu(); veLenh(); veGoiY(); veChipBanDo();
    napPhat(null);
    doKichThuoc();
    $("ket-qua").innerHTML = `<p class="trong">Đã đổi sang ${escapeHtml(nnHienTai().ten)}. ${laPython() ? "" : "Code chạy trên máy chủ nên mỗi lần Chạy chờ vài giây để biên dịch. "}Bấm <b>▶ Chạy</b> để thử, <b>☁ Nộp</b> để nhận sao.</p>`;
  }
  capNhatNut();
}
const lyDoKhoa = m => m.conThieu > 0 ? `làm đúng thêm ${m.conThieu} bài phía trên trong chương để mở.` : "qua màn game đứng trước trong chương để mở.";
batDau();
