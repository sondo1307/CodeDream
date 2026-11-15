SELECT s.MaSach, s.TenSach, ct.MaPhieu
FROM Sach s
LEFT JOIN ChiTietMuon ct ON s.MaSach = ct.MaSach;
