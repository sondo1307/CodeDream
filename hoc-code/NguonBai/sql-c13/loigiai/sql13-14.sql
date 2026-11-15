SELECT x.MaVP, x.MaNV, x.HoTen, x.DoanhSo
FROM (SELECT nv.MaVP, nv.MaNV, nv.HoTen, SUM(ct.SoLuong * ct.DonGia) AS DoanhSo
      FROM NhanVien nv
      JOIN KhachHang kh ON kh.MaNVPhuTrach = nv.MaNV
      JOIN DonHang dh ON dh.MaKH = kh.MaKH
      JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
      WHERE dh.TrangThai = 'Da giao'
      GROUP BY nv.MaVP, nv.MaNV, nv.HoTen) x
WHERE x.DoanhSo = (SELECT MAX(y.DoanhSo) FROM
                    (SELECT nv.MaVP, SUM(ct.SoLuong * ct.DonGia) AS DoanhSo
                     FROM NhanVien nv
                     JOIN KhachHang kh ON kh.MaNVPhuTrach = nv.MaNV
                     JOIN DonHang dh ON dh.MaKH = kh.MaKH
                     JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
                     WHERE dh.TrangThai = 'Da giao'
                     GROUP BY nv.MaVP, nv.MaNV) y
                   WHERE y.MaVP = x.MaVP)
ORDER BY x.MaVP, x.MaNV;
