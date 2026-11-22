// Chạy màn "Robo phiêu lưu" bằng Pyodide trong Web Worker. Luật chơi (PhieuLuu/luat_choi.py, máy chủ gửi qua
// /api/phieu-luu/luat-choi.py) và code của học sinh chạy cùng ở đây, trả về danh sách sự kiện để trang vẽ lại.
// Vòng lặp vô hạn chỉ treo worker: trang chính dừng worker khi quá giờ.
importScripts("https://cdn.jsdelivr.net/pyodide/v0.26.4/full/pyodide.js");

let luat;
const sanSang = (async () => {
  const [pyodide, res] = await Promise.all([loadPyodide(), fetch("/api/phieu-luu/luat-choi.py", { cache: "no-cache" })]);
  if (!res.ok) throw new Error(res.status === 401 ? "Em cần đăng nhập lại." : `Không tải được luật chơi (lỗi ${res.status}).`);
  pyodide.FS.writeFile("/home/pyodide/luat_choi.py", await res.text());
  luat = pyodide.pyimport("luat_choi");
})();
sanSang.then(() => postMessage({ loai: "san-sang" }),
  err => postMessage({ loai: "loi-tai", thongBao: String(err?.message ?? err) }));

onmessage = async (e) => {
  const { id, viec, code, man, chiSo } = e.data;
  try {
    await sanSang;
    const ra = viec === "cham" ? luat.cham_json(code, JSON.stringify(man)) : luat.chay_json(code, JSON.stringify(man), chiSo ?? 0);
    postMessage({ loai: "ket-qua", id, kq: JSON.parse(ra) });
  } catch (err) {
    postMessage({ loai: "ket-qua", id, kq: { loai: "loi-he-thong", thongBao: String(err?.message ?? err), dong: null, o: null, soBuoc: 0, soDong: 0, suKien: [], canhBao: [] } });
  }
};
