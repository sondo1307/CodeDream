SELECT DISTINCT a.MaPhieu, b.MaSach
FROM (SELECT DISTINCT MaPhieu, NgayMuon, MaDG FROM PhieuMuonPhang) AS a
JOIN (SELECT DISTINCT MaDG, MaSach FROM PhieuMuonPhang) AS b ON a.MaDG = b.MaDG
WHERE NOT EXISTS (
    SELECT 1 FROM PhieuMuonPhang g
    WHERE g.MaPhieu = a.MaPhieu AND g.MaSach = b.MaSach
)
ORDER BY a.MaPhieu, b.MaSach;
