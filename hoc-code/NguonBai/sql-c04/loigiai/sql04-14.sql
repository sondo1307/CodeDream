SELECT dg.HoTen, dg.Lop, pm.MaPhieu, pm.NgayMuon, s.TenSach, tl.TenTL
FROM DocGia dg
INNER JOIN PhieuMuon pm ON dg.MaDG = pm.MaDG
INNER JOIN ChiTietMuon ct ON pm.MaPhieu = ct.MaPhieu
INNER JOIN Sach s ON ct.MaSach = s.MaSach
INNER JOIN TheLoai tl ON s.MaTL = tl.MaTL
WHERE (tl.TenTL = 'Thieu nhi' OR tl.TenTL = 'Khoa hoc')
  AND pm.NgayTra IS NULL
  AND pm.NgayMuon >= '2025-09-20'
ORDER BY pm.NgayMuon, pm.MaPhieu, s.TenSach, s.MaSach;
