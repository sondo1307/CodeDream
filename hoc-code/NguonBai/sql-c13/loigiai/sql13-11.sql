SELECT hs.MaLop, hs.MaHS, hs.HoTen, d.DiemSo,
       (SELECT ROUND(AVG(d2.DiemSo), 2) FROM Diem d2 JOIN HocSinh h2 ON h2.MaHS = d2.MaHS
        WHERE h2.MaLop = hs.MaLop AND d2.MaMon = 'TOAN' AND d2.HocKy = 1) AS DTBLop
FROM HocSinh hs JOIN Diem d ON d.MaHS = hs.MaHS
WHERE d.MaMon = 'TOAN' AND d.HocKy = 1
  AND d.DiemSo > (SELECT AVG(d2.DiemSo) FROM Diem d2 JOIN HocSinh h2 ON h2.MaHS = d2.MaHS
                  WHERE h2.MaLop = hs.MaLop AND d2.MaMon = 'TOAN' AND d2.HocKy = 1)
ORDER BY hs.MaLop, d.DiemSo DESC, hs.MaHS;
