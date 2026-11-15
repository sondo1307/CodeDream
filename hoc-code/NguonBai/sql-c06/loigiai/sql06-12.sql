SELECT l.MaLop, l.Khoi
FROM Lop l
WHERE EXISTS (SELECT 1 FROM HocSinh hs WHERE hs.MaLop = l.MaLop)
  AND NOT EXISTS (SELECT 1 FROM HocSinh hs
                  WHERE hs.MaLop = l.MaLop
                    AND NOT EXISTS (SELECT 1 FROM Diem d WHERE d.MaHS = hs.MaHS));
