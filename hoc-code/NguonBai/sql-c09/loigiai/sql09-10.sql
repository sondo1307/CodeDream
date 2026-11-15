SELECT MaHS, HoTen,
       DATE_FORMAT(NgaySinh, '%d/%m/%Y') AS NgaySinhVN,
       CASE WHEN DAY(NgaySinh) < DAY(CURDATE()) THEN 'Da qua'
            WHEN DAY(NgaySinh) = DAY(CURDATE()) THEN 'Hom nay'
            ELSE 'Sap toi' END AS TinhTrang
FROM HocSinh
WHERE MONTH(NgaySinh) = MONTH(CURDATE())
ORDER BY DAY(NgaySinh), MaHS;
