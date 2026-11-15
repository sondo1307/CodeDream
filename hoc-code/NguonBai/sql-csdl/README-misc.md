# Các họ CSDL nhỏ: `trong`, `phang`, `thamtu`

"Hôm nay" của máy chấm = **2025-11-20 09:00:00**. Mọi giá trị chữ **không dấu**, không có tab/xuống dòng/backslash/nháy đơn.
Sinh lại: `python3 csdl/sinh/trong.py`, `python3 csdl/sinh/phang.py`, `python3 csdl/sinh/thamtu.py` (seed cố định → kết quả giống hệt).
Kiểm tra: `venv/bin/python csdl/sinh/kiem_phang.py` (liệt kê FD bị vi phạm ở từng bản), `venv/bin/python csdl/sinh/kiem_thamtu.py thamtu thamtu_an1 thamtu_an2` (chạy cả chuỗi manh mối).
Mọi file đã nạp thử bằng `tools/chay_sql.py --schema` trên MySQL: không lỗi.

---

## 1. Họ `trong` — CSDL rỗng

| File | Nội dung |
|---|---|
| `trong.sql` | chỉ một dòng `-- CSDL trong` |
| `trong_an1.sql` | giống hệt |

Dùng cho bài DDL/thiết kế (CREATE TABLE, ALTER, ràng buộc…): lời giải tự tạo bảng, rồi bài chấm bằng `--kiemtra`
(ví dụ `SELECT ... FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE()` hoặc INSERT thử rồi SELECT).
Đã thử: `CREATE TABLE A(x INT); INSERT INTO A VALUES(1); SELECT * FROM A` chạy đúng.

---

## 2. Họ `phang` — bảng chưa chuẩn hoá (Buổi 16–18: dị thường, phụ thuộc hàm, chuẩn hoá)

| File | Vai trò | Seed |
|---|---|---|
| `phang.sql` | **Công khai**, nhỏ, **mọi FD đều đúng**. PhieuMuonPhang lấy đúng dữ liệu Phụ lục B Buổi 16 (+ cột Lop, TacGia, MaTL, TenTL theo `thuvien.sql`) và thêm phiếu 105, 106 | viết tay trong `sinh/phang.py` |
| `phang_an1.sql` | Ẩn — vi phạm **MaDG→HoTen** (2 độc giả: 17, 18), **MaTL→TenTL** (1 thể loại); DiemPhang: **MaLop→TenGVCN** (1 lớp) | 1601 |
| `phang_an2.sql` | Ẩn — vi phạm **MaSach→TacGia** (2 sách), **MaSach→TenSach** (1), **MaPhieu→NgayMuon** (1); DiemPhang: **MaHS→MaLop** (1), **MaMon→TenMon** (1) | 1602 |
| `phang_an3.sql` | Ẩn — vi phạm **MaPhieu→MaDG** (1), **MaDG→Lop** (1), **MaSach→MaTL** (1); DiemPhang: **MaHS→TenHS** (1), **MaLop→TenGVCN** (2 lớp) | 1603 |

### Số dòng

| Bảng | phang | an1 | an2 | an3 |
|---|---|---|---|---|
| PhieuMuonPhang | 10 | 81 | 84 | 82 |
| DiemPhang | 8 | 72 | 68 | 74 |

### PhieuMuonPhang — phiếu mượn "phẳng" (gộp PhieuMuon + DocGia + Sach + TheLoai)
Khoá chính **(MaPhieu, MaSach)**. FD mong đợi: `MaPhieu → NgayMuon, MaDG` ; `MaDG → HoTen, Lop` ; `MaSach → TenSach, TacGia, MaTL` ; `MaTL → TenTL`
(bắc cầu: `MaPhieu → HoTen, Lop`, `MaSach → TenTL`).

| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaPhieu | INT | không | công khai 101–106; ẩn 201–232 (32 phiếu, mỗi phiếu 1–4 sách) |
| NgayMuon | DATE | không | công khai 2025-09-01..2025-10-05; ẩn: phiếu 201 = **2024-02-29**, 202 = **2024-12-31**, 203 = **2025-01-01**, còn lại 2025-01-02..2025-11-13 |
| MaDG | INT | không | công khai 1–4; ẩn 1–18 |
| HoTen | VARCHAR(100) | không | 'Ho Dem Ten' |
| Lop | VARCHAR(20) | **có** | '10A1'..'12A3'; ẩn: độc giả 7 (luôn có phiếu 204 ở mọi bản ẩn) có Lop NULL ở **mọi** dòng của mình (NULL nhất quán, không phải vi phạm) |
| MaSach | VARCHAR(10) | không | công khai S01–S07 (như `thuvien.sql`); ẩn S01–S20 |
| TenSach | VARCHAR(200) | không | |
| TacGia | VARCHAR(100) | **có** | ẩn: sách S05 TacGia NULL ở mọi dòng (nhất quán); nhiều sách cùng tác giả |
| MaTL | INT | không | 1 Van hoc, 2 Khoa hoc, 3 Thieu nhi, 4 Lich su; ẩn thêm 5 Ngoai ngu, 6 Tin hoc, **7 Van hoc** (trùng tên với 1) |
| TenTL | VARCHAR(50) | không | |

### DiemPhang — bảng điểm "phẳng" (gộp HocSinh + Lop + MonHoc + Diem)
Khoá chính **(MaHS, MaMon)**. FD mong đợi: `MaHS → TenHS, MaLop` ; `MaLop → TenGVCN` ; `MaMon → TenMon` (bắc cầu `MaHS → TenGVCN`).

| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaHS | VARCHAR(10) | không | 'HS01'..; công khai 3 HS, ẩn 16 HS |
| TenHS | VARCHAR(100) | không | |
| MaLop | VARCHAR(10) | không | công khai 11A1, 11A2; ẩn 10A1, 10A2, 11A1, 11A2, 12A1 |
| TenGVCN | VARCHAR(100) | không | tên giáo viên chủ nhiệm |
| MaMon | VARCHAR(10) | không | M01 Toan, M02 Ngu van, M03 Tin hoc, M04 Tieng Anh, M05 Vat ly, M06 Hoa hoc (công khai chỉ M01–M03) |
| TenMon | VARCHAR(50) | không | |
| DiemSo | DECIMAL(4,2) | **có** | 0–10 bước 0.5; ẩn có NULL (vắng thi), nhiều điểm bằng nhau (8.5, 10, 0) |

### Bẫy chung ở mọi bản ẩn (KHÔNG phải vi phạm FD — để bắt lời giải hiểu sai chiều FD)
- Hai MaDG khác nhau **trùng HoTen** (MaDG 18 lấy tên của MaDG 2, khác lớp) → `HoTen → MaDG` **không** là FD. Cả hai đều có phiếu ở mọi bản ẩn (phiếu 205 của MaDG 2, phiếu 206 của MaDG 18): an1 'Ngo Gia Ha', an2 'Do Thu Binh', an3 'Nguyen Hai Tuan'.
- S20 là bản in thứ 2 của S03: **khác MaSach, cùng TenSach/TacGia/MaTL** → `TenSach → MaSach` không là FD (ở an2, S20 bị đổi TacGia ở 1 dòng).
- MaTL 7 và 1 cùng tên 'Van hoc' → `TenTL → MaTL` không là FD.
- DiemPhang: HS16 trùng tên HS04; lớp 12A1 và 10A2 **cùng một GVCN** → `TenGVCN → MaLop` không là FD.
- NULL luôn **nhất quán** theo khoá (Lop của 1 độc giả, TacGia của S05) → cách kiểm tra `COUNT(DISTINCT y) > 1` đúng; không có cặp "NULL vs giá trị", không có khác biệt chỉ do hoa/thường hay khoảng trắng (collation mặc định coi 'An' = 'an').

### Chi tiết vi phạm (in ra khi chạy `sinh/phang.py`; mỗi vi phạm = đúng 1 dòng bị sửa)
Kiểm tra chuẩn: `SELECT X FROM T GROUP BY X HAVING COUNT(DISTINCT Y) > 1`.

