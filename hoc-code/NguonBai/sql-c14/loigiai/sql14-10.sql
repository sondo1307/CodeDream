WITH RECURSIVE DuongDi AS (
    SELECT MaNV, HoTen, ChucVu, CAST(MaNV AS CHAR(200)) AS DuongDi
    FROM NhanVien
    WHERE MaQuanLy IS NULL
    UNION ALL
    SELECT nv.MaNV, nv.HoTen, nv.ChucVu, CONCAT(dd.DuongDi, ' > ', nv.MaNV)
    FROM NhanVien nv
    JOIN DuongDi dd ON nv.MaQuanLy = dd.MaNV
)
SELECT MaNV, HoTen, DuongDi
FROM DuongDi
WHERE ChucVu = 'Nhan vien kinh doanh'
ORDER BY MaNV;
