WITH TongDon AS (
    SELECT dh.MaDH, dh.MaKH, SUM(ct.SoLuong * ct.DonGia) AS TongTien
    FROM DonHang dh
    JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
    WHERE dh.TrangThai <> 'Da huy'
    GROUP BY dh.MaDH, dh.MaKH
)
SELECT MaDH, MaKH, TongTien
FROM TongDon
WHERE TongTien > (SELECT AVG(TongTien) FROM TongDon)
ORDER BY TongTien DESC, MaDH;
