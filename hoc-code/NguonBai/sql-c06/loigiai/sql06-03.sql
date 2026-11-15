SELECT MaSach, TenSach, SoLuong
FROM Sach
WHERE SoLuong > (SELECT SoLuong FROM Sach WHERE MaSach = 'S01');
