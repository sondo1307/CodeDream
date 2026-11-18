# Bộ tài liệu dự án · CodeDream Học Code (Robo)

Bộ tài liệu chuẩn hoá cho dự án web học code có trợ giảng AI "Robo". Cấu trúc theo các chuẩn phổ biến trong phát triển phần mềm:

| Chuẩn tham chiếu | Dùng cho |
| --- | --- |
| ISO/IEC/IEEE 29148:2018 (Requirements engineering) | Cấu trúc BRD → URD (StRS) → SRS, cách viết yêu cầu, thuộc tính yêu cầu |
| IIBA BABOK v3 | Phân tích nghiệp vụ, bên liên quan, phạm vi |
| ISO/IEC 25010:2023 (Product quality) | Phân loại yêu cầu phi chức năng |
| ISO/IEC/IEEE 12207 · 15289 | Vòng đời và danh mục tài liệu của dự án |
| ISO/IEC/IEEE 29119-3 | Kế hoạch kiểm thử, ca kiểm thử, báo cáo |
| C4 model · arc42 | Mô tả kiến trúc |
| OWASP ASVS 4.0 · OWASP Top 10 | Yêu cầu và rà soát bảo mật |
| Luật Bảo vệ dữ liệu cá nhân 2025, Nghị định 13/2023/NĐ-CP | Dữ liệu cá nhân, đặc biệt của trẻ em |
| Conventional Commits · SemVer · Keep a Changelog | Quy trình mã nguồn và phát hành |

## Danh mục tài liệu

| Mã | Tài liệu | Trả lời câu hỏi | Người đọc chính |
| --- | --- | --- | --- |
| [BRD](01-BRD.md) | Tài liệu yêu cầu nghiệp vụ | Vì sao làm, cho ai, đo thành công thế nào, phạm vi | Ban giám đốc, chủ dự án |
| [URD](02-URD.md) | Tài liệu yêu cầu người dùng | Từng nhóm người dùng cần làm được gì (use case, user story) | Thầy cô, BA, kiểm thử |
| [SRS](03-SRS.md) | Đặc tả yêu cầu phần mềm | Hệ thống phải làm gì, chính xác đến từng quy tắc và giới hạn | Lập trình, kiểm thử |
| [PQ](04-ma-tran-phan-quyen.md) | Ma trận phân quyền | Ai được xem/làm gì, ở trang, API và dữ liệu nào | Lập trình, bảo mật, quản lý |
| [SAD](05-kien-truc.md) | Tài liệu kiến trúc | Hệ thống gồm những khối nào, nối với nhau ra sao | Lập trình, vận hành |
| [DD](06-thiet-ke-du-lieu.md) | Thiết kế dữ liệu | Lưu gì, ở đâu, giữ bao lâu | Lập trình, vận hành, pháp chế |
| [API](07-dac-ta-api.md) | Đặc tả API | Danh sách endpoint, đầu vào, đầu ra, mã lỗi | Lập trình, hệ thống tích hợp |
| [TP](08-ke-hoach-kiem-thu.md) | Kế hoạch kiểm thử | Kiểm gì, bằng cách nào, khi nào là đạt | Kiểm thử, lập trình |
| [OPS](09-trien-khai-van-hanh.md) | Triển khai và vận hành | Cài, chạy, sao lưu, xử lý sự cố | Vận hành |
| [SEC](10-bao-mat-va-rui-ro.md) | Bảo mật, dữ liệu cá nhân và rủi ro | Mối đe doạ, biện pháp, sổ rủi ro | Chủ dự án, bảo mật |
| [DEV](11-quy-trinh-phat-trien.md) | Quy trình phát triển | Nhánh, commit, review, Definition of Done, phát hành | Lập trình |
| [RTM](12-ma-tran-truy-vet.md) | Ma trận truy vết yêu cầu | Mỗi mục tiêu nghiệp vụ → yêu cầu → code → kiểm thử | Chủ dự án, kiểm thử |
| [ADR](adr/) | Hồ sơ quyết định kiến trúc | Vì sao chọn cách làm hiện tại | Lập trình |
| [Mẫu](mau/) | Biểu mẫu | Yêu cầu thay đổi, báo lỗi, biên bản nghiệm thu | Mọi người |

Thuật ngữ dùng chung: [00-thuat-ngu.md](00-thuat-ngu.md).

## Quan hệ giữa các tài liệu

```
BRD (BR-xx: mục tiêu nghiệp vụ)
 └─► URD (UR-xx: người dùng cần gì)
      └─► SRS (FR-xx chức năng, NFR-xx phi chức năng)
           ├─► Ma trận phân quyền, Kiến trúc, Dữ liệu, API  (thiết kế)
           └─► Kế hoạch kiểm thử (TC-xx)
RTM nối tất cả các mã trên với nhau và với file code.
```

## Quy ước

- **Mã yêu cầu** không tái sử dụng. Yêu cầu bỏ đi thì đánh dấu `~~Huỷ~~` kèm ngày, không xoá dòng.
- **Mức ưu tiên** theo MoSCoW: `M` (Must – bắt buộc), `S` (Should – nên có), `C` (Could – có thì tốt), `W` (Won't – không làm ở giai đoạn này).
- **Trạng thái yêu cầu:** `Đề xuất` → `Đã duyệt` → `Đã làm` → `Đã kiểm thử`. Hầu hết yêu cầu trong bộ này được viết ngược từ phiên bản đang chạy (tháng 11/2026), nên trạng thái mặc định là `Đã làm`, trừ chỗ ghi khác.
- **Ngôn ngữ:** tiếng Việt; tên trong code giữ nguyên (`BaiNopStore`, `/api/nop`...).
- **Nguồn sự thật:** khi tài liệu và code lệch nhau, mở yêu cầu thay đổi ([mẫu](mau/yeu-cau-thay-doi.md)) để quyết định bên nào đúng, rồi sửa bên còn lại trong cùng một PR.
- `README.md` ở gốc repo là hướng dẫn cài đặt nhanh; bộ `docs/` là tài liệu chính thức.

## Lịch sử phiên bản bộ tài liệu

| Phiên bản | Ngày | Nội dung | Người soạn |
| --- | --- | --- | --- |
| 1.0 | 18/11/2026 | Bản đầu, viết từ code nhánh `them-667-bai-tien-do-giao-dien` (commit `b981a3c`) | Claude Code, chủ dự án duyệt |

## Phê duyệt

| Vai trò | Họ tên | Ngày | Chữ ký |
| --- | --- | --- | --- |
| Chủ dự án (Product Owner) | | | |
| Đại diện giáo viên | | | |
| Trưởng nhóm kỹ thuật | | | |
