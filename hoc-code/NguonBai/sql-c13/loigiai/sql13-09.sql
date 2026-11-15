SELECT a.MaLop, a.MaHS, a.HoTen, a.DTB
FROM (SELECT hs.MaLop, hs.MaHS, hs.HoTen, ROUND(AVG(d.DiemSo), 2) AS DTB
      FROM HocSinh hs JOIN Diem d ON d.MaHS = hs.MaHS
      GROUP BY hs.MaHS, hs.MaLop, hs.HoTen) a
WHERE a.DTB = (SELECT MAX(b.DTB)
               FROM (SELECT h2.MaLop, ROUND(AVG(d2.DiemSo), 2) AS DTB
                     FROM HocSinh h2 JOIN Diem d2 ON d2.MaHS = h2.MaHS
                     GROUP BY h2.MaHS, h2.MaLop) b
               WHERE b.MaLop = a.MaLop);
