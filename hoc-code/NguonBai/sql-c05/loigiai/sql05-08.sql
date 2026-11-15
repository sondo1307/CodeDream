SELECT a.MaLop, a.MaHS AS MaHS1, a.HoTen AS HoTen1, b.MaHS AS MaHS2, b.HoTen AS HoTen2
FROM HocSinh a
JOIN HocSinh b ON a.MaLop = b.MaLop AND a.MaHS < b.MaHS
ORDER BY a.MaLop, a.MaHS, b.MaHS;
