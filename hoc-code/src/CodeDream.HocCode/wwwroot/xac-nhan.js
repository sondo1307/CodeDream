// Hộp thoại trong trang thay cho confirm / prompt / alert của trình duyệt (trình duyệt nhúng trả về false/null ngay,
// nút bấm im lặng không làm gì). Chạy được cả dạng <script> thường lẫn import "./xac-nhan.js".
//   await xacNhan("Xoá?")            -> true | false
//   await nhapChu("Tên:", "mặc định") -> chuỗi | null
//   await thongBao("Lỗi ...")        -> undefined
(() => {
  if (window.xacNhan) return;

  function themKieu() {
    if (document.getElementById("kieu-hop-thoai")) return;
    const s = document.createElement("style");
    s.id = "kieu-hop-thoai";
    s.textContent = `
.hop-thoai-nen { position: fixed; inset: 0; z-index: 10000; display: flex; align-items: center; justify-content: center;
  padding: 16px; background: rgb(15 23 42 / 45%); }
.hop-thoai { width: min(440px, 100%); max-height: 80vh; overflow: auto; box-sizing: border-box; padding: 18px 18px 14px;
  border-radius: 12px; border: 1px solid var(--vien, #e5e7eb); background: var(--the, #fff); color: var(--chu, #111827);
  box-shadow: 0 10px 30px rgb(0 0 0 / 25%); font: inherit; font-size: 15px; }
.hop-thoai .hop-thoai-chu { margin: 0 0 14px; white-space: pre-wrap; line-height: 1.5; }
.hop-thoai input { width: 100%; box-sizing: border-box; margin: 0 0 14px; padding: 7px 10px; border-radius: 8px;
  border: 1px solid var(--vien, #e5e7eb); background: var(--the, #fff); color: var(--chu, #111827); font: inherit; }
.hop-thoai .hop-thoai-nut { display: flex; justify-content: flex-end; gap: 8px; }
.hop-thoai button { border-radius: 8px; padding: 7px 14px; cursor: pointer; font: inherit; font-weight: 600; font-size: 14px;
  border: 1px solid var(--vien, #e5e7eb); background: var(--the, #fff); color: var(--chu, #111827); }
.hop-thoai button.dong-y { background: var(--tim-dam, #4f46e5); border-color: transparent; color: #fff; }`;
    document.head.appendChild(s);
  }

  // Mở một hộp thoại; trả về Promise với giá trị khi đóng (Huỷ / Esc / bấm nền = giaTriHuy).
  function moHop({ chu, coO = false, macDinh = "", chiDong = false, nutDongY = "Đồng ý", nutHuy = "Huỷ" }) {
    themKieu();
    const giaTriHuy = coO ? null : false;
    return new Promise(xong => {
      const truoc = document.activeElement;
      const nen = document.createElement("div");
      nen.className = "hop-thoai-nen";
      const hop = document.createElement("div");
      hop.className = "hop-thoai";
      hop.setAttribute("role", chiDong ? "alertdialog" : "dialog");
      hop.setAttribute("aria-modal", "true");
      const p = document.createElement("p");
      p.className = "hop-thoai-chu";
      p.textContent = String(chu ?? "");
      hop.appendChild(p);
      let o = null;
      if (coO) {
        o = document.createElement("input");
        o.type = "text";
        o.value = macDinh ?? "";
        hop.appendChild(o);
      }
      const hang = document.createElement("div");
      hang.className = "hop-thoai-nut";
      const nutOk = document.createElement("button");
      nutOk.type = "button";
      nutOk.className = "dong-y";
      nutOk.textContent = chiDong ? "Đóng" : nutDongY;
      if (!chiDong) {
        const nutKhong = document.createElement("button");
        nutKhong.type = "button";
        nutKhong.textContent = nutHuy;
        nutKhong.onclick = () => dong(giaTriHuy);
        hang.appendChild(nutKhong);
      }
      hang.appendChild(nutOk);
      hop.appendChild(hang);
      nen.appendChild(hop);

      const dong = v => {
        document.removeEventListener("keydown", phim, true);
        nen.remove();
        try { truoc?.focus?.(); } catch { }
        xong(v);
      };
      const dongY = () => dong(chiDong ? undefined : coO ? o.value : true);
      nutOk.onclick = dongY;
      nen.addEventListener("mousedown", e => { if (e.target === nen) dong(chiDong ? undefined : giaTriHuy); });
      function phim(e) {
        if (e.key === "Escape") { e.preventDefault(); e.stopPropagation(); dong(chiDong ? undefined : giaTriHuy); }
        else if (e.key === "Enter" && (e.target === o || !hop.contains(e.target) || e.target === nutOk)) { e.preventDefault(); e.stopPropagation(); dongY(); }
      }
      document.addEventListener("keydown", phim, true);
      document.body.appendChild(nen);
      if (o) { o.focus(); o.select(); } else nutOk.focus();
    });
  }

  window.xacNhan = (chu, tuyChon = {}) => moHop({ chu, ...tuyChon });
  window.nhapChu = (chu, macDinh = "") => moHop({ chu, coO: true, macDinh });
  window.thongBao = chu => moHop({ chu, chiDong: true });
})();
