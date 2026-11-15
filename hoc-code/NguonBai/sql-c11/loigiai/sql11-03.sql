SELECT COUNT(*) AS TongPhieu,
       SUM(CASE WHEN EXISTS (SELECT 1 FROM ChiTietMuon ct WHERE ct.MaPhieu = pm.MaPhieu) THEN 1 ELSE 0 END) AS PhieuCoSach,
       SUM(CASE WHEN NOT EXISTS (SELECT 1 FROM ChiTietMuon ct WHERE ct.MaPhieu = pm.MaPhieu) THEN 1 ELSE 0 END) AS PhieuRong,
       CASE WHEN SUM(CASE WHEN NOT EXISTS (SELECT 1 FROM ChiTietMuon ct WHERE ct.MaPhieu = pm.MaPhieu) THEN 1 ELSE 0 END) = 0
            THEN 'toan bo' ELSE 'ban phan' END AS ThamGia
FROM PhieuMuon pm;
