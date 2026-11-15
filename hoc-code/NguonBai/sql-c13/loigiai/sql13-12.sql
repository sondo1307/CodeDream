SELECT vp.MaVP, vp.ThanhPho,
       (SELECT COUNT(*) FROM NhanVien nv WHERE nv.MaVP = vp.MaVP) AS SoNV,
       (SELECT COUNT(*) FROM KhachHang kh JOIN NhanVien nv ON nv.MaNV = kh.MaNVPhuTrach
        WHERE nv.MaVP = vp.MaVP) AS SoKH,
       (SELECT COALESCE(SUM(ct.SoLuong * ct.DonGia), 0)
        FROM ChiTietDonHang ct JOIN DonHang dh ON dh.MaDH = ct.MaDH
        JOIN KhachHang kh ON kh.MaKH = dh.MaKH JOIN NhanVien nv ON nv.MaNV = kh.MaNVPhuTrach
        WHERE nv.MaVP = vp.MaVP AND dh.TrangThai = 'Da giao') AS DoanhThu
FROM VanPhong vp
ORDER BY DoanhThu DESC, vp.MaVP;
