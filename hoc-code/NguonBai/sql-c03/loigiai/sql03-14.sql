SELECT MaSP, TenSP, GiaNhap, GiaBan, GiaBan - GiaNhap AS TienLai
FROM SanPham
WHERE GiaBan - GiaNhap >= GiaNhap * 0.6
ORDER BY TienLai DESC, MaSP ASC;
