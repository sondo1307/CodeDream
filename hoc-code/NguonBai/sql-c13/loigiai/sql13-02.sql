SELECT s.MaSach, s.TenSach
FROM Sach s
WHERE NOT EXISTS (
  SELECT 1 FROM ChiTietMuon ct JOIN PhieuMuon pm ON pm.MaPhieu = ct.MaPhieu
  WHERE ct.MaSach = s.MaSach AND YEAR(pm.NgayMuon) = 2025
);
