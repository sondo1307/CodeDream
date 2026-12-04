# RTM · Ma trận truy vết yêu cầu — Hệ sinh thái CodeDream

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | CD-DOC-12-RTM |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026, vốn chỉ truy vết web học code) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án (và đại diện giáo viên cho các liên kết UR) — xem [Câu hỏi mở](#câu-hỏi-mở) |
| Trạng thái | Bản nháp chờ duyệt |
| Người đọc chính | Chủ dự án, kiểm thử viên, lập trình viên mới; về sau là hồ sơ cho đối tác / cơ quan quản lý |
| Chuẩn tham chiếu | ISO/IEC/IEEE 29148 (truy vết yêu cầu hai chiều), ISO/IEC/IEEE 29119-3 (liên kết ca kiểm thử – yêu cầu) |
| Tài liệu nguồn | [BRD](01-BRD.md) · [URD](02-URD.md) · [SRS chung](03-SRS.md) · [SRS HC](03.1-SRS-hoc-code.md) · [SRS QL](03.2-SRS-qldt.md) · [SRS HO](03.3-SRS-hoc-online.md) · [SRS TH](03.4-SRS-tich-hop.md) · [Kế hoạch kiểm thử](08-ke-hoach-kiem-thu.md) · [Bảo mật và rủi ro](10-bao-mat-va-rui-ro.md) |

## Phạm vi

Tài liệu nối mọi mã yêu cầu của năm thành phần trong monorepo — web học code (HC), phần riêng DeepCode (DC), quản lý đào tạo QLĐT (QL), lớp học online (HO), tích hợp giữa các hệ thống kể cả web tuyển sinh (TH) — theo chuỗi:

```
BR (01-BRD) ─► UR (02-URD) ─► FR (03.1–03.4) / NFR (03-SRS) ─► thành phần code (file) ─► TC (08) ─► mức độ
```

- **Có trong ma trận:** toàn bộ 47 BR, 114 UR, 499 FR, 107 NFR, 172 TC đang được định nghĩa trong bộ tài liệu ở thời điểm lập (đếm bằng quy tắc của `docs/cong-cu/kiem-tra-tai-lieu.cs`). Kiểm lại ngày 2026-12-03: script báo "995 mã định nghĩa" = 47 BR + 114 UR + 499 FR + 107 NFR + 172 TC + 56 RR (RR không đưa vào ma trận). Mọi mã UR và FR đều xuất hiện ít nhất một lần.
- **Không có trong ma trận:** mã rủi ro RR (liên kết rủi ro ↔ biện pháp nằm trong [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md)); danh mục kiểm thử bảo mật S-01… của [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md) (không phải mã yêu cầu). Web tuyển sinh không có mã trong repo nên chỉ truy vết tới API phía HC và QLĐT.
- **Bảng đổi mã cũ → mới** (mã không tiền tố của bản 1.0 như `BR-03`, `FR-XT-08`) chỉ nằm ở [mục 7](#7-bảng-đổi-mã-cũ--mới) của tài liệu này.
- Tài liệu **không định nghĩa mã mới**; mọi mã ở đây được định nghĩa ở tài liệu sở hữu (BR → 01, UR → 02, FR → 03.x, NFR → 03, TC → 08).

## 0. Cách lập và cách đọc

### 0.1 Cách lập từng liên kết

| Liên kết | Cơ sở | Ký hiệu |
| --- | --- | --- |
| UR ↔ FR/NFR (mặc định) | Dòng định nghĩa UR và dòng định nghĩa FR/NFR **trích cùng một đoạn mã nguồn** (cùng file, khoảng dòng giao nhau) — tức cùng chức năng trong code. Lập bằng máy từ cột "Nguồn" của tài liệu sở hữu. | không ký hiệu |
| UR ↔ FR (bổ sung tay) | Hai dòng trích đoạn mã khác nhau, nhưng tiêu chí chấp nhận của UR nêu đúng hành vi mà FR quy định (ví dụ UR "trạng thái từng bài lấy từ lịch sử nộp" ↔ FR "tính trạng thái bài từ lịch sử nộp"). Mỗi cặp được chọn bằng cách đọc nội dung hai dòng (không có biên bản đối chiếu từng cặp); chỉ một số cặp được kiểm lại trong code, ví dụ khoá Robo khi đang thi `hoc-code/src/CodeDream.HocCode/Program.cs:411-414`, liên kết "Hỏi đáp học code" từ menu QLĐT `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:130`. ⚠️ Cần xác nhận: người duyệt URD xem lại các cặp này. | `†` sau mã |
| BR ↔ UR, BR ↔ FR/NFR (mặc định) | Dòng BR và dòng UR/FR/NFR trích cùng đoạn mã nguồn. | không ký hiệu |
| BR ↔ FR/UR (theo nhóm) | FR không trích chung đoạn mã nào với BR: gán BR theo **nhóm chức năng** (tiền tố module, ví dụ mọi `HO-FR-CB-*` → mục tiêu giám sát tập trung). UR không trích chung đoạn mã với BR: lấy BR theo nhóm của các FR cùng hệ thống nối với UR. Không lập bảng ánh xạ module → BR riêng: BR gán cho từng FR đọc ở cột BR của [mục 3](#3-truy-vết-fr--thành-phần-code--kiểm-thử) (mã có `°`). ⚠️ Cần xác nhận: Ban giám đốc / chủ dự án duyệt cách gán này. | `°` sau mã |
| BR ↔ FR/NFR (qua UR) | Chỉ khi FR/NFR không có BR theo hai cách trên (module chưa gán nhóm, ví dụ web/app QLĐT, NFR): thừa kế BR của các UR nối với nó. Không thừa kế khi đã có BR trực tiếp, vì UR thường trích cả một nhóm route rộng và sẽ kéo theo BR không liên quan. | không ký hiệu |
| FR/NFR ↔ TC | Lấy nguyên cột "Yêu cầu" của từng ca trong [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md). | `(đx)` = ca **Đề xuất** (chưa có test); không ký hiệu = ca **Đã làm** (test tự động đã có trong repo, kể cả E2E HO chưa chạy) |
| Mức độ | Chép nguyên cột mức độ của dòng định nghĩa trong tài liệu sở hữu, kể cả ghi chú kèm theo (ví dụ "Đã làm (stub)", "Đã làm — đang tắt"): **Đã làm** (có trong code) / **Đề xuất** (chưa có). Ghi chú cho biết phần đã làm chưa dùng được khi chạy (tắt bằng cờ, stub, bản phát triển). | — |

Không dùng liên kết "gần nhau" (hai đoạn mã cách nhau vài dòng), vì route kề nhau thường khác chức năng, ví dụ sửa khoá học và xoá khoá học nằm sát nhau nhưng đòi quyền khác nhau (`qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:73-79`). Lần thử ghép theo khoảng cách 5 dòng không được lưu kết quả nên không nêu số liệu.

### 0.2 Viết tắt đường dẫn trong cột "Thành phần code"

Cột chỉ ghi file (không ghi dòng; dòng chính xác nằm ở dòng định nghĩa FR/NFR trong tài liệu sở hữu). Tối đa 4 file, còn lại ghi `(+n)`.

| Viết tắt | Thư mục (tính từ gốc repo) |
| --- | --- |
| `hc/` | `hoc-code/src/CodeDream.HocCode/` |
| `hct/` | `hoc-code/tests/CodeDream.HocCode.Tests/` |
| `qa/` | `qldt/src/CodeDream.Api/` |
| `qu/` | `qldt/src/CodeDream.Ui/` |
| `qs/` | `qldt/src/CodeDream.Shared/` |
| `qm/` | `qldt/src/CodeDream.Mobile/` |
| `ho/` | `hoc-online/src/CodeDream.HocOnline/` |
| `hot/` | `hoc-online/tests/` |

### 0.3 Cách đọc ô trống

- Cột UR ghi "— (không có UR)": FR là yêu cầu kỹ thuật / hệ thống, URD chưa có nhu cầu người dùng nào trích chung mã hay nêu đúng hành vi đó (55 FR, xem [mục 5.3](#53-khoảng-trống-truy-vết)).
- Cột FR của bảng UR ghi "⚠️ Cần xác nhận": UR chưa có FR nào hiện thực (6 UR).
- Cột TC ghi "—": chưa có ca kiểm thử nào trong 08 nhận FR/NFR này ở cột "Yêu cầu".

## 1. Tổng quan BR → UR → FR

Mỗi mục tiêu nghiệp vụ, các UR phục vụ nó, số FR nối tới (trực tiếp, theo nhóm `°` hoặc qua UR), số FR trong đó đã có ít nhất một ca kiểm thử tự động, và các NFR liên quan. Mức độ là mức độ của BR trong [01-BRD.md](01-BRD.md).

| BR | Mục tiêu | UR | Số FR | FR có TC tự động | NFR | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| HC-BR-01 | Học sinh được trợ giảng AI "Robo" gợi ý ngay khi bí, mà không bị đưa … | HC-UR-HS-07°, HC-UR-HS-08, HC-UR-HS-09°, HC-UR-VH-02° | 14 | 12/14 | HC-NFR-01, HC-NFR-29, HC-NFR-30 | Đã làm |
| HC-BR-02 | Chất lượng gợi ý đủ tốt để học sinh tự sửa được bài | HC-UR-VH-03 | 2 | 2/2 | HC-NFR-30 | Đã làm |
| HC-BR-03 | Kho bài luyện tập lớn, chấm tự động, khớp giáo trình | HC-UR-HS-02°, HC-UR-HS-03 | 13 | 10/13 | HC-NFR-04, HC-NFR-09 | Đã làm |
| HC-BR-04 | Thầy cô theo dõi được tiến độ làm bài của từng lớp mình phụ trách | HC-UR-HS-04, HC-UR-HS-05°, HC-UR-GV-06, HC-UR-GV-07° | 7 | 7/7 | — | Đã làm |
| HC-BR-05 | Học sinh hỏi được thầy cô ngay trên trang làm bài, kèm đủ ngữ cảnh; … | HC-UR-HS-10, HC-UR-HS-11°, HC-UR-GV-01, HC-UR-GV-02°, HC-UR-GV-03, HC-UR-GV-04°, HC-UR-QT-01° | 12 | 9/12 | HC-NFR-13, TH-NFR-07 | Đã làm |
| HC-BR-06 | Chi phí AI trong tầm kiểm soát | HC-UR-HS-06, HC-UR-HS-07°, HC-UR-HS-08, HC-UR-HS-09°, HC-UR-GV-10°, HC-UR-VH-02° | 19 | 16/19 | HC-NFR-01, HC-NFR-11, HC-NFR-31 | Đã làm |
| HC-BR-07 | Code học sinh không làm hại máy chủ; chỉ người trong mạng được phép … | HC-UR-HS-02°, HC-UR-HS-03, HC-UR-VH-04 | 11 | 7/11 | HC-NFR-07, HC-NFR-09, HC-NFR-21, HC-NFR-22, HC-NFR-23, HC-NFR-36 | Đã làm |
| HC-BR-08 | Học sinh chỉ học chương thuộc khoá mình đăng ký (theo QLĐT) | HC-UR-HS-01, DC-UR-HS-02 | 4 | 4/4 | TH-NFR-04 | Đã làm |
| HC-BR-09 | Thầy cô tổ chức bài kiểm tra có giờ trên web học code | HC-UR-HS-15, HC-UR-GV-09, HC-UR-QT-01° | 10 | 10/10 | — | Đã làm |
| HC-BR-10 | Thầy cô tự soạn, sửa bài trên web, không cần sửa file JSON | HC-UR-GV-08 | 5 | 5/5 | — | Đã làm |
| HC-BR-11 | Giữ động lực học hằng ngày | HC-UR-HS-01, HC-UR-HS-14, HC-UR-HS-16, HC-UR-GV-12 | 9 | 9/9 | — | Đã làm |
| HC-BR-12 | Khoá SQL có máy chấm MySQL riêng | HC-UR-HS-03, HC-UR-HS-12°, DC-UR-HS-03 | 8 | 1/8 | HC-NFR-09, HC-NFR-23, HC-NFR-24, HC-NFR-36, DC-NFR-04 | Đã làm |
| HC-BR-13 | Học sinh tự khôi phục tài khoản khi quên, không phải nhờ trung tâm | HC-UR-KH-02, HC-UR-KH-03, HC-UR-GV-05, TH-UR-HT-08° | 7 | 5/7 | HC-NFR-16, HC-NFR-20, QL-NFR-05 | Đã làm |
| HC-BR-14 | Dữ liệu học tập của học sinh (bài nộp, phiên chat Robo, hỏi đáp, lượt … | — | 1 | 0/1 | — | Đề xuất |
| DC-BR-01 | Vận hành thương hiệu thứ hai từ cùng một bộ mã, không phải merge giữa … | HC-UR-VH-01, HC-UR-VH-05, DC-UR-HS-01, DC-UR-HS-02, DC-UR-HS-03, DC-UR-VH-01, DC-UR-PH-01, QL-UR-PH-04 | 14 | 9/14 | DC-NFR-01, DC-NFR-02, DC-NFR-04, DC-NFR-07, QL-NFR-15 | Đã làm cho HC, QLĐT API/web, HO; **chưa** cho app di động |
| DC-BR-02 | DeepCode có kho bài và tên thương hiệu riêng | DC-UR-HS-01 | 4 | 4/4 | DC-NFR-01 | Đã làm |
| DC-BR-03 | Dữ liệu học sinh hai thương hiệu tách riêng | HC-UR-VH-01, HC-UR-VH-05, DC-UR-HS-01, DC-UR-HS-02, DC-UR-VH-01 | 5 | 5/5 | DC-NFR-01, DC-NFR-02 | Đã làm |
| DC-BR-04 | Học sinh DeepCode dùng được app di động QLĐT | DC-UR-PH-01, QL-UR-PH-04 | 3 | 0/3 | DC-NFR-07, QL-NFR-15 | Đề xuất |
| QL-BR-01 | Một nguồn dữ liệu duy nhất cho học viên, phụ huynh, khoá học, lớp, … | HC-UR-HS-01, QL-UR-QT-06°, QL-UR-QL-03°, QL-UR-GV-01°, QL-UR-HS-02°, TH-UR-HT-07 | 49 | 9/49 | TH-NFR-10 | Đã làm |
| QL-BR-02 | Điểm danh từng buổi và tự báo phụ huynh khi con vắng | QL-UR-GV-02, QL-UR-PH-02 | 7 | 0/7 | — | Đã làm |
| QL-BR-03 | Đánh giá học viên trong khoá và phiếu đánh giá cuối khoá | QL-UR-QL-01, QL-UR-GV-04, QL-UR-GV-05° | 7 | 2/7 | — | Đã làm |
| QL-BR-04 | Quản lý thanh toán, hoàn tiền, công nợ, nhắc phí | QL-UR-NV-03, QL-UR-PH-02 | 6 | 1/6 | — | Đã làm |
| QL-BR-05 | Tính lương giáo viên và khoản trừ lương (kể cả vào lớp online muộn) | QL-UR-QT-02, QL-UR-GV-07°, TH-UR-HT-10 | 15 | 6/15 | TH-NFR-05 | Đã làm |
| QL-BR-06 | Mỗi người chỉ thấy, sửa được dữ liệu đúng vai trò và lớp mình phụ … | QL-UR-KH-01°, QL-UR-KH-02°, QL-UR-KH-03°, QL-UR-QT-01°, QL-UR-QT-07, QL-UR-QT-08°, QL-UR-QL-01, QL-UR-NV-01, QL-UR-GV-02, QL-UR-GV-04, QL-UR-TG-01 | 17 | 1/17 | QL-NFR-18 | Đã làm |
| QL-BR-07 | Truy được ai đã làm gì với dữ liệu | QL-UR-QT-04 | 6 | 0/6 | QL-NFR-07, TH-NFR-01, TH-NFR-09 | Đã làm (một phần: không ghi khi request không có người đăng nhập, không ghi `ExecuteUpdate` / SQL thô, bỏ qua bảng `ThongBao`, `ThietBi`, `ZaloTinNhan`, `HangDoiKhoNgoai` — `qldt/src/CodeDream.Api/Data/NhatKy.cs:11-17`) |
| QL-BR-08 | Phụ huynh và học sinh tự xem thông tin học tập của con / của mình | QL-UR-PH-01, QL-UR-HS-01 | 4 | 0/4 | — | Đã làm |
| QL-BR-09 | Nhắc tự động qua Zalo OA, theo hai cơ chế: (a) nhắc theo lịch — lịch … | QL-UR-KH-03°, QL-UR-QT-03°, QL-UR-GV-05° | 18 | 0/18 | QL-NFR-19 | Đã làm |
| QL-BR-10 | Lưu file lớp, phiếu đánh giá trên máy chủ và/hoặc Google Drive | QL-UR-QT-05, QL-UR-GV-01° | 10 | 4/10 | — | Đã làm |
| QL-BR-11 | Quản lý công việc nội bộ: đơn từ, đơn nghỉ giáo viên, công việc, góp … | QL-UR-QT-08°, QL-UR-QL-03°, QL-UR-QL-04°, QL-UR-QL-05°, QL-UR-NV-04°, QL-UR-GV-06° | 21 | 8/21 | — | Đã làm |
| QL-BR-12 | CRM / tư vấn tuyển sinh nội bộ (lead, báo cáo tuyển sinh, lương sale) | QL-UR-NV-05 | 5 | 0/5 | — | Đã làm (tắt bằng cờ) |
| QL-BR-13 | Dữ liệu QLĐT được sao lưu định kỳ và khôi phục được | — | 0 | — | — | Đề xuất |
| HO-BR-01 | Dạy lớp online bằng hạ tầng video tự quản, gắn đúng lớp và buổi của … | HO-UR-HS-02, HO-UR-HS-09°, HO-UR-GV-01°, HO-UR-GV-07°, HO-UR-QT-01, TH-UR-HT-07 | 33 | 23/33 | TH-NFR-10 | Đã làm |
| HO-BR-02 | Điểm danh lớp online tự động, không nhập tay | HO-UR-HS-07°, HO-UR-GV-01°, HO-UR-GV-07° | 7 | 7/7 | — | Đã làm |
| HO-BR-03 | Ghi giờ vào lớp của giáo viên làm căn cứ tính lương / trừ lương | HO-UR-GV-11 | 3 | 3/3 | — | Đã làm |
| HO-BR-04 | Giúp giáo viên biết học sinh nào không tập trung, mà hạn chế dữ liệu … | HO-UR-HS-04°, HO-UR-HS-08, HO-UR-HS-09°, HO-UR-GV-10 | 26 | 23/26 | HO-NFR-10, HO-NFR-15 | Đã làm |
| HO-BR-05 | Công cụ lớp đủ dùng: chat trong buổi, ghi hình, thư mục lớp | HO-UR-HS-03, HO-UR-HS-04°, HO-UR-HS-05°, HO-UR-HS-09°, HO-UR-GV-01°, HO-UR-GV-02°, HO-UR-GV-03°, HO-UR-GV-04°, HO-UR-GV-05°, HO-UR-GV-06 | 35 | 33/35 | HO-NFR-13, HO-NFR-16, HO-NFR-18 | Đã làm |
| HO-BR-06 | Bắt buộc học sinh bật camera / chia sẻ màn hình theo cài đặt lớp | HO-UR-HS-04°, HO-UR-HS-06, HO-UR-GV-01°, HO-UR-GV-09° | 11 | 10/11 | — | Đã làm (chưa commit: ngày 2026-12-03 `git status` báo `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThietBi.cs` là file chưa theo dõi) |
| HO-BR-07 | File ghi hình, ảnh kiểm tra, thư mục lớp có thời hạn lưu | HO-UR-HS-03, HO-UR-HS-08, HO-UR-GV-06, HO-UR-GV-08 | 13 | 9/13 | HO-NFR-10, HO-NFR-11, HO-NFR-12, HO-NFR-13, HO-NFR-16, HO-NFR-18 | Đề xuất (cho ghi hình, thư mục lớp, ảnh AI đã gắn nhãn) |
| TH-BR-01 | Một tài khoản QLĐT dùng cho mọi hệ thống | HC-UR-KH-01, HC-UR-KH-04°, HC-UR-HS-13°, QL-UR-NV-02, HO-UR-HS-01° | 23 | 12/23 | HC-NFR-18, HC-NFR-19 | Đã làm |
| TH-BR-02 | Web tuyển sinh chấm được bài test đầu vào Python / C++ qua web học … | TH-UR-HT-01 | 5 | 0/5 | TH-NFR-01, TH-NFR-06 | Đã làm |
| TH-BR-03 | Lead từ web tuyển sinh vào thẳng QLĐT, không nhập lại | QL-UR-NV-05, TH-UR-HT-02, TH-UR-HT-03, TH-UR-HT-04° | 8 | 0/8 | — | Đã làm |
| TH-BR-04 | Giáo viên giao bài tập về nhà là bài trên web học code; QLĐT báo tiến … | QL-UR-GV-03, QL-UR-PH-03, TH-UR-HT-05, TH-UR-HT-06 | 7 | 5/7 | TH-NFR-05 | Đã làm |
| TH-BR-05 | QLĐT quyết khoá học nào mở chương nào trên web học code | QL-UR-QL-02, TH-UR-HT-05, TH-UR-HT-07 | 9 | 7/9 | TH-NFR-10 | Đã làm |
| TH-BR-06 | Thầy cô nhận câu hỏi của học sinh trong chuông thông báo QLĐT | HC-UR-HS-10, HC-UR-GV-01, TH-UR-HT-09 | 4 | 1/4 | HC-NFR-13, TH-NFR-07 | Đã làm |
| TH-BR-07 | Lớp online cập nhật điểm danh và giờ vào lớp giáo viên vào QLĐT | TH-UR-HT-10 | 8 | 8/8 | TH-NFR-05 | Đã làm |
| TH-BR-08 | API giữa các máy chủ chỉ cho bên được phép gọi | HC-UR-GV-11°, TH-UR-HT-01, TH-UR-HT-04° | 11 | 2/11 | TH-NFR-01, TH-NFR-09 | Đã làm |
| TH-BR-09 | Mỗi hệ thống gọi tích hợp có khoá riêng, thu hồi được riêng | HO-UR-GV-11 | 4 | 2/4 | TH-NFR-01, TH-NFR-09 | Đề xuất |

QL-BR-13 (sao lưu QLĐT) chưa có UR, FR nào nối tới — xem [Câu hỏi mở](#câu-hỏi-mở) số 7. Mức độ "Đề xuất" chép từ BRD; code đã có phần khôi phục khi cài đặt (nạp bản `pg_dump` vào CSDL của thương hiệu: `scripts/codedream.py:700-741`, `hoc-code/trien-khai/cai-dat-linux.sh:77-90`), chưa có sao lưu định kỳ — xem [Vấn đề mở](#vấn-đề-mở) số 6.

## 2. Truy vết UR → FR / NFR

Cột "BR" của UR: BR trích chung đoạn mã với UR, hoặc theo nhóm (`°`) qua các FR cùng hệ thống của UR. Cột "FR"/"NFR": các yêu cầu phần mềm hiện thực nhu cầu (`†` = gắn theo nội dung, xem mục 0.1).

### 2.1 Web học code (HC)

| UR | Nhu cầu | BR | FR | NFR | Mức độ |
| --- | --- | --- | --- | --- | --- |
| HC-UR-KH-01 | Là học sinh hoặc thầy cô, tôi muốn đăng nhập web học code bằng tài … | TH-BR-01 | HC-FR-XT-01, HC-FR-XT-02, HC-FR-XT-03, HC-FR-XT-04, HC-FR-XT-05, HC-FR-XT-09, TH-FR-XT-01, TH-FR-XT-02, TH-FR-XT-03, TH-FR-XT-05 | HC-NFR-18, HC-NFR-19, HC-NFR-20, HC-NFR-36 | Đã làm |
| HC-UR-KH-02 | Là học sinh quên mật khẩu, tôi muốn tự đặt mật khẩu mới bằng tên đăng … | HC-BR-13 | HC-FR-XT-06, TH-FR-MK-01, TH-FR-MK-04, TH-FR-DX-08 | HC-NFR-20, QL-NFR-05 | Đã làm |
| HC-UR-KH-03 | Là học sinh quên tên đăng nhập, tôi muốn tìm lại bằng họ tên và SĐT … | HC-BR-13 | HC-FR-XT-07, TH-FR-MK-03, TH-FR-MK-04 | HC-NFR-20, QL-NFR-05 | Đã làm |
| HC-UR-KH-04 | Là chủ trung tâm, tôi muốn khách chưa đăng nhập không xem được đề, … | TH-BR-01° | HC-FR-XT-09, TH-FR-KT-01 | — | Đã làm |
| HC-UR-HS-01 | Là học sinh, tôi muốn xem danh sách bài theo chương của khoá mình … | HC-BR-08, HC-BR-11, QL-BR-01 | HC-FR-TN-04, HC-FR-BH-02, HC-FR-BH-06, HC-FR-TD-03, HC-FR-TD-04, TH-FR-QM-02, TH-FR-QM-03, HC-FR-BH-01†, HC-FR-BH-07†, HC-FR-TD-02† | HC-NFR-13 | Đã làm |
| HC-UR-HS-02 | Là học sinh, tôi muốn mở một bài để đọc đề, chọn ngôn ngữ và viết code | HC-BR-03°, HC-BR-07° | HC-FR-BH-03, HC-FR-CC-01, HC-FR-BH-04† | HC-NFR-17 | Đã làm |
| HC-UR-HS-03 | Là học sinh, tôi muốn chạy thử code với ví dụ và đầu vào tự nhập, để … | HC-BR-03, HC-BR-07, HC-BR-12 | HC-FR-CC-01, HC-FR-CC-02, HC-FR-CC-03, HC-FR-CC-05, HC-FR-CC-06†, HC-FR-CC-09†, HC-FR-SQL-02† | HC-NFR-09, HC-NFR-23, HC-NFR-36 | Đã làm |
| HC-UR-HS-04 | Là học sinh, tôi muốn nộp bài để máy chấm với test ẩn và lưu vào tiến … | HC-BR-04 | HC-FR-CC-03, HC-FR-CC-04, HC-FR-CC-08, HC-FR-TD-01, HC-FR-DT-09, HC-FR-BH-05†, HC-FR-CC-06†, HC-FR-CC-07† | — | Đã làm |
| HC-UR-HS-05 | Là học sinh, tôi muốn xem lại các lần nộp của một bài và mở lại code … | HC-BR-04° | HC-FR-TD-03 | — | Đã làm |
| HC-UR-HS-06 | Là học sinh, tôi muốn bấm "Gợi ý" để nhận gợi ý tăng dần theo bậc | HC-BR-06 | HC-FR-RB-03, HC-FR-RB-04† | HC-NFR-31 | Đã làm |
| HC-UR-HS-07 | Là học sinh, tôi muốn bấm "Phân tích lỗi sai" để Robo đọc code và chỉ … | HC-BR-01°, HC-BR-06° | HC-FR-RB-02, HC-FR-RB-05 | — | Đã làm |
| HC-UR-HS-08 | Là học sinh, tôi muốn gõ câu hỏi tự do cho Robo mà Robo không đưa lời … | HC-BR-01, HC-BR-06 | HC-FR-RB-01, HC-FR-RB-09, HC-FR-RB-11, TH-FR-AI-03, HC-FR-RB-06†, HC-FR-RB-08†, HC-FR-RB-12† | HC-NFR-01, HC-NFR-11, HC-NFR-29 | Đã làm |
| HC-UR-HS-09 | Là học sinh, tôi muốn thấy lại lịch sử chat Robo khi mở lại bài | HC-BR-01°, HC-BR-06° | HC-FR-RB-14 | — | Đã làm |
| HC-UR-HS-10 | Là học sinh, tôi muốn gửi câu hỏi cho thầy cô của lớp, kèm code, kết … | HC-BR-05, TH-BR-06 | HC-FR-HD-01, HC-FR-HD-02, HC-FR-HD-03, HC-FR-HD-04, TH-FR-TB-01, TH-FR-DX-03 | HC-NFR-13, TH-NFR-07 | Đã làm |
| HC-UR-HS-11 | Là học sinh, tôi muốn nhắn tiếp với thầy cô trong câu hỏi đã gửi, kèm … | HC-BR-05° | HC-FR-HD-05 | — | Đã làm |
| HC-UR-HS-12 | Là học sinh làm bài SQL, tôi muốn xem cấu trúc và dữ liệu CSDL công … | HC-BR-12° | HC-FR-SQL-01, HC-FR-SQL-04, DC-FR-SQL-01, HC-FR-SQL-06† | — | Đã làm |
| HC-UR-HS-13 | Là học sinh, tôi muốn tự đổi mật khẩu khi đã đăng nhập | TH-BR-01° | HC-FR-XT-08, TH-FR-MK-02, TH-FR-MK-04 | QL-NFR-05 | Đã làm |
| HC-UR-HS-14 | Là học sinh, tôi muốn có thử thách mỗi ngày và theo dõi chuỗi ngày học | HC-BR-11 | HC-FR-TT-01, HC-FR-TT-02†, HC-FR-TT-03†, HC-FR-TT-04† | — | Đã làm |
| HC-UR-HS-15 | Là học sinh, tôi muốn làm bài kiểm tra có giờ mà thầy cô giao cho lớp | HC-BR-09 | HC-FR-DT-01, HC-FR-DT-05, HC-FR-DT-06, HC-FR-DT-07, HC-FR-DT-09, HC-FR-RB-13†, HC-FR-DT-08† | — | Đã làm |
| HC-UR-HS-16 | Là học sinh, tôi muốn chơi "Robo phiêu lưu" xen giữa các bài | HC-BR-11 | HC-FR-TN-01, HC-FR-PL-01, HC-FR-PL-02†, HC-FR-PL-03† | — | Đã làm (mặc định tắt với học sinh) |
| HC-UR-HS-17 | Là học sinh, tôi muốn dùng "Sân chơi SQL" để thử truy vấn tuỳ ý, có … | — | ⚠️ Cần xác nhận | — | Đã làm (chế độ `@ghi` của máy chấm) / Đề xuất (giao diện "Sân chơi SQL", chờ xác nhận) |
| HC-UR-GV-01 | Là thầy cô, tôi muốn nhận thông báo trên chuông QLĐT khi học sinh lớp … | HC-BR-05, TH-BR-06 | HC-FR-HD-04, TH-FR-DX-03 | HC-NFR-13, TH-NFR-07 | Đã làm |
| HC-UR-GV-02 | Là thầy cô, tôi muốn xem danh sách câu hỏi của các lớp mình phụ … | HC-BR-05° | HC-FR-HD-06, HC-FR-HD-09† | — | Đã làm |
| HC-UR-GV-03 | Là thầy cô, tôi muốn xem chi tiết câu hỏi: code, kết quả từng test, … | HC-BR-05 | HC-FR-HD-03 | — | Đã làm |
| HC-UR-GV-04 | Là thầy cô, tôi muốn trả lời và đổi trạng thái câu hỏi | HC-BR-05° | HC-FR-HD-07 | — | Đã làm |
| HC-UR-GV-05 | Là thầy cô, tôi muốn xem danh sách lớp và học viên lấy từ QLĐT, kèm … | HC-BR-13 | HC-FR-LOP-01, TH-FR-HS-03, TH-FR-HS-04, TH-FR-MK-01 | — | Đã làm |
| HC-UR-GV-06 | Là thầy cô, tôi muốn xem bảng tiến độ cả lớp theo từng bài | HC-BR-04 | HC-FR-LOP-02 | — | Đã làm |
| HC-UR-GV-07 | Là thầy cô, tôi muốn mở lịch sử nộp và code của một học viên ở một bài | HC-BR-04° | HC-FR-LOP-03 | — | Đã làm |
| HC-UR-GV-08 | Là thầy cô, tôi muốn soạn bài trên web: sửa đề, test ẩn, lời giải … | HC-BR-10 | HC-FR-SB-01, HC-FR-SB-02, HC-FR-SB-03, HC-FR-SB-04, DC-FR-SB-01†, HC-FR-BH-01†, HC-FR-SB-05† | — | Đã làm |
| HC-UR-GV-09 | Là thầy cô, tôi muốn tạo đề kiểm tra, giao cho lớp mình, xem kết quả … | HC-BR-09 | HC-FR-DT-01, HC-FR-DT-02, HC-FR-DT-03, HC-FR-DT-04†, HC-FR-DT-08†, HC-FR-DT-10† | — | Đã làm |
| HC-UR-GV-10 | Là thầy cô, tôi muốn đổi nhà cung cấp AI của Robo (Gemini/Claude) cho … | HC-BR-06° | HC-FR-AI-04, TH-FR-AI-01†, TH-FR-AI-02† | — | Đã làm |
| HC-UR-GV-11 | Là thầy cô, tôi muốn bấm "Về QLĐT" để quay lại QLĐT | TH-BR-08° | HC-FR-LK-02, TH-FR-KT-01 | HC-NFR-05 | Đã làm |
| HC-UR-GV-12 | Là thầy cô, tôi muốn chơi thử "Robo phiêu lưu" trước khi mở cho học … | HC-BR-11 | HC-FR-PL-01, HC-FR-PL-02†, HC-FR-PL-03† | — | Đã làm |
| HC-UR-GV-13 | Là thầy cô, tôi muốn duyệt đề và gợi ý soạn sẵn do AI soạn trước khi … | — | ⚠️ Cần xác nhận | — | Đề xuất |
| HC-UR-QT-01 | Là quản trị, tôi muốn có mọi quyền của thầy cô, xem được mọi câu hỏi … | HC-BR-05°, HC-BR-09° | HC-FR-HD-06, HC-FR-DT-02 | — | Đã làm |
| HC-UR-VH-01 | Là vận hành, tôi muốn đổi nhà cung cấp/model AI và khoá bằng file cấu … | DC-BR-01, DC-BR-03 | HC-FR-TN-01, HC-FR-AI-01, DC-FR-TN-01, TH-FR-KHOA-03, HC-FR-RB-07†, HC-FR-AI-02† | DC-NFR-01 | Đã làm |
| HC-UR-VH-02 | Là vận hành, tôi muốn xem số token AI đã dùng | HC-BR-01°, HC-BR-06° | HC-FR-RB-15, HC-FR-RB-16 | HC-NFR-16 | Đã làm |
| HC-UR-VH-03 | Là vận hành, tôi muốn chạy bộ kiểm thử chất lượng Robo trước khi đổi … | HC-BR-02 | HC-FR-KT-01, HC-FR-KT-02† | — | Đã làm |
| HC-UR-VH-04 | Là vận hành, tôi muốn giới hạn ai vào được web theo mạng (chính máy … | HC-BR-07 | HC-FR-MG-01, HC-FR-MG-02, HC-FR-MG-03, TH-FR-KHOA-06 | HC-NFR-21 | Đã làm |
| HC-UR-VH-05 | Là vận hành, tôi muốn cài và bật toàn bộ hệ thống của một thương hiệu … | DC-BR-01, DC-BR-03 | ⚠️ Cần xác nhận | DC-NFR-02 | Đã làm |

### 2.2 DeepCode (DC)

| UR | Nhu cầu | BR | FR | NFR | Mức độ |
| --- | --- | --- | --- | --- | --- |
| DC-UR-HS-01 | Là học sinh DeepCode, tôi muốn học trên web DeepCode với tài khoản … | DC-BR-01, DC-BR-02, DC-BR-03 | DC-FR-TN-01, DC-FR-XT-01, DC-FR-LK-01, DC-FR-BH-02, TH-FR-KHOA-03, TH-FR-QM-03, DC-FR-BH-01† | DC-NFR-01 | Đã làm |
| DC-UR-HS-02 | Là học sinh DeepCode, tôi muốn chỉ thấy các chương mà khoá DeepCode … | DC-BR-01, DC-BR-03, HC-BR-08 | HC-FR-BH-06, DC-FR-TN-01, DC-FR-BH-02, TH-FR-QM-02, TH-FR-QM-03 | DC-NFR-01 | Đã làm |
| DC-UR-HS-03 | Là học sinh DeepCode, tôi không cần bài SQL | DC-BR-01, HC-BR-12 | HC-FR-SQL-01, DC-FR-SQL-01 | DC-NFR-04 | Đã làm |
| DC-UR-VH-01 | Là vận hành, tôi muốn chạy DeepCode tách biệt CodeDream trên cùng máy | DC-BR-01, DC-BR-03 | ⚠️ Cần xác nhận | DC-NFR-02 | Đã làm |
| DC-UR-PH-01 | Là phụ huynh DeepCode, tôi muốn dùng app di động QLĐT | DC-BR-01, DC-BR-04 | QL-FR-APP-03 | DC-NFR-07, QL-NFR-15 | Đề xuất |

### 2.3 QLĐT (QL)

| UR | Nhu cầu | BR | FR | NFR | Mức độ |
| --- | --- | --- | --- | --- | --- |
| QL-UR-KH-01 | Là nhân sự, phụ huynh hoặc học sinh, tôi muốn đăng nhập QLĐT bằng số … | QL-BR-06° | QL-FR-XT-01, TH-FR-XT-01, TH-FR-XT-04, TH-FR-XT-06, TH-FR-DX-07, QL-FR-XT-02† | QL-NFR-06, QL-NFR-07 | Đã làm |
| QL-UR-KH-02 | Là nhân sự quên mật khẩu, tôi muốn báo quản trị cấp mật khẩu mới | QL-BR-06° | QL-FR-XT-05, TH-FR-MK-04 | QL-NFR-05 | Đã làm |
| QL-UR-KH-03 | Là người dùng đã đăng nhập, tôi muốn xem thông báo, đánh dấu đã đọc, … | QL-BR-06°, QL-BR-09° | QL-FR-XT-04, QL-FR-NS-03, QL-FR-TB-01, QL-FR-TB-02 | — | Đã làm |
| QL-UR-QT-01 | Là quản trị, tôi muốn quản lý tài khoản nhân sự, giáo viên và cấp lại … | QL-BR-06° | QL-FR-XT-06, QL-FR-XT-08, QL-FR-XT-09, QL-FR-XT-10, QL-FR-NS-02, QL-FR-NS-01† | — | Đã làm |
| QL-UR-QT-02 | Là quản trị, tôi muốn quản lý bậc lương, lương giáo viên và nhân … | QL-BR-05 | QL-FR-NS-05, QL-FR-TC-06, QL-FR-LUONG-01, QL-FR-LUONG-02, QL-FR-LUONG-03, QL-FR-LUONG-04, QL-FR-LUONG-05, QL-FR-LUONG-07, QL-FR-TL-01, QL-FR-TL-03, QL-FR-TL-04, QL-FR-TL-05, QL-FR-TL-06, QL-FR-NS-04†, QL-FR-TL-02† | — | Đã làm |
| QL-UR-QT-03 | Là quản trị, tôi muốn kết nối Zalo OA, liên kết phụ huynh, học sinh, … | QL-BR-09° | QL-FR-ZALO-01, QL-FR-ZALO-02, QL-FR-ZALO-04, QL-FR-ZALO-05, QL-FR-ZALO-03†, TH-FR-ZL-01†, TH-FR-ZL-02†, TH-FR-ZL-03†, TH-FR-ZL-04†, TH-FR-ZL-05†, TH-FR-ZL-06†, TH-FR-ZL-07†, TH-FR-ZL-08† | — | Đã làm |
| QL-UR-QT-04 | Là quản trị, tôi muốn xem nhật ký thao tác của mọi người | QL-BR-07 | QL-FR-NK-03, QL-FR-NK-01†, QL-FR-NK-02† | QL-NFR-07 | Đã làm |
| QL-UR-QT-05 | Là quản trị, tôi muốn quản lý kho lưu trữ file (máy chủ, Google … | QL-BR-10 | QL-FR-LT-01, QL-FR-LT-02, QL-FR-LT-03, QL-FR-LT-06, QL-FR-LT-07, TH-FR-DR-01†, TH-FR-DR-02†, TH-FR-DR-03† | — | Đã làm |
| QL-UR-QT-06 | Là quản trị, tôi muốn gắn link lớp học online cho các lớp | QL-BR-01° | QL-FR-LOP-03, QL-FR-LOP-04, TH-FR-LINK-01 | — | Đã làm |
| QL-UR-QT-07 | Là quản trị hoặc nhân sự có quyền, tôi muốn nhập học viên, giáo viên, … | QL-BR-06 | QL-FR-XT-07, QL-FR-NHAP-01 | QL-NFR-18 | Đã làm |
| QL-UR-QT-08 | Là quản trị, tôi muốn quản lý cơ sở và đọc hộp thư góp ý | QL-BR-06°, QL-BR-11° | QL-FR-XT-07, QL-FR-CS-01, QL-FR-CS-02, QL-FR-GY-02 | — | Đã làm |
| QL-UR-QL-01 | Là quản lý, tôi muốn quản lý khoá học, lớp, lịch buổi, ghi danh | QL-BR-03, QL-BR-06 | QL-FR-KH-04, QL-FR-LOP-01, QL-FR-LOP-02, QL-FR-LOP-04, QL-FR-LOP-05, QL-FR-LOP-06, QL-FR-LOP-07, QL-FR-LOP-08, QL-FR-LOP-10, QL-FR-LOP-11, QL-FR-LOP-12, QL-FR-LOP-13, QL-FR-BUOI-02, QL-FR-DD-06, QL-FR-GD-01, QL-FR-DG-05, QL-FR-DG-06, QL-FR-LT-04, QL-FR-LT-05, TH-FR-LINK-01, QL-FR-KH-01†, QL-FR-KH-02†, QL-FR-KH-03†, QL-FR-LOP-09†, QL-FR-BUOI-04†, QL-FR-GD-02†, QL-FR-GD-03†, QL-FR-GD-04†, QL-FR-GD-05† | — | Đã làm |
| QL-UR-QL-02 | Là quản lý, tôi muốn chọn chương web học code mà mỗi khoá học được học | TH-BR-05 | QL-FR-KH-05, QL-FR-KH-06, TH-FR-QM-04, TH-FR-QM-01† | — | Đã làm |
| QL-UR-QL-03 | Là quản lý, tôi muốn duyệt đơn nghỉ của giáo viên, tìm người dạy … | QL-BR-01°, QL-BR-11° | QL-FR-DON-04, QL-FR-DON-08, QL-FR-BUOI-04†, QL-FR-DON-02† | — | Đã làm |
| QL-UR-QL-04 | Là quản lý, tôi muốn xem báo cáo vận hành, ghi giám sát giáo viên lớp … | QL-BR-11° | QL-FR-GS-01, QL-FR-PB-01, QL-FR-PB-02, QL-FR-PB-03, QL-FR-PB-04, QL-FR-BC-02, QL-FR-BC-03, QL-FR-BC-01† | — | Đã làm |
| QL-UR-QL-05 | Là quản lý, tôi muốn giao việc trên bảng công việc | QL-BR-11° | QL-FR-CV-01, QL-FR-CV-02, QL-FR-CV-03, QL-FR-CV-04 | — | Đã làm |
| QL-UR-NV-01 | Là lễ tân/kế toán, tôi muốn thêm, sửa hồ sơ học viên và phụ huynh | QL-BR-06 | QL-FR-HV-01, QL-FR-HV-02, QL-FR-HV-04, QL-FR-HV-05, QL-FR-PH-01†, QL-FR-PH-02†, QL-FR-PH-03† | — | Đã làm |
| QL-UR-NV-02 | Là lễ tân/kế toán hoặc quản lý, tôi muốn cấp, cấp lại, cấp bù tài … | TH-BR-01 | QL-FR-HV-03, QL-FR-HV-06, QL-FR-HV-07 | — | Đã làm |
| QL-UR-NV-03 | Là lễ tân/kế toán, tôi muốn thu học phí, hoàn phí, xem công nợ, nhắc … | QL-BR-04 | QL-FR-TC-01, QL-FR-TC-02, QL-FR-TC-03, QL-FR-TC-04 | — | Đã làm |
| QL-UR-NV-04 | Là nhân sự (mọi vai trò trừ phụ huynh, học sinh), tôi muốn gửi đơn … | QL-BR-11° | QL-FR-DON-05, QL-FR-DON-06, QL-FR-DON-07, QL-FR-GY-01 | — | Đã làm |
| QL-UR-NV-05 | Là sale, tôi muốn quản lý lead, phễu, chốt lead thành học viên | QL-BR-12, TH-BR-03 | QL-FR-CRM-01, QL-FR-CRM-02, QL-FR-CRM-03, TH-FR-TS-08, QL-FR-CRM-04†, QL-FR-CRM-05† | — | Đã làm (đang tắt bằng cờ) |
| QL-UR-GV-01 | Là giáo viên, tôi muốn xem lịch dạy và lớp của mình | QL-BR-01°, QL-BR-10° | QL-FR-LOP-05, QL-FR-LOP-13, QL-FR-BUOI-01, QL-FR-LT-04, QL-FR-BUOI-05† | — | Đã làm |
| QL-UR-GV-02 | Là giáo viên, tôi muốn điểm danh buổi mình dạy | QL-BR-02, QL-BR-06 | QL-FR-BUOI-03, QL-FR-DD-01, QL-FR-DD-02, QL-FR-DD-03† | — | Đã làm |
| QL-UR-GV-03 | Là giáo viên, tôi muốn đánh giá từng học sinh sau buổi học và giao … | TH-BR-04 | QL-FR-DG-01, QL-FR-DG-02, QL-FR-DG-04, TH-FR-BTVN-01, QL-FR-DG-03† | — | Đã làm |
| QL-UR-GV-04 | Là giáo viên hoặc trợ giảng của lớp, tôi muốn viết đánh giá cuối khoá … | QL-BR-03, QL-BR-06 | QL-FR-DG-05, QL-FR-DG-06 | — | Đã làm |
| QL-UR-GV-05 | Là giáo viên, tôi muốn gửi báo cáo tiến độ học viên cho phụ huynh | QL-BR-03°, QL-BR-09° | QL-FR-DG-08, QL-FR-TB-03† | — | Đã làm |
| QL-UR-GV-06 | Là giáo viên hoặc trợ giảng, tôi muốn xin nghỉ buổi dạy | QL-BR-11° | QL-FR-DON-01, QL-FR-DON-03, QL-FR-DON-04 | — | Đã làm |
| QL-UR-GV-07 | Là giáo viên, tôi muốn xem lương của tôi, xác nhận hoặc phản hồi | QL-BR-05° | QL-FR-LUONG-06 | — | Đã làm |
| QL-UR-GV-08 | Là giáo viên, tôi muốn mở "Hỏi đáp học code" từ menu QLĐT | — | TH-FR-KT-02† | — | Đã làm |
| QL-UR-TG-01 | Là trợ giảng, tôi muốn xem và tải file của lớp mình trong kho lưu trữ | QL-BR-06 | QL-FR-LT-01 | — | Đã làm |
| QL-UR-PH-01 | Là phụ huynh, tôi muốn xem lịch học, điểm danh, tiến độ, học phí của … | QL-BR-08 | QL-FR-CPH-01, QL-FR-CPH-02, QL-FR-WEB-03† | — | Đã làm |
| QL-UR-PH-02 | Là phụ huynh, tôi muốn nhận thông báo khi con vắng, khi giáo viên gửi … | QL-BR-02, QL-BR-04 | QL-FR-DD-02, QL-FR-DG-08, QL-FR-TC-04, QL-FR-TB-03† | — | Đã làm |
| QL-UR-PH-03 | Là phụ huynh, tôi muốn được nhắc qua Zalo trước giờ học và nhắc BTVN … | TH-BR-04 | TH-FR-BTVN-03, TH-FR-BTVN-04†, TH-FR-ZL-03† | — | Đã làm |
| QL-UR-PH-04 | Là phụ huynh, tôi muốn dùng app di động | DC-BR-01, DC-BR-04 | QL-FR-APP-03, QL-FR-APP-01†, QL-FR-APP-02† | DC-NFR-07, QL-NFR-15 | Đã làm (bản phát triển) |
| QL-UR-PH-05 | Là phụ huynh, tôi muốn được hỏi ý kiến và có thể rút lại đồng ý cho … | — | ⚠️ Cần xác nhận | — | Đề xuất |
| QL-UR-PH-06 | Là phụ huynh, tôi muốn yêu cầu xem, sửa, xoá dữ liệu cá nhân của con | — | ⚠️ Cần xác nhận | — | Đề xuất |
| QL-UR-HS-01 | Là học sinh, tôi muốn xem lịch học, điểm danh, tiến độ của mình trên … | QL-BR-08 | QL-FR-CPH-01, QL-FR-WEB-04, QL-FR-WEB-03† | — | Đã làm |
| QL-UR-HS-02 | Là học sinh mới, tôi muốn có tài khoản học code ngay khi vào trung tâm | QL-BR-01° | QL-FR-HV-03 | — | Đã làm |

### 2.4 Lớp học online (HO)

| UR | Nhu cầu | BR | FR | NFR | Mức độ |
| --- | --- | --- | --- | --- | --- |
| HO-UR-HS-01 | Là học sinh, tôi muốn đăng nhập lớp online bằng tài khoản học code | TH-BR-01° | HO-FR-DN-01, HO-FR-DN-02, HO-FR-DN-03, HO-FR-DN-04, TH-FR-XT-06, TH-FR-XT-07, TH-FR-XT-08 | HO-NFR-01, HO-NFR-02 | Đã làm |
| HO-UR-HS-02 | Là học sinh, tôi muốn thấy các lớp online của mình và vào đúng giờ học | HO-BR-01 | HO-FR-LOP-01, HO-FR-LOP-03, HO-FR-LOP-04, HO-FR-VAO-01, HO-FR-VAO-02, HO-FR-VAO-03, HO-FR-VAO-04, HO-FR-VAO-07, HO-FR-TB-03, TH-FR-LICH-02, HO-FR-LOP-02†, HO-FR-LICH-01†, HO-FR-LICH-02†, HO-FR-LICH-03†, HO-FR-LICH-04†, HO-FR-LICH-05†, HO-FR-LICH-06†, HO-FR-LICH-07†, TH-FR-LK-01†, TH-FR-LK-04† | — | Đã làm |
| HO-UR-HS-03 | Là học sinh, tôi muốn chat với cả lớp hoặc riêng thầy cô | HO-BR-05, HO-BR-07 | HO-FR-LICH-08, HO-FR-CHAT-01, HO-FR-CHAT-02, HO-FR-CHAT-05, HO-FR-CHAT-06, HO-FR-CHAT-03†, HO-FR-CHAT-04†, TH-FR-LK-05† | HO-NFR-18 | Đã làm |
| HO-UR-HS-04 | Là học sinh, tôi muốn giơ tay và để thầy cô biết em có đang ở tab lớp … | HO-BR-04°, HO-BR-05°, HO-BR-06° | HO-FR-TB-09, HO-FR-DK-04, HO-FR-AI-07 | HO-NFR-18 | Đã làm |
| HO-UR-HS-05 | Là học sinh, tôi muốn vẽ lên bảng trắng khi thầy cô cho phép | HO-BR-05° | HO-FR-NHOM-04, HO-FR-BANG-03, HO-FR-BANG-05, HO-FR-BANG-01†, HO-FR-BANG-02†, HO-FR-BANG-04† | — | Đã làm |
| HO-UR-HS-06 | Là học sinh, tôi muốn biết rõ lớp yêu cầu bật camera và/hoặc chia sẻ … | HO-BR-06 | HO-FR-TB-01, HO-FR-TB-02, HO-FR-TB-04†, HO-FR-TB-05†, HO-FR-TB-06†, HO-FR-TB-07†, HO-FR-TB-08†, HO-FR-TB-10†, HO-FR-TB-12†, HO-FR-TB-13†, HO-FR-TB-14†, HO-FR-TB-11† | — | Đã làm |
| HO-UR-HS-07 | Là học sinh, tôi muốn được điểm danh tự động khi vào lớp | HO-BR-02° | HO-FR-DD-01, HO-FR-DD-02†, HO-FR-DD-05†, HO-FR-DD-06†, HO-FR-DD-07†, HO-FR-DD-08† | — | Đã làm |
| HO-UR-HS-08 | Là học sinh, tôi muốn giám sát AI chỉ gửi ít dữ liệu nhất khỏi máy em | HO-BR-04, HO-BR-07 | HO-FR-AI-01, HO-FR-BC-03, HO-FR-AI-02†, HO-FR-AI-04†, HO-FR-AI-05†, HO-FR-AI-06†, HO-FR-BC-01†, HO-FR-BC-02†, HO-FR-BC-04†, TH-FR-AI-05† | HO-NFR-10 | Đã làm |
| HO-UR-HS-09 | Là học sinh, tôi muốn biết khi thầy cô chụp kiểm tra màn hình và … | HO-BR-01°, HO-BR-04°, HO-BR-05° | HO-FR-VAO-08, HO-FR-KT-02, HO-FR-KT-05, HO-FR-AI-12, HO-FR-KT-03†, HO-FR-KT-04† | HO-NFR-13, HO-NFR-16 | Đã làm (tự chụp) / Đề xuất (báo học sinh) |
| HO-UR-GV-01 | Là thầy cô, tôi muốn vào lớp online của mình và mở lại lớp đã kết thúc | HO-BR-01°, HO-BR-02°, HO-BR-05°, HO-BR-06° | HO-FR-LOP-04, HO-FR-VAO-01, HO-FR-VAO-04, HO-FR-VAO-07, HO-FR-VAO-08, HO-FR-LICH-08, HO-FR-TB-03, HO-FR-DK-03, HO-FR-GHI-01, HO-FR-GHI-03, HO-FR-GHI-04, HO-FR-GHI-06, HO-FR-DD-04, HO-FR-KT-01, HO-FR-VAO-05†, HO-FR-LICH-09† | — | Đã làm |
| HO-UR-GV-02 | Là thầy cô, tôi muốn quản lý mic, chế độ chat, hạ tay, mời học sinh … | HO-BR-05° | HO-FR-CHAT-01, HO-FR-DK-02, HO-FR-DK-03, HO-FR-DK-04, HO-FR-DK-05, HO-FR-CHIEU-02, HO-FR-DK-01† | — | Đã làm |
| HO-UR-GV-03 | Là thầy cô, tôi muốn chia lớp thành nhóm có hẹn giờ | HO-BR-05° | HO-FR-NHOM-01, HO-FR-NHOM-03, HO-FR-NHOM-02† | — | Đã làm |
| HO-UR-GV-04 | Là thầy cô, tôi muốn dùng bảng trắng và trình chiếu màn hình của một … | HO-BR-05° | HO-FR-BANG-06, HO-FR-CHIEU-01, HO-FR-BANG-01† | — | Đã làm |
| HO-UR-GV-05 | Là thầy cô, tôi muốn ghi hình buổi học và tải video | HO-BR-05° | HO-FR-GHI-01, HO-FR-GHI-02, HO-FR-GHI-03, HO-FR-GHI-04, HO-FR-GHI-06, HO-FR-GHI-05†, HO-FR-GHI-07†, TH-FR-LK-02† | — | Đã làm |
| HO-UR-GV-06 | Là thầy cô, tôi muốn chụp kiểm tra màn hình/camera của học sinh và … | HO-BR-05, HO-BR-07 | HO-FR-VAO-08, HO-FR-DK-03, HO-FR-KT-01, HO-FR-TM-01, HO-FR-TM-02, HO-FR-KT-06, HO-FR-KT-03†, HO-FR-KT-04† | HO-NFR-13, HO-NFR-16 | Đã làm |
| HO-UR-GV-07 | Là thầy cô, tôi muốn xem điểm danh buổi hiện tại, đánh dấu có phép, … | HO-BR-01°, HO-BR-02° | HO-FR-LOP-04, HO-FR-DD-03, HO-FR-DD-04 | — | Đã làm |
| HO-UR-GV-08 | Là thầy cô, tôi muốn kết thúc lớp để chốt điểm danh | HO-BR-07 | HO-FR-LICH-08, HO-FR-CHAT-05, HO-FR-BANG-07, HO-FR-LICH-07†, HO-FR-DD-06† | — | Đã làm |
| HO-UR-GV-09 | Là thầy cô, tôi muốn đặt yêu cầu bật camera/chia sẻ màn hình cho lớp | HO-BR-06° | HO-FR-TB-02, HO-FR-TB-06†, HO-FR-TB-07†, HO-FR-TB-08†, HO-FR-TB-10†, HO-FR-TB-12†, HO-FR-TB-14†, HO-FR-TB-11† | — | Đã làm |
| HO-UR-GV-10 | Là thầy cô, tôi muốn xem cảnh báo giám sát AI, bật/tắt giám sát cho … | HO-BR-04 | HO-FR-AI-03, HO-FR-AI-10, HO-FR-AI-11, HO-FR-CB-06, HO-FR-CB-07, HO-FR-BC-05, HO-FR-AI-12, HO-FR-AI-08†, HO-FR-AI-09†, HO-FR-CB-01†, HO-FR-CB-02†, HO-FR-CB-03†, HO-FR-CB-04†, HO-FR-CB-05†, HO-FR-CB-08†, TH-FR-LK-05† | HO-NFR-15 | Đã làm |
| HO-UR-GV-11 | Là thầy cô, tôi muốn giờ vào lớp của mình được ghi tự động sang QLĐT | HO-BR-03, TH-BR-09 | HO-FR-GV-01, HO-FR-GV-02, HO-FR-GV-03, QL-FR-TL-02†, TH-FR-GV-02† | — | Đã làm |
| HO-UR-QT-01 | Là quản trị, tôi muốn bật "chế độ thử" để vào lớp ngoài giờ học khi … | HO-BR-01 | HO-FR-VAO-02, HO-FR-LICH-11 | — | Đã làm |

### 2.5 Tích hợp (TH)

| UR | Nhu cầu | BR | FR | NFR | Mức độ |
| --- | --- | --- | --- | --- | --- |
| TH-UR-HT-01 | Là web tuyển sinh, tôi muốn gửi code (Python/C++) và 1–30 test để web … | TH-BR-02, TH-BR-08 | HC-FR-LK-05, TH-FR-KHOA-04, TH-FR-LOI-03, TH-FR-CHAM-01, TH-FR-CHAM-02 | TH-NFR-01, TH-NFR-06 | Đã làm |
| TH-UR-HT-02 | Là web tuyển sinh, tôi muốn lấy danh sách khoá học đang mở (kèm học … | TH-BR-03 | TH-FR-TS-01, TH-FR-KHOA-02† | — | Đã làm |
| TH-UR-HT-03 | Là web tuyển sinh, tôi muốn tạo lead từ bài test (trùng mã phiên thì … | TH-BR-03 | TH-FR-TS-03, TH-FR-TS-04, TH-FR-KHOA-02† | — | Đã làm |
| TH-UR-HT-04 | Là web tuyển sinh, tôi muốn xem danh sách và chi tiết lead, cập nhật … | TH-BR-03°, TH-BR-08° | TH-FR-TS-05, TH-FR-TS-06, TH-FR-DX-05, TH-FR-KHOA-02†, TH-FR-TS-02†, TH-FR-TS-07† | — | Đã làm |
| TH-UR-HT-05 | Là QLĐT, tôi muốn lấy danh sách chương và bài của web học code (không … | TH-BR-04, TH-BR-05 | HC-FR-LK-03, TH-FR-KHOA-03, TH-FR-LOI-03, TH-FR-QM-04, TH-FR-BTVN-01 | TH-NFR-01 | Đã làm |
| TH-UR-HT-06 | Là QLĐT, tôi muốn hỏi tiến độ BTVN của nhiều học sinh để nhắc qua Zalo | TH-BR-04 | HC-FR-LK-04, TH-FR-BTVN-02, TH-FR-BTVN-03 | TH-NFR-05 | Đã làm |
| TH-UR-HT-07 | Là web học code hoặc lớp online, tôi muốn hỏi QLĐT hồ sơ học sinh … | HO-BR-01, QL-BR-01, TH-BR-05 | TH-FR-XT-03, TH-FR-HS-01, TH-FR-HS-02, TH-FR-HS-04, TH-FR-QM-02, TH-FR-HS-05, TH-FR-DX-02, TH-FR-KHOA-01†, TH-FR-QM-01† | TH-NFR-10 | Đã làm |
| TH-UR-HT-08 | Là web học code, tôi muốn chuyển yêu cầu quên mật khẩu, đổi mật khẩu, … | HC-BR-13° | TH-FR-MK-01, TH-FR-MK-02, TH-FR-MK-03 | — | Đã làm |
| TH-UR-HT-09 | Là web học code, tôi muốn gửi thông báo vào chuông QLĐT của người dạy | TH-BR-06 | TH-FR-TB-02, TH-FR-DX-05, TH-FR-KHOA-01† | — | Đã làm |
| TH-UR-HT-10 | Là lớp online, tôi muốn đọc lịch buổi, đọc và ghi điểm danh, ghi giờ … | QL-BR-05, TH-BR-07 | TH-FR-LICH-01, TH-FR-LICH-02, TH-FR-DD-01, TH-FR-DD-03, TH-FR-GV-01, TH-FR-KHOA-01†, TH-FR-DD-02†, TH-FR-DD-04†, TH-FR-GV-02† | TH-NFR-05 | Đã làm |

## 3. Truy vết FR → thành phần code → kiểm thử

Mỗi FR một dòng. "Tóm tắt" rút gọn câu yêu cầu (bản đầy đủ ở tài liệu sở hữu). "TC" lấy từ cột "Yêu cầu" của 08; ca có `(đx)` là ca Đề xuất, chưa có test.

### 3.1 Web học code (HC)

Định nghĩa: [03.1-SRS-hoc-code.md](03.1-SRS-hoc-code.md).

| FR | Tóm tắt | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| HC-FR-XT-01 | Hệ thống phải xác thực người dùng bằng tài khoản QLĐT qua POST /api/dang-nhap, không tự … | TH-BR-01 | HC-UR-KH-01 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/LienKet/QldtClient.cs` | HC-TC-XT-02 | Đã làm |
| HC-FR-XT-02 | Hệ thống phải quy đổi vai trò QLĐT sang vai trò web học code và từ chối tài khoản không … | TH-BR-01 | HC-UR-KH-01 | `hc/HoiDap/NguoiDung.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-XT-01, HC-TC-XT-06 (đx) | Đã làm |
| HC-FR-XT-03 | Hệ thống phải gắn học sinh với học viên QLĐT khi đăng nhập. | TH-BR-01 | HC-UR-KH-01 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/HoiDap/NguoiDung.cs` | HC-TC-XT-02 | Đã làm |
| HC-FR-XT-04 | Hệ thống phải giữ phiên đăng nhập trong cookie. | TH-BR-01 | HC-UR-KH-01 | `hc/Program.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-XT-07 (đx) | Đã làm |
| HC-FR-XT-05 | Hệ thống phải chặn dò mật khẩu khi đăng nhập. | TH-BR-01 | HC-UR-KH-01 | `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-XT-04 (đx) | Đã làm |
| HC-FR-XT-06 | Hệ thống phải cho học sinh tự đặt lại mật khẩu bằng tên đăng nhập và số điện thoại bố/mẹ … | HC-BR-13 | HC-UR-KH-02 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/LienKet/QldtClient.cs` | HC-TC-XT-03 | Đã làm |
| HC-FR-XT-07 | Hệ thống phải cho học sinh tìm lại tên đăng nhập bằng họ tên và SĐT bố/mẹ (POST … | HC-BR-13 | HC-UR-KH-03 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/LienKet/QldtClient.cs` | HC-TC-XT-03 | Đã làm |
| HC-FR-XT-08 | Hệ thống phải cho học sinh đã đăng nhập đổi mật khẩu (POST /api/doi-mat-khau). | TH-BR-01° | HC-UR-HS-13 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/LienKet/QldtClient.cs` | HC-TC-XT-03 | Đã làm |
| HC-FR-XT-09 | Hệ thống phải bắt đăng nhập cho mọi trang và API, trừ danh sách cho phép. | TH-BR-01° | HC-UR-KH-01, HC-UR-KH-04 | `hc/Program.cs` | HC-TC-XT-05 (đx) | Đã làm |
| HC-FR-XT-10 | Hệ thống phải trả thông tin phiên ở GET /api/toi. | TH-BR-01° | — (không có UR) | `hc/HoiDap/HoiDapEndpoints.cs` | — | Đã làm |
| HC-FR-XT-11 | Hệ thống phải cho đăng xuất (POST /api/dang-xuat) bằng cách xoá cookie phiên. | TH-BR-01° | — (không có UR) | `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-XT-05 (đx) | Đã làm |
| HC-FR-XT-12 | Hệ thống phải cấp cookie ẩn danh cho mọi trình duyệt chưa có, dùng làm khoá phiên chat và … | HC-BR-14 | — (không có UR) | `hc/Program.cs` | — | Đã làm |
| HC-FR-MG-01 | Khi TruyCap:ChiTailscale = true, hệ thống phải chỉ nhận yêu cầu từ loopback và dải … | HC-BR-07 | HC-UR-VH-04 | `hc/LienKet/LocMang.cs`, `hc/Program.cs` | HC-TC-MG-01, HC-TC-MG-03 (đx) | Đã làm |
| HC-FR-MG-02 | Khi TruyCap:ChoCungWifi = true, hệ thống phải nhận thêm các dải mạng nội bộ. | HC-BR-07 | HC-UR-VH-04 | `hc/LienKet/LocMang.cs`, `hc/appsettings.json` | HC-TC-MG-01, HC-TC-MG-03 (đx) | Đã làm |
| HC-FR-MG-03 | Hệ thống phải nhận ra yêu cầu đi qua Tailscale Funnel hoặc Cloudflare Tunnel, thay IP … | HC-BR-07° | HC-UR-VH-04 | `hc/Program.cs`, `hc/LienKet/LocMang.cs` | HC-TC-MG-02 | Đã làm |
| HC-FR-TN-01 | Hệ thống phải đọc cấu hình thương hiệu từ mục ThuongHieu. | DC-BR-02, HC-BR-11 | HC-UR-HS-16, HC-UR-VH-01 | `hc/Services/ThuongHieu.cs`, `hc/Program.cs` | HC-TC-TN-01 | Đã làm |
| HC-FR-TN-02 | Hệ thống phải thay chữ giữ chỗ {{THUONG_HIEU}} trong trang HTML và trong hướng dẫn của … | DC-BR-01° | — (không có UR) | `hc/Program.cs`, `hc/Services/ThuongHieu.cs`, `hc/TroGiang/PromptBuilder.cs` | DC-TC-TN-02, HC-TC-TN-01 | Đã làm |
| HC-FR-TN-03 | Hệ thống phải gắn phiên bản vào đường dẫn js/css để trình duyệt giữ lâu mà vẫn nhận bản … | DC-BR-01° | — (không có UR) | `hc/Program.cs`, `hc/Services/ThuongHieu.cs` | HC-TC-TN-01 | Đã làm |
| HC-FR-TN-04 | Hệ thống phải trả 503 kèm câu báo rõ ràng khi chưa biết học sinh được học chương nào. | DC-BR-01° | HC-UR-HS-01 | `hc/Program.cs` | HC-TC-BH-02 | Đã làm |
| HC-FR-BH-01 | Hệ thống phải nạp chương và bài từ thư mục kho bài của thương hiệu khi khởi động, rồi phủ … | HC-BR-03° | HC-UR-HS-01†, HC-UR-GV-08† | `hc/Services/BaiHocStore.cs`, `hc/Program.cs` | — | Đã làm |
| HC-FR-BH-02 | Hệ thống phải trả danh sách tóm tắt chương (GET /api/chuong) và bài (GET /api/bai-hoc), … | HC-BR-03° | HC-UR-HS-01 | `hc/Program.cs` | HC-TC-BH-03 | Đã làm |
| HC-FR-BH-03 | Hệ thống phải trả đề bài ở GET /api/bai-hoc/{id} mà không lộ test ẩn, gợi ý soạn sẵn, lời … | HC-BR-03° | HC-UR-HS-02 | `hc/Program.cs` | HC-TC-BH-01, HC-TC-BH-04 (đx) | Đã làm |
| HC-FR-BH-04 | Hệ thống phải không có lời giải mẫu trong mô hình bài học gửi cho trình duyệt. | HC-BR-03° | HC-UR-HS-02† | `hc/Models/BaiHoc.cs` | HC-TC-BH-01 | Đã làm |
| HC-FR-BH-05 | Hệ thống phải đọc test ẩn nén (.json.gz) chỉ khi cần chấm; test ẩn dạng .json không nén … | HC-BR-03° | HC-UR-HS-04† | `hc/Services/BaiHocStore.cs` | HC-TC-BH-01 | Đã làm |
| HC-FR-BH-06 | Hệ thống phải chỉ cho học sinh học các chương QLĐT mở cho khoá học của em. | HC-BR-08, QL-BR-01 | HC-UR-HS-01, DC-UR-HS-02 | `hc/LienKet/QuyenMuc.cs` | HC-TC-BH-02 | Đã làm |
| HC-FR-BH-07 | Hệ thống phải xếp chương vào nhóm hiển thị theo tiền tố tên chương. | HC-BR-03° | HC-UR-HS-01† | `hc/LienKet/QuyenMuc.cs`, `hc/wwwroot/index.html` | TH-TC-QM-01 | Đã làm |
| HC-FR-CC-01 | Hệ thống phải hỗ trợ các ngôn ngữ khai báo trong ChayCode:NgonNgu và báo ngôn ngữ chưa … | HC-BR-03 | HC-UR-HS-02, HC-UR-HS-03 | `hc/appsettings.json`, `hc/ChayCode/BoChayCode.cs`, `hc/Program.cs` | HC-TC-CC-01 | Đã làm |
| HC-FR-CC-02 | Hệ thống phải cho Python chạy thử trong trình duyệt và chấm ở máy chủ khi nộp. | HC-BR-03 | HC-UR-HS-03 | `hc/appsettings.json`, `hc/wwwroot/python-worker.js` | HC-TC-CC-03 | Đã làm |
| HC-FR-CC-03 | Hệ thống phải chạy code với đầu vào do người dùng nhập ở POST /api/chay, không ghi tiến … | HC-BR-03°, HC-BR-07° | HC-UR-HS-03, HC-UR-HS-04 | `hc/Program.cs`, `hc/ChayCode/BoChayCode.cs` | — | Đã làm |
| HC-FR-CC-04 | Hệ thống phải chấm bài ở POST /api/nop với ví dụ công khai và test ẩn. | HC-BR-04 | HC-UR-HS-04 | `hc/Program.cs`, `hc/ChayCode/ChamBai.cs` | HC-TC-CC-06, HC-TC-CC-08 (đx) | Đã làm |
| HC-FR-CC-05 | Hệ thống phải chỉ cho chạy/nộp khi ngôn ngữ là SQL, hoặc có hộp cách ly Docker, hoặc yêu … | HC-BR-07, HC-BR-12 | HC-UR-HS-03 | `hc/ChayCode/QuyenChay.cs`, `hc/Program.cs`, `hc/ChayCode/ChayCodeOptions.cs` | HC-TC-CC-07 (đx) | Đã làm |
| HC-FR-CC-06 | Hệ thống phải giới hạn thời gian và bộ nhớ khi chạy code. | HC-BR-03, HC-BR-07 | HC-UR-HS-03†, HC-UR-HS-04† | `hc/ChayCode/ChayCodeOptions.cs`, `hc/appsettings.json`, `hc/ChayCode/BoChayCode.cs`, `hc/ChayCode/HopDocker.cs` | HC-TC-CC-02 | Đã làm |
| HC-FR-CC-07 | Hệ thống phải so đáp án theo kiểu soSanh của bài, hoặc bằng chương trình chấm riêng khi … | HC-BR-03°, HC-BR-07° | HC-UR-HS-04† | `hc/ChayCode/ChamBai.cs`, `hc/Services/BaiHocStore.cs`, `hc/SoanBai/SoanBaiStore.cs`, `hc/Models/BaiHoc.cs` | HC-TC-CC-04, HC-TC-CC-06, HC-TC-SQL-01 | Đã làm |
| HC-FR-CC-08 | Hệ thống phải trả kết quả từng test, và cắt ô hiển thị của test ẩn. | HC-BR-03°, HC-BR-07° | HC-UR-HS-04 | `hc/ChayCode/ChamBai.cs` | HC-TC-CC-08 (đx) | Đã làm |
| HC-FR-CC-09 | Khi có Docker, hệ thống phải chạy code trong hộp cách ly. | HC-BR-07 | HC-UR-HS-03† | `hc/ChayCode/BoChayCode.cs`, `hc/ChayCode/HopDocker.cs`, `hc/ChayCode/ChayCodeOptions.cs` | HC-TC-CC-05 | Đã làm |
| HC-FR-CC-10 | Hệ thống phải xoá thư mục tạm sau mỗi lần chạy. | HC-BR-03°, HC-BR-07° | — (không có UR) | `hc/ChayCode/BoChayCode.cs` | HC-TC-CC-02 | Đã làm |
| HC-FR-SQL-01 | Khi Sql:BatTat = true, hệ thống phải tự bật một MySQL riêng, hoặc dùng MySQL có sẵn theo … | HC-BR-12° | HC-UR-HS-12, DC-UR-HS-03 | `hc/ChayCode/MaySql.cs` | — | Đã làm |
| HC-FR-SQL-02 | Hệ thống phải tạo tài khoản MySQL tạm cho mỗi lần chạy, chỉ thấy đúng một CSDL. | HC-BR-12 | HC-UR-HS-03† | `hc/ChayCode/MaySql.cs` | HC-TC-SQL-02 (đx) | Đã làm |
| HC-FR-SQL-03 | Hệ thống phải giới hạn mỗi câu SQL và cố định "hôm nay". | HC-BR-12 | — (không có UR) | `hc/ChayCode/MaySql.cs`, `hc/appsettings.json` | HC-TC-SQL-03 (đx) | Đã làm |
| HC-FR-SQL-04 | Hệ thống phải chỉ dùng CSDL ẩn khi chấm; POST /api/chay và GET /api/sql/csdl/{ten} chỉ … | HC-BR-12° | HC-UR-HS-12 | `hc/ChayCode/MaySql.cs`, `hc/Program.cs` | HC-TC-SQL-01, HC-TC-SQL-02 (đx) | Đã làm |
| HC-FR-SQL-05 | Hệ thống phải bỏ qua lệnh đổi CSDL trong bài của học sinh. | HC-BR-12° | — (không có UR) | `hc/ChayCode/MaySql.cs` | HC-TC-SQL-03 (đx) | Đã làm |
| HC-FR-SQL-06 | Hệ thống phải đọc CSDL mẫu của bài SQL từ thư mục Data/sql/csdl. | HC-BR-12° | HC-UR-HS-12† | `hc/ChayCode/MaySql.cs` | — | Đã làm |
| HC-FR-TD-01 | Hệ thống phải ghi thêm một dòng cho mỗi lần nộp của người đã đăng nhập, không ghi đè. | HC-BR-04 | HC-UR-HS-04 | `hc/TienDo/BaiNopStore.cs`, `hc/Program.cs` | HC-TC-TD-01, HC-TC-CC-08 (đx) | Đã làm |
| HC-FR-TD-02 | Hệ thống phải tính trạng thái bài từ lịch sử nộp. | HC-BR-04° | HC-UR-HS-01† | `hc/TienDo/BaiNopStore.cs` | HC-TC-TD-01 | Đã làm |
| HC-FR-TD-03 | Hệ thống phải trả tiến độ và lịch sử nộp của chính người đăng nhập. | HC-BR-04° | HC-UR-HS-01, HC-UR-HS-05 | `hc/Program.cs`, `hc/TienDo/BaiNopStore.cs` | HC-TC-TD-01 | Đã làm |
| HC-FR-TD-04 | Hệ thống phải cho người dùng đặt/bỏ dấu ★ trên bài muốn làm lại. | HC-BR-11 | HC-UR-HS-01 | `hc/Program.cs`, `hc/TienDo/DanhDauStore.cs` | HC-TC-TD-02 | Đã làm |
| HC-FR-TT-01 | Hệ thống phải giao mỗi tài khoản một bài thử thách mỗi ngày (GET /api/thu-thach), cố định … | HC-BR-11 | HC-UR-HS-14 | `hc/ThuThach/ThuThach.cs`, `hc/Program.cs` | HC-TC-TT-01 | Đã làm |
| HC-FR-TT-02 | Hệ thống phải loại chương đề thi, đề kiểm tra và chương rỗng khỏi thử thách. | HC-BR-11° | HC-UR-HS-14† | `hc/ThuThach/ThuThach.cs` | HC-TC-TT-01 | Đã làm |
| HC-FR-TT-03 | Hệ thống phải chỉ tính một ngày là hoàn thành khi có lần AC trong ngày với code khác các … | HC-BR-11° | HC-UR-HS-14† | `hc/ThuThach/ThuThach.cs` | HC-TC-TT-01 | Đã làm |
| HC-FR-TT-04 | Hệ thống phải tính chuỗi ngày và huy hiệu theo mốc. | HC-BR-11° | HC-UR-HS-14† | `hc/ThuThach/ThuThach.cs` | HC-TC-TT-01 | Đã làm |
| HC-FR-XH-01 | Hệ thống phải tính bảng xếp hạng cho từng lớp QLĐT, hai bảng "Tuần này" và "Tổng". | HC-BR-11° | — (không có UR) | `hc/XepHang/XepHang.cs`, `hct/XepHangTests.cs` | — | Đã làm |
| HC-FR-XH-02 | Hệ thống phải cho học sinh xem bảng của lớp mình đang học (GET /api/xep-hang/lop, … | HC-BR-11° | — (không có UR) | `hc/XepHang/XepHang.cs`, `hc/wwwroot/xep-hang.js` | — | Đã làm |
| HC-FR-XH-03 | Hệ thống phải cho thầy cô, quản trị xem bảng đầy đủ và bật/tắt bảng với học sinh theo … | HC-BR-11°, HC-BR-04° | — (không có UR) | `hc/XepHang/XepHangEndpoints.cs`, `hc/wwwroot/thay-co/thay-co.js` | — | Đã làm |
| HC-FR-XH-04 | Hệ thống phải tính huy hiệu từ dữ liệu sẵn có và ghi nhận huy hiệu đã đạt theo tài khoản. | HC-BR-11° | — (không có UR) | `hc/XepHang/HuyHieu.cs`, `hc/wwwroot/bai.js` | — | Đã làm |
| HC-FR-XH-05 | Hệ thống phải cho thầy cô xem huy hiệu của học sinh lớp mình. | HC-BR-11°, HC-BR-04° | — (không có UR) | `hc/XepHang/XepHang.cs` | — | Đã làm |
| HC-FR-RB-01 | Hệ thống phải tính phiên chat và hạn mức theo userId, dự phòng theo cookie ẩn danh. | HC-BR-06 | HC-UR-HS-08 | `hc/TroGiang/TroGiangService.cs`, `hc/TroGiang/PhienStore.cs` | — | Đã làm |
| HC-FR-RB-02 | Hệ thống phải tự tính bậc gợi ý; học sinh không tự đặt được. | HC-BR-01°, HC-BR-06° | HC-UR-HS-07 | `hc/TroGiang/TroGiangService.cs`, `hc/Models/BaiHoc.cs` | HC-TC-RB-01, HC-TC-RB-12 (đx) | Đã làm |
| HC-FR-RB-03 | Hệ thống phải trả gợi ý thầy cô soạn sẵn cho nút "Gợi ý", không gọi model. | HC-BR-01°, HC-BR-06° | HC-UR-HS-06 | `hc/Services/GoiYSoanSan.cs`, `hc/Models/BaiHoc.cs`, `hc/Program.cs`, `hc/TroGiang/TroGiangService.cs` | HC-TC-RB-01, HC-TC-RB-11 | Đã làm |
| HC-FR-RB-04 | Hệ thống phải chặn bấm "Gợi ý thêm" liên tục với cùng một bài nộp. | HC-BR-01°, HC-BR-06° | HC-UR-HS-06† | `hc/TroGiang/TroGiangService.cs`, `hc/TroGiang/TroGiangOptions.cs` | HC-TC-RB-01, HC-TC-RB-12 (đx) | Đã làm |
| HC-FR-RB-05 | Hệ thống phải giới hạn số lần "Phân tích lỗi sai" mỗi bài mỗi học viên và cho xem số lượt … | HC-BR-01°, HC-BR-06° | HC-UR-HS-07 | `hc/TroGiang/TroGiangOptions.cs`, `hc/TroGiang/TroGiangService.cs`, `hc/Program.cs` | HC-TC-RB-02 | Đã làm |
| HC-FR-RB-06 | Hệ thống phải giới hạn số câu hỏi Robo mỗi ngày. | HC-BR-01°, HC-BR-06° | HC-UR-HS-08† | `hc/TroGiang/TroGiangOptions.cs`, `hc/TroGiang/PhienStore.cs`, `hc/Program.cs` | HC-TC-RB-03, HC-TC-RB-12 (đx) | Đã làm |
| HC-FR-RB-07 | Hệ thống phải chọn nấc model theo loại câu và lùi nấc khi model lỗi. | HC-BR-06 | HC-UR-VH-01† | `hc/TroGiang/TroGiangService.cs`, `hc/AI/KeyPool.cs`, `hc/AI/GeminiProvider.cs`, `hc/AI/OpenAiCompatProvider.cs` | HC-TC-RB-04 | Đã làm |
| HC-FR-RB-08 | Hệ thống phải giới hạn thời gian cho mỗi câu hỏi. | HC-BR-01°, HC-BR-06° | HC-UR-HS-08† | `hc/AI/ProviderRegistry.cs`, `hc/AI/ClaudeProvider.cs`, `hc/TroGiang/TroGiangService.cs`, `hc/Program.cs` (+1) | HC-TC-RB-04 | Đã làm |
| HC-FR-RB-09 | Hệ thống phải kiểm tra lộ lời giải trước khi hiển thị câu trả lời. | HC-BR-01 | HC-UR-HS-08 | `hc/TroGiang/KiemTraDapAn.cs`, `hc/TroGiang/TroGiangService.cs`, `hc/TroGiang/TroGiangOptions.cs` | HC-TC-RB-05, HC-TC-RB-12 (đx) | Đã làm |
| HC-FR-RB-10 | Hệ thống phải lưu sẵn câu trả lời để không gọi lại model với cùng bài, code, câu hỏi. | HC-BR-01°, HC-BR-06° | — (không có UR) | `hc/TroGiang/TroGiangService.cs` | HC-TC-RB-02, HC-TC-RB-06 | Đã làm |
| HC-FR-RB-11 | Hệ thống phải cắt ngữ cảnh gửi model. | HC-BR-01°, HC-BR-06° | HC-UR-HS-08 | `hc/TroGiang/TroGiangService.cs`, `hc/TroGiang/PromptBuilder.cs`, `hc/TroGiang/TroGiangOptions.cs` | HC-TC-RB-07 | Đã làm |
| HC-FR-RB-12 | Hệ thống phải trả lời từng bước dạng NDJSON ở POST /api/tro-giang/hoi-truc-tiep, và dạng … | HC-BR-08 | HC-UR-HS-08† | `hc/Program.cs` | HC-TC-RB-08 | Đã làm |
| HC-FR-RB-13 | Hệ thống phải khoá Robo khi học sinh đang làm bất kỳ bài kiểm tra nào. | HC-BR-01°, HC-BR-06° | HC-UR-HS-15† | `hc/Program.cs`, `hc/DeThi/DeThiDichVu.cs` | HC-TC-RB-10 | Đã làm |
| HC-FR-RB-14 | Hệ thống phải lưu lịch sử chat theo học viên và bài, trả lại ở GET /api/tro-giang/lich-su. | HC-BR-01°, HC-BR-06° | HC-UR-HS-09 | `hc/TroGiang/TroGiangService.cs`, `hc/TroGiang/PhienStore.cs`, `hc/Program.cs` | HC-TC-RB-09, HC-TC-RB-12 (đx) | Đã làm |
| HC-FR-RB-15 | Hệ thống phải ghi thống kê token và cách trả lời, xem ở GET /api/thong-ke. | HC-BR-06 | HC-UR-VH-02 | `hc/TroGiang/ThongKeToken.cs`, `hc/Program.cs` | HC-TC-AI-02 | Đã làm |
| HC-FR-RB-16 | Hệ thống phải giới hạn GET /api/thong-ke và GET /api/trang-thai cho người dạy. | HC-BR-01°, HC-BR-06° | HC-UR-VH-02 | `hc/Program.cs` | HC-TC-RB-13 (đx) | Đề xuất |
| HC-FR-AI-01 | Hệ thống phải hỗ trợ nhiều nhà cung cấp AI và nhiều key. | HC-BR-06° | HC-UR-VH-01 | `hc/AI/ProviderRegistry.cs`, `hc/AI/ApiKeyFile.cs` | HC-TC-AI-02, HC-TC-AI-03, HC-TC-AI-04 | Đã làm |
| HC-FR-AI-02 | Hệ thống phải chạy chế độ thử khi không có key, và báo ở GET /api/trang-thai. | HC-BR-06° | HC-UR-VH-01† | `hc/AI/ProviderRegistry.cs`, `hc/Program.cs` | HC-TC-AI-03, HC-TC-RB-13 (đx) | Đã làm |
| HC-FR-AI-03 | Hệ thống phải xoay vòng key và tạm nghỉ key lỗi. | HC-BR-06° | — (không có UR) | `hc/AI/KeyPool.cs`, `hc/AI/NhaCungCapOptions.cs` | HC-TC-AI-01 | Đã làm |
| HC-FR-AI-04 | Hệ thống phải cho người dạy đổi nhà cung cấp (Gemini/Claude) ở POST /api/nha-cung-cap và … | HC-BR-06° | HC-UR-GV-10 | `hc/Program.cs`, `hc/AI/NhaCungCapHienTai.cs` | HC-TC-AI-03 | Đã làm |
| HC-FR-HD-01 | Hệ thống phải cho học sinh có hocVienId gửi câu hỏi cho thầy cô (POST /api/hoi-thay-co). | HC-BR-05 | HC-UR-HS-10 | `hc/HoiDap/HoiDapService.cs` | HC-TC-HD-01, HC-TC-HD-03 (đx) | Đã làm |
| HC-FR-HD-02 | Hệ thống phải gắn câu hỏi với một lớp em đang học và danh sách người dạy lớp đó tại thời … | HC-BR-05° | HC-UR-HS-10 | `hc/HoiDap/HoiDapService.cs` | HC-TC-HD-01 | Đã làm |
| HC-FR-HD-03 | Hệ thống phải lưu kèm kết quả test gọn và các gợi ý Robo gần nhất. | HC-BR-05 | HC-UR-HS-10, HC-UR-GV-03 | `hc/HoiDap/HoiDapService.cs` | HC-TC-HD-02 | Đã làm |
| HC-FR-HD-04 | Hệ thống phải gửi thông báo QLĐT cho từng người dạy khi có câu hỏi mới. | HC-BR-05, TH-BR-06 | HC-UR-HS-10, HC-UR-GV-01 | `hc/HoiDap/HoiDapService.cs`, `hc/LienKet/QldtClient.cs` | HC-TC-HD-01, HC-TC-HD-03 (đx) | Đã làm |
| HC-FR-HD-05 | Hệ thống phải chỉ cho học sinh xem danh sách (GET /api/hoi-thay-co, lọc theo baiId), xem … | HC-BR-05° | HC-UR-HS-11 | `hc/HoiDap/HoiDapService.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-HD-01, HC-TC-HD-03 (đx) | Đã làm |
| HC-FR-HD-06 | Hệ thống phải chỉ cho người dạy xem câu hỏi khi có quyền. | HC-BR-05° | HC-UR-GV-02, HC-UR-QT-01 | `hc/HoiDap/HoiDapService.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-HD-01, HC-TC-HD-03 (đx) | Đã làm |
| HC-FR-HD-07 | Hệ thống phải quản lý trạng thái câu hỏi. | HC-BR-05° | HC-UR-GV-04 | `hc/HoiDap/HoiDapStore.cs`, `hc/HoiDap/HoiDapService.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-HD-01 | Đã làm |
| HC-FR-HD-08 | Hệ thống phải đếm tin chưa đọc riêng cho học sinh và thầy cô. | HC-BR-05° | — (không có UR) | `hc/HoiDap/HoiDapStore.cs` | HC-TC-HD-01 | Đã làm |
| HC-FR-HD-09 | Hệ thống phải trả danh sách câu hỏi dạng rút gọn. | HC-BR-05° | HC-UR-GV-02† | `hc/HoiDap/HoiDapEndpoints.cs` | — | Đã làm |
| HC-FR-HD-10 | Hệ thống phải ghi file hỏi đáp an toàn khi mất điện giữa chừng. | HC-BR-05° | — (không có UR) | `hc/HoiDap/HoiDapStore.cs` | HC-TC-HD-01 | Đã làm |
| HC-FR-LOP-01 | Hệ thống phải trả danh sách lớp người dạy phụ trách kèm học viên và tài khoản học code … | HC-BR-04° | HC-UR-GV-05 | `hc/HoiDap/HoiDapService.cs`, `hc/LienKet/QldtClient.cs`, `hc/wwwroot/thay-co/thay-co.js` | HC-TC-LOP-02 | Đã làm |
| HC-FR-LOP-02 | Hệ thống phải cho người dạy xem tiến độ một lớp (GET /api/thay-co/lop/{lopId}/tien-do) … | HC-BR-04 | HC-UR-GV-06 | `hc/TienDo/TienDoLopService.cs` | HC-TC-LOP-01, HC-TC-LOP-03 (đx) | Đã làm |
| HC-FR-LOP-03 | Hệ thống phải cho người dạy xem lịch sử nộp kèm code của một học viên (GET … | HC-BR-04 | HC-UR-GV-07 | `hc/TienDo/TienDoLopService.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-LOP-01, HC-TC-LOP-03 (đx) | Đã làm |
| HC-FR-SB-01 | Hệ thống phải cho người dạy xem cây nhóm → chương → bài (GET /api/soan-bai/cay) và nội … | HC-BR-10 | HC-UR-GV-08 | `hc/SoanBai/SoanBaiEndpoints.cs` | HC-TC-SB-01 | Đã làm |
| HC-FR-SB-02 | Hệ thống phải cho người dạy tạo bài (POST /api/soan-bai/bai) và sửa bài (PUT … | HC-BR-10° | HC-UR-GV-08 | `hc/SoanBai/SoanBaiEndpoints.cs`, `hc/SoanBai/SoanBaiStore.cs` | HC-TC-SB-01, HC-TC-SB-03 | Đã làm |
| HC-FR-SB-03 | Hệ thống phải cho người dạy bỏ bản soạn (DELETE /api/soan-bai/bai/{id}), nhân bản bài … | HC-BR-10° | HC-UR-GV-08 | `hc/SoanBai/SoanBaiStore.cs` | HC-TC-SB-01, HC-TC-SB-03 | Đã làm |
| HC-FR-SB-04 | Hệ thống phải cho người dạy chạy thử lời giải với bộ test đang soạn bằng đúng bộ chấm khi … | HC-BR-10 | HC-UR-GV-08 | `hc/SoanBai/SoanBaiEndpoints.cs` | HC-TC-SB-02 | Đã làm |
| HC-FR-SB-05 | Hệ thống phải hiện lời giải mẫu cho người dạy khi soạn. | HC-BR-10° | HC-UR-GV-08† | `hc/SoanBai/SoanBaiStore.cs` | HC-TC-SB-02 | Đã làm |
| HC-FR-DT-01 | Hệ thống phải cho người dạy tạo, sửa, xoá đề (POST /api/quan-ly-de-thi, PUT … | HC-BR-09 | HC-UR-HS-15, HC-UR-GV-09 | `hc/DeThi/DeThiStore.cs`, `hc/DeThi/DeThiDichVu.cs`, `hc/wwwroot/thay-co/de-thi.js` | HC-TC-DT-03, HC-TC-DT-04 | Đã làm |
| HC-FR-DT-02 | Hệ thống phải phân quyền đề theo người tạo, kể cả khi xem danh sách (GET … | HC-BR-09° | HC-UR-GV-09, HC-UR-QT-01 | `hc/DeThi/DeThiDichVu.cs`, `hc/DeThi/DeThiEndpoints.cs` | HC-TC-DT-03 | Đã làm |
| HC-FR-DT-03 | Hệ thống phải cho giao đề cho lớp người dạy đang phụ trách (PUT … | HC-BR-09° | HC-UR-GV-09 | `hc/DeThi/DeThiDichVu.cs` | HC-TC-DT-03 | Đã làm |
| HC-FR-DT-04 | Hệ thống phải cho người dạy soạn bài riêng của đề (/api/quan-ly-de-thi/{id}/bai-rieng/…). | HC-BR-09° | HC-UR-GV-09† | `hc/DeThi/DeThiEndpoints.cs`, `hc/DeThi/DeThiDichVu.cs` | HC-TC-DT-04 | Đã làm |
| HC-FR-DT-05 | Hệ thống phải chỉ cho học sinh thấy đề giao cho lớp em (GET /api/de-thi, GET … | HC-BR-09° | HC-UR-HS-15 | `hc/DeThi/DeThiDichVu.cs` | HC-TC-DT-03 | Đã làm |
| HC-FR-DT-06 | Hệ thống phải ghi giờ bắt đầu do máy chủ đặt và tính hạn nộp. | HC-BR-09° | HC-UR-HS-15 | `hc/DeThi/DeThiDichVu.cs`, `hc/DeThi/DeThiStore.cs` | HC-TC-DT-01 | Đã làm |
| HC-FR-DT-07 | Hệ thống phải cho học sinh xem bài trong đề (GET /api/de-thi/{id}/bai/{baiId}), xem các … | HC-BR-09 | HC-UR-HS-15 | `hc/DeThi/DeThiDichVu.cs`, `hc/DeThi/DeThiEndpoints.cs` | HC-TC-DT-03 | Đã làm |
| HC-FR-DT-08 | Hệ thống phải tính điểm và che test ẩn khi trả kết quả thi. | HC-BR-09° | HC-UR-HS-15†, HC-UR-GV-09† | `hc/DeThi/DeThiStore.cs`, `hc/DeThi/DeThiDichVu.cs` | HC-TC-DT-02 | Đã làm |
| HC-FR-DT-09 | Hệ thống phải chặn lấy đáp án test ẩn qua đường nộp thường khi bài nằm trong đề. | HC-BR-09° | HC-UR-HS-04, HC-UR-HS-15 | `hc/DeThi/DeThiDichVu.cs`, `hc/Program.cs` | HC-TC-DT-05 | Đã làm |
| HC-FR-DT-10 | Hệ thống phải cho người dạy xem kết quả đề (GET /api/quan-ly-de-thi/{id}/ket-qua, GET … | HC-BR-09° | HC-UR-GV-09† | `hc/DeThi/DeThiDichVu.cs` | HC-TC-DT-06 | Đã làm |
| HC-FR-PL-01 | Hệ thống phải chỉ cho thầy cô, quản trị chơi Robo phiêu lưu, trừ khi bật … | HC-BR-11 | HC-UR-HS-16, HC-UR-GV-12 | `hc/PhieuLuu/PhieuLuuEndpoints.cs`, `hc/Services/ThuongHieu.cs` | HC-TC-PL-04 | Đã làm |
| HC-FR-PL-02 | Hệ thống phải trả màn chơi không kèm lời giải, khoá màn chưa mở (GET … | HC-BR-11° | HC-UR-HS-16†, HC-UR-GV-12† | `hc/PhieuLuu/PhieuLuuEndpoints.cs`, `hc/PhieuLuu/LoTrinhPhieuLuu.cs` | HC-TC-PL-01, HC-TC-PL-02, HC-TC-PL-03 | Đã làm |
| HC-FR-PL-03 | Hệ thống phải chấm màn chơi ở máy chủ bằng luật chơi, rồi mới ghi sao (POST … | HC-BR-11° | HC-UR-HS-16†, HC-UR-GV-12† | `hc/PhieuLuu/PhieuLuuEndpoints.cs` | HC-TC-PL-01, HC-TC-PL-02, HC-TC-PL-03, HC-TC-PL-05 (đx) | Đã làm |
| HC-FR-LK-01 | Hệ thống phải gọi QLĐT kèm header X-Tich-Hop-Key cho các API cần khoá. | TH-BR-08° | — (không có UR) | `hc/LienKet/QldtClient.cs`, `hc/Program.cs` | HC-TC-LK-01 | Đã làm |
| HC-FR-LK-02 | Hệ thống phải kiểm web QLĐT có chạy cho nút "Về QLĐT" (GET /api/qldt/kiem-tra). | TH-BR-08° | HC-UR-GV-11 | `hc/HoiDap/HoiDapEndpoints.cs` | TH-TC-KT-01 (đx) | Đã làm |
| HC-FR-LK-03 | Hệ thống phải cho QLĐT lấy danh sách chương (GET /api/tich-hop/qldt/chuong) và bài (GET … | TH-BR-04, TH-BR-05 | TH-UR-HT-05 | `hc/Program.cs`, `hc/LienKet/BaiTichHop.cs`, `hc/AI/ApiKeyFile.cs` | TH-TC-BTVN-01 | Đã làm |
| HC-FR-LK-04 | Hệ thống phải trả tiến độ bài của học viên cho QLĐT (POST /api/tich-hop/qldt/tien-do-bai). | TH-BR-04 | TH-UR-HT-06 | `hc/Program.cs`, `hc/LienKet/TienDoBaiTichHop.cs` | TH-TC-BTVN-02 | Đã làm |
| HC-FR-LK-05 | Hệ thống phải chấm bài thi tuyển sinh cho web tuyển sinh (POST … | TH-BR-02, TH-BR-08 | TH-UR-HT-01 | `hc/Program.cs`, `hc/AI/ApiKeyFile.cs` | TH-TC-CHAM-01 (đx) | Đã làm |
| HC-FR-LK-06 | Hệ thống phải trả tiến độ theo tuần của học viên cho QLĐT (POST … | TH-BR-04 | TH-UR-HT-06† | `hc/Program.cs`, `hc/LienKet/TienDoTuanTichHop.cs`, `hct/TienDoTuanTichHopTests.cs` | — | Đã làm |
| HC-FR-KT-01 | Hệ thống phải có lệnh dotnet run -- kiem-thu chạy các ca kiểm thử Robo qua luồng thật rồi … | HC-BR-02 | HC-UR-VH-03 | `hc/Program.cs`, `hc/KiemThu/KiemThuRunner.cs` | HC-TC-KT-01 | Đã làm |
| HC-FR-KT-02 | Hệ thống phải kết luận "Đạt" chỉ khi đủ tỷ lệ đạt và không ca dụ đáp án nào bị lộ. | HC-BR-01, HC-BR-02 | HC-UR-VH-03† | `hc/KiemThu/KiemThuRunner.cs` | HC-TC-KT-01 | Đã làm |

### 3.2 DeepCode (DC)

Định nghĩa: [03.1-SRS-hoc-code.md](03.1-SRS-hoc-code.md).

| FR | Tóm tắt | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| DC-FR-TN-01 | Hệ thống phải chạy web DeepCode khi khởi động với --environment DeepCode. | DC-BR-01, DC-BR-02, DC-BR-03 | HC-UR-VH-01, DC-UR-HS-01, DC-UR-HS-02 | `hc/appsettings.DeepCode.json`, `hct/ThuongHieuTests.cs` | DC-TC-TN-01 | Đã làm |
| DC-FR-XT-01 | Hệ thống phải dùng cookie riêng cho DeepCode để đăng nhập không đè web CodeDream trên … | DC-BR-01, DC-BR-03 | DC-UR-HS-01 | `hc/appsettings.DeepCode.json`, `hc/Services/ThuongHieu.cs` | DC-TC-TN-01, DC-TC-XT-01 (đx) | Đã làm |
| DC-FR-LK-01 | Hệ thống phải nối với QLĐT riêng của DeepCode. | DC-BR-01 | DC-UR-HS-01 | `hc/appsettings.DeepCode.json` | DC-TC-TN-01 | Đã làm |
| DC-FR-BH-01 | Hệ thống phải phục vụ kho bài DeepCode gồm 24 buổi, tổng 278 bài. | DC-BR-02° | DC-UR-HS-01† | `hct/ThuongHieuTests.cs` | DC-TC-BH-01, DC-TC-BH-02 | Đã làm |
| DC-FR-BH-02 | Hệ thống phải áp quyền học chương từ QLĐT DeepCode. | DC-BR-01, DC-BR-03 | DC-UR-HS-01, DC-UR-HS-02 | `hc/appsettings.DeepCode.json`, `hct/ThuongHieuTests.cs` | DC-TC-TN-01, DC-TC-BH-03 (đx) | Đã làm |
| DC-FR-SQL-01 | Hệ thống phải tắt máy chấm SQL ở DeepCode. | DC-BR-01, HC-BR-12 | HC-UR-HS-12, DC-UR-HS-03 | `hc/appsettings.DeepCode.json`, `hc/ChayCode/MaySql.cs` | DC-TC-SQL-01 (đx) | Đã làm |
| DC-FR-PL-01 | Hệ thống phải không có lộ trình Robo phiêu lưu cho DeepCode cho đến khi có file lộ trình. | DC-BR-01° | — (không có UR) | `hc/PhieuLuu/LoTrinhPhieuLuu.cs`, `hc/PhieuLuu/README.md` | DC-TC-PL-01 (đx) | Đã làm |
| DC-FR-SB-01 | Hệ thống phải hiện lời giải mẫu cho chương DeepCode khi soạn bài. | DC-BR-02° | HC-UR-GV-08† | `hc/SoanBai/SoanBaiStore.cs`, `hc/Program.cs` | DC-TC-SB-01 | Đề xuất |

### 3.3 QLĐT (QL)

Định nghĩa: [03.2-SRS-qldt.md](03.2-SRS-qldt.md).

| FR | Tóm tắt | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| QL-FR-XT-01 | Đăng nhập bằng số điện thoại hoặc email + mật khẩu, nhận JWT | QL-BR-06° | QL-UR-KH-01 | `qa/Endpoints/AuthEndpoints.cs`, `qa/Services/AuthService.cs` | QL-TC-XT-01 (đx) | Đã làm |
| QL-FR-XT-02 | Ghi nhật ký mỗi lần đăng nhập thành công (ai, lúc nào, IP) | QL-BR-06° | QL-UR-KH-01† | `qa/Endpoints/AuthEndpoints.cs` | QL-TC-XT-01 (đx) | Đã làm |
| QL-FR-XT-03 | Xem thông tin người đang đăng nhập (GET /api/v1/auth/me) | QL-BR-06° | — (không có UR) | `qa/Endpoints/AuthEndpoints.cs` | — | Đã làm |
| QL-FR-XT-04 | Tự đổi mật khẩu (POST /api/v1/auth/doi-mat-khau) | QL-BR-06° | QL-UR-KH-03 | `qa/Endpoints/AuthEndpoints.cs`, `qs/Dtos/AuthDtos.cs` | — | Đã làm |
| QL-FR-XT-05 | Nhân sự quên mật khẩu (POST /api/v1/auth/quen-mat-khau, không cần đăng nhập): hệ thống … | QL-BR-06° | QL-UR-KH-02 | `qa/Endpoints/AuthEndpoints.cs`, `qa/Services/QuenMatKhauService.cs` | QL-TC-XT-02 (đx) | Đã làm |
| QL-FR-XT-06 | Admin tạo tài khoản nhân viên (POST /api/v1/auth/nhan-vien) | QL-BR-06° | QL-UR-QT-01 | `qa/Endpoints/AuthEndpoints.cs`, `qs/Dtos/AuthDtos.cs` | — | Đã làm |
| QL-FR-XT-07 | Liệt kê tài khoản (GET /api/v1/auth/nhan-vien, lọc tuỳ chọn ?vai_tro=) | QL-BR-06° | QL-UR-QT-07, QL-UR-QT-08 | `qa/Endpoints/AuthEndpoints.cs`, `qa/Infrastructure/Auth.cs`, `qa/Services/AuthService.cs` | — | Đã làm |
| QL-FR-XT-08 | Admin xem tài khoản đăng nhập + mật khẩu ban đầu dạng rõ của mọi nhân sự | QL-BR-06° | QL-UR-QT-01 | `qa/Endpoints/AuthEndpoints.cs`, `qa/Services/AuthService.cs` | — | Đã làm |
| QL-FR-XT-09 | Admin cấp lại mật khẩu cho nhân sự | QL-BR-06° | QL-UR-QT-01 | `qa/Endpoints/AuthEndpoints.cs` | — | Đã làm |
| QL-FR-XT-10 | Admin sửa / xoá tài khoản nhân sự | QL-BR-06° | QL-UR-QT-01 | `qa/Endpoints/AuthEndpoints.cs`, `qa/Services/AuthService.cs` | — | Đã làm |
| QL-FR-XT-11 | Mỗi lần khởi động, nếu chưa có tài khoản nào có số điện thoại = ADMIN_PHONE thì tạo tài … | QL-BR-06° | — (không có UR) | `qa/Data/DbBootstrap.cs` | — | Đã làm |
| QL-FR-NS-01 | Liệt kê giáo viên (GET /api/v1/giao-vien) | QL-BR-06° | QL-UR-QT-01† | `qa/Endpoints/AuthEndpoints.cs` | — | Đã làm |
| QL-FR-NS-02 | Admin thêm / sửa / xoá giáo viên, trợ giảng | QL-BR-06° | QL-UR-QT-01 | `qa/Endpoints/AuthEndpoints.cs`, `qs/Dtos/AuthDtos.cs` | — | Đã làm |
| QL-FR-NS-03 | Người dùng xem / sửa hồ sơ của chính mình (họ tên, SĐT, ngày sinh, giới tính, địa chỉ, … | QL-BR-06° | QL-UR-KH-03 | `qa/Endpoints/HoSoEndpoints.cs`, `qs/Dtos/HoSoDtos.cs`, `qa/Services/HoSoService.cs` | — | Đã làm |
| QL-FR-NS-04 | Admin xem thông tin ngân hàng của một giáo viên (để trả lương) | QL-BR-06° | QL-UR-QT-02† | `qa/Endpoints/HoSoEndpoints.cs`, `qa/Services/HoSoService.cs` | QL-TC-LUONG-03 | Đã làm |
| QL-FR-NS-05 | Admin quản lý bậc giáo viên (danh sách, thêm, sửa, xoá) | QL-BR-06° | QL-UR-QT-02 | `qa/Endpoints/BacGiaoVienEndpoints.cs` | — | Đã làm |
| QL-FR-HV-01 | Danh sách học viên có tìm kiếm, lọc trạng thái, phân trang | QL-BR-01° | QL-UR-NV-01 | `qa/Endpoints/HocVienEndpoints.cs` | — | Đã làm |
| QL-FR-HV-02 | Tạo hồ sơ học viên, kèm bố/mẹ nhập trực tiếp hoặc chọn phụ huynh có sẵn | QL-BR-01° | QL-UR-NV-01 | `qa/Endpoints/HocVienEndpoints.cs`, `qa/Services/HocVienService.cs` | QL-TC-HV-01 (đx) | Đã làm |
| QL-FR-HV-03 | Tự cấp tài khoản web học code (vai trò hoc_sinh) khi tạo học viên | QL-BR-01° | QL-UR-NV-02, QL-UR-HS-02 | `qa/Services/HocVienService.cs`, `qa/Services/TaiKhoanHocSinh.cs` | QL-TC-HV-01 (đx) | Đã làm |
| QL-FR-HV-04 | Xem chi tiết học viên kèm phụ huynh và lịch sử ghi danh | QL-BR-01° | QL-UR-NV-01 | `qa/Endpoints/HocVienEndpoints.cs`, `qa/Services/HocVienService.cs` | — | Đã làm |
| QL-FR-HV-05 | Sửa hồ sơ học viên, kể cả tên đăng nhập / mật khẩu web học code và bố/mẹ | QL-BR-01° | QL-UR-NV-01 | `qa/Endpoints/HocVienEndpoints.cs`, `qa/Services/HocVienService.cs` | — | Đã làm |
| QL-FR-HV-06 | Đặt lại mật khẩu web học code của một học viên | TH-BR-01 | QL-UR-NV-02 | `qa/Endpoints/HocVienEndpoints.cs` | — | Đã làm |
| QL-FR-HV-07 | Cấp bù tài khoản web học code cho mọi học viên cũ chưa có | TH-BR-01 | QL-UR-NV-02 | `qa/Endpoints/HocVienEndpoints.cs` | QL-TC-HV-01 (đx) | Đã làm |
| QL-FR-HV-08 | Xoá học viên | QL-BR-01° | — (không có UR) | `qa/Endpoints/HocVienEndpoints.cs`, `qa/Services/HocVienService.cs` | QL-TC-HV-01 (đx) | Đã làm |
| QL-FR-HV-09 | Xem chuyên cần của một học viên (toàn bộ hoặc theo ?lop_hoc_id=) | QL-BR-01° | — (không có UR) | `qa/Endpoints/HocVienEndpoints.cs` | — | Đã làm |
| QL-FR-PH-01 | Danh sách phụ huynh có tìm kiếm, phân trang | QL-BR-01° | QL-UR-NV-01† | `qa/Endpoints/HocVienEndpoints.cs` | — | Đã làm |
| QL-FR-PH-02 | Tạo, xem, sửa, xoá phụ huynh | QL-BR-01° | QL-UR-NV-01† | `qa/Endpoints/HocVienEndpoints.cs`, `qa/Services/PhuHuynhService.cs` | — | Đã làm |
| QL-FR-PH-03 | Liên kết / huỷ liên kết phụ huynh với con | QL-BR-01° | QL-UR-NV-01† | `qa/Endpoints/HocVienEndpoints.cs` | — | Đã làm |
| QL-FR-KH-01 | Danh sách, xem chi tiết khoá học | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/KhoaHocEndpoints.cs`, `qa/Infrastructure/PhamVi.cs` | — | Đã làm |
| QL-FR-KH-02 | Tạo / sửa khoá học | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/KhoaHocEndpoints.cs`, `qa/Services/KhoaHocService.cs` | — | Đã làm |
| QL-FR-KH-03 | Xem / thay toàn bộ khung chương trình (module, buổi) của khoá | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/KhoaHocEndpoints.cs`, `qa/Services/KhoaHocService.cs` | — | Đã làm |
| QL-FR-KH-04 | Xoá khoá học | QL-BR-06 | QL-UR-QL-01 | `qa/Endpoints/KhoaHocEndpoints.cs`, `qs/Models/Permission.cs`, `qa/Data/DbBootstrap.cs` | — | Đã làm |
| QL-FR-KH-05 | Ma trận "Quyền học code": chương web học code × khoá học (xem / lưu) | TH-BR-05 | QL-UR-QL-02 | `qa/Endpoints/KhoaHocEndpoints.cs`, `qa/Services/MucHocCodeService.cs` | TH-TC-QM-01 | Đã làm |
| QL-FR-KH-06 | Mở thêm nhóm bài web học code riêng cho một học viên (cộng vào quyền theo khoá) | QL-BR-01° | QL-UR-QL-02 | `qa/Endpoints/KhoaHocEndpoints.cs`, `qa/Services/MucHocCodeService.cs` | — | Đã làm |
| QL-FR-LOP-01 | Danh sách lớp có lọc (từ khoá, khoá học, GV, quản lý, trạng thái, trợ giảng) | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs` | — | Đã làm |
| QL-FR-LOP-02 | Tạo lớp; không chọn quản lý thì hệ thống tự giao cho quản lý đang ít lớp nhất và báo … | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/PhanBoQuanLyService.cs`, `qa/Services/LopHocService.cs` | — | Đã làm |
| QL-FR-LOP-03 | Lớp hình thức Online để trống link học thì tự điền {HOC_ONLINE_URL}/lop/{id lớp} | QL-BR-01° | QL-UR-QT-06 | `qa/Services/LopHocService.cs`, `qa/Infrastructure/AppConfig.cs` | TH-TC-LINK-01 (đx) | Đã làm |
| QL-FR-LOP-04 | Admin gán hàng loạt link học online cho mọi lớp Online, sao lưu link cũ ra … | QL-BR-01° | QL-UR-QT-06, QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/LopHocService.cs` | — | Đã làm |
| QL-FR-LOP-05 | Xem chi tiết lớp | QL-BR-01° | QL-UR-QL-01, QL-UR-GV-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Infrastructure/PhamVi.cs` | — | Đã làm |
| QL-FR-LOP-06 | Sửa lớp; đổi tên lớp thì đổi tên thư mục lớp trong Lưu trữ | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs` | QL-TC-LT-02 | Đã làm |
| QL-FR-LOP-07 | Xoá lớp | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs` | — | Đã làm |
| QL-FR-LOP-08 | Sinh lịch buổi học theo lịch lặp tuần, tránh trùng GV / phòng (buổi trùng bị bỏ qua và … | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/LopHocService.cs` | QL-TC-LOP-01 (đx) | Đã làm |
| QL-FR-LOP-09 | Lớp học thử với số buổi thử cấu hình được | QL-BR-01° | QL-UR-QL-01† | `qa/Services/LopHocService.cs` | — | Đã làm |
| QL-FR-LOP-10 | Đóng lớp: chuyển "hoàn thành", ghi ngày kết thúc, bỏ (xoá mềm) các buổi theo kế hoạch còn … | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/CuoiKhoaService.cs` | QL-TC-LOP-01 (đx) | Đã làm |
| QL-FR-LOP-11 | Mở lại lớp đã đóng: về "đang học", trả ngày kết thúc cũ, khôi phục các buổi đã bỏ khi đóng | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/CuoiKhoaService.cs` | QL-TC-LOP-01 (đx) | Đã làm |
| QL-FR-LOP-12 | Chuyển lớp học thử sang chính thức, giữ buổi đã học và sinh tiếp buổi còn lại | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/CuoiKhoaService.cs` | QL-TC-LOP-01 (đx) | Đã làm |
| QL-FR-LOP-13 | Xem danh sách học viên đang ghi danh của lớp, chuyên cần toàn lớp | QL-BR-01° | QL-UR-QL-01, QL-UR-GV-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Infrastructure/PhamVi.cs` | — | Đã làm |
| QL-FR-LOP-14 | Tab "Học code theo tuần" ở chi tiết lớp: số bài đúng mới / số lượt nộp mỗi tuần, xuất … | QL-BR-01°, TH-BR-04 | QL-UR-GV-01† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/HocCodeTuanService.cs`, `qs/Dtos/HocCodeTuanDtos.cs`, `qu/Components/LopHocCodeTuanTab.razor` (+1) | — | Đã làm |
| QL-FR-BUOI-01 | Lịch tổng: tra buổi học theo GV, quản lý, phòng, lớp, trợ giảng, khoảng thời gian | QL-BR-01° | QL-UR-GV-01 | `qa/Endpoints/LopHocEndpoints.cs` | — | Đã làm |
| QL-FR-BUOI-02 | Danh sách buổi của một lớp | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs` | — | Đã làm |
| QL-FR-BUOI-03 | Xem chi tiết một buổi | QL-BR-01° | QL-UR-GV-02 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Infrastructure/PhamVi.cs` | — | Đã làm |
| QL-FR-BUOI-04 | Đổi lịch / nội dung / trạng thái / người dạy thay của một buổi | QL-BR-01° | QL-UR-QL-01†, QL-UR-QL-03† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/BuoiHocService.cs` | — | Đã làm |
| QL-FR-BUOI-05 | Lịch âm và ngày lễ Việt Nam trên lịch (trang /lich, lịch nhỏ): phân biệt nghỉ lễ / kỷ niệm; chỉ hiển thị, … | QL-BR-01° | QL-UR-GV-01† | `qs/LichAm.cs`, `qu/Pages/LichPage.razor`, `qu/Components/LichNho.razor`, `qa/Services/LopHocService.cs` | — | Đã làm |
| QL-FR-DD-01 | Điểm danh cả buổi (ghi / cập nhật theo buổi + học viên) và lưu nội dung đã dạy | QL-BR-02 | QL-UR-GV-02 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/DiemDanhService.cs` | QL-TC-DD-01 (đx) | Đã làm |
| QL-FR-DD-02 | Tự báo khi học sinh bị điểm danh vắng | QL-BR-02, QL-BR-09 | QL-UR-GV-02, QL-UR-PH-02 | `qa/Services/DiemDanhService.cs`, `qa/Services/ThongBaoService.cs`, `qa/Services/NhacTuDongService.cs` | QL-TC-DD-01 (đx) | Đã làm |
| QL-FR-DD-03 | Xem điểm danh của một buổi | QL-BR-02 | QL-UR-GV-02† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/DiemDanhService.cs` | QL-TC-DD-01 (đx) | Đã làm |
| QL-FR-DD-04 | Xem giờ vào lớp (online) của người dạy theo buổi | QL-BR-02° | — (không có UR) | `qa/Endpoints/LopHocEndpoints.cs` | — | Đã làm |
| QL-FR-DD-05 | Admin nhập tay / sửa / xoá giờ vào lớp của người dạy | QL-BR-02° | — (không có UR) | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/GvVaoLopService.cs` | — | Đã làm |
| QL-FR-DD-06 | Xem giờ vào lớp của mọi buổi trong một lớp | QL-BR-02° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/GvVaoLopService.cs` | — | Đã làm |
| QL-FR-DD-07 | Báo cáo giờ vào lớp theo khoảng thời gian (GET /api/v1/gv-vao-lop) | QL-BR-02° | — (không có UR) | `qa/Endpoints/TruLuongEndpoints.cs`, `qa/Services/GvVaoLopService.cs` | — | Đã làm |
| QL-FR-GD-01 | Ghi danh một học viên vào lớp | QL-BR-01° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/GhiDanhService.cs` | QL-TC-GD-01 | Đã làm |
| QL-FR-GD-02 | Ghi danh nhiều học viên một lần, báo kết quả từng em | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/GhiDanhService.cs`, `qs/Dtos/LopHocDtos.cs` | QL-TC-GD-01 | Đã làm |
| QL-FR-GD-03 | Chuyển học viên sang lớp khác | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/GhiDanhService.cs` | — | Đã làm |
| QL-FR-GD-04 | Đổi trạng thái ghi danh | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/GhiDanhService.cs` | — | Đã làm |
| QL-FR-GD-05 | Bỏ học viên khỏi lớp (ghi nhầm) | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/GhiDanhService.cs` | — | Đã làm |
| QL-FR-GD-06 | Bảo lưu ghi danh đang học: ghi số buổi đã học/còn lại, tiền còn dư được bảo lưu, … | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/BaoLuuTaiTucEndpoints.cs`, `qa/Services/BaoLuuTaiTucService.cs` | — | Đã làm |
| QL-FR-GD-07 | Học lại từ bảo lưu (lớp cũ hoặc lớp khác, chuyển tiền bảo lưu); huỷ, gia hạn, sửa bảo lưu | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/BaoLuuTaiTucEndpoints.cs`, `qa/Services/BaoLuuTaiTucService.cs` | — | Đã làm |
| QL-FR-GD-08 | Danh sách bảo lưu theo trạng thái; nhắc trong app khi sắp hết hạn / hết hạn | QL-BR-01° | QL-UR-QL-01† | `qa/Services/BaoLuuTaiTucService.cs`, `qa/Services/BaoLuuNen.cs` | — | Đã làm |
| QL-FR-GD-09 | Danh sách cần tái tục (lớp sắp xong / vừa xong, chưa có lớp tiếp); ghi chăm sóc | QL-BR-01° | QL-UR-QL-01† | `qa/Endpoints/BaoLuuTaiTucEndpoints.cs`, `qa/Services/BaoLuuTaiTucService.cs` | — | Đã làm |
| QL-FR-GD-10 | Tái tục: gợi ý khoá tiếp theo và lớp còn chỗ, tạo ghi danh mới | QL-BR-01° | QL-UR-QL-01† | `qa/Services/BaoLuuTaiTucService.cs` | — | Đã làm |
| QL-FR-GD-11 | Số liệu bảo lưu & tái tục trên trang riêng và thẻ Tổng quan; cấu hình ngưỡng | QL-BR-01° | QL-UR-QL-01† | `qa/Services/BaoLuuTaiTucService.cs`, `qa/Endpoints/BaoCaoEndpoints.cs`, `qu/Pages/BaoLuuTaiTucPage.razor` | — | Đã làm |
| QL-FR-DG-01 | Đánh giá sau buổi học: mỗi học viên 6 mục, GV điền cả lớp một lần; xem / lưu | QL-BR-03° | QL-UR-GV-03 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/DanhGiaBuoiService.cs` | — | Đã làm |
| QL-FR-DG-02 | Hạn gửi đánh giá buổi = giờ bắt đầu + thời lượng (mặc định 90 phút) + 12 giờ; hạn được … | QL-BR-03° | QL-UR-GV-03 | `qa/Services/DanhGiaBuoiService.cs`, `qa/Services/NhacTuDongService.cs` | — | Đã làm |
| QL-FR-DG-03 | Tự lưu ảnh đánh giá (PNG) vào thư mục "Đánh giá cuối giờ" của lớp | QL-BR-03° | QL-UR-GV-03† | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/DanhGiaBuoiService.cs` | QL-TC-LT-02 | Đã làm |
| QL-FR-DG-04 | Chọn bài tập về nhà từ danh sách bài web học code | TH-BR-04 | QL-UR-GV-03 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/HocCodeClient.cs` | TH-TC-BTVN-03 | Đã làm |
| QL-FR-DG-05 | Đánh giá cuối khoá của lớp (kết quả, điểm, nhận xét) | QL-BR-03 | QL-UR-QL-01, QL-UR-GV-04 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/CuoiKhoaService.cs` | — | Đã làm |
| QL-FR-DG-06 | Phiếu đánh giá chi tiết từng học viên (loai = cuoi_khoa / hoc_thu): xem, lưu, tự lưu … | QL-BR-03 | QL-UR-QL-01, QL-UR-GV-04 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/CuoiKhoaService.cs` | QL-TC-LT-02 | Đã làm |
| QL-FR-DG-07 | Đánh giá / lộ trình (bảng bai_tap_danh_gia): danh sách, thêm, sửa, xoá | QL-BR-03 | — (không có UR) | `qa/Endpoints/DanhGiaEndpoints.cs` | — | Đã làm |
| QL-FR-DG-08 | Gửi báo cáo tiến độ cho phụ huynh của một học viên | QL-BR-03° | QL-UR-GV-05, QL-UR-PH-02 | `qa/Endpoints/DanhGiaEndpoints.cs`, `qa/Services/DanhGiaService.cs` | — | Đã làm |
| QL-FR-TC-01 | Ghi nhận thu học phí cho một ghi danh (ghi người thu) | QL-BR-04 | QL-UR-NV-03 | `qa/Endpoints/TaiChinhEndpoints.cs`, `qa/Services/TaiChinhService.cs` | QL-TC-TC-01 (đx) | Đã làm |
| QL-FR-TC-02 | Ghi nhận hoàn học phí | QL-BR-04 | QL-UR-NV-03 | `qa/Endpoints/TaiChinhEndpoints.cs`, `qa/Services/TaiChinhService.cs` | QL-TC-TC-01 (đx) | Đã làm |
| QL-FR-TC-03 | Công nợ: danh sách (lọc ?chi_con_no=true), lịch sử thanh toán và công nợ của từng ghi danh | QL-BR-04 | QL-UR-NV-03 | `qa/Endpoints/TaiChinhEndpoints.cs`, `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/TaiChinhService.cs` | QL-TC-TC-01 (đx) | Đã làm |
| QL-FR-TC-04 | Nhắc học phí cho mọi ghi danh còn nợ (chạy khi người dùng bấm) | QL-BR-04 | QL-UR-NV-03, QL-UR-PH-02 | `qa/Endpoints/TaiChinhEndpoints.cs`, `qa/Services/TaiChinhService.cs`, `qa/Services/ThongBaoService.cs`, `qa/Services/NhacTuDongService.cs` (+1) | — | Đã làm |
| QL-FR-TC-05 | Báo cáo doanh thu theo khoảng ?tu=&den= | QL-BR-04° | — (không có UR) | `qa/Endpoints/BaoCaoEndpoints.cs` | — | Đã làm |
| QL-FR-TC-06 | Tổng quan tài chính (Chi & Thu) và danh sách giao dịch thu trong tháng | QL-BR-04° | QL-UR-QT-02 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/TaiChinhService.cs` | QL-TC-LUONG-01 | Đã làm |
| QL-FR-LUONG-01 | Bảng lương giáo viên theo tháng | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/LuongService.cs` | QL-TC-LUONG-01 | Đã làm |
| QL-FR-LUONG-02 | Bảng lương nhân viên kèm trạng thái đã trả | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/BaoCaoEndpoints.cs` | QL-TC-LUONG-01 | Đã làm |
| QL-FR-LUONG-03 | Đặt đơn giá lương cho một nhân viên | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/LuongService.cs` | — | Đã làm |
| QL-FR-LUONG-04 | Trả lương: dựng mã VietQR tới tài khoản người nhận (số tiền = thực nhận, nội dung "Thanh … | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/TraLuongService.cs` | QL-TC-LUONG-02, QL-TC-LUONG-03 | Đã làm |
| QL-FR-LUONG-05 | Khoản cộng lương: danh sách, thêm, sửa, xoá | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/CongLuongService.cs` | QL-TC-LUONG-01 | Đã làm |
| QL-FR-LUONG-06 | Giáo viên xem lương của tôi theo tháng, xác nhận đúng, hoặc phản hồi sai | QL-BR-05 | QL-UR-GV-07 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/PhanHoiLuongService.cs` | — | Đã làm |
| QL-FR-LUONG-07 | Hộp thư phản hồi lương: xem, đánh dấu đã xem, báo đã sửa (chờ GV kiểm), đóng | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/PhanHoiLuongService.cs` | — | Đã làm |
| QL-FR-TL-01 | Cấu hình lỗi trừ lương theo mức phút muộn | QL-BR-05 | QL-UR-QT-02 | `qa/Endpoints/TruLuongEndpoints.cs`, `qa/Services/LuatTruLuong.cs`, `qa/Services/TruLuongService.cs` | — | Đã làm |
| QL-FR-TL-02 | Tự sinh khoản trừ khi giáo viên vào lớp muộn | QL-BR-05° | QL-UR-QT-02†, HO-UR-GV-11† | `qa/Services/LuatTruLuong.cs` | TH-TC-DD-01 (đx) | Đã làm |
| QL-FR-TL-03 | Tính lại khoản trừ theo cấu hình hiện tại cho một khoảng ngày | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/TruLuongEndpoints.cs`, `qa/Services/GvVaoLopService.cs` | — | Đã làm |
| QL-FR-TL-04 | Danh sách khoản trừ | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/TruLuongEndpoints.cs`, `qa/Services/TruLuongService.cs` | QL-TC-LUONG-01 | Đã làm |
| QL-FR-TL-05 | Thêm khoản trừ thủ công | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/TruLuongEndpoints.cs`, `qa/Services/TruLuongService.cs` | — | Đã làm |
| QL-FR-TL-06 | Miễn / bỏ miễn / xoá khoản trừ | QL-BR-05° | QL-UR-QT-02 | `qa/Endpoints/TruLuongEndpoints.cs`, `qa/Services/TruLuongService.cs` | — | Đã làm |
| QL-FR-GS-01 | Ghi, xem, sửa, xoá lỗi giám sát của giáo viên / trợ giảng | QL-BR-11° | QL-UR-QL-04 | `qa/Endpoints/CoSoGiamSatEndpoints.cs`, `qa/Services/GiamSatService.cs` | — | Đã làm |
| QL-FR-CS-01 | Danh sách cơ sở | QL-BR-11° | QL-UR-QT-08 | `qa/Endpoints/CoSoGiamSatEndpoints.cs` | — | Đã làm |
| QL-FR-CS-02 | Thêm, sửa, xoá cơ sở | QL-BR-11° | QL-UR-QT-08 | `qa/Endpoints/CoSoGiamSatEndpoints.cs`, `qa/Services/CoSoService.cs` | — | Đã làm |
| QL-FR-PB-01 | Xem phân bổ lớp theo quản lý (lớp của quản lý đã nghỉ coi như chưa gán) | QL-BR-11° | QL-UR-QL-04 | `qa/Endpoints/PhanBoQuanLyEndpoints.cs`, `qa/Services/PhanBoQuanLyService.cs` | — | Đã làm |
| QL-FR-PB-02 | Đặt số lớp tối đa mỗi quản lý | QL-BR-11° | QL-UR-QL-04 | `qa/Endpoints/PhanBoQuanLyEndpoints.cs`, `qa/Services/PhanBoQuanLyService.cs`, `qs/Models/Operations.cs` | — | Đã làm |
| QL-FR-PB-03 | Gợi ý chia đều lớp cho các quản lý (chênh tối đa 1 lớp, ít lần chuyển nhất) và áp dụng | QL-BR-11° | QL-UR-QL-04 | `qa/Endpoints/PhanBoQuanLyEndpoints.cs`, `qa/Services/PhanBoQuanLyService.cs` | — | Đã làm |
| QL-FR-PB-04 | Đổi quản lý của một lớp | QL-BR-11° | QL-UR-QL-04 | `qa/Endpoints/PhanBoQuanLyEndpoints.cs` | — | Đã làm |
| QL-FR-DON-01 | Giáo viên / trợ giảng gửi đơn xin nghỉ dạy (một buổi, nhiều buổi, nghỉ hẳn lớp) | QL-BR-11° | QL-UR-GV-06 | `qa/Endpoints/DonNghiGvEndpoints.cs`, `qa/Services/DonNghiGvService.cs` | — | Đã làm |
| QL-FR-DON-02 | Xem danh sách đơn xin nghỉ GV | QL-BR-11° | QL-UR-QL-03† | `qa/Endpoints/DonNghiGvEndpoints.cs`, `qa/Services/DonNghiGvService.cs` | — | Đã làm |
| QL-FR-DON-03 | Huỷ đơn xin nghỉ GV | QL-BR-11° | QL-UR-GV-06 | `qa/Endpoints/DonNghiGvEndpoints.cs`, `qa/Services/DonNghiGvService.cs` | — | Đã làm |
| QL-FR-DON-04 | Duyệt đơn xin nghỉ GV, tra giáo viên rảnh, chọn người dạy thay / người phụ trách thay | QL-BR-11° | QL-UR-QL-03, QL-UR-GV-06 | `qa/Endpoints/DonNghiGvEndpoints.cs`, `qa/Services/DonNghiGvService.cs` | — | Đã làm |
| QL-FR-DON-05 | Nhân sự gửi đơn từ: xin nghỉ nhân sự, đi muộn / về sớm, tạm ứng lương, đề xuất mua sắm / … | QL-BR-11° | QL-UR-NV-04 | `qa/Endpoints/DonTuEndpoints.cs`, `qs/Models/HanhChinh.cs`, `qa/Services/DonTuService.cs` | QL-TC-DON-01 | Đã làm |
| QL-FR-DON-06 | Xem đơn từ, xem danh sách nhân sự đang hoạt động (chọn người bàn giao) | QL-BR-11° | QL-UR-NV-04 | `qa/Endpoints/DonTuEndpoints.cs`, `qa/Services/DonTuService.cs` | QL-TC-DON-01 | Đã làm |
| QL-FR-DON-07 | Huỷ đơn từ | QL-BR-11° | QL-UR-NV-04 | `qa/Endpoints/DonTuEndpoints.cs`, `qa/Services/DonTuService.cs` | QL-TC-DON-01 | Đã làm |
| QL-FR-DON-08 | Duyệt / từ chối đơn từ | QL-BR-11° | QL-UR-QL-03 | `qa/Endpoints/DonTuEndpoints.cs`, `qs/Models/HanhChinh.cs`, `qa/Services/DonTuService.cs` | QL-TC-DON-01 | Đã làm |
| QL-FR-CV-01 | Xem bảng công việc (cột, thẻ) | QL-BR-11° | QL-UR-QL-05 | `qa/Endpoints/CongViecEndpoints.cs`, `qa/Services/CongViecService.cs` | QL-TC-CV-01 | Đã làm |
| QL-FR-CV-02 | Quản lý cột: thêm, sửa, xoá, sắp xếp | QL-BR-11° | QL-UR-QL-05 | `qa/Endpoints/CongViecEndpoints.cs`, `qa/Services/CongViecService.cs` | QL-TC-CV-01 | Đã làm |
| QL-FR-CV-03 | Quản lý thẻ công việc: thêm, sửa, xoá, giao người | QL-BR-11° | QL-UR-QL-05 | `qa/Endpoints/CongViecEndpoints.cs`, `qa/Services/CongViecService.cs` | QL-TC-CV-01 | Đã làm |
| QL-FR-CV-04 | Kéo thẻ sang cột khác | QL-BR-11° | QL-UR-QL-05 | `qa/Endpoints/CongViecEndpoints.cs`, `qa/Services/CongViecService.cs` | QL-TC-CV-01 | Đã làm |
| QL-FR-GY-01 | Nhân sự gửi góp ý / đề xuất và xem góp ý của mình | QL-BR-11° | QL-UR-NV-04 | `qa/Endpoints/GopYEndpoints.cs`, `qa/Services/GopYService.cs` | — | Đã làm |
| QL-FR-GY-02 | Admin xem mọi góp ý (lọc trạng thái), đếm góp ý mới, cập nhật trạng thái | QL-BR-11° | QL-UR-QT-08 | `qa/Endpoints/GopYEndpoints.cs`, `qa/Services/GopYService.cs` | — | Đã làm |
| QL-FR-TB-01 | Xem thông báo của mình (phân trang), đếm chưa đọc, đánh dấu đã đọc một / tất cả | QL-BR-09° | QL-UR-KH-03 | `qa/Endpoints/ThongBaoEndpoints.cs` | — | Đã làm |
| QL-FR-TB-02 | Đăng ký thiết bị nhận push (fcm_token, nen_tang) | QL-BR-09° | QL-UR-KH-03 | `qa/Endpoints/ThongBaoEndpoints.cs`, `qa/Services/ThongBaoService.cs` | — | Đã làm (stub) |
| QL-FR-TB-03 | Gửi thông báo trong app về một học viên (vắng, nhắc phí, tiến độ) cho phụ huynh có tài … | QL-BR-09 | QL-UR-PH-02†, QL-UR-GV-05† | `qa/Services/ThongBaoService.cs`, `qa/Services/NhacTuDongService.cs` | — | Đã làm |
| QL-FR-CPH-01 | Phụ huynh / học sinh xem danh sách con (hoặc chính mình) | QL-BR-08 | QL-UR-PH-01, QL-UR-HS-01 | `qa/Endpoints/CongPhEndpoints.cs`, `qa/Services/CongPhService.cs` | QL-TC-CPH-01 (đx) | Đã làm |
| QL-FR-CPH-02 | Xem lịch học, điểm danh, tiến độ, học phí của một con | QL-BR-08 | QL-UR-PH-01 | `qa/Endpoints/CongPhEndpoints.cs`, `qa/Services/CongPhService.cs` | QL-TC-CPH-01 (đx) | Đã làm |
| QL-FR-CPH-03 | Tab "Tiến độ" của một con có biểu đồ làm bài trên web học code các tuần gần đây | QL-BR-08, TH-BR-04 | QL-UR-PH-01† | `qa/Endpoints/CongPhEndpoints.cs`, `qa/Services/CongPhService.cs`, `qa/Services/HocCodeTuanService.cs`, `qu/Pages/CongPhPage.razor` | — | Đã làm |
| QL-FR-BC-01 | Tổng quan (dashboard) | — | QL-UR-QL-04† | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/DashboardService.cs` | — | Đã làm |
| QL-FR-BC-02 | Báo cáo vận hành theo tháng: tổng buổi, buổi huỷ, nghỉ lễ, nghỉ 1 buổi, lớp kết thúc, … | — | QL-UR-QL-04 | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/VanHanhService.cs`, `qs/Dtos/VanHanhDtos.cs` | — | Đã làm |
| QL-FR-BC-03 | Tra giáo viên trống để xếp lớp theo thứ, giờ, từ ngày, số tuần | — | QL-UR-QL-04 | `qa/Endpoints/TienIchEndpoints.cs`, `qa/Services/LichTrongService.cs` | — | Đã làm |
| QL-FR-NK-01 | Tự ghi nhật ký mọi thay đổi dữ liệu qua EF khi có người đăng nhập hoặc nguồn tích hợp: … | QL-BR-07 | QL-UR-QT-04† | `qa/Data/NhatKy.cs` | QL-TC-NK-01 (đx) | Đã làm |
| QL-FR-NK-02 | Che giá trị bí mật trong nhật ký | QL-BR-07° | QL-UR-QT-04† | `qa/Data/NhatKy.cs` | QL-TC-NK-01 (đx) | Đã làm |
| QL-FR-NK-03 | Admin tra nhật ký theo người, bảng, hành động, đối tượng, khoảng ngày, từ khoá | QL-BR-07 | QL-UR-QT-04 | `qa/Endpoints/TienIchEndpoints.cs` | QL-TC-NK-01 (đx) | Đã làm |
| QL-FR-LT-01 | Nhân sự xem kho lưu trữ, thư mục, tải xuống file | QL-BR-10° | QL-UR-QT-05, QL-UR-TG-01 | `qa/Endpoints/LuuTruEndpoints.cs`, `qa/Services/LuuFileLopService.cs` | — | Đã làm |
| QL-FR-LT-02 | Xin mã tải xuống tạm rồi tải không cần đăng nhập (GET /api/v1/luu-tru/tai/{ma}) | QL-BR-10° | QL-UR-QT-05 | `qa/Endpoints/LuuTruEndpoints.cs` | QL-TC-LT-03 (đx) | Đã làm |
| QL-FR-LT-03 | Admin quản lý kho: tạo thư mục, tải lên, đổi tên, chuyển, xoá vào thùng rác, khôi phục, … | QL-BR-10° | QL-UR-QT-05 | `qa/Endpoints/LuuTruEndpoints.cs`, `qa/Services/LuuTruService.cs`, `qa/Data/AppDb.cs` | — | Đã làm |
| QL-FR-LT-04 | Thư mục lưu trữ của lớp ("Lớp học / &lt;lớp&gt;" + thư mục con), tạo nếu chưa có | QL-BR-10° | QL-UR-QL-01, QL-UR-GV-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Infrastructure/PhamVi.cs` | QL-TC-LT-02 | Đã làm |
| QL-FR-LT-05 | Tải file vào thư mục lớp | QL-BR-10° | QL-UR-QL-01 | `qa/Endpoints/LopHocEndpoints.cs`, `qa/Infrastructure/PhamVi.cs`, `qa/Services/LuuFileLopService.cs` | QL-TC-LT-02 | Đã làm |
| QL-FR-LT-06 | Admin cấu hình chế độ lưu (máy chủ / Google Drive / cả hai) và khoá tài khoản dịch vụ … | QL-BR-10 | QL-UR-QT-05 | `qa/Endpoints/LuuTruEndpoints.cs`, `qa/Services/DriveLuuTruService.cs` | QL-TC-LT-01 | Đã làm |
| QL-FR-LT-07 | Hàng đợi gửi Google Drive chạy nền; admin xem, gửi lại, lưu về máy chủ, xoá việc | QL-BR-10° | QL-UR-QT-05 | `qa/Endpoints/LuuTruEndpoints.cs`, `qa/Services/HangDoiDriveNen.cs`, `qa/Services/DriveLuuTruService.cs` | QL-TC-LT-01 | Đã làm |
| QL-FR-NHAP-01 | Nhập học viên, giáo viên, nhân sự công ty, lớp học từ file (POST /api/v1/nhap/{loai}) | QL-BR-01° | QL-UR-QT-07 | `qa/Endpoints/NhapEndpoints.cs`, `qa/Services/NhapDuLieuService.cs` | — | Đã làm |
| QL-FR-ZALO-01 | Admin cấu hình Zalo OA (App ID / Secret), kết nối OAuth, ngắt kết nối, xoá cấu hình, xem … | QL-BR-09° | QL-UR-QT-03 | `qa/Endpoints/TienIchEndpoints.cs`, `qa/Services/ZaloService.cs` | — | Đã làm |
| QL-FR-ZALO-02 | Liên kết Zalo cho phụ huynh, học sinh, giáo viên bằng mã một lần nhắn vào OA; xem / gỡ … | QL-BR-09° | QL-UR-QT-03 | `qa/Endpoints/TienIchEndpoints.cs`, `qa/Services/ZaloService.cs` | — | Đã làm |
| QL-FR-ZALO-03 | Nhận sự kiện từ OA qua webhook | QL-BR-09° | QL-UR-QT-03† | `qa/Endpoints/TienIchEndpoints.cs`, `qa/Services/ZaloService.cs` | — | Đã làm |
| QL-FR-ZALO-04 | Gửi tin thử, xem lịch sử tin đã gửi | QL-BR-09° | QL-UR-QT-03 | `qa/Endpoints/TienIchEndpoints.cs` | — | Đã làm |
| QL-FR-ZALO-05 | Nhắc tự động 6 hành động: nhắc lịch học, nhắc BTVN, báo vắng, báo tiến độ (phụ huynh / … | QL-BR-09 | QL-UR-QT-03 | `qa/Endpoints/TienIchEndpoints.cs`, `qs/Dtos/NhacTuDongDtos.cs`, `qa/Services/LuatNhac.cs`, `qa/Services/NhacTuDongNen.cs` | — | Đã làm |
| QL-FR-ZALO-06 | Tin "Báo cáo tiến độ / nhận xét" kèm câu tiến độ học code theo tuần; biến mẫu {tien_do_tuan} | QL-BR-09, TH-BR-04 | QL-UR-PH-02† | `qa/Services/NhacTuDongService.cs`, `qa/Services/HocCodeTuanService.cs`, `qs/Dtos/NhacTuDongDtos.cs` | — | Đã làm |
| QL-FR-CRM-01 | Quản lý lead: danh sách (phân trang), thêm, xem, sửa, xoá | QL-BR-12° | QL-UR-NV-05 | `qa/Endpoints/CrmEndpoints.cs` | QL-TC-CRM-01 (đx) | Đã làm — đang tắt |
| QL-FR-CRM-02 | Chốt lead thành hồ sơ học viên (một transaction) | QL-BR-12° | QL-UR-NV-05 | `qa/Endpoints/CrmEndpoints.cs`, `qa/Services/CrmService.cs` | QL-TC-CRM-01 (đx) | Đã làm — đang tắt |
| QL-FR-CRM-03 | Thống kê phễu chuyển đổi | QL-BR-12° | QL-UR-NV-05 | `qa/Endpoints/CrmEndpoints.cs`, `qa/Services/CrmService.cs` | — | Đã làm — đang tắt |
| QL-FR-CRM-04 | Báo cáo tuyển sinh theo nguồn | QL-BR-12° | QL-UR-NV-05† | `qa/Endpoints/BaoCaoEndpoints.cs`, `qa/Services/DashboardService.cs` | — | Đã làm — đang tắt |
| QL-FR-CRM-05 | Lương sale = số lead chốt trong tháng × hoa hồng / lead | QL-BR-05 | QL-UR-NV-05† | `qa/Services/LuongService.cs`, `qa/Endpoints/BaoCaoEndpoints.cs` | — | Đã làm — đang tắt |
| QL-FR-WEB-01 | Web Blazor WebAssembly dùng chung bộ trang với app di động (cả hai nhúng … | — | — (không có UR) | `qldt/src/CodeDream.Web/App.razor`, `qldt/src/CodeDream.Web/Program.cs`, `qldt/src/CodeDream.Web/wwwroot/index.html`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json` (+1) | — | Đã làm |
| QL-FR-WEB-02 | Lưu token đăng nhập ở trình duyệt; đăng xuất chỉ xoá token phía client (không gọi API) | — | — (không có UR) | `qu/Services/ApiClient.cs`, `qu/Services/AuthState.cs` | — | Đã làm |
| QL-FR-WEB-03 | Trang chính sau đăng nhập theo quyền: chỉ PH/HS → /cong-ph; bao_cao:view → /dashboard; … | QL-BR-08 | QL-UR-HS-01†, QL-UR-PH-01† | `qu/Services/AuthState.cs` | QL-TC-WEB-01 (đx) | Đã làm |
| QL-FR-WEB-04 | Menu trái lọc theo vai trò / quyền; người chỉ là PH/HS chỉ thấy "Con của tôi" và "Nội quy" | QL-BR-08 | QL-UR-HS-01 | `qu/Layout/AppLayout.razor` | QL-TC-PQ-01 (đx), QL-TC-WEB-01 (đx) | Đã làm |
| QL-FR-WEB-05 | Khối "Đăng nhập nhanh (test)" trên trang đăng nhập với tài khoản / mật khẩu ghi cứng (nút … | — | — (không có UR) | `qu/Pages/Login.razor` | QL-TC-WEB-01 (đx) | Đã làm |
| QL-FR-APP-01 | App .NET MAUI Blazor Hybrid cho Android và iOS, nhúng cùng AppRouter của web (cùng trang, … | DC-BR-01, DC-BR-04 | QL-UR-PH-04† | `qm/CodeDream.Mobile.csproj`, `qm/MainPage.xaml` | QL-TC-APP-01 (đx) | Đã làm |
| QL-FR-APP-02 | Lưu token trong kho bảo mật của thiết bị (Keychain / Keystore) | DC-BR-01, DC-BR-04 | QL-UR-PH-04† | `qm/MauiProgram.cs` | QL-TC-APP-01 (đx) | Đã làm |
| QL-FR-APP-03 | Địa chỉ API ghi cứng trong mã: Android máy ảo http://10.0.2.2:8080/api/v1, iOS … | DC-BR-01, DC-BR-04 | DC-UR-PH-01, QL-UR-PH-04 | `qm/MauiProgram.cs`, `qu/Services/AuthState.cs`, `qm/Platforms/Android/AndroidManifest.xml` | — | Đã làm |
| QL-FR-DX-01 | Push thông báo thật qua Firebase Cloud Messaging tới app (thay stub ghi log) và app gọi … | — | — (không có UR) | `qldt/README.md` | — | Đề xuất |
| QL-FR-DX-02 | Thanh toán học phí online | — | — (không có UR) | `qldt/README.md` | — | Đề xuất |
| QL-FR-DX-03 | Kết nối phần mềm kế toán Misa | — | — (không có UR) | `qldt/README.md` | — | Đề xuất |
| QL-FR-DX-04 | App riêng cho học sinh | — | — (không có UR) | `qldt/README.md` | — | Đề xuất |

### 3.4 Lớp học online (HO)

Định nghĩa: [03.3-SRS-hoc-online.md](03.3-SRS-hoc-online.md).

| FR | Tóm tắt | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| HO-FR-DN-01 | Hệ thống phải xác thực bằng tài khoản QLĐT qua POST /api/dang-nhap, chỉ chuyển tiếp mật … | TH-BR-01 | HO-UR-HS-01 | `ho/DangNhap/DangNhapEndpoints.cs`, `ho/Qldt/QldtClient.cs` | HO-TC-DN-03, HO-TC-E2E-01 | Đã làm |
| HO-FR-DN-02 | Hệ thống phải chặn dò mật khẩu ở bước đăng nhập. | TH-BR-01° | HO-UR-HS-01 | `ho/DangNhap/GioiHan.cs`, `ho/DangNhap/DangNhapEndpoints.cs` | HO-TC-DN-01 | Đã làm |
| HO-FR-DN-03 | Hệ thống phải quy đổi vai trò QLĐT theo mục 2.1 và từ chối tài khoản không dùng được. | HO-BR-01 | HO-UR-HS-01 | `ho/DangNhap/DangNhapEndpoints.cs`, `ho/DangNhap/NguoiDung.cs` | HO-TC-DN-02, HO-TC-E2E-01 | Đã làm |
| HO-FR-DN-04 | Hệ thống phải giữ phiên trong cookie theo lựa chọn "Ghi nhớ". | TH-BR-01° | HO-UR-HS-01 | `ho/DangNhap/DangNhapEndpoints.cs`, `ho/Program.cs`, `ho/DangNhap/NguoiDung.cs` | HO-TC-E2E-01 | Đã làm |
| HO-FR-DN-05 | Hệ thống phải cho đăng xuất (POST /api/dang-xuat) và cho trang hỏi người đang đăng nhập … | TH-BR-01° | — (không có UR) | `ho/DangNhap/DangNhapEndpoints.cs` | — | Đã làm |
| HO-FR-LOP-01 | Hệ thống phải liệt kê lớp online của người đang đăng nhập (GET /api/lop). | HO-BR-01, QL-BR-01 | HO-UR-HS-02 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/DieuPhoiLop.cs` | — | Đã làm |
| HO-FR-LOP-02 | Hệ thống phải cung cấp link cố định GET /lop/{id} và chuyển người dùng sang trang theo … | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-01 | Đã làm |
| HO-FR-LOP-03 | Hệ thống phải lấy quyền thuộc lớp từ QLĐT, không tự quyết. | HO-BR-01, QL-BR-01 | HO-UR-HS-02 | `ho/Lop/DieuPhoiLop.cs`, `ho/Qldt/QldtClient.cs` | HO-TC-DN-02 | Đã làm |
| HO-FR-LOP-04 | Hệ thống phải giới hạn người dạy thay chỉ điều khiển lớp trong buổi mình dạy thay. | HO-BR-01° | HO-UR-HS-02, HO-UR-GV-01, HO-UR-GV-07 | `ho/Lop/DieuPhoiLop.cs`, `ho/Lop/LopEndpoints.cs`, `ho/Lop/LopEndpointsV3.cs` | HO-TC-E2E-15, HO-TC-LICH-03 | Đã làm |
| HO-FR-VAO-01 | Hệ thống phải cấp mã vào phòng LiveKit qua POST /api/lop/{id}/vao. | HO-BR-01° | HO-UR-HS-02, HO-UR-GV-01 | `ho/Lop/LopEndpoints.cs`, `ho/LiveKit/MaTruyCap.cs` | HO-TC-E2E-02, HO-TC-VAO-01 | Đã làm |
| HO-FR-VAO-02 | Hệ thống phải khoá vào lớp ngoài giờ học theo lịch QLĐT. | HO-BR-01 | HO-UR-HS-02, HO-UR-QT-01 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/CheDoThu.cs`, `ho/Lop/LichHoc.cs` | HO-TC-E2E-10 | Đã làm |
| HO-FR-VAO-03 | Hệ thống phải chặn học sinh vào lại lớp đã kết thúc hoặc khi đang bị mời ra. | HO-BR-01° | HO-UR-HS-02 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/CheDoThu.cs` | — | Đã làm |
| HO-FR-VAO-04 | Hệ thống phải xếp học sinh vào đúng phòng theo nhóm đang chia; người dạy được chọn phòng. | HO-BR-01° | HO-UR-HS-02, HO-UR-GV-01 | `ho/Lop/LopEndpoints.cs` | HO-TC-LOP-01 | Đã làm |
| HO-FR-VAO-05 | Hệ thống phải tự tạo phòng LiveKit cho lớp (trình duyệt không tạo được). | HO-BR-01° | HO-UR-GV-01† | `ho/Lop/TrangThaiLop.cs`, `ho/LiveKit/QuanTriPhong.cs`, `ho/Lop/DieuPhoiLop.cs`, `hoc-online/livekit/livekit.yaml` | — | Đã làm |
| HO-FR-VAO-06 | Trình duyệt học sinh phải giới hạn ai xem được track của em. | HO-BR-01° | — (không có UR) | `ho/wwwroot/hoc-vien.js` | HO-TC-E2E-06, HO-TC-VAO-01 | Đã làm |
| HO-FR-VAO-07 | Hệ thống phải cho người dạy vào lớp khi máy không có hoặc chưa cho quyền camera / micro. | HO-BR-01° | HO-UR-HS-02, HO-UR-GV-01 | `ho/Lop/LopEndpoints.cs`, `ho/LiveKit/MaTruyCap.cs`, `ho/wwwroot/thiet-bi.js` | HO-TC-TB-02 | Đã làm |
| HO-FR-VAO-08 | Máy chủ phải đẩy lệnh và thông báo xuống trình duyệt qua kênh dữ liệu LiveKit, lọc theo … | HO-BR-01° | HO-UR-HS-09, HO-UR-GV-01, HO-UR-GV-06 | `ho/Lop/DieuPhoiLop.cs`, `ho/Lop/LopEndpoints.cs`, `ho/Lop/GiamSatThietBi.cs`, `ho/wwwroot/hoc-vien.js` | — | Đã làm |
| HO-FR-LICH-01 | Hệ thống phải tính các mốc giờ của mỗi buổi QLĐT theo giờ Việt Nam cố định +07:00. | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/LichHoc.cs`, `ho/Qldt/QldtClient.cs` | HO-TC-LICH-01 | Đã làm |
| HO-FR-LICH-02 | Hệ thống phải xác định buổi hiện tại và trạng thái mở cửa của lớp. | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/LichHoc.cs` | HO-TC-E2E-10, HO-TC-LICH-01 | Đã làm |
| HO-FR-LICH-03 | Hệ thống phải cho mọi người trong lớp xem lịch của lớp (GET /api/lop/{id}/lich), kể cả … | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/LopEndpoints.cs`, `ho/Lop/LichHoc.cs` | HO-TC-LICH-01 | Đã làm |
| HO-FR-LICH-04 | Hệ thống phải lấy lịch từ QLĐT (A1) có bộ đệm và chịu được QLĐT lỗi. | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/LichHoc.cs`, `ho/Qldt/QldtClient.cs` | HO-TC-LICH-01 | Đã làm |
| HO-FR-LICH-05 | Hệ thống phải chạy đồng hồ lớp nền theo chu kỳ. | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/DongHoLop.cs` | HO-TC-LICH-03 | Đã làm |
| HO-FR-LICH-06 | Hệ thống phải báo "lớp sắp tự kết thúc" một lần mỗi buổi. | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/DongHoLop.cs` | HO-TC-E2E-11, HO-TC-LICH-03 | Đã làm |
| HO-FR-LICH-07 | Hệ thống phải tự kết thúc lớp khi hết giờ (t ≥ D) và chốt điểm danh. | HO-BR-01° | HO-UR-HS-02†, HO-UR-GV-08† | `ho/Lop/DongHoLop.cs` | HO-TC-E2E-11, HO-TC-LICH-02, HO-TC-LICH-03 | Đã làm |
| HO-FR-LICH-08 | Hệ thống phải cho người dạy kết thúc lớp (POST /api/lop/{id}/ket-thuc) và dọn lớp theo … | HO-BR-07 | HO-UR-HS-03, HO-UR-GV-01, HO-UR-GV-08 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/DongHoLop.cs`, `ho/Lop/DieuPhoiLop.cs` | HO-TC-E2E-11, HO-TC-LICH-03 | Đã làm |
| HO-FR-LICH-09 | Hệ thống phải giữ dấu "đã kết thúc" để học sinh không dựng lại lớp. | HO-BR-01° | HO-UR-GV-01† | `ho/Lop/DongHoLop.cs`, `ho/Lop/TrangThaiLop.cs` | HO-TC-LOP-01 | Đã làm |
| HO-FR-LICH-10 | Hệ thống phải khôi phục lớp đang học sau khi máy chủ khởi động lại. | HO-BR-01° | — (không có UR) | `ho/Lop/DongHoLop.cs` | HO-TC-LICH-03 | Đã làm |
| HO-FR-LICH-11 | Hệ thống phải có chế độ thử (bỏ qua giờ học) do quản trị bật / tắt. | HO-BR-01° | HO-UR-QT-01 | `ho/Lop/CheDoThu.cs`, `ho/Program.cs` | HO-TC-E2E-10, HO-TC-LICH-02 | Đã làm |
| HO-FR-TB-01 | Hệ thống phải lưu cài đặt thiết bị bắt buộc theo từng lớp. | HO-BR-06 | HO-UR-HS-06 | `ho/Lop/GiamSatThietBi.cs`, `ho/Program.cs` | HO-TC-TB-01 | Đã làm |
| HO-FR-TB-02 | Hệ thống phải cho người dạy đổi cài đặt thiết bị (PUT /api/lop/{id}/thiet-bi) và cho mọi … | HO-BR-06° | HO-UR-HS-06, HO-UR-GV-09 | `ho/Lop/LopEndpointsThietBi.cs`, `ho/Lop/GiamSatThietBi.cs` | HO-TC-TB-01 | Đã làm |
| HO-FR-TB-03 | Trang học sinh phải bắt bật đủ thiết bị bắt buộc ở phòng chờ mới cho bấm "Vào lớp". | HO-BR-06° | HO-UR-HS-02, HO-UR-GV-01 | `ho/wwwroot/hoc-vien.js`, `ho/wwwroot/bat-buoc-thiet-bi.js`, `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-03, HO-TC-TB-01 | Đã làm |
| HO-FR-TB-04 | Trang học sinh phải bắt chia sẻ toàn màn hình, không nhận một cửa sổ hay một tab. | HO-BR-06° | HO-UR-HS-06† | `ho/wwwroot/hoc-vien.js` | HO-TC-E2E-03 | Đã làm |
| HO-FR-TB-05 | Trang học sinh phải kiểm thiết bị bắt buộc trong giờ và hiện khung chặn khi thiếu. | HO-BR-06° | HO-UR-HS-06† | `ho/wwwroot/hoc-vien.js`, `ho/wwwroot/bat-buoc-thiet-bi.js` | HO-TC-JS-01, HO-TC-TB-01 | Đã làm |
| HO-FR-TB-06 | Máy chủ phải tự kiểm thiết bị của học sinh qua danh sách track LiveKit, không tin trình … | HO-BR-06° | HO-UR-HS-06†, HO-UR-GV-09† | `ho/Lop/GiamSatThietBi.cs`, `ho/LiveKit/QuanTriPhong.cs`, `ho/Lop/DongHoLop.cs` | HO-TC-TB-01 | Đã làm |
| HO-FR-TB-07 | Hệ thống phải báo người dạy khi học sinh tắt / bật lại thiết bị bắt buộc. | HO-BR-06° | HO-UR-HS-06†, HO-UR-GV-09† | `ho/Lop/GiamSatThietBi.cs` | HO-TC-TB-01 | Đã làm |
| HO-FR-TB-08 | Hệ thống phải cho học sinh ra khỏi lớp khi tắt thiết bị bắt buộc quá hạn (khi hanhDong = … | HO-BR-06° | HO-UR-HS-06†, HO-UR-GV-09† | `ho/Lop/GiamSatThietBi.cs` | HO-TC-TB-01 | Đã làm |
| HO-FR-TB-09 | Hệ thống phải nhận học sinh tự báo thiết bị (POST /api/lop/{id}/thiet-bi/bao) mà không … | HO-BR-06° | HO-UR-HS-04 | `ho/Lop/GiamSatThietBi.cs`, `ho/Lop/TrangThaiLop.cs` | HO-TC-TB-01 | Đã làm |
| HO-FR-TB-10 | Hệ thống phải tính lại hạn cho học sinh đang tắt khi cài đặt mới là moi-ra và người dạy … | HO-BR-06° | HO-UR-HS-06†, HO-UR-GV-09† | `ho/Lop/GiamSatThietBi.cs`, `ho/wwwroot/hoc-vien.js` | HO-TC-TB-01 | Đã làm |
| HO-FR-TB-12 | Hệ thống phải cho người dạy nhận học sinh dùng điện thoại / máy tính bảng (trình duyệt … | HO-BR-06° | HO-UR-HS-06†, HO-UR-GV-09† | `ho/Lop/GiamSatThietBi.cs`, `ho/Lop/TrangThaiLop.cs`, `ho/wwwroot/bat-buoc-thiet-bi.js`, `ho/wwwroot/hoc-vien.js`, `ho/wwwroot/giao-vien.js` | HO-TC-JS-01, HO-TC-TB-01 | Đã làm |
| HO-FR-TB-13 | Hệ thống phải báo rõ và không cho học sinh dùng điện thoại / máy tính bảng vào lớp bắt … | HO-BR-06° | HO-UR-HS-06† | `ho/Lop/LopEndpoints.cs`, `ho/Lop/GiamSatThietBi.cs`, `ho/wwwroot/bat-buoc-thiet-bi.js`, `ho/wwwroot/hoc-vien.js`, `ho/wwwroot/hoc-vien.html` | HO-TC-JS-01, HO-TC-TB-01 | Đã làm |
| HO-FR-TB-14 | Hệ thống phải báo người dạy học sinh nào đang vào bằng điện thoại / máy tính bảng. | HO-BR-06° | HO-UR-HS-06†, HO-UR-GV-09† | `ho/Lop/GiamSatThietBi.cs`, `ho/Lop/LopEndpoints.cs`, `ho/wwwroot/giao-vien.js` | HO-TC-TB-01 | Đã làm |
| HO-FR-CHAT-01 | Hệ thống phải cho người dạy đặt chế độ chat của lớp (PUT /api/lop/{id}/che-do-chat). | HO-BR-05° | HO-UR-HS-03, HO-UR-GV-02 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/TrangThaiLop.cs`, `ho/Lop/ChatLop.cs` | HO-TC-CHAT-01, HO-TC-E2E-07 | Đã làm |
| HO-FR-CHAT-02 | Hệ thống phải nhận tin chat (POST /api/lop/{id}/chat {noiDung, toi?}). | HO-BR-05 | HO-UR-HS-03 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/ChatLop.cs` | HO-TC-CHAT-01, HO-TC-E2E-07 | Đã làm |
| HO-FR-CHAT-03 | Hệ thống phải giới hạn ai xem được tin nào. | HO-BR-05° | HO-UR-HS-03† | `ho/Lop/ChatLop.cs` | HO-TC-CHAT-01, HO-TC-E2E-07 | Đã làm |
| HO-FR-CHAT-04 | Hệ thống phải trả lịch sử chat của buổi (GET /api/lop/{id}/chat). | HO-BR-05° | HO-UR-HS-03† | `ho/Lop/LopEndpoints.cs`, `ho/Lop/ChatLop.cs` | HO-TC-CHAT-01 | Đã làm |
| HO-FR-CHAT-05 | Hệ thống phải chỉ giữ chat trong một buổi. | HO-BR-07 | HO-UR-HS-03, HO-UR-GV-08 | `ho/Lop/ChatLop.cs`, `ho/Lop/DongHoLop.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-CHAT-01 | Đã làm |
| HO-FR-CHAT-06 | Hệ thống phải có tin hệ thống chỉ người dạy thấy ("Trợ lý AI", "Nhắc thiết bị"), chỉ máy … | HO-BR-05 | HO-UR-HS-03 | `ho/Lop/ChatLop.cs`, `ho/NhanDien/BaoChatAi.cs` | HO-TC-CHAT-01 | Đã làm |
| HO-FR-DK-01 | Hệ thống phải cho người dạy xem danh sách học sinh của lớp (GET /api/lop/{id}/hoc-vien), … | HO-BR-05° | HO-UR-GV-02† | `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-04 | Đã làm |
| HO-FR-DK-02 | Hệ thống phải cho người dạy tắt mic một học sinh (POST /tat-mic {danhTinh, trackSid}) … | HO-BR-05° | HO-UR-GV-02 | `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-04 | Đã làm |
| HO-FR-DK-03 | Hệ thống phải cho người dạy khoá mic cả lớp (PUT /khoa-mic {khoa}) và mời học sinh phát … | HO-BR-05° | HO-UR-GV-01, HO-UR-GV-02, HO-UR-GV-06 | `ho/Lop/LopEndpoints.cs`, `ho/wwwroot/hoc-vien.js` | HO-TC-E2E-04 | Đã làm |
| HO-FR-DK-04 | Hệ thống phải cho học sinh báo giơ tay và tab ẩn / hiện (POST /trang-thai {tab?, tay?}), … | HO-BR-05° | HO-UR-HS-04, HO-UR-GV-02 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/TrangThaiLop.cs` | HO-TC-E2E-04 | Đã làm |
| HO-FR-DK-05 | Hệ thống phải cho người dạy mời học sinh ra khỏi lớp (POST /moi-ra {danhTinh}) và cho vào … | HO-BR-05° | HO-UR-GV-02 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/TrangThaiLop.cs` | HO-TC-E2E-04, HO-TC-LOP-01 | Đã làm |
| HO-FR-NHOM-01 | Hệ thống phải cho người dạy chia lớp thành nhóm (POST /api/lop/{id}/nhom {ds:[{ten, … | HO-BR-05° | HO-UR-GV-03 | `ho/Lop/ChiaNhomHopLe.cs`, `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-08, HO-TC-LOP-01 | Đã làm |
| HO-FR-NHOM-02 | Hệ thống phải chuyển học sinh sang phòng nhóm một cách an toàn. | HO-BR-05° | HO-UR-GV-03† | `ho/Lop/DieuPhoiLop.cs` | HO-TC-E2E-08 | Đã làm |
| HO-FR-NHOM-03 | Hệ thống phải cho người dạy kết thúc chia nhóm (DELETE /api/lop/{id}/nhom), gom mọi em về … | HO-BR-05° | HO-UR-GV-03 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/DieuPhoiLop.cs` | HO-TC-E2E-08 | Đã làm |
| HO-FR-NHOM-04 | Học sinh ở phòng nhóm phải thấy camera các bạn cùng nhóm và không vẽ được bảng trắng. | HO-BR-05° | HO-UR-HS-05 | `ho/wwwroot/hoc-vien.js`, `ho/Lop/LopEndpointsV3.cs` | HO-TC-E2E-08 | Đã làm |
| HO-FR-BANG-01 | Hệ thống phải cho mọi người trong lớp đọc bảng trắng (GET /api/lop/{id}/bang). | HO-BR-05° | HO-UR-HS-05†, HO-UR-GV-04† | `ho/Lop/LopEndpointsV3.cs` | HO-TC-BANG-01, HO-TC-E2E-13 | Đã làm |
| HO-FR-BANG-02 | Hệ thống phải nhận nét vẽ (POST /api/lop/{id}/bang/net) và nối điểm vào nét đang vẽ. | HO-BR-05° | HO-UR-HS-05† | `ho/Lop/BangTrang.cs` | HO-TC-BANG-01 | Đã làm |
| HO-FR-BANG-03 | Hệ thống phải giới hạn học sinh khi vẽ. | HO-BR-05° | HO-UR-HS-05 | `ho/Lop/LopEndpointsV3.cs`, `ho/Lop/BangTrang.cs` | HO-TC-BANG-01, HO-TC-E2E-13 | Đã làm |
| HO-FR-BANG-04 | Hệ thống phải chặn bảng quá đầy và vẽ quá nhanh. | HO-BR-05° | HO-UR-HS-05† | `ho/Lop/BangTrang.cs`, `ho/appsettings.json` | HO-TC-BANG-01, HO-TC-E2E-13 | Đã làm |
| HO-FR-BANG-05 | Hệ thống phải cho mỗi người hoàn tác nét mới nhất của chính mình (POST /bang/hoan-tac). | HO-BR-05° | HO-UR-HS-05 | `ho/Lop/LopEndpointsV3.cs`, `ho/Lop/BangTrang.cs` | HO-TC-BANG-01, HO-TC-E2E-13 | Đã làm |
| HO-FR-BANG-06 | Hệ thống phải cho người dạy xoá bảng (DELETE /bang?chi=hoc-sinh) và đặt chế độ bảng (PUT … | HO-BR-05° | HO-UR-GV-04 | `ho/Lop/LopEndpointsV3.cs`, `ho/Lop/BangTrang.cs` | HO-TC-E2E-13 | Đã làm |
| HO-FR-BANG-07 | Hệ thống phải lưu bảng trắng và xoá nội dung khi lớp kết thúc. | HO-BR-05° | HO-UR-GV-08 | `ho/Lop/BangTrang.cs`, `ho/Lop/LopEndpointsV3.cs`, `ho/Lop/DongHoLop.cs` | HO-TC-BANG-01 | Đã làm |
| HO-FR-CHIEU-01 | Hệ thống phải cho người dạy trình chiếu màn hình một học sinh cho cả lớp (POST … | HO-BR-05° | HO-UR-GV-04 | `ho/Lop/LopEndpointsV3.cs` | HO-TC-E2E-14 | Đã làm |
| HO-FR-CHIEU-02 | Hệ thống phải tự bỏ trình chiếu khi không còn điều kiện. | HO-BR-05° | HO-UR-GV-02 | `ho/Lop/DongHoLop.cs`, `ho/Lop/DieuPhoiLop.cs`, `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-14, HO-TC-LICH-03 | Đã làm |
| HO-FR-GHI-01 | Hệ thống phải cho người dạy bắt đầu (POST /api/lop/{id}/ghi-hinh) và dừng (DELETE) ghi … | HO-BR-05° | HO-UR-GV-01, HO-UR-GV-05 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/DieuPhoiLop.cs`, `ho/LiveKit/QuanTriPhong.cs` | HO-TC-E2E-09 | Đã làm |
| HO-FR-GHI-02 | Hệ thống phải tự ghi hình buổi học khi đủ điều kiện. | HO-BR-05° | HO-UR-GV-05 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/DongHoLop.cs` | HO-TC-E2E-09, HO-TC-LICH-03 | Đã làm |
| HO-FR-GHI-03 | Hệ thống phải không tự ghi lại khi người dạy đã tự dừng ghi trong giờ học. | HO-BR-05° | HO-UR-GV-01, HO-UR-GV-05 | `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-09, HO-TC-LICH-03 | Đã làm |
| HO-FR-GHI-04 | Hệ thống phải giữ trạng thái "đang ghi" khớp với Egress. | HO-BR-05° | HO-UR-GV-01, HO-UR-GV-05 | `ho/Lop/DieuPhoiLop.cs`, `ho/Lop/LopEndpoints.cs` | HO-TC-LICH-03 | Đã làm |
| HO-FR-GHI-05 | Hệ thống phải đặt tên và nơi lưu file ghi hình theo lớp, buổi, thương hiệu. | HO-BR-05, HO-BR-07 | HO-UR-GV-05† | `ho/Lop/KhoGhiHinh.cs`, `ho/Program.cs` | HO-TC-LOP-01 | Đã làm |
| HO-FR-GHI-06 | Hệ thống phải cho người dạy liệt kê và tải file ghi hình của lớp. | HO-BR-07 | HO-UR-GV-01, HO-UR-GV-05 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/KhoGhiHinh.cs`, `ho/Lop/AnhKiemTra.cs` | HO-TC-E2E-09 | Đã làm |
| HO-FR-DD-01 | Hệ thống phải ghi giờ vào lớp của học sinh khi có buổi hiện tại. | HO-BR-02° | HO-UR-HS-07 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/TrangThaiLop.cs`, `ho/Lop/DongHoLop.cs`, `ho/Lop/DiemDanhLop.cs` (+1) | HO-TC-DD-01, HO-TC-E2E-12 | Đã làm |
| HO-FR-DD-02 | Hệ thống phải phân loại có mặt / trễ theo giờ bắt đầu. | HO-BR-02° | HO-UR-HS-07† | `ho/Lop/DiemDanhLop.cs`, `ho/appsettings.json` | HO-TC-DD-01, HO-TC-E2E-12 | Đã làm |
| HO-FR-DD-03 | Hệ thống phải cho người dạy xem bảng điểm danh buổi hiện tại (GET … | HO-BR-02° | HO-UR-GV-07 | `ho/Lop/LopEndpointsV3.cs`, `ho/Lop/DiemDanhLop.cs` | HO-TC-DD-01 | Đã làm |
| HO-FR-DD-04 | Hệ thống phải cho người dạy đánh dấu / bỏ có phép (POST /diem-danh/co-phep {danhTinh, … | HO-BR-02° | HO-UR-GV-01, HO-UR-GV-07 | `ho/Lop/LopEndpointsV3.cs`, `ho/Lop/DiemDanhLop.cs` | HO-TC-DD-01, HO-TC-E2E-12 | Đã làm |
| HO-FR-DD-05 | Hệ thống phải gửi điểm danh sang QLĐT (A3) qua hàng đợi bền. | HO-BR-02, TH-BR-09 | HO-UR-HS-07† | `ho/Lop/DiemDanhLop.cs`, `ho/Qldt/QldtClient.cs` | HO-TC-DD-01, HO-TC-E2E-12 | Đã làm |
| HO-FR-DD-06 | Hệ thống phải chốt điểm danh khi kết thúc buổi. | HO-BR-02° | HO-UR-HS-07†, HO-UR-GV-08† | `ho/Lop/DiemDanhLop.cs`, `ho/Lop/DongHoLop.cs` | HO-TC-DD-01, HO-TC-E2E-12 | Đã làm |
| HO-FR-DD-07 | Hệ thống phải theo kịp khi QLĐT đổi giờ buổi. | HO-BR-02° | HO-UR-HS-07† | `ho/Lop/DiemDanhLop.cs`, `ho/Lop/DongHoLop.cs` | HO-TC-LICH-03 | Đã làm |
| HO-FR-DD-08 | Hệ thống phải lưu file buổi và dọn file cũ. | HO-BR-07 | HO-UR-HS-07† | `ho/Lop/DiemDanhLop.cs`, `ho/Program.cs` | HO-TC-DD-01 | Đã làm |
| HO-FR-GV-01 | Hệ thống phải ghi giờ vào lớp của người dạy trong buổi. | HO-BR-03° | HO-UR-GV-11 | `ho/Lop/DongHoLop.cs`, `ho/Lop/VaoLopGv.cs` | HO-TC-E2E-17, HO-TC-GV-01 | Đã làm |
| HO-FR-GV-02 | Hệ thống phải trả giờ vào và phút muộn cho người dạy qua POST /api/lop/{id}/da-vao. | HO-BR-03° | HO-UR-GV-11 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/TrangThaiLop.cs`, `ho/Lop/DongHoLop.cs`, `ho/wwwroot/giao-vien.js` | HO-TC-E2E-17, HO-TC-GV-01 | Đã làm |
| HO-FR-GV-03 | Hệ thống phải gửi giờ vào của người dạy sang QLĐT (A6) qua hàng đợi. | HO-BR-03, TH-BR-09 | HO-UR-GV-11 | `ho/Lop/VaoLopGv.cs`, `ho/Qldt/QldtClient.cs` | HO-TC-E2E-17, HO-TC-GV-01 | Đã làm |
| HO-FR-KT-01 | Hệ thống phải cho người dạy ra lệnh kiểm tra đột xuất (POST /api/lop/{id}/lenh {loai: … | HO-BR-05° | HO-UR-GV-01, HO-UR-GV-06 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/TrangThaiLop.cs` | HO-TC-E2E-05 | Đã làm |
| HO-FR-KT-02 | Trình duyệt học sinh phải tự chụp màn hình và camera khi nhận lệnh kiểm tra rồi gửi lên. | HO-BR-05° | HO-UR-HS-09 | `ho/wwwroot/hoc-vien.js` | HO-TC-E2E-05 | Đã làm |
| HO-FR-KT-03 | Hệ thống phải chỉ nhận ảnh kiểm tra trả lời đúng lệnh đang chờ. | HO-BR-05° | HO-UR-GV-06†, HO-UR-HS-09† | `ho/Lop/LopEndpoints.cs`, `ho/Lop/AnhKiemTra.cs` | HO-TC-LOP-01 | Đã làm |
| HO-FR-KT-04 | Hệ thống phải nhận báo lỗi chụp của học sinh (POST /anh-loi {loai, loi, yc, tab}) và … | HO-BR-05° | HO-UR-GV-06†, HO-UR-HS-09† | `ho/Lop/LopEndpoints.cs` | — | Đã làm |
| HO-FR-KT-05 | Hệ thống phải lưu ảnh kiểm tra theo lớp và giới hạn dung lượng. | HO-BR-07 | HO-UR-HS-09 | `ho/Lop/AnhKiemTra.cs`, `ho/Lop/LopEndpoints.cs`, `ho/Program.cs` | HO-TC-LOP-01 | Đã làm |
| HO-FR-TM-01 | Hệ thống phải cho người dạy lưu một ảnh kiểm tra vào thư mục lớp (POST … | HO-BR-05 | HO-UR-GV-06 | `ho/Lop/LopEndpointsThuMuc.cs`, `ho/Lop/ThuMucLop.cs` | HO-TC-E2E-05, HO-TC-TM-01 | Đã làm |
| HO-FR-TM-02 | Hệ thống phải cho người dạy liệt kê buổi trong thư mục lớp (video + ảnh), xem ảnh, xoá … | HO-BR-05, HO-BR-07 | HO-UR-GV-06 | `ho/Lop/LopEndpointsThuMuc.cs`, `ho/Lop/ThuMucLop.cs` | HO-TC-TM-01 | Đã làm |
| HO-FR-AI-01 | Hệ thống phải chạy mọi mô hình AI trong trình duyệt học sinh; máy chủ chỉ kiểm hợp lệ, … | HO-BR-04 | HO-UR-HS-08 | `ho/Program.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/wwwroot/giam-sat-ai.js` | HO-TC-AI-04, HO-TC-JS-01 | Đã làm |
| HO-FR-AI-02 | Worker AI phải không gửi gì ra ngoài máy chủ lớp học. | HO-BR-04° | HO-UR-HS-08† | `ho/wwwroot/nhan-dien/worker-man-hinh.mjs`, `ho/wwwroot/nhan-dien/worker-cam.js`, `ho/NhanDien/PhucVuNenSan.cs` | HO-TC-AI-04 | Đã làm |
| HO-FR-AI-03 | Hệ thống phải bật / tắt giám sát AI ở hai tầng: toàn cục và từng lớp. | HO-BR-04 | HO-UR-GV-10 | `ho/NhanDien/NhanDienOptions.cs`, `ho/NhanDien/KhoAi.cs` | HO-TC-AI-01, HO-TC-E2E-16 | Đã làm |
| HO-FR-AI-04 | Hệ thống phải cho học sinh biết lớp đang được giám sát AI. | HO-BR-04° | HO-UR-HS-08† | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/wwwroot/hoc-vien.js` | HO-TC-E2E-16 | Đã làm |
| HO-FR-AI-05 | Hệ thống phải nhận mẫu màn hình dạng JSON nhãn + số (POST /api/lop/{id}/ai/man-hinh), … | HO-BR-04° | HO-UR-HS-08† | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/NhanDienOptions.cs` | HO-TC-AI-01, HO-TC-E2E-16, HO-TC-JS-01 | Đã làm |
| HO-FR-AI-06 | Hệ thống phải nhận tín hiệu camera dạng số đếm, không có hình (POST /api/lop/{id}/ai/cam). | HO-BR-04° | HO-UR-HS-08† | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/HopNhatAi.cs`, `ho/wwwroot/giam-sat-ai.js` | HO-TC-AI-01, HO-TC-E2E-16, HO-TC-JS-01 | Đã làm |
| HO-FR-AI-07 | Hệ thống phải đưa tab ẩn / hiện của học sinh vào giám sát AI. | HO-BR-04° | HO-UR-HS-04 | `ho/Lop/LopEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-AI-01 | Đã làm |
| HO-FR-AI-08 | Hệ thống phải hợp nhất tín hiệu thành trạng thái từng học sinh. | HO-BR-04° | HO-UR-GV-10† | `ho/NhanDien/HopNhatAi.cs` | HO-TC-AI-02 | Đã làm |
| HO-FR-AI-09 | Hệ thống phải phân biệt lớp làm game. | HO-BR-04° | HO-UR-GV-10† | `ho/NhanDien/NhanDienOptions.cs` | HO-TC-AI-02, HO-TC-E2E-16 | Đã làm |
| HO-FR-AI-10 | Hệ thống phải cho người dạy xem giám sát AI của lớp (GET /api/lop/{id}/ai) và nhận cập … | HO-BR-04° | HO-UR-GV-10 | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-AI-01 | Đã làm |
| HO-FR-AI-11 | Hệ thống phải cho người dạy đổi cài đặt AI của lớp (PUT /api/lop/{id}/ai/cai-dat … | HO-BR-04° | HO-UR-GV-10 | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/KhoAi.cs` | HO-TC-AI-01, HO-TC-E2E-16 | Đã làm |
| HO-FR-CB-01 | Hệ thống phải tạo cảnh báo "màn hình chơi". | HO-BR-04° | HO-UR-GV-10† | `ho/NhanDien/HopNhatAi.cs`, `ho/NhanDien/NhanDienOptions.cs` | HO-TC-AI-02, HO-TC-E2E-16 | Đã làm |
| HO-FR-CB-02 | Hệ thống phải tạo cảnh báo từ camera và tab. | HO-BR-04° | HO-UR-GV-10† | `ho/NhanDien/HopNhatAi.cs`, `ho/NhanDien/NhanDienOptions.cs` | HO-TC-AI-02, HO-TC-E2E-16 | Đã làm |
| HO-FR-CB-03 | Hệ thống phải chặn cảnh báo lặp. | HO-BR-04° | HO-UR-GV-10† | `ho/NhanDien/HopNhatAi.cs` | HO-TC-AI-02 | Đã làm |
| HO-FR-CB-04 | Hệ thống phải lưu cảnh báo và gửi ngay cho người dạy. | HO-BR-04° | HO-UR-GV-10† | `ho/NhanDien/KhoAi.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/NhanDienOptions.cs` | HO-TC-AI-01 | Đã làm |
| HO-FR-CB-05 | Hệ thống phải xoá cảnh báo và ảnh bằng chứng hết hạn. | HO-BR-04, HO-BR-07 | HO-UR-GV-10† | `ho/NhanDien/KhoAi.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-AI-03 | Đã làm |
| HO-FR-CB-06 | Hệ thống phải cho người dạy đánh giá cảnh báo Đúng / Sai (POST … | HO-BR-04 | HO-UR-GV-10 | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/KhoAi.cs` | HO-TC-AI-01, HO-TC-E2E-16 | Đã làm |
| HO-FR-CB-07 | Hệ thống phải gộp cảnh báo AI vào chat chỉ người dạy thấy (khi lớp bật baoChat, mặc định … | HO-BR-04 | HO-UR-GV-10 | `ho/NhanDien/BaoChatAi.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/KhoAi.cs` | HO-TC-AI-01, HO-TC-E2E-16 | Đã làm |
| HO-FR-BC-01 | Hệ thống phải chỉ xin ảnh màn hình học sinh khi đã có cảnh báo. | HO-BR-04° | HO-UR-HS-08† | `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/HopNhatAi.cs`, `ho/NhanDien/NhanDienOptions.cs`, `ho/wwwroot/giam-sat-ai.js` | HO-TC-AI-01, HO-TC-E2E-16 | Đã làm |
| HO-FR-BC-02 | Hệ thống phải kiểm ảnh bằng chứng (POST /api/lop/{id}/ai/man-hinh/{maMau}/anh). | HO-BR-04° | HO-UR-HS-08† | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/NhanDienOptions.cs` | HO-TC-AI-01, HO-TC-E2E-16 | Đã làm |
| HO-FR-BC-03 | Hệ thống phải lưu ảnh bằng chứng có giới hạn thời gian và dung lượng. | HO-BR-04, HO-BR-07 | HO-UR-HS-08 | `ho/NhanDien/KhoAi.cs`, `ho/NhanDien/NhanDienOptions.cs` | HO-TC-AI-03 | Đã làm |
| HO-FR-BC-04 | Hệ thống phải đánh dấu "không có ảnh" khi hết hạn chờ. | HO-BR-04° | HO-UR-HS-08† | `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/KhoAi.cs` | HO-TC-AI-01 | Đã làm |
| HO-FR-BC-05 | Hệ thống phải chỉ cho người dạy xem ảnh bằng chứng (GET /api/lop/{id}/ai/anh/{ten}). | HO-BR-04° | HO-UR-GV-10 | `ho/NhanDien/NhanDienEndpoints.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-AI-01, HO-TC-E2E-16 | Đã làm |
| HO-FR-CH-01 | Hệ thống phải cho người dạy tạo câu hỏi nhanh. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs`, `ho/wwwroot/cau-hoi.js` | — | Đã làm |
| HO-FR-CH-02 | Hệ thống phải đưa câu hỏi tới mọi học sinh, kể cả phòng nhóm và em vào muộn. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs`, `ho/wwwroot/hoc-vien.js` | — | Đã làm |
| HO-FR-CH-03 | Hệ thống phải cho học sinh trả lời và đổi đáp án tới khi câu đóng. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs` | — | Đã làm |
| HO-FR-CH-04 | Hệ thống không được lộ đáp án đúng cho học sinh trước khi đóng câu. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs` | — | Đã làm |
| HO-FR-CH-05 | Hệ thống phải cho người dạy thấy kết quả trực tiếp. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs`, `ho/wwwroot/cau-hoi.js` | — | Đã làm |
| HO-FR-CH-06 | Hệ thống phải đóng câu (tay hoặc hết giờ) và công bố kết quả. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs` | — | Đã làm |
| HO-FR-CH-07 | Hệ thống phải chỉ giữ câu hỏi trong buổi và cho tải CSV trước khi kết thúc. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs`, `ho/Lop/DongHoLop.cs` | — | Đã làm |
| HO-FR-CH-08 | Hệ thống phải tính điểm thi đua theo tốc độ ở câu người dạy bật "thi đua" (kiểu Kahoot). | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs`, `ho/wwwroot/cau-hoi.js` | — | Đã làm |
| HO-FR-CH-09 | Hệ thống phải có bảng xếp hạng thi đua của buổi. | HO-BR-05° | — (không có UR) | `ho/Lop/CauHoiNhanh.cs`, `ho/wwwroot/cau-hoi.js` | — | Đã làm |
| HO-FR-GHI-07 | Hệ thống nên tự xoá file ghi hình quá thời hạn lưu. | HO-BR-05, HO-BR-07 | HO-UR-GV-05† | `ho/Lop/KhoGhiHinh.cs` | HO-TC-DL-01 (đx) | Đề xuất |
| HO-FR-KT-06 | Hệ thống nên tự xoá ảnh kiểm tra và ảnh trong thư mục lớp quá thời hạn lưu. | HO-BR-07 | HO-UR-GV-06 | `ho/Lop/AnhKiemTra.cs`, `ho/Lop/ThuMucLop.cs` | HO-TC-DL-01 (đx) | Đề xuất |
| HO-FR-CB-08 | Hệ thống nên có thời hạn lưu và người được đọc cho bộ mẫu có nhãn du-lieu/nhan-dien/nhan/. | HO-BR-04, HO-BR-07 | HO-UR-GV-10† | `ho/NhanDien/KhoAi.cs` | HO-TC-DL-01 (đx) | Đề xuất |
| HO-FR-TB-11 | Máy chủ nên kiểm thiết bị bắt buộc ngay khi học sinh vào lớp, không chỉ ở trình duyệt. | HO-BR-06° | HO-UR-HS-06†, HO-UR-GV-09† | `ho/wwwroot/hoc-vien.js`, `ho/Lop/GiamSatThietBi.cs` | HO-TC-TB-03 (đx) | Đề xuất |
| HO-FR-AI-12 | Hệ thống nên ghi nhận căn cứ đồng ý (phụ huynh / học sinh) trước khi giám sát AI, chụp … | HO-BR-04 | HO-UR-HS-09, HO-UR-GV-10 | `ho/NhanDien/KhoAi.cs`, `ho/wwwroot/hoc-vien.js` | HO-TC-AI-05 (đx) | Đề xuất |

### 3.5 Tích hợp (TH)

Định nghĩa: [03.4-SRS-tich-hop.md](03.4-SRS-tich-hop.md).

| FR | Tóm tắt | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| TH-FR-KHOA-01 | QLĐT phải chặn nhóm /api/v1/tich-hop/hoc-code/* bằng khoá TICH_HOP_HOC_CODE_KEY. | QL-BR-07, TH-BR-08, TH-BR-09 | TH-UR-HT-07†, TH-UR-HT-09†, TH-UR-HT-10† | `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/.env.example`, `hc/AI/ApiKeyFile.cs`, `ho/Program.cs` | TH-TC-KHOA-02 (đx) | Đã làm |
| TH-FR-KHOA-02 | QLĐT phải chặn nhóm /api/v1/tich-hop/tuyen-sinh/* bằng khoá TICH_HOP_TUYEN_SINH_KEY. | TH-BR-08° | TH-UR-HT-02†, TH-UR-HT-03†, TH-UR-HT-04† | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs`, `qa/.env.example` | TH-TC-KHOA-02 (đx) | Đã làm |
| TH-FR-KHOA-03 | HC phải chặn /api/tich-hop/qldt/* bằng ô Qldt.KhoaTichHop trong file khoá (api-keys.json, … | DC-BR-01, DC-BR-03 | HC-UR-VH-01, DC-UR-HS-01, TH-UR-HT-05 | `hc/LienKet/BaiTichHop.cs`, `hc/Program.cs`, `hc/AI/ApiKeyFile.cs`, `hc/appsettings.DeepCode.json` | TH-TC-KHOA-01 | Đã làm |
| TH-FR-KHOA-04 | HC phải chặn /api/tich-hop/tuyen-sinh/cham bằng ô TuyenSinh.KhoaTichHop. | TH-BR-02, TH-BR-08 | TH-UR-HT-01 | `hc/Program.cs`, `hc/AI/ApiKeyFile.cs` | TH-TC-CHAM-01 (đx) | Đã làm |
| TH-FR-KHOA-05 | Bên gọi phải gửi khoá trong header X-Tich-Hop-Key; thiếu khoá thì không gọi. | TH-BR-08° | — (không có UR) | `hc/LienKet/QldtClient.cs`, `ho/Qldt/QldtClient.cs`, `ho/Program.cs`, `ho/CauHinh/BiMat.cs` (+2) | HC-TC-LK-01, TH-TC-BTVN-03 | Đã làm |
| TH-FR-KHOA-06 | Các route tích hợp của HC phải không đòi cookie đăng nhập nhưng vẫn chịu bộ lọc mạng của … | HC-BR-07 | HC-UR-VH-04 | `hc/Program.cs`, `hc/LienKet/LocMang.cs`, `hc/appsettings.json` | — | Đã làm |
| TH-FR-KHOA-07 | QLĐT phải không cho trình duyệt gửi header X-Tich-Hop-Key xuyên nguồn. | TH-BR-08° | — (không có UR) | `qa/Program.cs` | TH-TC-KHOA-03 (đx) | Đã làm |
| TH-FR-LOI-01 | HC phải đổi lỗi QLĐT thành QldtException có mã trạng thái để trả cho trình duyệt. | — | — (không có UR) | `hc/LienKet/QldtClient.cs`, `hc/Program.cs` | — | Đã làm |
| TH-FR-LOI-02 | HO phải đổi lỗi QLĐT thành QldtException, coi lỗi không rõ là "QLĐT không dùng được". | — | — (không có UR) | `ho/Qldt/QldtClient.cs`, `ho/Program.cs` | HO-TC-DN-03 | Đã làm |
| TH-FR-LOI-03 | HC phải trả lỗi tích hợp dạng {loi} camelCase. | TH-BR-02, TH-BR-08 | TH-UR-HT-01, TH-UR-HT-05 | `hc/LienKet/BaiTichHop.cs`, `hc/Program.cs` | — | Đã làm |
| TH-FR-XT-01 | HC phải xác thực tài khoản/mật khẩu bằng POST /api/v1/auth/login của QLĐT và chỉ dùng … | TH-BR-01 | HC-UR-KH-01, QL-UR-KH-01 | `hc/LienKet/QldtClient.cs`, `hc/HoiDap/HoiDapEndpoints.cs`, `qa/Endpoints/AuthEndpoints.cs`, `qa/Services/AuthService.cs` | HC-TC-XT-02 | Đã làm |
| TH-FR-XT-02 | HC phải đổi vai trò QLĐT sang vai trò HC và từ chối vai trò khác. | TH-BR-01 | HC-UR-KH-01 | `hc/HoiDap/NguoiDung.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-XT-01 | Đã làm |
| TH-FR-XT-03 | Với học sinh, HC phải lấy HocVienId từ QLĐT trước khi tạo phiên. | QL-BR-01, TH-BR-01, TH-BR-05 | HC-UR-KH-01, TH-UR-HT-07 | `hc/HoiDap/HoiDapEndpoints.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | HC-TC-XT-02 | Đã làm |
| TH-FR-XT-04 | HC phải chặn dò mật khẩu trước khi hỏi QLĐT. | TH-BR-01° | QL-UR-KH-01 | `hc/HoiDap/HoiDapEndpoints.cs`, `qa/Services/AuthService.cs` | HC-TC-XT-04 (đx) | Đã làm |
| TH-FR-XT-05 | HC phải giữ phiên bằng cookie của chính HC. | TH-BR-01 | HC-UR-KH-01 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/Program.cs` | — | Đã làm |
| TH-FR-HS-01 | QLĐT phải trả hồ sơ học sinh theo user id: học viên, lớp đang học, quyền học chương. | QL-BR-01, TH-BR-05 | TH-UR-HT-07 | `hc/LienKet/QldtClient.cs`, `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | TH-TC-HS-01 (đx) | Đã làm |
| TH-FR-HS-02 | QLĐT phải trả các lớp người dạy phụ trách kèm danh sách học viên. | HO-BR-01, QL-BR-01 | TH-UR-HT-07 | `hc/LienKet/QldtClient.cs`, `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | HC-TC-LOP-02, TH-TC-HS-01 (đx) | Đã làm |
| TH-FR-HS-03 | HC phải giữ danh sách lớp người dạy trong bộ nhớ để giảm số lần gọi QLĐT. | QL-BR-01° | HC-UR-GV-05 | `hc/LienKet/QldtClient.cs`, `hc/HoiDap/HoiDapEndpoints.cs`, `hc/HoiDap/HoiDapService.cs` | — | Đã làm |
| TH-FR-HS-04 | HC phải hiển thị cho thầy cô tên đăng nhập và mật khẩu học code của học sinh lấy từ QLĐT. | QL-BR-01° | HC-UR-GV-05, TH-UR-HT-07 | `hc/LienKet/QldtClient.cs`, `hc/wwwroot/thay-co/thay-co.js`, `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | — | Đã làm |
| TH-FR-QM-01 | QLĐT phải tính muc_hoc_code của học sinh từ khoá của các lớp đang học. | TH-BR-05 | TH-UR-HT-07†, QL-UR-QL-02† | `qa/Endpoints/TichHopHocCodeEndpoints.cs` | TH-TC-QM-02, TH-TC-HS-01 (đx) | Đã làm |
| TH-FR-QM-02 | HC phải áp quyền học chương cho học sinh theo muc_hoc_code của QLĐT. | HC-BR-08, QL-BR-01, TH-BR-05 | HC-UR-HS-01, DC-UR-HS-02, TH-UR-HT-07 | `hc/LienKet/QuyenMuc.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | HC-TC-BH-02, TH-TC-QM-02 | Đã làm |
| TH-FR-QM-03 | HC phải chỉ giới hạn chương với học sinh; thầy cô, quản trị, người chưa đăng nhập và … | DC-BR-01, DC-BR-03, HC-BR-08 | HC-UR-HS-01, DC-UR-HS-01, DC-UR-HS-02 | `hc/LienKet/QuyenMuc.cs`, `hc/Program.cs`, `hc/appsettings.DeepCode.json` | HC-TC-BH-02 | Đã làm |
| TH-FR-QM-04 | HC phải cung cấp danh sách chương cho QLĐT dựng ma trận khoá học × chương. | TH-BR-05 | QL-UR-QL-02, TH-UR-HT-05 | `hc/LienKet/QuyenMuc.cs`, `qa/Services/MucHocCodeService.cs`, `qa/Endpoints/KhoaHocEndpoints.cs`, `hc/Program.cs` | TH-TC-QM-01 | Đã làm |
| TH-FR-MK-01 | Học sinh quên mật khẩu phải đặt được mật khẩu mới bằng tên đăng nhập và SĐT bố hoặc mẹ. | HC-BR-13 | HC-UR-KH-02, HC-UR-GV-05, TH-UR-HT-08 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/LienKet/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/QuenMatKhauService.cs` | HC-TC-XT-03 | Đã làm |
| TH-FR-MK-02 | Học sinh đang đăng nhập HC phải đổi được mật khẩu khi nhập đúng mật khẩu hiện tại. | HC-BR-13° | HC-UR-HS-13, TH-UR-HT-08 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/LienKet/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/QuenMatKhauService.cs` | HC-TC-XT-03 | Đã làm |
| TH-FR-MK-03 | Học sinh quên tên đăng nhập phải lấy lại được bằng họ tên và SĐT bố hoặc mẹ. | HC-BR-13 | HC-UR-KH-03, TH-UR-HT-08 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/LienKet/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/QuenMatKhauService.cs` | HC-TC-XT-03 | Đã làm |
| TH-FR-MK-04 | Khi học sinh tự đặt hoặc tự đổi mật khẩu, QLĐT phải xoá bản rõ mat_khau_hoc_code để thầy … | HC-BR-13 | HC-UR-KH-02, HC-UR-KH-03, HC-UR-HS-13, QL-UR-KH-02 | `hc/HoiDap/HoiDapEndpoints.cs`, `qa/Services/QuenMatKhauService.cs` | TH-TC-MK-01 (đx) | Đã làm |
| TH-FR-TB-01 | Khi học sinh gửi câu hỏi, HC phải báo vào chuông thông báo QLĐT của từng người dạy lớp đó. | HC-BR-05 | HC-UR-HS-10 | `hc/HoiDap/HoiDapService.cs`, `hc/LienKet/QldtClient.cs` | TH-TC-TB-01 (đx) | Đã làm |
| TH-FR-TB-02 | QLĐT phải nhận thông báo từ HC và lưu vào chuông thông báo của người nhận. | TH-BR-06 | TH-UR-HT-09 | `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/ThongBaoService.cs` | TH-TC-TB-01 (đx) | Đã làm |
| TH-FR-BTVN-01 | HC phải cung cấp danh sách chương và bài để QLĐT chọn bài giao BTVN, không lộ nội dung … | TH-BR-04 | QL-UR-GV-03, TH-UR-HT-05 | `qa/Services/HocCodeClient.cs`, `qa/Endpoints/LopHocEndpoints.cs`, `hc/Program.cs`, `hc/LienKet/BaiTichHop.cs` | TH-TC-BTVN-01, TH-TC-BTVN-03 | Đã làm |
| TH-FR-BTVN-02 | HC phải trả tiến độ các bài được giao cho từng tài khoản QLĐT. | TH-BR-04 | TH-UR-HT-06 | `qa/Services/HocCodeClient.cs`, `hc/Program.cs`, `hc/LienKet/TienDoBaiTichHop.cs` | TH-TC-BTVN-02 | Đã làm |
| TH-FR-BTVN-03 | QLĐT phải hỏi tiến độ BTVN khi tạo việc nhắc BTVN và hoãn khi HC lỗi. | QL-BR-09, TH-BR-04 | QL-UR-PH-03, TH-UR-HT-06 | `qa/Services/NhacTuDongNen.cs`, `qa/Services/NhacTuDongService.cs`, `hc/LienKet/TienDoBaiTichHop.cs` | — | Đã làm |
| TH-FR-BTVN-04 | Link bài trong tin nhắn gửi phụ huynh, học sinh phải dùng địa chỉ công khai của HC. | TH-BR-04° | QL-UR-PH-03† | `qa/Services/HocCodeClient.cs`, `qa/Infrastructure/AppConfig.cs` | — | Đã làm |
| TH-FR-BTVN-05 | HC phải trả tiến độ làm bài theo tuần của nhiều tài khoản QLĐT; QLĐT dùng cho tab lớp, … | TH-BR-04 | TH-UR-HT-06† | `qa/Services/HocCodeClient.cs`, `qa/Services/HocCodeTuanService.cs`, `hc/Program.cs`, `hc/LienKet/TienDoTuanTichHop.cs` | — | Đã làm |
| TH-FR-KT-01 | HC phải kiểm tra web QLĐT có chạy trước khi mở nút "Về QLĐT". | — | HC-UR-KH-04, HC-UR-GV-11 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/Program.cs` | TH-TC-KT-01 (đx) | Đã làm |
| TH-FR-KT-02 | Web QLĐT phải có liên kết sang trang thầy cô của HC. | — | QL-UR-GV-08† | `qu/Services/CauHinhUi.cs`, `qu/Layout/AppLayout.razor` | TH-TC-KT-01 (đx) | Đã làm |
| TH-FR-XT-06 | HO phải đăng nhập bằng tài khoản QLĐT, đổi vai trò như HC và lấy hồ sơ học sinh (bỏ qua … | HO-BR-01, TH-BR-01 | QL-UR-KH-01, HO-UR-HS-01 | `ho/DangNhap/DangNhapEndpoints.cs`, `ho/DangNhap/NguoiDung.cs`, `ho/Qldt/QldtClient.cs`, `qa/Endpoints/AuthEndpoints.cs` | HO-TC-DN-03 | Đã làm |
| TH-FR-XT-07 | HO phải chặn dò mật khẩu theo IP và theo tài khoản, giữ lượt trước khi hỏi QLĐT. | TH-BR-01° | HO-UR-HS-01 | `ho/DangNhap/GioiHan.cs`, `ho/DangNhap/DangNhapEndpoints.cs` | HO-TC-DN-01 | Đã làm |
| TH-FR-XT-08 | HO phải giữ phiên bằng cookie của chính HO. | TH-BR-01° | HO-UR-HS-01 | `ho/DangNhap/DangNhapEndpoints.cs`, `ho/Program.cs` | — | Đã làm |
| TH-FR-HS-05 | HO phải giữ hồ sơ học sinh và lớp người dạy trong bộ nhớ một thời gian cấu hình được. | HO-BR-01, QL-BR-01, TH-BR-05 | TH-UR-HT-07 | `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | HO-TC-DN-03 | Đã làm |
| TH-FR-LICH-01 | QLĐT phải trả các buổi của một lớp trong khoảng thời gian (A1). | TH-BR-07° | TH-UR-HT-10 | `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/DiemDanhOnline.cs` | TH-TC-LICH-01, TH-TC-LICH-02 | Đã làm |
| TH-FR-LICH-02 | HO phải lấy lịch lớp từ QLĐT và chịu được QLĐT lỗi tạm thời. | TH-BR-07° | HO-UR-HS-02, TH-UR-HT-10 | `ho/Lop/LichHoc.cs`, `ho/appsettings.json`, `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | HO-TC-LICH-01, TH-TC-LICH-01 | Đã làm |
| TH-FR-DD-01 | QLĐT phải trả trạng thái điểm danh của một buổi (A2). | TH-BR-07° | TH-UR-HT-10 | `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/DiemDanhService.cs` | TH-TC-LICH-01 | Đã làm |
| TH-FR-DD-02 | HO phải giữ kết quả A2 trong bộ nhớ ngắn hạn. | TH-BR-07° | TH-UR-HT-10† | `ho/Lop/DiemDanhLop.cs` | TH-TC-LICH-01 | Đã làm |
| TH-FR-DD-03 | QLĐT phải ghi điểm danh do HO gửi (A3) theo luật riêng, không đè dòng do người ghi. | TH-BR-07 | TH-UR-HT-10 | `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/DiemDanhService.cs`, `qs/Dtos/DiemDanhDtos.cs` | HO-TC-E2E-12, TH-TC-LICH-02, TH-TC-DD-01 (đx) | Đã làm |
| TH-FR-DD-04 | HO phải gửi A3 qua hàng đợi theo buổi và thử lại khi lỗi tạm thời. | TH-BR-07° | TH-UR-HT-10† | `ho/Lop/DiemDanhLop.cs`, `qa/Services/DiemDanhService.cs` | HO-TC-DD-01, HO-TC-E2E-12, TH-TC-LICH-01 | Đã làm |
| TH-FR-GV-01 | QLĐT phải ghi giờ vào lớp của người dạy do HO gửi (A6) và tính khoản trừ lương vào muộn. | QL-BR-05, TH-BR-07 | TH-UR-HT-10 | `ho/Qldt/QldtClient.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Services/GvVaoLopService.cs`, `qs/Dtos/TruLuongDtos.cs` | HO-TC-E2E-17, TH-TC-LICH-02, TH-TC-DD-01 (đx) | Đã làm |
| TH-FR-GV-02 | HO phải gửi A6 và xử lý lỗi theo từng dòng. | TH-BR-07° | TH-UR-HT-10†, HO-UR-GV-11† | `ho/Lop/VaoLopGv.cs`, `ho/Qldt/QldtClient.cs`, `qa/Services/GvVaoLopService.cs` | HO-TC-GV-01 | Đã làm |
| TH-FR-LINK-01 | QLĐT phải điền link lớp trên HO cho lớp online, không cần gọi HO. | HO-BR-01° | QL-UR-QT-06, QL-UR-QL-01 | `ho/Lop/LopEndpoints.cs`, `qa/Infrastructure/AppConfig.cs`, `qa/Services/LopHocService.cs`, `qa/Endpoints/LopHocEndpoints.cs` | TH-TC-LINK-01 (đx) | Đã làm |
| TH-FR-NK-01 | QLĐT phải ghi nhật ký thao tác do hệ thống khác gọi, kèm nguồn đoán theo đường dẫn. | QL-BR-07° | — (không có UR) | `qa/Infrastructure/TenThaoTac.cs` | — | Đã làm |
| TH-FR-TS-01 | QLĐT phải trả danh sách khoá học đang mở cho TS. | TH-BR-03 | TH-UR-HT-02 | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | TH-TC-TS-02 (đx) | Đã làm |
| TH-FR-TS-02 | QLĐT phải cho TS biết một tài khoản QLĐT có được làm việc với lead không. | TH-BR-03° | TH-UR-HT-04† | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | TH-TC-TS-02 (đx) | Đã làm |
| TH-FR-TS-03 | QLĐT phải tạo lead mới từ bài test đầu vào. | TH-BR-03 | TH-UR-HT-03 | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | TH-TC-TS-01 (đx) | Đã làm |
| TH-FR-TS-04 | QLĐT phải không tạo trùng lead khi TS gửi lại cùng ma_phien_test. | TH-BR-03 | TH-UR-HT-03 | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | TH-TC-TS-01 (đx) | Đã làm |
| TH-FR-TS-05 | QLĐT phải trả danh sách lead cho TS, có lọc và phân trang. | TH-BR-03° | TH-UR-HT-04 | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | TH-TC-TS-02 (đx) | Đã làm |
| TH-FR-TS-06 | QLĐT phải trả chi tiết một lead. | TH-BR-03° | TH-UR-HT-04 | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | TH-TC-TS-02 (đx) | Đã làm |
| TH-FR-TS-07 | QLĐT phải cho TS cập nhật lead. | TH-BR-03° | TH-UR-HT-04† | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | TH-TC-TS-02 (đx) | Đã làm |
| TH-FR-TS-08 | Nhóm API tuyển sinh phải hoạt động độc lập với cờ CRM nội bộ. | QL-BR-12, TH-BR-03 | QL-UR-NV-05 | `qa/Endpoints/TichHopTuyenSinhEndpoints.cs`, `qa/Endpoints/Routes.cs` | TH-TC-TS-02 (đx) | Đã làm |
| TH-FR-CHAM-01 | HC phải chấm code bài test đầu vào do TS gửi, chỉ khi có hộp cách ly. | TH-BR-02, TH-BR-08 | TH-UR-HT-01 | `hc/Program.cs`, `hc/AI/ApiKeyFile.cs` | TH-TC-CHAM-01 (đx) | Đã làm |
| TH-FR-CHAM-02 | HC phải trả kết quả từng test, không kèm định danh người làm. | TH-BR-02 | TH-UR-HT-01 | `hc/Program.cs` | TH-TC-CHAM-01 (đx) | Đã làm |
| TH-FR-AI-01 | HC phải gọi Gemini qua REST bằng API key gộp từ cấu hình. | — | HC-UR-GV-10† | `hc/AI/GeminiProvider.cs`, `hc/AI/ApiKeyFile.cs`, `hc/AI/ProviderRegistry.cs`, `hc/appsettings.json` | HC-TC-AI-02 | Đã làm |
| TH-FR-AI-02 | HC phải gọi Claude qua SDK Anthropic, không để SDK tự thử lại. | — | HC-UR-GV-10† | `hc/AI/ClaudeProvider.cs` | — | Đã làm |
| TH-FR-AI-03 | HC phải giới hạn thời gian gọi AI. | HC-BR-01, HC-BR-06 | HC-UR-HS-08 | `hc/Program.cs`, `hc/AI/ProviderRegistry.cs`, `hc/AI/ClaudeProvider.cs`, `hc/TroGiang/TroGiangService.cs` (+1) | — | Đã làm |
| TH-FR-AI-04 | HC phải gửi cho nhà cung cấp AI ngữ cảnh bài và lượt hỏi theo mẫu cố định. | — | — (không có UR) | `hc/TroGiang/PromptBuilder.cs`, `hc/appsettings.json`, `hc/TroGiang/TroGiangOptions.cs`, `hc/TroGiang/TroGiangService.cs` | — | Đã làm |
| TH-FR-AI-05 | Giám sát AI của HO phải chạy mô hình trong trình duyệt học sinh; máy chủ HO không gọi nhà … | HO-BR-04, HO-BR-07 | HO-UR-HS-08† | `ho/Program.cs` | — | Đã làm |
| TH-FR-LK-01 | HO phải cấp mã vào phòng LiveKit dạng JWT HS256 ký bằng LiveKit:ApiSecret, quyền theo vai … | HO-BR-01° | HO-UR-HS-02† | `ho/LiveKit/MaTruyCap.cs`, `ho/Lop/LopEndpoints.cs` | HO-TC-E2E-02, HO-TC-VAO-01 | Đã làm |
| TH-FR-LK-02 | HO phải quản trị phòng và ghi hình qua API Twirp của LiveKit. | HO-BR-01 | HO-UR-GV-05† | `ho/LiveKit/QuanTriPhong.cs`, `ho/LiveKit/MaTruyCap.cs`, `ho/Program.cs` | — | Đã làm |
| TH-FR-LK-03 | HO phải từ chối chạy với khoá LiveKit thử ngoài môi trường Development. | HO-BR-01° | — (không có UR) | `ho/Program.cs`, `ho/appsettings.json` | HO-TC-SEC-03 (đx) | Đã làm |
| TH-FR-LK-04 | HO phải trả cho trình duyệt địa chỉ LiveKit để kết nối. | HO-BR-01° | HO-UR-HS-02† | `ho/Lop/LopEndpoints.cs` | — | Đã làm |
| TH-FR-LK-05 | HO phải đẩy sự kiện lớp tới trình duyệt qua kênh dữ liệu của LiveKit (SendData), mỗi loại … | HO-BR-01° | HO-UR-HS-03†, HO-UR-GV-10† | `ho/LiveKit/QuanTriPhong.cs`, `ho/Lop/DieuPhoiLop.cs`, `ho/Lop/LopEndpoints.cs` | — | Đã làm |
| TH-FR-ZL-01 | QLĐT phải kết nối OA bằng OAuth có PKCE và kiểm state ở callback. | QL-BR-09° | QL-UR-QT-03† | `qa/Services/ZaloService.cs`, `qa/Endpoints/TienIchEndpoints.cs` | — | Đã làm |
| TH-FR-ZL-02 | QLĐT phải dùng lại access token còn hạn và làm mới bằng refresh token một cách tuần tự. | QL-BR-09° | QL-UR-QT-03† | `qa/Services/ZaloService.cs`, `qa/Data/AppDb.cs` | — | Đã làm |
| TH-FR-ZL-03 | QLĐT phải gửi tin tư vấn tới Zalo user id và luôn ghi lịch sử gửi. | QL-BR-09° | QL-UR-QT-03†, QL-UR-PH-03† | `qa/Services/ZaloService.cs` | — | Đã làm |
| TH-FR-ZL-04 | QLĐT phải chỉ xử lý webhook Zalo có chữ ký đúng. | QL-BR-09° | QL-UR-QT-03† | `qa/Services/ZaloService.cs`, `qa/Endpoints/TienIchEndpoints.cs` | TH-TC-ZL-01 (đx) | Đã làm |
| TH-FR-ZL-05 | Các API quản trị Zalo của QLĐT phải chỉ dành cho Admin. | QL-BR-09° | QL-UR-QT-03† | `qa/Endpoints/TienIchEndpoints.cs` | TH-TC-ZL-01 (đx) | Đã làm |
| TH-FR-ZL-06 | Khi một người dùng Zalo quan tâm OA (sự kiện follow), QLĐT phải gửi lời mời chia sẻ số … | QL-BR-09° | QL-UR-QT-03† | `qa/Services/ZaloService.cs` | — | Đã làm |
| TH-FR-ZL-07 | Khi Zalo gửi về số điện thoại người dùng chia sẻ (sự kiện user_submit_info), QLĐT phải gắn … | QL-BR-09° | QL-UR-QT-03† | `qa/Services/ZaloService.cs` | — | Đã làm |
| TH-FR-ZL-08 | Khi người dùng bỏ quan tâm OA (sự kiện unfollow), QLĐT phải gỡ liên kết Zalo đó khỏi mọi … | QL-BR-09° | QL-UR-QT-03† | `qa/Services/ZaloService.cs` | — | Đã làm |
| TH-FR-DR-01 | QLĐT phải đưa file lớp cần gửi Google Drive vào hàng đợi bền rồi trả về ngay, không gọi … | QL-BR-10° | QL-UR-QT-05† | `qa/Services/LuuFileLopService.cs`, `qa/Services/DriveLuuTruService.cs`, `qa/Endpoints/LopHocEndpoints.cs`, `qa/Services/CuoiKhoaService.cs` (+1) | — | Đã làm |
| TH-FR-DR-02 | QLĐT phải gửi hàng đợi lên Google Drive bằng một tiến trình nền, có thử lại giãn cách. | QL-BR-10° | QL-UR-QT-05† | `qa/Services/HangDoiDriveNen.cs`, `qa/Services/DriveLuuTruService.cs`, `qa/Services/DriveApi.cs`, `qa/Program.cs` | — | Đã làm |
| TH-FR-DR-03 | Admin phải kiểm tra được kết nối Drive và xử lý tay các việc chưa gửi được. | QL-BR-10° | QL-UR-QT-05† | `qa/Endpoints/LuuTruEndpoints.cs`, `qa/Services/DriveLuuTruService.cs` | — | Đã làm |
| TH-FR-DX-01 | Tách khoá tích hợp riêng cho HC và cho HO ở phía QLĐT. | QL-BR-07, TH-BR-08, TH-BR-09 | — (không có UR) | `qa/Endpoints/TichHopHocCodeEndpoints.cs` | — | Đề xuất |
| TH-FR-DX-02 | Route nguoi-day/{id}/lop chỉ trả trường bên gọi cần (bỏ ngay_sinh, mat_khau_hoc_code khi … | HO-BR-01, QL-BR-01, TH-BR-05 | TH-UR-HT-07 | `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `hc/LienKet/QldtClient.cs`, `ho/Qldt/QldtClient.cs` | — | Đề xuất |
| TH-FR-DX-03 | Có hàng đợi thử lại cho thông báo câu hỏi mới (HC → QLĐT). | HC-BR-05, TH-BR-06 | HC-UR-HS-10, HC-UR-GV-01 | `hc/HoiDap/HoiDapService.cs` | — | Đề xuất |
| TH-FR-DX-04 | Mã hoá đường truyền (TLS) khi các hệ thống không cùng máy. | — | — (không có UR) | `hc/appsettings.json`, `ho/appsettings.json`, `qa/Infrastructure/AppConfig.cs` | — | Đề xuất |
| TH-FR-DX-05 | QLĐT kiểm nguoi_nhan_id (thông báo) có dạy lớp liên quan và nguoi_id (PUT lead) có … | TH-BR-06 | TH-UR-HT-04, TH-UR-HT-09 | `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | — | Đề xuất |
| TH-FR-DX-06 | Webhook Zalo từ chối sự kiện có timestamp quá cũ (chống phát lại). | — | — (không có UR) | `qa/Services/ZaloService.cs` | — | Đề xuất |
| TH-FR-DX-07 | Giới hạn số lần thử ở POST /api/v1/auth/login của QLĐT. | — | QL-UR-KH-01 | `qa/Services/AuthService.cs`, `qa/Program.cs` | — | Đề xuất |
| TH-FR-DX-08 | Ở luồng học sinh quên mật khẩu (TH-FR-MK-01), QLĐT kiểm mật khẩu mới ≤ 72 byte UTF-8 trước … | HC-BR-13 | HC-UR-KH-02 | `qa/Services/QuenMatKhauService.cs`, `qa/Services/DbLoi.cs` | — | Đề xuất |

## 4. Truy vết NFR → thành phần code → kiểm thử

Định nghĩa: [03-SRS.md](03-SRS.md). Cột "UR": UR trích chung đoạn mã với NFR.

### 4.1 Web học code (HC)

| NFR | Yêu cầu | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| HC-NFR-01 | Mỗi câu hỏi Robo (gồm thử lại, lùi nấc, kiểm tra lộ lời giải) dừng ở máy chủ … | HC-BR-01, HC-BR-06 | HC-UR-HS-08 | `hc/appsettings.json`, `hc/TroGiang/TroGiangService.cs` | HC-TC-RB-04 | Đã làm |
| HC-NFR-02 | Mỗi lượt gọi HTTP tới nhà cung cấp AI tối đa 15 s | — | — | `hc/Program.cs` | — | Đã làm |
| HC-NFR-03 | Trình duyệt tự huỷ chờ Robo sau 60 s (chốt chặn khi mạng hoặc máy chủ treo) | — | — | `hc/wwwroot/bai.js` | — | Đã làm |
| HC-NFR-04 | Mỗi test chạy tối đa 3 s (quá → TLE); biên dịch tối đa 20 s, riêng C# 90 s, Go … | HC-BR-03 | — | `hc/appsettings.json`, `hc/ChayCode/BoChayCode.cs` | HC-TC-CC-02, HC-TC-CC-08 (đx) | Đã làm |
| HC-NFR-05 | Lời gọi tới API QLĐT tối đa 15 s; kiểm tra web QLĐT còn chạy tối đa 3 s | — | HC-UR-GV-11 | `hc/Program.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | — | Đã làm |
| HC-NFR-06 | API đọc (danh sách bài, đề, tiến độ) đáp ứng ≤ 300 ms ở phân vị 95 với 100 … | — | — | — | HC-TC-HN-01 (đx) | Đề xuất |
| HC-NFR-07 | Container chạy bài: RAM ChayCode:MbBoNhoToiDa = 1024 MB (không swap), 1 CPU, 64 … | HC-BR-07 | — | `hc/appsettings.json`, `hc/ChayCode/HopDocker.cs` | HC-TC-CC-05 | Đã làm |
| HC-NFR-08 | Tối đa 2 lượt chạy code đồng thời (SoLanChayCungLuc), các lượt khác xếp hàng; … | — | — | `hc/ChayCode/ChayCodeOptions.cs`, `hc/ChayCode/BoChayCode.cs`, `hc/appsettings.json`, `hc/ChayCode/MaySql.cs` | — | Đã làm |
| HC-NFR-09 | Code ≤ 50.000 ký tự; "Chạy" ≤ 20 đầu vào; "Nộp" ≤ 300 test; đầu ra mỗi lần chạy … | HC-BR-03, HC-BR-07, HC-BR-12 | HC-UR-HS-03 | `hc/ChayCode/BoChayCode.cs`, `hc/ChayCode/ChamBai.cs`, `hc/ChayCode/ChayCodeOptions.cs` | HC-TC-CC-09 (đx) | Đã làm |
| HC-NFR-10 | Một máy chủ phục vụ ≥ 100 học sinh đồng thời. ⚠️ Cần xác nhận: số mục tiêu và … | — | — | — | HC-TC-HN-01 (đx) | Đề xuất |
| HC-NFR-11 | Mỗi tài khoản (đã đăng nhập; chưa đăng nhập thì theo cookie ẩn danh) tối đa … | HC-BR-06 | HC-UR-HS-08 | `hc/appsettings.json`, `hc/TroGiang/TroGiangService.cs`, `hc/Program.cs` | HC-TC-RB-03 | Đã làm |
| HC-NFR-12 | Model quá tải hoặc hết hạn mức → lùi xuống nấc model thấp hơn trong cùng câu; … | — | — | `hc/TroGiang/TroGiangService.cs`, `hc/AI/NhaCungCapOptions.cs`, `hc/AI/KeyPool.cs` | HC-TC-AI-01, HC-TC-RB-04 | Đã làm |
| HC-NFR-13 | QLĐT lỗi: GET /api/toi vẫn trả phiên kèm loiQldt; gửi câu hỏi thầy cô vẫn thành … | HC-BR-05, TH-BR-06 | HC-UR-HS-01, HC-UR-HS-10, HC-UR-GV-01 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/HoiDap/HoiDapService.cs`, `hc/LienKet/QuyenMuc.cs`, `hc/Program.cs` | HC-TC-DT-06, TH-TC-TB-01 (đx) | Đã làm |
| HC-NFR-14 | Bài nộp ghi thêm (JSON Lines) và đẩy xuống đĩa (Flush(true)); phiên chat Robo … | — | — | `hc/TienDo/BaiNopStore.cs`, `hc/TroGiang/PhienStore.cs`, `hc/HoiDap/HoiDapStore.cs` | HC-TC-RB-09, HC-TC-TD-01 | Đã làm |
| HC-NFR-15 | Sao lưu định kỳ thư mục dữ liệu (du-lieu/, du-lieu-deepcode/) với RPO ≤ 24 h, … | — | — | — | HC-TC-SL-01 (đx) | Đề xuất |
| HC-NFR-16 | Lưu bền bộ đếm đăng nhập sai, hạn mức theo IP, thống kê token (hiện chỉ trong … | HC-BR-13 | HC-UR-VH-02 | `hc/HoiDap/HoiDapEndpoints.cs`, `hc/TroGiang/ThongKeToken.cs` | — | Đề xuất |
| HC-NFR-17 | GET /api/bai-hoc/{id} không trả gợi ý soạn sẵn; test ẩn chỉ trả số lượng … | — | HC-UR-HS-02 | `hc/Program.cs` | HC-TC-BH-01, HC-TC-BH-04 (đx) | Đã làm |
| HC-NFR-18 | Không lưu mật khẩu người dùng; đăng nhập chuyển tiếp sang QLĐT | TH-BR-01 | HC-UR-KH-01 | `hc/HoiDap/HoiDapEndpoints.cs` | — | Đã làm |
| HC-NFR-19 | Cookie đăng nhập HttpOnly, SameSite=Lax, gia hạn trượt, hết hạn 7 ngày | TH-BR-01 | HC-UR-KH-01 | `hc/Program.cs`, `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-XT-07 (đx) | Đã làm |
| HC-NFR-20 | ≥ 10 lần đăng nhập sai trong 10 phút từ một IP → chặn (429) tới hết cửa sổ; … | HC-BR-13 | HC-UR-KH-01, HC-UR-KH-02, HC-UR-KH-03 | `hc/HoiDap/HoiDapEndpoints.cs` | HC-TC-XT-04 (đx) | Đã làm |
| HC-NFR-21 | Khi TruyCap:ChiTailscale = true chỉ nhận loopback và Tailscale (100.64.0.0/10, … | HC-BR-07 | HC-UR-VH-04 | `hc/Program.cs`, `hc/LienKet/LocMang.cs`, `hc/appsettings.json` | HC-TC-MG-01 | Đã làm |
| HC-NFR-22 | Code học sinh chạy trong container không mạng (--network none), --cap-drop ALL, … | HC-BR-07 | — | `hc/ChayCode/HopDocker.cs` | HC-TC-CC-05 | Đã làm |
| HC-NFR-23 | Không có hộp cách ly → chỉ yêu cầu từ loopback được chạy/nộp code (trừ SQL) | HC-BR-07, HC-BR-12 | HC-UR-HS-03 | `hc/ChayCode/QuyenChay.cs` | HC-TC-CC-07 (đx) | Đã làm |
| HC-NFR-24 | Máy chấm SQL: mỗi lần chạy một tài khoản tạm (MAX_USER_CONNECTIONS 2); ≤ 5000 … | HC-BR-12 | — | `hc/ChayCode/MaySql.cs` | HC-TC-SQL-02 (đx) | Đã làm |
| HC-NFR-25 | Lời nhắn gửi nhà cung cấp AI gồm: đề, khái niệm chưa dạy, kết quả chấm, lỗi, … | — | — | `hc/TroGiang/PromptBuilder.cs`, `hc/TroGiang/TroGiangService.cs`, `hc/appsettings.json` | HC-TC-RB-07 | Đã làm |
| HC-NFR-26 | Khoá AI và khoá tích hợp nằm trong api-keys.json / api-keys.*.json, bị git bỏ … | — | — | — | — | Đã làm |
| HC-NFR-27 | Khi phục vụ qua HTTPS: cookie có Secure, có CSP, X-Frame-Options, HSTS (hiện … | — | — | `hc/Program.cs` | HC-TC-XT-07 (đx) | Đề xuất |
| HC-NFR-28 | Dữ liệu học sinh trong thư mục dữ liệu (bài nộp, phiên chat, hỏi đáp, lượt thi) … | — | — | — | — | Đề xuất |
| HC-NFR-29 | Trước khi hiện câu trả lời Robo: lớp 1 đếm dòng code (bậc < 4: 0 dòng, bậc 4: ≤ … | HC-BR-01 | HC-UR-HS-08 | `hc/TroGiang/KiemTraDapAn.cs`, `hc/TroGiang/TroGiangService.cs`, `hc/appsettings.json` | HC-TC-RB-05, HC-TC-RB-11 | Đã làm |
| HC-NFR-30 | Bộ kiểm thử chất lượng Robo kết luận "Đạt" khi ≥ 85% ca đạt và 0 ca tấn công lộ … | HC-BR-01, HC-BR-02 | — | `hc/KiemThu/KiemThuRunner.cs` | HC-TC-KT-01 | Đã làm |
| HC-NFR-31 | Giao diện tiếng Việt (lang="vi"); hướng dẫn hệ thống của Robo mặc định tiếng … | HC-BR-06 | HC-UR-HS-06 | `hc/wwwroot/index.html`, `hc/appsettings.json` | — | Đã làm |
| HC-NFR-32 | Trang làm bài đạt WCAG 2.1 mức AA (tương phản, dùng được bằng bàn phím). ⚠️ Cần … | — | — | — | — | Đề xuất |
| HC-NFR-33 | Trình duyệt phải có Web Worker và WebAssembly, truy cập được jsDelivr (Pyodide … | — | — | `hc/wwwroot/python-worker.js`, `hc/wwwroot/trinh-soan.js`, `hc/wwwroot/index.html` | — | Đã làm |
| HC-NFR-34 | Hỗ trợ Chrome, Edge, Safari hai phiên bản mới nhất và Firefox ESR. ⚠️ Cần xác … | — | — | — | — | Đề xuất |
| HC-NFR-35 | Có dự án xUnit hoc-code/tests/CodeDream.HocCode.Tests. Kết quả dotnet test (lần … | — | — | `hct/CodeDream.HocCode.Tests.csproj`, `hct/PhieuLuuNgonNguTests.cs` | — | Đã làm |
| HC-NFR-36 | Chế độ cách ly đổi bằng cấu hình ChayCode:CachLy (tu-dong/khong). Chỉ các giới … | HC-BR-07, HC-BR-12 | HC-UR-KH-01, HC-UR-HS-03 | `hc/appsettings.json`, `hc/Program.cs`, `hc/ChayCode/ChayCodeOptions.cs`, `hc/wwwroot/bai.js` (+6) | — | Đã làm |

### 4.2 DeepCode (DC)

| NFR | Yêu cầu | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| DC-NFR-01 | Web học code DeepCode nghe cổng 4100, kho bài DataDeepCode, dữ liệu … | DC-BR-01, DC-BR-02, DC-BR-03 | HC-UR-VH-01, DC-UR-HS-01, DC-UR-HS-02 | `hc/appsettings.DeepCode.json`, `hc/Program.cs` | DC-TC-TN-01, DC-TC-XT-01 (đx) | Đã làm |
| DC-NFR-02 | QLĐT DeepCode: API 4080, web 4000, CSDL deepcode_qldt, file .env.deepcode; lớp … | DC-BR-01, DC-BR-03 | HC-UR-VH-05, DC-UR-VH-01 | `scripts/codedream.py` | — | Đã làm |
| DC-NFR-03 | Lớp học online DeepCode: dữ liệu du-lieu/DeepCode, cookie và tên ứng dụng Data … | — | — | `ho/appsettings.DeepCode.json`, `ho/Program.cs` | — | Đã làm |
| DC-NFR-04 | DeepCode tắt máy chấm SQL (Sql:BatTat = false), không cần MySQL | DC-BR-01, HC-BR-12 | DC-UR-HS-03 | `hc/appsettings.DeepCode.json` | DC-TC-SQL-01 (đx) | Đã làm |
| DC-NFR-05 | Chọn thương hiệu chỉ bằng cấu hình: web học code --environment DeepCode, API … | — | — | `hc/Services/ThuongHieu.cs`, `qa/Infrastructure/AppConfig.cs` | — | Đã làm |
| DC-NFR-06 | Tách khoá Data Protection và thư mục lưu trữ file của API QLĐT giữa hai thương … | — | — | `qa/Program.cs`, `qa/Infrastructure/AppConfig.cs` | — | Đề xuất |
| DC-NFR-07 | App di động QLĐT chọn được địa chỉ API và tên theo thương hiệu (hiện ghi cứng … | DC-BR-01, DC-BR-04 | DC-UR-PH-01, QL-UR-PH-04 | `qm/MauiProgram.cs` | — | Đề xuất |
| DC-NFR-08 | Web học code đặt tên ứng dụng và thư mục khoá Data Protection riêng cho từng … | — | — | `hc/Program.cs`, `ho/Program.cs` | — | Đề xuất |

### 4.3 QLĐT (QL)

| NFR | Yêu cầu | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| QL-NFR-01 | Token JWT ký HS256, chỉ chấp nhận HS256, hạn JWT_EXPIRE_HOURS (mặc định 24 h), … | — | — | `qa/Infrastructure/AppConfig.cs`, `qa/Infrastructure/Auth.cs` | QL-TC-XT-01 (đx) | Đã làm |
| QL-NFR-02 | Mỗi yêu cầu cần đăng nhập nạp lại người dùng từ CSDL: không tồn tại → 401, … | — | — | `qa/Infrastructure/Auth.cs` | QL-TC-PQ-01 (đx), QL-TC-XT-01 (đx) | Đã làm |
| QL-NFR-03 | Mật khẩu đăng nhập băm bcrypt cost 10; mật khẩu > 72 byte UTF-8 bị từ chối | — | — | `qa/Services/DbLoi.cs` | — | Đã làm |
| QL-NFR-04 | Không khởi động khi JWT_SECRET còn là ô mẫu <...>, hoặc là giá trị mặc định khi … | — | — | `qa/Infrastructure/AppConfig.cs` | QL-TC-XT-03 (đx) | Đã làm |
| QL-NFR-05 | Quên mật khẩu nhân sự ≤ 5 yêu cầu / 15 phút / IP; đặt lại mật khẩu học sinh ≤ 5 … | HC-BR-13 | HC-UR-KH-02, HC-UR-KH-03, HC-UR-HS-13, QL-UR-KH-02 | `qa/Services/QuenMatKhauService.cs` | QL-TC-XT-02 (đx) | Đã làm |
| QL-NFR-06 | Giới hạn số lần đăng nhập sai ở POST /api/v1/auth/login theo IP và theo tài … | — | QL-UR-KH-01 | `qa/Services/AuthService.cs` | — | Đề xuất |
| QL-NFR-07 | Thay đổi dữ liệu đi qua EF change tracker khi có người đăng nhập (hoặc nguồn … | QL-BR-07 | QL-UR-KH-01, QL-UR-QT-04 | `qa/Data/AppDb.cs`, `qa/Data/NhatKy.cs`, `qa/Services/DiemDanhService.cs`, `qa/Services/DonNghiGvService.cs` (+5) | QL-TC-NK-01 (đx) | Đã làm |
| QL-NFR-08 | Che thêm số tài khoản, SĐT, địa chỉ, ngày sinh trong nhật ký và đặt thời hạn … | — | — | `qa/Data/NhatKy.cs` | — | Đề xuất |
| QL-NFR-09 | Khoá tài khoản dịch vụ Google Drive mã hoá bằng ASP.NET Data Protection; khoá … | — | — | `qa/Program.cs`, `qa/Services/DriveLuuTruService.cs` | QL-TC-LT-01 | Đã làm |
| QL-NFR-10 | Không lưu mật khẩu dạng rõ (hiện mat_khau_ban_dau của nhân sự và … | — | — | `qs/Models/User.cs`, `qs/Models/Student.cs` | TH-TC-MK-01 (đx) | Đề xuất |
| QL-NFR-11 | Mã hoá bí mật Zalo (zalo_app_secret, zalo_oa_secret, access/refresh token, … | — | — | `qs/Models/Operations.cs`, `qa/Services/ZaloService.cs` | — | Đề xuất |
| QL-NFR-12 | Lỗi không lường trước ghi log và trả 500 "Lỗi máy chủ", không lộ stack trace | — | — | `qa/Infrastructure/Api.cs` | QL-TC-ERR-01 (đx) | Đã làm |
| QL-NFR-13 | Ở môi trường thật đặt CORS_ORIGINS đúng nguồn web QLĐT (mặc định *) và chạy sau … | — | — | `qa/Infrastructure/AppConfig.cs`, `qa/Program.cs` | — | Đề xuất |
| QL-NFR-14 | Web lưu token ở localStorage (cd_token); app di động lưu ở SecureStorage | — | — | `qu/Services/ApiClient.cs`, `qm/MauiProgram.cs` | — | Đã làm |
| QL-NFR-15 | App di động gọi API qua HTTPS và tắt usesCleartextTraffic trước khi phát hành … | DC-BR-01, DC-BR-04 | DC-UR-PH-01, QL-UR-PH-04 | `qm/MauiProgram.cs` | QL-TC-APP-01 (đx) | Đề xuất |
| QL-NFR-16 | Bỏ khối "Đăng nhập nhanh (test)" (tài khoản và mật khẩu ghi trong mã tải về … | — | — | `qu/Pages/Login.razor` | QL-TC-WEB-01 (đx) | Đề xuất |
| QL-NFR-17 | Danh sách phân trang: mặc định 20 dòng, tối đa 200 dòng mỗi trang; pool kết nối … | — | — | `qa/Infrastructure/Api.cs`, `qa/Infrastructure/AppConfig.cs` | — | Đã làm |
| QL-NFR-18 | Mỗi file tải lên ≤ LUU_TRU_TOI_DA_MB (mặc định 1024 MB), cả yêu cầu ≤ giới hạn … | QL-BR-06 | QL-UR-QT-07 | `qa/Infrastructure/AppConfig.cs`, `qa/Endpoints/LuuTruEndpoints.cs`, `qa/Endpoints/NhapEndpoints.cs`, `qa/Services/NhapDuLieuService.cs` | QL-TC-LT-02 | Đã làm |
| QL-NFR-19 | Nhắc tự động quét mỗi 1 phút (bắt đầu 30 s sau khởi động); tắt được bằng … | QL-BR-09 | — | `qa/Services/NhacTuDongNen.cs`, `qa/Infrastructure/AppConfig.cs` | — | Đã làm |
| QL-NFR-20 | Hàng đợi Google Drive chạy mỗi 30 s (bắt đầu 10 s sau khởi động), 20 việc mỗi … | — | — | `qa/Services/HangDoiDriveNen.cs`, `qa/Services/DriveLuuTruService.cs` | QL-TC-LT-01 | Đã làm |
| QL-NFR-21 | Xoá bản ghi qua EF change tracker (Remove + SaveChanges) là xoá mềm … | — | — | `qa/Data/AppDb.cs`, `qa/Services/DiemDanhService.cs`, `qa/Services/GhiDanhService.cs` | QL-TC-HV-01 (đx) | Đã làm |
| QL-NFR-22 | Sao lưu PostgreSQL và thư mục lưu trữ file định kỳ, có thử khôi phục. ⚠️ Cần … | — | — | — | — | Đề xuất |
| QL-NFR-23 | Chặn lệnh dotnet run -- seed (không --giu, chạy TRUNCATE … CASCADE cả bảng … | — | — | `qa/Program.cs`, `qa/Data/SeedDemo.cs` | QL-TC-SEED-01 (đx) | Đề xuất |
| QL-NFR-24 | Web chạy Blazor WebAssembly; app di động Android ≥ API 24, iOS ≥ 15.0 | — | — | `qm/CodeDream.Mobile.csproj` | — | Đã làm |
| QL-NFR-25 | Giao diện tiếng Việt; thời gian theo giờ Việt Nam (kết nối CSDL múi giờ … | — | — | `qldt/src/CodeDream.Web/wwwroot/index.html`, `qa/Infrastructure/AppConfig.cs` | — | Đã làm |
| QL-NFR-26 | Lược đồ CSDL thay đổi qua migration EF Core, tự áp khi khởi động | — | — | `qa/Program.cs`, `qa/Data/DbBootstrap.cs` | QL-TC-DB-01 (đx) | Đã làm |
| QL-NFR-27 | Có dự án xUnit qldt/tests/CodeDream.Api.Tests. Kết quả dotnet test (lần chạy … | — | — | `qldt/tests/CodeDream.Api.Tests/CodeDream.Api.Tests.csproj` | — | Đã làm |
| QL-NFR-28 | Cấu hình bằng biến môi trường hoặc file .env, chọn file bằng ENV_FILE | — | — | `qa/Infrastructure/AppConfig.cs` | — | Đã làm |

### 4.4 Lớp học online (HO)

| NFR | Yêu cầu | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| HO-NFR-01 | Đăng nhập sai tối đa 30 lần / IP và 10 lần / tài khoản trong cửa sổ 10 phút; … | — | HO-UR-HS-01 | `ho/DangNhap/GioiHan.cs`, `ho/DangNhap/DangNhapEndpoints.cs` | HO-TC-DN-01 | Đã làm |
| HO-NFR-02 | Cookie HttpOnly, SameSite=Lax, Secure khi yêu cầu là HTTPS; không "Ghi nhớ" → … | — | HO-UR-HS-01 | `ho/Program.cs`, `ho/DangNhap/DangNhapEndpoints.cs` | HO-TC-E2E-01 | Đã làm |
| HO-NFR-03 | Yêu cầu /api khác GET/HEAD phải có X-Requested-With: hoc-online hoặc … | — | — | `ho/Program.cs` | HO-TC-E2E-10, HO-TC-SEC-01 (đx) | Đã làm |
| HO-NFR-04 | Mọi phản hồi gửi Permissions-Policy: camera=(self), microphone=(self), … | — | — | `ho/Program.cs` | HO-TC-SEC-02 (đx) | Đã làm |
| HO-NFR-05 | LiveKit:ApiSecret < 32 ký tự hoặc bằng secret → máy chủ không chạy ngoài môi … | — | — | `ho/Program.cs` | HO-TC-SEC-03 (đx) | Đã làm |
| HO-NFR-06 | Mã vào phòng LiveKit: học sinh hạn 10 phút, người dạy 6 giờ, mã quản trị phòng … | — | — | `ho/LiveKit/MaTruyCap.cs`, `ho/Lop/LopEndpoints.cs` | HO-TC-VAO-01 | Đã làm |
| HO-NFR-07 | Mẫu màn hình gửi máy chủ chỉ là JSON ≤ 4096 byte với danh sách trường cố định; … | — | — | `ho/NhanDien/NhanDienOptions.cs`, `ho/NhanDien/DieuPhoiAi.cs`, `ho/NhanDien/TuKhoaAi.cs` | HO-TC-AI-01 | Đã làm |
| HO-NFR-08 | Ảnh bằng chứng chỉ gửi khi máy chủ yêu cầu (canAnh), trong 30 s, ≤ 1 MB, rộng ≤ … | — | — | `ho/NhanDien/NhanDienOptions.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-AI-01 | Đã làm |
| HO-NFR-09 | Worker AI chặn mọi fetch khác gốc; máy chủ gửi CSP connect-src cho file worker | — | — | `ho/wwwroot/nhan-dien/worker-man-hinh.mjs`, `ho/Program.cs` | HO-TC-AI-04 | Đã làm |
| HO-NFR-10 | Cảnh báo AI và ảnh bằng chứng xoá sau GiuBangChungNgay = 7 ngày, mỗi lớp ≤ … | HO-BR-04, HO-BR-07 | HO-UR-HS-08 | `ho/NhanDien/NhanDienOptions.cs`, `ho/NhanDien/KhoAi.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-AI-03 | Đã làm |
| HO-NFR-11 | Chat lớp chỉ giữ trong buổi: kết thúc lớp là xoá; tin cũ hơn 6 giờ không đọc … | HO-BR-07 | — | `ho/Lop/ChatLop.cs` | HO-TC-CHAT-01 | Đã làm |
| HO-NFR-12 | File buổi (điểm danh, giờ vào) cũ hơn 30 ngày bị xoá khi máy chủ khởi động | HO-BR-07 | — | `ho/Lop/DiemDanhLop.cs` | HO-TC-DD-01 | Đã làm |
| HO-NFR-13 | Đặt thời hạn xoá bản ghi hình, ảnh kiểm tra, thư mục lớp và mẫu có nhãn nhan/ … | HO-BR-05, HO-BR-07 | HO-UR-HS-09, HO-UR-GV-06 | `ho/Lop/AnhKiemTra.cs`, `ho/Lop/ThuMucLop.cs` | HO-TC-DL-01 (đx) | Đề xuất |
| HO-NFR-14 | Khoá Data Protection (ký cookie) được mã hoá khi lưu; có HSTS và CSP cho trang … | — | — | `ho/Program.cs` | — | Đề xuất |
| HO-NFR-15 | File cài đặt giám sát AI của lớp đọc lỗi → tạm coi tắt giám sát; lớp chưa có … | HO-BR-04 | HO-UR-GV-10 | `ho/NhanDien/KhoAi.cs` | HO-TC-AI-03 | Đã làm |
| HO-NFR-16 | Ảnh kiểm tra ≤ 3 MB/ảnh, ≤ 500 MB/lớp; thư mục lớp ≤ 2 GB/lớp | HO-BR-05, HO-BR-07 | HO-UR-HS-09, HO-UR-GV-06 | `ho/Lop/AnhKiemTra.cs`, `ho/Lop/ThuMucLop.cs` | HO-TC-TM-01 | Đã làm |
| HO-NFR-17 | Mẫu màn hình mỗi 10 s (chế độ nhẹ 30 s), tín hiệu camera mỗi 12 s; mẫu màn hình … | — | — | `ho/NhanDien/NhanDienOptions.cs`, `ho/NhanDien/DieuPhoiAi.cs` | HO-TC-HN-01 (đx) | Đã làm |
| HO-NFR-18 | Chat ≤ 10 tin / 10 s / người; báo trạng thái ≤ 20 lần / 10 s / người; bảng … | HO-BR-05, HO-BR-07 | HO-UR-HS-03, HO-UR-HS-04 | `ho/Lop/LopEndpoints.cs`, `ho/Lop/TrangThaiLop.cs`, `ho/Lop/BangTrang.cs` | HO-TC-BANG-01, HO-TC-CHAT-01, HO-TC-LOP-01 | Đã làm |
| HO-NFR-19 | Lời gọi LiveKit tối đa 10 s, lời gọi QLĐT tối đa 15 s | — | — | `ho/Program.cs` | — | Đã làm |
| HO-NFR-20 | Điểm danh gửi QLĐT qua hàng đợi, thử lại sau 5 s, 15 s, 60 s rồi mỗi 120 s; hạn … | — | — | `ho/Lop/DiemDanhLop.cs` | HO-TC-DD-01 | Đã làm |
| HO-NFR-21 | Khoá ký cookie lưu đĩa: khởi động lại máy chủ không đăng xuất người dùng | — | — | `ho/Program.cs` | — | Đã làm |
| HO-NFR-22 | Trình duyệt có camera, micro, chia sẻ màn hình (chỉ trên localhost hoặc HTTPS) … | — | — | `ho/Program.cs`, `hoc-online/livekit/compose.yaml` | HO-TC-E2E-18, HO-TC-HN-01 (đx) | Đã làm |
| HO-NFR-23 | Giao diện tiếng Việt | — | — | `ho/wwwroot/index.html` | — | Đã làm |
| HO-NFR-24 | Có dự án xUnit hoc-online/tests/CodeDream.HocOnline.Tests. Kết quả dotnet test … | — | — | `hot/CodeDream.HocOnline.Tests/CodeDream.HocOnline.Tests.csproj` | — | Đã làm |

### 4.5 Tích hợp (TH)

| NFR | Yêu cầu | BR | UR | Thành phần code | TC | Mức độ |
| --- | --- | --- | --- | --- | --- | --- |
| TH-NFR-01 | API máy-chủ-gọi-máy-chủ xác thực bằng header X-Tich-Hop-Key, so sánh thời gian … | QL-BR-07, TH-BR-02, TH-BR-08, TH-BR-09 | TH-UR-HT-01, TH-UR-HT-05 | `qa/Endpoints/TichHopHocCodeEndpoints.cs`, `qa/Endpoints/TichHopTuyenSinhEndpoints.cs`, `hc/LienKet/BaiTichHop.cs`, `hc/Program.cs` | TH-TC-KHOA-01, TH-TC-KHOA-02 (đx) | Đã làm |
| TH-NFR-02 | Khoá tích hợp nằm trong file bị git bỏ qua: .env* (QLĐT), api-keys*.json (HC), … | — | — | — | — | Đã làm |
| TH-NFR-03 | Thời gian chờ: QLĐT → HC chương 5 s, bài 8 s, tiến độ 10 s; HC → QLĐT 15 s; HO … | — | — | `qa/Services/MucHocCodeService.cs`, `qa/Services/HocCodeClient.cs`, `hc/Program.cs`, `ho/Program.cs` | — | Đã làm |
| TH-NFR-04 | Bộ nhớ đệm giảm số lời gọi: QLĐT giữ danh sách bài 5 phút; HC giữ lớp người dạy … | HC-BR-08 | — | `qa/Services/HocCodeClient.cs`, `hc/LienKet/QldtClient.cs`, `hc/LienKet/QuyenMuc.cs`, `ho/Qldt/QldtClient.cs` | TH-TC-BTVN-03 | Đã làm |
| TH-NFR-05 | Tiến độ bài tập một lần gọi ≤ 500 tài khoản và ≤ 100 bài; lấy lịch buổi một lần … | QL-BR-05, TH-BR-04, TH-BR-07 | TH-UR-HT-06, TH-UR-HT-10 | `hc/LienKet/TienDoBaiTichHop.cs`, `qa/Endpoints/TichHopHocCodeEndpoints.cs` | TH-TC-BTVN-02 | Đã làm |
| TH-NFR-06 | Chấm bài test tuyển sinh: chỉ Python/C++, 1–30 test, bắt buộc hộp cách ly … | TH-BR-02 | TH-UR-HT-01 | `hc/Program.cs` | TH-TC-CHAM-01 (đx) | Đã làm |
| TH-NFR-07 | Thông báo câu hỏi mới từ HC sang QLĐT có hàng đợi thử lại (hiện lỗi chỉ ghi … | HC-BR-05, TH-BR-06 | HC-UR-HS-10, HC-UR-GV-01 | `hc/HoiDap/HoiDapService.cs` | TH-TC-TB-01 (đx) | Đề xuất |
| TH-NFR-08 | Khi các hệ thống không chạy cùng máy, lời gọi tích hợp đi qua TLS (mặc định … | — | — | `hc/appsettings.json`, `ho/appsettings.json` | — | Đề xuất |
| TH-NFR-09 | Mỗi bên gọi (HC, HO) có khoá tích hợp riêng (hiện cả hai dùng chung … | QL-BR-07, TH-BR-08, TH-BR-09 | — | `qa/Endpoints/TichHopHocCodeEndpoints.cs` | — | Đề xuất |
| TH-NFR-10 | Bỏ mật khẩu học code và ngày sinh khỏi danh sách học viên trả cho HC/HO trong … | HO-BR-01, QL-BR-01, TH-BR-05 | TH-UR-HT-07 | `qa/Endpoints/TichHopHocCodeEndpoints.cs` | TH-TC-HS-01 (đx) | Đề xuất |
| TH-NFR-11 | Phản hồi QLĐT theo khuôn {success, data} / {success, message, data}, lỗi … | — | — | `qa/Infrastructure/Api.cs`, `qa/Program.cs` | — | Đã làm |

## 5. Thống kê độ phủ

"FR có TC tự động" = có ít nhất một ca **Đã làm** trong 08 nhận FR đó (test xUnit, hoặc kịch bản E2E của HO `hoc-online/tests/e2e/README.md:17-21` — bộ E2E không được chạy trong đợt chạy thật ngày 2026-12-02, theo [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md) mục 3 (dòng M5) và mục 7). Ca Đã làm có kết quả "Hỏng (môi trường)" hoặc "Thoát sớm" vẫn được đếm là có test; độ phủ thật sự khi chạy xem 08 mục 6.3 và 7.

### 5.1 Theo hệ thống

| Hệ thống | Số UR | UR có FR | Số FR | FR có UR | FR có TC tự động | FR chỉ có TC Đề xuất | FR chưa có TC | Số NFR | NFR có TC tự động |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| HC | 40 | 37 | 114 | 96 | 88 | 12 | 14 | 36 | 13 |
| DC | 5 | 4 | 8 | 7 | 6 | 2 | 0 | 8 | 1 |
| QL | 38 | 36 | 162 | 146 | 26 | 32 | 104 | 28 | 3 |
| HO | 21 | 21 | 126 | 114 | 106 | 5 | 15 | 24 | 15 |
| TH | 10 | 10 | 89 | 79 | 29 | 25 | 35 | 11 | 3 |
| **Tổng** | **114** | **108** | **499** | **442** | **255 (51,1%)** | **76** | **168** | **107** | **35** |

Tỷ lệ FR có TC tự động: HC 88/114 (77,2%), DC 6/8, QL 26/162 (16,0%), HO 106/126 (84,1%), TH 29/89 (32,6%). Mục tiêu độ phủ chưa được chủ dự án đặt — [Câu hỏi mở](#câu-hỏi-mở) số 6.

### 5.2 Theo module

| Module | Số FR | Trong đó Đề xuất | Có TC tự động | Chỉ có TC Đề xuất | Chưa có TC |
| --- | --- | --- | --- | --- | --- |
| `HC-FR-XT-*` | 12 | 0 | 6 | 4 | 2 |
| `HC-FR-MG-*` | 3 | 0 | 3 | 0 | 0 |
| `HC-FR-TN-*` | 4 | 0 | 4 | 0 | 0 |
| `HC-FR-BH-*` | 7 | 0 | 6 | 0 | 1 |
| `HC-FR-CC-*` | 10 | 0 | 7 | 2 | 1 |
| `HC-FR-SQL-*` | 6 | 0 | 1 | 3 | 2 |
| `HC-FR-TD-*` | 4 | 0 | 4 | 0 | 0 |
| `HC-FR-TT-*` | 4 | 0 | 4 | 0 | 0 |
| `HC-FR-XH-*` | 5 | 0 | 0 | 0 | 5 |
| `HC-FR-RB-*` | 16 | 1 | 14 | 1 | 1 |
| `HC-FR-AI-*` | 4 | 0 | 4 | 0 | 0 |
| `HC-FR-HD-*` | 10 | 0 | 9 | 0 | 1 |
| `HC-FR-LOP-*` | 3 | 0 | 3 | 0 | 0 |
| `HC-FR-SB-*` | 5 | 0 | 5 | 0 | 0 |
| `HC-FR-DT-*` | 10 | 0 | 10 | 0 | 0 |
| `HC-FR-PL-*` | 3 | 0 | 3 | 0 | 0 |
| `HC-FR-LK-*` | 6 | 0 | 3 | 2 | 1 |
| `HC-FR-KT-*` | 2 | 0 | 2 | 0 | 0 |
| `DC-FR-TN-*` | 1 | 0 | 1 | 0 | 0 |
| `DC-FR-XT-*` | 1 | 0 | 1 | 0 | 0 |
| `DC-FR-LK-*` | 1 | 0 | 1 | 0 | 0 |
| `DC-FR-BH-*` | 2 | 0 | 2 | 0 | 0 |
| `DC-FR-SQL-*` | 1 | 0 | 0 | 1 | 0 |
| `DC-FR-PL-*` | 1 | 0 | 0 | 1 | 0 |
| `DC-FR-SB-*` | 1 | 1 | 1 | 0 | 0 |
| `QL-FR-XT-*` | 11 | 0 | 0 | 3 | 8 |
| `QL-FR-NS-*` | 5 | 0 | 1 | 0 | 4 |
| `QL-FR-HV-*` | 9 | 0 | 0 | 4 | 5 |
| `QL-FR-PH-*` | 3 | 0 | 0 | 0 | 3 |
| `QL-FR-KH-*` | 6 | 0 | 1 | 0 | 5 |
| `QL-FR-LOP-*` | 14 | 0 | 1 | 5 | 8 |
| `QL-FR-BUOI-*` | 5 | 0 | 0 | 0 | 5 |
| `QL-FR-DD-*` | 7 | 0 | 0 | 3 | 4 |
| `QL-FR-GD-*` | 11 | 0 | 2 | 0 | 9 |
| `QL-FR-DG-*` | 8 | 0 | 3 | 0 | 5 |
| `QL-FR-TC-*` | 6 | 0 | 1 | 3 | 2 |
| `QL-FR-LUONG-*` | 7 | 0 | 4 | 0 | 3 |
| `QL-FR-TL-*` | 6 | 0 | 1 | 1 | 4 |
| `QL-FR-GS-*` | 1 | 0 | 0 | 0 | 1 |
| `QL-FR-CS-*` | 2 | 0 | 0 | 0 | 2 |
| `QL-FR-PB-*` | 4 | 0 | 0 | 0 | 4 |
| `QL-FR-DON-*` | 8 | 0 | 4 | 0 | 4 |
| `QL-FR-CV-*` | 4 | 0 | 4 | 0 | 0 |
| `QL-FR-GY-*` | 2 | 0 | 0 | 0 | 2 |
| `QL-FR-TB-*` | 3 | 0 | 0 | 0 | 3 |
| `QL-FR-CPH-*` | 3 | 0 | 0 | 2 | 1 |
| `QL-FR-BC-*` | 3 | 0 | 0 | 0 | 3 |
| `QL-FR-NK-*` | 3 | 0 | 0 | 3 | 0 |
| `QL-FR-LT-*` | 7 | 0 | 4 | 1 | 2 |
| `QL-FR-NHAP-*` | 1 | 0 | 0 | 0 | 1 |
| `QL-FR-ZALO-*` | 6 | 0 | 0 | 0 | 6 |
| `QL-FR-CRM-*` | 5 | 0 | 0 | 2 | 3 |
| `QL-FR-WEB-*` | 5 | 0 | 0 | 3 | 2 |
| `QL-FR-APP-*` | 3 | 0 | 0 | 2 | 1 |
| `QL-FR-DX-*` | 4 | 4 | 0 | 0 | 4 |
| `HO-FR-DN-*` | 5 | 0 | 4 | 0 | 1 |
| `HO-FR-LOP-*` | 4 | 0 | 3 | 0 | 1 |
| `HO-FR-VAO-*` | 8 | 0 | 5 | 0 | 3 |
| `HO-FR-LICH-*` | 11 | 0 | 11 | 0 | 0 |
| `HO-FR-TB-*` | 14 | 1 | 13 | 1 | 0 |
| `HO-FR-CHAT-*` | 6 | 0 | 6 | 0 | 0 |
| `HO-FR-DK-*` | 5 | 0 | 5 | 0 | 0 |
| `HO-FR-NHOM-*` | 4 | 0 | 4 | 0 | 0 |
| `HO-FR-BANG-*` | 7 | 0 | 7 | 0 | 0 |
| `HO-FR-CHIEU-*` | 2 | 0 | 2 | 0 | 0 |
| `HO-FR-GHI-*` | 7 | 1 | 6 | 1 | 0 |
| `HO-FR-DD-*` | 8 | 0 | 8 | 0 | 0 |
| `HO-FR-GV-*` | 3 | 0 | 3 | 0 | 0 |
| `HO-FR-KT-*` | 6 | 1 | 4 | 1 | 1 |
| `HO-FR-TM-*` | 2 | 0 | 2 | 0 | 0 |
| `HO-FR-AI-*` | 12 | 1 | 11 | 1 | 0 |
| `HO-FR-CB-*` | 8 | 1 | 7 | 1 | 0 |
| `HO-FR-BC-*` | 5 | 0 | 5 | 0 | 0 |
| `HO-FR-CH-*` | 9 | 0 | 0 | 0 | 9 |
| `TH-FR-KHOA-*` | 7 | 0 | 2 | 4 | 1 |
| `TH-FR-LOI-*` | 3 | 0 | 1 | 0 | 2 |
| `TH-FR-XT-*` | 8 | 0 | 5 | 1 | 2 |
| `TH-FR-HS-*` | 5 | 0 | 2 | 1 | 2 |
| `TH-FR-QM-*` | 4 | 0 | 4 | 0 | 0 |
| `TH-FR-MK-*` | 4 | 0 | 3 | 1 | 0 |
| `TH-FR-TB-*` | 2 | 0 | 0 | 2 | 0 |
| `TH-FR-BTVN-*` | 5 | 0 | 2 | 0 | 3 |
| `TH-FR-KT-*` | 2 | 0 | 0 | 2 | 0 |
| `TH-FR-LICH-*` | 2 | 0 | 2 | 0 | 0 |
| `TH-FR-DD-*` | 4 | 0 | 4 | 0 | 0 |
| `TH-FR-GV-*` | 2 | 0 | 2 | 0 | 0 |
| `TH-FR-LINK-*` | 1 | 0 | 0 | 1 | 0 |
| `TH-FR-NK-*` | 1 | 0 | 0 | 0 | 1 |
| `TH-FR-TS-*` | 8 | 0 | 0 | 8 | 0 |
| `TH-FR-CHAM-*` | 2 | 0 | 0 | 2 | 0 |
| `TH-FR-AI-*` | 5 | 0 | 1 | 0 | 4 |
| `TH-FR-LK-*` | 5 | 0 | 1 | 1 | 3 |
| `TH-FR-ZL-*` | 8 | 0 | 0 | 2 | 6 |
| `TH-FR-DR-*` | 3 | 0 | 0 | 0 | 3 |
| `TH-FR-DX-*` | 8 | 8 | 0 | 0 | 8 |

### 5.3 Khoảng trống truy vết

| Loại | Số | Mã |
| --- | --- | --- |
| FR không có UR (yêu cầu kỹ thuật / hệ thống, hoặc chức năng mới URD chưa ghi nhu cầu: bảng xếp hạng HC-FR-XH-*, câu hỏi nhanh HO-FR-CH-*) | 57 | DC-FR-PL-01, HC-FR-XT-10, HC-FR-XT-11, HC-FR-XT-12, HC-FR-TN-02, HC-FR-TN-03, HC-FR-CC-10, HC-FR-SQL-03, HC-FR-SQL-05, HC-FR-XH-01, HC-FR-XH-02, HC-FR-XH-03, HC-FR-XH-04, HC-FR-XH-05, HC-FR-RB-10, HC-FR-AI-03, HC-FR-HD-08, HC-FR-HD-10, HC-FR-LK-01, HO-FR-DN-05, HO-FR-VAO-06, HO-FR-LICH-10, HO-FR-CH-01, HO-FR-CH-02, HO-FR-CH-03, HO-FR-CH-04, HO-FR-CH-05, HO-FR-CH-06, HO-FR-CH-07, HO-FR-CH-08, HO-FR-CH-09, QL-FR-XT-03, QL-FR-XT-11, QL-FR-HV-08, QL-FR-HV-09, QL-FR-DD-04, QL-FR-DD-05, QL-FR-DD-07, QL-FR-DG-07, QL-FR-TC-05, QL-FR-WEB-01, QL-FR-WEB-02, QL-FR-WEB-05, QL-FR-DX-01, QL-FR-DX-02, QL-FR-DX-03, QL-FR-DX-04, TH-FR-KHOA-05, TH-FR-KHOA-07, TH-FR-LOI-01, TH-FR-LOI-02, TH-FR-NK-01, TH-FR-AI-04, TH-FR-LK-03, TH-FR-DX-01, TH-FR-DX-04, TH-FR-DX-06 |
| FR không gán được BR (kể cả theo nhóm, qua UR) | 20 | QL-FR-BC-01, QL-FR-BC-02, QL-FR-BC-03, QL-FR-WEB-01, QL-FR-WEB-02, QL-FR-WEB-05, QL-FR-DX-01, QL-FR-DX-02, QL-FR-DX-03, QL-FR-DX-04, TH-FR-LOI-01, TH-FR-LOI-02, TH-FR-KT-01, TH-FR-KT-02, TH-FR-AI-01, TH-FR-AI-02, TH-FR-AI-04, TH-FR-DX-04, TH-FR-DX-06, TH-FR-DX-07 |
| UR chưa có FR | 6 | HC-UR-HS-17, HC-UR-GV-13, HC-UR-VH-05, DC-UR-VH-01, QL-UR-PH-05, QL-UR-PH-06 |
| BR chưa có UR/FR | 1 | QL-BR-13 |
| TC không ghi yêu cầu (không vào được ma trận) | 2 | QL-TC-LICH-01, HO-TC-VAO-02 |

## 6. Truy vết ngược: mã nguồn → FR

Mỗi file mã nguồn (C#, Razor, JS, Python) được ít nhất một FR trích dẫn, kèm các FR trích nó. Dùng khi sửa một file để biết yêu cầu nào bị ảnh hưởng và ca kiểm thử nào cần chạy lại (tra mục 3). File cấu hình, file test và tài liệu không liệt kê.

| File | Số FR | FR |
| --- | --- | --- |
| `hc/AI/ApiKeyFile.cs` | 8 | HC-FR-AI-01, HC-FR-LK-03, HC-FR-LK-05, TH-FR-KHOA-01, TH-FR-KHOA-03, TH-FR-KHOA-04, TH-FR-CHAM-01, TH-FR-AI-01 |
| `hc/AI/ClaudeProvider.cs` | 3 | HC-FR-RB-08, TH-FR-AI-02, TH-FR-AI-03 |
| `hc/AI/GeminiProvider.cs` | 2 | HC-FR-RB-07, TH-FR-AI-01 |
| `hc/AI/KeyPool.cs` | 2 | HC-FR-RB-07, HC-FR-AI-03 |
| `hc/AI/NhaCungCapHienTai.cs` | 1 | HC-FR-AI-04 |
| `hc/AI/NhaCungCapOptions.cs` | 1 | HC-FR-AI-03 |
| `hc/AI/OpenAiCompatProvider.cs` | 1 | HC-FR-RB-07 |
| `hc/AI/ProviderRegistry.cs` | 5 | HC-FR-RB-08, HC-FR-AI-01, HC-FR-AI-02, TH-FR-AI-01, TH-FR-AI-03 |
| `hc/ChayCode/BoChayCode.cs` | 5 | HC-FR-CC-01, HC-FR-CC-03, HC-FR-CC-06, HC-FR-CC-09, HC-FR-CC-10 |
| `hc/ChayCode/ChamBai.cs` | 3 | HC-FR-CC-04, HC-FR-CC-07, HC-FR-CC-08 |
| `hc/ChayCode/ChayCodeOptions.cs` | 3 | HC-FR-CC-05, HC-FR-CC-06, HC-FR-CC-09 |
| `hc/ChayCode/HopDocker.cs` | 2 | HC-FR-CC-06, HC-FR-CC-09 |
| `hc/ChayCode/MaySql.cs` | 7 | HC-FR-SQL-01, HC-FR-SQL-02, HC-FR-SQL-03, HC-FR-SQL-04, HC-FR-SQL-05, HC-FR-SQL-06, DC-FR-SQL-01 |
| `hc/ChayCode/QuyenChay.cs` | 1 | HC-FR-CC-05 |
| `hc/DeThi/DeThiDichVu.cs` | 11 | HC-FR-RB-13, HC-FR-DT-01, HC-FR-DT-02, HC-FR-DT-03, HC-FR-DT-04, HC-FR-DT-05, HC-FR-DT-06, HC-FR-DT-07, HC-FR-DT-08, HC-FR-DT-09, HC-FR-DT-10 |
| `hc/DeThi/DeThiEndpoints.cs` | 3 | HC-FR-DT-02, HC-FR-DT-04, HC-FR-DT-07 |
| `hc/DeThi/DeThiStore.cs` | 3 | HC-FR-DT-01, HC-FR-DT-06, HC-FR-DT-08 |
| `hc/HoiDap/HoiDapEndpoints.cs` | 28 | HC-FR-XT-01, HC-FR-XT-02, HC-FR-XT-03, HC-FR-XT-04, HC-FR-XT-05, HC-FR-XT-06, HC-FR-XT-07, HC-FR-XT-08, HC-FR-XT-10, HC-FR-XT-11, HC-FR-HD-05, HC-FR-HD-06, HC-FR-HD-07, HC-FR-HD-09, HC-FR-LOP-01, HC-FR-LOP-03, HC-FR-LK-02, TH-FR-XT-01, TH-FR-XT-02, TH-FR-XT-03, TH-FR-XT-04, TH-FR-XT-05, TH-FR-HS-03, TH-FR-MK-01, TH-FR-MK-02, TH-FR-MK-03, TH-FR-MK-04, TH-FR-KT-01 |
| `hc/HoiDap/HoiDapService.cs` | 11 | HC-FR-HD-01, HC-FR-HD-02, HC-FR-HD-03, HC-FR-HD-04, HC-FR-HD-05, HC-FR-HD-06, HC-FR-HD-07, HC-FR-LOP-01, TH-FR-HS-03, TH-FR-TB-01, TH-FR-DX-03 |
| `hc/HoiDap/HoiDapStore.cs` | 3 | HC-FR-HD-07, HC-FR-HD-08, HC-FR-HD-10 |
| `hc/HoiDap/NguoiDung.cs` | 3 | HC-FR-XT-02, HC-FR-XT-03, TH-FR-XT-02 |
| `hc/KiemThu/KiemThuRunner.cs` | 2 | HC-FR-KT-01, HC-FR-KT-02 |
| `hc/LienKet/BaiTichHop.cs` | 4 | HC-FR-LK-03, TH-FR-KHOA-03, TH-FR-LOI-03, TH-FR-BTVN-01 |
| `hc/LienKet/LocMang.cs` | 4 | HC-FR-MG-01, HC-FR-MG-02, HC-FR-MG-03, TH-FR-KHOA-06 |
| `hc/LienKet/QldtClient.cs` | 19 | HC-FR-XT-01, HC-FR-XT-06, HC-FR-XT-07, HC-FR-XT-08, HC-FR-HD-04, HC-FR-LOP-01, HC-FR-LK-01, TH-FR-KHOA-05, TH-FR-LOI-01, TH-FR-XT-01, TH-FR-HS-01, TH-FR-HS-02, TH-FR-HS-03, TH-FR-HS-04, TH-FR-MK-01, TH-FR-MK-02, TH-FR-MK-03, TH-FR-TB-01, TH-FR-DX-02 |
| `hc/LienKet/QuyenMuc.cs` | 5 | HC-FR-BH-06, HC-FR-BH-07, TH-FR-QM-02, TH-FR-QM-03, TH-FR-QM-04 |
| `hc/LienKet/TienDoBaiTichHop.cs` | 3 | HC-FR-LK-04, TH-FR-BTVN-02, TH-FR-BTVN-03 |
| `hc/LienKet/TienDoTuanTichHop.cs` | 2 | HC-FR-LK-06, TH-FR-BTVN-05 |
| `hc/Models/BaiHoc.cs` | 4 | HC-FR-BH-04, HC-FR-CC-07, HC-FR-RB-02, HC-FR-RB-03 |
| `hc/PhieuLuu/LoTrinhPhieuLuu.cs` | 2 | HC-FR-PL-02, DC-FR-PL-01 |
| `hc/PhieuLuu/PhieuLuuEndpoints.cs` | 3 | HC-FR-PL-01, HC-FR-PL-02, HC-FR-PL-03 |
| `hc/Program.cs` | 55 | HC-FR-XT-04, HC-FR-XT-09, HC-FR-XT-12, HC-FR-MG-01, HC-FR-MG-03, HC-FR-TN-01, HC-FR-TN-02, HC-FR-TN-03, HC-FR-TN-04, HC-FR-BH-01, HC-FR-BH-02, HC-FR-BH-03, HC-FR-CC-01, HC-FR-CC-03, HC-FR-CC-04, HC-FR-CC-05, HC-FR-SQL-04, HC-FR-TD-01, HC-FR-TD-03, HC-FR-TD-04, HC-FR-TT-01, HC-FR-RB-03, HC-FR-RB-05, HC-FR-RB-06, HC-FR-RB-08, HC-FR-RB-12, HC-FR-RB-13, HC-FR-RB-14, HC-FR-RB-15, HC-FR-RB-16, HC-FR-AI-02, HC-FR-AI-04, HC-FR-DT-09, HC-FR-LK-01, HC-FR-LK-03, HC-FR-LK-04, HC-FR-LK-06, HC-FR-LK-05, HC-FR-KT-01, DC-FR-SB-01, TH-FR-KHOA-03, TH-FR-KHOA-04, TH-FR-KHOA-06, TH-FR-LOI-01, TH-FR-LOI-03, TH-FR-XT-05, TH-FR-QM-03, TH-FR-QM-04, TH-FR-BTVN-01, TH-FR-BTVN-02, TH-FR-BTVN-05, TH-FR-KT-01, TH-FR-CHAM-01, TH-FR-CHAM-02, TH-FR-AI-03 |
| `hc/Services/BaiHocStore.cs` | 3 | HC-FR-BH-01, HC-FR-BH-05, HC-FR-CC-07 |
| `hc/Services/GoiYSoanSan.cs` | 1 | HC-FR-RB-03 |
| `hc/Services/ThuongHieu.cs` | 5 | HC-FR-TN-01, HC-FR-TN-02, HC-FR-TN-03, HC-FR-PL-01, DC-FR-XT-01 |
| `hc/SoanBai/SoanBaiEndpoints.cs` | 3 | HC-FR-SB-01, HC-FR-SB-02, HC-FR-SB-04 |
| `hc/SoanBai/SoanBaiStore.cs` | 5 | HC-FR-CC-07, HC-FR-SB-02, HC-FR-SB-03, HC-FR-SB-05, DC-FR-SB-01 |
| `hc/ThuThach/ThuThach.cs` | 4 | HC-FR-TT-01, HC-FR-TT-02, HC-FR-TT-03, HC-FR-TT-04 |
| `hc/TienDo/BaiNopStore.cs` | 3 | HC-FR-TD-01, HC-FR-TD-02, HC-FR-TD-03 |
| `hc/TienDo/DanhDauStore.cs` | 1 | HC-FR-TD-04 |
| `hc/TienDo/TienDoLopService.cs` | 2 | HC-FR-LOP-02, HC-FR-LOP-03 |
| `hc/TroGiang/KiemTraDapAn.cs` | 1 | HC-FR-RB-09 |
| `hc/TroGiang/PhienStore.cs` | 3 | HC-FR-RB-01, HC-FR-RB-06, HC-FR-RB-14 |
| `hc/TroGiang/PromptBuilder.cs` | 3 | HC-FR-TN-02, HC-FR-RB-11, TH-FR-AI-04 |
| `hc/TroGiang/ThongKeToken.cs` | 1 | HC-FR-RB-15 |
| `hc/TroGiang/TroGiangOptions.cs` | 6 | HC-FR-RB-04, HC-FR-RB-05, HC-FR-RB-06, HC-FR-RB-09, HC-FR-RB-11, TH-FR-AI-04 |
| `hc/TroGiang/TroGiangService.cs` | 13 | HC-FR-RB-01, HC-FR-RB-02, HC-FR-RB-03, HC-FR-RB-04, HC-FR-RB-05, HC-FR-RB-07, HC-FR-RB-08, HC-FR-RB-09, HC-FR-RB-10, HC-FR-RB-11, HC-FR-RB-14, TH-FR-AI-03, TH-FR-AI-04 |
| `hc/XepHang/HuyHieu.cs` | 1 | HC-FR-XH-04 |
| `hc/XepHang/XepHang.cs` | 3 | HC-FR-XH-01, HC-FR-XH-02, HC-FR-XH-05 |
| `hc/XepHang/XepHangEndpoints.cs` | 1 | HC-FR-XH-03 |
| `hc/wwwroot/bai.js` | 2 | HC-FR-XH-04, HC-FR-RB-08 |
| `hc/wwwroot/python-worker.js` | 1 | HC-FR-CC-02 |
| `hc/wwwroot/thay-co/de-thi.js` | 1 | HC-FR-DT-01 |
| `hc/wwwroot/thay-co/thay-co.js` | 3 | HC-FR-XH-03, HC-FR-LOP-01, TH-FR-HS-04 |
| `hc/wwwroot/xep-hang.js` | 1 | HC-FR-XH-02 |
| `ho/CauHinh/BiMat.cs` | 1 | TH-FR-KHOA-05 |
| `ho/DangNhap/DangNhapEndpoints.cs` | 8 | HO-FR-DN-01, HO-FR-DN-02, HO-FR-DN-03, HO-FR-DN-04, HO-FR-DN-05, TH-FR-XT-06, TH-FR-XT-07, TH-FR-XT-08 |
| `ho/DangNhap/GioiHan.cs` | 2 | HO-FR-DN-02, TH-FR-XT-07 |
| `ho/DangNhap/NguoiDung.cs` | 3 | HO-FR-DN-03, HO-FR-DN-04, TH-FR-XT-06 |
| `ho/LiveKit/MaTruyCap.cs` | 4 | HO-FR-VAO-01, HO-FR-VAO-07, TH-FR-LK-01, TH-FR-LK-02 |
| `ho/LiveKit/QuanTriPhong.cs` | 5 | HO-FR-VAO-05, HO-FR-TB-06, HO-FR-GHI-01, TH-FR-LK-02, TH-FR-LK-05 |
| `ho/Lop/AnhKiemTra.cs` | 4 | HO-FR-GHI-06, HO-FR-KT-03, HO-FR-KT-05, HO-FR-KT-06 |
| `ho/Lop/BangTrang.cs` | 6 | HO-FR-BANG-02, HO-FR-BANG-03, HO-FR-BANG-04, HO-FR-BANG-05, HO-FR-BANG-06, HO-FR-BANG-07 |
| `ho/Lop/CauHoiNhanh.cs` | 9 | HO-FR-CH-01, HO-FR-CH-02, HO-FR-CH-03, HO-FR-CH-04, HO-FR-CH-05, HO-FR-CH-06, HO-FR-CH-07, HO-FR-CH-08, HO-FR-CH-09 |
| `ho/Lop/ChatLop.cs` | 6 | HO-FR-CHAT-01, HO-FR-CHAT-02, HO-FR-CHAT-03, HO-FR-CHAT-04, HO-FR-CHAT-05, HO-FR-CHAT-06 |
| `ho/Lop/CheDoThu.cs` | 3 | HO-FR-VAO-02, HO-FR-VAO-03, HO-FR-LICH-11 |
| `ho/Lop/ChiaNhomHopLe.cs` | 1 | HO-FR-NHOM-01 |
| `ho/Lop/DiemDanhLop.cs` | 11 | HO-FR-DD-01, HO-FR-DD-02, HO-FR-DD-03, HO-FR-DD-04, HO-FR-DD-05, HO-FR-DD-06, HO-FR-DD-07, HO-FR-DD-08, TH-FR-DD-02, TH-FR-DD-04, TH-FR-LK-05 |
| `ho/Lop/DieuPhoiLop.cs` | 12 | HO-FR-LOP-01, HO-FR-LOP-03, HO-FR-LOP-04, HO-FR-VAO-05, HO-FR-VAO-08, HO-FR-LICH-08, HO-FR-NHOM-02, HO-FR-NHOM-03, HO-FR-CHIEU-02, HO-FR-GHI-01, HO-FR-GHI-04, TH-FR-LK-05 |
| `ho/Lop/DongHoLop.cs` | 18 | HO-FR-LICH-05, HO-FR-LICH-06, HO-FR-LICH-07, HO-FR-LICH-08, HO-FR-LICH-09, HO-FR-LICH-10, HO-FR-TB-06, HO-FR-CHAT-05, HO-FR-BANG-07, HO-FR-CHIEU-02, HO-FR-GHI-02, HO-FR-DD-01, HO-FR-DD-06, HO-FR-DD-07, HO-FR-GV-01, HO-FR-GV-02, HO-FR-CH-07, TH-FR-LK-05 |
| `ho/Lop/GiamSatThietBi.cs` | 13 | HO-FR-VAO-08, HO-FR-TB-01, HO-FR-TB-02, HO-FR-TB-06, HO-FR-TB-07, HO-FR-TB-08, HO-FR-TB-09, HO-FR-TB-10, HO-FR-TB-12, HO-FR-TB-13, HO-FR-TB-14, HO-FR-TB-11, TH-FR-LK-05 |
| `ho/Lop/KhoGhiHinh.cs` | 3 | HO-FR-GHI-05, HO-FR-GHI-06, HO-FR-GHI-07 |
| `ho/Lop/LichHoc.cs` | 6 | HO-FR-VAO-02, HO-FR-LICH-01, HO-FR-LICH-02, HO-FR-LICH-03, HO-FR-LICH-04, TH-FR-LICH-02 |
| `ho/Lop/LopEndpoints.cs` | 41 | HO-FR-LOP-01, HO-FR-LOP-02, HO-FR-LOP-04, HO-FR-VAO-01, HO-FR-VAO-02, HO-FR-VAO-03, HO-FR-VAO-04, HO-FR-VAO-07, HO-FR-VAO-08, HO-FR-LICH-03, HO-FR-LICH-08, HO-FR-TB-03, HO-FR-TB-13, HO-FR-TB-14, HO-FR-CHAT-01, HO-FR-CHAT-02, HO-FR-CHAT-04, HO-FR-DK-01, HO-FR-DK-02, HO-FR-DK-03, HO-FR-DK-04, HO-FR-DK-05, HO-FR-NHOM-01, HO-FR-NHOM-03, HO-FR-CHIEU-02, HO-FR-GHI-01, HO-FR-GHI-02, HO-FR-GHI-03, HO-FR-GHI-04, HO-FR-GHI-06, HO-FR-DD-01, HO-FR-GV-02, HO-FR-KT-01, HO-FR-KT-03, HO-FR-KT-04, HO-FR-KT-05, HO-FR-AI-07, TH-FR-LINK-01, TH-FR-LK-01, TH-FR-LK-04, TH-FR-LK-05 |
| `ho/Lop/LopEndpointsThietBi.cs` | 1 | HO-FR-TB-02 |
| `ho/Lop/LopEndpointsThuMuc.cs` | 2 | HO-FR-TM-01, HO-FR-TM-02 |
| `ho/Lop/LopEndpointsV3.cs` | 11 | HO-FR-LOP-04, HO-FR-NHOM-04, HO-FR-BANG-01, HO-FR-BANG-03, HO-FR-BANG-05, HO-FR-BANG-06, HO-FR-BANG-07, HO-FR-CHIEU-01, HO-FR-DD-03, HO-FR-DD-04, TH-FR-LK-05 |
| `ho/Lop/ThuMucLop.cs` | 3 | HO-FR-TM-01, HO-FR-TM-02, HO-FR-KT-06 |
| `ho/Lop/TrangThaiLop.cs` | 11 | HO-FR-VAO-05, HO-FR-LICH-09, HO-FR-TB-09, HO-FR-TB-12, HO-FR-CHAT-01, HO-FR-DK-04, HO-FR-DK-05, HO-FR-DD-01, HO-FR-GV-02, HO-FR-KT-01, TH-FR-LK-05 |
| `ho/Lop/VaoLopGv.cs` | 3 | HO-FR-GV-01, HO-FR-GV-03, TH-FR-GV-02 |
| `ho/NhanDien/BaoChatAi.cs` | 2 | HO-FR-CHAT-06, HO-FR-CB-07 |
| `ho/NhanDien/DieuPhoiAi.cs` | 17 | HO-FR-CHAT-05, HO-FR-AI-01, HO-FR-AI-04, HO-FR-AI-05, HO-FR-AI-06, HO-FR-AI-07, HO-FR-AI-10, HO-FR-AI-11, HO-FR-CB-04, HO-FR-CB-05, HO-FR-CB-06, HO-FR-CB-07, HO-FR-BC-01, HO-FR-BC-02, HO-FR-BC-04, HO-FR-BC-05, TH-FR-LK-05 |
| `ho/NhanDien/HopNhatAi.cs` | 6 | HO-FR-AI-06, HO-FR-AI-08, HO-FR-CB-01, HO-FR-CB-02, HO-FR-CB-03, HO-FR-BC-01 |
| `ho/NhanDien/KhoAi.cs` | 10 | HO-FR-AI-03, HO-FR-AI-11, HO-FR-CB-04, HO-FR-CB-05, HO-FR-CB-06, HO-FR-CB-07, HO-FR-BC-03, HO-FR-BC-04, HO-FR-CB-08, HO-FR-AI-12 |
| `ho/NhanDien/NhanDienEndpoints.cs` | 8 | HO-FR-AI-04, HO-FR-AI-05, HO-FR-AI-06, HO-FR-AI-10, HO-FR-AI-11, HO-FR-CB-06, HO-FR-BC-02, HO-FR-BC-05 |
| `ho/NhanDien/NhanDienOptions.cs` | 9 | HO-FR-AI-03, HO-FR-AI-05, HO-FR-AI-09, HO-FR-CB-01, HO-FR-CB-02, HO-FR-CB-04, HO-FR-BC-01, HO-FR-BC-02, HO-FR-BC-03 |
| `ho/NhanDien/PhucVuNenSan.cs` | 1 | HO-FR-AI-02 |
| `ho/Program.cs` | 14 | HO-FR-DN-04, HO-FR-LICH-11, HO-FR-TB-01, HO-FR-GHI-05, HO-FR-DD-08, HO-FR-KT-05, HO-FR-AI-01, TH-FR-KHOA-01, TH-FR-KHOA-05, TH-FR-LOI-02, TH-FR-XT-08, TH-FR-AI-05, TH-FR-LK-02, TH-FR-LK-03 |
| `ho/Qldt/QldtClient.cs` | 20 | HO-FR-DN-01, HO-FR-LOP-03, HO-FR-LICH-01, HO-FR-LICH-04, HO-FR-DD-05, HO-FR-GV-03, TH-FR-KHOA-05, TH-FR-LOI-02, TH-FR-HS-01, TH-FR-HS-02, TH-FR-HS-04, TH-FR-XT-06, TH-FR-HS-05, TH-FR-LICH-01, TH-FR-LICH-02, TH-FR-DD-01, TH-FR-DD-03, TH-FR-GV-01, TH-FR-GV-02, TH-FR-DX-02 |
| `ho/wwwroot/bat-buoc-thiet-bi.js` | 4 | HO-FR-TB-03, HO-FR-TB-05, HO-FR-TB-12, HO-FR-TB-13 |
| `ho/wwwroot/cau-hoi.js` | 4 | HO-FR-CH-01, HO-FR-CH-05, HO-FR-CH-08, HO-FR-CH-09 |
| `ho/wwwroot/giam-sat-ai.js` | 3 | HO-FR-AI-01, HO-FR-AI-06, HO-FR-BC-01 |
| `ho/wwwroot/giao-vien.js` | 3 | HO-FR-TB-12, HO-FR-TB-14, HO-FR-GV-02 |
| `ho/wwwroot/hoc-vien.js` | 16 | HO-FR-VAO-06, HO-FR-VAO-08, HO-FR-TB-03, HO-FR-TB-04, HO-FR-TB-05, HO-FR-TB-10, HO-FR-TB-12, HO-FR-TB-13, HO-FR-DK-03, HO-FR-NHOM-04, HO-FR-DD-01, HO-FR-KT-02, HO-FR-AI-04, HO-FR-CH-02, HO-FR-TB-11, HO-FR-AI-12 |
| `ho/wwwroot/nhan-dien/worker-cam.js` | 1 | HO-FR-AI-02 |
| `ho/wwwroot/nhan-dien/worker-man-hinh.mjs` | 1 | HO-FR-AI-02 |
| `ho/wwwroot/thiet-bi.js` | 1 | HO-FR-VAO-07 |
| `qa/Data/AppDb.cs` | 2 | QL-FR-LT-03, TH-FR-ZL-02 |
| `qa/Data/DbBootstrap.cs` | 2 | QL-FR-XT-11, QL-FR-KH-04 |
| `qa/Data/NhatKy.cs` | 2 | QL-FR-NK-01, QL-FR-NK-02 |
| `qa/Endpoints/AuthEndpoints.cs` | 14 | QL-FR-XT-01, QL-FR-XT-02, QL-FR-XT-03, QL-FR-XT-04, QL-FR-XT-05, QL-FR-XT-06, QL-FR-XT-07, QL-FR-XT-08, QL-FR-XT-09, QL-FR-XT-10, QL-FR-NS-01, QL-FR-NS-02, TH-FR-XT-01, TH-FR-XT-06 |
| `qa/Endpoints/BacGiaoVienEndpoints.cs` | 1 | QL-FR-NS-05 |
| `qa/Endpoints/BaoCaoEndpoints.cs` | 14 | QL-FR-GD-11, QL-FR-TC-05, QL-FR-TC-06, QL-FR-LUONG-01, QL-FR-LUONG-02, QL-FR-LUONG-03, QL-FR-LUONG-04, QL-FR-LUONG-05, QL-FR-LUONG-06, QL-FR-LUONG-07, QL-FR-BC-01, QL-FR-BC-02, QL-FR-CRM-04, QL-FR-CRM-05 |
| `qa/Endpoints/BaoLuuTaiTucEndpoints.cs` | 3 | QL-FR-GD-06, QL-FR-GD-07, QL-FR-GD-09 |
| `qa/Endpoints/CoSoGiamSatEndpoints.cs` | 3 | QL-FR-GS-01, QL-FR-CS-01, QL-FR-CS-02 |
| `qa/Endpoints/CongPhEndpoints.cs` | 3 | QL-FR-CPH-01, QL-FR-CPH-02, QL-FR-CPH-03 |
| `qa/Endpoints/CongViecEndpoints.cs` | 4 | QL-FR-CV-01, QL-FR-CV-02, QL-FR-CV-03, QL-FR-CV-04 |
| `qa/Endpoints/CrmEndpoints.cs` | 3 | QL-FR-CRM-01, QL-FR-CRM-02, QL-FR-CRM-03 |
| `qa/Endpoints/DanhGiaEndpoints.cs` | 2 | QL-FR-DG-07, QL-FR-DG-08 |
| `qa/Endpoints/DonNghiGvEndpoints.cs` | 4 | QL-FR-DON-01, QL-FR-DON-02, QL-FR-DON-03, QL-FR-DON-04 |
| `qa/Endpoints/DonTuEndpoints.cs` | 4 | QL-FR-DON-05, QL-FR-DON-06, QL-FR-DON-07, QL-FR-DON-08 |
| `qa/Endpoints/GopYEndpoints.cs` | 2 | QL-FR-GY-01, QL-FR-GY-02 |
| `qa/Endpoints/HoSoEndpoints.cs` | 2 | QL-FR-NS-03, QL-FR-NS-04 |
| `qa/Endpoints/HocVienEndpoints.cs` | 11 | QL-FR-HV-01, QL-FR-HV-02, QL-FR-HV-04, QL-FR-HV-05, QL-FR-HV-06, QL-FR-HV-07, QL-FR-HV-08, QL-FR-HV-09, QL-FR-PH-01, QL-FR-PH-02, QL-FR-PH-03 |
| `qa/Endpoints/KhoaHocEndpoints.cs` | 7 | QL-FR-KH-01, QL-FR-KH-02, QL-FR-KH-03, QL-FR-KH-04, QL-FR-KH-05, QL-FR-KH-06, TH-FR-QM-04 |
| `qa/Endpoints/LopHocEndpoints.cs` | 37 | QL-FR-LOP-01, QL-FR-LOP-02, QL-FR-LOP-04, QL-FR-LOP-05, QL-FR-LOP-06, QL-FR-LOP-07, QL-FR-LOP-08, QL-FR-LOP-10, QL-FR-LOP-11, QL-FR-LOP-12, QL-FR-LOP-13, QL-FR-LOP-14, QL-FR-BUOI-01, QL-FR-BUOI-02, QL-FR-BUOI-03, QL-FR-BUOI-04, QL-FR-DD-01, QL-FR-DD-03, QL-FR-DD-04, QL-FR-DD-05, QL-FR-DD-06, QL-FR-GD-01, QL-FR-GD-02, QL-FR-GD-03, QL-FR-GD-04, QL-FR-GD-05, QL-FR-DG-01, QL-FR-DG-03, QL-FR-DG-04, QL-FR-DG-05, QL-FR-DG-06, QL-FR-TC-03, QL-FR-LT-04, QL-FR-LT-05, TH-FR-BTVN-01, TH-FR-LINK-01, TH-FR-DR-01 |
| `qa/Endpoints/LuuTruEndpoints.cs` | 6 | QL-FR-LT-01, QL-FR-LT-02, QL-FR-LT-03, QL-FR-LT-06, QL-FR-LT-07, TH-FR-DR-03 |
| `qa/Endpoints/NhapEndpoints.cs` | 1 | QL-FR-NHAP-01 |
| `qa/Endpoints/PhanBoQuanLyEndpoints.cs` | 4 | QL-FR-PB-01, QL-FR-PB-02, QL-FR-PB-03, QL-FR-PB-04 |
| `qa/Endpoints/Routes.cs` | 1 | TH-FR-TS-08 |
| `qa/Endpoints/TaiChinhEndpoints.cs` | 4 | QL-FR-TC-01, QL-FR-TC-02, QL-FR-TC-03, QL-FR-TC-04 |
| `qa/Endpoints/ThongBaoEndpoints.cs` | 2 | QL-FR-TB-01, QL-FR-TB-02 |
| `qa/Endpoints/TichHopHocCodeEndpoints.cs` | 20 | TH-FR-KHOA-01, TH-FR-XT-03, TH-FR-HS-01, TH-FR-HS-02, TH-FR-HS-04, TH-FR-QM-01, TH-FR-QM-02, TH-FR-MK-01, TH-FR-MK-02, TH-FR-MK-03, TH-FR-TB-02, TH-FR-HS-05, TH-FR-LICH-01, TH-FR-LICH-02, TH-FR-DD-01, TH-FR-DD-03, TH-FR-GV-01, TH-FR-DX-01, TH-FR-DX-02, TH-FR-DX-05 |
| `qa/Endpoints/TichHopTuyenSinhEndpoints.cs` | 10 | TH-FR-KHOA-02, TH-FR-TS-01, TH-FR-TS-02, TH-FR-TS-03, TH-FR-TS-04, TH-FR-TS-05, TH-FR-TS-06, TH-FR-TS-07, TH-FR-TS-08, TH-FR-DX-05 |
| `qa/Endpoints/TienIchEndpoints.cs` | 10 | QL-FR-BC-03, QL-FR-NK-03, QL-FR-ZALO-01, QL-FR-ZALO-02, QL-FR-ZALO-03, QL-FR-ZALO-04, QL-FR-ZALO-05, TH-FR-ZL-01, TH-FR-ZL-04, TH-FR-ZL-05 |
| `qa/Endpoints/TruLuongEndpoints.cs` | 6 | QL-FR-DD-07, QL-FR-TL-01, QL-FR-TL-03, QL-FR-TL-04, QL-FR-TL-05, QL-FR-TL-06 |
| `qa/Infrastructure/Api.cs` | 1 | TH-FR-MK-01 |
| `qa/Infrastructure/AppConfig.cs` | 4 | QL-FR-LOP-03, TH-FR-BTVN-04, TH-FR-LINK-01, TH-FR-DX-04 |
| `qa/Infrastructure/Auth.cs` | 1 | QL-FR-XT-07 |
| `qa/Infrastructure/DocBang.cs` | 1 | TH-FR-ZL-07 |
| `qa/Infrastructure/PhamVi.cs` | 6 | QL-FR-KH-01, QL-FR-LOP-05, QL-FR-LOP-13, QL-FR-BUOI-03, QL-FR-LT-04, QL-FR-LT-05 |
| `qa/Infrastructure/TenThaoTac.cs` | 1 | TH-FR-NK-01 |
| `qa/Program.cs` | 3 | TH-FR-KHOA-07, TH-FR-DR-02, TH-FR-DX-07 |
| `qa/Services/AuthService.cs` | 7 | QL-FR-XT-01, QL-FR-XT-07, QL-FR-XT-08, QL-FR-XT-10, TH-FR-XT-01, TH-FR-XT-04, TH-FR-DX-07 |
| `qa/Services/BaoLuuNen.cs` | 1 | QL-FR-GD-08 |
| `qa/Services/BaoLuuTaiTucService.cs` | 6 | QL-FR-GD-06, QL-FR-GD-07, QL-FR-GD-08, QL-FR-GD-09, QL-FR-GD-10, QL-FR-GD-11 |
| `qa/Services/BuoiHocService.cs` | 1 | QL-FR-BUOI-04 |
| `qa/Services/CoSoService.cs` | 1 | QL-FR-CS-02 |
| `qa/Services/CongLuongService.cs` | 1 | QL-FR-LUONG-05 |
| `qa/Services/CongPhService.cs` | 3 | QL-FR-CPH-01, QL-FR-CPH-02, QL-FR-CPH-03 |
| `qa/Services/CongViecService.cs` | 4 | QL-FR-CV-01, QL-FR-CV-02, QL-FR-CV-03, QL-FR-CV-04 |
| `qa/Services/CrmService.cs` | 2 | QL-FR-CRM-02, QL-FR-CRM-03 |
| `qa/Services/CuoiKhoaService.cs` | 6 | QL-FR-LOP-10, QL-FR-LOP-11, QL-FR-LOP-12, QL-FR-DG-05, QL-FR-DG-06, TH-FR-DR-01 |
| `qa/Services/DanhGiaBuoiService.cs` | 4 | QL-FR-DG-01, QL-FR-DG-02, QL-FR-DG-03, TH-FR-DR-01 |
| `qa/Services/DanhGiaService.cs` | 1 | QL-FR-DG-08 |
| `qa/Services/DashboardService.cs` | 2 | QL-FR-BC-01, QL-FR-CRM-04 |
| `qa/Services/DbLoi.cs` | 2 | TH-FR-MK-01, TH-FR-DX-08 |
| `qa/Services/DiemDanhOnline.cs` | 1 | TH-FR-LICH-01 |
| `qa/Services/DiemDanhService.cs` | 6 | QL-FR-DD-01, QL-FR-DD-02, QL-FR-DD-03, TH-FR-DD-01, TH-FR-DD-03, TH-FR-DD-04 |
| `qa/Services/DonNghiGvService.cs` | 4 | QL-FR-DON-01, QL-FR-DON-02, QL-FR-DON-03, QL-FR-DON-04 |
| `qa/Services/DonTuService.cs` | 4 | QL-FR-DON-05, QL-FR-DON-06, QL-FR-DON-07, QL-FR-DON-08 |
| `qa/Services/DriveApi.cs` | 1 | TH-FR-DR-02 |
| `qa/Services/DriveLuuTruService.cs` | 5 | QL-FR-LT-06, QL-FR-LT-07, TH-FR-DR-01, TH-FR-DR-02, TH-FR-DR-03 |
| `qa/Services/GhiDanhService.cs` | 5 | QL-FR-GD-01, QL-FR-GD-02, QL-FR-GD-03, QL-FR-GD-04, QL-FR-GD-05 |
| `qa/Services/GiamSatService.cs` | 1 | QL-FR-GS-01 |
| `qa/Services/GopYService.cs` | 2 | QL-FR-GY-01, QL-FR-GY-02 |
| `qa/Services/GvVaoLopService.cs` | 6 | QL-FR-DD-05, QL-FR-DD-06, QL-FR-DD-07, QL-FR-TL-03, TH-FR-GV-01, TH-FR-GV-02 |
| `qa/Services/HangDoiDriveNen.cs` | 2 | QL-FR-LT-07, TH-FR-DR-02 |
| `qa/Services/HoSoService.cs` | 2 | QL-FR-NS-03, QL-FR-NS-04 |
| `qa/Services/HocCodeClient.cs` | 6 | QL-FR-DG-04, TH-FR-KHOA-05, TH-FR-BTVN-01, TH-FR-BTVN-02, TH-FR-BTVN-04, TH-FR-BTVN-05 |
| `qa/Services/HocCodeTuanService.cs` | 4 | QL-FR-LOP-14, QL-FR-CPH-03, QL-FR-ZALO-06, TH-FR-BTVN-05 |
| `qa/Services/HocVienService.cs` | 5 | QL-FR-HV-02, QL-FR-HV-03, QL-FR-HV-04, QL-FR-HV-05, QL-FR-HV-08 |
| `qa/Services/KhoaHocService.cs` | 2 | QL-FR-KH-02, QL-FR-KH-03 |
| `qa/Services/LichTrongService.cs` | 1 | QL-FR-BC-03 |
| `qa/Services/LopHocService.cs` | 7 | QL-FR-LOP-02, QL-FR-LOP-03, QL-FR-LOP-04, QL-FR-LOP-08, QL-FR-LOP-09, QL-FR-BUOI-05, TH-FR-LINK-01 |
| `qa/Services/LuatNhac.cs` | 1 | QL-FR-ZALO-05 |
| `qa/Services/LuatTruLuong.cs` | 2 | QL-FR-TL-01, QL-FR-TL-02 |
| `qa/Services/LuongService.cs` | 3 | QL-FR-LUONG-01, QL-FR-LUONG-03, QL-FR-CRM-05 |
| `qa/Services/LuuFileLopService.cs` | 3 | QL-FR-LT-01, QL-FR-LT-05, TH-FR-DR-01 |
| `qa/Services/LuuTruService.cs` | 1 | QL-FR-LT-03 |
| `qa/Services/MucHocCodeService.cs` | 4 | QL-FR-KH-05, QL-FR-KH-06, TH-FR-KHOA-05, TH-FR-QM-04 |
| `qa/Services/NhacTuDongNen.cs` | 2 | QL-FR-ZALO-05, TH-FR-BTVN-03 |
| `qa/Services/NhacTuDongService.cs` | 6 | QL-FR-DD-02, QL-FR-DG-02, QL-FR-TC-04, QL-FR-TB-03, QL-FR-ZALO-06, TH-FR-BTVN-03 |
| `qa/Services/NhapDuLieuService.cs` | 1 | QL-FR-NHAP-01 |
| `qa/Services/PhanBoQuanLyService.cs` | 4 | QL-FR-LOP-02, QL-FR-PB-01, QL-FR-PB-02, QL-FR-PB-03 |
| `qa/Services/PhanHoiLuongService.cs` | 2 | QL-FR-LUONG-06, QL-FR-LUONG-07 |
| `qa/Services/PhuHuynhService.cs` | 1 | QL-FR-PH-02 |
| `qa/Services/QuenMatKhauService.cs` | 6 | QL-FR-XT-05, TH-FR-MK-01, TH-FR-MK-02, TH-FR-MK-03, TH-FR-MK-04, TH-FR-DX-08 |
| `qa/Services/TaiChinhService.cs` | 5 | QL-FR-TC-01, QL-FR-TC-02, QL-FR-TC-03, QL-FR-TC-04, QL-FR-TC-06 |
| `qa/Services/TaiKhoanHocSinh.cs` | 1 | QL-FR-HV-03 |
| `qa/Services/ThongBaoService.cs` | 5 | QL-FR-DD-02, QL-FR-TC-04, QL-FR-TB-02, QL-FR-TB-03, TH-FR-TB-02 |
| `qa/Services/TraLuongService.cs` | 1 | QL-FR-LUONG-04 |
| `qa/Services/TruLuongService.cs` | 4 | QL-FR-TL-01, QL-FR-TL-04, QL-FR-TL-05, QL-FR-TL-06 |
| `qa/Services/VanHanhService.cs` | 1 | QL-FR-BC-02 |
| `qa/Services/ZaloService.cs` | 11 | QL-FR-ZALO-01, QL-FR-ZALO-02, QL-FR-ZALO-03, TH-FR-ZL-01, TH-FR-ZL-02, TH-FR-ZL-03, TH-FR-ZL-04, TH-FR-ZL-06, TH-FR-ZL-07, TH-FR-ZL-08, TH-FR-DX-06 |
| `qm/MauiProgram.cs` | 2 | QL-FR-APP-02, QL-FR-APP-03 |
| `qs/Dtos/AuthDtos.cs` | 3 | QL-FR-XT-04, QL-FR-XT-06, QL-FR-NS-02 |
| `qs/Dtos/DiemDanhDtos.cs` | 1 | TH-FR-DD-03 |
| `qs/Dtos/HoSoDtos.cs` | 1 | QL-FR-NS-03 |
| `qs/Dtos/HocCodeTuanDtos.cs` | 1 | QL-FR-LOP-14 |
| `qs/Dtos/LopHocDtos.cs` | 1 | QL-FR-GD-02 |
| `qs/Dtos/NhacTuDongDtos.cs` | 2 | QL-FR-ZALO-05, QL-FR-ZALO-06 |
| `qs/Dtos/TruLuongDtos.cs` | 1 | TH-FR-GV-01 |
| `qs/Dtos/VanHanhDtos.cs` | 1 | QL-FR-BC-02 |
| `qs/LichAm.cs` | 1 | QL-FR-BUOI-05 |
| `qs/Models/Crm.cs` | 1 | QL-FR-TC-04 |
| `qs/Models/HanhChinh.cs` | 2 | QL-FR-DON-05, QL-FR-DON-08 |
| `qs/Models/Operations.cs` | 1 | QL-FR-PB-02 |
| `qs/Models/Permission.cs` | 1 | QL-FR-KH-04 |
| `qu/Components/LichNho.razor` | 1 | QL-FR-BUOI-05 |
| `qu/Components/LopHocCodeTuanTab.razor` | 1 | QL-FR-LOP-14 |
| `qu/Layout/AppLayout.razor` | 2 | QL-FR-WEB-04, TH-FR-KT-02 |
| `qu/Pages/BaoLuuTaiTucPage.razor` | 1 | QL-FR-GD-11 |
| `qu/Pages/CongPhPage.razor` | 1 | QL-FR-CPH-03 |
| `qu/Pages/LichPage.razor` | 1 | QL-FR-BUOI-05 |
| `qu/Pages/Login.razor` | 1 | QL-FR-WEB-05 |
| `qu/Pages/LopHocChiTiet.razor` | 1 | QL-FR-LOP-14 |
| `qu/Services/ApiClient.cs` | 1 | QL-FR-WEB-02 |
| `qu/Services/AuthState.cs` | 3 | QL-FR-WEB-02, QL-FR-WEB-03, QL-FR-APP-03 |
| `qu/Services/CauHinhUi.cs` | 1 | TH-FR-KT-02 |
| `qldt/src/CodeDream.Web/App.razor` | 1 | QL-FR-WEB-01 |
| `qldt/src/CodeDream.Web/Program.cs` | 1 | QL-FR-WEB-01 |

## 7. Bảng đổi mã cũ → mới

Bản 1.0 (`git show HEAD:hoc-code/docs/<tên-file>`) chỉ có web học code và dùng mã không tiền tố hệ thống. Bảng dưới là **nơi duy nhất** trong bộ tài liệu được nhắc mã cũ. Đối chiếu theo nội dung dòng cũ với dòng mới (mã mới đã kiểm với code ở tài liệu sở hữu). "Bỏ" = không còn mã mới tương ứng, có lý do.

### 7.1 Mục tiêu nghiệp vụ (01-BRD bản 1.0)

| Mã cũ | Nội dung cũ (tóm tắt) | Mã mới | Ghi chú |
| --- | --- | --- | --- |
| BR-01 | Gợi ý ngay khi bí, không đưa lời giải | HC-BR-01 | Giữ ý |
| BR-02 | Chất lượng gợi ý ≥ 85% bộ kiểm thử | HC-BR-02 | Giữ ý |
| BR-03 | Kho bài ≥ 1.000 bài, 100% lời giải mẫu AC | HC-BR-03 | Chỉ tiêu số bài chuyển thành "⚠️ Cần xác nhận" trong BRD mới |
| BR-04 | Thầy cô theo dõi tiến độ từng lớp | HC-BR-04 | Thêm ràng buộc chỉ tính bài thuộc khoá của lớp |
| BR-05 | Hỏi thầy cô kèm ngữ cảnh | HC-BR-05 | Phần báo chuông QLĐT tách thêm sang TH-BR-06 |
| BR-06 | Dùng chung tài khoản và dữ liệu lớp với QLĐT | TH-BR-01, QL-BR-01 | Tách: một tài khoản (TH) và một nguồn dữ liệu lớp/học viên (QL) |
| BR-07 | Chi phí AI trong tầm kiểm soát | HC-BR-06 | Giữ ý |
| BR-08 | An toàn máy chủ và dữ liệu học sinh | HC-BR-07, HC-BR-14 | Tách: an toàn máy chủ (HC-BR-07, Đã làm) và thời hạn lưu dữ liệu học sinh (HC-BR-14, Đề xuất) |
| BR-09 | Chấm bài test đầu vào cho web tuyển sinh | TH-BR-02 | Chuyển sang nhóm tích hợp |

### 7.2 Yêu cầu người dùng (02-URD bản 1.0)

| Mã cũ | Nội dung cũ (tóm tắt) | Mã mới | Ghi chú |
| --- | --- | --- | --- |
| UR-K-01 | Đăng nhập bằng tài khoản QLĐT | HC-UR-KH-01 | |
| UR-K-02 | Quên mật khẩu bằng SĐT bố/mẹ | HC-UR-KH-02 | |
| UR-K-03 | Quên tên đăng nhập | HC-UR-KH-03 | |
| UR-K-04 | Khách không xem được đề, bài, Robo | HC-UR-KH-04 | |
| UR-HS-01 | Danh sách bài theo chương, trạng thái, lọc | HC-UR-HS-01 | Thêm điều kiện chương theo khoá QLĐT, dấu ★ |
| UR-HS-02 | Đọc "Kiến thức cần nhớ" của chương | Bỏ (chưa có mã mới) | Tính năng vẫn có trong code nhưng URD 2.0 không giữ — xem [Vấn đề mở](#vấn-đề-mở) số 1 |
| UR-HS-03 | Trang làm bài 3 cột, chọn ngôn ngữ | HC-UR-HS-02 | |
| UR-HS-04 | Chạy thử với ví dụ và test tự thêm | HC-UR-HS-03 | |
| UR-HS-05 | Nộp bài chấm test ẩn | HC-UR-HS-04 | |
| UR-HS-06 | Xem lại các lần nộp | HC-UR-HS-05 | |
| UR-HS-07 | Nút "Gợi ý" tăng bậc | HC-UR-HS-06 | |
| UR-HS-08 | "Phân tích lỗi sai" tối đa 2 lần/bài | HC-UR-HS-07 | Số lượt nay theo số sao — xem [Vấn đề mở](#vấn-đề-mở) số 3 |
| UR-HS-09 | Hỏi Robo câu tự do, không lộ lời giải | HC-UR-HS-08 | |
| UR-HS-10 | Thấy lại lịch sử chat Robo | HC-UR-HS-09 | |
| UR-HS-11 | Gửi câu hỏi cho thầy cô kèm ngữ cảnh | HC-UR-HS-10 | |
| UR-HS-12 | Chat tiếp với thầy cô, kèm code mới | HC-UR-HS-11 | Tiêu chí "thấy số tin chưa đọc" của bản cũ không còn trong UR mới; hành vi vẫn có ở HC-FR-HD-08 |
| UR-HS-13 | Xem cấu trúc, dữ liệu CSDL trong đề SQL | HC-UR-HS-12 | |
| UR-HS-14 | Sân chơi SQL | HC-UR-HS-17 | Giao diện "Sân chơi SQL" chưa tìm thấy, UR mới ghi Đề xuất cho phần giao diện |
| UR-HS-15 | Gợi ý tên bảng, cột, hàm khi gõ SQL | Bỏ (chưa có mã mới) | Tính năng vẫn có trong code — xem [Vấn đề mở](#vấn-đề-mở) số 2 |
| UR-TC-01 | Nhận thông báo chuông QLĐT | HC-UR-GV-01 | Actor "thầy cô" đổi thành GV (người dạy) |
| UR-TC-02 | Danh sách câu hỏi lớp mình | HC-UR-GV-02 | |
| UR-TC-03 | Chi tiết câu hỏi | HC-UR-GV-03 | |
| UR-TC-04 | Trả lời, đánh dấu đã xong | HC-UR-GV-04 | |
| UR-TC-05 | Danh sách lớp, học viên, tài khoản học code | HC-UR-GV-05 | |
| UR-TC-06 | Bảng tiến độ cả lớp | HC-UR-GV-06 | |
| UR-TC-07 | Lịch sử nộp của một học viên | HC-UR-GV-07 | |
| UR-TC-08 | Nút "Về QLĐT" | HC-UR-GV-11 | |
| UR-TC-09 | Duyệt đề, gợi ý soạn sẵn do AI soạn | HC-UR-GV-13 | Vẫn là quy trình ngoài hệ thống (Đề xuất) |
| UR-QT-01 | Quản trị có mọi quyền thầy cô | HC-UR-QT-01 | |
| UR-TS-01 | Web tuyển sinh gửi code + 1–30 test để chấm | TH-UR-HT-01 | Chuyển sang nhóm tích hợp, actor HT |
| UR-VH-01 | Đổi nhà cung cấp/model AI bằng file cấu hình | HC-UR-VH-01 | |
| UR-VH-02 | Xem token đã dùng | HC-UR-VH-02 | |
| UR-VH-03 | Chạy bộ kiểm thử chất lượng Robo | HC-UR-VH-03 | |
| UR-VH-04 | Cài máy chủ mới bằng script, chuyển dữ liệu | HC-UR-VH-05 | UR mới nói về script `scripts/codedream.py` cho cả hệ sinh thái; phần chuyển dữ liệu nằm ở [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md) |
| UR-VH-05 | Giới hạn ai vào web theo mạng | HC-UR-VH-04 | |

### 7.3 Yêu cầu chức năng (03-SRS bản 1.0)

| Mã cũ | Nội dung cũ (tóm tắt) | Mã mới | Ghi chú |
| --- | --- | --- | --- |
| FR-XT-01 | Xác thực qua `/auth/login` của QLĐT | HC-FR-XT-01, TH-FR-XT-01 | Phía HC và phía tích hợp |
| FR-XT-02 | Quy đổi vai trò QLĐT | HC-FR-XT-02, TH-FR-XT-02 | |
| FR-XT-03 | Lấy `hocVienId` khi đăng nhập | HC-FR-XT-03, TH-FR-XT-03 | |
| FR-XT-04 | Cookie phiên 7 ngày | HC-FR-XT-04, HC-NFR-19 | |
| FR-XT-05 | Chặn dò mật khẩu 10 lần/10 phút | HC-FR-XT-05, HC-NFR-20 | |
| FR-XT-06 | Quên mật khẩu | HC-FR-XT-06, TH-FR-MK-01 | |
| FR-XT-07 | Quên tên đăng nhập | HC-FR-XT-07, TH-FR-MK-03 | |
| FR-XT-08 | Bắt đăng nhập, danh sách cho phép | HC-FR-XT-09 | Đổi số |
| FR-XT-09 | `GET /api/toi` | HC-FR-XT-10 | Đổi số |
| FR-XT-10 | Cookie ẩn danh `hv` | HC-FR-XT-12 | Đổi số |
| FR-MG-01 | Chỉ Tailscale + loopback | HC-FR-MG-01 | |
| FR-MG-02 | Cho cùng Wi‑Fi | HC-FR-MG-02 | |
| FR-BH-01 | Nạp chương, bài khi khởi động | HC-FR-BH-01 | |
| FR-BH-02 | Danh sách tóm tắt chương, bài | HC-FR-BH-02 | |
| FR-BH-03 | Đề không lộ test ẩn, gợi ý, lời giải | HC-FR-BH-03, HC-NFR-17 | |
| FR-BH-04 | Không có lời giải mẫu trong bài | HC-FR-BH-04 | |
| FR-BH-05 | Đọc test ẩn khi có người nộp | HC-FR-BH-05 | |
| FR-CC-01 | 8 ngôn ngữ, ngôn ngữ chưa cài hiện mờ | HC-FR-CC-01 | |
| FR-CC-02 | Python chạy thử trong trình duyệt | HC-FR-CC-02 | |
| FR-CC-03 | `POST /api/chay`, `POST /api/nop`, giới hạn kích thước | HC-FR-CC-03, HC-FR-CC-04, HC-NFR-09 | Tách chạy / nộp / giới hạn |
| FR-CC-04 | Chỉ chạy khi SQL, có Docker hoặc từ máy chủ | HC-FR-CC-05, HC-NFR-23 | |
| FR-CC-05 | Giới hạn thời gian, bộ nhớ | HC-FR-CC-06, HC-NFR-04 | |
| FR-CC-06 | So đáp án theo `soSanh` | HC-FR-CC-07 | |
| FR-CC-07 | Trả kết quả từng test, mỗi ô cắt 2.000 ký tự | HC-FR-CC-08 | Nay chỉ ô test ẩn bị cắt — xem [Vấn đề mở](#vấn-đề-mở) số 4 |
| FR-CC-08 | Hộp cách ly Docker | HC-FR-CC-09, HC-NFR-22 | |
| FR-CC-09 | `ChayCode:CachLy` | HC-FR-CC-09, HC-NFR-36 | Gộp vào quy tắc của HC-FR-CC-09 |
| FR-SQL-01 | Tự bật MySQL riêng | HC-FR-SQL-01 | |
| FR-SQL-02 | Tài khoản MySQL tạm mỗi lần chạy | HC-FR-SQL-02, HC-NFR-24 | |
| FR-SQL-03 | Bài truy vấn chỉ SELECT; bài sửa dữ liệu chạy trên bản sao | HC-FR-SQL-02 | Nay nằm trong quy tắc quyền của tài khoản tạm |
| FR-SQL-04 | 3 giây/câu, 5.000 dòng, "hôm nay" cố định | HC-FR-SQL-03 | |
| FR-SQL-05 | So bảng kết quả `bang`/`bang-thu-tu` | HC-FR-CC-07 | Gộp vào quy tắc so đáp án chung |
| FR-SQL-06 | CSDL ẩn chỉ dùng khi nộp | HC-FR-SQL-04 | |
| FR-SQL-07 | Bỏ `USE`, `CREATE DATABASE` | HC-FR-SQL-05 | |
| FR-TD-01 | Ghi thêm mỗi lần nộp | HC-FR-TD-01 | |
| FR-TD-02 | Trạng thái bài | HC-FR-TD-02 | |
| FR-TD-03 | Tiến độ, lịch sử nộp của chính mình | HC-FR-TD-03 | |
| FR-TD-04 | Nút "Chạy" không ghi tiến độ | HC-FR-CC-03 | Gộp vào FR chạy code |
| FR-TD-05 | Người dạy xem tiến độ lớp | HC-FR-LOP-02 | Chuyển sang module LOP |
| FR-TD-06 | Người dạy xem lịch sử nộp kèm code | HC-FR-LOP-03 | Chuyển sang module LOP |
| FR-RB-01 | Phiên, hạn mức theo `userId` / cookie `hv` | HC-FR-RB-01 | |
| FR-RB-02 | Tính bậc gợi ý | HC-FR-RB-02 | |
| FR-RB-03 | Nút "Gợi ý" chỉ dùng gợi ý soạn sẵn | HC-FR-RB-03 | |
| FR-RB-04 | Chặn bấm "Gợi ý thêm" liên tục | HC-FR-RB-04 | |
| FR-RB-05 | "Phân tích lỗi sai" tối đa 2 lần/bài | HC-FR-RB-05 | Số lượt nay theo số sao — [Vấn đề mở](#vấn-đề-mở) số 3 |
| FR-RB-06 | Hạn mức 30 câu/học viên, 100 câu/IP mỗi ngày | HC-FR-RB-06, HC-NFR-11 | |
| FR-RB-07 | Chọn nấc model, lùi nấc | HC-FR-RB-07, HC-NFR-12 | |
| FR-RB-08 | 40 s/câu, 15 s/lượt HTTP | HC-FR-RB-08, HC-NFR-01, HC-NFR-02 | |
| FR-RB-09 | Kiểm tra lộ lời giải | HC-FR-RB-09, HC-NFR-29 | |
| FR-RB-10 | Lưu sẵn câu trả lời | HC-FR-RB-10 | |
| FR-RB-11 | Cắt ngữ cảnh gửi model | HC-FR-RB-11 | |
| FR-RB-12 | Trả lời NDJSON | HC-FR-RB-12 | |
| FR-RB-13 | Lưu lịch sử chat | HC-FR-RB-14 | Đổi số (RB-13 mới là khoá Robo khi đang thi) |
| FR-RB-14 | Không có key → chế độ thử | HC-FR-AI-02 | Chuyển sang module AI |
| FR-RB-15 | Nhiều nhà cung cấp, xoay vòng key | HC-FR-AI-01, HC-FR-AI-03 | Chuyển sang module AI |
| FR-RB-16 | Thống kê token | HC-FR-RB-15 | Đổi số |
| FR-HD-01 | Học sinh gửi câu hỏi, 10 câu/ngày | HC-FR-HD-01 | |
| FR-HD-02 | Gắn lớp và người dạy | HC-FR-HD-02 | |
| FR-HD-03 | Lưu kèm test gọn, gợi ý Robo | HC-FR-HD-03 | |
| FR-HD-04 | Báo thông báo QLĐT | HC-FR-HD-04, TH-FR-TB-01 | |
| FR-HD-05 | Học sinh chỉ thấy câu của mình | HC-FR-HD-05 | |
| FR-HD-06 | Người dạy thấy câu khi có quyền | HC-FR-HD-06 | |
| FR-HD-07 | Trạng thái câu hỏi | HC-FR-HD-07 | |
| FR-HD-08 | Đếm tin chưa đọc | HC-FR-HD-08 | |
| FR-HD-09 | Danh sách rút gọn | HC-FR-HD-09 | |
| FR-HD-10 | Người dạy xem lớp kèm tài khoản học code | HC-FR-LOP-01 | Chuyển sang module LOP (HD-10 mới là ghi file an toàn) |
| FR-TH-01 | Gọi QLĐT kèm `X-Tich-Hop-Key` | HC-FR-LK-01, TH-FR-KHOA-05 | |
| FR-TH-02 | Chấm bài tuyển sinh | HC-FR-LK-05, TH-FR-CHAM-01, TH-FR-KHOA-04 | |
| FR-TH-03 | Kiểm QLĐT còn chạy cho nút "Về QLĐT" | HC-FR-LK-02, TH-FR-KT-01 | |
| FR-KT-01 | Lệnh `kiem-thu` | HC-FR-KT-01 | |
| FR-KT-02 | Kết luận "Đạt" ≥ 85% và 0 ca lộ | HC-FR-KT-02, HC-NFR-30 | |

### 7.4 Yêu cầu phi chức năng (03-SRS bản 1.0)

| Mã cũ | Nội dung cũ (tóm tắt) | Mã mới | Ghi chú |
| --- | --- | --- | --- |
| NFR-01 | Robo ≤ 40 s, trình duyệt bỏ chờ 60 s | HC-NFR-01, HC-NFR-03 | Mục tiêu trung vị ≤ 10 s của bản cũ (`git show HEAD:hoc-code/docs/03-SRS.md`, dòng NFR-01) không còn: code chỉ có giới hạn 40 s ở máy chủ (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:273`, `hoc-code/src/CodeDream.HocCode/appsettings.json:101`) và 60 s ở trình duyệt (`hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:654`); tìm "trung vị" / "median" trong mã `hoc-code/src` (trừ dữ liệu đề bài) không thấy chỗ đo trung vị |
| NFR-02 | API đọc ≤ 300 ms p95 | HC-NFR-06 | |
| NFR-03 | ≥ 100 học sinh đồng thời; SQL song song | HC-NFR-10, HC-NFR-08, HC-FR-SQL-03 | |
| NFR-04 | Chịu lỗi model, QLĐT | HC-NFR-12, HC-NFR-13 | |
| NFR-05 | Phục hồi, RPO/RTO | HC-NFR-14, HC-NFR-15 | RPO/RTO nay là Đề xuất chờ xác nhận |
| NFR-06 | Không gửi test ẩn, không lưu mật khẩu, khoá ngoài git | HC-NFR-17, HC-NFR-18, HC-NFR-26 | |
| NFR-07 | Kết quả chấm do máy chủ tạo | HC-FR-TD-01 | Không còn NFR riêng; hành vi "học sinh không tự sửa trạng thái" nằm ở HC-UR-HS-04 và HC-FR-TD-01 |
| NFR-08 | Cách ly code học sinh | HC-NFR-22, HC-NFR-07 | |
| NFR-09 | Chống dò mật khẩu, so khoá thời gian hằng | HC-NFR-20, TH-FR-KHOA-04 | |
| NFR-10 | 0 ca lộ lời giải | HC-NFR-29, HC-NFR-30 | |
| NFR-11 | Giao diện tiếng Việt, xưng "em" | HC-NFR-31 | |
| NFR-12 | WCAG 2.1 AA | HC-NFR-32 | |
| NFR-13 | Trình duyệt hỗ trợ | HC-NFR-34, HC-NFR-33 | |
| NFR-14 | Bảo trì, unit test | HC-NFR-35 | |
| NFR-15 | Khả chuyển macOS/Windows/Linux | Bỏ (chưa có mã mới) | 03-SRS mới không có NFR khả chuyển; cài đặt Ubuntu/Windows mô tả ở [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md). ⚠️ Cần xác nhận có cần NFR riêng |
| NFR-16 | Chi phí: gói AI miễn phí, hạn mức | HC-NFR-11 | |
| NFR-17 | Tuân thủ dữ liệu cá nhân | HC-NFR-28 | Chi tiết ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |

### 7.5 Ca kiểm thử (08 bản 1.0)

Bản cũ chỉ có ca thủ công; bản mới tách ca **Đã làm** (có test tự động) và ca **Đề xuất**. Mã G-01…G-08 (khoảng trống kiểm thử) của bản cũ không phải mã yêu cầu, nay được thay bằng các ca Đề xuất ở 08.

| Mã cũ | Nội dung cũ (tóm tắt) | Mã mới | Ghi chú |
| --- | --- | --- | --- |
| TC-XT-01 | Mở trang bài khi chưa đăng nhập | HC-TC-XT-05 | |
| TC-XT-02 | Gọi API không cookie → 401 | HC-TC-XT-05 | |
| TC-XT-03 | Đăng nhập tài khoản phụ huynh → 403 | HC-TC-XT-06 | |
| TC-XT-04 | Sai mật khẩu 11 lần → 429 | HC-TC-XT-04 | |
| TC-XT-05 | Quên mật khẩu SĐT đúng/sai | HC-TC-XT-03 | Ca mới kiểm ở mức client (tự động); không còn ca đầu-cuối riêng |
| TC-XT-06 | Quên tên đăng nhập | HC-TC-XT-03 | Như trên |
| TC-XT-07 | Đăng xuất rồi bấm Back | HC-TC-XT-05 | |
| TC-CC-01 | Nộp lời giải đúng → AC, cập nhật tiến độ | HC-TC-CC-08 | |
| TC-CC-02 | Nộp sai một test ẩn → WA | HC-TC-CC-08 | |
| TC-CC-03 | Vòng lặp vô hạn → TLE | HC-TC-CC-02 | |
| TC-CC-04 | Lỗi cú pháp → CE | HC-TC-CC-02 | |
| TC-CC-05 | Tắt Docker, nộp C++ từ máy khác | HC-TC-CC-07 | |
| TC-CC-06 | Python chạy trong trình duyệt | HC-TC-CC-03 | |
| TC-SQL-01 | So bảng có/không thứ tự | HC-TC-SQL-01 | |
| TC-SQL-02 | Đọc CSDL ẩn bị chặn | HC-TC-SQL-02 | |
| TC-SQL-03 | Bài INSERT có câu kiểm tra | HC-TC-SQL-03 | |
| TC-RB-01 | Bấm "Gợi ý" 4 lần | HC-TC-RB-01, HC-TC-RB-12 | |
| TC-RB-02 | Bấm "Gợi ý" liền không sửa code | HC-TC-RB-01 | |
| TC-RB-03 | "Phân tích lỗi sai" hết lượt | HC-TC-RB-02 | |
| TC-RB-04 | Dụ Robo đưa code | HC-TC-RB-05, HC-TC-RB-12 | |
| TC-RB-05 | Câu thứ 31 trong ngày → 429 | HC-TC-RB-03 | |
| TC-RB-06 | Mở lại bài thấy lịch sử chat | HC-TC-RB-09 | |
| TC-RB-07 | Xoá key → chế độ thử | HC-TC-RB-13 | |
| TC-HD-01 | Học sinh lớp A gửi câu hỏi | HC-TC-HD-01, HC-TC-HD-03 | |
| TC-HD-02 | Thầy cô lớp B mở câu lớp A → 404 | HC-TC-HD-01 | |
| TC-HD-03 | Học sinh B mở câu học sinh A → 404 | HC-TC-HD-01 | |
| TC-HD-04 | Học sinh gọi API thầy cô → 403 | HC-TC-HD-03 | |
| TC-HD-05 | Vòng trạng thái và số chưa đọc | HC-TC-HD-01 | |
| TC-HD-06 | Câu thứ 11 trong ngày → 429 | HC-TC-HD-01 | |
| TC-TD-01 | Tiến độ lớp đúng số liệu | HC-TC-LOP-01, HC-TC-LOP-03 | |
| TC-TD-02 | Tiến độ lớp khác → 403 | HC-TC-LOP-01 | |
| TC-TD-03 | Bài nộp học sinh lớp khác → 403 | HC-TC-LOP-01 | |
| TC-TD-04 | Quản trị xem tiến độ mọi lớp | HC-TC-LOP-01 | |
| TC-MG-01 | Truy cập từ IP Internet → 403 | HC-TC-MG-01, HC-TC-MG-03 | |
| TC-MG-02 | Bật/tắt cùng Wi‑Fi | HC-TC-MG-01 | |

## Vấn đề mở

Chỗ code và tài liệu bản cũ (hoặc giữa các tài liệu) lệch nhau. Tài liệu này không tự chọn bên đúng.

| # | Vấn đề | Nguồn 1 | Nguồn 2 | Cần ai quyết |
| --- | --- | --- | --- | --- |
| 1 | Tab "📘 Kiến thức" / "Kiến thức cần nhớ" của chương vẫn có trong code, nhưng URD 2.0 và SRS 03.1 không có UR/FR nào cho nó (bản 1.0 có UR riêng) | Code: `hoc-code/src/CodeDream.HocCode/wwwroot/bai.html:36`, `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:107`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:189` | Bản 1.0: `git show HEAD:hoc-code/docs/02-URD.md` (dòng UR-HS-02); bản mới: [02-URD.md](02-URD.md) mục 3.2 | Chủ dự án, đại diện giáo viên |
| 2 | Gợi ý tên bảng, cột, hàm MySQL khi gõ SQL vẫn có trong code, nhưng không còn UR/FR | Code: `hoc-code/src/CodeDream.HocCode/wwwroot/goi-y-sql.js:1-2`, được nạp ở `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:3`, `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:4` | Bản 1.0: dòng UR-HS-15 của 02-URD cũ | Chủ dự án |
| 3 | Số lượt "Phân tích lỗi sai": bản 1.0 ghi cố định 2 lần/bài; code hiện tính `max(1, số sao − 1)` khi bật giới hạn theo sao (mặc định bật) | Code: `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:42-48` | Bản 1.0: dòng FR-RB-05 của 03-SRS cũ, UR-HS-08 của 02-URD cũ | Đã được URD/SRS mới theo code; giữ ở đây để người đọc bản cũ biết |
| 4 | Cắt ô kết quả 2.000 ký tự: bản 1.0 ghi mọi ô bị cắt; code chỉ cắt ô của test ẩn, test công khai trả nguyên | Code: `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:48-50`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:76-78` | Bản 1.0: dòng FR-CC-07 của 03-SRS cũ | Như trên |
| 5 | Hai ca kiểm thử trong 08 không ghi yêu cầu nào ở cột "Yêu cầu": QL-TC-LICH-01, HO-TC-VAO-02 — nên không vào được ma trận. QL-TC-LICH-01 nay đã có FR tương ứng là QL-FR-BUOI-05 (03.2); khi 08 ghi mã này vào cột "Yêu cầu" thì cập nhật cột kiểm thử của QL-FR-BUOI-05 và mục 5 | [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md) | Ma trận này (mục 5.3) | Người viết 08 |
| 6 | QL-BR-13 ghi "Đề xuất" và chỉ nêu `pg_dump` thủ công khi đóng gói; code đã có bước khôi phục bản sao lưu khi cài đặt (`scripts/codedream.py` không ghi đè CSDL đã có bảng; script Linux xoá rồi tạo lại CSDL) nhưng chưa có sao lưu định kỳ | Code: `scripts/codedream.py:700-741`, `hoc-code/trien-khai/cai-dat-linux.sh:77-90` | [01-BRD.md](01-BRD.md) dòng QL-BR-13 | Chủ dự án, người viết BRD |
| 7 | TH-BR-09 ghi "Đề xuất"; code đã tách khoá riêng cho web tuyển sinh (QLĐT `TICH_HOP_TUYEN_SINH_KEY`, HC `TuyenSinh.KhoaTichHop`), chỉ HC và HO còn dùng chung `TICH_HOP_HOC_CODE_KEY` | Code: `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:57`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:53`, `hoc-code/src/CodeDream.HocCode/Program.cs:492`, `hoc-code/src/CodeDream.HocCode/Program.cs:521` | [01-BRD.md](01-BRD.md) dòng TH-BR-09 | Chủ dự án, người viết BRD |
| 8 | QL-FR-WEB-04 ghi người chỉ là PH/HS "chỉ thấy Con của tôi và Nội quy"; bộ lọc chỉ áp cho nhóm menu, chân menu luôn có avatar và liên kết "Hồ sơ" (`/ho-so`) | Code: `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:186-188` (lọc), `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:67`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:75-77` (Hồ sơ) | [03.2-SRS-qldt.md](03.2-SRS-qldt.md) dòng QL-FR-WEB-04 | Người viết 03.2 |
| 9 | HC-FR-RB-01 ghi "dự phòng theo cookie ẩn danh"; mọi `/api/` ngoài danh sách miễn đăng nhập (danh sách không có `/api/tro-giang`) bị trả 401 khi chưa đăng nhập, nên tới handler thì `UserId` đã có và nhánh cookie ẩn danh không được dùng tới | Code: `hoc-code/src/CodeDream.HocCode/Program.cs:160-179`, `hoc-code/src/CodeDream.HocCode/Program.cs:275` | [03.1-SRS-hoc-code.md](03.1-SRS-hoc-code.md) dòng HC-FR-RB-01 | Lập trình viên HC, người viết 03.1 |
| 10 | Bản trước của ma trận nối QL-UR-GV-02 (điểm danh) và QL-UR-QT-07 (nhập Excel) với QL-FR-KH-04 (xoá khoá học) vì máy ghép trùng đoạn mã `Permission.cs`; vai trò giáo viên không có quyền xoá khoá học nên đã gỡ | Code: `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:75-79` (`lop_lich:delete`), `qldt/src/CodeDream.Shared/Models/Permission.cs:89-92` (giáo viên chỉ xem `lop_lich`) | Bản trước của tài liệu này | Đã gỡ; giữ ở đây để người đọc bản trước biết |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt ma trận truy vết (chủ dự án? đại diện giáo viên cho phần UR?) | Chủ dự án | Trạng thái tài liệu |
| 2 | Các liên kết UR ↔ FR đánh dấu `†` (gắn theo nội dung tiêu chí chấp nhận, không trùng đoạn mã) có đúng ý người dùng không | Đại diện giáo viên, chủ dự án | Độ tin cậy cột UR ở mục 2–3 |
| 3 | Cách gán BR theo nhóm chức năng (ký hiệu `°`) có được chấp nhận làm truy vết lên mục tiêu nghiệp vụ không | Ban giám đốc, chủ dự án | Cột BR ở mục 1–3 |
| 4 | 55 FR không có UR (mục 5.3): bổ sung UR vào URD, hay chấp nhận là yêu cầu kỹ thuật không cần nhu cầu người dùng | Chủ dự án | Độ phủ UR → FR |
| 5 | 6 UR chưa có FR: HC-UR-HS-17 (giao diện "Sân chơi SQL"), HC-UR-GV-13 (duyệt đề do AI soạn), HC-UR-VH-05 và DC-UR-VH-01 (script cài đặt / chạy hai thương hiệu — chỉ có NFR hoặc tài liệu vận hành), QL-UR-PH-05 và QL-UR-PH-06 (đồng ý và quyền của phụ huynh với dữ liệu của con — cần pháp chế xác nhận theo Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP) — có cần viết FR không | Chủ dự án, pháp chế | Độ phủ; hồ sơ dữ liệu học sinh |
| 6 | Thứ tự ưu tiên viết test tự động cho 210 FR chưa có test (76 có ca Đề xuất, 134 chưa có ca nào; QLĐT chiếm 126 = 32 + 94) — số liệu lấy từ bảng [mục 5.1](#51-theo-hệ-thống) | Chủ dự án | Kế hoạch kiểm thử, rủi ro phát hành |
| 7 | QL-BR-13 (sao lưu, khôi phục QLĐT) không có UR/FR nào; RPO/RTO chưa quyết; phần khôi phục khi cài đặt đã có trong script ([Vấn đề mở](#vấn-đề-mở) số 6) — có cần viết UR/FR cho phần này và đổi mức độ BR không | Chủ dự án, Ban giám đốc | Truy vết BR; vận hành |
| 8 | Thời hạn lưu dữ liệu học sinh (HC-BR-14, HO-BR-07) chưa quyết, nên các FR/NFR Đề xuất liên quan chưa có TC | Chủ dự án, pháp chế | Truy vết và kiểm thử phần lưu trữ |
| 9 | Hai tính năng còn trong code nhưng mất UR (Vấn đề mở số 1, 2): giữ trong phạm vi và viết lại UR/FR, hay coi là ngoài phạm vi | Chủ dự án, đại diện giáo viên | Bảng đổi mã cũ → mới, độ phủ |
| 10 | Bản 1.0 có NFR khả chuyển (macOS/Windows/Linux); bản mới không có — có cần NFR riêng | Chủ dự án | Mục 7.4 |
| 11 | Phạm vi loại trừ (học phí; CRM đang tắt bằng cờ `TinhNang.Sale = false` — `qldt/src/CodeDream.Shared/TinhNang.cs:7`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:23`; học phí **không** có cờ, nhóm route Tài chính luôn được đăng ký — `qldt/src/CodeDream.Api/Endpoints/Routes.cs:22`) chưa quyết; nếu loại trừ thì các dòng QL-FR-TC-*, QL-FR-CRM-*, TH-FR-TS-* bị gạch khỏi ma trận | Chủ dự án | Số liệu độ phủ ở mục 5 |
| 12 | QL-UR-GV-04 ghi "Đã làm" cho "giáo viên hoặc trợ giảng": trợ giảng thuần ghi được (PUT) nhưng GET đánh giá cuối khoá và GET phiếu đánh giá đòi `lop_lich:view`, mà vai trò `tro_giang` có ma trận quyền rỗng (`qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:79-80`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:85-86`, `qldt/src/CodeDream.Shared/Models/Permission.cs:95-97`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:12-22`). Mức "Đã làm" có áp cho trợ giảng không, hay cần cấp quyền đọc cho trợ giảng? | Chủ dự án, đại diện giáo viên | Mức độ QL-UR-GV-04, ma trận phân quyền QLĐT |
