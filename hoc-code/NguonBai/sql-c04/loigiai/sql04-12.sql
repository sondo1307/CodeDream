SELECT kh.MaKH, kh.TenKH, kh.ThanhPho, nv.HoTen, vp.ThanhPho
FROM KhachHang kh
INNER JOIN NhanVien nv ON kh.MaNVPhuTrach = nv.MaNV
INNER JOIN VanPhong vp ON nv.MaVP = vp.MaVP
WHERE kh.ThanhPho <> vp.ThanhPho
ORDER BY kh.MaKH;
