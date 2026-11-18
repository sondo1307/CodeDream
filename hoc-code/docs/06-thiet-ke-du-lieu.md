# Thiết kế dữ liệu và từ điển dữ liệu

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Quyết định liên quan | [ADR-0003 Lưu file JSON](adr/0003-luu-file-json.md) |

## 1. Tổng quan kho dữ liệu

| Kho | Đường dẫn | Định dạng | Trong git | Chứa dữ liệu cá nhân | Ghi bởi |
| --- | --- | --- | --- | --- | --- |
| Nội dung chương | `Data/chuong/<chuong>/chuong.json` | JSON | ✅ | Không | Người soạn bài |
| Đề bài | `Data/chuong/<chuong>/bai/<bai>.json` | JSON | ✅ | Không | Người soạn bài |
| Test ẩn | `Data/chuong/<chuong>/test-an/<bai>.json.gz` (+ `_so-luong.json`) | JSON nén gzip | ✅ | Không | Công cụ sinh test |
| Bộ chấm riêng | `Data/chuong/<chuong>/kiem-tra/<bai>.py` | Python | ✅ | Không | Người soạn bài |
| Gợi ý soạn sẵn theo bài | `Data/chuong/<chuong>/goi-y/<bai>.json` | JSON | ✅ | Không | Người soạn bài |
| Gợi ý chung | `Data/goi-y-chung.json` | JSON | ✅ | Không | Người soạn bài |
| CSDL mẫu SQL | `Data/sql/csdl/<ten>.sql` | SQL | ✅ | Không (dữ liệu tự soạn) | Người soạn bài |
| Bài nộp | `du-lieu/bai-nop/<userId>.jsonl` | JSON Lines, chỉ ghi thêm | ❌ | **Có** (code của học sinh, gắn tài khoản) | Máy chủ |
| Phiên Robo + hạn mức | `du-lieu/phien/<mã học viên>.jsonl` | JSON Lines, chỉ ghi thêm | ❌ | **Có** (câu hỏi, code) | Máy chủ |
| Hỏi thầy cô | `du-lieu/hoi-dap.json` | JSON (ghi file tạm rồi đổi tên) | ❌ | **Có** (họ tên, tin nhắn, code) | Máy chủ |
| MySQL chấm bài | `du-lieu/mysql/` | Thư mục dữ liệu MySQL | ❌ | Không | MySQL |
| Bí mật | `api-keys.json` | JSON | ❌ | Không (là bí mật) | Vận hành |
| Kết quả kiểm thử Robo | `KiemThu/ket-qua-*.json` | JSON | ❌ | Không | Bộ kiểm thử |
| Nguồn soạn bài | `NguonBai/` (lời giải mẫu, bộ sinh test, ghi chú) | Python, SQL, MD | ✅ | Không | Người soạn bài |

Dữ liệu **gốc** về người dùng (tài khoản, mật khẩu, vai trò, học viên, lớp, SĐT phụ huynh) nằm ở **QLĐT**, không sao chép sang web học code. Web học code chỉ giữ `userId`, họ tên (trong cookie và câu hỏi), `hocVienId`, `lopId`.

## 2. Mô hình khái niệm

```
(QLĐT) NguoiDung 1 ── 0..1 HocVien n ── m Lop m ── n NguoiDay(NguoiDung)
                │
                ├── 1 ── n BaiNop ── n ── 1 BaiHoc n ── 1 Chuong
                ├── 1 ── n SuKienPhien (theo BaiHoc)
                └── 1 ── n CauHoiThayCo 1 ── n TinNhanHoiDap
                                        └── n TestDaChay (≤ 30)
```

## 3. Từ điển dữ liệu

### 3.1 `ChuongHoc` (`chuong.json`)

