# CSDL CuaHang — cửa hàng đồ chơi mô hình (dùng cho khoá SQL)

Tinh thần giống CSDL mẫu **classicmodels** (BTVN Buổi 5–6): văn phòng → nhân viên → khách hàng → đơn hàng → chi tiết đơn → sản phẩm → dòng sản phẩm, cộng thêm thanh toán.
Toàn bộ dữ liệu là **tự nghĩ ra**, không chép classicmodels. Tên bảng/cột và giá trị chữ **không dấu**. Tiền tính bằng **VND**.

- Sinh lại: `python3 csdl/sinh/cuahang.py` (seed cố định → kết quả luôn giống nhau).
- File: `cuahang.sql` (công khai, viết tay, học sinh nhìn thấy), `cuahang_an1.sql`, `cuahang_an2.sql`, `cuahang_an3.sql` (ẩn, cùng DDL, dữ liệu lớn hơn + bẫy).
- "Hôm nay" của máy chấm = **2025-11-20** (`CURDATE()`); đơn hàng nằm trong 2023-01 .. 2025-11-20.

## Quan hệ

```
VanPhong 1──n NhanVien ──┐ (MaQuanLy → NhanVien.MaNV, tự tham chiếu; NULL = Giám đốc)
                         │
NhanVien 1──n KhachHang (MaNVPhuTrach, có thể NULL)
KhachHang 1──n DonHang 1──n ChiTietDonHang n──1 SanPham n──1 DongSanPham
KhachHang 1──n ThanhToan   (thanh toán gắn với KHÁCH, KHÔNG gắn với đơn — giống classicmodels)
```

Cây quản lý 4 tầng: Giam doc (1001) → Pho giam doc kinh doanh (1002) / Pho giam doc tai chinh (1003) → Truong phong kinh doanh (1 người/văn phòng) / Ke toan truong → Nhan vien kinh doanh / Ke toan.

## Các bảng

### VanPhong
| Cột | Kiểu | NULL | Ý nghĩa / giá trị |
|---|---|---|---|
| MaVP | VARCHAR(5) PK | không | 'HN','HCM','DN','SG','TK' (+ 'BK','CT' ở bản ẩn) |
| ThanhPho | VARCHAR(50) | không | 'Ha Noi','TP Ho Chi Minh','Da Nang','Singapore','Tokyo','Bangkok','Can Tho' |
| QuocGia | VARCHAR(50) | không | 'Viet Nam','Singapore','Nhat Ban','Thai Lan' |
| DienThoai | VARCHAR(20) | có | công khai: TK là NULL; bản ẩn: CT là NULL |

### NhanVien
| Cột | Kiểu | NULL | Ý nghĩa / giá trị |
|---|---|---|---|
| MaNV | INT PK | không | 1001, 1002, ... |
| HoTen | VARCHAR(100) | không | 'Ho Dem Ten' không dấu |
| Email | VARCHAR(100) | có | 'ten.xy@cuahang.vn' (bản ẩn có thêm 2 số: 'ten.xy17@cuahang.vn') |
| ChucVu | VARCHAR(50) | không | 'Giam doc','Pho giam doc kinh doanh','Pho giam doc tai chinh','Truong phong kinh doanh','Nhan vien kinh doanh','Ke toan' (+ 'Ke toan truong' ở bản ẩn) |
| MaVP | VARCHAR(5) FK→VanPhong | không | |
| MaQuanLy | INT FK→NhanVien | có | NULL duy nhất cho Giám đốc 1001 |
| NgayVaoLam | DATE | không | 2014..2025 |
| Luong | INT | không | VND/tháng, bội số 500 000; GĐ 60–65 triệu, PGD 38–42 triệu, TP 24–32 triệu, NVKD 9–18 triệu |

