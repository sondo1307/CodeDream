SELECT DISTINCT d1.MaDG AS MaDG1, d1.HoTen AS HoTen1, d2.MaDG AS MaDG2, d2.HoTen AS HoTen2
FROM PhieuMuon p1
JOIN ChiTietMuon c1 ON p1.MaPhieu = c1.MaPhieu
JOIN ChiTietMuon c2 ON c1.MaSach = c2.MaSach
JOIN PhieuMuon p2 ON c2.MaPhieu = p2.MaPhieu
JOIN DocGia d1 ON p1.MaDG = d1.MaDG
JOIN DocGia d2 ON p2.MaDG = d2.MaDG
WHERE p1.MaDG < p2.MaDG
ORDER BY MaDG1, MaDG2;
