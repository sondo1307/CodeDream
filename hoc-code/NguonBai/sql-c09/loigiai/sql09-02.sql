SELECT MaPhieu, NgayMuon,
       DATE_ADD(NgayMuon, INTERVAL 14 DAY) AS HanTra
FROM PhieuMuon
ORDER BY MaPhieu;
