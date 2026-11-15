SELECT dg.MaDG, dg.HoTen
FROM DocGia dg
LEFT JOIN PhieuMuon pm ON dg.MaDG = pm.MaDG
WHERE pm.MaPhieu IS NULL
ORDER BY dg.MaDG;
