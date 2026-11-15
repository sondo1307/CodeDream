SELECT d.MaMon, d.MaHS, hs.HoTen, d.DiemSo
FROM Diem d
JOIN HocSinh hs ON hs.MaHS = d.MaHS
WHERE d.HocKy = 1
  AND d.DiemSo = (SELECT MAX(d2.DiemSo) FROM Diem d2
                  WHERE d2.MaMon = d.MaMon AND d2.HocKy = 1)
ORDER BY d.MaMon, d.MaHS;
