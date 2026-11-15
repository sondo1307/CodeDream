SELECT hs.MaHS, hs.HoTen,
       COUNT(*)                AS SoMon,
       ROUND(AVG(d.DiemSo), 2) AS DiemTB
FROM HocSinh hs
JOIN Diem d ON d.MaHS = hs.MaHS
WHERE d.HocKy = 1
GROUP BY hs.MaHS, hs.HoTen
HAVING COUNT(*) >= 3 AND AVG(d.DiemSo) >= 7
ORDER BY DiemTB DESC, hs.MaHS;
