SELECT dg.MaDG, dg.HoTen
FROM DocGia dg
LEFT JOIN PhieuMuon pm
       ON pm.MaDG = dg.MaDG
      AND pm.NgayMuon >= '2025-09-15'
WHERE pm.MaPhieu IS NULL
ORDER BY dg.MaDG;