### KhachHang
| Cột | Kiểu | NULL | Ý nghĩa / giá trị |
|---|---|---|---|
| MaKH | INT PK | không | 1.. |
| TenKH | VARCHAR(100) | không | 'Do choi Tuoi Tho', 'Shop Mo Hinh 3D', khách ngoại: 'Tokyo Toy Box', ... |
| NguoiLienHe | VARCHAR(100) | có | |
| DienThoai | VARCHAR(20) | có | VN '09xxxxxxxx', ngoại '+NN xxxxxxxx' |
| ThanhPho | VARCHAR(50) | không | VN: Ha Noi, TP Ho Chi Minh, Da Nang, Hai Phong, Can Tho, Hue, Nha Trang, Vinh; ngoại: Singapore, Tokyo, Osaka, Bangkok, Chiang Mai, Seoul, Busan, Paris, Lyon |
| QuocGia | VARCHAR(50) | không | 'Viet Nam' (đa số), 'Singapore','Nhat Ban','Thai Lan','Han Quoc','Phap' |
| MaNVPhuTrach | INT FK→NhanVien | có | luôn là 'Nhan vien kinh doanh' (nếu không NULL) |
| HanMucTinDung | DECIMAL(10,2) | không (mặc định 0) | 0 .. 90 000 000; khách không có NV phụ trách thường có hạn mức 0 (ngoại lệ: KH 9 ở an2 = 90 000 000) |

**Lưu ý chữ hoa/thường:** collation mặc định không phân biệt hoa thường, nên các cột dùng để GROUP BY (ThanhPho, QuocGia, ChucVu, TrangThai, TenDong, NhaCungCap) được giữ **đúng một cách viết** ở mọi bộ dữ liệu — kết quả GROUP BY luôn xác định.

### DongSanPham
| Cột | Kiểu | NULL | Giá trị |
|---|---|---|---|
| MaDong | INT PK | không | 1 Xe mo hinh, 2 May bay mo hinh, 3 Tau thuyen mo hinh, 4 Do choi lap rap, 5 Board game, công khai 6 Do choi go; bản ẩn 6 Tau hoa mo hinh, 7 Do choi go |
| TenDong | VARCHAR(50) | không | |
| MoTa | VARCHAR(255) | có | 'Do choi go' có MoTa NULL (trừ an2) |

Dòng **Do choi go** không có sản phẩm nào ở MỌI bộ dữ liệu.

### SanPham
| Cột | Kiểu | NULL | Giá trị |
|---|---|---|---|
| MaSP | VARCHAR(10) PK | không | công khai 'XM01','MB01','TT01','LR01','BG01'...; bản ẩn tiền tố dòng + 3 số: 'XM001','MB004','TH001' |
| TenSP | VARCHAR(100) | không | 'Xe Honda Cub 1:12', 'Co ty phu Viet Nam', 'Bo lap rap Robot 500 manh' |
| MaDong | INT FK→DongSanPham | không | |
| NhaCungCap | VARCHAR(100) | có | 'Mo Hinh Viet','Sky Model','Hai Au','Tre Sang Tao','Board Game VN','Bburago','Kyosho','Tamiya','Go Viet' |
| SoLuongTon | INT | không | 0..120 |
| GiaNhap | DECIMAL(10,2) | không | VND |
| GiaBan | DECIMAL(10,2) | không | luôn ≥ GiaNhap; có SP GiaBan = GiaNhap (lãi 0) ở bản ẩn |

### DonHang
| Cột | Kiểu | NULL | Giá trị |
|---|---|---|---|
| MaDH | INT PK | không | công khai 101..113; bản ẩn 10001.. (tăng theo NgayDat) |
| NgayDat | DATE | không | 2023-01-01 .. 2025-11-20 |
| NgayCanGiao | DATE | không | NgayDat + 5..10 ngày (công khai: +7) |
| NgayGiao | DATE | **có** | khác NULL ⇔ TrangThai = 'Da giao'; có thể > NgayCanGiao (giao trễ), = NgayCanGiao, hoặc = NgayDat |
| TrangThai | VARCHAR(20) | không | 'Da giao','Dang xu ly','Da huy','Tam giu' |
| GhiChu | VARCHAR(255) | có | đa số NULL; 'Giao tre do thieu hang', 'Giao tre do thoi tiet', 'Giao gio hanh chinh', 'Khach doi y', 'Het hang', 'Khach huy don', 'Cho khach chuyen khoan', 'Vuot han muc tin dung', 'Khach can gap' |
| MaKH | INT FK→KhachHang | không | |

