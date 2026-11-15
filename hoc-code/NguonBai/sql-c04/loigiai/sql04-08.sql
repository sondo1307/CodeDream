SELECT dg.MaDG, pm.MaPhieu, pm.NgayMuon, s.MaSach, s.TenSach
FROM DocGia dg
INNER JOIN PhieuMuon pm ON dg.MaDG = pm.MaDG
INNER JOIN ChiTietMuon ct ON pm.MaPhieu = ct.MaPhieu
INNER JOIN Sach s ON ct.MaSach = s.MaSach
WHERE dg.HoTen = 'Nguyen Van An'
ORDER BY dg.MaDG, pm.MaPhieu, s.TenSach, s.MaSach;
