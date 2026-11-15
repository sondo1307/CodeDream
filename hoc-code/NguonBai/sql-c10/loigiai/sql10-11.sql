SELECT Thang, COUNT(*) AS SoNguoi
FROM (
    SELECT MONTH(NgaySinh) AS Thang FROM GiaoVien
    UNION ALL
    SELECT MONTH(NgaySinh) FROM HocSinh
) AS t
GROUP BY Thang
HAVING COUNT(*) >= 2
ORDER BY SoNguoi DESC, Thang;
