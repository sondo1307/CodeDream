# Hồ sơ quyết định kiến trúc (ADR)

| Mục | Giá trị |
| --- | --- |
| Mã tài liệu | CD-ADR |
| Phiên bản | 2.0 (cập nhật cho monorepo) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận (chủ dự án) |
| Trạng thái | Bản nháp chờ duyệt |
| Bản trước | `hoc-code/docs/adr/README.md` ở commit `e97743f` (xem bằng `git show HEAD:hoc-code/docs/adr/README.md`); bản cũ ghi "viết lại ngày 18/11/2026", không ghi số phiên bản, chỉ có ADR 0001–0008 |

## Phạm vi

Thư mục này ghi các quyết định kiến trúc **đã có trong code hoặc lịch sử git** của monorepo `CodeDream` (nhánh `gop-monorepo`):

- Web học code HocCode (`hoc-code/`), dùng chung mã cho hai thương hiệu CodeDream và DeepCode.
- QLĐT, quản lý đào tạo (`qldt/`).
- Lớp học online HocOnline (`hoc-online/`).
- Tích hợp giữa các hệ thống, kể cả web tuyển sinh (không có mã trong repo, chỉ có API phía QLĐT và HocCode).

Mỗi ADR theo [mẫu](0000-mau.md) theo cách viết của Michael Nygard, dùng như mục "Architecture Decisions" của arc42. Mọi khẳng định về hành vi kèm nguồn `đường/dẫn/từ/gốc/repo:dòng` hoặc mã commit. Chỗ code không trả lời được ghi "⚠️ Cần xác nhận" và gom vào mục "Câu hỏi mở" của từng ADR (bảng tổng ở cuối trang này).

Không có mã yêu cầu (BR, UR, FR, NFR, TC, RR) nào được định nghĩa trong thư mục này. Liên kết giữa ADR và yêu cầu, rủi ro nằm ở [12-ma-tran-truy-vet.md](../12-ma-tran-truy-vet.md); rủi ro nằm ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md); kiến trúc tổng thể ở [05-kien-truc.md](../05-kien-truc.md).

## Quy tắc

