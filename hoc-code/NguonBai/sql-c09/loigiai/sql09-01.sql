SELECT MaPhieu, NgayMuon, NgayTra,
       DATEDIFF(NgayTra, NgayMuon) AS SoNgayMuon
FROM PhieuMuon
WHERE NgayTra IS NOT NULL
ORDER BY MaPhieu;
