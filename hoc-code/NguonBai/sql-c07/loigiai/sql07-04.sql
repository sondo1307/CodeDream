SELECT MaVP,
       COUNT(*)     AS SoNhanVien,
       COUNT(Email) AS SoCoEmail,
       SUM(Luong)   AS TongLuong
FROM NhanVien
GROUP BY MaVP
ORDER BY MaVP;
