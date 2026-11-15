SELECT s.MaSach, s.TenSach, s.Gia
FROM Sach s
INNER JOIN TheLoai tl ON s.MaTL = tl.MaTL
WHERE tl.TenTL = 'Khoa hoc'
ORDER BY s.Gia ASC, s.TenSach ASC, s.MaSach ASC;