### ChiTietDonHang
| Cột | Kiểu | NULL | Giá trị |
|---|---|---|---|
| MaDH | INT FK, PK(MaDH,MaSP) | không | 1..3 dòng/đơn |
| MaSP | VARCHAR(10) FK | không | |
| SoLuong | INT | không | 1..50 (SP đắt thì ít hơn) |
| DonGia | DECIMAL(10,2) | không | giá bán thực tế: = GiaBan (≈60%) hoặc giảm 2–15% → **DonGia ≠ SanPham.GiaBan**, thành tiền phải dùng DonGia |

### ThanhToan
| Cột | Kiểu | NULL | Giá trị |
|---|---|---|---|
| MaKH | INT FK, PK(MaKH,MaThanhToan) | không | |
| MaThanhToan | VARCHAR(20) | không | công khai 'CK100101', 'TM300102'; bản ẩn 'CK' (chuyển khoản) / 'TM' (tiền mặt) + MaKH 3 số + STT 3 số, vd 'CK018001' |
| NgayThanhToan | DATE | không | ≤ 2025-11-19 |
| SoTien | DECIMAL(10,2) | không | < 100 triệu; thường = tổng một đơn đã giao, đôi khi tách 2 lần |

Thanh toán không trỏ tới đơn nào; khách có thể còn nợ (tổng đơn > tổng thanh toán) hoặc chưa trả gì.

## Bộ công khai `cuahang.sql` (nhỏ, học sinh nhìn thấy)

VanPhong 5, NhanVien 11, KhachHang 12, DongSanPham 6, SanPham 15, DonHang 13, ChiTietDonHang 23, ThanhToan 9.

Những điểm đáng chú ý đã có sẵn để học sinh tự khám phá:
- VP 'TK' (Tokyo) không có nhân viên, DienThoai NULL.
- NV 1011 (Ke toan) Email NULL, vào làm ngày 2024-02-29. NV 1004, 1005 (trưởng phòng) không phụ trách khách nào. Lương trùng: 1004 = 1005 = 25 000 000; 1008 = 1010 = 13 500 000 (cao nhất trong NVKD).
- KH 9, 12 không có NV phụ trách (hạn mức 0); KH 9, 10, 12 không có đơn. KH 5 DienThoai NULL; KH 10 NguoiLienHe NULL. KH 1 và 11 cùng hạn mức 50 000 000.
- Khách có đơn nhưng chưa thanh toán: KH 5 (chỉ có đơn huỷ), KH 8 (đơn đã giao, nợ). KH 3 trả đủ đơn 102 và 1 phần đơn 110 (TM300102 = 3 000 000 / 5 100 000 → còn nợ 2 100 000); KH 11 đặt cọc 2 000 000 cho đơn Tam giu 111 (4 200 000) — khách duy nhất có thanh toán mà chưa có đơn đã giao. Không khách nào trả thừa so với tổng đơn đã giao (trừ khoản đặt cọc của KH 11).
- Thanh toán lớn nhất duy nhất: KH 3 CK300101 = 8 050 000.
- Dòng 6 'Do choi go' không có SP, MoTa NULL. SP XM04, MB03, BG03 chưa từng bán; XM04 tồn 0; XM04, BG03 NhaCungCap NULL; TT01 và BG03 cùng giá 450 000; XM03 và MB03 cùng giá 520 000.
- Đơn 104 đặt 2023-12-30 giao 2024-01-05 (qua năm); đơn 105 đặt 2024-02-29; đơn 102, 110 giao trễ; đơn 107 giao đúng ngày NgayCanGiao; 106 Da huy; 111 Tam giu; 112, 113 Dang xu ly.
- Thanh toán 2024-01-01 (KH 2), 2024-12-31 (KH 7).

## Bẫy CHUNG cho cả 3 bộ ẩn

