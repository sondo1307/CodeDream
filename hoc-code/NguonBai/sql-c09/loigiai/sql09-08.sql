SELECT YEAR(NgayDat) AS Nam, MONTH(NgayDat) AS Thang,
       COUNT(*) AS SoDon
FROM DonHang
WHERE TrangThai <> 'Da huy'
GROUP BY YEAR(NgayDat), MONTH(NgayDat)
ORDER BY Nam, Thang;
