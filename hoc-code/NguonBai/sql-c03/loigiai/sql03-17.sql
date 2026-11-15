SELECT MaDH, MaKH, NgayDat, NgayCanGiao, NgayGiao, TrangThai
FROM DonHang
WHERE NgayDat >= '2025-01-01'
  AND TrangThai <> 'Da huy'
  AND (NgayGiao IS NULL OR NgayGiao > NgayCanGiao)
ORDER BY NgayDat ASC, MaDH ASC;
