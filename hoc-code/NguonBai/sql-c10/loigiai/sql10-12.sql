SELECT k.MaKH, k.TenKH, t.ConNo
FROM (
    SELECT MaKH, SUM(SoTien) AS ConNo
    FROM (
        SELECT d.MaKH, ct.SoLuong * ct.DonGia AS SoTien
        FROM DonHang d
        JOIN ChiTietDonHang ct ON ct.MaDH = d.MaDH
        WHERE d.TrangThai = 'Da giao'
        UNION ALL
        SELECT MaKH, -SoTien
        FROM ThanhToan
    ) AS ps
    GROUP BY MaKH
) AS t
JOIN KhachHang k ON k.MaKH = t.MaKH
WHERE t.ConNo <> 0
ORDER BY t.ConNo DESC, k.MaKH;
