SELECT YEAR(NgayMuon) AS Nam, MONTH(NgayMuon) AS Thang,
       COUNT(*) AS SoPhieu,
       SUM(CASE WHEN DATEDIFF(IFNULL(NgayTra, CURDATE()), NgayMuon) > 14
                THEN 1 ELSE 0 END) AS SoTre,
       ROUND(100 * SUM(CASE WHEN DATEDIFF(IFNULL(NgayTra, CURDATE()), NgayMuon) > 14
                            THEN 1 ELSE 0 END) / COUNT(*), 1) AS TyLe
FROM PhieuMuon
GROUP BY YEAR(NgayMuon), MONTH(NgayMuon)
HAVING SoTre > 0
ORDER BY Nam, Thang;
