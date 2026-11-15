SELECT MaSach, TenSach, Gia
FROM Sach
WHERE Gia = (SELECT MAX(Gia) FROM Sach);
