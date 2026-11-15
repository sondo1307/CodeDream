SELECT MaPhieu,
       DATEDIFF(NgayTra, NgayMuon) AS SoNgay,
       CASE WHEN DATEDIFF(NgayTra, NgayMuon) > 14 THEN 'Tre han'
            ELSE 'Dung han' END AS KetQua
FROM PhieuMuon
WHERE NgayTra IS NOT NULL
ORDER BY MaPhieu;
