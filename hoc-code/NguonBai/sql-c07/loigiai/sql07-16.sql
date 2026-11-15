SELECT kh.MaKH, kh.TenKH,
       SUM(ct.SoLuong * ct.DonGia) AS TongMua,
       IFNULL((SELECT SUM(tt.SoTien)
               FROM ThanhToan tt
               WHERE tt.MaKH = kh.MaKH), 0) AS DaTra,
       SUM(ct.SoLuong * ct.DonGia)
         - IFNULL((SELECT SUM(tt.SoTien)
                   FROM ThanhToan tt
                   WHERE tt.MaKH = kh.MaKH), 0) AS ConNo
FROM KhachHang kh
JOIN DonHang dh        ON dh.MaKH = kh.MaKH
JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
WHERE dh.TrangThai = 'Da giao'
GROUP BY kh.MaKH, kh.TenKH
HAVING ConNo > 0
ORDER BY ConNo DESC, kh.MaKH;
