SELECT tl.MaTL, tl.TenTL, COUNT(*) AS SoSach
FROM Sach s
JOIN TheLoai tl ON s.MaTL = tl.MaTL
GROUP BY tl.MaTL, tl.TenTL
HAVING COUNT(*) > 2;
