SELECT TacGia,
       COUNT(*)        AS SoSach,
       MAX(NamXuatBan) AS NamMoiNhat
FROM Sach
WHERE NamXuatBan >= 2010
  AND TacGia IS NOT NULL
GROUP BY TacGia
HAVING COUNT(*) >= 2
ORDER BY SoSach DESC, TacGia;
