# Họ CSDL `thuvien` — Quản lý Thư viện trường

| File | Vai trò | Sinh bởi |
|---|---|---|
| `thuvien.sql` | **Công khai** — đúng nguyên văn lược đồ + dữ liệu mẫu giáo trình (00_Gioi_thieu_CSDL_ThuVien). Hiện cho học viên. **Không sửa.** | viết tay |
| `thuvien_an1.sql` | Ẩn — cỡ vừa (40 sách) | `sinh/thuvien.py` seed 101 |
| `thuvien_an2.sql` | Ẩn — nhiều bẫy nhất (NULL ở Gia/MaTL, tên trùng, khoảng trắng thừa, phiếu rỗng) | seed 202 |
| `thuvien_an3.sql` | Ẩn — **lớn** (150 sách, 180 phiếu), mã sách 3 chữ số | seed 303 |

Sinh lại: `python3 csdl/sinh/thuvien.py`. DDL của các file ẩn được chép **nguyên văn** từ `thuvien.sql`
(trình sinh đọc phần trước lệnh INSERT đầu tiên), nên cấu trúc luôn giống hệt bản công khai.
"Hôm nay" của máy chấm = **2025-11-20 09:00:00** (`CURDATE()`/`NOW()`); không có ngày nào sau hôm nay.

## Số dòng

| Bảng | thuvien | an1 | an2 | an3 |
|---|---|---|---|---|
| TheLoai | 4 | 8 | 8 | 8 |
| DocGia | 4 | 30 | 45 | 80 |
| Sach | 7 | 40 | 60 | 150 |
| PhieuMuon | 4 | 70 | 110 | 180 |
| ChiTietMuon | 7 | 140 | 201 | 372 |

## Các bảng và cột

### TheLoai — thể loại sách
| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaTL | INT, PK | không | 1 Van hoc, 2 Khoa hoc, 3 Thieu nhi, 4 Lich su (công khai). Bản ẩn thêm 5 Tin hoc, 6 Ngoai ngu, 7 Ky nang song, 8 Dia ly |
| TenTL | VARCHAR(50) | không | tên thể loại, không dấu |

Ở bản ẩn, **8 'Dia ly' không có sách nào** (bắt INNER JOIN khi đề yêu cầu liệt kê cả thể loại rỗng, `NOT EXISTS`, `COUNT(*)` vs `COUNT(s.MaSach)` sau LEFT JOIN).
Bản công khai thì thể loại nào cũng có sách.

### DocGia — độc giả (học sinh)
| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaDG | INT, PK | không | 1..n liên tục |
| HoTen | VARCHAR(100) | không | 'Ho Dem Ten' không dấu |
| Lop | VARCHAR(20) | **có** | '10A1'..'12A5' (15 lớp), một số NULL |
| Email | VARCHAR(100) | **có** | `<tên cuối viết thường><MaDG>@email.com / gmail.com / school.edu.vn` (khớp HoTen, vd 'an2@gmail.com'), ~20 % NULL; riêng MaDG 5 là 'Hoa.Tran@Email.com' |

### Sach — sách
| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaSach | VARCHAR(10), PK | không | 'S01'..'S99'; an3 tiếp 'S100'..'S150' (chuỗi! `ORDER BY MaSach` cho 'S100' < 'S11') |
| TenSach | VARCHAR(200) | không | tên sách thật trong giáo trình + tên ghép ('Nhap mon Python', 'Truyen ngan que huong tap 3'…) |
| TacGia | VARCHAR(100) | **có** | nhiều tác giả có ≥3 cuốn (To Hoai, Nam Cao, Nguyen Nhat Anh, Stephen Hawking, Fujiko F. Fujio…); đúng 1 sách NULL |
| NamXuatBan | INT | **có** | 1990–2025; đúng 1 NULL |
| SoLuong | INT | **có** | 0..20 (0 = hết hàng); đúng 1 NULL |
| Gia | DECIMAL(10,2) | **có** | 12000..250000 (an3: ..320000); an2 có 1 NULL |
| MaTL | INT, FK→TheLoai | **có** | 1..7; an2, an3 có 1 sách NULL (chưa phân loại) |

