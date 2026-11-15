# CSDL TruongHoc (họ `truonghoc`)

CSDL một trường THPT: giáo viên, lớp, học sinh, môn, điểm, câu lạc bộ. Dùng cho các bài GROUP BY / HAVING, CASE, hàm chuỗi, hàm ngày giờ, LEFT JOIN, SELF JOIN, subquery.

- `truonghoc.sql`: bản **công khai** (hiện cho học sinh), nhỏ, dễ đọc.
- `truonghoc_an1.sql`, `truonghoc_an2.sql`, `truonghoc_an3.sql`: bản **ẩn** dùng chấm, DDL giống hệt bản công khai, dữ liệu lớn hơn và nhiều bẫy.
- Sinh lại: `python3 csdl/sinh/truonghoc.py` (tất định, hạt 101/202/303). Đừng sửa tay file `.sql`.
- "Hôm nay" của máy chấm: **2025-11-20 09:00:00**.
- Collation mặc định `utf8mb4_0900_ai_ci`: so sánh chuỗi **không phân biệt hoa thường** (`'DANG THI HOA' = 'Dang Thi Hoa'` là đúng). Muốn phân biệt phải dùng `BINARY`.
- Mọi chuỗi đều không dấu, không có tab, xuống dòng, gạch chéo ngược hay khoảng trắng thừa ở đầu/cuối.

## Số dòng

| Bảng | công khai | an1 | an2 | an3 |
|---|---|---|---|---|
| GiaoVien | 8 | 16 | 20 | 25 |
| Lop | 6 | 10 | 8 | 13 |
| HocSinh | 12 | 40 | 50 | 65 |
| MonHoc | 5 | 7 | 8 | 10 |
| Diem | 25 | 156 | 220 | 294 |
| CLB | 4 | 6 | 8 | 10 |
| ThanhVienCLB | 11 | 55 | 57 | 72 |

## Các bảng

### GiaoVien
| Cột | Kiểu | NULL? | Ý nghĩa / giá trị |
|---|---|---|---|
| MaGV | VARCHAR(10) PK | không | `GV01`, `GV02`, ... |
| HoTen | VARCHAR(100) | không | Họ tên 2–4 từ (`Vu Ha`, `Ton That Minh Khoa`), vài tên VIẾT HOA (`HOANG VAN NAM`) |
| GioiTinh | VARCHAR(3) | không | `'Nam'` hoặc `'Nu'` (CHECK) |
| NgaySinh | DATE | không | 1966–1999; luôn có `GV02` = 1980-02-29 (ngày nhuận), có người sinh 12-31, 01-01, 11-20 (trùng ngày "hôm nay") |
| Email | VARCHAR(100) | **có** | Nhiều định dạng: `ten.ho@gmail.com`, `HoTenViet@Yahoo.com`, `gv05@truong.edu.vn`, `ten73@outlook.com`, `Ten.Ho@GMAIL.com`, `ho_ten13@gmail.com` |
| SoDienThoai | VARCHAR(20) | **có** | 10 chữ số `0912345678` hoặc có dấu cách `0987 654 321` |
| MaToTruong | VARCHAR(10) FK → GiaoVien.MaGV | **có** | Tổ trưởng của giáo viên (SELF JOIN). NULL = chính là tổ trưởng / hiệu trưởng |

### Lop
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaLop | VARCHAR(10) PK | không | `10A1`, `11A2`, `12D1`, ... (2 ký tự đầu = khối) |
| Khoi | INT | không | 10, 11, 12 (CHECK) |
| MaGVCN | VARCHAR(10) FK → GiaoVien | **có** | Giáo viên chủ nhiệm. Luôn có đúng 1 lớp NULL, và lớp đó **có học sinh** (JOIN thường làm mất học sinh) |

### HocSinh
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaHS | VARCHAR(10) PK | không | Công khai `HS01`..`HS12`; ẩn `HS001`..`HS065` |
| HoTen | VARCHAR(100) | không | 2–4 từ; có tên VIẾT HOA (`DANG THI HOA`) và (bản ẩn) viết thường (`tran van binh`); tên 2 từ `Ly Na`, 4 từ `Nguyen Thi Ngoc Anh` |
| GioiTinh | VARCHAR(3) | không | `'Nam'` / `'Nu'` |
| NgaySinh | DATE | không | Khối 10 ~2010, khối 11 ~2009, khối 12 ~2008, một số học sinh lớn hơn 1 tuổi (lưu ban) |
| MaLop | VARCHAR(10) FK → Lop | không | |
| Email | VARCHAR(100) | **có** | Định dạng đa dạng như GiaoVien, có chữ hoa (`NgocAnh.Nguyen@GMAIL.com`). Không trùng (không phân biệt hoa thường), kể cả giữa học sinh và giáo viên. Phần trước `@` luôn lấy từ chính họ tên/mã của người đó |
| SoDienThoai | VARCHAR(20) | **có** | Đầu 09x/08x/07x/03x, 10 số; khoảng 25% dạng có dấu cách `0987 000 002` |
| DiaChi | VARCHAR(200) | không | Luôn dạng `So <n> <Duong>, <Quan/Huyen>, <Tinh/TP>` (ngăn bằng `", "`). TP: Ha Noi, Hai Phong, Bac Ninh, Da Nang (Da Nang chỉ ở bản ẩn) |

