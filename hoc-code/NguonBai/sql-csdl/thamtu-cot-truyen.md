# Thám tử SQL — "Vụ mất sách quý ở thư viện trường"

Cốt truyện **tự sáng tác** (không dựa trên SQL Murder Mystery của Knight Lab: khác bối cảnh, bảng, manh mối).
Dữ liệu: `thamtu.sql` (công khai), `thamtu_an1.sql`, `thamtu_an2.sql` (ẩn) — sinh bởi `sinh/thamtu.py`
(seed 1211 / 2 / 4). Cả 3 bản **cùng lược đồ, cùng chuỗi manh mối**, nhưng khác tên, giờ, sách bị mất,
thẻ, câu lạc bộ, chủ thẻ và thủ phạm → học viên không thể "chép đáp án".

## Những gì đề bài được phép nêu (giống nhau ở mọi bản)

- Vụ việc xảy ra **ngày 2025-11-12**, báo cáo sự cố có `ViTri = 'Phong sach quy'`.
- Camera của **'Hanh lang tang 3'** quay cửa phòng sách quý.
- Đồng hồ camera và máy quét thẻ **lệch nhau tối đa 60 giây**.
- Người mất thẻ quay lại quầy sau **15 phút** (cũng có trong lời khai).
- Mọi chi tiết khác (giờ, tên, CLB, mã thẻ…) phải **truy vấn ra**, không được ghi trong đề.

## Câu chuyện (đọc cho học viên)

> Chiều 12/11/2025, thủ thư trường phát hiện một cuốn sách quý trong **Phòng sách quý** đã biến mất.
> Phòng này chỉ mở được bằng cách quẹt thẻ thư viện (giáo viên dùng chìa khoá). Hiệu trưởng giao cho em —
> thám tử SQL của trường — cơ sở dữ liệu của thư viện: học sinh, thẻ thư viện, sách, lượt mượn,
> nhật ký quẹt thẻ, camera hành lang, báo cáo sự cố và lời khai. Hãy tìm ra thủ phạm!
> Bắt đầu từ báo cáo sự cố ngày 2025-11-12 tại 'Phong sach quy'.

## Chuỗi manh mối (7 bước — mỗi bước 1 truy vấn)

### B1. Đọc báo cáo sự cố → khung giờ
```sql
SELECT MaSach, GioKiemTraCuoi, GioPhatHien, MoTa
FROM BaoCaoSuCo
WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy';
```
Kết quả 1 dòng: sách bị mất, giờ thủ thư kiểm tra lần cuối (C) và giờ phát hiện mất (D).
Bẫy: cùng ngày có báo cáo ở 'Phong doc'; 'Phong sach quy' có báo cáo ở ngày khác (2025-11-11, và ngẫu nhiên tháng 10).

### B2. Camera hành lang tầng 3 trong khung [C, D] → giờ T và đồng phục CLB
```sql
SELECT ThoiGian, DoiTuong, DongPhucCLB, MoTa
FROM CameraGhiNhan
WHERE ViTri = 'Hanh lang tang 3' AND HanhDong = 'Ra khoi phong sach quy'
  AND ThoiGian BETWEEN '2025-11-12 <C>' AND '2025-11-12 <D>';
```
Ra **2 dòng**: một **Giao vien** (không có thẻ, mở bằng chìa → loại) và một **Hoc sinh** mặc đồng phục CLB X
lúc T. Thêm `AND DoiTuong = 'Hoc sinh'` thì còn đúng 1 dòng.
Bẫy: thủ thư ra lúc C−2 phút (ngay trước khung); HS tình nguyện ra lúc 09:45:20 và D+30 phút (ngoài khung);
HS ra khỏi phòng sách quý những ngày khác; HS cùng CLB X đi ngang 'Hanh lang tang 2' lúc ≈T.

