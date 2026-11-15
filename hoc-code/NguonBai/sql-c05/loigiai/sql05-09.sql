SELECT gv.MaGV, gv.HoTen
FROM GiaoVien gv
LEFT JOIN GiaoVien cd ON cd.MaToTruong = gv.MaGV
WHERE cd.MaGV IS NULL
ORDER BY gv.MaGV;
