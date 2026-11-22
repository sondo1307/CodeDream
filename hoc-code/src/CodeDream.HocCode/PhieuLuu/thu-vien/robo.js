// Thư viện Robo phiêu lưu cho JavaScript (Node 18). Máy chủ tự nạp file này trước code của em
// (node -r ./robo.js main.js): em không cần require hay import, cứ dùng đối tượng `robo` có sẵn:
//     robo.di_phai(2);                      let x = robo.doc_bang();
//     if (robo.co_tuong("phai")) { ... }    robo.mo_cua(x * 2);
// doc_bang() trả về đúng giá trị của bảng: số (7), chuỗi ("7 2 9"), mảng số ([2, 1]), mảng 2 chiều ([[4, 7], [9, 2]])
// hay mảng chuỗi (["len", "phai"]). Bảng ghi chuỗi số thì đổi sang số bằng Number(...) trước khi tính.
// mo_cua(ma): ma là số, chuỗi hoặc mảng.
//
// Kiểu chơi thêm (màn nào cho dùng thì mới gọi được):
//     robo.to_mau("do");  let m = robo.mau_o();                         vẽ tranh: mau_o() trả chuỗi ("" nếu chưa tô)
//     robo.nhac_hop();  robo.dat_hop();  robo.xem_hop();  robo.so_hop();  robo.dang_cam();   kho hộp: xem_hop, so_hop,
//                                                                       dang_cam trả số (0 nếu trống / không cầm)
//     robo.doi();  if (robo.co_quai("phai")) { ... }                    quái tuần tra: co_quai trả true/false
//     robo.gieo();  robo.tuoi();  robo.thu_hoach();  let k = robo.xem_dat();   nông trại: xem_dat trả số
//                                                                       (-2 không phải đất, -1 đất trống, 0 cây chín)
//
// Cách chạy: mỗi lệnh gửi một dòng JSON {"goi","doi","dong"} cho luật chơi qua ống dẫn ROBO_RA, rồi chờ trả lời một dòng
// JSON từ ống dẫn ROBO_VAO ({"tra": giá trị} hoặc {"dung": true}: Robo đã dừng, chương trình thoát luôn).
// Mọi thứ đều đồng bộ (fs.writeSync / fs.readSync), và console.log ghi thẳng ra stdout, nên dòng in ra luôn hiện đúng
// thứ tự với bước đi của Robo.
"use strict";