### B3. Nhật ký quẹt thẻ cửa phòng sách quý khớp giờ T (±60 giây) → mã thẻ
```sql
SELECT MaThe, ThoiGianVao, ThoiGianRa
FROM NhatKyRaVao
WHERE Cong = 'Phong sach quy'
  AND ThoiGianRa BETWEEN '2025-11-12 <T>' - INTERVAL 60 SECOND AND '2025-11-12 <T>' + INTERVAL 60 SECOND;
```
Ra đúng 1 thẻ. (Trong khung [C, D] ở cửa 'Phong sach quy' cũng chỉ có đúng thẻ này.)
Bẫy: thẻ quẹt 'Phong sach quy' vào/ra trước C (một lượt `ThoiGianRa` NULL — quên quẹt khi ra), sau D, 09:10–09:45;
cùng giờ T±30s ở cổng khác ('Phong doc', 'Cong sau', 'Cong chinh'); cùng giờ T ở phòng sách quý các ngày 11/11, 10/11, 05/11.

### B4. Thẻ đó của ai? → **thẻ đã báo mất!**
```sql
SELECT t.MaThe, t.TrangThai, t.NgayBaoMat, h.MaHS, h.HoTen, h.Lop, h.CauLacBo
FROM TheThuVien t JOIN HocSinh h ON h.MaHS = t.MaHS
WHERE t.MaThe = '<the>';
```
`TrangThai = 'Bao mat'`, `NgayBaoMat` = ngày L. Chủ thẻ **không** thuộc CLB X và đã có thẻ mới
(chủ thẻ có 2 dòng trong TheThuVien). Thẻ mới chỉ quẹt cổng chính buổi sáng 12/11 → chủ thẻ vô can.

### B5. Lời khai của chủ thẻ + lần cuối dùng thẻ → thời điểm T0
```sql
SELECT NoiDung FROM LoiKhai WHERE MaHS = <chu the>;
SELECT ThoiGianMuon FROM MuonSach WHERE MaThe = '<the>' ORDER BY ThoiGianMuon DESC LIMIT 1;
```
Lời khai: lần cuối dùng thẻ là lúc mượn sách ở quầy, để quên thẻ trên quầy, 15 phút sau quay lại thì mất.
Lượt mượn cuối của thẻ mất = T0 (ngày L).

### B6. Ai mượn sách ở quầy trong 15 phút sau T0 và thuộc CLB X? → **thủ phạm**
```sql
SELECT h.MaHS, h.HoTen, h.Lop, m.ThoiGianMuon
FROM MuonSach m JOIN TheThuVien t ON t.MaThe = m.MaThe JOIN HocSinh h ON h.MaHS = t.MaHS
WHERE m.ThoiGianMuon > '<T0>' AND m.ThoiGianMuon <= '<T0>' + INTERVAL 15 MINUTE
  AND h.CauLacBo = '<CLB X>';
```
Ra đúng 1 học sinh.
Bẫy: một HS **khác CLB** mượn trong 15 phút; HS **cùng CLB X** mượn 2–9 phút **trước** T0 và 16–25 phút **sau** T0;
HS cùng CLB X mượn đúng khung giờ đó nhưng **ngày hôm trước**.

### B7. Xác minh: lời khai thủ phạm mâu thuẫn với nhật ký cổng
```sql
SELECT l.NoiDung, n.Cong, n.ThoiGianVao, n.ThoiGianRa
FROM LoiKhai l JOIN TheThuVien t ON t.MaHS = l.MaHS
JOIN NhatKyRaVao n ON n.MaThe = t.MaThe AND DATE(n.ThoiGianVao) = '2025-11-12'
WHERE l.MaHS = <thu pham>;
```
Thủ phạm khai "chiều 12/11 em nghỉ học ở nhà", nhưng thẻ của chính em quẹt **'Cong chinh'** vào lúc ~13:xx
và ra sau T vài phút. → Kết luận: **HoTen của thủ phạm**.

