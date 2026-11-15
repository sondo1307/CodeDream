SELECT gv.MaGV, gv.HoTen,
       COUNT(DISTINCT l.MaLop) AS SoLop,
       COUNT(hs.MaHS)          AS SoHocSinh
FROM GiaoVien gv
JOIN Lop l            ON l.MaGVCN = gv.MaGV
LEFT JOIN HocSinh hs  ON hs.MaLop = l.MaLop
GROUP BY gv.MaGV, gv.HoTen
ORDER BY gv.MaGV;
