SELECT dh.MaDH, kh.TenKH, kh.DienThoai, dh.NgayCanGiao, dh.NgayGiao
FROM DonHang dh
INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
WHERE dh.NgayGiao > dh.NgayCanGiao;