- VP 'CT' (Can Tho) không có nhân viên, DienThoai NULL. Cây quản lý sâu 4 tầng; 2 PGD cùng lương 42 000 000; nhiều trưởng phòng cùng lương.
- NV vào làm 2024-02-29 (Ke toan), 2024-12-31 và 2025-01-01 (ranh giới năm).
- 2–3 NV kinh doanh không phụ trách khách nào.
- 3 khách cuối (MaKH lớn nhất) MaNVPhuTrach NULL, hạn mức 0, không có đơn; thêm vài khách CÓ NV phụ trách nhưng không đặt đơn.
- Vài khách có đơn nhưng không có thanh toán nào; khách thanh toán một phần / tách 2 lần. Không khách nào có tổng thanh toán > tổng đơn đã giao (bài "công nợ" luôn ≥ 0).
- Khách có thể có đơn đặt TRƯỚC ngày vào làm của NV đang phụ trách (khách được bàn giao) — đừng ra bài giả định ngược lại.
- Dòng 7 'Do choi go' không có sản phẩm. 7–11 SP chưa từng bán (gồm SP tồn kho 0 'LR001'). SP tồn 0: LR001, TH003. SP 'TT002' có GiaBan = GiaNhap.
- Đơn đặt ngày 2023-01-01, 2023-06-30, 2023-12-31, 2024-01-01, 2024-02-29, 2024-03-01, 2024-12-31, 2025-01-01, 2025-11-19, **2025-11-20 (= hôm nay)**. Đơn giao trễ, đúng hạn (NgayGiao = NgayCanGiao), giao cùng ngày đặt.
- Một thanh toán ngày 2024-02-29.
- DonGia thường khác GiaBan.

## Bẫy RIÊNG từng bộ ẩn

### `cuahang_an1` — NULL và bản ghi không nối được
VanPhong 7, NhanVien 26, KhachHang 45, DongSanPham 7, SanPham 50, DonHang 95, ChiTietDonHang 148, ThanhToan 82.
- NV 1023, 1024 Email NULL. NV KD không có khách: 1025, 1026.
- KH NguoiLienHe NULL: 8, 16. KH DienThoai NULL: 10, 13, 31.
- KH không đơn (9 khách): 6, 8, 13, 21, 22, 28, 43, 44, 45 (43–45 không có NV phụ trách). KH có đơn nhưng không thanh toán: 11, 14, 33, 40, 41, 42.
- SP NhaCungCap NULL: BG006, MB005, TH002, TT001. SP chưa bán: XM011–XM014, TT002, TT010, LR001, BG008.
- **Đơn 10001 (Da huy, 2023-01-01) không có dòng chi tiết nào** → INNER JOIN với ChiTietDonHang làm mất đơn này; COUNT đơn theo khách phải dùng LEFT JOIN.
- Giá bán cao nhất duy nhất TH001 2 760 000; thấp nhất XM013 70 000. Lương NVKD cao nhất duy nhất 1018 (17 500 000).

### `cuahang_an2` — giá trị trùng (ties) và biên
VanPhong 7, NhanVien 28, KhachHang 50, DongSanPham 7, SanPham 55, DonHang 100, ChiTietDonHang 150, ThanhToan 73.
- Lương NVKD cao nhất trùng 3 người: 1013, 1018, 1022 = 18 000 000; thấp nhất trùng 1016, 1020 = 9 000 000 → bắt `ORDER BY ... LIMIT 1`.
- NV 1024 vào làm đúng 2025-11-20 (hôm nay → thâm niên 0 năm).
- HanMucTinDung biên: KH 1, 2 = 50 000 000.00; KH 3 = 49 999 999.99; KH 4 = 50 000 000.01; hạn mức cao nhất 90 000 000 trùng 7 khách: 5, 6, 7, 9, 17, 18, 22; **KH 12 có NV phụ trách (1013), hạn mức 0 nhưng VẪN có 3 đơn**.
- **KH 9 MaNVPhuTrach NULL nhưng VẪN có đơn** → INNER JOIN qua NhanVien làm mất doanh số của KH 9.
- GiaBan cao nhất trùng: MB008, TT004 = 2 515 000. Thấp nhất trùng 3 SP: MB003, MB010, XM002 = 50 000 (đúng ngưỡng 50 000). SP GiaBan đúng 100 000 / 1 000 000: BG004, TT003. SoLuongTon đúng 100 (2 SP), = 1, = 0.
- SoTien thanh toán cao nhất trùng 3 khoản (3 khách khác nhau): 9/CK009001, 19/CK019001, 37/TM037001 = 36 005 000 (tạo bằng cách HẠ 2 khoản lớn nhất xuống, nên không khách nào trả thừa). Có thanh toán 2023-12-31, 2024-01-01, 2025-11-19.
- Dòng 7 'Do choi go' có MoTa (không NULL) nhưng vẫn không có SP. Không có NV Email NULL, không có KH NguoiLienHe/DienThoai NULL, không có NhaCungCap NULL.
- KH không đơn: 6, 10, 11, 13, 15, 17, 20, 48, 49, 50. Đơn 10100 đặt hôm nay.