**phang_an1**
- MaDG 17: 'Nguyen Gia Khoa' / 'Nguyen Gia Long' (phiếu 226); MaDG 18: 'Ngo Gia Ha' / 'Ngo Gia Yen' (phiếu 206) → kéo theo MaPhieu 206, 226 cũng vi phạm `MaPhieu → HoTen`.
- MaTL 1: 'Van hoc' / 'Van hoc tong hop' (dòng 232,S06) → kéo theo `MaSach → TenTL` vi phạm tại S06.
- DiemPhang MaLop 11A1: 'Hoang Duc Giang' / 'Dang Ngoc Nhi' (dòng HS15,M06) → kéo theo `MaHS → TenGVCN` tại HS15.
- Các FD còn lại đúng (MaDG→Lop, MaSach→TenSach/TacGia/MaTL, MaPhieu→NgayMuon/MaDG, MaHS→TenHS/MaLop, MaMon→TenMon).

**phang_an2**
- MaSach S20: 'Ngo Tat To' / 'Nam Cao' (phiếu 209); S16: 'To Hoai' / 'Tran Trong Kim' (phiếu 230).
- MaSach S17: 'Doraemon tap 2' / 'Doraemon tap 2 (tai ban)' (phiếu 228).
- MaPhieu 223: NgayMuon 2025-05-12 / 2025-05-13 (sách S07).
- DiemPhang MaHS HS10: MaLop 10A1 / 11A1 ở môn M06 (TenGVCN đi theo lớp mới, nên `MaLop → TenGVCN` vẫn đúng; `MaHS → TenGVCN` sai).
- DiemPhang MaMon M02: 'Ngu van' / 'Ngu van nang cao' (dòng HS16,M02).
- Đúng: MaDG→HoTen/Lop, MaTL→TenTL, MaPhieu→MaDG, MaSach→MaTL, MaHS→TenHS, MaLop→TenGVCN.

**phang_an3**
- MaPhieu 217: MaDG 1 / 6 (sách S08; HoTen/Lop đi theo độc giả 6) → kéo theo `MaPhieu → HoTen, Lop`.
- MaDG 15: Lop '11A2' / '12A1' (phiếu 230) → kéo theo `MaPhieu 230 → Lop`.
- MaSach S17: MaTL 4 / 5 (phiếu 217; TenTL đi theo MaTL mới nên `MaTL → TenTL` vẫn đúng) → kéo theo `MaSach → TenTL`.
- DiemPhang MaHS HS12: 'Bui Minh Yen' / 'Bui Minh Linh' (môn M06).
- DiemPhang MaLop 12A1: 'Dang Hai Khoa' / 'Vu Ngoc Tam' (HS16,M06); 11A1: 'Le Ngoc Dat' / 'Do Quang Tam' (HS15,M06).
- Đúng: MaDG→HoTen, MaPhieu→NgayMuon, MaSach→TenSach/TacGia, MaTL→TenTL, MaHS→MaLop, MaMon→TenMon.

| Thống kê | an1 | an2 | an3 |
|---|---|---|---|
| dòng Lop NULL | 3 | 7 | 8 |
| dòng TacGia NULL | 10 | 3 | 5 |
| DiemSo NULL | 2 | 5 | 3 |
| số MaPhieu / MaDG / MaSach khác nhau | 32/15/20 | 32/14/20 | 32/17/20 |

Gợi ý bài: "liệt kê MaDG có nhiều hơn một HoTen", "FD nào trong danh sách bị vi phạm" (UNION các kiểm tra), "đếm số dòng phải sửa nếu độc giả X đổi lớp" (dị thường cập nhật), "phân rã thành DocGia/Sach/PhieuMuon/ChiTietMuon bằng `CREATE TABLE ... AS SELECT DISTINCT`" (chấm bằng `--kiemtra`).

---

## 3. Họ `thamtu` — "Vụ mất sách quý ở thư viện trường"

> **Ngoại lệ có chủ ý về kích thước:** bản công khai `thamtu.sql` có cùng cỡ với bản ẩn (60–260 dòng/bảng, ~60 KB), vượt mức 4–25 dòng của các CSDL công khai khác. Trò chơi thám tử cần đủ "nhiễu" để học viên phải viết truy vấn thay vì đọc bằng mắt. Trang đề nên hiện lược đồ + vài dòng mẫu mỗi bảng, không in toàn bộ dữ liệu.

