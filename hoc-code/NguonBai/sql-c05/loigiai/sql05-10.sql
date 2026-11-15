SELECT nv.MaNV, nv.HoTen, ql.HoTen AS QuanLy, ql2.HoTen AS QuanLyCapTren
FROM NhanVien nv
LEFT JOIN NhanVien ql  ON nv.MaQuanLy = ql.MaNV
LEFT JOIN NhanVien ql2 ON ql.MaQuanLy = ql2.MaNV
ORDER BY nv.MaNV;
