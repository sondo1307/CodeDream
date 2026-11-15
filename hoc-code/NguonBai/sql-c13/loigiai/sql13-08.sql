SELECT kh.MaKH, kh.TenKH, kh.HanMucTinDung,
       mua.TongMua - COALESCE(tra.TongTra, 0) AS DuNo,
       ROUND((mua.TongMua - COALESCE(tra.TongTra, 0)) * 100 / NULLIF(kh.HanMucTinDung, 0), 2) AS PhanTram,
       CASE WHEN mua.TongMua - COALESCE(tra.TongTra, 0) > kh.HanMucTinDung THEN 'Vuot han muc' ELSE 'Trong han muc' END AS TinhTrang
FROM KhachHang kh
JOIN (SELECT dh.MaKH, SUM(ct.SoLuong * ct.DonGia) AS TongMua
      FROM DonHang dh JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
      WHERE dh.TrangThai = 'Da giao'
      GROUP BY dh.MaKH) mua ON mua.MaKH = kh.MaKH
LEFT JOIN (SELECT MaKH, SUM(SoTien) AS TongTra FROM ThanhToan GROUP BY MaKH) tra ON tra.MaKH = kh.MaKH
WHERE mua.TongMua - COALESCE(tra.TongTra, 0) > 0
ORDER BY DuNo DESC, kh.MaKH;