### PhieuMuon — phiếu mượn
| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaPhieu | INT, PK | không | công khai 101–104; an1 101–170; an2 201–310; an3 1001–1180. Mã tăng theo NgayMuon |
| MaDG | INT, FK→DocGia | có (về DDL) | **không bao giờ NULL trong dữ liệu** (cố ý, để lời giải giáo trình `MaDG NOT IN (SELECT MaDG FROM PhieuMuon)` vẫn đúng) |
| NgayMuon | DATE | có (về DDL) | không bao giờ NULL; 2024-01-01..2025-11-20, dồn nhiều vào tháng 9–11/2025 |
| NgayTra | DATE | **có** | NULL = chưa trả; luôn ≥ NgayMuon và ≤ 2025-11-20 |

### ChiTietMuon — sách trong phiếu (bảng trung gian N–N)
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaPhieu | INT, PK, FK→PhieuMuon | không | |
| MaSach | VARCHAR(10), PK, FK→Sach | không | mỗi phiếu 1–4 sách khác nhau |

## Quan hệ
- TheLoai 1–N Sach (`Sach.MaTL`)
- DocGia 1–N PhieuMuon (`PhieuMuon.MaDG`)
- PhieuMuon N–N Sach qua ChiTietMuon (giống customers–orders–orderdetails–products của classicmodels)

## Ca biên có chủ đích (cả 3 bản ẩn, trừ khi ghi khác)

**Sach**
- Mốc giá đúng ngưỡng (bắt `>` vs `>=`, CASE Dat/Vua/Re): Gia = **49999** / **50000** / **100000** có ở cả 3 bản (an1: 3/3/1 sách, an2: 4/5/4, an3: 12/11/5) và đúng 1 sách **99999.50**.
- **2 sách đồng giá cao nhất** và **2 sách đồng giá thấp nhất (12000)** → `ORDER BY Gia DESC LIMIT 1` sai, phải dùng `= (SELECT MAX(Gia)…)`.
- NamXuatBan đúng **2010** và **2009** (bắt `< 2010` vs `<= 2010`), có 1990 và 2025.
- SoLuong = 0 (an1: 5, an2: 6, an3: 14 sách), SoLuong đúng mốc **5** và **10** (CASE Nhieu/Vua/Hiem), 1 SoLuong NULL (`SUM(CASE WHEN SoLuong>0…)` vs `SoLuong=0` không đếm NULL).
- 1 TacGia NULL, 1 NamXuatBan NULL (bẫy `CONCAT` trả NULL, `YEAR(CURDATE())-NamXuatBan`).
- Sách **chưa ai mượn**: an1 8, an2 9, an3 36 (LEFT JOIN … IS NULL).
- Sách được mượn nhiều nhất: an2 **S02 và S03 đồng hạng (22 lượt)**; an1 S03 (19); an3 S05 (36; S01 và S03 đồng hạng nhì 27).

**DocGia**
- **Hai độc giả trùng tên 'Nguyen Van An'** (MaDG 2 và 3, lớp 11A1 và 12A2) → `GROUP BY HoTen` sai, phải `GROUP BY MaDG`; `WHERE HoTen='Nguyen Van An'` ra 2 người.
- MaDG 4: Lop và Email cùng NULL; MaDG 5 'Tran Thi Hoa': email chữ hoa 'Hoa.Tran@Email.com' (collation không phân biệt hoa thường).
- Ngoài cặp 'Nguyen Van An', mọi HoTen (kể cả sau TRIM) đều duy nhất — trình sinh có assert.
- Độc giả **0 phiếu**: an1 9, an2 12, an3 23. Độc giả **đúng 1 phiếu**: an1 7, an2 9, an3 20 (MaDG 1 luôn đúng 1 phiếu). Vài độc giả mượn rất nhiều (max an1 23, an2 20, an3 44 phiếu); hai 'Nguyen Van An' (MaDG 2, 3) thuộc nhóm mượn nhiều nên `GROUP BY HoTen` cộng dồn ra số sai rất rõ.
- Lop NULL: an1 3, an2 6, an3 10. Email NULL: an1 8, an2 11, an3 18.

