SELECT MaSach, TenSach, Gia, 'Re' AS Nhom
FROM Sach
WHERE Gia < 50000
UNION
SELECT MaSach, TenSach, Gia, 'Dat'
FROM Sach
WHERE Gia >= 100000;
