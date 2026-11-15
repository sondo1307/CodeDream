SELECT tl.MaTL, tl.TenTL, COUNT(ct.MaPhieu) AS SoLuot
FROM TheLoai tl
LEFT JOIN Sach s ON s.MaTL = tl.MaTL
LEFT JOIN ChiTietMuon ct ON ct.MaSach = s.MaSach
GROUP BY tl.MaTL, tl.TenTL
HAVING COUNT(ct.MaPhieu) > (
  SELECT COUNT(ct2.MaPhieu) / (SELECT COUNT(*) FROM TheLoai)
  FROM ChiTietMuon ct2 JOIN Sach s2 ON s2.MaSach = ct2.MaSach
  WHERE s2.MaTL IS NOT NULL
)
ORDER BY SoLuot DESC, tl.MaTL;
