SELECT m.MaMon, m.TenMon,
       COUNT(d.MaHS) AS SoHS,
       ROUND(AVG(d.DiemSo), 2) AS DTB,
       SUM(CASE WHEN d.DiemSo >= 8 THEN 1 ELSE 0 END) AS SoGioi
FROM MonHoc m
LEFT JOIN Diem d ON d.MaMon = m.MaMon AND d.HocKy = 1
GROUP BY m.MaMon, m.TenMon
ORDER BY m.MaMon;
