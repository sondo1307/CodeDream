WITH RECURSIVE Thang AS (
    SELECT DATE('2023-12-01') AS DauThang
    UNION ALL
    SELECT DATE_ADD(DauThang, INTERVAL 1 MONTH) FROM Thang WHERE DauThang < '2024-12-01'
),
DoanhThu AS (
    SELECT t.DauThang,
           COALESCE(SUM(ct.SoLuong * ct.DonGia), 0) AS DoanhThu
    FROM Thang t
    LEFT JOIN DonHang dh
           ON dh.NgayDat >= t.DauThang
          AND dh.NgayDat < DATE_ADD(t.DauThang, INTERVAL 1 MONTH)
          AND dh.TrangThai <> 'Da huy'
    LEFT JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
    GROUP BY t.DauThang
),
SoSanh AS (
    SELECT DauThang, DoanhThu,
           LAG(DoanhThu) OVER (ORDER BY DauThang) AS ThangTruoc
    FROM DoanhThu
)
SELECT MONTH(DauThang) AS Thang, DoanhThu, ThangTruoc, DoanhThu - ThangTruoc AS ChenhLech
FROM SoSanh
WHERE YEAR(DauThang) = 2024
ORDER BY DauThang;
