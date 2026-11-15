SELECT x.MaLop, x.MaHS, x.HoTen, x.DTB
FROM (SELECT hs.MaLop, hs.MaHS, hs.HoTen, ROUND(AVG(d.DiemSo), 2) AS DTB
      FROM HocSinh hs JOIN Diem d ON d.MaHS = hs.MaHS
      WHERE d.HocKy = 1
      GROUP BY hs.MaLop, hs.MaHS, hs.HoTen) x
WHERE (SELECT COUNT(*) FROM
        (SELECT hs.MaLop, ROUND(AVG(d.DiemSo), 2) AS DTB
         FROM HocSinh hs JOIN Diem d ON d.MaHS = hs.MaHS
         WHERE d.HocKy = 1
         GROUP BY hs.MaLop, hs.MaHS) y
       WHERE y.MaLop = x.MaLop AND y.DTB > x.DTB) < 2;
