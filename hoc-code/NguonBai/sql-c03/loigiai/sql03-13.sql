SELECT MaNV, HoTen, MaVP, Luong
FROM NhanVien
WHERE ChucVu = 'Nhan vien kinh doanh'
  AND (MaVP = 'HN' OR MaVP = 'HCM')
  AND Luong >= 12000000
ORDER BY Luong DESC, HoTen ASC, MaNV ASC;
