WITH RECURSIVE CapBac AS (
    SELECT MaNV, HoTen, ChucVu, 1 AS Cap
    FROM NhanVien
    WHERE MaQuanLy IS NULL
    UNION ALL
    SELECT nv.MaNV, nv.HoTen, nv.ChucVu, cb.Cap + 1
    FROM NhanVien nv
    JOIN CapBac cb ON nv.MaQuanLy = cb.MaNV
)
SELECT MaNV, HoTen, ChucVu, Cap
FROM CapBac
ORDER BY Cap, MaNV;