**PhieuMuon** (NgayMuon → NgayTra)
- 2024-02-29 (năm nhuận) → +7 ngày; 2024-12-31 → +1 (qua năm); 2025-01-01 → +14; 2025-09-01 → +14 (đúng hạn biên); 2025-09-30 → +15 (trễ 1 ngày, cuối tháng 9); 2025-06-15 → trả **cùng ngày** (DATEDIFF = 0); 2024-08-01 → +60.
- Chưa trả: 2025-11-20 (mượn **hôm nay**), 2025-11-13 (**đúng 7 ngày**), 2025-11-12 (8 ngày), 2025-11-06 (**đúng 14 ngày**), 2025-10-31, 2024-03-10 (quá hạn rất lâu).
- Thời lượng ngẫu nhiên khác gồm nhiều giá trị 7, 14, 15 → bắt `> 14` vs `>= 14`.
- Số phiếu NgayTra NULL: an1 17, an2 28, an3 45. Trả trễ (> 14 ngày): an1 25, an2 36, an3 59. Đúng 14 ngày: an1 4, an2 9, an3 23.
- Phiếu tháng 9/2025: an1 10, an2 21, an3 37.
- Các phiếu cạnh biên viết tay không bao giờ là phiếu rỗng (trình sinh có assert).

## Bẫy riêng từng bản
- **an1**: bộ "sạch" nhất — chỉ các ca biên chung ở trên (không NULL Gia/MaTL, không trùng TenSach). Dùng để phân biệt lỗi logic cơ bản.
- **an2**:
  - 1 sách **Gia NULL** (AVG bỏ qua NULL; `Gia > AVG` không lấy nó; `COUNT(Gia)` ≠ `COUNT(*)`).
  - 1 sách **MaTL NULL** → mất khi INNER JOIN TheLoai, còn khi LEFT JOIN từ Sach.
  - **3 cuốn 'Tay Du Ky'** (Ngo Thua An, các năm khác nhau) → `DISTINCT TenSach`, `COUNT(DISTINCT …)`.
  - 'HARRY POTTER va hon da phu thuy' và 'harry potter va phong chua bi mat' (J.K. Rowling) → `LIKE 'harry%'` khớp cả 2 (không phân biệt hoa thường), `UPPER/LOWER`.
  - MaDG 6 có HoTen **'  Tran Minh Khoa '** (khoảng trắng thừa 2 đầu) → bài TRIM/LENGTH; lưu ý mọi bài in HoTen sẽ in nguyên khoảng trắng này.
  - **3 phiếu rỗng** (không có dòng ChiTietMuon): 268, 282, 299 → `COUNT(*)` vs `COUNT(ct.MaSach)` sau LEFT JOIN, INNER JOIN làm mất phiếu.
- **an3** (lớn): như an2 (MaTL NULL, 3 'Tay Du Ky', Harry Potter hoa/thường) nhưng **không** Gia NULL, **không** khoảng trắng thừa; 5 phiếu rỗng (1018, 1039, 1055, 1088, 1140); Gia max 320000 (2 sách); **MaSach 'S100'..'S150'** (so sánh chuỗi, `SUBSTRING(MaSach,2,2)` cho 'S1xx' ra '10'..'15'); nhiều tác giả 9–15 cuốn → `GROUP BY TacGia HAVING`.

## Lưu ý cho người ra đề
- Không có NULL ở PhieuMuon.MaDG/NgayMuon — nếu đề cần bẫy `NOT IN` với NULL, hãy tạo họ dữ liệu riêng.
- Collation mặc định không phân biệt hoa/thường: `WHERE TenSach = 'harry potter…'` vẫn khớp.
- Mọi đề nên có `ORDER BY` xác định đầy đủ (thêm khóa chính khi có đồng hạng) vì có nhiều giá trị trùng.
