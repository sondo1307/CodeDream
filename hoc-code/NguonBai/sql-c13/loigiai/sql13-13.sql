SELECT d.TenDong, x.MaSP, x.TenSP, x.TongSL
FROM (SELECT sp.MaDong, sp.MaSP, sp.TenSP, SUM(ct.SoLuong) AS TongSL
      FROM SanPham sp JOIN ChiTietDonHang ct ON ct.MaSP = sp.MaSP
      JOIN DonHang dh ON dh.MaDH = ct.MaDH
      WHERE dh.TrangThai = 'Da giao'
      GROUP BY sp.MaDong, sp.MaSP, sp.TenSP) x
JOIN DongSanPham d ON d.MaDong = x.MaDong
WHERE x.TongSL = (SELECT MAX(y.TongSL) FROM
                   (SELECT sp.MaDong, SUM(ct.SoLuong) AS TongSL
                    FROM SanPham sp JOIN ChiTietDonHang ct ON ct.MaSP = sp.MaSP
                    JOIN DonHang dh ON dh.MaDH = ct.MaDH
                    WHERE dh.TrangThai = 'Da giao'
                    GROUP BY sp.MaDong, sp.MaSP) y
                  WHERE y.MaDong = x.MaDong)
ORDER BY x.MaDong, x.MaSP;
