SELECT s.MaSach, s.TenSach, COUNT(*) AS SoLuot
FROM ChiTietMuon ct
JOIN Sach s ON s.MaSach = ct.MaSach
GROUP BY s.MaSach, s.TenSach
HAVING COUNT(*) = (SELECT COUNT(*)
                   FROM ChiTietMuon
                   GROUP BY MaSach
                   ORDER BY COUNT(*) DESC
                   LIMIT 1)
ORDER BY s.MaSach;
