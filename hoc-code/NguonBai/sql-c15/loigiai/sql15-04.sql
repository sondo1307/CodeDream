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
SELECT h.MaHS, h.HoTen, h.Lop, t.TrangThai, t.NgayBaoMat
FROM TheThuVien t JOIN HocSinh h ON h.MaHS = t.MaHS
WHERE t.MaThe = @The;
