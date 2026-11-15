SELECT COUNT(*)              AS SoDauSach,
       SUM(SoLuong)          AS TongSoCuon,
       MIN(Gia)              AS GiaThapNhat,
       MAX(Gia)              AS GiaCaoNhat,
       ROUND(AVG(Gia), 2)    AS GiaTrungBinh
FROM Sach;
