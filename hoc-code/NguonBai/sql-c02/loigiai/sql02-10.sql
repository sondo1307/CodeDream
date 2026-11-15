CREATE TABLE SachSapHet (
    MaSach VARCHAR(10) PRIMARY KEY,
    TenSach VARCHAR(200),
    SoLuong INT
);
INSERT INTO SachSapHet (MaSach, TenSach, SoLuong)
SELECT MaSach, TenSach, SoLuong FROM Sach
WHERE SoLuong < 5 OR SoLuong IS NULL;
UPDATE Sach SET SoLuong = SoLuong + 10 WHERE SoLuong < 5;
UPDATE Sach SET SoLuong = 10 WHERE SoLuong IS NULL;
