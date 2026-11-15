-- Bước 1: lấy khung giờ từ báo cáo sự cố (đổi TIME thành DATETIME của ngày 12/11)
SET @C = (SELECT TIMESTAMP(NgayBC, GioKiemTraCuoi) FROM BaoCaoSuCo
          WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy');
SET @D = (SELECT TIMESTAMP(NgayBC, GioPhatHien) FROM BaoCaoSuCo
          WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy');
-- Bước 2: camera hành lang tầng 3
SELECT ThoiGian, DongPhucCLB, TIMESTAMPDIFF(MINUTE, @C, ThoiGian) AS SoPhut
FROM CameraGhiNhan
WHERE ViTri = 'Hanh lang tang 3'
  AND HanhDong = 'Ra khoi phong sach quy'
  AND DoiTuong = 'Hoc sinh'
  AND ThoiGian BETWEEN @C AND @D;