Cốt truyện, 7 bước truy vấn và đáp án từng bản: **`thamtu-cot-truyen.md`**.

| File | Vai trò | Seed | Thủ phạm |
|---|---|---|---|
| `thamtu.sql` | Công khai (học viên giải) | 1211 | Phan Hoang Giang |
| `thamtu_an1.sql` | Ẩn — cùng lược đồ, cùng chuỗi manh mối, khác tên/giờ/sách/CLB/thủ phạm | 2 | Phan Thi Phong |
| `thamtu_an2.sql` | Ẩn — như trên | 4 | Hoang Huu Dung |

Cố định ở mọi bản (đề được nêu): ngày vụ án **2025-11-12**, `BaoCaoSuCo.ViTri = 'Phong sach quy'`, camera `'Hanh lang tang 3'`,
lệch đồng hồ ≤ 60 giây, "15 phút" trong lời khai. Mọi thứ khác phải truy vấn.

### Số dòng (giống nhau ở cả 3 bản)

| HocSinh | TheThuVien | Sach | MuonSach | NhatKyRaVao | CameraGhiNhan | BaoCaoSuCo | LoiKhai |
|---|---|---|---|---|---|---|---|
| 60 | 64 | 30 | 150 | 260 | 140 | 32 | 32 |

### Các bảng

**HocSinh**
| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaHS | INT, PK | không | 1001..1060 |
| HoTen | VARCHAR(100) | không | 'Ho Dem Ten', không có tên lặp họ ở tên đệm (generator đổi tên đệm trùng họ thành 'Huu'); có **1 cặp trùng tên** (không liên quan thủ phạm): 'Phan Bao Mai' / 'Ngo Ngoc Khoa' / 'Pham Thi Dung' |
| Lop | VARCHAR(10) | không | '10A1'..'12A3' |
| CauLacBo | VARCHAR(50) | **có** | 'Co vua', 'Bong ro', 'Tieng Anh', 'Robotics', 'Am nhac' hoặc NULL (3–6 HS). CLB của thủ phạm có ≥ 7 thành viên |

**TheThuVien** (1 HS có thể có nhiều thẻ)
| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaThe | VARCHAR(10), PK | không | 'TV' + 4 chữ số ngẫu nhiên |
| MaHS | INT, FK→HocSinh | không | |
| NgayCap | DATE | không | thẻ thường 2025-09-05..20; thẻ thay thế = ngày mất + 1; thẻ 'Het han' cấp 2024-09 |
| TrangThai | VARCHAR(20) | không | 'Hoat dong' (60), 'Bao mat' (3–4, trong đó có thẻ bị kẻ gian dùng), 'Het han' (0–1) |
| NgayBaoMat | DATE | **có** | chỉ có với 'Bao mat' |
Mọi HS có đúng 1 thẻ 'Hoat dong'; 4 HS có thêm 1 thẻ cũ. Thẻ cũ không được dùng sau ngày mất/hết hạn — **trừ** thẻ bị đánh cắp (quẹt phòng sách quý 12/11).

**Sach**
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaSach | VARCHAR(10), PK | không | 'SQ01'..'SQ06' sách quý; 'S001'..'S024' sách thường |
| TenSach | VARCHAR(200) | không | |
| LoaiSach | VARCHAR(10) | không | 'Quy' / 'Thuong' |
| ViTriKe | VARCHAR(50) | không | sách quý ở 'Tu kinh A1/A2/B1'; sách thường 'Ke A..D tang 1/2' |

**MuonSach** — lượt mượn ở quầy (chỉ sách thường)
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaMuon | INT, PK | không | tăng theo thời gian |
| MaThe | VARCHAR(10), FK→TheThuVien | không | thẻ còn hiệu lực lúc mượn |
| MaSach | VARCHAR(10), FK→Sach | không | |
| ThoiGianMuon | DATETIME | không | 2025-10-01..2025-11-14, 07:00–17:00 ngày thường |
| NgayTra | DATE | **có** | NULL = chưa trả (15–31 dòng); không có ngày sau 2025-11-19 |

