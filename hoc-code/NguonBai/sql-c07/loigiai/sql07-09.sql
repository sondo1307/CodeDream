SELECT dg.MaDG, dg.HoTen, COUNT(pm.MaPhieu) AS SoPhieu
FROM DocGia dg
LEFT JOIN PhieuMuon pm ON pm.MaDG = dg.MaDG
GROUP BY dg.MaDG, dg.HoTen
ORDER BY SoPhieu DESC, dg.MaDG;
