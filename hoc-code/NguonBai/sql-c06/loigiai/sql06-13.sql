SELECT dg.MaDG, dg.HoTen
FROM DocGia dg
WHERE NOT EXISTS (
    SELECT 1 FROM Sach s
    WHERE s.TacGia = 'Fujiko F. Fujio'
      AND NOT EXISTS (
          SELECT 1
          FROM PhieuMuon pm
          JOIN ChiTietMuon ct ON ct.MaPhieu = pm.MaPhieu
          WHERE pm.MaDG = dg.MaDG AND ct.MaSach = s.MaSach));
