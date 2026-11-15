import sys, os
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'tools'))
from chay_sql import chay
B = [
 ("B1 bao cao", "SELECT MaSach, GioKiemTraCuoi, GioPhatHien, MoTa FROM BaoCaoSuCo WHERE NgayBC='2025-11-12' AND ViTri='Phong sach quy'"),
 ("B2 camera", """SELECT c.ThoiGian, c.DoiTuong, c.DongPhucCLB, c.MoTa FROM CameraGhiNhan c JOIN BaoCaoSuCo b
   ON b.NgayBC='2025-11-12' AND b.ViTri='Phong sach quy'
   WHERE c.ViTri='Hanh lang tang 3' AND c.HanhDong='Ra khoi phong sach quy' AND c.DoiTuong='Hoc sinh'
   AND c.ThoiGian BETWEEN TIMESTAMP(b.NgayBC,b.GioKiemTraCuoi) AND TIMESTAMP(b.NgayBC,b.GioPhatHien)"""),
 ("B2' camera tat ca HanhDong ra khoi phong sach quy trong khung", """SELECT c.ThoiGian, c.DoiTuong FROM CameraGhiNhan c JOIN BaoCaoSuCo b
   ON b.NgayBC='2025-11-12' AND b.ViTri='Phong sach quy'
   WHERE c.ViTri='Hanh lang tang 3' AND c.HanhDong='Ra khoi phong sach quy'
   AND c.ThoiGian BETWEEN TIMESTAMP(b.NgayBC,b.GioKiemTraCuoi) AND TIMESTAMP(b.NgayBC,b.GioPhatHien)"""),
 ("B3 quet the phong sach quy trong khung", """SELECT n.* FROM NhatKyRaVao n JOIN BaoCaoSuCo b ON b.NgayBC='2025-11-12' AND b.ViTri='Phong sach quy'
   WHERE n.Cong='Phong sach quy' AND (n.ThoiGianVao BETWEEN TIMESTAMP(b.NgayBC,b.GioKiemTraCuoi) AND TIMESTAMP(b.NgayBC,b.GioPhatHien)
   OR n.ThoiGianRa BETWEEN TIMESTAMP(b.NgayBC,b.GioKiemTraCuoi) AND TIMESTAMP(b.NgayBC,b.GioPhatHien))"""),
 ("B3 the khop camera +-60s", """SELECT n.MaThe, n.ThoiGianVao, n.ThoiGianRa FROM NhatKyRaVao n, CameraGhiNhan c
   WHERE c.ViTri='Hanh lang tang 3' AND c.HanhDong='Ra khoi phong sach quy' AND c.DoiTuong='Hoc sinh' AND DATE(c.ThoiGian)='2025-11-12'
   AND n.Cong='Phong sach quy' AND ABS(TIMESTAMPDIFF(SECOND, n.ThoiGianRa, c.ThoiGian)) <= 60"""),
 ("B4 chu the", """SELECT t.MaThe, t.TrangThai, t.NgayBaoMat, h.MaHS, h.HoTen, h.Lop, h.CauLacBo FROM TheThuVien t JOIN HocSinh h USING(MaHS)
   WHERE t.MaThe = (SELECT n.MaThe FROM NhatKyRaVao n WHERE n.Cong='Phong sach quy' AND n.ThoiGianVao BETWEEN '2025-11-12 15:00' AND '2025-11-12 17:30' AND n.ThoiGianRa IS NOT NULL AND n.ThoiGianVao>'2025-11-12 15:40' AND n.ThoiGianRa<'2025-11-12 17:00')"""),
 ("B4b loi khai chu the + cac the", """SELECT l.NoiDung FROM LoiKhai l WHERE l.MaHS=(SELECT MaHS FROM TheThuVien WHERE TrangThai='Bao mat' AND MaThe IN (SELECT MaThe FROM NhatKyRaVao WHERE DATE(ThoiGianVao)='2025-11-12' AND Cong='Phong sach quy'))"""),
]
FULL = """WITH bc AS (SELECT * FROM BaoCaoSuCo WHERE NgayBC='2025-11-12' AND ViTri='Phong sach quy'),
cam AS (SELECT c.ThoiGian, c.DongPhucCLB FROM CameraGhiNhan c, bc WHERE c.ViTri='Hanh lang tang 3' AND c.HanhDong='Ra khoi phong sach quy'
        AND c.DoiTuong='Hoc sinh' AND c.ThoiGian BETWEEN TIMESTAMP(bc.NgayBC, bc.GioKiemTraCuoi) AND TIMESTAMP(bc.NgayBC, bc.GioPhatHien)),
the_ AS (SELECT n.MaThe FROM NhatKyRaVao n, cam WHERE n.Cong='Phong sach quy' AND ABS(TIMESTAMPDIFF(SECOND, n.ThoiGianRa, cam.ThoiGian)) <= 60),
t0 AS (SELECT MAX(m.ThoiGianMuon) T0 FROM MuonSach m JOIN the_ ON m.MaThe=the_.MaThe)
SELECT h.MaHS, h.HoTen, h.Lop, m.ThoiGianMuon FROM MuonSach m JOIN TheThuVien t ON t.MaThe=m.MaThe JOIN HocSinh h ON h.MaHS=t.MaHS, t0, cam
WHERE m.ThoiGianMuon > t0.T0 AND m.ThoiGianMuon <= t0.T0 + INTERVAL 15 MINUTE AND h.CauLacBo = cam.DongPhucCLB"""
STEP5 = """SELECT m.ThoiGianMuon, m.MaSach FROM MuonSach m WHERE m.MaThe=(SELECT MaThe FROM TheThuVien WHERE TrangThai='Bao mat' AND MaThe IN (SELECT MaThe FROM NhatKyRaVao WHERE DATE(ThoiGianVao)='2025-11-12' AND Cong='Phong sach quy')) ORDER BY m.ThoiGianMuon DESC LIMIT 1"""
STEP6ALL = """SELECT h.HoTen, h.CauLacBo, m.ThoiGianMuon FROM MuonSach m JOIN TheThuVien t USING(MaThe) JOIN HocSinh h USING(MaHS)
 WHERE m.ThoiGianMuon BETWEEN (SELECT MAX(ThoiGianMuon) FROM MuonSach WHERE MaThe=(SELECT MaThe FROM TheThuVien WHERE TrangThai='Bao mat' AND MaThe IN (SELECT MaThe FROM NhatKyRaVao WHERE DATE(ThoiGianVao)='2025-11-12' AND Cong='Phong sach quy'))) - INTERVAL 30 MINUTE
 AND (SELECT MAX(ThoiGianMuon) FROM MuonSach WHERE MaThe=(SELECT MaThe FROM TheThuVien WHERE TrangThai='Bao mat' AND MaThe IN (SELECT MaThe FROM NhatKyRaVao WHERE DATE(ThoiGianVao)='2025-11-12' AND Cong='Phong sach quy'))) + INTERVAL 30 MINUTE ORDER BY m.ThoiGianMuon"""
STEP7 = """SELECT l.NoiDung, n.Cong, n.ThoiGianVao, n.ThoiGianRa FROM ({FULL}) tp JOIN LoiKhai l ON l.MaHS=tp.MaHS
 JOIN TheThuVien t ON t.MaHS=tp.MaHS JOIN NhatKyRaVao n ON n.MaThe=t.MaThe AND DATE(n.ThoiGianVao)='2025-11-12'"""
for ten in sys.argv[1:]:
    print('=========', ten)
    for n, s in B: print('--', n); print(chay(ten, s))
    print('-- B5 T0'); print(chay(ten, STEP5))
    print('-- B6 quanh T0 +-30'); print(chay(ten, STEP6ALL))
    print('-- FULL'); print(chay(ten, FULL))
    print('-- B7'); print(chay(ten, STEP7.format(FULL=FULL)))
