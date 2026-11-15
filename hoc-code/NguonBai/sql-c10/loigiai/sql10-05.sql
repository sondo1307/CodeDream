SELECT MaHS, HoTen, Email
FROM HocSinh
WHERE Email NOT LIKE '%@gmail.com'
   OR Email IS NULL;
