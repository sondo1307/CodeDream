SELECT d.MaDong, d.TenDong,
       COUNT(DISTINCT x.MaDH) AS SoDon,
       COALESCE(SUM(x.SoLuong), 0) AS TongSoLuong,
       COALESCE(SUM(x.SoLuong * x.DonGia), 0) AS DoanhThu
FROM DongSanPham d
LEFT JOIN (SELECT sp.MaDong, ct.MaDH, ct.SoLuong, ct.DonGia
           FROM ChiTietDonHang ct
           JOIN DonHang dh ON dh.MaDH = ct.MaDH
           JOIN SanPham sp ON sp.MaSP = ct.MaSP
           WHERE dh.TrangThai = 'Da giao') x ON x.MaDong = d.MaDong
GROUP BY d.MaDong, d.TenDong
ORDER BY DoanhThu DESC, d.MaDong;
