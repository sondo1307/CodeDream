SELECT MaSach, TenSach,
       CASE
         WHEN Gia IS NULL THEN 'Chua co gia'
         WHEN Gia >= 100000 THEN 'Dat'
         WHEN Gia >= 50000 THEN 'Vua'
         ELSE 'Re'
       END AS PhanLoaiGia,
       CASE
         WHEN SoLuong IS NULL THEN 'Chua kiem kho'
         WHEN SoLuong > 0 THEN 'Con hang'
         ELSE 'Het hang'
       END AS TinhTrang
FROM Sach
ORDER BY MaSach;
