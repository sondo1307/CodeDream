WITH bc AS (
  SELECT TIMESTAMP(NgayBC, GioKiemTraCuoi) AS C, TIMESTAMP(NgayBC, GioPhatHien) AS D
  FROM BaoCaoSuCo WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy'
),
cam AS (
  SELECT c.ThoiGian AS T, c.DongPhucCLB AS CLB
  FROM CameraGhiNhan c JOIN bc ON c.ThoiGian BETWEEN bc.C AND bc.D
  WHERE c.ViTri = 'Hanh lang tang 3' AND c.HanhDong = 'Ra khoi phong sach quy' AND c.DoiTuong = 'Hoc sinh'
),
the_mat AS (
  SELECT n.MaThe
  FROM NhatKyRaVao n JOIN cam ON n.ThoiGianRa BETWEEN cam.T - INTERVAL 60 SECOND AND cam.T + INTERVAL 60 SECOND
  WHERE n.Cong = 'Phong sach quy'
),
t0 AS (
  SELECT MAX(m.ThoiGianMuon) AS T0 FROM MuonSach m JOIN the_mat ON m.MaThe = the_mat.MaThe
),
thu_pham AS (
  SELECT DISTINCT h.MaHS, h.HoTen
  FROM MuonSach m
  JOIN TheThuVien t ON t.MaThe = m.MaThe
  JOIN HocSinh h ON h.MaHS = t.MaHS
  JOIN t0 ON m.ThoiGianMuon > t0.T0 AND m.ThoiGianMuon <= t0.T0 + INTERVAL 15 MINUTE
  JOIN cam ON h.CauLacBo = cam.CLB
)
SELECT p.HoTen, n.Cong, n.ThoiGianVao, n.ThoiGianRa
FROM thu_pham p
JOIN TheThuVien t ON t.MaHS = p.MaHS
JOIN NhatKyRaVao n ON n.MaThe = t.MaThe
WHERE DATE(n.ThoiGianVao) = '2025-11-12';
