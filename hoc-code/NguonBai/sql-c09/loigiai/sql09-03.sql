SELECT MaPhieu, MaDG, NgayMuon
FROM PhieuMuon
WHERE YEAR(NgayMuon) = 2025 AND MONTH(NgayMuon) = 9
ORDER BY MaPhieu;
