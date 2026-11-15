WITH RECURSIVE Thang AS (
    SELECT 1 AS Thang
    UNION ALL
    SELECT Thang + 1 FROM Thang WHERE Thang < 11
),
DonThang AS (
    SELECT dh.MaDH, MONTH(dh.NgayDat) AS Thang, dh.TrangThai,
           (SELECT SUM(ct.SoLuong * ct.DonGia) FROM ChiTietDonHang ct WHERE ct.MaDH = dh.MaDH) AS TongTien
    FROM DonHang dh
    WHERE YEAR(dh.NgayDat) = 2025
)
SELECT t.Thang,
       COUNT(d.MaDH) AS SoDon,
       COALESCE(SUM(CASE WHEN d.TrangThai <> 'Da huy' THEN d.TongTien END), 0) AS DoanhThu
FROM Thang t
LEFT JOIN DonThang d ON d.Thang = t.Thang
GROUP BY t.Thang
ORDER BY t.Thang;
