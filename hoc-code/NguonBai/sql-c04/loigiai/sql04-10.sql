SELECT dh.MaDH, sp.TenSP, ct.SoLuong, ct.DonGia, ct.SoLuong * ct.DonGia AS ThanhTien
FROM DonHang dh
INNER JOIN ChiTietDonHang ct ON dh.MaDH = ct.MaDH
INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
WHERE dh.TrangThai = 'Da giao' AND dh.NgayDat >= '2025-01-01'
ORDER BY dh.MaDH, ThanhTien DESC, sp.MaSP;
