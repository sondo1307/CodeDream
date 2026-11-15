SELECT kh.MaKH, kh.TenKH,
       SUM(CASE WHEN dh.TrangThai = 'Da giao' THEN ct.SoLuong * ct.DonGia ELSE 0 END) AS TongMua,
       CASE
         WHEN SUM(CASE WHEN dh.TrangThai = 'Da giao' THEN ct.SoLuong * ct.DonGia ELSE 0 END) >= 10000000 THEN 'Kim cuong'
         WHEN SUM(CASE WHEN dh.TrangThai = 'Da giao' THEN ct.SoLuong * ct.DonGia ELSE 0 END) >= 3000000 THEN 'Vang'
         WHEN SUM(CASE WHEN dh.TrangThai = 'Da giao' THEN ct.SoLuong * ct.DonGia ELSE 0 END) > 0 THEN 'Bac'
         ELSE 'Moi'
       END AS Hang
FROM KhachHang kh
LEFT JOIN DonHang dh ON dh.MaKH = kh.MaKH
LEFT JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
GROUP BY kh.MaKH, kh.TenKH
ORDER BY CASE Hang
           WHEN 'Kim cuong' THEN 1
           WHEN 'Vang' THEN 2
           WHEN 'Bac' THEN 3
           ELSE 4
         END,
         kh.MaKH;
