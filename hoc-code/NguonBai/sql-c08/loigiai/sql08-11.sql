SELECT hs.MaHS, hs.HoTen,
       ROUND(AVG(d.DiemSo), 2) AS DiemTB,
       CASE
         WHEN AVG(d.DiemSo) IS NULL THEN 'Chua co diem'
         WHEN ROUND(AVG(d.DiemSo), 2) >= 8 THEN 'Gioi'
         WHEN ROUND(AVG(d.DiemSo), 2) >= 6.5 THEN 'Kha'
         WHEN ROUND(AVG(d.DiemSo), 2) >= 5 THEN 'Trung binh'
         ELSE 'Yeu'
       END AS XepLoai
FROM HocSinh hs
LEFT JOIN Diem d ON d.MaHS = hs.MaHS AND d.HocKy = 1
GROUP BY hs.MaHS, hs.HoTen
ORDER BY hs.MaHS;