- Mỗi quyết định là một file `NNNN-ten.md`, số tăng dần, không dùng lại số.
- Không sửa phần **Quyết định** của ADR đã chấp nhận. Được phép: thêm nguồn, sửa đường dẫn cho đúng bố cục repo, đổi trạng thái, và thêm mục "Ghi chú cập nhật <ngày>" nói rõ đã đổi gì.
- Quyết định mới thay thế hoặc nới một quyết định cũ thì tạo ADR mới và ghi quan hệ ở trường **Trạng thái** của cả hai.
- Code lệch với một ADR thì ghi vào mục [Vấn đề mở](#vấn-đề-mở) dưới đây, không tự chọn bên đúng.

## Danh sách ADR

Lần cập nhật 2026-12-02 đã rà lại ADR 0001–0008 theo code của monorepo và thêm ADR 0009–0014 cho các quyết định đã có trong code/lịch sử git nhưng chưa có hồ sơ. Những gì đã đổi trong từng ADR cũ ghi ở mục "Ghi chú cập nhật 2026-12-02" cuối mỗi file: [0001](0001-dung-tai-khoan-qldt.md#ghi-chú-cập-nhật-2026-12-02), [0002](0002-robo-khong-giu-loi-giai.md#ghi-chú-cập-nhật-2026-12-02), [0003](0003-luu-file-json.md#ghi-chú-cập-nhật-2026-12-02), [0004](0004-hop-cach-ly-docker.md#ghi-chú-cập-nhật-2026-12-02), [0005](0005-nhieu-nha-cung-cap-ai-3-nac.md#ghi-chú-cập-nhật-2026-12-02), [0006](0006-truy-cap-qua-tailscale.md#ghi-chú-cập-nhật-2026-12-02), [0007](0007-web-deepcode-cung-ma-nguon.md#ghi-chú-cập-nhật-2026-12-02), [0008](0008-mot-repo-thuong-hieu-bang-cau-hinh.md#ghi-chú-cập-nhật-2026-12-02).

Bảng dưới là mục lục; nguồn chi tiết nằm trong từng file ADR. Vài nguồn tiêu biểu: ADR-0004 `--network none` ở `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:67`; ADR-0005 chọn nấc ở `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-395`; ADR-0012 mặc định bật ở `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20`; ADR-0014 header ở `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:56`.

| Mã | Quyết định | Hệ thống | Trạng thái |
| --- | --- | --- | --- |
| [0001](0001-dung-tai-khoan-qldt.md) | Dùng tài khoản và vai trò của QLĐT, không có kho tài khoản riêng | HocCode, DeepCode, QLĐT | Đã chấp nhận; mở rộng bởi ADR-0013 |
| [0002](0002-robo-khong-giu-loi-giai.md) | Robo không bao giờ có lời giải; bậc gợi ý do máy chủ tính; kiểm tra lộ trước khi hiển thị | HocCode, DeepCode | Đã chấp nhận |
| [0003](0003-luu-file-json.md) | Lưu dữ liệu nghiệp vụ bằng file JSON/JSONL thay vì CSDL | HocCode, DeepCode (HocOnline dùng cùng cách: file `.json`/`.jsonl` dưới `du-lieu/nhan-dien/`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:33-37`) | Đã chấp nhận (xem lại khi > 500 học sinh) |
| [0004](0004-hop-cach-ly-docker.md) | Chạy code học sinh trong container Docker không mạng | HocCode, DeepCode | Đã chấp nhận |
| [0005](0005-nhieu-nha-cung-cap-ai-3-nac.md) | Trừu tượng nhiều nhà cung cấp AI, chia 3 nấc model theo loại câu | HocCode, DeepCode | Đã chấp nhận |
| [0006](0006-truy-cap-qua-tailscale.md) | Không mở ra Internet; học sinh ở xa vào qua Tailscale | HocCode, DeepCode | Đã chấp nhận; phần "không mở Internet" được nới bởi ADR-0010 |
| [0007](0007-web-deepcode-cung-ma-nguon.md) | DeepCode là nhánh `deepcode` (worktree riêng) kế thừa CodeDream | HocCode, DeepCode, QLĐT | Bị thay thế bởi ADR-0008 |
| [0008](0008-mot-repo-thuong-hieu-bang-cau-hinh.md) | Một repo `CodeDream`; CodeDream và DeepCode chạy từ cùng bản checkout, khác nhau bằng cấu hình | HocCode, DeepCode, QLĐT, HocOnline | Đã chấp nhận; phạm vi mở rộng bởi ADR-0009 |
| [0009](0009-monorepo-ba-he-thong.md) | Monorepo ba hệ thống (`hoc-code/`, `qldt/`, `hoc-online/`) và một bộ tài liệu chung ở `docs/` | Tất cả | Đã chấp nhận phần đã commit; phần chuyển `docs/` và đưa `qldt/tests/` vào solution chưa commit (theo `git status` ngày 2026-12-03: `qldt/tests/` chưa theo dõi, `git ls-files qldt/tests` rỗng; `git diff CodeDream.slnx` cho thấy dòng `qldt/tests/CodeDream.Api.Tests/CodeDream.Api.Tests.csproj` chỉ có ở cây làm việc; các file `docs/` ở trạng thái đổi tên chưa commit) |
| [0010](0010-mo-internet-qua-funnel-cloudflare.md) | Mở web học code ra Internet qua Tailscale Funnel / Cloudflare Tunnel, mặc định tắt, đọc IP thật | HocCode, DeepCode | Đã chấp nhận |
| [0011](0011-hoc-online-dung-livekit.md) | Lớp học online dùng LiveKit tự cài, máy chủ phương tiện trên VPS | HocOnline | Đã chấp nhận |
| [0012](0012-giam-sat-ai-trong-trinh-duyet.md) | Giám sát AI chạy trong trình duyệt học sinh, bỏ sidecar Python trên máy chủ; tự bật cho lớp chưa có file cài đặt (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20`, `:60`) | HocOnline | Đã chấp nhận |
| [0013](0013-hoc-online-xac-thuc-qldt.md) | Lớp học online xác thực bằng tài khoản QLĐT, QLĐT quyết ai thuộc lớp nào | HocOnline, QLĐT | Đã chấp nhận |
| [0014](0014-khoa-tich-hop-may-chu.md) | Tích hợp máy-chủ-gọi-máy-chủ bằng khoá chung trong header `X-Tich-Hop-Key` | Tích hợp | Đã chấp nhận |

## Quan hệ giữa các ADR

| ADR | Quan hệ | ADR |
| --- | --- | --- |
| 0008 | thay thế | 0007 |
| 0009 | mở rộng phạm vi repo của | 0008 |
| 0010 | nới phần "không mở Internet" của | 0006 |
| 0013 | áp cách làm cho HocOnline của | 0001 |
| 0014 | tách riêng cơ chế khoá được nhắc trong | 0001, 0013 |

## Vấn đề mở

Chỗ code lệch với README, tài liệu thiết kế hoặc bản ADR cũ. Ghi cả hai nguồn, chưa chọn bên đúng.

| # | Bên A | Bên B | ADR liên quan |
| --- | --- | --- | --- |
| 1 | `hoc-code/README.md:96`: máy cùng Wi‑Fi bị từ chối | `hoc-code/src/CodeDream.HocCode/appsettings.json:11` đặt `ChoCungWifi: true` (cho mạng nội bộ vào); mặc định trong code khi thiếu khoá là `false` (`hoc-code/src/CodeDream.HocCode/Program.cs:130`) | 0006 |
| 2 | ADR-0006 bản 2026-11-18: không được đặt reverse proxy phía trước mà không sửa bộ lọc mạng | `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:32-49`: đã đọc IP thật khi đi qua Funnel / Cloudflare từ loopback | 0006, 0010 |
| 3 | ADR-0008 bản 2026-11-19: dịch vụ tự bật chỉ dựng cho CodeDream | `hoc-code/trien-khai/chay-server.ps1:1-6` (Windows bật một thương hiệu chọn được), `hoc-code/trien-khai/cai-dat-linux.sh:175-222` (Linux thêm dịch vụ DeepCode) | 0008 |
| 4 | ADR-0002 bản 2026-11-18: lời giải mẫu chỉ ở `NguonBai/`, ngoài web | `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:165-168` (lời giải trong bản soạn), `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuStore.cs:103-106` (lời giải trong màn Robo phiêu lưu) | 0002 |
| 5 | ADR-0007: khoá cấu hình `CoSql: false` cho DeepCode | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:16-18` dùng `Sql:BatTat: false` | 0007 |
| 6 | `hoc-online/docs/thiet-ke.md:1318-1330` (mục 29) liệt kê cấu hình sidecar `NhanDien:DiaChi`… và `ChuKyManHinhGiay: 30` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:5` ghi máy chủ không chạy mô hình; lớp `NhanDienOptions` (từ `:7`) không còn khoá sidecar `DiaChi`/`HetGioGiay`/`KiemSucKhoeGiay`; mặc định `ChuKyManHinhGiay = 10` (`:13`), `hoc-online/src/CodeDream.HocOnline/appsettings.json:65` cũng đặt 10 giây; mục 40 của thiết kế ghi phần bản 4 đã bị thay | 0012 |
| 7 | `hoc-online/README.md:156-158`: Cloudflare Tunnel và egress chạy trên "máy Mac" | Phần egress trên Mac có script: `scripts/codedream.py` chạy được trên macOS (`scripts/codedream.py:77`) và ở chế độ VPS chỉ bật đường hầm SSH + egress (`scripts/codedream.py:60`, `:306-308`); `hoc-code/trien-khai/dong-goi-tu-mac.sh:9` cũng nói máy Mac đang chạy QLĐT. Phần Cloudflare Tunnel thì lệch: chỉ `hoc-code/trien-khai/cai-dat-windows.ps1:204-206` ghi ingress `online.` và `livekit.`; `hoc-code/trien-khai/cai-dat-linux.sh:233-244` chỉ có tên miền chính, `codedream.`, `deepcode.`; không thấy script nào trong repo cấu hình `cloudflared` trên Mac. ⚠️ Cần xác nhận (Câu hỏi mở #19) | 0010, 0011 |
| 8 | `hoc-code/README.md:96` nói "Có hai cách cho học sinh vào" | Bảng ngay dưới (`hoc-code/README.md:98-103`) liệt kê ba cách (Funnel, Cloudflare Tunnel, Share máy) | 0010 |
| 9 | `hoc-online/src/CodeDream.HocOnline/appsettings.json:61` (chú thích): công tắc "Giám sát AI" mỗi lớp "mặc định tắt" | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20` `MacDinh = new(true, false)` và chú thích `:60` "(bật)": lớp chưa có file cài đặt thì giám sát bật | 0012 |

## Câu hỏi mở

Bảng tổng hợp câu hỏi của các ADR (chi tiết ở mục "Câu hỏi mở" trong từng file).

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt bộ ADR này, và ai là người quyết định từng ADR 0001–0014? | Chủ dự án | Hồ sơ ADR có giá trị khi làm việc với đối tác, cơ quan quản lý |
| 2 | Ngưỡng "500 học sinh hoạt động" để xem lại ADR-0003 lấy từ đâu; hiện có bao nhiêu học sinh hoạt động mỗi thương hiệu? | Chủ dự án | Thời điểm chuyển sang CSDL |
| 3 | Máy chủ thật chạy hệ điều hành nào, đang bật `ChoCungWifi`, `ChoFunnel`, `ChoCloudflare` ra sao, và cả hai thương hiệu có phục vụ cùng lúc không? | Vận hành | Bề mặt tấn công, tính sẵn sàng (ADR-0006, 0008, 0010) |
| 4 | Máy chủ thật có Docker và image `codedream-cham:1` không? | Vận hành | Học sinh từ xa chạy / nộp được bài (ADR-0004) |
| 5 | Lớp học online và web QLĐT có cần bộ lọc mạng như web học code không? | Chủ dự án | Bề mặt tấn công (ADR-0006, 0011) |
| 6 | Khi mở Internet có cần thêm lớp xác thực trước web (ví dụ Cloudflare Access) không? | Chủ dự án | Bảo vệ trang đăng nhập của trẻ em (ADR-0010) |
| 7 | Đưa hình, tiếng học sinh qua VPS ở Singapore có cần thủ tục chuyển dữ liệu cá nhân ra nước ngoài không? | Pháp chế | Tuân thủ Luật BVDLCN 2025, NĐ 13/2023 (ADR-0011) |
| 8 | Giám sát AI tự bật với trẻ em cần thông báo / đồng ý của phụ huynh dưới hình thức nào? | Pháp chế | Tuân thủ dữ liệu cá nhân trẻ em (ADR-0012) |
| 9 | Mẫu có nhãn (`du-lieu/nhan-dien/nhan/`) dùng vào việc gì, ai được đọc, giữ bao lâu? | Chủ dự án | Mục đích xử lý, thời hạn lưu (ADR-0012) |
| 10 | Đã thử thật rằng bản ghi hình không chứa camera học sinh chưa? | Người phát triển | Nội dung dữ liệu trong bản ghi (ADR-0011) |
| 11 | Khi nào gộp `gop-monorepo` vào `main`; file solution nào là chuẩn; có commit `qldt/tests/` không? | Chủ dự án, trưởng nhóm phát triển | Build, test, người clone mới (ADR-0009) |
| 12 | Có tách khoá tích hợp riêng cho lớp học online và cho từng bên gọi không; quy trình xoay khoá khi nghi lộ là gì? | Trưởng nhóm phát triển, vận hành | Giảm thiệt hại khi lộ khoá (ADR-0014) |
| 13 | Web tuyển sinh chạy ở đâu và gọi QLĐT, web học code qua đường nào? | Chủ dự án | Khoá tích hợp có đi qua mạng không mã hoá không (ADR-0014) |
| 14 | Có cần giới hạn đăng nhập sai chung ở QLĐT thay vì mỗi hệ thống tự đếm không? | Trưởng nhóm phát triển | Chống dò mật khẩu học sinh (ADR-0013) |
| 15 | Có cần kiểm thử tự động khẳng định Robo không đọc lời giải mẫu không? | Trưởng nhóm phát triển | Giữ ADR-0002 khi code đổi |
| 16 | Nhánh `origin/deepcode` còn dùng không? | Chủ dự án | Tránh làm tiếp trên nhánh cũ (ADR-0007) |
| 17 | ADR-0009, 0011, 0014: đã cân nhắc phương án nào khác (repo riêng cho lớp online; Zoom/Meet/Jitsi; mTLS/OAuth)? | Chủ dự án | Phần "Các phương án" của hồ sơ |
| 18 | Thời hạn lưu dữ liệu học sinh, thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) chưa được chủ dự án đưa ra; các ADR về lưu trữ (0003, 0012) cần con số này. | Chủ dự án | Thời hạn lưu, ưu tiên xử lý rủi ro |
| 19 | Cloudflare Tunnel cho `online.`/`livekit.` trên máy Mac được cấu hình ở đâu (không có script trong repo), và máy chủ thật đang chạy lớp học online là máy nào? | Vận hành | Tái lập triển khai; Vấn đề mở #7 (ADR-0010, 0011) |
