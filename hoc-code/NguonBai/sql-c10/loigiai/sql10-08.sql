SELECT t.MaPhieu, dg.HoTen, pm.NgayMuon, t.SoCuon
FROM (
    SELECT MaPhieu, COUNT(*) AS SoCuon
    FROM ChiTietMuon
    GROUP BY MaPhieu
) AS t
JOIN PhieuMuon pm ON pm.MaPhieu = t.MaPhieu
JOIN DocGia dg ON dg.MaDG = pm.MaDG
WHERE t.SoCuon >= 2
ORDER BY t.SoCuon DESC, t.MaPhieu;
