SELECT tl.TenTL, x.MaDG, dg.HoTen, x.SoLuot
FROM (SELECT s.MaTL, pm.MaDG, COUNT(*) AS SoLuot
      FROM ChiTietMuon ct JOIN Sach s ON s.MaSach = ct.MaSach
      JOIN PhieuMuon pm ON pm.MaPhieu = ct.MaPhieu
      WHERE s.MaTL IS NOT NULL
      GROUP BY s.MaTL, pm.MaDG) x
JOIN TheLoai tl ON tl.MaTL = x.MaTL
JOIN DocGia dg ON dg.MaDG = x.MaDG
WHERE x.SoLuot = (SELECT MAX(y.SoLuot) FROM
                   (SELECT s.MaTL, COUNT(*) AS SoLuot
                    FROM ChiTietMuon ct JOIN Sach s ON s.MaSach = ct.MaSach
                    JOIN PhieuMuon pm ON pm.MaPhieu = ct.MaPhieu
                    GROUP BY s.MaTL, pm.MaDG) y
                  WHERE y.MaTL = x.MaTL)
ORDER BY x.MaTL, x.MaDG;
