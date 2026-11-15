SELECT s.MaSach, s.TenSach, s.TacGia
FROM Sach s
LEFT JOIN ChiTietMuon ct ON s.MaSach = ct.MaSach
WHERE ct.MaSach IS NULL
ORDER BY s.MaSach;
