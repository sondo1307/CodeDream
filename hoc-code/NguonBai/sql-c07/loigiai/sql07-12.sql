SELECT m.MaMon, m.TenMon,
       COUNT(d.DiemSo)         AS SoDiem,
       ROUND(AVG(d.DiemSo), 2) AS DiemTB,
       MAX(d.DiemSo)           AS DiemCaoNhat
FROM MonHoc m
LEFT JOIN Diem d ON d.MaMon = m.MaMon AND d.HocKy = 1
GROUP BY m.MaMon, m.TenMon
ORDER BY m.MaMon;
