SELECT d.MaDong, d.TenDong,
       SUM(ct.SoLuong)             AS TongSoLuong,
       SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
FROM DonHang dh
JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
JOIN SanPham sp        ON sp.MaSP = ct.MaSP
JOIN DongSanPham d     ON d.MaDong = sp.MaDong
WHERE dh.TrangThai = 'Da giao'
GROUP BY d.MaDong, d.TenDong
ORDER BY DoanhThu DESC, d.MaDong;
