SELECT nv.MaNV, nv.HoTen, COUNT(*) AS SoKhach
FROM NhanVien nv
JOIN KhachHang kh ON kh.MaNVPhuTrach = nv.MaNV
GROUP BY nv.MaNV, nv.HoTen
HAVING COUNT(*) = (SELECT COUNT(*)
                   FROM KhachHang
                   WHERE MaNVPhuTrach IS NOT NULL
                   GROUP BY MaNVPhuTrach
                   ORDER BY COUNT(*) DESC
                   LIMIT 1)
ORDER BY nv.MaNV;
