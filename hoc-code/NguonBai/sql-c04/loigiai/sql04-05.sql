SELECT s.MaSach, s.TenSach, tl.TenTL, s.Gia
FROM Sach s
INNER JOIN TheLoai tl ON s.MaTL = tl.MaTL
WHERE s.Gia > 100000;
