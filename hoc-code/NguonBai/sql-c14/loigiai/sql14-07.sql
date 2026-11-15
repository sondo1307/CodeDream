SELECT MaDG, MaPhieu, NgayMuon,
       LEAD(NgayMuon) OVER (PARTITION BY MaDG ORDER BY NgayMuon, MaPhieu) AS NgayMuonKeTiep,
       DATEDIFF(LEAD(NgayMuon) OVER (PARTITION BY MaDG ORDER BY NgayMuon, MaPhieu), NgayMuon) AS SoNgayCho
FROM PhieuMuon
ORDER BY MaDG, NgayMuon, MaPhieu;
