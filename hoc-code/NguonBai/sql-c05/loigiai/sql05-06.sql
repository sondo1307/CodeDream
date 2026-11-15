SELECT nv.MaNV, nv.HoTen, ql.MaNV AS MaQuanLy, ql.HoTen AS TenQuanLy
FROM NhanVien nv
LEFT JOIN NhanVien ql ON nv.MaQuanLy = ql.MaNV
ORDER BY nv.MaNV;
