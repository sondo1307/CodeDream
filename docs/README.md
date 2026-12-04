# Bộ tài liệu dự án · Hệ sinh thái CodeDream

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | TL-README (⚠️ Cần xác nhận: quy ước mã tài liệu chung, xem [Câu hỏi mở](#câu-hỏi-mở) số 2) |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026 của `hoc-code/docs/README.md`) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án, đại diện giáo viên (tên chưa được đưa, [Câu hỏi mở](#câu-hỏi-mở) số 1) |
| Trạng thái | Bản nháp chờ duyệt |
| Người đọc chính | Mọi người: đây là cửa vào bộ tài liệu |
| Phạm vi code | `hoc-code/`, `qldt/`, `hoc-online/`, `scripts/`, `compose.yaml`, `docs/` — cây làm việc nhánh `gop-monorepo` ngày 02/12/2026, gồm cả thay đổi chưa commit (theo `git status --short`: các file trong `docs/` ở trạng thái thêm mới hoặc chưa theo dõi, ví dụ `docs/03.1-SRS-hoc-code.md`, `docs/adr/0009-monorepo-ba-he-thong.md`, `docs/cong-cu/`) |

## Phạm vi

Tài liệu này là **mục lục** của bộ tài liệu chính thức trong `docs/`, dùng chung cho cả hệ sinh thái CodeDream. Nó nêu:

1. hệ thống nào nằm trong phạm vi và tiền tố mã của từng hệ thống (mục 1);
2. chuẩn tham chiếu (mục 2);
3. danh mục mọi tài liệu, kèm người đọc chính (mục 3) và quan hệ giữa chúng (mục 4);
4. quy ước mã, quy ước nguồn `file:dòng`, mức độ "Đã làm" / "Đề xuất" (mục 5);
5. cách chạy script kiểm tra tài liệu (mục 6);
6. lộ trình đọc trong 1 ngày cho lập trình viên mới (mục 7);
7. quy trình duyệt tài liệu (mục 8).

Tài liệu này **không định nghĩa mã yêu cầu nào**. Các ví dụ mã bên dưới đặt trong khối code để không bị hiểu là tham chiếu. `README.md` ở gốc repo là hướng dẫn cài và chạy cả hệ sinh thái (`README.md:1-20`); README của web học code trỏ về bộ `docs/` này (`hoc-code/README.md:5`), còn README gốc **chưa có liên kết** tới `docs/README.md` (xem [Vấn đề mở](#vấn-đề-mở) số 6). Bộ `docs/` là tài liệu chính thức.

Bản 1.0 chỉ viết cho web học code (Robo): tiêu đề bản cũ là "Bộ tài liệu dự án · CodeDream Học Code (Robo)" (dòng 1 của bản HEAD, xem bằng `git show HEAD:hoc-code/docs/README.md`). Bản 2.0 mở rộng cho monorepo ba hệ thống (theo [ADR-0009](adr/0009-monorepo-ba-he-thong.md)), thêm DeepCode và phần tích hợp với web tuyển sinh, đổi mã yêu cầu sang dạng có tiền tố hệ thống.

---

## 1. Hệ thống trong phạm vi

| Hệ thống | Thư mục | Tiền tố mã | Ghi chú | Nguồn |
| --- | --- | --- | --- | --- |
| Web học code HocCode (trợ giảng AI "Robo"), phần dùng chung hai thương hiệu | `hoc-code/` | `HC` | ASP.NET Core; điểm vào `hoc-code/src/CodeDream.HocCode/Program.cs` | `CodeDream.slnx:2-5`, `README.md:7`, `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:1` (`Sdk="Microsoft.NET.Sdk.Web"`) |
| DeepCode | cùng mã `hoc-code/` (và cùng mã QLĐT, lớp online), khác cấu hình | `DC` (chỉ phần riêng DeepCode) | Cổng, tên, thư mục dữ liệu, file khoá riêng. Web học code: `appsettings.DeepCode.json`, `api-keys.deepcode.json`; QLĐT: `qldt/src/CodeDream.Api/.env.deepcode`, CSDL `deepcode_qldt`; lớp online: môi trường `DeepCode`, `bi-mat.DeepCode.json` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2-15`, `scripts/codedream.py:83-87`, `README.md:16` |
| QLĐT — quản lý đào tạo | `qldt/` | `QL` | API PostgreSQL + web Blazor WebAssembly + app di động (.NET MAUI, nằm ngoài solution chung) | `CodeDream.slnx:10-16`, `qldt/README.md:19`, `qldt/README.md:48` |
| Lớp học online HocOnline | `hoc-online/` | `HO` | LiveKit, giám sát AI chạy trong trình duyệt học sinh | `CodeDream.slnx:6-9`, `README.md:8` (LiveKit), `hoc-online/src/CodeDream.HocOnline/appsettings.json:20` (khối cấu hình `LiveKit`), `README.md:61-66` (giám sát AI trong trình duyệt) |
| Tích hợp giữa các hệ thống, kể cả web tuyển sinh | phía nhận nằm trong `qldt/` và `hoc-code/` | `TH` | Web tuyển sinh **không có mã trong repo**; chỉ có API tích hợp phía QLĐT và HocCode | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:13-17`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:24-27` |

Cổng mặc định của từng thương hiệu (Đã làm, `scripts/codedream.py:80-87`):

| Thương hiệu | Web QLĐT | API QLĐT | Web học code | Lớp online | CSDL |
| --- | --- | --- | --- | --- | --- |
| CodeDream | 3000 | 8080 | 3100 | 3300 | `codedream_qldt` |
| DeepCode | 4000 | 4080 | 4100 | 4300 | `deepcode_qldt` |

---

## 2. Chuẩn tham chiếu

| Chuẩn | Dùng cho | Áp dụng ở |
| --- | --- | --- |
| ISO/IEC/IEEE 29148:2018 (kỹ thuật yêu cầu) | Cấu trúc BRD → URD (StRS) → SRS, cách viết yêu cầu kiểm chứng được, thuộc tính yêu cầu | 01, 02, 03, 03.1–03.4, 04.x, 06.x, 07.x |
| IIBA BABOK v3 | Phân tích nghiệp vụ, bên liên quan, phạm vi | 01, 02 |
| ISO/IEC 25010:2023 (chất lượng sản phẩm) | Phân loại yêu cầu phi chức năng | 03 (toàn bộ NFR), 08, 10 |
| ISO/IEC/IEEE 12207 · 15289 | Vòng đời và danh mục tài liệu dự án | README này, 11 |
| ISO/IEC/IEEE 29119-3 | Kế hoạch kiểm thử, đặc tả ca kiểm thử, báo cáo | 08 |
| C4 model · arc42 | Mô tả kiến trúc; khái niệm xuyên suốt (dữ liệu, API) | 05, 06.x, 07.x |
| OWASP ASVS 4.0 mức L1 · OWASP Top 10 | Yêu cầu và rà soát bảo mật, kiểm soát truy cập | 04.x, 07.x, 08, 10, 11 (checklist review) |
| Luật Bảo vệ dữ liệu cá nhân 2025, Nghị định 13/2023/NĐ-CP | Dữ liệu cá nhân, nhất là của trẻ em. Bộ tài liệu chỉ tóm tắt kỹ thuật, **cần pháp chế xác nhận** | 06.x, 10, các biểu mẫu dữ liệu trong `mau/` |
| Conventional Commits · SemVer · Keep a Changelog | Quy trình mã nguồn và phát hành. Keep a Changelog và SemVer: **Đã làm** một phần — nhật ký thay đổi web học code ghi theo hai chuẩn này (`hoc-code/CHANGELOG.md:3`); QLĐT và lớp học online chưa có nhật ký. Conventional Commits: **Đề xuất**, chưa áp dụng — thông điệp commit gần đây không theo dạng `<loại>: <mô tả>` (ví dụ `bdc2330` "1", `af77e6c` "sửa chỉ xem được...", theo `git log`). Chi tiết ở [11-quy-trinh-phat-trien.md](11-quy-trinh-phat-trien.md) | 11 |

---

## 3. Danh mục tài liệu

### 3.1 Tài liệu chính

| Số | Tài liệu | Trả lời câu hỏi | Người đọc chính | Mã định nghĩa ở đây |
| --- | --- | --- | --- | --- |
| 00 | [Thuật ngữ và viết tắt](00-thuat-ngu.md) | Từ này nghĩa là gì; quy ước mã chi tiết (mục 8 của tài liệu) | Mọi người | Không |
| 01 | [BRD · Yêu cầu nghiệp vụ](01-BRD.md) | Vì sao làm, cho ai, đo thành công thế nào, phạm vi | **Ban giám đốc (duyệt)**, chủ dự án | BR |
| 02 | [URD · Yêu cầu người dùng](02-URD.md) | Từng nhóm người dùng (học sinh, giáo viên, phụ huynh, quản lý, nhân viên, vận hành, hệ thống ngoài...) cần làm được gì | **Giáo viên (duyệt)**, ban giám đốc, lập trình viên mới | UR |
| 03 | [SRS · phần chung](03-SRS.md) | Mục đích, giao diện ngoài, ràng buộc, **toàn bộ yêu cầu phi chức năng** | Lập trình viên, kiểm thử | NFR |
| 03.1 | [SRS web học code](03.1-SRS-hoc-code.md) | Yêu cầu chức năng web học code (chung) và phần riêng DeepCode | Lập trình viên, kiểm thử | FR (`HC`, `DC`) |
| 03.2 | [SRS QLĐT](03.2-SRS-qldt.md) | Yêu cầu chức năng QLĐT (API, web, app di động) | Lập trình viên, kiểm thử | FR (`QL`) |
| 03.3 | [SRS lớp học online](03.3-SRS-hoc-online.md) | Yêu cầu chức năng HocOnline, giám sát AI | Lập trình viên, kiểm thử | FR (`HO`) |
| 03.4 | [SRS tích hợp](03.4-SRS-tich-hop.md) | Yêu cầu chức năng giữa các hệ thống, kể cả web tuyển sinh | Lập trình viên, hệ thống tích hợp | FR (`TH`) |
| 04 | [Ma trận phân quyền · tổng quan](04-ma-tran-phan-quyen.md) | Vai trò chung, một tài khoản QLĐT dùng ở các hệ thống ra sao | Lập trình viên, bảo mật, quản lý | Không |
| 04.1 | [Phân quyền web học code](04.1-PQ-hoc-code.md) | Ai được gọi route, xem trang, đọc dữ liệu nào ở HocCode | Lập trình viên, bảo mật | Không |
| 04.2 | [Phân quyền QLĐT](04.2-PQ-qldt.md) | Quyền theo vai trò trên mọi route `/api/v1` và trang Blazor | Lập trình viên, bảo mật, quản lý | Không |
| 04.3 | [Phân quyền lớp học online](04.3-PQ-hoc-online.md) | Quyền route, phòng LiveKit, cảnh báo AI, chat lớp | Lập trình viên, bảo mật | Không |
| 05 | [SAD · Kiến trúc](05-kien-truc.md) | Hệ sinh thái gồm khối nào, nối với nhau ra sao (C4, arc42) | Lập trình viên, vận hành | Không |
| 06 | [Thiết kế dữ liệu · tổng quan](06-thiet-ke-du-lieu.md) | Dữ liệu nào ở hệ thống nào, dữ liệu đi qua tích hợp, dữ liệu cá nhân | Lập trình viên, vận hành, pháp chế | Không |
| 06.1 | [Dữ liệu web học code](06.1-DL-hoc-code.md) | File JSON/JSONL, thư mục dữ liệu theo thương hiệu | Lập trình viên, vận hành | Không |
| 06.2 | [Dữ liệu QLĐT](06.2-DL-qldt.md) | Bảng PostgreSQL, migration, file đính kèm | Lập trình viên, vận hành, pháp chế | Không |
| 06.3 | [Dữ liệu lớp học online](06.3-DL-hoc-online.md) | Dữ liệu ở trình duyệt, bộ nhớ, đĩa, LiveKit; dữ liệu không rời máy học sinh | Lập trình viên, vận hành, pháp chế | Không |
| 07 | [Đặc tả API · phần chung](07-dac-ta-api.md) | Quy ước chung, xác thực, mã lỗi | Lập trình viên, hệ thống tích hợp | Không |
| 07.1 | [API web học code](07.1-API-hoc-code.md) | Mọi route `/api/...` của HocCode | Lập trình viên | Không |
| 07.2 | [API QLĐT](07.2-API-qldt.md) | Mọi route `/health`, `/api/v1/...` của QLĐT | Lập trình viên | Không |
| 07.3 | [API lớp học online](07.3-API-hoc-online.md) | Mọi route của HocOnline | Lập trình viên | Không |
| 07.4 | [API tích hợp](07.4-API-tich-hop.md) | Lời gọi máy chủ gọi máy chủ, đặc tả ở cả bên gọi và bên nhận | Lập trình viên, đối tác tích hợp | Không |
| 08 | [Kế hoạch kiểm thử](08-ke-hoach-kiem-thu.md) | Kiểm gì, bằng cách nào, khi nào là đạt | Kiểm thử, lập trình viên | TC |
| 09 | [Triển khai và vận hành](09-trien-khai-van-hanh.md) | Cài, chạy, sao lưu, xử lý sự cố | Vận hành | Không |
| 10 | [Bảo mật, dữ liệu cá nhân và rủi ro](10-bao-mat-va-rui-ro.md) | Mối đe doạ, biện pháp, sổ rủi ro, hồ sơ dữ liệu học sinh | Ban giám đốc, lập trình viên, pháp chế / đối tác / cơ quan quản lý | RR |
| 11 | [Quy trình phát triển](11-quy-trinh-phat-trien.md) | Nhánh, commit, test, review, Definition of Done, ngày đầu của người mới | Lập trình viên | Không |
| 12 | [RTM · Ma trận truy vết](12-ma-tran-truy-vet.md) | Mục tiêu nghiệp vụ → yêu cầu → code → kiểm thử; bảng đổi mã cũ → mã mới | Chủ dự án, kiểm thử | Không (chỉ liên kết) |

### 3.2 Hồ sơ quyết định kiến trúc (ADR)

Mục lục, quy tắc và quan hệ giữa các ADR: [adr/README.md](adr/README.md). Người đọc chính: lập trình viên.

| ADR | Quyết định | Trạng thái (ghi trong file) |
| --- | --- | --- |
| [0000](adr/0000-mau.md) | Mẫu ADR | — |
| [0001](adr/0001-dung-tai-khoan-qldt.md) | Dùng tài khoản và vai trò của QLĐT | Đã chấp nhận; mở rộng bởi 0013 |
| [0002](adr/0002-robo-khong-giu-loi-giai.md) | Robo không bao giờ có lời giải | Đã chấp nhận |
| [0003](adr/0003-luu-file-json.md) | Lưu dữ liệu nghiệp vụ web học code bằng file JSON/JSONL | Đã chấp nhận |
| [0004](adr/0004-hop-cach-ly-docker.md) | Chạy code học sinh trong container Docker không mạng | Đã chấp nhận |
| [0005](adr/0005-nhieu-nha-cung-cap-ai-3-nac.md) | Nhiều nhà cung cấp AI, chia 3 nấc model | Đã chấp nhận |
| [0006](adr/0006-truy-cap-qua-tailscale.md) | Không mở ra Internet; học sinh ở xa vào qua Tailscale | Đã chấp nhận; nới bởi 0010 |
| [0007](adr/0007-web-deepcode-cung-ma-nguon.md) | DeepCode là nhánh `deepcode` kế thừa CodeDream | Bị thay thế bởi 0008 |
| [0008](adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md) | Một repo, thương hiệu bằng cấu hình | Đã chấp nhận |
| [0009](adr/0009-monorepo-ba-he-thong.md) | Monorepo ba hệ thống, một bộ tài liệu chung ở `docs/` | Đã chấp nhận cho phần đã commit (thêm `hoc-online/`); phần chuyển tài liệu sang `docs/` và đưa `qldt/tests/` vào solution chưa commit (`docs/adr/0009-monorepo-ba-he-thong.md:3`) |
| [0010](adr/0010-mo-internet-qua-funnel-cloudflare.md) | Mở web học code ra Internet qua Tailscale Funnel / Cloudflare Tunnel, mặc định tắt | Đã chấp nhận |
| [0011](adr/0011-hoc-online-dung-livekit.md) | Lớp học online dùng LiveKit tự cài | Đã chấp nhận |
| [0012](adr/0012-giam-sat-ai-trong-trinh-duyet.md) | Giám sát AI chạy trong trình duyệt học sinh, bỏ sidecar | Đã chấp nhận |
| [0013](adr/0013-hoc-online-xac-thuc-qldt.md) | Lớp học online xác thực bằng tài khoản QLĐT | Đã chấp nhận |
| [0014](adr/0014-khoa-tich-hop-may-chu.md) | Tích hợp máy chủ gọi máy chủ bằng khoá chung trong header `X-Tich-Hop-Key` | Đã chấp nhận |

### 3.3 Biểu mẫu

Danh mục và quy tắc điền: [mau/README.md](mau/README.md). Người đọc chính: mọi người.

| Biểu mẫu | Dùng khi |
| --- | --- |
| [Yêu cầu thay đổi](mau/yeu-cau-thay-doi.md) | Muốn thêm, sửa, bỏ một yêu cầu, quyền, API, hạ tầng; hoặc khi tài liệu và code lệch nhau |
| [Báo lỗi](mau/bao-loi.md) | Hành vi sai so với yêu cầu |
| [Biên bản nghiệm thu](mau/bien-ban-nghiem-thu.md) | Kết thúc đợt thí điểm hoặc trước khi phát hành rộng |
| [Phiếu yêu cầu của chủ thể dữ liệu](mau/yeu-cau-chu-the-du-lieu.md) | Học sinh, phụ huynh, giáo viên, khách tiềm năng yêu cầu xem, sửa, xoá, rút đồng ý về dữ liệu cá nhân |
| [Biên bản sự cố dữ liệu cá nhân](mau/bien-ban-su-co-du-lieu.md) | Dữ liệu cá nhân bị lộ, mất, sửa trái phép hoặc nghi ngờ như vậy |
| [Đánh giá tác động xử lý dữ liệu (DPIA tóm tắt)](mau/danh-gia-tac-dong-du-lieu.md) | Trước khi thêm luồng xử lý dữ liệu cá nhân mới (cần pháp chế xác nhận) |

### 3.4 Công cụ và tài liệu làm việc

| Đường dẫn | Là gì | Người đọc chính |
| --- | --- | --- |
| [cong-cu/kiem-tra-tai-lieu.cs](cong-cu/kiem-tra-tai-lieu.cs) | Script kiểm tra nhất quán bộ tài liệu (mục 6), không sửa file nào | Người viết và người duyệt tài liệu, CI |
| `_khao-sat/` | Bản khảo sát code dùng làm bản đồ khi viết tài liệu (hoc-code, deepcode, qldt-api, qldt-ui, hoc-online, tich-hop, van-hanh) và log chạy test `test-hoc-code.log`, `test-qldt.log`, `test-hoc-online.log` (ngày chạy 2026-12-02 chỉ ghi trong `docs/_khao-sat/test-hoc-code.log:1`; hai log còn lại không ghi ngày). **Không phải tài liệu chính thức**; script kiểm tra bỏ qua thư mục bắt đầu bằng `_` (`docs/cong-cu/kiem-tra-tai-lieu.cs:42-44`) | Người viết tài liệu |

### 3.5 Tài liệu riêng của từng hệ thống (ngoài `docs/`)

| File | Nội dung |
| --- | --- |
| [README gốc](../README.md) | Cài và chạy cả hệ sinh thái bằng một lệnh, chuyển dữ liệu sang máy mới |
| [hoc-code/README.md](../hoc-code/README.md), [hoc-code/CHANGELOG.md](../hoc-code/CHANGELOG.md) | Hướng dẫn nhanh và lịch sử thay đổi web học code |
| [qldt/README.md](../qldt/README.md) | Hướng dẫn nhanh QLĐT, app di động |
| [qldt/docs/](../qldt/docs/) | Ghi chú tính năng QLĐT: nhập dữ liệu từ Excel (`qldt/docs/huong-dan-import.md:1`), lưu file đánh giá (`qldt/docs/luu-file-danh-gia.md:1`), nhắc tự động qua Zalo OA (`qldt/docs/nhac-tu-dong.md:1`), giờ vào lớp và trừ lương giáo viên (`qldt/docs/tru-luong-gv.md:1`) |
| [hoc-online/README.md](../hoc-online/README.md), [hoc-online/docs/thiet-ke.md](../hoc-online/docs/thiet-ke.md) | Hướng dẫn nhanh và thiết kế chi tiết lớp học online |

Khi các file này và bộ `docs/` lệch nhau, ghi vào mục "Vấn đề mở" của tài liệu liên quan (mục 5.5).

---

## 4. Quan hệ giữa các tài liệu

```
01 BRD  (<HỆ>-BR: mục tiêu nghiệp vụ)
 └─► 02 URD  (<HỆ>-UR-<ACTOR>: người dùng cần gì)
      └─► 03 SRS (<HỆ>-NFR phi chức năng)  +  03.1–03.4 (<HỆ>-FR-<MODULE> chức năng)
           ├─► 04/04.x phân quyền · 05 kiến trúc · 06/06.x dữ liệu · 07/07.x API   (thiết kế)
           ├─► 08 kế hoạch kiểm thử (<HỆ>-TC-<MODULE>)
           └─► 10 bảo mật và rủi ro (<HỆ>-RR)
09 vận hành, 11 quy trình phát triển, adr/ giải thích "vì sao" và "làm thế nào".
12 RTM nối mọi mã trên với nhau và với file code.
```

---

## 5. Quy ước

### 5.1 Mã yêu cầu: tiền tố hệ thống

Định dạng: `<HỆ>-<LOẠI>-<...>-<số 2 chữ số>`, chỉ chữ in hoa, số và gạch ngang. Chi tiết và danh sách viết tắt: [00-thuat-ngu.md, mục 8](00-thuat-ngu.md#8-quy-ước-mã-và-mức-độ-trong-bộ-tài-liệu).

| Phần | Giá trị |
| --- | --- |
| `<HỆ>` | `HC` web học code (phần chung hai thương hiệu) · `DC` riêng DeepCode · `QL` QLĐT · `HO` lớp học online · `TH` tích hợp giữa các hệ thống, kể cả web tuyển sinh |
| `<LOẠI>` | `BR` nghiệp vụ · `UR-<ACTOR>` yêu cầu người dùng · `FR-<MODULE>` chức năng · `NFR` phi chức năng · `TC-<MODULE>` ca kiểm thử · `RR` rủi ro |
| `<ACTOR>` | `HS` học sinh · `GV` giáo viên · `PH` phụ huynh · `QT` quản trị · `QL` quản lý · `NV` nhân viên · `VH` vận hành · `HT` hệ thống ngoài... (danh sách đầy đủ ở tài liệu 00) |

Ví dụ hình thức (chỉ minh hoạ định dạng):

```
HC-BR-01        QL-UR-GV-03        HO-FR-AI-02        TH-FR-TS-01
HC-NFR-05       QL-TC-LOP-01       HC-RR-03
```

Script kiểm tra chỉ ràng buộc phần `<HỆ>` (5 tiền tố trên) và `<LOẠI>` (6 loại trên); phần sau chỉ cần là một hoặc nhiều đoạn chữ in hoa/số nối bằng gạch ngang (`docs/cong-cu/kiem-tra-tai-lieu.cs:26-29`). Script **không** kiểm `<ACTOR>` / `<MODULE>` có thuộc danh sách hay không, không kiểm UR có actor, và không bắt số cuối đủ 2 chữ số: các điểm này do người duyệt kiểm.

### 5.2 Một mã, một nơi định nghĩa

| Loại mã | Tài liệu sở hữu (nơi duy nhất được định nghĩa) |
| --- | --- |
| BR | [01-BRD.md](01-BRD.md) |
| UR | [02-URD.md](02-URD.md) |
| FR | [03.1](03.1-SRS-hoc-code.md) (`HC`, `DC`), [03.2](03.2-SRS-qldt.md) (`QL`), [03.3](03.3-SRS-hoc-online.md) (`HO`), [03.4](03.4-SRS-tich-hop.md) (`TH`) |
| NFR | [03-SRS.md](03-SRS.md) |
| TC | [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md) |
| RR | [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |

- **Định nghĩa** = mã đứng ở ô đầu tiên của một dòng bảng markdown, hoặc đứng đầu một tiêu đề. Ở mọi chỗ khác chỉ được nhắc tới mã đã định nghĩa. README này, tài liệu 00 và 12 không định nghĩa mã. Script không ghi nhận định nghĩa trong mọi file tên `README.md` (kể cả `adr/README.md`, `mau/README.md`), mọi file tên bắt đầu bằng `00-` và file 12 (`docs/cong-cu/kiem-tra-tai-lieu.cs:59`): mã đặt ở đầu dòng bảng trong các file này bị coi là tham chiếu, script không báo "định nghĩa sai chỗ".
- Không dùng mã kiểu cũ không tiền tố (bản 1.0). Bảng đổi mã cũ → mới chỉ nằm trong [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md).
- Liên kết chéo giữa các mã (BR ↔ UR ↔ FR/NFR ↔ TC ↔ RR) do [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md) đảm nhận; mọi mã UR, FR phải có trong đó.
- Mã không tái sử dụng. Yêu cầu bỏ đi thì đánh dấu `~~Huỷ~~` kèm ngày, không xoá dòng (giữ từ bản 1.0).

### 5.3 Nguồn `file:dòng`

Mọi yêu cầu, giới hạn, con số, quyền, hành vi ghi trong tài liệu phải kèm nguồn trong code:

- Dạng `đường/dẫn/tính/từ/gốc/repo.cs:dòng` hoặc `...:dòng-dòng`, dấu `/` xuôi, đường dẫn đầy đủ tính từ gốc repo. Ví dụ: `hoc-code/src/CodeDream.HocCode/Program.cs:242` (nhóm route `/api` của web học code).
- Người viết tự mở file để lấy số dòng; không chép số dòng từ khảo sát mà không kiểm.
- Code đang ở cây làm việc chưa commit thì số dòng có thể đổi khi commit; tài liệu nào dựa vào code chưa commit ghi rõ ở bảng thông tin đầu tài liệu.
- Script kiểm tra báo lỗi `NGUON` khi file không có hoặc số dòng vượt quá độ dài file (mục 6). Script **không** kiểm nội dung dòng có đúng ý hay không: việc này thuộc người duyệt. Script cũng chỉ nhận trích dẫn có ít nhất một thư mục trong đường dẫn và có đuôi file thuộc danh sách cố định (`docs/cong-cu/kiem-tra-tai-lieu.cs:32-33`), nên trích dẫn tới file ở gốc repo (ví dụ `README.md`, `global.json`, `run.sh`, `CodeDream.slnx`) và file đuôi khác (ví dụ `.log`) **không được kiểm**.

### 5.4 Mức độ, ưu tiên, trạng thái

| Thuộc tính | Giá trị | Ý nghĩa |
| --- | --- | --- |
| Mức độ | **Đã làm** | Có trong code, kèm nguồn `file:dòng` |
| | **Đề xuất** | Chưa có trong code; chỉ có hiệu lực khi được duyệt |
| Ưu tiên (MoSCoW) | `M` / `S` / `C` / `W` | Bắt buộc / nên có / có thì tốt / không làm ở giai đoạn này |
| Vòng đời một yêu cầu | Đề xuất → Đã duyệt → Đã làm → Đã kiểm thử | Giữ từ bản 1.0 |

"Đã làm" và "Đề xuất" luôn tách thành cột hoặc nhóm riêng, không trộn trong cùng một câu. Bộ tài liệu bản 2.0 được viết ngược từ code đang chạy (nhánh `gop-monorepo`, ngày 02/12/2026), nên phần lớn mục là "Đã làm"; mọi biện pháp, quy trình chưa có trong code ghi "Đề xuất".

### 5.5 Câu hỏi mở và Vấn đề mở

- Chỗ code không trả lời được: ghi `⚠️ Cần xác nhận: <câu hỏi>` tại chỗ và gom vào mục **"## Câu hỏi mở"** cuối tài liệu (bảng: số, câu hỏi, ai trả lời, ảnh hưởng). Script báo lỗi `CHM` nếu thiếu mục này (`docs/cong-cu/kiem-tra-tai-lieu.cs:200-202`).
- Code và README / tài liệu cũ lệch nhau: ghi vào mục **"## Vấn đề mở"**, nêu cả hai nguồn, không tự chọn bên đúng. Khi quyết định, dùng [mẫu yêu cầu thay đổi](mau/yeu-cau-thay-doi.md) rồi sửa bên còn lại trong cùng một PR.
- Quyết định chủ dự án chưa đưa (người duyệt, thời hạn lưu dữ liệu học sinh, thứ tự ưu tiên rủi ro, phạm vi loại trừ) luôn được ghi "⚠️ Cần xác nhận", không suy đoán.
- Nội dung pháp lý (Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP) chỉ là tóm tắt kỹ thuật, đánh dấu "cần pháp chế xác nhận".

### 5.6 Ngôn ngữ, đường dẫn API, liên kết

- Tiếng Việt có dấu, markdown. Tên trong code giữ nguyên (`BaiNopStore`, `TichHopTuyenSinhEndpoints`...).
- API viết đường dẫn đầy đủ kèm phương thức, tham số trong `{}`, ví dụ `GET /api/v1/hoc-vien/{id}`. Mọi route trong code phải có trong tài liệu 07.x (đặc tả API) và 04.x (phân quyền) của hệ thống chứa nó. Script kiểm tra chỉ bảo đảm một phần quy ước này (xem nhóm `API` ở mục 6); phần còn lại do người duyệt kiểm.
- Liên kết nội bộ dùng đường dẫn tương đối; liên kết tới mục (`#...`) phải đúng slug tiêu đề kiểu GitHub.

---

## 6. Script kiểm tra tài liệu

**Đã làm.** Chạy từ gốc repo (cần .NET SDK 10, ghim ở `global.json:3`; script là một file `.cs` chạy thẳng bằng `dotnet run <file>.cs`, không có file dự án `.csproj` đi kèm trong `docs/cong-cu/` — `docs/cong-cu/kiem-tra-tai-lieu.cs:2`):

```
dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs
```

Script tự tìm gốc repo bằng file `CodeDream.slnx`, quét mọi `*.md` trong `docs/` (trừ thư mục bắt đầu bằng `.` hoặc `_`), không sửa file nào; thoát mã 0 khi không lỗi, 1 khi có lỗi (tìm gốc repo: `docs/cong-cu/kiem-tra-tai-lieu.cs:17-22`; không sửa file, cách chạy, mã thoát: `docs/cong-cu/kiem-tra-tai-lieu.cs:1-3`; lọc file: `docs/cong-cu/kiem-tra-tai-lieu.cs:42-44`; trả mã thoát: `docs/cong-cu/kiem-tra-tai-lieu.cs:207`). Các nhóm lỗi (`docs/cong-cu/kiem-tra-tai-lieu.cs:5-11`):

| Nhóm | Kiểm gì |
| --- | --- |
| `MA` | Mọi mã được tham chiếu đều được định nghĩa; không định nghĩa một mã hai lần; không dùng mã kiểu cũ không tiền tố. Giới hạn: bộ dò mã kiểu cũ chỉ bắt các loại BR, UR, FR, NFR, TC — **không bắt mã rủi ro kiểu cũ** (`docs/cong-cu/kiem-tra-tai-lieu.cs:30`); file 12 được miễn kiểm mã kiểu cũ vì chứa bảng đổi mã (`docs/cong-cu/kiem-tra-tai-lieu.cs:71`). **Đề xuất**: thêm loại RR vào bộ dò |
| `RTM` | Mọi mã UR, FR được định nghĩa đều có trong 12-ma-tran-truy-vet.md |
| `LIENKET` | Mọi liên kết nội bộ (file và `#mục`) đều mở được |
| `NGUON` | Trích dẫn `đường-dẫn:dòng` trỏ tới file có thật (tính từ gốc repo) và dòng nằm trong file. Giới hạn: chỉ nhận đường dẫn có ít nhất một thư mục và đuôi file trong danh sách cố định, nên trích dẫn file ở gốc repo không được kiểm (`docs/cong-cu/kiem-tra-tai-lieu.cs:32-33`). **Đề xuất**: mở rộng biểu thức chính quy |
| `API` | Đường dẫn của route trong code (`MapGet/Post/Put/Delete/Patch/MapHub`) có xuất hiện trong 07*.md và 04*.md. Giới hạn: chỉ bắt route viết bằng chuỗi literal dạng `biến.MapXxx("...")` trong `hoc-code/src`, `qldt/src`, `hoc-online/src` (`docs/cong-cu/kiem-tra-tai-lieu.cs:34`, `docs/cong-cu/kiem-tra-tai-lieu.cs:174-179`); chỉ so đường dẫn, **không so phương thức HTTP** (`docs/cong-cu/kiem-tra-tai-lieu.cs:193-196`); đường dẫn chỉ cần xuất hiện ở bất kỳ file 07*/04* nào, kể cả trong văn xuôi hay tài liệu của hệ thống khác (`docs/cong-cu/kiem-tra-tai-lieu.cs:170-173`). Ba điểm mù khác: (1) **mất tiền tố nhóm khi nhóm được truyền sang hàm khác** — tiền tố chỉ dựng từ `MapGroup` trong cùng file (`docs/cong-cu/kiem-tra-tai-lieu.cs:181-184`, `docs/cong-cu/kiem-tra-tai-lieu.cs:189`), nên route khai báo trong hàm nhận `RouteGroupBuilder` làm tham số bị đem so dưới dạng ngắn; ví dụ lớp học online tạo nhóm `/api/lop/{id:guid}` (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:55`) rồi truyền sang `MapDiemDanh`, `MapBang`, `MapTrinhChieu`, `MapThuMuc`, `MapThietBi` (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:482-486`), nên `GET /api/lop/{id}/diem-danh` (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:9-11`) chỉ được so như `/diem-danh` và qua kiểm tra khi chuỗi ngắn đó xuất hiện như một đường dẫn riêng ở bất kỳ file 07*/04* nào (`docs/cong-cu/kiem-tra-tai-lieu.cs:170-171`, `docs/cong-cu/kiem-tra-tai-lieu.cs:193-196`) — biểu thức chính quy lấy đường dẫn khớp tham lam, không chồng nhau, bắt đầu từ dấu `/` đầu tiên, nên việc ghi đường dẫn đầy đủ `/api/lop/{id}/diem-danh` trong tài liệu **không** sinh ra chuỗi `/diem-danh` (`docs/cong-cu/kiem-tra-tai-lieu.cs:171`); route chỉ qua khi tài liệu có chuỗi `/diem-danh` không nằm nối tiếp trong một đường dẫn dài hơn; (2) **không quét `MapMethods`** (`docs/cong-cu/kiem-tra-tai-lieu.cs:34`), nên `PUT /api/che-do-thu` và `POST /api/che-do-thu` (`hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:80`) không được kiểm; (3) **chỉ quét file `.cs`** (`docs/cong-cu/kiem-tra-tai-lieu.cs:177`), nên các địa chỉ trang Blazor `@page` (35 chỉ thị `@page` trong 34 trang `.razor`, tất cả nằm trong `qldt/src` — `hoc-code/src` và `hoc-online/src` không có; trang `qldt/src/CodeDream.Ui/Pages/DonNghiGvPage.razor:1-2` khai hai địa chỉ; ví dụ `qldt/src/CodeDream.Ui/Pages/Login.razor:1`), trang tĩnh `wwwroot/*.html` (thư mục `wwwroot` còn bị loại trừ: `docs/cong-cu/kiem-tra-tai-lieu.cs:179`) và topic dữ liệu LiveKit (cơ chế gửi chung nhận tên topic qua tham số: `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:125-132`; tên topic là chuỗi literal ở nơi gọi, ví dụ `"diem-danh"` tại `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:720`) không được tự động đối chiếu với 04.x/07.x — người duyệt phải kiểm tay. **Đề xuất**: dò lời gọi `Map*(g)` để truyền tiền tố nhóm, thêm `MapMethods` vào biểu thức chính quy, quét `@page` |
| `CHM` | Tài liệu có "Cần xác nhận" thì phải có mục "Câu hỏi mở" |

Script in từng lỗi (`docs/cong-cu/kiem-tra-tai-lieu.cs:204`), rồi một dòng tóm tắt gồm số file, số mã định nghĩa, số lượt tham chiếu, số route trong code và tổng số lỗi (`docs/cong-cu/kiem-tra-tai-lieu.cs:205`); sau dòng tóm tắt, mỗi nhóm lỗi in thêm một dòng `[NHÓM] số lỗi` (`docs/cong-cu/kiem-tra-tai-lieu.cs:206`). Khi sửa một tài liệu, chỉ cần xử lý lỗi ở file mình sửa.

**Đề xuất.** Chạy script trước khi đẩy code và đưa vào CI (bản nháp workflow CI ở [11-quy-trinh-phat-trien.md](11-quy-trinh-phat-trien.md), mục 11). Repo hiện chưa có CI: gốc repo không có thư mục `.github/` (liệt kê thư mục gốc ngày 03/12/2026 chỉ có `.claude`, `.git`, `.gitattributes`, `.gitignore`, `.env` và các thư mục, file mã nguồn).

---

## 7. Lộ trình đọc 1 ngày cho lập trình viên mới

Mục tiêu: cuối ngày chạy được cả ba hệ thống trên máy mình, chạy được test, biết tìm yêu cầu, quyền, API của phần mình sẽ làm. Lệnh cụ thể và checklist cài máy ở [11-quy-trinh-phat-trien.md, mục 14](11-quy-trinh-phat-trien.md#14-ngày-đầu-tiên-của-lập-trình-viên-mới-checklist-1-ngày). Thứ tự và thời lượng dưới đây là **Đề xuất**; các lệnh là **Đã làm** (có nguồn).

| Khung giờ | Việc | Đọc / chạy | Nguồn lệnh |
| --- | --- | --- | --- |
| 1. Sáng, ~1 giờ | Hiểu bức tranh chung | [README này](README.md) mục 1–5 → [00 thuật ngữ](00-thuat-ngu.md) → [05 kiến trúc](05-kien-truc.md) (ngữ cảnh, container) | — |
| 2. Sáng, ~2 giờ | Cài và chạy | `python3 scripts/codedream.py kiem-tra` (chỉ báo thiếu gì), rồi `./run.sh` (Windows `.\run.ps1`); thêm `--thuong-hieu deepcode` cho DeepCode. Lớp online chỉ bật khi Docker đang chạy, cổng còn trống và bật được LiveKit | `scripts/codedream.py:1249-1251`, `scripts/codedream.py:1252` (tham số `--thuong-hieu`), `run.sh:4`, `run.ps1:4` (ví dụ DeepCode), `run.sh:6`, `run.ps1:8-17`, `scripts/codedream.py:1053-1061` |
| 3. Đầu chiều, ~1 giờ | Chạy test | Ba bộ test .NET và test giám sát AI theo bảng lệnh ở [11, mục 6](11-quy-trinh-phat-trien.md#6-kiểm-thử-từng-dự-án) | (nguồn ghi ở tài liệu 11) |
| 4. Chiều, ~2 giờ | Đọc yêu cầu và thiết kế của hệ thống mình làm | [03 SRS](03-SRS.md) (NFR chung) → 03.x của hệ thống → 07.x (API) → 04.x (phân quyền) → 06.x (dữ liệu) | — |
| 5. Chiều, ~30 phút | Đọc "vì sao" | Các ADR liên quan trong [adr/README.md](adr/README.md); README của hệ thống ([hoc-code](../hoc-code/README.md), [qldt](../qldt/README.md), [hoc-online](../hoc-online/README.md)) | — |
| 6. Cuối ngày, ~30 phút | An toàn dữ liệu và quy trình | [10 bảo mật và rủi ro](10-bao-mat-va-rui-ro.md) (dữ liệu cá nhân học sinh), [11 quy trình phát triển](11-quy-trinh-phat-trien.md) (nhánh, review, Definition of Done); chạy `dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs` | `docs/cong-cu/kiem-tra-tai-lieu.cs:2` |

Điểm vào code nên mở cùng lúc đọc 07.x:

| Hệ thống | File mở đầu | Nguồn |
| --- | --- | --- |
| Web học code | `hoc-code/src/CodeDream.HocCode/Program.cs` (nhóm route `/api` bắt đầu ở dòng 242) | `hoc-code/src/CodeDream.HocCode/Program.cs:242` |
| QLĐT | `qldt/src/CodeDream.Api/Endpoints/Routes.cs` (`/health` và nhóm `/api/v1`) | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:10-12` |
| Lớp online | `hoc-online/src/CodeDream.HocOnline/Program.cs` | `hoc-online/src/CodeDream.HocOnline/Program.cs:1-266` |
| Tích hợp web tuyển sinh | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs` | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:13-17` |

⚠️ Cần xác nhận: lập trình viên mới được cấp dữ liệu thật (gói chuyển máy, API key AI) hay chỉ dùng dữ liệu mẫu ([Câu hỏi mở](#câu-hỏi-mở) số 5).

---

## 8. Quy trình duyệt tài liệu

### 8.1 Người duyệt

| Tài liệu | Người duyệt | Ghi chú |
| --- | --- | --- |
| 01 BRD | Ban giám đốc | ⚠️ Cần xác nhận: tên người duyệt |
| 02 URD | Đại diện giáo viên | ⚠️ Cần xác nhận: tên người duyệt |
| 03, 03.x, 04, 04.x, 05, 06, 06.x, 07, 07.x, 08, 09, 11, 12, adr/ | ⚠️ Cần xác nhận (đề xuất: chủ dự án + trưởng nhóm kỹ thuật) | |
| 10 Bảo mật và rủi ro, 06.x phần dữ liệu cá nhân, biểu mẫu dữ liệu | ⚠️ Cần xác nhận (đề xuất: chủ dự án + pháp chế) | Phần pháp lý cần pháp chế xác nhận |
| README này | ⚠️ Cần xác nhận: chủ dự án, đại diện giáo viên | |

### 8.2 Các bước (Đề xuất)

1. **Viết / cập nhật**: người viết sửa tài liệu trong cùng nhánh / PR với thay đổi code (đổi quyền → 04.x; thêm, đổi route → 07.x và 04.x; đổi dữ liệu → 06.x; đổi yêu cầu → URD/SRS và RTM).
2. **Tự kiểm**: chạy `dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs`, không còn lỗi ở file mình sửa.
3. **Trạng thái "Bản nháp chờ duyệt"**: bảng thông tin đầu tài liệu ghi phiên bản, ngày, người duyệt.
4. **Duyệt nội dung**: người duyệt (mục 8.1) đọc, trả lời các dòng "Câu hỏi mở" thuộc mình; chỗ lệch giữa code và tài liệu thì quyết bằng [mẫu yêu cầu thay đổi](mau/yeu-cau-thay-doi.md).
5. **Chốt**: đổi trạng thái thành "Đã duyệt", ký bảng [Phê duyệt](#10-phê-duyệt), ghi một dòng vào [Lịch sử phiên bản](#9-lịch-sử-phiên-bản-bộ-tài-liệu).
6. **Rà soát định kỳ**: toàn bộ `docs/` mỗi quý (theo đề xuất ở tài liệu 11, mục 12).

⚠️ Cần xác nhận: cách ký duyệt (ký trên PR GitHub, biên bản giấy, hay bảng Phê duyệt trong file) — [Câu hỏi mở](#câu-hỏi-mở) số 3.

---

## 9. Lịch sử phiên bản bộ tài liệu

| Phiên bản | Ngày | Nội dung | Người soạn |
| --- | --- | --- | --- |
| 1.0 | 18/11/2026 | Bản đầu, chỉ cho web học code, nằm ở `hoc-code/docs/`. Bản cũ ghi viết từ code nhánh `them-667-bai-tien-do-giao-dien` (commit `b981a3c`) — theo dòng 62 của bản HEAD (`git show HEAD:hoc-code/docs/README.md`); commit và nhánh này **không còn trong lịch sử monorepo** (`git log --all` không có `b981a3c`; commit gần nhất cùng nội dung là `ad6bae7` "Thêm 667 bài, chấm test ẩn, tiến độ học viên, giao diện mới"). ⚠️ Cần xác nhận: bản 1.0 có thực sự viết từ `ad6bae7` không ([Câu hỏi mở](#câu-hỏi-mở) số 7) | Claude Code, chủ dự án duyệt |
| 2.0 | 02/12/2026 | Chuyển lên `docs/` ở gốc monorepo; mở rộng cho QLĐT, lớp học online, DeepCode, tích hợp (kể cả web tuyển sinh); tách SRS, phân quyền, dữ liệu, API theo hệ thống (03.1–03.4, 04.1–04.3, 06.1–06.3, 07.1–07.4); mã có tiền tố hệ thống; thêm ADR 0009–0014, biểu mẫu dữ liệu cá nhân, script kiểm tra (các file mới này chưa commit: `git status --short` báo `docs/adr/0009`–`0014`, `docs/mau/yeu-cau-chu-the-du-lieu.md`, `docs/mau/bien-ban-su-co-du-lieu.md`, `docs/mau/danh-gia-tac-dong-du-lieu.md`, `docs/cong-cu/` ở trạng thái chưa theo dõi) | Claude Code; ⚠️ Cần xác nhận người duyệt |

## 10. Phê duyệt

| Vai trò | Họ tên | Ngày | Chữ ký |
| --- | --- | --- | --- |
| Chủ dự án (Product Owner) | ⚠️ Cần xác nhận | | |
| Đại diện giáo viên | ⚠️ Cần xác nhận | | |
| Trưởng nhóm kỹ thuật | ⚠️ Cần xác nhận | | |

---

## Vấn đề mở

| # | Vấn đề | Nguồn A | Nguồn B |
| --- | --- | --- | --- |
| 1 | Bảng thương hiệu ở README gốc chỉ có cổng web học code, API QLĐT, web QLĐT; script còn gán cổng lớp học online 3300 (CodeDream) / 4300 (DeepCode) | `README.md:13-16` | `scripts/codedream.py:80-83` |
| 2 | Chú thích của `run.sh` / `run.ps1` nói chỉ bật "QLĐT + web học code"; script bật thêm lớp học online khi đủ điều kiện | `run.sh:2`, `run.ps1:2` | `scripts/codedream.py:1053-1061` |
| 3 | README gốc mô tả solution chung chỉ gồm "web học code + test, API, Shared, Ui, Web"; solution thực có thêm lớp học online + test và test QLĐT | `README.md:108` | `CodeDream.slnx:6-9`, `CodeDream.slnx:15` |
| 4 | README gốc liệt kê cấu hình chạy `qldt-api`, `qldt-web`, `hoc-code` và bản `*-deepcode`; file thực có thêm `hoc-code-cloudflare`, `hoc-code-thu`, `hoc-online`, `hoc-online-deepcode` | `README.md:71` | `.claude/launch.json:32`, `.claude/launch.json:76`, `.claude/launch.json:96`, `.claude/launch.json:110` |
| 5 | Mã tài liệu ở bảng thông tin đầu các file không theo một quy ước (ví dụ `CD-DOC-01-BRD`, `CD-URD`, `TL-03-SRS`, `SRS-HC-CN`, `CD-SRS-QL`, `DL-HC`, `TL09-VH`, `CD-TL-11`) | `docs/01-BRD.md:5`, `docs/02-URD.md:5`, `docs/03-SRS.md:5` | `docs/03.1-SRS-hoc-code.md:5`, `docs/03.2-SRS-qldt.md:5`, `docs/06.1-DL-hoc-code.md:5` |
| 6 | README của web học code trỏ về bộ `docs/`; README gốc không có liên kết tới `docs/README.md` (chỉ có liên kết tới `hoc-online/docs/thiet-ke.md`), nên người đọc README gốc không được dẫn tới bộ tài liệu chính thức | `hoc-code/README.md:5` | `README.md:67` |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Người duyệt từng tài liệu là ai (chủ dự án, đại diện giáo viên, trưởng nhóm kỹ thuật, pháp chế)? | Chủ dự án | Mục 8.1, bảng Phê duyệt, trạng thái mọi tài liệu |
| 2 | Quy ước mã tài liệu chung (ví dụ `TL-<số>-<viết tắt>`) là gì, để thống nhất bảng thông tin đầu các file? | Chủ dự án | Bảng thông tin mọi tài liệu, Vấn đề mở số 5 |
| 3 | Ký duyệt tài liệu bằng cách nào: duyệt PR trên GitHub, biên bản giấy, hay bảng Phê duyệt trong file? | Chủ dự án | Mục 8.2 |
| 4 | Thời hạn lưu dữ liệu học sinh, thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) của bộ tài liệu là gì? | Chủ dự án, pháp chế | Phạm vi 01, 02, 06.x, 08, 10 |
| 5 | Lập trình viên mới được cấp dữ liệu thật (gói chuyển máy, API key AI) hay chỉ dữ liệu mẫu; cần cam kết bảo mật nào (cần pháp chế xác nhận)? | Chủ dự án, pháp chế | Mục 7 |
| 6 | Bộ tài liệu có cần bản xuất (PDF, Word) để làm hồ sơ với đối tác / cơ quan quản lý về dữ liệu học sinh không; nếu có thì những tài liệu nào? | Chủ dự án | Mục 3, cách phát hành bộ tài liệu |
| 7 | Bản 1.0 ghi viết từ commit `b981a3c` (nhánh `them-667-bai-tien-do-giao-dien`), nhưng commit này không có trong lịch sử monorepo; bản 1.0 có ứng với commit `ad6bae7` không, hay commit gốc nằm ở repo/nhánh cũ đã xoá? | Chủ dự án | Mục 9 (lịch sử phiên bản), truy vết nguồn bản 1.0 |
