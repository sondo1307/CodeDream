SELECT MaSach,
       COUNT(DISTINCT TenSach) AS SoTenSach,
       COUNT(DISTINCT TacGia) AS SoTacGia,
       CASE WHEN COUNT(DISTINCT TenSach) > 1 OR COUNT(DISTINCT TacGia) > 1
            THEN 'Vi pham' ELSE 'Dung' END AS KetLuan
FROM PhieuMuonPhang
GROUP BY MaSach
ORDER BY MaSach;
