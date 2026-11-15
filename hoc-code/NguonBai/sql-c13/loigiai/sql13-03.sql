SELECT dg.MaDG, dg.HoTen, COUNT(*) AS SoPhieu
FROM DocGia dg JOIN PhieuMuon pm ON pm.MaDG = dg.MaDG
WHERE pm.NgayMuon >= '2025-09-01' AND pm.NgayMuon < '2025-10-01'
GROUP BY dg.MaDG, dg.HoTen
HAVING COUNT(*) = (SELECT MAX(t.SoPhieu)
                   FROM (SELECT COUNT(*) AS SoPhieu FROM PhieuMuon
                         WHERE NgayMuon >= '2025-09-01' AND NgayMuon < '2025-10-01'
                         GROUP BY MaDG) t)
ORDER BY dg.MaDG;
