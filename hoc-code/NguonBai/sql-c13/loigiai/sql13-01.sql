SELECT s.MaSach, s.TenSach, tl.TenTL, COUNT(ct.MaPhieu) AS SoLuot
FROM Sach s
LEFT JOIN TheLoai tl ON tl.MaTL = s.MaTL
LEFT JOIN ChiTietMuon ct ON ct.MaSach = s.MaSach
GROUP BY s.MaSach, s.TenSach, tl.TenTL
ORDER BY SoLuot DESC, s.MaSach;
