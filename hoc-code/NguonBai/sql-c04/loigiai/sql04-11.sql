SELECT hs.MaHS, hs.HoTen, hs.MaLop, d.DiemSo
FROM HocSinh hs
INNER JOIN Diem d ON hs.MaHS = d.MaHS
INNER JOIN MonHoc mh ON d.MaMon = mh.MaMon
WHERE mh.TenMon = 'Vat ly' AND d.HocKy = 1 AND d.DiemSo >= 6.5
ORDER BY d.DiemSo DESC, hs.HoTen ASC, hs.MaHS ASC;
