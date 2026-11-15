WITH XepHang AS (
    SELECT d.MaMon, d.MaHS, d.DiemSo,
           RANK() OVER (PARTITION BY d.MaMon ORDER BY d.DiemSo DESC) AS Hang
    FROM Diem d
    WHERE d.HocKy = 1
)
SELECT x.MaMon, x.Hang, x.MaHS, hs.HoTen, x.DiemSo
FROM XepHang x
JOIN HocSinh hs ON hs.MaHS = x.MaHS
WHERE x.Hang <= 2
ORDER BY x.MaMon, x.Hang, x.MaHS;
