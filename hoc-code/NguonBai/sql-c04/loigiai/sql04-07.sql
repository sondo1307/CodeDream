SELECT pm.MaPhieu, pm.NgayMuon, s.MaSach, s.TenSach
FROM PhieuMuon pm
INNER JOIN ChiTietMuon ct ON pm.MaPhieu = ct.MaPhieu
INNER JOIN Sach s ON ct.MaSach = s.MaSach
WHERE pm.NgayTra IS NULL
ORDER BY pm.MaPhieu, s.TenSach, s.MaSach;
