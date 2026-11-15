SELECT MaSach, TenSach, MaTL
FROM Sach
WHERE MaTL IN (SELECT MaTL FROM Sach WHERE TenSach = 'Tay Du Ky')
  AND TenSach <> 'Tay Du Ky';