### Lời giải một câu (chạy đúng trên cả 3 bản — dùng để chấm bài "tìm thủ phạm")
```sql
WITH bc AS (SELECT * FROM BaoCaoSuCo WHERE NgayBC = '2025-11-12' AND ViTri = 'Phong sach quy'),
cam AS (SELECT c.ThoiGian, c.DongPhucCLB FROM CameraGhiNhan c, bc
        WHERE c.ViTri = 'Hanh lang tang 3' AND c.HanhDong = 'Ra khoi phong sach quy' AND c.DoiTuong = 'Hoc sinh'
          AND c.ThoiGian BETWEEN TIMESTAMP(bc.NgayBC, bc.GioKiemTraCuoi) AND TIMESTAMP(bc.NgayBC, bc.GioPhatHien)),
the_ AS (SELECT n.MaThe FROM NhatKyRaVao n, cam
         WHERE n.Cong = 'Phong sach quy' AND ABS(TIMESTAMPDIFF(SECOND, n.ThoiGianRa, cam.ThoiGian)) <= 60),
t0 AS (SELECT MAX(m.ThoiGianMuon) AS T0 FROM MuonSach m JOIN the_ ON m.MaThe = the_.MaThe)
SELECT h.HoTen
FROM MuonSach m JOIN TheThuVien t ON t.MaThe = m.MaThe JOIN HocSinh h ON h.MaHS = t.MaHS, t0, cam
WHERE m.ThoiGianMuon > t0.T0 AND m.ThoiGianMuon <= t0.T0 + INTERVAL 15 MINUTE
  AND h.CauLacBo = cam.DongPhucCLB;
```
Script kiểm tra tự động cả chuỗi: `venv/bin/python csdl/sinh/kiem_thamtu.py thamtu thamtu_an1 thamtu_an2`.

## Đáp án từng bước (đã chạy kiểm chứng trên MySQL)

| Bước | `thamtu` (công khai) | `thamtu_an1` | `thamtu_an2` |
|---|---|---|---|
| B1 sách / C / D | SQ04 'Tu dien Viet Bo La 1651' / 15:39 / 17:15 | SQ05 'Luc Van Tien ban khac go' / 15:25 / 17:07 | SQ06 'Truyen Kieu ban in 1902' / 15:34 / 17:12 |
| B2 camera T, CLB | 16:28:01, 'Co vua' (GV ra 15:53) | 16:45:35, 'Am nhac' (GV ra 15:31) | 16:07:19, 'Robotics' (GV ra 15:40) |
| B3 thẻ (vào–ra) | TV2619 (16:20:42–16:27:27) | TV8228 (16:36:01–16:46:10) | TV3580 (15:59:53–16:07:28) |
| B4 chủ thẻ | 1001 Ly Tuan Son 11A3, CLB NULL, báo mất 2025-11-07, thẻ mới TV2897 | 1008 Trinh Khanh Minh 12A2, 'Bong ro', báo mất 2025-11-07, thẻ mới TV4802 | 1041 Duong Phuong Huy 12A1, 'Am nhac', báo mất 2025-11-05, thẻ mới TV5564 |
| B5 T0 | 2025-11-07 08:08:17 | 2025-11-07 10:23:20 | 2025-11-05 12:35:44 |
| B6 thủ phạm (giờ mượn) | **1050 Phan Hoang Giang** 10A1 (08:12:28) | **1019 Phan Thi Phong** 10A1 (10:30:19) | **1040 Hoang Huu Dung** 10A3 (12:43:34) |
| B7 thẻ thủ phạm 12/11 | TV1711 'Cong chinh' 13:14:47 → 16:36:51 | TV8611 'Cong chinh' 13:24:44 → 16:56:43 | TV1303 'Cong chinh' 13:16:50 → 16:12:12 |

Gợi ý chia thành bài trên web: 1 bài "mở màn" (B1, đề cho ngày + vị trí), các bài B2–B6 đề có thể cho
truy vấn lồng/CTE nối tiếp (vì hằng số khác nhau giữa các bản ẩn, học viên phải lấy giá trị **từ dữ liệu**
— ví dụ dùng subquery lấy GioKiemTraCuoi), và bài cuối "Trả về HoTen thủ phạm" chấm bằng lời giải một câu ở trên.