**NhatKyRaVao** — quẹt thẻ ở cổng/phòng
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaLuot | INT, PK | không | tăng theo ThoiGianVao |
| MaThe | VARCHAR(10), FK | không | |
| Cong | VARCHAR(30) | không | 'Cong chinh', 'Cong sau', 'Phong doc', 'Phong sach quy' |
| ThoiGianVao | DATETIME | không | 2025-11-03..2025-11-14 (ngày thường) |
| ThoiGianRa | DATETIME | **có** | NULL = quên quẹt khi ra (15–17 dòng, có 1 dòng ở 'Phong sach quy' ngày 12/11 trước khung giờ) |

**CameraGhiNhan**
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaGhi | INT, PK | không | tăng theo thời gian |
| ViTri | VARCHAR(50) | không | 'Hanh lang tang 1/2/3', 'Sanh chinh', 'Cong sau' |
| ThoiGian | DATETIME | không | |
| DoiTuong | VARCHAR(20) | không | 'Hoc sinh', 'Giao vien', 'Thu thu', 'Bao ve', 'Lao cong' |
| DongPhucCLB | VARCHAR(50) | **có** | tên CLB in trên áo (chỉ học sinh; nhiều NULL) — khớp với HocSinh.CauLacBo |
| HanhDong | VARCHAR(60) | không | 'Vao/Ra khoi phong sach quy', 'Di ngang qua', 'Vao/Ra khoi phong doc (tang 3)', 'Di vao', 'Di ra', ... |
| MoTa | VARCHAR(255) | **có** | mô tả tự do |

**BaoCaoSuCo**
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaBC | INT, PK | không | |
| NgayBC | DATE | không | 2025-10-01..2025-11-14 |
| ViTri | VARCHAR(50) | không | 'Phong sach quy', 'Phong doc', 'Phong may tinh', 'Cong sau', 'Hanh lang tang 3' |
| MaSach | VARCHAR(10), FK→Sach | **có** | chỉ có ở báo cáo mất sách quý và vài báo cáo "sách bị rách" |
| GioKiemTraCuoi | TIME | **có** | chỉ báo cáo vụ án có |
| GioPhatHien | TIME | **có** | đôi khi NULL |
| MoTa | VARCHAR(500) | không | báo cáo vụ án chứa tên sách trong nháy kép `"..."` |

**LoiKhai**
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaLK | INT, PK | không | |
| MaHS | INT, FK→HocSinh | không | 32 HS khai (chủ thẻ mất, thủ phạm, 30 HS khác); mỗi HS ≤ 1 lời khai |
| NgayKhai | DATE | không | 2025-11-13 hoặc 14 |
| NoiDung | TEXT | không | thủ phạm luôn khai "nghỉ học ở nhà" (mâu thuẫn với NhatKyRaVao) |

### Quan hệ
HocSinh 1–N TheThuVien 1–N MuonSach N–1 Sach; TheThuVien 1–N NhatKyRaVao; HocSinh 1–N LoiKhai; BaoCaoSuCo N–1 Sach (tuỳ chọn).
CameraGhiNhan **không** có khoá ngoại — chỉ nối được qua thời gian (±60 giây) và DongPhucCLB = HocSinh.CauLacBo.

### Bẫy / nhiễu cài sẵn (cả 3 bản)
- Báo cáo khác cùng ngày 12/11 ('Phong doc') và báo cáo 'Phong sach quy' ngày 11/11.
- Trong khung [C, D], cửa phòng sách quý có 1 **giáo viên** ra (không thẻ); thủ thư ra lúc C−2 phút; HS tình nguyện quẹt phòng sách quý trước C (1 lượt ThoiGianRa NULL), sau D, và 09:10–09:45.
- Quẹt thẻ ra lúc T±30 giây ở cổng khác; quẹt phòng sách quý cùng giờ ở 11/11, 10/11, 05/11.
- Chủ thẻ bị mất có 2 thẻ; thẻ mới chỉ có lượt 'Cong chinh' buổi sáng 12/11.
- Quanh T0: HS cùng CLB mượn trước 2–9 phút và sau 16–25 phút; HS khác CLB mượn trong 15 phút; HS cùng CLB mượn cùng giờ nhưng ngày hôm trước.
- Không có giá trị nào đúng ở biên 15:00 phút hay đúng 60 giây (để `<` và `<=` cho cùng kết quả).
