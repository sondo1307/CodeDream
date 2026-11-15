SELECT COUNT(*) AS SoDocGia,
       SUM(CASE WHEN SoPhieu > 0 THEN 1 ELSE 0 END) AS SoDocGiaDaMuon,
       MIN(SoPhieu) AS MinPhieu,
       MAX(SoPhieu) AS MaxPhieu
FROM (
    SELECT dg.MaDG, COUNT(pm.MaPhieu) AS SoPhieu
    FROM DocGia dg
    LEFT JOIN PhieuMuon pm ON pm.MaDG = dg.MaDG
    GROUP BY dg.MaDG
) t;
