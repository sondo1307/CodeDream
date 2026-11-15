SELECT MaDG, MaPhieu, MaSach, HoTen, Lop
FROM PhieuMuonPhang
WHERE MaDG IN (
    SELECT MaDG
    FROM PhieuMuonPhang
    GROUP BY MaDG
    HAVING COUNT(DISTINCT HoTen) > 1 OR COUNT(DISTINCT Lop) > 1
)
ORDER BY MaDG, MaPhieu, MaSach;
