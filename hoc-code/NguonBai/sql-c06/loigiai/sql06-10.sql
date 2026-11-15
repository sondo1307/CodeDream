SELECT MaSP, TenSP, MaDong, GiaBan
FROM SanPham sp
WHERE GiaBan > (SELECT AVG(sp2.GiaBan) FROM SanPham sp2 WHERE sp2.MaDong = sp.MaDong);
