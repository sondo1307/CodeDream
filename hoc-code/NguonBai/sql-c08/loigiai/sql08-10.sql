SELECT tl.MaTL, tl.TenTL,
       COUNT(s.MaSach) AS TongSach,
       SUM(CASE WHEN s.SoLuong > 0 THEN 1 ELSE 0 END) AS ConHang,
       SUM(CASE WHEN s.SoLuong = 0 THEN 1 ELSE 0 END) AS HetHang
FROM TheLoai tl
LEFT JOIN Sach s ON s.MaTL = tl.MaTL
GROUP BY tl.MaTL, tl.TenTL
ORDER BY tl.MaTL;
