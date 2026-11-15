SELECT tl.MaTL, tl.TenTL, s.MaSach, s.TenSach
FROM Sach s
RIGHT JOIN TheLoai tl ON s.MaTL = tl.MaTL;
