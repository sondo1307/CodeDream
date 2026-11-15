SELECT COUNT(*) AS TongSoDong,
       COUNT(DISTINCT MaPhieu) AS SoMaPhieu,
       COUNT(DISTINCT MaPhieu, MaSach) AS SoCapPhieuSach,
       COUNT(DISTINCT MaDG, MaSach) AS SoCapDocGiaSach
FROM PhieuMuonPhang;
