SELECT dg.MaDG, dg.HoTen, pm.MaPhieu
FROM DocGia dg
LEFT JOIN PhieuMuon pm ON dg.MaDG = pm.MaDG;
