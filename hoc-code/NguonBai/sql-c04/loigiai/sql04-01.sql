SELECT s.MaSach, s.TenSach, tl.TenTL
FROM Sach s
INNER JOIN TheLoai tl ON s.MaTL = tl.MaTL;
