WITH TongDon AS (
    SELECT dh.MaKH, dh.MaDH, dh.NgayDat, SUM(ct.SoLuong * ct.DonGia) AS TongTien
    FROM DonHang dh
    JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
    WHERE dh.TrangThai <> 'Da huy'
    GROUP BY dh.MaKH, dh.MaDH, dh.NgayDat
)
SELECT MaKH, MaDH, NgayDat, TongTien,
       SUM(TongTien) OVER (PARTITION BY MaKH ORDER BY NgayDat, MaDH) AS LuyKe
FROM TongDon
ORDER BY MaKH, NgayDat, MaDH;
