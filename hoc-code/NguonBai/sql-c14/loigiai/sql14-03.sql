SELECT MaNV, HoTen, Luong,
       RANK()       OVER (ORDER BY Luong DESC) AS HangRank,
       DENSE_RANK() OVER (ORDER BY Luong DESC) AS HangDense
FROM NhanVien
WHERE ChucVu = 'Nhan vien kinh doanh'
ORDER BY Luong DESC, MaNV;