(() => {
  const fs = require("fs");

  const TEN_LENH = ["di_len", "di_xuong", "di_trai", "di_phai", "nhat", "nhay", "co_tuong", "co_bay",
    "thay_da_quy", "den_dich", "doc_bang", "mo_cua",
    "to_mau", "mau_o", "nhac_hop", "dat_hop", "xem_hop", "so_hop", "dang_cam", "doi", "co_quai",
    "gieo", "tuoi", "thu_hoach", "xem_dat"];
  const ngu = new Int32Array(new SharedArrayBuffer(4));

  function cho(ms) { Atomics.wait(ngu, 0, 0, ms); }

  // Ghi hết buf vào fd, chờ nếu ống dẫn đang đầy (EAGAIN). Ống đã đóng (luật chơi đã xong): thoát luôn.
  function ghiHet(fd, buf) {
    let i = 0;
    while (i < buf.length) {
      try {
        i += fs.writeSync(fd, buf, i, buf.length - i);
      } catch (e) {
        if (e.code === "EAGAIN") { cho(1); continue; }
        if (e.code === "EPIPE") process.exit(0);
        throw e;
      }
    }
  }

  // console.log / process.stdout.write ghi thẳng ra fd 1 (đồng bộ ở mọi hệ điều hành, không bị đệm).
  function ghiDongBo(fd) {
    return function (chunk, encoding, cb) {
      if (typeof encoding === "function") { cb = encoding; encoding = undefined; }
      const buf = Buffer.isBuffer(chunk) ? chunk
        : chunk instanceof Uint8Array ? Buffer.from(chunk.buffer, chunk.byteOffset, chunk.byteLength)
        : Buffer.from(String(chunk), typeof encoding === "string" ? encoding : "utf8");
      ghiHet(fd, buf);
      if (typeof cb === "function") cb();
      return true;
    };
  }
  process.stdout.write = ghiDongBo(1);
  process.stderr.write = ghiDongBo(2);

  function thoat(ma) {
    process.exitCode = ma;
    process.exit(ma);
  }

  // Dòng code của em đang gọi lệnh: khung đầu tiên trong main.js.
  function dongHocSinh() {
    const st = String(new Error().stack || "");
    const m = /[\/\\(]main\.js:(\d+):\d+/.exec(st) || /^main\.js:(\d+)/m.exec(st);
    return m ? Number(m[1]) : null;
  }

  // Lỗi do em gọi lệnh sai kiểu: in lời nhắc tiếng Việt ra stderr rồi dừng chương trình.
  function baoLoi(chu, dong) {
    ghiHet(2, Buffer.from(chu + (dong ? ` (main.js:${dong})` : "") + "\n"));
    thoat(3);
  }

  let fdRa = -1, fdVao = -1, conLai = Buffer.alloc(0);

  function moOng() {
    if (fdRa >= 0) return;
    const r = Number.parseInt(process.env.ROBO_RA, 10), v = Number.parseInt(process.env.ROBO_VAO, 10);
    if (!(r >= 0) || !(v >= 0)) {
      ghiHet(2, Buffer.from("Chương trình này phải chạy trong trang Robo phiêu lưu (bấm Chạy hoặc Nộp).\n"));
      thoat(2);
    }
    fdRa = r;
    fdVao = v;
  }

  // Đọc một dòng trả lời từ ROBO_VAO; hết dòng (luật chơi đã đóng ống) thì trả null.
  function docDong() {
    const tam = Buffer.alloc(4096);
    for (;;) {
      const k = conLai.indexOf(10);
      if (k >= 0) {
        const d = conLai.subarray(0, k).toString("utf8");
        conLai = conLai.subarray(k + 1);
        return d;
      }
      let n;
      try {
        n = fs.readSync(fdVao, tam, 0, tam.length, null);
      } catch (e) {
        if (e.code === "EAGAIN") { cho(1); continue; }
        if (e.code === "EOF") return null;
        throw e;
      }
      if (n === 0) return null;
      conLai = Buffer.concat([conLai, tam.subarray(0, n)]);
    }
  }

  function dung() { thoat(0); }

  function goi(ten, doi, dong) {
    moOng();
    const dongGui = JSON.stringify({ goi: ten, doi, dong },
      (k, x) => (typeof x === "bigint" ? Number(x) : x)) + "\n";
    ghiHet(fdRa, Buffer.from(dongGui, "utf8"));
    const tl = docDong();
    if (tl === null || tl.trim() === "") dung();
    let o;
    try { o = JSON.parse(tl); } catch (e) { dung(); }
    if (!o || typeof o !== "object" || o.dung || !("tra" in o)) dung();
    return o.tra;
  }

  // Đối số thật của lời gọi: robo.di_phai() gửi [] (luật chơi tự hiểu là 1 ô); biến chưa có giá trị (undefined) gửi null
  // để luật chơi báo lỗi, không lặng lẽ coi như 1 ô.
  function doiSo(args) {
    return Array.prototype.map.call(args, (x) => (x === undefined ? null : x));
  }

  function kiemSo(x, ten, dong) {
    if (typeof x === "number" && !Number.isFinite(x)) {
      baoLoi(`robo.${ten}() nhận được ${x} chứ không phải một số bình thường: có thể em chia cho 0, `
        + "hoặc đang tính toán với chuỗi hay undefined. Em in giá trị ra bằng console.log để xem nhé.", dong);
    }
  }

  function kiemMa(ma, dong, sau) {
    if (typeof ma === "number") return kiemSo(ma, "mo_cua", dong);
    if (typeof ma === "string" || typeof ma === "bigint") return;
    if (Array.isArray(ma)) {
      if (sau > 3) baoLoi("Mã cửa lồng nhau quá nhiều tầng mảng.", dong);
      for (let i = 0; i < ma.length; i++) {
        if (ma[i] === undefined || ma[i] === null) {
          baoLoi(`Phần tử thứ ${i} của mảng mã cửa chưa có giá trị (${ma[i]}): có thể em lấy phần tử ngoài mảng.`, dong);
        }
        kiemMa(ma[i], dong, sau + 1);
      }
      return;
    }
    if (ma === undefined) baoLoi("Mã đưa vào robo.mo_cua() chưa có giá trị (undefined): em xem lại biến chứa mã nhé.", dong);
    baoLoi(`Mã cửa phải là số, chuỗi hoặc mảng, nhưng em đưa vào ${ma === null ? "null" : typeof ma}.`, dong);
  }

  function lenhDi(ten) {
    return function () {
      const dong = dongHocSinh(), doi = doiSo(arguments);
      if (doi.length) kiemSo(doi[0], ten, dong);
      goi(ten, doi, dong);
    };
  }

  // Lệnh chỉ làm một việc, không có đối số (nhặt hộp, tưới cây, chờ...).
  function lenhLam(ten) {
    return function () { goi(ten, doiSo(arguments), dongHocSinh()); };
  }

  // Lệnh hỏi trả về số nguyên (xem_hop, so_hop, dang_cam, xem_dat).
  function lenhSo(ten) {
    return function () {
      const x = Number(goi(ten, doiSo(arguments), dongHocSinh()));
      return Number.isFinite(x) ? x : 0;
    };
  }

  const lenh = {
    di_len: lenhDi("di_len"),
    di_xuong: lenhDi("di_xuong"),
    di_trai: lenhDi("di_trai"),
    di_phai: lenhDi("di_phai"),
    nhat: function () { goi("nhat", doiSo(arguments), dongHocSinh()); },
    nhay: function () { goi("nhay", doiSo(arguments), dongHocSinh()); },
    co_tuong: function () { return goi("co_tuong", doiSo(arguments), dongHocSinh()) === true; },
    co_bay: function () { return goi("co_bay", doiSo(arguments), dongHocSinh()) === true; },
    thay_da_quy: function () { return goi("thay_da_quy", doiSo(arguments), dongHocSinh()) === true; },
    den_dich: function () { return goi("den_dich", doiSo(arguments), dongHocSinh()) === true; },
    doc_bang: function () { return goi("doc_bang", doiSo(arguments), dongHocSinh()); },
    mo_cua: function () {
      const dong = dongHocSinh(), doi = doiSo(arguments);
      if (!arguments.length) baoLoi("robo.mo_cua() cần mã ở trong ngoặc, ví dụ robo.mo_cua(12).", dong);
      kiemMa(arguments[0], dong, 0);
      goi("mo_cua", doi, dong);
    },

    // vẽ tranh
    to_mau: function () {
      const dong = dongHocSinh(), doi = doiSo(arguments);
      if (!arguments.length) baoLoi('robo.to_mau() cần tên màu ở trong ngoặc, ví dụ robo.to_mau("do").', dong);
      if (typeof arguments[0] !== "string") {
        baoLoi(`Tên màu phải là chuỗi trong dấu nháy, ví dụ robo.to_mau("do"), nhưng em đưa vào `
          + `${arguments[0] === null ? "null" : typeof arguments[0]}.`, dong);
      }
      goi("to_mau", doi, dong);
    },
    mau_o: function () {
      const x = goi("mau_o", doiSo(arguments), dongHocSinh());
      return typeof x === "string" ? x : "";
    },
    // kho hộp
    nhac_hop: lenhLam("nhac_hop"),
    dat_hop: lenhLam("dat_hop"),
    xem_hop: lenhSo("xem_hop"),
    so_hop: lenhSo("so_hop"),
    dang_cam: lenhSo("dang_cam"),
    // quái tuần tra
    doi: lenhLam("doi"),
    co_quai: function () { return goi("co_quai", doiSo(arguments), dongHocSinh()) === true; },
    // nông trại
    gieo: lenhLam("gieo"),
    tuoi: lenhLam("tuoi"),
    thu_hoach: lenhLam("thu_hoach"),
    xem_dat: lenhSo("xem_dat"),
  };

  // robo.<tên lạ>(): gửi cho luật chơi để báo "Robo không biết lệnh ..." như ở Python.
  const KHONG_PHAI_LENH = new Set(["then", "toJSON", "constructor", "valueOf", "inspect", "length",
    "prototype", "__proto__", "name", "nodeType", "asymmetricMatch", "$$typeof"]);
  const goc = Object.assign(Object.create(null), lenh);
  goc[require("util").inspect.custom] = () => "<Robo>";
  goc.toString = () => "<Robo>";
  const robo = new Proxy(Object.freeze(goc), {
    get(dich, ten) {
      if (typeof ten !== "string" || ten in dich) return dich[ten];
      if (KHONG_PHAI_LENH.has(ten)) return undefined;
      return function () { goi(ten, doiSo(arguments), dongHocSinh()); };
    },
    set() { return true; },
    defineProperty() { return true; },
    deleteProperty() { return true; },
  });
  Object.defineProperty(globalThis, "robo", { value: robo, writable: false, configurable: false, enumerable: false });

  // Lỗi khi chạy (throw, gọi hàm không có...): in như Node thường in, kèm một câu gợi ý tiếng Việt.
  const GOI_Y = [
    [/is not defined/, "chưa khai báo tên này, hoặc gõ sai tên (chữ hoa, chữ thường khác nhau)"],
    [/is not iterable/, "giá trị này không phải mảng hay chuỗi nên không lặp hay tách ra được; em xem bảng cho kiểu gì nhé"],
    [/Cannot read propert(y|ies) of (undefined|null)/, "biến chưa có giá trị; có thể em lấy phần tử ngoài mảng"],
    [/Cannot set propert(y|ies) of (undefined|null)/, "biến chưa có giá trị; có thể em ghi vào phần tử ngoài mảng"],
    [/is not a function/, "đây không phải hàm; em xem lại tên lệnh, hoặc biến có đúng kiểu không (ví dụ số thì không .split được)"],
    [/Assignment to constant variable/, "biến khai báo bằng const thì không gán lại được, dùng let"],
    [/Maximum call stack size exceeded/, "hàm gọi lại chính nó mãi không dừng"],
    [/Invalid array length/, "độ dài mảng không hợp lệ"],
  ];
  process.on("uncaughtException", (e) => {
    let chu;
    if (e instanceof Error) {
      const g = GOI_Y.find(([m]) => m.test(e.message));
      const dau = `${e.name}: ${e.message}` + (g ? ` (gợi ý: ${g[1]})` : "");
      const st = String(e.stack || "");
      const ke = st.split("\n").filter((d) => /^\s+at /.test(d) && !/[\/\\]robo\.js:/.test(d) && !/node:internal/.test(d));
      chu = dau + "\n" + ke.join("\n");
    } else {
      chu = "Error: Code ném ra giá trị " + (() => { try { return JSON.stringify(e); } catch (x) { return String(e); } })();
    }
    try { ghiHet(2, Buffer.from(chu + "\n")); } catch (x) { /* bỏ qua */ }
    thoat(1);
  });
})();
