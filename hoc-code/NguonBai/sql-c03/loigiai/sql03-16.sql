SELECT MaSach, TenSach, Gia, SoLuong
FROM Sach
WHERE NOT (Gia <= 100000 AND SoLuong >= 5)
   OR Gia IS NULL
   OR SoLuong IS NULL;