| Trường | Kiểu | Bắt buộc | Mô tả |
| --- | --- | --- | --- |
| `id` | string | ✅ | Trùng tên thư mục, ví dụ `basic-c01`, `sql-c03`, `tp-a2` |
| `ten` | string | ✅ | Tên hiển thị |
| `thuTu` | int | ✅ | Thứ tự trên trang chủ |
| `nhomTuoi` | string | ✅ | `cap1` \| `cap2` \| `cap3` \| `daihoc` |
| `codeMau` | map<ngôn ngữ, string> | ✅ | Code khung cho từng ngôn ngữ |
| `khaiNiemChuaDay` | string[] | ✅ | Robo không được dùng các khái niệm này |
| `bacGoiYToiDa` | int 1–4 | | Mặc định 3 |
| `gioiThieu` | markdown | | "Kiến thức cần nhớ" |

### 3.2 `BaiHoc` (`bai/<id>.json`)

| Trường | Kiểu | Bắt buộc | Mô tả |
| --- | --- | --- | --- |
| `id` | string | ✅ | Mã bài, duy nhất toàn hệ thống |
| `tieuDe`, `moTaNgan` | string | ✅ | |
| `deBai` | markdown | ✅ | Có thể có bảng |
| `tests` | `{dauVao, mongDoi}[]` | ✅ | Ví dụ công khai. Bài SQL: `dauVao` có dòng `@csdl <tên>` (và `@kiemtra <SELECT>`) |
| `soSanh` | enum | | `token` (mặc định) \| `so-thuc` \| `dong` \| `kiem-tra` \| `bang` \| `bang-thu-tu` |
| `doKho` | int 1–5 | | Số sao |
| `maGoc` | string | | Mã bài trên oj.codedream |
| `thuTu` | int | | Thứ tự trong chương |
| `bacGoiYToiDa` | int 1–4 | | Ghi đè giá trị của chương |
| `goiYSoanSan` | `GoiYSoanSan[]` | | Không bao giờ gửi xuống trình duyệt |

**Không có trường lời giải** — ràng buộc thiết kế (FR-BH-04).

### 3.3 `GoiYSoanSan`

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `loai` | `WA` \| `CE` \| `RE` \| `TLE` | Loại lỗi áp dụng |
| `bac` | int | Bậc gợi ý |
| `noiDung` | markdown | Nội dung gợi ý |
| `dauVao` | string? | WA/RE: đầu vào của test sai |
| `nhan` | string? | WA: đầu ra học sinh nhận được |
| `chua` | string? | CE/RE: thông báo lỗi chứa đoạn này (không phân biệt hoa thường) |
| `ngonNgu` | string[]? | Chỉ áp dụng cho các ngôn ngữ này |

### 3.4 `BaiNop` (một dòng trong `bai-nop/<userId>.jsonl`)

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `id` | string(12) | Ngẫu nhiên |
| `baiId` | string | |
| `ngonNgu` | string | `python`, `cpp`, `sql`… |
| `code` | string | Code đã nộp (≤ 50.000 ký tự) |
| `loai` | `AC`\|`WA`\|`CE`\|`RE`\|`TLE` | Kết quả tổng |
| `soDung`, `tong` | int | Số test đúng / tổng |
| `thoiGianMs` | int | Thời gian chạy lâu nhất |
| `luc` | ISO 8601 | Thời điểm nộp (UTC) |

Giá trị suy ra `TrangThaiBai`: `trangThai` (`dung`/`sai`), `soLanNop`, `totNhat`, `tong`, `lanCuoi`.

### 3.5 `SuKienPhien` (một dòng trong `phien/<mã>.jsonl`)

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `loai` | `tin` \| `xoa-lich-su` \| `trang-thai` \| `han-muc` | Loại sự kiện |
| `luc` | ISO 8601 | |
| `baiId` | string? | |
| `tin` | `{laHocSinh, noiDung, luc, hien}`? | Tin đã hiện trong khung chat |
| `vaoLichSu` | bool? | Tin có nằm trong hội thoại gửi model |
| `trangThai` | `TrangThaiPhien`? | Bộ đếm gợi ý, phân tích (xem `PhienStore.cs`) |
| `them` | int? | `han-muc`: +1 khi hỏi, −1 khi hoàn lượt |

