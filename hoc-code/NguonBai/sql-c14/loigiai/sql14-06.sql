WITH DoanhThuSP AS (
    SELECT sp.MaDong, sp.MaSP, SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
    FROM SanPham sp
    JOIN ChiTietDonHang ct ON ct.MaSP = sp.MaSP
    JOIN DonHang dh ON dh.MaDH = ct.MaDH
    WHERE dh.TrangThai <> 'Da huy'
    GROUP BY sp.MaDong, sp.MaSP
)
SELECT MaDong, MaSP, DoanhThu,
       ROUND(100 * DoanhThu / SUM(DoanhThu) OVER (PARTITION BY MaDong), 2) AS PhanTram
FROM DoanhThuSP
ORDER BY MaDong, DoanhThu DESC, MaSP;
