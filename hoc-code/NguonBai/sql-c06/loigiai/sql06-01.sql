SELECT MaSP, TenSP, GiaBan
FROM SanPham
WHERE GiaBan > (SELECT AVG(GiaBan) FROM SanPham);
