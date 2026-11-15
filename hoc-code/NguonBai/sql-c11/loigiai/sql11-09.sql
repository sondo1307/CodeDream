SELECT 'phieu' AS Phia, MIN(n) AS NhoNhat, MAX(n) AS LonNhat, CONCAT(MIN(n), '..', MAX(n)) AS KyHieu
FROM (
    SELECT pm.MaPhieu, COUNT(ct.MaSach) AS n
    FROM PhieuMuon pm
    LEFT JOIN ChiTietMuon ct ON ct.MaPhieu = pm.MaPhieu
    GROUP BY pm.MaPhieu
) a
UNION ALL
SELECT 'sach', MIN(n), MAX(n), CONCAT(MIN(n), '..', MAX(n))
FROM (
    SELECT s.MaSach, COUNT(ct.MaPhieu) AS n
    FROM Sach s
    LEFT JOIN ChiTietMuon ct ON ct.MaSach = s.MaSach
    GROUP BY s.MaSach
) b
ORDER BY Phia;