Tên file: `userId` (đã đăng nhập) hoặc mã cookie `hv`; chuỗi lạ thì băm SHA-256 để tên file an toàn.

### 3.6 `CauHoiThayCo` (phần tử trong `hoi-dap.json`)

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `id` | string(12) | |
| `hocSinhUserId`, `hocVienId` | Guid | Chủ câu hỏi |
| `hocSinhTen` | string | Lấy từ QLĐT lúc gửi |
| `lopId`, `lopTen` | Guid, string | Lớp lúc gửi |
| `nguoiDayIds` | Guid[] | Người dạy của lớp lúc gửi — dùng để phân quyền |
| `baiId`, `baiTen`, `ngonNgu` | string | |
| `code` | string | Code mới nhất (≤ 20.000) |
| `ketQuaCham`, `thongBaoLoi` | string | ≤ 4.000 ký tự |
| `tests` | `TestDaChay[]` | ≤ 30, ưu tiên test sai |
| `goiYCuaRobo` | string[] | ≤ 3, mỗi cái ≤ 600 ký tự |
| `trangThai` | `moi` \| `dang-trao-doi` \| `da-xong` | |
| `taoLuc`, `capNhatLuc`, `hocSinhDocLuc`, `thayCoDocLuc` | ISO 8601 | Dùng tính số tin chưa đọc |
| `tinNhan` | `TinNhanHoiDap[]` | `{id, tu: hoc-sinh|thay-co, nguoiGuiId, tenNguoiGui, noiDung ≤ 2000, code?, luc}` |

## 4. Vòng đời và lưu giữ dữ liệu

| Dữ liệu | Thời hạn lưu đề xuất | Hiện trạng | Hành động khi hết hạn |
| --- | --- | --- | --- |
| Bài nộp | Suốt thời gian học viên học + 2 năm | Giữ vô thời hạn | Ẩn danh hoá (đổi `userId` → mã băm) hoặc xoá file |
| Phiên Robo | 12 tháng | Giữ vô thời hạn | Xoá file |
| Câu hỏi thầy cô | Suốt khoá học + 1 năm | Giữ vô thời hạn | Xoá phần tử |
| Log máy chủ | 90 ngày | Theo cấu hình log | Xoá |
| Kết quả kiểm thử Robo | Không giới hạn | — | — |

Thời hạn cần chủ dự án quyết và ghi vào chính sách bảo vệ dữ liệu (xem [SEC §4](10-bao-mat-va-rui-ro.md)). Hiện chưa có công cụ xoá tự động.

## 5. Sao lưu

Toàn bộ thư mục `src/CodeDream.HocCode/du-lieu/` (trừ `mysql/`, có thể tạo lại từ `Data/sql/csdl`) và `api-keys.json`. Lịch và cách khôi phục ở [09-trien-khai-van-hanh.md §5](09-trien-khai-van-hanh.md).

## 6. Hướng chuyển sang CSDL quan hệ (khi cần)

| Bảng đề xuất | Từ | Khoá / chỉ mục |
| --- | --- | --- |
| `bai_nop` | `bai-nop/*.jsonl` | PK `id`; chỉ mục (`user_id`, `bai_id`, `luc`) |
| `phien_su_kien` | `phien/*.jsonl` | chỉ mục (`hoc_vien`, `bai_id`, `luc`) |
| `cau_hoi`, `tin_nhan`, `cau_hoi_test` | `hoi-dap.json` | chỉ mục (`lop_id`, `trang_thai`), (`hoc_sinh_user_id`) |
| `han_muc` | bộ nhớ + `phien` | (`khoa`, `ngay`) |
| `nhat_ky_truy_cap` | mới (PQ-04) | (`nguoi_xem`, `luc`) |

Viết công cụ chuyển một lần (đọc file → ghi bảng) và chạy song song một thời gian trước khi tắt lưu file.
