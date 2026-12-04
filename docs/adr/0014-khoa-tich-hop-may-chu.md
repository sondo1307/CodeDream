# ADR-0014: Tích hợp máy-chủ-gọi-máy-chủ bằng khoá chung trong header `X-Tich-Hop-Key`

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11-13 (khoá web học code ↔ QLĐT); 2026-11-17 (khoá web tuyển sinh); 2026-11-23 (lớp học online dùng chung khoá web học code). Ghi lại 2026-12-02
- **Hệ thống:** Tích hợp (QLĐT, HocCode, DeepCode, HocOnline, web tuyển sinh)
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Các hệ thống cần gọi nhau ở phía máy chủ, không qua người dùng: web học code và lớp học online hỏi QLĐT về học sinh, lớp, buổi; QLĐT hỏi web học code danh sách chương, bài và tiến độ bài tập; web tuyển sinh (không có mã trong repo) gửi lead cho QLĐT và nhờ web học code chấm bài test. Các hệ thống chạy trên cùng máy chủ hoặc cùng mạng, không có hạ tầng cấp chứng chỉ hay OAuth giữa máy chủ.

## Quyết định

- Mỗi cặp tích hợp dùng **một khoá bí mật dùng chung**, gửi trong header `X-Tich-Hop-Key`; bên nhận so sánh bằng `CryptographicOperations.FixedTimeEquals`. Khoá trống thì cả nhóm API tắt (503), sai khoá thì 401:

  | Nhóm API nhận | Khoá ở bên nhận | Bên gọi | Nguồn |
  | --- | --- | --- | --- |
  | QLĐT `/api/v1/tich-hop/hoc-code/*` | biến môi trường `TICH_HOP_HOC_CODE_KEY` | Web học code, lớp học online | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60` |
  | QLĐT `/api/v1/tich-hop/tuyen-sinh/*` | `TICH_HOP_TUYEN_SINH_KEY` | Web tuyển sinh | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64` |
  | Web học code `/api/tich-hop/qldt/chuong`, `/api/tich-hop/qldt/bai`, `/api/tich-hop/qldt/tien-do-bai` | `Qldt.KhoaTichHop` trong `api-keys.json` (cùng giá trị `TICH_HOP_HOC_CODE_KEY`) | QLĐT | `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:24-39`, `hoc-code/src/CodeDream.HocCode/Program.cs:520-538` |
  | Web học code `/api/tich-hop/tuyen-sinh/cham` | `TuyenSinh.KhoaTichHop` trong `api-keys.json` | Web tuyển sinh | `hoc-code/src/CodeDream.HocCode/Program.cs:487-499` |

- Bên gọi gắn header: web học code (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:129`), lớp học online (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:200`), QLĐT (`qldt/src/CodeDream.Api/Services/HocCodeClient.cs:39`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:48`).
- Lớp học online dùng **đúng khoá** `TICH_HOP_HOC_CODE_KEY` của web học code, đặt ở `Qldt.KhoaTichHop` trong `bi-mat.json` (`hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:16`).
- Các API nhận khoá ở web học code bỏ qua bước bắt đăng nhập (`hoc-code/src/CodeDream.HocCode/Program.cs:158-165`) nhưng vẫn qua bộ lọc mạng ([ADR-0006](0006-truy-cap-qua-tailscale.md), [ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md)).
- Tạo và đồng bộ khoá: `scripts/codedream.py` sinh khoá ngẫu nhiên `secrets.token_urlsafe(32)` khi cả hai bên còn trống, điền chỗ trống theo bên đã có, lệch thì chỉ báo lỗi, không ghi đè (`scripts/codedream.py:481-524`, `scripts/codedream.py:588-619`).
- Lưu khoá: không đưa lên git (`.gitignore:39-40`, `.gitignore:62`, `qldt/.gitignore:3`). Máy chủ Linux ghi khoá vào `/etc/codedream/qldt.env` quyền 600, thư mục 700 (`hoc-code/trien-khai/cai-dat-linux.sh:131-135`); Windows truyền qua biến môi trường của tiến trình QLĐT (`hoc-code/trien-khai/chay-server.ps1:66`).

## Các phương án đã cân nhắc

Không có ghi chép trong code, commit hay README về các phương án đã so sánh. ⚠️ Cần xác nhận.

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **Khoá chung trong header** (đang dùng) | Đơn giản, không cần hạ tầng; tắt cả nhóm bằng cách để trống khoá | Một khoá cho nhiều bên gọi; không phân quyền theo bên gọi; không hết hạn, không chống phát lại |

## Hệ quả

- **Một khoá, nhiều quyền:** ai có `TICH_HOP_HOC_CODE_KEY` gọi được **mọi** route của nhóm `/api/v1/tich-hop/hoc-code/*`, kể cả đặt lại mật khẩu học sinh `POST /api/v1/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau` (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:167`), dù lớp học online không dùng route này. Cùng khoá đó cũng mở các API `/api/tich-hop/qldt/*` của web học code.
- Đổi khoá phải đổi đồng thời ở `.env` QLĐT, `api-keys*.json` và `bi-mat*.json`; code không có cơ chế xoay khoá hay nhiều khoá song song.
- Khoá đi trong header HTTP; chỉ an toàn khi đường gọi là `localhost` hoặc được mã hoá. Khi web học code mở qua Cloudflare ([ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md)), các API nhận khoá tới được từ Internet, chỉ còn khoá bảo vệ.
- Web tuyển sinh không có mã trong repo; hai khoá `TICH_HOP_TUYEN_SINH_KEY` (QLĐT) và `TuyenSinh.KhoaTichHop` (web học code) là hai ô cấu hình riêng, code không cho biết có cùng giá trị hay không.
- Các rủi ro trên được ghi ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md); đặc tả từng API ở [07.4-API-tich-hop.md](../07.4-API-tich-hop.md).

## Nguồn

- Commit `ad6bae7` (2026-11-13, lần đầu xuất hiện `X-Tich-Hop-Key` trong lịch sử repo), `c4f3fb7` (2026-11-17, lần đầu xuất hiện `TICH_HOP_TUYEN_SINH_KEY`), `fca9bc2` (2026-11-23, lớp học online).
- `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:14-60`, `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:24-39`.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này, và có cân nhắc mTLS, OAuth client credentials hay khoá riêng cho từng bên gọi không? | Chủ dự án | Hồ sơ ADR |
| 2 | Có tách khoá riêng cho lớp học online (chỉ mở các route nó dùng) không? | Trưởng nhóm phát triển | Giảm quyền của một khoá bị lộ |
| 3 | Web tuyển sinh chạy ở đâu, gọi QLĐT và web học code qua đường nào (localhost, Tailscale, Internet)? | Chủ dự án / đơn vị làm web tuyển sinh | Khoá có đi qua mạng không mã hoá không |
| 4 | Quy trình xoay khoá khi nghi lộ là gì? | Vận hành | Ứng phó sự cố |
