SELECT MaKH, TenKH
FROM KhachHang k
WHERE EXISTS (SELECT 1 FROM DonHang d
              WHERE d.MaKH = k.MaKH AND d.TrangThai = 'Da giao')
  AND NOT EXISTS (SELECT 1 FROM ThanhToan t WHERE t.MaKH = k.MaKH);
