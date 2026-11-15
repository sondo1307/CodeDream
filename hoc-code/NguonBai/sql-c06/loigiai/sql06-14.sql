SELECT DISTINCT s0.TacGia, dg.MaDG, dg.HoTen
FROM Sach s0, DocGia dg
WHERE s0.TacGia IS NOT NULL
  AND NOT EXISTS (
      SELECT 1 FROM Sach s
      WHERE s.TacGia = s0.TacGia
        AND NOT EXISTS (
            SELECT 1
            FROM PhieuMuon pm
            JOIN ChiTietMuon ct ON ct.MaPhieu = pm.MaPhieu
            WHERE pm.MaDG = dg.MaDG AND ct.MaSach = s.MaSach))
ORDER BY s0.TacGia, dg.MaDG;
