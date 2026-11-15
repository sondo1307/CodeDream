SELECT pm.MaPhieu, dg.HoTen, pm.NgayMuon
FROM PhieuMuon pm
INNER JOIN DocGia dg ON pm.MaDG = dg.MaDG;
