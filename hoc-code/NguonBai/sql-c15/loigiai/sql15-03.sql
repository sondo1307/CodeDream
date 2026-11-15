SET @C = (SELECT TIMESTAMP(NgayBC, GioKiemTraCuoi) FROM BaoCaoSuCo
          WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy');
SET @D = (SELECT TIMESTAMP(NgayBC, GioPhatHien) FROM BaoCaoSuCo
          WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy');
-- Giờ T học sinh bị camera ghi lại khi ra khỏi phòng sách quý
SET @T = (SELECT ThoiGian FROM CameraGhiNhan
          WHERE ViTri = 'Hanh lang tang 3' AND HanhDong = 'Ra khoi phong sach quy'
            AND DoiTuong = 'Hoc sinh' AND ThoiGian BETWEEN @C AND @D);
-- Lượt quẹt thẻ ra khỏi phòng sách quý lệch không quá 60 giây so với T
SELECT MaThe, ThoiGianVao, ThoiGianRa
FROM NhatKyRaVao
WHERE Cong = 'Phong sach quy'
  AND ThoiGianRa BETWEEN @T - INTERVAL 60 SECOND AND @T + INTERVAL 60 SECOND;
