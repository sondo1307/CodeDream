WITH RECURSIVE DuoiQuyen AS (
    SELECT MaQuanLy AS MaSep, MaNV
    FROM NhanVien
    WHERE MaQuanLy IS NOT NULL
    UNION ALL
    SELECT dq.MaSep, nv.MaNV
    FROM DuoiQuyen dq
    JOIN NhanVien nv ON nv.MaQuanLy = dq.MaNV
)
SELECT s.MaNV, s.HoTen, COUNT(*) AS SoNguoi, SUM(nv.Luong) AS TongLuong
FROM DuoiQuyen dq
JOIN NhanVien s  ON s.MaNV  = dq.MaSep
JOIN NhanVien nv ON nv.MaNV = dq.MaNV
GROUP BY s.MaNV, s.HoTen
ORDER BY SoNguoi DESC, s.MaNV;