### `cuahang_an3` — chuỗi: hoa/thường, khoảng trắng, trùng tên
VanPhong 7, NhanVien 27, KhachHang 46, DongSanPham 7, SanPham 48, DonHang 90, ChiTietDonHang 150, ThanhToan 69.
- **Trùng tên khách hàng:** KH 5 'Do choi Tuoi Tho' (Ha Noi) và KH 18 'Do choi Tuoi Tho' (Da Nang) → GROUP BY TenKH thay vì MaKH sẽ gộp sai. Thêm 'Cua hang Tuoi Tho', 'Kho Tuoi Tho' cho bài LIKE '%Tuoi Tho%'.
- **Trùng họ tên nhân viên:** 1014 và 1021 cùng 'Pham Bao Linh' (HCM và DN).
- **Trùng tên sản phẩm:** XM001 và XM005 cùng 'Xe Vespa 1:24' (khác mã).
- Hoa/thường: KH 10 'THE GIOI LAC HONG', KH 15 'singapore wing shop'; SP MB004 'MAY BAY BOEING 787 1:144', TH001 'bo duong ray n', XM003 'XE LAMBORGHINI 1:43'; NV 1019 HoTen 'HOANG KIM VIET'; NV 1017 Email 'HAI.VT17@CUAHANG.VN'. (So sánh = / LIKE không phân biệt hoa thường; dùng cho UPPER/LOWER/BINARY.)
- **Khoảng trắng thừa trong NguoiLienHe:** KH 12 '  Vo Minh Hieu ' (2 đầu), KH 20 'Trinh Minh Phuc  ' (cuối) → bài TRIM/LENGTH; collation utf8mb4_0900 là NO PAD nên `= 'Trinh Minh Phuc'` KHÔNG khớp nếu không TRIM.
- Điện thoại khác định dạng: KH 23 '090 123 4567', KH 24 '(+84) 912345678'.
- 13 SP (12 SP đầu + 1) cùng NhaCungCap 'Mo Hinh Viet'.
- Không có NULL ở Email/NguoiLienHe/DienThoai/NhaCungCap. KH không đơn: 3, 6, 7, 10, 13, 20, 34, 39, 44, 45, 46.
- GiaBan thấp nhất trùng 2 SP: MB008, XM004 = 55 000 (XM004 chưa từng bán). GiaBan cao nhất duy nhất MB007 2 525 000. Lương NVKD cao nhất duy nhất 1018 (16 000 000).

## Gợi ý khi viết bài
- Luôn ORDER BY đầy đủ (thêm khoá phụ như MaKH/MaSP) để kết quả xác định khi có giá trị trùng.
- "Tổng tiền đơn" = SUM(SoLuong * DonGia) từ ChiTietDonHang; nên quy định rõ có tính đơn 'Da huy' hay không.
- Bài "top N / cao nhất" nên yêu cầu lấy **tất cả** bản ghi đồng hạng (an2 sẽ bắt LIMIT 1).
- Bài đếm theo khách/nhân viên/dòng nên yêu cầu hiện cả số 0 (LEFT JOIN + COUNT(cột phải)).