### MonHoc
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaMon | VARCHAR(10) PK | không | `TOAN, VAN, ANH, LY, HOA, SINH, SU, DIA, TIN, GDTC` (lấy n môn đầu) |
| TenMon | VARCHAR(50) | không | `Toan`, `Ngu van`, `Tieng Anh`, `Vat ly`, ... |
| SoTiet | INT | không | 105/70/52/35 — có trùng (hòa) |

Môn **cuối cùng** của mỗi bản không có điểm nào: công khai `TIN`, an1 `SU`, an2 `DIA`, an3 `GDTC`.

### Diem
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaHS | FK → HocSinh | không | PK (MaHS, MaMon, HocKy) |
| MaMon | FK → MonHoc | không | |
| HocKy | INT | không | 1 hoặc 2 |
| DiemSo | DECIMAL(4,2) | không | 0.00–10.00, bước 0.25 phần lớn; có đúng ngưỡng 5.00 / 6.50 / 8.00, sát dưới 4.75/4.99/6.25/6.49/7.75/7.99, có 0.00 và 10.00 |

Mỗi học sinh có điểm ở 2–4 môn, HK1 luôn có, HK2 khoảng 70% → **nhiều học sinh thiếu điểm HK2 một môn**, một số học sinh không có điểm nào.

### CLB
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaCLB | VARCHAR(10) PK | không | Công khai `CLB1..CLB4`; ẩn `CLB01..` |
| TenCLB | VARCHAR(100) | không | `Bong da`, `Tieng Anh`, `Lap trinh`, `Co vua`, ... |

CLB **cuối cùng** không có thành viên (công khai `CLB4`, an1 `CLB06`, an2 `CLB08`, an3 `CLB10`).

### ThanhVienCLB
| Cột | Kiểu | NULL? | Ý nghĩa |
|---|---|---|---|
| MaHS | FK → HocSinh | không | PK (MaHS, MaCLB) |
| MaCLB | FK → CLB | không | |
| NgayThamGia | DATE | không | Từ 01/09 năm học sinh vào lớp 10 (khối 12: ≥ 2023-09-01, khối 11: ≥ 2024-09-01, khối 10: ≥ 2025-09-01) đến 2025-11-20; có 2024-02-29, 2024-12-31, 2025-01-01, 2025-10-31, 2025-11-01, 2025-11-20 (hôm nay), 2024-11-20 (đúng 1 năm trước) |

Mỗi học sinh tham gia 0–3 CLB; có 1 học sinh (MaHS lớn nhất) tham gia **mọi** CLB có thành viên (dùng cho bài "chia" / NOT EXISTS).

## Quan hệ
- `GiaoVien.MaToTruong → GiaoVien.MaGV` (tự tham chiếu, 1 tổ trưởng – n giáo viên).
- `Lop.MaGVCN → GiaoVien.MaGV` (giáo viên chủ nhiệm, tùy chọn).
- `HocSinh.MaLop → Lop.MaLop` (n–1, bắt buộc).
- `Diem`: n–n giữa HocSinh và MonHoc theo học kỳ.
- `ThanhVienCLB`: n–n giữa HocSinh và CLB.

## Bản công khai (truonghoc.sql)
- Lớp `12A2` không có học sinh; lớp `11A2` không có GVCN.
- `HS05 Ly Na` (2 từ), `HS07 Nguyen Thi Ngoc Anh` (4 từ), `HS09 DANG THI HOA` (hoa), GV05 `Ton That Minh Khoa`, GV08 `HOANG VAN NAM`.
- Ngày sinh: `HS10` 2008-02-29, `HS02` 2010-11-20 (sinh nhật hôm nay), `HS07` 2009-11-21 (ngày mai), `HS12` 2007-10-10 (lưu ban, lớp 12A1); GV02 1980-02-29, GV03 1988-11-20.
- `HS05`, `HS08` không có điểm; HS08 thiếu cả Email và SĐT; `TIN` không có điểm; `CLB4` không thành viên; HS02, HS05, HS08, HS12 không tham gia CLB nào.
- Ngày tham gia CLB: HS10 2024-02-29, HS06 2024-11-20 và 2024-12-31, HS07 2025-01-01, HS04 2025-10-31, HS01 2025-11-01, HS09 2025-11-20 (hôm nay), HS11 2023-10-01 (sớm nhất).
- Điểm có 5.00, 6.50, 8.00 (nhiều lần), 4.99, 4.75, 0.00, 10.00; một số học sinh có HK1 không có HK2.
- GV01, GV02 là tổ trưởng (MaToTruong NULL). GV06 Email NULL, GV07 SĐT NULL.

