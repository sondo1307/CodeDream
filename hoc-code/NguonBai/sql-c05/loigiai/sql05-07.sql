SELECT a.MaSach AS MaSach1, b.MaSach AS MaSach2, a.MaTL
FROM Sach a
JOIN Sach b ON a.MaTL = b.MaTL AND a.MaSach < b.MaSach
ORDER BY a.MaSach, b.MaSach;
