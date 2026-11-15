SELECT MaKH, MaThanhToan,
       DATE_FORMAT(NgayThanhToan, '%d/%m/%Y') AS NgayTT,
       SoTien
FROM ThanhToan
WHERE YEAR(NgayThanhToan) = 2024
ORDER BY NgayThanhToan, MaKH, MaThanhToan;
