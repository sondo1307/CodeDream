SELECT MaHS, HoTen,
       DATE_ADD(NgaySinh, INTERVAL
                TIMESTAMPDIFF(YEAR, NgaySinh, DATE_SUB(CURDATE(), INTERVAL 1 DAY)) + 1 YEAR) AS SinhNhatToi,
       DATEDIFF(DATE_ADD(NgaySinh, INTERVAL
                TIMESTAMPDIFF(YEAR, NgaySinh, DATE_SUB(CURDATE(), INTERVAL 1 DAY)) + 1 YEAR),
                CURDATE()) AS SoNgayNua
FROM HocSinh
ORDER BY SoNgayNua, MaHS;
