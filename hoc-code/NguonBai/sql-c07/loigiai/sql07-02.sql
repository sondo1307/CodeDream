SELECT COUNT(*)               AS SoDauSach,
       COUNT(TacGia)          AS SoSachCoTacGia,
       COUNT(DISTINCT TacGia) AS SoTacGia
FROM Sach;
