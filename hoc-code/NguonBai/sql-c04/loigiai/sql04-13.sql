SELECT DISTINCT kh.MaKH, kh.TenKH, kh.ThanhPho
FROM KhachHang kh
INNER JOIN DonHang dh ON kh.MaKH = dh.MaKH
INNER JOIN ChiTietDonHang ct ON dh.MaDH = ct.MaDH
INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
INNER JOIN DongSanPham dsp ON sp.MaDong = dsp.MaDong
WHERE kh.QuocGia = 'Viet Nam'
  AND dh.TrangThai <> 'Da huy'
  AND dsp.TenDong = 'Board game'
ORDER BY kh.MaKH;
