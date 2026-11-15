SELECT tl.TenTL, s.MaSach, s.TenSach, s.Gia
FROM Sach s JOIN TheLoai tl ON tl.MaTL = s.MaTL
WHERE s.Gia IS NOT NULL
  AND (SELECT COUNT(*) FROM Sach s2 WHERE s2.MaTL = s.MaTL AND s2.Gia > s.Gia) < 2
ORDER BY tl.MaTL, s.Gia DESC, s.MaSach;
