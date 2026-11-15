SELECT MaSach,
       CONCAT(TenSach, ' (', IFNULL(TacGia, 'Khuyet danh'), ')') AS MoTa
FROM Sach
ORDER BY MaSach;
