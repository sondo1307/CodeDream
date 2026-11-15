SET @C = (SELECT TIMESTAMP(NgayBC, GioKiemTraCuoi) FROM BaoCaoSuCo
          WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy');
SET @D = (SELECT TIMESTAMP(NgayBC, GioPhatHien) FROM BaoCaoSuCo
          WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy');
SET @T = (SELECT ThoiGian FROM CameraGhiNhan
          WHERE ViTri = 'Hanh lang tang 3' AND HanhDong = 'Ra khoi phong sach quy'
            AND DoiTuong = 'Hoc sinh' AND ThoiGian BETWEEN @C AND @D);
SET @The = (SELECT MaThe FROM NhatKyRaVao
            WHERE Cong = 'Phong sach quy'
              AND ThoiGianRa BETWEEN @T - INTERVAL 60 SECOND AND @T + INTERVAL 60 SECOND);
-- Lần cuối cùng tấm thẻ được dùng để mượn sách ở quầy
SELECT MaThe, MAX(ThoiGianMuon) AS T0, MAX(ThoiGianMuon) + INTERVAL 15 MINUTE AS QuayLai
FROM MuonSach
WHERE MaThe = @The
GROUP BY MaThe;
