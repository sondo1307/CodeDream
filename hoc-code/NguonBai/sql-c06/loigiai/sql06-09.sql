SELECT MaNV, HoTen, ChucVu
FROM NhanVien nv
WHERE NOT EXISTS (SELECT 1 FROM KhachHang k WHERE k.MaNVPhuTrach = nv.MaNV);
