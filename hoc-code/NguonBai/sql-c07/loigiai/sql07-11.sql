SELECT d.MaDong, d.TenDong,
       COUNT(DISTINCT sp.MaSP) AS SoMau,
       COUNT(DISTINCT ct.MaSP) AS SoMauDaBan
FROM DongSanPham d
LEFT JOIN SanPham sp        ON sp.MaDong = d.MaDong
LEFT JOIN ChiTietDonHang ct ON ct.MaSP = sp.MaSP
GROUP BY d.MaDong, d.TenDong
ORDER BY d.MaDong;
