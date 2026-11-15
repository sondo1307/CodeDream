SELECT dg.HoTen, pm.MaPhieu, s.TenSach
FROM DocGia dg
INNER JOIN PhieuMuon pm ON dg.MaDG = pm.MaDG
INNER JOIN ChiTietMuon ct ON pm.MaPhieu = ct.MaPhieu
INNER JOIN Sach s ON ct.MaSach = s.MaSach
WHERE pm.NgayMuon >= '2025-09-01' AND pm.NgayMuon <= '2025-09-30'
ORDER BY dg.HoTen, pm.MaPhieu, s.MaSach;
