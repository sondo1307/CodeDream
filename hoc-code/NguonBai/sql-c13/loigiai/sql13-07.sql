SELECT kh.MaKH, kh.TenKH, MAX(dh.NgayDat) AS DonGanNhat
FROM KhachHang kh
JOIN DonHang dh ON dh.MaKH = kh.MaKH
WHERE dh.TrangThai <> 'Da huy'
GROUP BY kh.MaKH, kh.TenKH
HAVING MAX(dh.NgayDat) < '2025-01-01'
ORDER BY DonGanNhat DESC, kh.MaKH;