## Bẫy chung của cả 3 bản ẩn
- 2 lớp không có học sinh (đều có GVCN), 1 lớp không có GVCN nhưng có học sinh, nhiều giáo viên không chủ nhiệm lớp nào.
- 3–4 tổ trưởng + 1 người có MaToTruong NULL nhưng không quản lý ai (hiệu trưởng) → khác nhau giữa "MaToTruong IS NULL" và "là tổ trưởng của ai đó".
- GiaoVien: một số Email/SĐT NULL, ngày sinh 1980-02-29, 12-31, 01-01, 11-20; có `Ton That Minh Khoa`, `Vu Ha`.
- HocSinh: 15–25% Email NULL, ~15% SĐT NULL, SĐT có dấu cách; tên 2 từ / 4 từ / VIẾT HOA / viết thường (`tran van binh`); **2 học sinh khác lớp trùng họ tên** (bẫy `GROUP BY HoTen` thay vì `MaHS`).
- Ngày sinh: 2008-02-29, đúng hôm nay (11-20), ngày mai (11-21), hôm qua (11-19), 12-31, 01-01, 11-30; vài học sinh lớn hơn khối 1 tuổi.
- Điểm: ~10% học sinh không có điểm nào; 1 môn không có điểm; `HS002` chỉ có điểm HK2 (Toan 6.50) → không xuất hiện khi lọc HK1; 2 học sinh có bộ điểm y hệt (Toan 8, Van 7, Anh 9 HK1) → hòa điểm trung bình; 1 học sinh mọi điểm đều 5.00; ≥2 học sinh 10.00 môn Toan HK1 (hòa max); nhiều điểm đúng ngưỡng 5.00/6.50/8.00 và sát dưới.
- CLB: 1 CLB rỗng, 1 học sinh tham gia mọi CLB còn lại, nhiều học sinh không tham gia CLB nào, ngày tham gia ở biên tháng/năm và 2024-02-29.

## Riêng từng bản ẩn
**an1** (40 HS, 10 lớp, 7 môn): nhẹ nhất, kiểm tra NULL/LEFT JOIN.
- Lớp rỗng `11A2`, `12A3`; lớp không GVCN `10A1` (6 học sinh). Có lớp `10D1`. 9 học sinh không tham gia CLB.
- 2 cặp trùng tên: `HS003`/`HS021` "Hoang Huu Binh", `HS004`/`HS029` "Tran Ngoc Ha".
- Không điểm: HS022, HS023, HS031, HS035; môn `SU` không điểm. Tất cả = 5.00: HS005. 10 Toan: HS006, HS007, HS040.
- Ngày sinh: HS007 2008-02-29, HS009 2010-11-20, HS016 2009-11-21, HS013 2008-11-19.
- Tổ trưởng GV01–GV03, GV04 MaToTruong NULL nhưng không quản lý ai.

**an2** (50 HS, 8 lớp, 8 môn): tập trung **ranh giới và trùng tên**.
- **3 học sinh** cùng tên "Vu Duc Long" (HS003 10A3, HS021 11A1, HS026 12A1) ở 3 lớp khác nhau; HS027 trùng tên giáo viên GV06 "Phan Thi Vy", HS020 trùng tên một giáo viên "Ngo Quoc Nam" → bẫy UNION vs UNION ALL, JOIN theo tên.
- Môn `LY` HK1 có dãy điểm 4.99, 5.00, 5.01, 6.49, 6.50, 6.51, 7.99, 8.00, 8.01, 0.00, 10.00, 5.00 → bẫy `>` vs `>=`, BETWEEN.
- Lớp rỗng `11A2`, `12A2`; lớp không GVCN `10A2` (11 học sinh → JOIN thường làm mất học sinh lớp này). 15 học sinh không tham gia CLB.
- Không điểm: HS021, HS027, HS029, HS031, HS037; môn `DIA` không điểm.
- Ngày sinh: HS006 2008-02-29, HS007 2010-11-20, HS012 2009-11-21, HS026 2008-11-19.

**an3** (65 HS, 13 lớp, 10 môn): lớn nhất, nhiều NULL nhất.
- **1 giáo viên chủ nhiệm 2 lớp**: GV25 chủ nhiệm `10A1` (10 HS) và `12A4` (3 HS), cả hai đều có học sinh → bẫy `COUNT(*)` vs `COUNT(DISTINCT ...)`, GROUP BY GV vs GROUP BY lớp; lớp không GVCN `11A1` (6 HS).
- Lớp rỗng `11A3`, `12D1`. Trùng tên: HS003/HS021 "Ngo Minh Phuc"; HS038 trùng tên một giáo viên.
- Email NULL 14, SĐT NULL 15, SĐT có dấu cách 17. 19 học sinh không tham gia CLB.
- Không điểm: HS003, HS015, HS017, HS021, HS036, HS043; môn `GDTC` không điểm; 5 học sinh 10 Toan.
- Ngày sinh: HS008 2008-02-29, HS014 2010-11-20, HS013 2009-11-21, HS064 2008-11-21, HS015 2008-11-19. GV20 1970-12-31.
