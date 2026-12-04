# URD · Tài liệu yêu cầu người dùng — hệ sinh thái CodeDream

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | CD-URD |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026 của repo cũ `CodeDream-HocCode`, nay mở rộng cho monorepo) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án và đại diện giáo viên (chưa có tên) |
| Trạng thái | Bản nháp chờ duyệt |
| Người đọc chính | Giáo viên (duyệt), ban giám đốc, lập trình viên mới |
| Truy vết lên | [BRD](01-BRD.md) |
| Truy vết xuống | [SRS](03-SRS.md), [Ma trận phân quyền](04-ma-tran-phan-quyen.md), [Đặc tả API](07-dac-ta-api.md), [Ma trận truy vết](12-ma-tran-truy-vet.md) |
| Chuẩn tham chiếu | ISO/IEC/IEEE 29148 (mục yêu cầu của bên liên quan) |

## 0. Phạm vi và cách đọc

**Phạm vi.** Tài liệu mô tả nhu cầu của từng nhóm người dùng (actor) với các hệ thống trong monorepo:

| Tiền tố | Hệ thống | Mã nguồn |
| --- | --- | --- |
| HC | Web học code (phần chung hai thương hiệu CodeDream và DeepCode) | `hoc-code/src/CodeDream.HocCode/` |
| DC | Phần riêng của thương hiệu DeepCode (cùng mã HC, QLĐT, HO, khác cấu hình) | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json`, `scripts/codedream.py` |
| QL | Quản lý đào tạo QLĐT (API PostgreSQL, web Blazor, app di động) | `qldt/src/` |
| HO | Lớp học online HocOnline (LiveKit, giám sát AI trong trình duyệt) | `hoc-online/src/CodeDream.HocOnline/` |
| TH | Tích hợp giữa các hệ thống, kể cả web tuyển sinh (không có mã trong repo, chỉ có API phía nhận) | các nhóm route `/api/tich-hop/*`, `/api/v1/tich-hop/*` |

Ngoài phạm vi: ⚠️ Cần xác nhận: chủ dự án chưa chốt phần loại trừ (ví dụ học phí, CRM). Tài liệu này vẫn ghi nhu cầu học phí và CRM vì có mã trong QLĐT; nếu chủ dự án loại trừ thì chỉ cần gạch các dòng tương ứng.

**Mã yêu cầu.** Mỗi yêu cầu người dùng có mã `<hệ>-UR-<actor>-<số>`. Mã chỉ được định nghĩa ở tài liệu này. Liên kết mã UR với BR (lên) và FR, TC (xuống) nằm trong [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md); bảng đổi mã cũ sang mã mới cũng chỉ nằm ở đó.

Viết tắt actor: KH khách (chưa đăng nhập), HS học sinh, GV người dạy (giáo viên; ở HC và HO gồm cả trợ giảng và quản lý lớp), TG trợ giảng, QL quản lý, NV nhân viên văn phòng (lễ tân/kế toán, sale), QT quản trị, PH phụ huynh, VH vận hành, HT hệ thống ngoài (máy chủ gọi máy chủ).

**Mức độ.** Cột "Mức độ" ghi **Đã làm** (có trong code, kèm nguồn) hoặc **Đề xuất** (chưa có trong code). Hai loại nằm ở dòng riêng, không trộn trong một yêu cầu.

**Nguồn.** Mọi con số, giới hạn, quyền có nguồn `đường/dẫn/từ/gốc/repo:dòng`. Chỗ code không trả lời được ghi "⚠️ Cần xác nhận" và gom vào mục "Câu hỏi mở" cuối tài liệu.

**Thay đổi so với bản 1.0.** Bản cũ chỉ có web học code. Bản này: (1) giữ các user story còn đúng của web học code, đổi sang mã có tiền tố; (2) sửa chỗ bản cũ lệch code (ghi ở mục "Vấn đề mở"); (3) bỏ cột ưu tiên MoSCoW vì chưa có quyết định của chủ dự án; (4) thêm đề thi, soạn bài, thử thách, Robo phiêu lưu của HC; thêm toàn bộ QLĐT, HO, DeepCode và tích hợp.

## 1. Nhóm người dùng (actor)

### 1.1 Nguồn tài khoản chung

Mọi người dùng là người (trừ khách) đăng nhập bằng **tài khoản QLĐT**. HC và HO không có kho tài khoản riêng: chuyển tên đăng nhập và mật khẩu sang `POST /api/v1/auth/login` của QLĐT (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:71` gọi `/auth/login` trên `DiaChiApi` = `http://localhost:8080/api/v1` ở `hoc-code/src/CodeDream.HocCode/appsettings.json:47`; `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`), rồi quy đổi vai trò QLĐT như bảng dưới.

| Vai trò QLĐT | Tên hiển thị trong QLĐT | Vai trò ở HC | Vai trò ở HO | Nguồn |
| --- | --- | --- | --- | --- |
| `admin` | Admin / Chủ trung tâm | `quan-tri` | `quan-tri` | `qldt/src/CodeDream.Shared/Models/Permission.cs:62-67`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:13`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:13` |
| `quan_ly` | Quản lý / Vận hành | `thay-co` | `thay-co` | `qldt/src/CodeDream.Shared/Models/Permission.cs:68-74`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:14`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:14` |
| `giao_vien` | Giáo viên | `thay-co` | `thay-co` | `qldt/src/CodeDream.Shared/Models/Permission.cs:87-92`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:14` |
| `tro_giang` | Trợ giảng | `thay-co` | `thay-co` | `qldt/src/CodeDream.Shared/Models/Permission.cs:93-98`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:14` |
| `hoc_sinh` | Học sinh | `hoc-sinh` | `hoc-sinh` | `qldt/src/CodeDream.Shared/Models/Permission.cs:105-110`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:15`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:15` |
| `phu_huynh` | Phụ huynh | không vào được (403) | không vào được (403) | `qldt/src/CodeDream.Shared/Models/Permission.cs:99-104`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:41`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:16` |
| `sale`, `le_tan_ke_toan` | Sale / Tư vấn; Lễ tân / Kế toán | không vào được (403) | không vào được (403) | `qldt/src/CodeDream.Shared/Models/Permission.cs:75-86`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:16` |

Tài khoản có `admin` luôn được coi là quản trị, kể cả khi kiêm vai trò khác (`hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:13`). Học sinh phải gắn với một hồ sơ học viên, nếu không HC và HO từ chối đăng nhập (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:44-48`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18-56`).

### 1.2 Actor theo hệ thống

| Actor | HC (web học code) | QL (QLĐT) | HO (lớp online) | Cách vào | Số lượng |
| --- | --- | --- | --- | --- | --- |
| Khách (KH) | Chỉ trang đăng nhập, quên mật khẩu, quên tên đăng nhập (`hoc-code/src/CodeDream.HocCode/Program.cs:160-165`) | Trang đăng nhập, quên mật khẩu nhân sự (`qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:18`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:31`) | Trang đăng nhập (`hoc-online/src/CodeDream.HocOnline/Program.cs:151-177`) | Trình duyệt | ⚠️ Cần xác nhận |
| Học sinh (HS) | Học, nộp bài, hỏi Robo, hỏi thầy cô, làm bài kiểm tra | Xem lịch, điểm danh, tiến độ của mình ở "Cổng phụ huynh" (`qldt/src/CodeDream.Ui/Layout/AppLayout.razor:155`) | Vào lớp online của mình | Tài khoản học code do QLĐT cấp | ⚠️ Cần xác nhận (bản cũ ghi "vài trăm", không có nguồn) |
| Người dạy (GV) | `thay-co`: trả lời câu hỏi, theo dõi lớp, soạn bài, đề thi | Giáo viên: lịch, điểm danh, đánh giá, lương; trợ giảng: không có quyền dữ liệu (`qldt/src/CodeDream.Shared/Models/Permission.cs:96`) | `thay-co`: điều khiển lớp | Tài khoản QLĐT | ⚠️ Cần xác nhận |
| Quản lý (QL) | như GV (`thay-co`) | Quản lý lớp, lịch, ghi danh, duyệt đơn, báo cáo vận hành (`qldt/src/CodeDream.Shared/Models/Permission.cs:68-74`) | như GV | Tài khoản QLĐT | ⚠️ Cần xác nhận |
| Nhân viên văn phòng (NV) | không vào được | Lễ tân/kế toán: học viên, học phí; sale: xem, CRM đang tắt (`qldt/src/CodeDream.Shared/Models/Permission.cs:75-86`, `qldt/src/CodeDream.Shared/TinhNang.cs:7`) | không vào được | Tài khoản QLĐT | ⚠️ Cần xác nhận |
| Quản trị (QT) | `quan-tri`: mọi quyền người dạy, thấy mọi câu hỏi (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:117-118`) | `admin`: toàn quyền `*` (`qldt/src/CodeDream.Shared/Models/Permission.cs:62-67`) | `quan-tri`: bật chế độ thử, không bị khoá giờ (`hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:80-86`) | Tài khoản QLĐT | ⚠️ Cần xác nhận (bản cũ ghi 1–3) |
| Phụ huynh (PH) | không vào được | Xem con, nhận thông báo (`qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:16-32`), app di động (`qldt/src/CodeDream.Mobile/MauiProgram.cs:7-21`) | không vào được | Tài khoản QLĐT; liên kết Zalo OA do admin cấu hình (`qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:51-54`) | ⚠️ Cần xác nhận |
| Vận hành (VH) | Cấu hình AI (`hoc-code/src/CodeDream.HocCode/Program.cs:25-26`), mạng (`hoc-code/src/CodeDream.HocCode/Program.cs:109-142`), chạy kiểm thử Robo (`hoc-code/src/CodeDream.HocCode/Program.cs:96-104`) | Biến môi trường / file `.env` (`qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:3`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:58`) | `bi-mat.json` (`scripts/codedream.py:81`), cấu hình LiveKit (`hoc-online/src/CodeDream.HocOnline/appsettings.json:20`) | Truy cập máy chủ | ⚠️ Cần xác nhận (bản cũ ghi 1–2) |
| Hệ thống ngoài (HT) | QLĐT gọi `/api/tich-hop/qldt/*`; web tuyển sinh gọi `/api/tich-hop/tuyen-sinh/cham` (`hoc-code/src/CodeDream.HocCode/Program.cs:162-165`) | HC, HO gọi `/api/v1/tich-hop/hoc-code/*`; web tuyển sinh gọi `/api/v1/tich-hop/tuyen-sinh/*` | gọi QLĐT (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`) | Header `X-Tich-Hop-Key` (nguồn ở đầu mục 7) | — |

## 2. Sơ đồ use case tổng quát

```
              ┌──────── Web học code HC (CodeDream 3100 / DeepCode 4100) ────────┐
 Khách ───────┤ UC-01 Đăng nhập · UC-02 Quên mật khẩu · UC-03 Quên tên đăng nhập │
 Học sinh ────┤ UC-10 Danh sách bài · UC-12 Chạy thử · UC-13 Nộp bài            │
              │ UC-15/16/17 Nhờ Robo · UC-18 Hỏi thầy cô · UC-19 Bài kiểm tra    │
 Người dạy ───┤ UC-30 Trả lời câu hỏi · UC-33 Tiến độ lớp · UC-35 Soạn bài       │
 (QT: mọi câu)│ UC-36 Quản lý đề thi                                             │
 Vận hành ────┤ UC-60 Cấu hình AI · UC-61 Kiểm thử Robo · UC-62 Mạng truy cập    │
 Web tuyển ───┤ UC-50 Chấm bài test đầu vào                                      │
 sinh         └──────────────┬──────────────────────────────▲────────────────────┘
                 đăng nhập,  │ lớp, quyền chương,           │ chương, bài, tiến độ BTVN
                 thông báo   ▼                              │
              ┌──────── QLĐT (API 8080/4080, web 3000/4000, app di động) ─────────┐
 Quản trị ────┤ UC-70 Nhân sự, lương · UC-71 Zalo OA · UC-72 Nhật ký, lưu trữ     │
 Quản lý ─────┤ UC-73 Lớp, lịch, ghi danh · UC-74 Duyệt đơn · UC-75 Báo cáo       │
 Giáo viên ───┤ UC-76 Điểm danh · UC-77 Đánh giá buổi + BTVN · UC-78 Lương của tôi│
 Lễ tân/KT ───┤ UC-79 Học viên, tài khoản học code, học phí                       │
 Phụ huynh ───┤ UC-80 Xem con · nhận thông báo, nhắc Zalo                          │
 Web tuyển ───┤ UC-81 Khoá học, lead                                               │
 sinh         └──────────────▲──────────────────────────────────────────────────────┘
                lịch, điểm danh, giờ vào lớp GV
              ┌──────────────┴── Lớp học online HO (3300 / 4300) + LiveKit ──────────┐
 Học sinh ────┤ UC-90 Vào lớp · chat · giơ tay · bảng trắng · giám sát AI           │
 Người dạy ───┤ UC-91 Điều khiển lớp · chia nhóm · ghi hình · điểm danh · kết thúc  │
 Quản trị ────┤ UC-92 Chế độ thử                                                     │
              └───────────────────────────────────────────────────────────────────────┘
```

Cổng theo `scripts/codedream.py:79-88`. Sơ đồ chỉ tóm tắt; mỗi use case và mỗi luồng giữa hệ thống có nguồn code ở bảng yêu cầu tương ứng (mục 3–7) và kịch bản ở mục 8. Số hiệu UC-xx là nhãn của tài liệu này, không có trong code.

## 3. Web học code (HC) — phần chung hai thương hiệu

Định dạng user story: *Là <actor>, tôi muốn <việc>, để <lợi ích>.* Tiêu chí chấp nhận viết theo Given/When/Then rút gọn.

### 3.1 Khách

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HC-UR-KH-01 | Là học sinh hoặc thầy cô, tôi muốn đăng nhập web học code bằng tài khoản QLĐT, để không phải nhớ thêm tài khoản | Đúng tài khoản/mật khẩu → vào trang đã định (`?tiep=`), phiên giữ 7 ngày; sai → "Sai tài khoản hoặc mật khẩu."; 10 lần sai trong 10 phút từ một IP → 429 "đợi 10 phút"; tài khoản phụ huynh, sale, lễ tân → 403 "chỉ học sinh và thầy cô"; học sinh chưa gắn học viên → 403 | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:23-54`, `hoc-code/src/CodeDream.HocCode/Program.cs:183` |
| HC-UR-KH-02 | Là học sinh quên mật khẩu, tôi muốn tự đặt mật khẩu mới bằng tên đăng nhập và số điện thoại bố hoặc mẹ, để không phải chờ thầy cô | Đúng cặp tên đăng nhập + SĐT bố/mẹ → đặt được mật khẩu mới ≥ 6 ký tự; HC chặn 10 lần/10 phút/IP; QLĐT chặn thêm 5 lần sai/30 phút/tài khoản; mật khẩu mới tối đa 100 ký tự phía QLĐT | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:57-75`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:26`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:90-120` |
| HC-UR-KH-03 | Là học sinh quên tên đăng nhập, tôi muốn tìm lại bằng họ tên và SĐT bố hoặc mẹ | Khớp → hiện tên đăng nhập; không khớp → câu báo chung "Không tìm thấy tài khoản khớp họ tên và số điện thoại bố/mẹ này" (không nói sai trường nào); dùng chung bộ đếm 10 lần/10 phút/IP với quên mật khẩu; QLĐT chặn 5 lần/30 phút theo SĐT và theo tên | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:95-108`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:27-32`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:162-186` |
| HC-UR-KH-04 | Là chủ trung tâm, tôi muốn khách chưa đăng nhập không xem được đề, bài, Robo | Trang HTML → chuyển `/dang-nhap.html?tiep=...`; API → 401 "Em cần đăng nhập trước."; danh sách trắng đi qua không cần đăng nhập: trang đăng nhập/quên mật khẩu/quên tên đăng nhập, `/app.css`, `/app.js`, `/favicon.ico`, `/api/dang-nhap`, `/api/quen-mat-khau`, `/api/quen-tai-khoan`, `/api/dang-xuat`, `/api/toi`, `/api/qldt/kiem-tra` và các API tích hợp tự kiểm khoá; ngoài ra mọi đường dẫn không bắt đầu bằng `/api/` và không kết thúc bằng `/` hay `.html` (file tĩnh .js/.css/worker…) cũng đi qua không cần đăng nhập | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:160-187` |

### 3.2 Học sinh

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HC-UR-HS-01 | Là học sinh, tôi muốn xem danh sách bài theo chương của khoá mình học, có trạng thái từng bài và đánh dấu ★ bài muốn làm lại | Chỉ thấy chương QLĐT mở cho khoá của em; tài khoản chưa có lớp (QLĐT trả 404) nhận tập chương rỗng nên chỉ còn các bài không thuộc chương nào; bài không thuộc chương nào luôn học được; QLĐT lỗi mà chưa có kết quả cũ → 503 (`hoc-code/src/CodeDream.HocCode/Program.cs:206-213`); trạng thái từng bài lấy từ lịch sử nộp của chính em; đặt/bỏ ★ được lưu theo tài khoản | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:245-254`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:36-41`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:23-55`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:69`, `hoc-code/src/CodeDream.HocCode/Program.cs:436-454` |
| HC-UR-HS-02 | Là học sinh, tôi muốn mở một bài để đọc đề, chọn ngôn ngữ và viết code | Bài ngoài khoá của em → 403 "Bài này chưa mở cho khoá học của em"; đề không kèm gợi ý soạn sẵn và chỉ cho biết số test ẩn, không lộ nội dung test ẩn; danh sách ngôn ngữ kèm tình trạng máy chủ có sẵn hay không | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:256-266`, `hoc-code/src/CodeDream.HocCode/Program.cs:392` |
| HC-UR-HS-03 | Là học sinh, tôi muốn chạy thử code với ví dụ và đầu vào tự nhập, để kiểm tra trước khi nộp | Trả kết quả từng đầu vào; không ghi vào tiến độ; tối đa 20 đầu vào một lần; Python chạy ngay trên trình duyệt; SQL luôn được chạy (trong MySQL với tài khoản tạm); ngôn ngữ khác chỉ chạy được khi máy chủ có hộp cách ly Docker hoặc mở web trên chính máy chủ, nếu không → 403 có lý do | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:422-432`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:76-77`, `hoc-code/src/CodeDream.HocCode/appsettings.json:61`, `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:10-11` |
| HC-UR-HS-04 | Là học sinh, tôi muốn nộp bài để máy chấm với test ẩn và lưu vào tiến độ | Trả kết quả từng test (đầu vào, đáp án, đầu ra của em, dài thì cắt còn 2000 ký tự); ghi một lần nộp vào lịch sử theo tài khoản, học sinh không tự sửa được trạng thái; bài đang nằm trong một đề kiểm tra chưa đóng → che test ẩn; đang làm bài kiểm tra có bài này → 403 | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:462-485`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:7-12`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:76` |
| HC-UR-HS-05 | Là học sinh, tôi muốn xem lại các lần nộp của một bài và mở lại code đã nộp | Chỉ thấy lần nộp của chính em | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:439-442` |
| HC-UR-HS-06 | Là học sinh, tôi muốn bấm "Gợi ý" để nhận gợi ý tăng dần theo bậc | Gợi ý lấy từ gợi ý soạn sẵn của bài (không gọi AI); mỗi lần bấm lên một bậc, không quá bậc tối đa của bài (tối đa 4); đổi loại lỗi thì về bậc 1; bấm lại khi chưa sửa code trong 20 giây → nhắc chờ; bài đã AC → báo bài đã đúng | Đã làm | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:182`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:468-499`, `hoc-code/src/CodeDream.HocCode/appsettings.json:96-98` |
| HC-UR-HS-07 | Là học sinh, tôi muốn bấm "Phân tích lỗi sai" để Robo đọc code và chỉ chỗ sai | Số lượt mỗi bài = max(1, số sao − 1) khi bật giới hạn theo sao (mặc định bật); giao diện hỏi được số lượt còn lại; phân tích ở bậc gợi ý ≤ 2 | Đã làm | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:42-48`, `hoc-code/src/CodeDream.HocCode/appsettings.json:99-100`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:155-164`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:204`, `hoc-code/src/CodeDream.HocCode/Program.cs:352-359` |
| HC-UR-HS-08 | Là học sinh, tôi muốn gõ câu hỏi tự do cho Robo mà Robo không đưa lời giải | Tối đa 30 câu/ngày/tài khoản và 100 câu/ngày/IP, hết → 429; câu hỏi cắt còn 500 ký tự; trả lời bị kiểm lộ lời giải: lớp 1 đếm dòng code (bậc < 4 không được có dòng code nào, bậc 4 tối đa 3 dòng); lớp 2 model kiểm tra đọc lại, **trừ** câu trả lời không có code và ≤ 60 từ thì bỏ qua lớp 2 (`BoQuaKiemTraCauNganKhongCode = true`, `SoChuCauNgan = 60`); kết quả model kiểm tra đọc không được (JSON hỏng) coi như lộ; gọi model kiểm tra lỗi hoặc quá hạn → không hiện câu trả lời, chuyển em sang hỏi thầy cô ngay; lộ → viết lại một lần, vẫn lộ → khuyên em hỏi thầy cô; một câu tối đa 40 giây | Đã làm | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:266-268`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:336-378`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:436-440`, `hoc-code/src/CodeDream.HocCode/appsettings.json:101`, `hoc-code/src/CodeDream.HocCode/appsettings.json:107-110`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:65`, `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-36`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:62` |
| HC-UR-HS-09 | Là học sinh, tôi muốn thấy lại lịch sử chat Robo khi mở lại bài | Trả tối đa 60 tin gần nhất theo tài khoản và bài | Đã làm | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:148-153`, `hoc-code/src/CodeDream.HocCode/Program.cs:343-349` |
| HC-UR-HS-10 | Là học sinh, tôi muốn gửi câu hỏi cho thầy cô của lớp, kèm code, kết quả chấm và gợi ý Robo đã đưa | Tối đa 10 câu/ngày theo giờ Việt Nam (quá → 429); nội dung cắt còn 2000 ký tự; code ≤ 20.000 ký tự; lưu tối đa 30 test, 4000 ký tự mỗi ô, 3 gợi ý Robo gần nhất (600 ký tự mỗi gợi ý); em chưa có lớp hoặc lớp chưa có người dạy → báo lỗi; mỗi người dạy của lớp nhận thông báo QLĐT, lỗi thông báo không làm hỏng việc gửi | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:25-28`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:32-77` |
| HC-UR-HS-11 | Là học sinh, tôi muốn nhắn tiếp với thầy cô trong câu hỏi đã gửi, kèm code mới | Chỉ chủ câu hỏi xem và nhắn được (người khác → 404); gửi code mới thì thay kết quả chấm cũ; câu đang "đã xong" được mở lại thành "đang trao đổi" | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:79-110` |
| HC-UR-HS-12 | Là học sinh làm bài SQL, tôi muốn xem cấu trúc và dữ liệu CSDL công khai ngay trong đề | Trả cấu trúc và tối đa 200 dòng mỗi bảng của CSDL công khai; máy chấm SQL tắt → 503 | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:395-400`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:58`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:437` |
| HC-UR-HS-13 | Là học sinh, tôi muốn tự đổi mật khẩu khi đã đăng nhập | Phải nhập mật khẩu hiện tại; mật khẩu mới 6–100 ký tự; QLĐT chặn 5 lần sai/30 phút; tài khoản người dạy → 403 (đổi ở QLĐT) | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:79-91`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:31` |
| HC-UR-HS-14 | Là học sinh, tôi muốn có thử thách mỗi ngày và theo dõi chuỗi ngày học | Bài hôm nay chọn trong chương em được học; xem lịch theo tháng | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:456-460` |
| HC-UR-HS-15 | Là học sinh, tôi muốn làm bài kiểm tra có giờ mà thầy cô giao cho lớp | Chỉ thấy đề giao cho lớp em (khác → 404); bấm "Bắt đầu" khi đề đang mở; nộp trong thời gian còn lại; mỗi bài tối đa 50 lần nộp, code ≤ 100.000 ký tự; trong lúc thi không dùng được Robo (403) | Đã làm | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:58-61`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:443-448`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:477-488`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:542-563`, `hoc-code/src/CodeDream.HocCode/Program.cs:412-414` |
| HC-UR-HS-16 | Là học sinh, tôi muốn chơi "Robo phiêu lưu" xen giữa các bài | Chỉ chơi được khi cấu hình `ThuongHieu:PhieuLuuChoHocVien` bật; mặc định tắt (học sinh nhận danh sách rỗng hoặc 403) | Đã làm (mặc định tắt với học sinh) | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:147-150`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:45-49` |
| HC-UR-HS-17 | Là học sinh, tôi muốn dùng "Sân chơi SQL" để thử truy vấn tuỳ ý, có thể sửa dữ liệu trên bản sao tạm | Máy chấm có chế độ `@ghi` sửa dữ liệu trên bản sao tạm; ⚠️ Cần xác nhận: không tìm thấy trang/nút "Sân chơi SQL" trong `wwwroot` (bản cũ có ghi) | Đã làm (chế độ `@ghi` của máy chấm) / Đề xuất (giao diện "Sân chơi SQL", chờ xác nhận) | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:216-223` |

### 3.3 Người dạy (`thay-co`: giáo viên, trợ giảng, quản lý lớp)

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HC-UR-GV-01 | Là thầy cô, tôi muốn nhận thông báo trên chuông QLĐT khi học sinh lớp mình hỏi, bấm là mở đúng câu | Tiêu đề có họ tên học sinh và tên lớp; nội dung là tên bài + 120 ký tự đầu câu hỏi; link `{DiaChiWebHocCode}/thay-co/#<id>` | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:65-75` |
| HC-UR-GV-02 | Là thầy cô, tôi muốn xem danh sách câu hỏi của các lớp mình phụ trách, lọc theo trạng thái và lớp | Chỉ thấy câu thuộc lớp QLĐT trả cho mình hoặc có tên mình trong danh sách người dạy; tài khoản học sinh → 403 | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:114-132` |
| HC-UR-GV-03 | Là thầy cô, tôi muốn xem chi tiết câu hỏi: code, kết quả từng test, gợi ý Robo đã đưa, đề bài | Câu ngoài phạm vi → 404 | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:54-63`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:134-140` |
| HC-UR-GV-04 | Là thầy cô, tôi muốn trả lời và đổi trạng thái câu hỏi | Trả lời câu "mới" → tự chuyển "đang trao đổi"; trạng thái chỉ nhận `moi`, `dang-trao-doi`, `da-xong` | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:142-161`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:5-11` |
| HC-UR-GV-05 | Là thầy cô, tôi muốn xem danh sách lớp và học viên lấy từ QLĐT, kèm tài khoản và mật khẩu học code để phát cho học sinh, in hoặc tải CSV | Chỉ lớp QLĐT trả cho mình (lấy mới, không dùng bộ nhớ đệm); bảng có cột "Học sinh / Tài khoản / Mật khẩu"; mật khẩu chỉ còn khi học sinh chưa tự đổi. Rủi ro lộ mật khẩu dạng rõ ghi ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:163-167`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:414-427`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:116` |
| HC-UR-GV-06 | Là thầy cô, tôi muốn xem bảng tiến độ cả lớp theo từng bài | Chỉ lớp mình phụ trách (khác → 403); chỉ tính bài thuộc chương khoá học của lớp đó | Đã làm | `hoc-code/src/CodeDream.HocCode/TienDo/TienDoLopService.cs:21-53` |
| HC-UR-GV-07 | Là thầy cô, tôi muốn mở lịch sử nộp và code của một học viên ở một bài | Học viên phải đang ở trong lớp (khác → 403) | Đã làm | `hoc-code/src/CodeDream.HocCode/TienDo/TienDoLopService.cs:56-62` |
| HC-UR-GV-08 | Là thầy cô, tôi muốn soạn bài trên web: sửa đề, test ẩn, lời giải mẫu, thêm, nhân bản, sắp thứ tự, chạy thử | Mọi route soạn bài chỉ cho người dạy (học sinh → 403); hai người sửa cùng lúc (phiên bản gửi lên khác phiên bản hiện tại) → 409; sắp thứ tự khi danh sách bài vừa đổi → 409; hiện tại mọi người dạy sửa được mọi bài (không theo người tạo) | Đã làm | `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:25-44`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:302-313`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:361` |
| HC-UR-GV-09 | Là thầy cô, tôi muốn tạo đề kiểm tra, giao cho lớp mình, xem kết quả từng em | Sửa/xoá đề: người tạo đề hoặc quản trị; giao lớp: người sửa được đề hoặc mọi thầy cô khi đề công khai; người không sửa được đề chỉ thấy lớp mình; tối đa 50 bài/đề, thời gian 1–1440 phút, mặc định 10 điểm/bài | Đã làm | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:58-62`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:84-106`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:142` |
| HC-UR-GV-10 | Là thầy cô, tôi muốn đổi nhà cung cấp AI của Robo (Gemini/Claude) cho cả web | Chỉ người dạy (học sinh → 403); chỉ chọn nhà cung cấp đã có khoá; lựa chọn được lưu vào file `nha-cung-cap.json` trong thư mục dữ liệu | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:377-388`, `hoc-code/src/CodeDream.HocCode/Program.cs:30`, `hoc-code/src/CodeDream.HocCode/AI/NhaCungCapHienTai.cs:48-55`, `hoc-code/src/CodeDream.HocCode/AI/NhaCungCapHienTai.cs:92-100` |
| HC-UR-GV-11 | Là thầy cô, tôi muốn bấm "Về QLĐT" để quay lại QLĐT | Máy chủ hỏi trước web QLĐT (chờ 3 giây); không chạy thì báo rõ | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:130-144` |
| HC-UR-GV-12 | Là thầy cô, tôi muốn chơi thử "Robo phiêu lưu" trước khi mở cho học sinh | Người dạy luôn chơi được | Đã làm | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:147-148` |
| HC-UR-GV-13 | Là thầy cô, tôi muốn duyệt đề và gợi ý soạn sẵn do AI soạn trước khi học sinh dùng | ⚠️ Cần xác nhận: bản cũ mô tả là quy trình ngoài hệ thống (sửa file trong repo); code không có bước duyệt riêng | Đề xuất | — |

### 3.4 Quản trị

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HC-UR-QT-01 | Là quản trị, tôi muốn có mọi quyền của thầy cô, xem được mọi câu hỏi và sửa được mọi đề | Quản trị thấy mọi câu hỏi; sửa/xoá mọi đề; danh sách lớp và tiến độ vẫn theo những gì QLĐT trả cho tài khoản quản trị | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:117-118`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:84-87` |

### 3.5 Vận hành

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HC-UR-VH-01 | Là vận hành, tôi muốn đổi nhà cung cấp/model AI và khoá bằng file cấu hình, không sửa code | File khoá `api-keys.json` (DeepCode `api-keys.deepcode.json`) tự tạo khi chưa có; có model 3 nấc cho Gemini và Claude; không có khoá → chạy chế độ thử | Đã làm | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:83-85`, `hoc-code/src/CodeDream.HocCode/Program.cs:25-26`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:29`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10`, `hoc-code/src/CodeDream.HocCode/AI/ChonNhaCungCap.cs:13-27` |
| HC-UR-VH-02 | Là vận hành, tôi muốn xem số token AI đã dùng | `GET /api/thong-ke`; hiện ai đã đăng nhập (kể cả học sinh) cũng xem được; số liệu mất khi khởi động lại. ⚠️ Cần xác nhận quyền xem | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:390`, `hoc-code/src/CodeDream.HocCode/TroGiang/ThongKeToken.cs:14-15` |
| HC-UR-VH-03 | Là vận hành, tôi muốn chạy bộ kiểm thử chất lượng Robo trước khi đổi model hoặc lời nhắc | Lệnh `dotnet run -- kiem-thu [--gioi-han N] [--lo] [--nghi GIÂY] [--cham ncc:model]` chạy rồi thoát, không mở web | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:96-104` |
| HC-UR-VH-04 | Là vận hành, tôi muốn giới hạn ai vào được web theo mạng (chính máy chủ, Tailscale, tuỳ chọn cùng Wi‑Fi, tuỳ chọn Internet qua Funnel/Cloudflare) | Máy ngoài phạm vi nhận 403 có tên thương hiệu; cấu hình đang commit: chỉ Tailscale = bật, cùng Wi‑Fi = **bật**, Funnel = tắt, Cloudflare = tắt | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:109-142`, `hoc-code/src/CodeDream.HocCode/appsettings.json:11` |
| HC-UR-VH-05 | Là vận hành, tôi muốn cài và bật toàn bộ hệ thống của một thương hiệu bằng một script | `scripts/codedream.py` có tham số `--thuong-hieu codedream|deepcode` và bảng cổng/CSDL cho từng thương hiệu | Đã làm | `scripts/codedream.py:79-88`, `scripts/codedream.py:1252` |

## 4. DeepCode (DC) — phần riêng của thương hiệu

DeepCode dùng cùng mã HC, QLĐT, HO; mọi yêu cầu ở mục 3, 5, 6 đều áp dụng cho DeepCode. Bảng dưới chỉ ghi chỗ khác.

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| DC-UR-HS-01 | Là học sinh DeepCode, tôi muốn học trên web DeepCode với tài khoản QLĐT DeepCode và kho bài DeepCode | Web nghe cổng 4100; kho bài `DataDeepCode`; dữ liệu `du-lieu-deepcode`; cookie riêng `deepcode_dang_nhap`, `deepcode_hv`; đăng nhập qua QLĐT DeepCode cổng 4080 | Đã làm | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2-16` |
| DC-UR-HS-02 | Là học sinh DeepCode, tôi muốn chỉ thấy các chương mà khoá DeepCode của em được học | `BoQuaMucHocCode = false` → quyền chương lấy từ QLĐT DeepCode như CodeDream; xem mục "Vấn đề mở" số 4 | Đã làm | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:25` |
| DC-UR-HS-03 | Là học sinh DeepCode, tôi không cần bài SQL | Máy chấm SQL tắt (`Sql:BatTat = false`), xem CSDL SQL trả 503 "Máy chủ chưa bật SQL." | Đã làm | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-19`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:58` |
| DC-UR-VH-01 | Là vận hành, tôi muốn chạy DeepCode tách biệt CodeDream trên cùng máy | Cổng riêng (4100/4080/4000/4300), CSDL `deepcode_qldt`, file `.env.deepcode`, `bi-mat.DeepCode.json` | Đã làm | `scripts/codedream.py:83-87` |
| DC-UR-PH-01 | Là phụ huynh DeepCode, tôi muốn dùng app di động QLĐT | App di động ghi cứng API cổng 8080 (CodeDream), chưa có cấu hình DeepCode. ⚠️ Cần xác nhận có cần app cho DeepCode | Đề xuất | `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10` |

## 5. Quản lý đào tạo (QL)

Phân quyền QLĐT theo ma trận `module:action` (admin `*`) (`qldt/src/CodeDream.Shared/Models/Permission.cs:39-44`, `qldt/src/CodeDream.Shared/Models/Permission.cs:60-110`). Mỗi yêu cầu, API đọc lại người dùng kèm vai trò từ CSDL (`qldt/src/CodeDream.Api/Infrastructure/Auth.cs:61-79`) rồi bộ lọc `Can(module, action)` trả 403 nếu không có quyền (`qldt/src/CodeDream.Api/Infrastructure/Auth.cs:83-89`); chi tiết ở [04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md). ⚠️ Cần xác nhận: giao diện Blazor có kiểm quyền riêng ngoài việc ẩn/hiện menu không (tài liệu này chỉ coi API là nơi kiểm quyền).

### 5.1 Khách và mọi người dùng

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| QL-UR-KH-01 | Là nhân sự, phụ huynh hoặc học sinh, tôi muốn đăng nhập QLĐT bằng số điện thoại hoặc email và mật khẩu | Sai → 401 câu chung; không có giới hạn số lần thử ở `/auth/login` (rủi ro ghi ở tài liệu 10) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:18`, `qldt/src/CodeDream.Api/Services/AuthService.cs:15-32` |
| QL-UR-KH-02 | Là nhân sự quên mật khẩu, tôi muốn báo quản trị cấp mật khẩu mới | Luôn trả cùng một câu dù có tài khoản hay không; báo cho mọi admin; 5 yêu cầu/15 phút/IP; học sinh được hướng sang web học code | Đã làm | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:31`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:17-25` |
| QL-UR-KH-03 | Là người dùng đã đăng nhập, tôi muốn xem thông báo, đánh dấu đã đọc, đổi mật khẩu, sửa hồ sơ | Thông báo của chính mình; đổi mật khẩu phải đúng mật khẩu cũ | Đã làm | `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:15-37`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:45`, `qldt/src/CodeDream.Api/Endpoints/HoSoEndpoints.cs:17-19` |

### 5.2 Quản trị (`admin`)

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| QL-UR-QT-01 | Là quản trị, tôi muốn quản lý tài khoản nhân sự, giáo viên và cấp lại mật khẩu | Chỉ `admin`; không tự xoá chính mình; không xoá được admin cuối cùng ("Đây là admin cuối cùng, không xoá được") | Đã làm | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:52`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:68-95`, `qldt/src/CodeDream.Api/Services/AuthService.cs:193-203` |
| QL-UR-QT-02 | Là quản trị, tôi muốn quản lý bậc lương, lương giáo viên và nhân viên, khoản cộng, khoản trừ lương, trả lương | Ghi/sửa (bậc lương, đơn giá, thêm/miễn/xoá khoản trừ, lỗi trừ lương, tính lại): chỉ `admin`; xem danh sách khoản trừ lương (`GET /api/v1/tru-luong/khoan`) và xử lý hộp thư phản hồi lương (xem, đánh dấu đã xem, báo đã sửa, đóng): `admin` và `quan_ly` | Đã làm | `qldt/src/CodeDream.Api/Endpoints/BacGiaoVienEndpoints.cs:17-28`, `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:43-134` (phản hồi lương cho `admin`, `quan_ly`: `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:103-126`), `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:20-41` (xem khoản trừ cho `admin`, `quan_ly`: `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:28-30`) |
| QL-UR-QT-03 | Là quản trị, tôi muốn kết nối Zalo OA, liên kết phụ huynh, học sinh, giáo viên và cấu hình nhắc tự động | Chỉ `admin`; mẫu tin ≤ 1500 ký tự, tối đa 50 bài | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:57-168`, `qldt/src/CodeDream.Api/Services/LuatNhac.cs:14` |
| QL-UR-QT-04 | Là quản trị, tôi muốn xem nhật ký thao tác của mọi người | Lọc theo người, bảng, hành động, ngày, từ khoá; chỉ `admin` | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:22` |
| QL-UR-QT-05 | Là quản trị, tôi muốn quản lý kho lưu trữ file (máy chủ, Google Drive), thùng rác | Thêm/sửa/xoá chỉ `admin` | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:59-168` |
| QL-UR-QT-06 | Là quản trị, tôi muốn gắn link lớp học online cho các lớp | Chỉ `admin`; link dạng `{HOC_ONLINE_URL}/lop/{id}` (biến môi trường `HOC_ONLINE_URL` trống thì không có link) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:44`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:42`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:78` |
| QL-UR-QT-07 | Là quản trị hoặc nhân sự có quyền, tôi muốn nhập học viên, giáo viên, nhân sự, lớp từ Excel | Quyền theo từng loại: học viên cần `hoc_vien:create` (lễ tân/kế toán, quản lý có), lớp cần `lop_lich:create` (quản lý có), giáo viên và nhân sự chỉ `admin`; route chặn phụ huynh, học sinh, trợ giảng; file ≤ 5 MB; ≤ 2000 dòng; `?xac_nhan=0` chỉ kiểm tra không ghi, `?xac_nhan=1` ghi thật (máy chủ không bắt buộc kiểm tra trước). ⚠️ Cần xác nhận: giao diện có bắt buộc bước xem trước không | Đã làm | `qldt/src/CodeDream.Api/Endpoints/NhapEndpoints.cs:9-12`, `qldt/src/CodeDream.Api/Endpoints/NhapEndpoints.cs:34-36`, `qldt/src/CodeDream.Api/Services/NhapDuLieuService.cs:21`, `qldt/src/CodeDream.Api/Services/NhapDuLieuService.cs:38-47`, `qldt/src/CodeDream.Shared/Models/Permission.cs:70-86`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:109-116` |
| QL-UR-QT-08 | Là quản trị, tôi muốn quản lý cơ sở và đọc hộp thư góp ý | Thêm/sửa/xoá cơ sở: chỉ `admin`; xem danh sách cơ sở: mọi nhân sự trừ trợ giảng (bộ lọc `RequireNhanVien` chặn phụ huynh, học sinh, trợ giảng); đọc và xử lý hộp thư góp ý: chỉ `admin` | Đã làm | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:17-33`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:109-116`, `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:27-31` |

### 5.3 Quản lý (`quan_ly`)

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| QL-UR-QL-01 | Là quản lý, tôi muốn quản lý khoá học, lớp, lịch buổi, ghi danh | Quản lý có toàn quyền `lop_lich`; danh sách lớp chỉ gồm lớp mình quản lý; ghi sửa lớp kiểm phạm vi ở một số route (xem tài liệu 04) | Đã làm | `qldt/src/CodeDream.Shared/Models/Permission.cs:70-73`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:19-166`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:281` |
| QL-UR-QL-02 | Là quản lý, tôi muốn chọn chương web học code mà mỗi khoá học được học | Danh sách chương lấy từ web học code; mỗi khoá tối đa 500 mục, mỗi mục là tên nhóm (mở mọi chương của nhóm) hoặc id một chương | Đã làm | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:33-50`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:17`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:8-10` |
| QL-UR-QL-03 | Là quản lý, tôi muốn duyệt đơn nghỉ của giáo viên, tìm người dạy thay, duyệt đơn từ | Quản lý không tự duyệt đơn của mình; quản lý chỉ duyệt đơn nghỉ của lớp mình quản lý | Đã làm | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:33-36`, `qldt/src/CodeDream.Api/Endpoints/DonTuEndpoints.cs:28`, `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:274-279`, `qldt/src/CodeDream.Api/Services/DonTuService.cs:12`, `qldt/src/CodeDream.Api/Services/DonTuService.cs:29-31` |
| QL-UR-QL-04 | Là quản lý, tôi muốn xem báo cáo vận hành, ghi giám sát giáo viên lớp mình, phân bổ quản lý, tìm giáo viên trống | Chỉ `admin`, `quan_ly` | Đã làm | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:36`, `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:40-55`, `qldt/src/CodeDream.Api/Endpoints/PhanBoQuanLyEndpoints.cs:17-34`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:39` |
| QL-UR-QL-05 | Là quản lý, tôi muốn giao việc trên bảng công việc | Tạo cột, thẻ: `admin`, `quan_ly`; người được giao kéo thẻ được | Đã làm | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:18-49` |

### 5.4 Nhân viên văn phòng (`le_tan_ke_toan`, `sale`)

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| QL-UR-NV-01 | Là lễ tân/kế toán, tôi muốn thêm, sửa hồ sơ học viên và phụ huynh | Quyền `hoc_vien` xem/thêm/sửa; tạo học viên tự cấp tài khoản học code | Đã làm | `qldt/src/CodeDream.Shared/Models/Permission.cs:81-86`, `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:27-48` |
| QL-UR-NV-02 | Là lễ tân/kế toán hoặc quản lý, tôi muốn cấp, cấp lại, cấp bù tài khoản học code cho học viên | Cấp lại đưa mật khẩu về `123456` và trả tài khoản + mật khẩu | Đã làm | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:55-61`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:140` |
| QL-UR-NV-03 | Là lễ tân/kế toán, tôi muốn thu học phí, hoàn phí, xem công nợ, nhắc phí | Quyền `hoc_phi` | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TaiChinhEndpoints.cs:16-30` |
| QL-UR-NV-04 | Là nhân sự (mọi vai trò trừ phụ huynh, học sinh), tôi muốn gửi đơn từ, xem bảng công việc, gửi góp ý | Huỷ đơn chỉ người tạo | Đã làm | `qldt/src/CodeDream.Api/Endpoints/DonTuEndpoints.cs:17-25`, `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:24-25` |
| QL-UR-NV-05 | Là sale, tôi muốn quản lý lead, phễu, chốt lead thành học viên | Route CRM chỉ đăng ký khi `TinhNang.Sale = true`; hiện đang `false` nên không dùng được. ⚠️ Cần xác nhận CRM có ngoài phạm vi không | Đã làm (đang tắt bằng cờ) | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:23`, `qldt/src/CodeDream.Shared/TinhNang.cs:7`, `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:16-59` |

### 5.5 Giáo viên (`giao_vien`) và trợ giảng (`tro_giang`)

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| QL-UR-GV-01 | Là giáo viên, tôi muốn xem lịch dạy và lớp của mình | Giáo viên chỉ thấy lớp mình; người chỉ dạy thay chỉ thấy buổi mình | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:186`, `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:72-81` |
| QL-UR-GV-02 | Là giáo viên, tôi muốn điểm danh buổi mình dạy | Route ghi cần quyền `diem_danh:update` (ma trận mặc định: `admin`, `giao_vien`; `quan_ly` chỉ có `diem_danh:view` nên quản lý thuần nhận 403 trước khi kiểm phạm vi buổi); sau đó chỉ người đang dạy buổi (GV chính, dạy thay) hoặc admin ghi được; GV chính đã giao buổi cho người khác chỉ còn xem; mỗi lần ghi có em vắng → phụ huynh của các em vắng trong lần ghi đó nhận thông báo "Con vắng mặt buổi học". ⚠️ Cần xác nhận: quản lý của lớp có cần ghi điểm danh không (nhánh "quản lý của lớp" trong `KiemTraBuoi` chỉ có tác dụng khi tài khoản kiêm vai trò có `diem_danh:update` hoặc ma trận trong CSDL đã đổi) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:224-230`, `qldt/src/CodeDream.Shared/Models/Permission.cs:72`, `qldt/src/CodeDream.Shared/Models/Permission.cs:91`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:83-89`, `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:38-52`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:105-107`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:296-307` |
| QL-UR-GV-03 | Là giáo viên, tôi muốn đánh giá từng học sinh sau buổi học và giao BTVN trên web học code | Mỗi mục tối đa 4000 ký tự; hạn gửi 12 giờ sau buổi; chọn bài BTVN từ danh sách bài web học code | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:257`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:272`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:10-16`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:208-212` |
| QL-UR-GV-04 | Là giáo viên hoặc trợ giảng của lớp, tôi muốn viết đánh giá cuối khoá và phiếu đánh giá (PDF) | Ghi (PUT): admin, quản lý của lớp, GV/trợ giảng của lớp; tối đa 4000 ký tự. Đọc (GET đánh giá cuối khoá, GET phiếu) cần `lop_lich:view`; vai trò `tro_giang` có ma trận quyền rỗng nên trợ giảng thuần ghi được nhưng mở dữ liệu nhận 403. ⚠️ Cần xác nhận: trợ giảng có cần đọc được đánh giá cuối khoá không | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:79-90`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:12-22`, `qldt/src/CodeDream.Shared/Models/Permission.cs:93-98` |
| QL-UR-GV-05 | Là giáo viên, tôi muốn gửi báo cáo tiến độ học viên cho phụ huynh | Học viên phải thuộc lớp mình (khác → 403) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/DanhGiaEndpoints.cs:36`, `qldt/src/CodeDream.Api/Services/DanhGiaService.cs:107-116` |
| QL-UR-GV-06 | Là giáo viên hoặc trợ giảng, tôi muốn xin nghỉ buổi dạy | Chỉ `giao_vien`, `tro_giang` tạo đơn; đơn nghỉ hẳn lớp xét trùng lịch trong tối đa 56 ngày | Đã làm | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:20-30`, `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:21-22` |
| QL-UR-GV-07 | Là giáo viên, tôi muốn xem lương của tôi, xác nhận hoặc phản hồi | Chỉ dữ liệu của chính mình | Đã làm | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:146-170` |
| QL-UR-GV-08 | Là giáo viên, tôi muốn mở "Hỏi đáp học code" từ menu QLĐT | Menu hiện cho `admin`, `giao_vien`; mở `{HocCodeUrl}/thay-co/` ở tab mới | Đã làm | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:130` |
| QL-UR-TG-01 | Là trợ giảng, tôi muốn xem và tải file của lớp mình trong kho lưu trữ | Xem/tải kho lưu trữ: mọi tài khoản có vai trò nhân sự (không phải chỉ phụ huynh/học sinh); giáo viên/trợ giảng không thấy, không mở được thư mục của lớp khác; ma trận quyền QLĐT của trợ giảng rỗng ("hiện chưa có quyền truy cập dữ liệu") | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:28-34`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:37-47`, `qldt/src/CodeDream.Shared/Models/Permission.cs:93-98` |

### 5.6 Phụ huynh và học sinh

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| QL-UR-PH-01 | Là phụ huynh, tôi muốn xem lịch học, điểm danh, tiến độ, học phí của con | Chỉ con đã liên kết với tài khoản phụ huynh; xem con người khác → 403 "bạn không có quyền xem thông tin học viên này" | Đã làm | `qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:16-32`, `qldt/src/CodeDream.Api/Services/CongPhService.cs:12-35` |
| QL-UR-PH-02 | Là phụ huynh, tôi muốn nhận thông báo khi con vắng, khi giáo viên gửi báo cáo tiến độ, khi đến hạn học phí | Thông báo vắng sinh ngay trong mỗi lần ghi điểm danh có em vắng (ghi tay ở QLĐT hoặc lớp online gửi sang), không gắn với bước "chốt"; báo cáo tiến độ do giáo viên gửi; nhắc phí do lễ tân/kế toán gửi | Đã làm | `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:105-107`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:291-292`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:296-307`, `qldt/src/CodeDream.Api/Services/DanhGiaService.cs:107-116`, `qldt/src/CodeDream.Api/Endpoints/TaiChinhEndpoints.cs:30` |
| QL-UR-PH-03 | Là phụ huynh, tôi muốn được nhắc qua Zalo trước giờ học và nhắc BTVN chưa làm | Nhắc lịch trước giờ học N phút; nhắc BTVN hỏi web học code em đã làm đúng bao nhiêu bài BTVN buổi trước, kèm link bài; cấu hình được nhiều mốc gửi trước buổi, mỗi (loại, buổi, học viên, mốc phút) chỉ nhắc một lần — một buổi có thể nhận nhiều lần nhắc (mỗi mốc một lần) | Đã làm | `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:11-20`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:220-230`, `qldt/src/CodeDream.Api/Services/LuatNhac.cs:23-29`, `qldt/src/CodeDream.Api/Data/AppDb.cs:425-427` |
| QL-UR-PH-04 | Là phụ huynh, tôi muốn dùng app di động | App MAUI (Android, iOS) chạy cùng giao diện web; ⚠️ Cần xác nhận địa chỉ API khi phát hành (đang ghi cứng localhost/10.0.2.2) | Đã làm (bản phát triển) | `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-21` |
| QL-UR-PH-05 | Là phụ huynh, tôi muốn được hỏi ý kiến và có thể rút lại đồng ý cho việc ghi hình, chụp màn hình, giám sát AI con mình trong lớp online | Không có trong code. ⚠️ Cần xác nhận với pháp chế (NĐ 13/2023/NĐ-CP, Luật Bảo vệ dữ liệu cá nhân 2025) — cần pháp chế xác nhận | Đề xuất | — |
| QL-UR-PH-06 | Là phụ huynh, tôi muốn yêu cầu xem, sửa, xoá dữ liệu cá nhân của con | Không có chức năng tự phục vụ trong code. ⚠️ Cần xác nhận quy trình và thời hạn lưu (chủ dự án chưa quyết) — cần pháp chế xác nhận | Đề xuất | — |
| QL-UR-HS-01 | Là học sinh, tôi muốn xem lịch học, điểm danh, tiến độ của mình trên QLĐT | Tài khoản học sinh chỉ thấy chính mình ở "Cổng phụ huynh" | Đã làm | `qldt/src/CodeDream.Api/Services/CongPhService.cs:25-28`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:155` |
| QL-UR-HS-02 | Là học sinh mới, tôi muốn có tài khoản học code ngay khi vào trung tâm | Tên đăng nhập là họ tên viết liền không dấu (trùng thêm số), mật khẩu mặc định `123456` do thầy cô đưa | Đã làm | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:10-12`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:140` |

## 6. Lớp học online (HO)

### 6.1 Học sinh

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HO-UR-HS-01 | Là học sinh, tôi muốn đăng nhập lớp online bằng tài khoản học code | Phiên 12 giờ; chọn "Ghi nhớ" thì 30 ngày trượt hạn; chặn 30 lần/IP và 10 lần/tài khoản trong 10 phút | Đã làm | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:12-14`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18-56`, `hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-13` |
| HO-UR-HS-02 | Là học sinh, tôi muốn thấy các lớp online của mình và vào đúng giờ học | Chỉ lớp QLĐT ghi em đang học và có hình thức online (lớp tại trung tâm → 403); lớp mở trước giờ học 15 phút, tự kết thúc sau giờ kết thúc 30 phút; ngoài giờ → 423; lớp đã kết thúc → 410 | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:45`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:59-91`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:75-80`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:39-41` |
| HO-UR-HS-03 | Là học sinh, tôi muốn chat với cả lớp hoặc riêng thầy cô | Theo chế độ thầy cô đặt (cả lớp / chỉ gửi thầy cô / tắt); 1–1000 ký tự; quá 10 tin/10 giây → 429; chat xoá khi kết thúc lớp | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:158-169`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:559-564`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:27-55`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:430-432` |
| HO-UR-HS-04 | Là học sinh, tôi muốn giơ tay và để thầy cô biết em có đang ở tab lớp học không | Gửi `{tab, tay}`; quá 20 lần/10 giây → 429 | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:179-195`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:188` |
| HO-UR-HS-05 | Là học sinh, tôi muốn vẽ lên bảng trắng khi thầy cô cho phép | Chỉ khi bảng đang hiện, thầy cô cho vẽ và em ở phòng chính; hoàn tác được nét của chính mình | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:62-95` |
| HO-UR-HS-06 | Là học sinh, tôi muốn biết rõ lớp yêu cầu bật camera và/hoặc chia sẻ màn hình | Theo cài đặt từng lớp (mặc định bắt cả hai, chỉ cảnh báo, chờ 60 giây; chờ 10–600 giây); tắt quá thời gian → cảnh báo hoặc mời ra tuỳ cài đặt | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:30-46`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThietBi.cs:9-23` |
| HO-UR-HS-07 | Là học sinh, tôi muốn được điểm danh tự động khi vào lớp | Máy chủ ghi giờ vào sớm nhất khi thấy em trong phòng; gửi sang QLĐT | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:232`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:228-229` |
| HO-UR-HS-08 | Là học sinh, tôi muốn giám sát AI chỉ gửi ít dữ liệu nhất khỏi máy em | Mô hình chạy trong trình duyệt em; máy chủ chỉ nhận nhãn và số; ảnh màn hình chỉ gửi khi máy chủ xin làm bằng chứng cho một cảnh báo; bằng chứng giữ 7 ngày | Đã làm | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:16-22`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:45` |
| HO-UR-HS-09 | Là học sinh, tôi muốn biết khi thầy cô chụp kiểm tra màn hình và camera của em | Hiện tại trình duyệt em tự chụp và gửi khi nhận lệnh `kiem-tra`, không hỏi em; ảnh ≤ 3 MB. Việc báo cho em là **Đề xuất** | Đã làm (tự chụp) / Đề xuất (báo học sinh) | `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:411-414`, `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:11` |

### 6.2 Người dạy (`thay-co`: giáo viên, trợ giảng, quản lý lớp)

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HO-UR-GV-01 | Là thầy cô, tôi muốn vào lớp online của mình và mở lại lớp đã kết thúc | Người dạy vào = mở lại lớp; người dạy thay bị chặn ngoài buổi mình dạy thay (403) ở: vào lớp (`/vao`), kết thúc lớp, đánh dấu có phép, đồng bộ điểm danh. Các route điều khiển khác (lệnh `kiem-tra` chụp màn hình/camera, mic, chia nhóm, ghi hình và tải video, bảng trắng, trình chiếu, cài đặt thiết bị, thư mục ảnh) chỉ kiểm "là người dạy", **không** kiểm buổi dạy thay. ⚠️ Cần xác nhận: người dạy thay có được điều khiển lớp ngoài buổi của mình không (rủi ro ghi ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md)) | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:59`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:75`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:477`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:29`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:38`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:41-56`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:268-289`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:412-464` |
| HO-UR-GV-02 | Là thầy cô, tôi muốn quản lý mic, chế độ chat, hạ tay, mời học sinh ra và cho vào lại | Chỉ người dạy (học sinh → 403) | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:291-391` |
| HO-UR-GV-03 | Là thầy cô, tôi muốn chia lớp thành nhóm có hẹn giờ | 2–20 nhóm; 1–300 phút hoặc không giới hạn; mỗi em một nhóm | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:393-408`, `hoc-online/src/CodeDream.HocOnline/Lop/ChiaNhomHopLe.cs:9-15` |
| HO-UR-GV-04 | Là thầy cô, tôi muốn dùng bảng trắng và trình chiếu màn hình của một học sinh | Xoá bảng (hết hoặc chỉ nét học sinh), bật/tắt cho học sinh vẽ; trình chiếu chỉ khi em đang chia sẻ màn hình ở phòng chính | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:111-175` |
| HO-UR-GV-05 | Là thầy cô, tôi muốn ghi hình buổi học và tải video | Tự ghi khi có buổi và người dạy ở phòng chính (tối đa 3 lần tự ghi/buổi); thầy cô dừng thì không tự ghi lại; chỉ người dạy của lớp tải | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:412-464`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:8-18` |
| HO-UR-GV-06 | Là thầy cô, tôi muốn chụp kiểm tra màn hình/camera của học sinh và lưu ảnh vào thư mục lớp | Nhận ảnh trong 2 phút sau lệnh; thư mục lớp tối đa 2 GB | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:21-22`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:268-289`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:26-53`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:37` |
| HO-UR-GV-07 | Là thầy cô, tôi muốn xem điểm danh buổi hiện tại, đánh dấu có phép, đồng bộ ngay sang QLĐT | Không đè điểm danh thầy cô đã ghi tay ở QLĐT (409 "QLĐT đã có điểm danh do thầy cô ghi, sửa trong QLĐT") | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:11-38`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:584-590` |
| HO-UR-GV-08 | Là thầy cô, tôi muốn kết thúc lớp để chốt điểm danh | Kết thúc: dừng ghi hình, xoá phòng, xoá bảng trắng, xoá chat, chốt điểm danh | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:473`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:410-432` |
| HO-UR-GV-09 | Là thầy cô, tôi muốn đặt yêu cầu bật camera/chia sẻ màn hình cho lớp | Chỉ người dạy; cài đặt lưu theo lớp | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThietBi.cs:16` |
| HO-UR-GV-10 | Là thầy cô, tôi muốn xem cảnh báo giám sát AI, bật/tắt giám sát cho lớp, đánh giá cảnh báo đúng/sai, xem ảnh bằng chứng | Lớp chưa có cài đặt → giám sát **bật**; tắt toàn cục `NhanDien:Bat`: xem cảnh báo (`GET /api/lop/{id}/ai`) trả `bat = false`, đổi cài đặt, đánh giá cảnh báo, xem ảnh → 404 | Đã làm | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:53-73`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:63`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:460`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:17-22` |
| HO-UR-GV-11 | Là thầy cô, tôi muốn giờ vào lớp của mình được ghi tự động sang QLĐT | Máy chủ ghi giờ vào sớm nhất của người dạy từ lúc mở lớp, gửi QLĐT (QLĐT tính phút muộn, khoản trừ lương) | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:230-235`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:141` |

### 6.3 Quản trị

| Mã | Nhu cầu (user story) | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| HO-UR-QT-01 | Là quản trị, tôi muốn bật "chế độ thử" để vào lớp ngoài giờ học khi chuẩn bị | Chỉ `quan-tri` bật/tắt; quản trị không bị khoá theo giờ | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:80-86`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:94` |

## 7. Tích hợp (TH) — hệ thống ngoài và giữa các hệ thống

Mọi API tích hợp xác thực bằng header `X-Tich-Hop-Key` (so sánh thời gian hằng), không có JWT (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`).

### 7.1 Web tuyển sinh (không có mã trong repo)

| Mã | Nhu cầu | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| TH-UR-HT-01 | Là web tuyển sinh, tôi muốn gửi code (Python/C++) và 1–30 test để web học code chấm bài test đầu vào | Thiếu khoá → 503; sai khoá → 401; chỉ chấm khi có hộp cách ly Docker (trừ khi bật cho thử); đầu ra cắt 500 ký tự | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:490-518` |
| TH-UR-HT-02 | Là web tuyển sinh, tôi muốn lấy danh sách khoá học đang mở (kèm học phí, tuổi, điểm test tối thiểu) | Chỉ trả khoá có `KichHoat` khác `false`, sắp theo tên; mỗi khoá có học phí, tuổi tối thiểu/tối đa, điểm test tối thiểu, khoá tiên quyết (khoá tiên quyết đã xoá mềm → rỗng) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:67-80` |
| TH-UR-HT-03 | Là web tuyển sinh, tôi muốn tạo lead từ bài test (trùng mã phiên thì cập nhật lead cũ) | Từ chối khi tên rỗng/quá 150, SĐT không phải số VN 10–11 chữ số, tuổi ngoài 3–80, điểm ngoài 0–100 | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:93-164` |
| TH-UR-HT-04 | Là web tuyển sinh, tôi muốn xem danh sách và chi tiết lead, cập nhật trạng thái, gán người tư vấn | Trạng thái hợp lệ `moi|dang_tu_van|hoc_thu|chot|mat`; gán người tư vấn (`PUT .../lead/{id}`) chỉ khi lead chưa có người (không đổi được người đã gán) và chỉ kiểm người dùng tồn tại, **không** kiểm vai trò hay trạng thái tư vấn; QLĐT có `GET /api/v1/tich-hop/tuyen-sinh/nguoi-dung/{id}` trả `duoc_tu_van` để web tuyển sinh tự kiểm. ⚠️ Cần xác nhận: web tuyển sinh có kiểm `duoc_tu_van` trước khi gán không (không có mã trong repo) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:83-90`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:166-221`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:218` |

### 7.2 Giữa HC, HO và QLĐT

| Mã | Nhu cầu | Tiêu chí chấp nhận | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| TH-UR-HT-05 | Là QLĐT, tôi muốn lấy danh sách chương và bài của web học code (không kèm đề, test, lời giải) để cấu hình quyền học và giao BTVN | Khoá QLĐT thiếu → 503, sai → 401 | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:533-539`, `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:17-38` |
| TH-UR-HT-06 | Là QLĐT, tôi muốn hỏi tiến độ BTVN của nhiều học sinh để nhắc qua Zalo | Tối đa 500 tài khoản, 100 bài mỗi lần | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:530-539`, `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs:15` |
| TH-UR-HT-07 | Là web học code hoặc lớp online, tôi muốn hỏi QLĐT hồ sơ học sinh (lớp, quyền chương) và lớp của người dạy | Học sinh chưa gắn học viên → 404; danh sách lớp người dạy kèm học viên (có tài khoản, mật khẩu học code dạng rõ, ngày sinh) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-161` |
| TH-UR-HT-08 | Là web học code, tôi muốn chuyển yêu cầu quên mật khẩu, đổi mật khẩu, tìm tên đăng nhập của học sinh sang QLĐT | QLĐT kiểm SĐT bố/mẹ, giới hạn 5 lần/30 phút | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:167-187` |
| TH-UR-HT-09 | Là web học code, tôi muốn gửi thông báo vào chuông QLĐT của người dạy | Thiếu người nhận hoặc tiêu đề → 400 | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:252-259` |
| TH-UR-HT-10 | Là lớp online, tôi muốn đọc lịch buổi, đọc và ghi điểm danh, ghi giờ vào lớp của người dạy ở QLĐT | Khoảng lịch ≤ 62 ngày; không đè dòng điểm danh do người ghi | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:190-249` |

### 7.3 Luồng xuyên hệ thống nhìn từ người dùng

| # | Luồng | Người dùng thấy gì | Các bước qua hệ thống | Yêu cầu liên quan | Nguồn chính |
| --- | --- | --- | --- | --- | --- |
| 1 | Học sinh mới nhận tài khoản và học trên web học code | Thầy cô đưa tên đăng nhập + mật khẩu `123456`; em đăng nhập HC, thấy bài của khoá mình | QLĐT tạo học viên → cấp tài khoản → thầy cô xem trên trang lớp HC → HS đăng nhập HC → HC hỏi QLĐT hồ sơ và quyền chương | QL-UR-HS-02, QL-UR-NV-02, HC-UR-GV-05, HC-UR-KH-01, HC-UR-HS-01, TH-UR-HT-07 | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:10-12`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:23-54`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:23-55` |
| 2 | Quản lý mở chương cho khoá học | Học sinh lớp đó thấy thêm chương trong tối đa 60 giây | QLĐT lấy chương từ HC → quản lý lưu ma trận khoá × chương → HC hỏi `muc_hoc_code` (giữ 60 giây) | QL-UR-QL-02, TH-UR-HT-05, HC-UR-HS-01 | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:33-50`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:17-18` |
| 3 | Học sinh hỏi thầy cô | Thầy cô thấy chuông QLĐT, bấm mở đúng câu trên HC | HC lưu câu hỏi → HC gửi thông báo vào QLĐT cho từng người dạy → GV bấm link `/thay-co/#id` | HC-UR-HS-10, HC-UR-GV-01, TH-UR-HT-09, QL-UR-KH-03 | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:65-75` |
| 4 | Giáo viên giao BTVN, phụ huynh được nhắc | Phụ huynh nhận Zalo "chưa làm / đã làm x/y" kèm link bài trước buổi sau | GV chọn bài trong đánh giá buổi (QLĐT lấy danh sách bài từ HC) → nền QLĐT hỏi HC tiến độ → gửi Zalo | QL-UR-GV-03, QL-UR-PH-03, TH-UR-HT-05, TH-UR-HT-06 | `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:208-212`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:220-230` |
| 5 | Học sinh vào lớp online, được điểm danh | Em bấm link lớp, vào lúc mở lớp; phụ huynh nhận báo nếu em vắng | QLĐT điền link `/lop/{id}` → HO kiểm lớp của em ở QLĐT → HO ghi giờ vào → gửi điểm danh sang QLĐT → mỗi lần QLĐT nhận điểm danh có em vắng thì báo vắng phụ huynh của em đó | QL-UR-QT-06, HO-UR-HS-02, HO-UR-HS-07, HO-UR-GV-08, TH-UR-HT-10, QL-UR-PH-02 | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:44`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:228-229`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:291-292`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:296-307` |
| 6 | Giáo viên vào lớp online muộn | Giáo viên thấy khoản trừ lương trong "Lương của tôi" | HO ghi giờ vào lớp của người dạy → QLĐT tính phút muộn và khoản trừ | HO-UR-GV-11, TH-UR-HT-10, QL-UR-GV-07 | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:230-235`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:244-249` |
| 7 | Học sinh quên mật khẩu | Em tự đặt lại trên HC bằng SĐT bố/mẹ; mật khẩu dùng chung cho HC, HO, QLĐT | HC chuyển sang QLĐT; QLĐT xoá mật khẩu rõ trong hồ sơ (thầy cô không còn thấy) | HC-UR-KH-02, TH-UR-HT-08 | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:57-75`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:116` |
| 8 | Phụ huynh đăng ký qua web tuyển sinh | Phụ huynh/học sinh làm bài test, được tư vấn | Web tuyển sinh lấy khoá học (QLĐT) → chấm bài test (HC) → tạo lead (QLĐT) → cập nhật trạng thái, gán tư vấn | TH-UR-HT-01, TH-UR-HT-02, TH-UR-HT-03, TH-UR-HT-04 | `hoc-code/src/CodeDream.HocCode/Program.cs:490-518`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:67-221` |

## 8. Kịch bản use case chính

### UC-13 · Nộp bài (HC)

| Mục | Nội dung |
| --- | --- |
| Actor | Học sinh |
| Tiền điều kiện | Đã đăng nhập; bài thuộc chương em được học; máy chủ có hộp cách ly **hoặc** mở web trên chính máy chủ **hoặc** bài SQL (`hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:10-11`) |
| Luồng chính | 1. HS bấm "Nộp bài". 2. Trình duyệt gửi `POST /api/nop` (bài, ngôn ngữ, code). 3. Máy chủ chấm ví dụ + test ẩn. 4. Ghi một dòng vào lịch sử nộp của tài khoản, lấy giờ bấm nộp. 5. Trả kết quả từng test (`hoc-code/src/CodeDream.HocCode/Program.cs:462-485`). |
| Luồng thay thế | 1a. Bài ngoài khoá → 403. 1b. Đang làm bài kiểm tra có bài này → 403. 3a. Không đủ điều kiện chạy → 403 kèm lý do. 3b. Ngôn ngữ chưa cài / máy chấm SQL chưa sẵn sàng → 503. 3c. Dữ liệu sai → 400 (`hoc-code/src/CodeDream.HocCode/Program.cs:465-484`). |
| Hậu điều kiện | Trạng thái bài lấy từ lịch sử nộp (`hoc-code/src/CodeDream.HocCode/Program.cs:436-437`). |

### UC-15/16/17 · Nhờ Robo (HC)

| Mục | Nội dung |
| --- | --- |
| Actor | Học sinh |
| Luồng chính | 1. HS bấm Gợi ý / Phân tích lỗi sai / gõ câu hỏi. 2. Nút Gợi ý → trả gợi ý soạn sẵn theo bậc, không gọi AI (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:182`). 3. Code/kết quả mới → xoá lịch sử phiên, về bậc đầu (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:189-196`). 4. Cùng bài, code, kết quả chấm, câu hỏi, bậc, model mà phiên chưa có lịch sử → trả câu đã lưu sẵn (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:256-264`). 5. Kiểm hạn mức (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:266-268`). 6. Gọi model, kiểm lộ lời giải; lộ → viết lại một lần; vẫn lộ → chuyển thầy cô (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:275-378`). 7. Trả lời qua luồng NDJSON báo từng bước (`hoc-code/src/CodeDream.HocCode/Program.cs:292-340`). |
| Luồng thay thế | 5a. Hết hạn mức → 429. 6a. Model lỗi → 503 "Robo đang bận" (`hoc-code/src/CodeDream.HocCode/Program.cs:330-333`). 6b. Quá 40 giây → dừng (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:272-273`). 1a. Học sinh đang làm bài kiểm tra → 403 (`hoc-code/src/CodeDream.HocCode/Program.cs:301-304`). |
| Quy tắc | Bậc do máy chủ tính, học sinh không tự đổi (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:204`). Gợi ý bậc cao không gửi xuống trình duyệt (`hoc-code/src/CodeDream.HocCode/Program.cs:264`). |

### UC-18 · Hỏi thầy cô (HC → QLĐT)

| Mục | Nội dung |
| --- | --- |
| Actor | Học sinh; nhận: người dạy của lớp |
| Luồng chính | 1. HS bấm "Hỏi thầy cô" (hoặc "Gửi câu này cho thầy cô" khi Robo chuyển, `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:623`). 2. HC hỏi QLĐT lớp đang học và người dạy. 3. Lưu câu hỏi kèm code, kết quả, ≤ 30 test, 3 gợi ý Robo gần nhất. 4. Gửi thông báo QLĐT cho từng người dạy (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:32-77`). |
| Luồng thay thế | 1a. Đã gửi 10 câu hôm nay (giờ Việt Nam) → 429. 2a. Chưa có lớp / lớp chưa có người dạy → báo lỗi. 4a. Gửi thông báo lỗi → chỉ ghi log. |

### UC-33 · Theo dõi tiến độ lớp (HC)

| Mục | Nội dung |
| --- | --- |
| Actor | Người dạy, quản trị |
| Luồng chính | 1. Vào `/thay-co/`, chọn lớp. 2. HC hỏi QLĐT các lớp người này phụ trách; lớp không có → 403. 3. Tổng hợp trạng thái từ lịch sử nộp của học viên, chỉ bài thuộc chương khoá của lớp. 4. Bấm một ô → xem lịch sử nộp kèm code (`hoc-code/src/CodeDream.HocCode/TienDo/TienDoLopService.cs:21-62`). |

### UC-76 · Điểm danh tại lớp (QLĐT)

| Mục | Nội dung |
| --- | --- |
| Actor | Giáo viên (người dạy buổi), admin. ⚠️ Cần xác nhận: quản lý của lớp (ma trận mặc định không cho `quan_ly` quyền `diem_danh:update`, `qldt/src/CodeDream.Shared/Models/Permission.cs:72`) |
| Luồng chính | 1. Mở chi tiết lớp, chọn buổi đã đến giờ. 2. Ghi điểm danh `POST /api/v1/buoi-hoc/{id}/diem-danh`; bộ lọc `diem_danh:update` chạy trước (`qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:224-230`). 3. QLĐT kiểm người ghi đang dạy buổi (`qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:38-52`). 4. Mỗi lần ghi có học sinh vắng → phụ huynh các em đó nhận thông báo (`qldt/src/CodeDream.Api/Services/DiemDanhService.cs:105-107`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:296-307`). |
| Luồng thay thế | 3a. Buổi đã giao cho người dạy thay → GV chính 403 "Buổi học này đã giao cho người dạy thay". 3b. Không dạy buổi → 403. |

### UC-90 · Vào lớp online (HO)

| Mục | Nội dung |
| --- | --- |
| Actor | Học sinh; người dạy |
| Luồng chính | 1. Mở link `/lop/{id}` (từ QLĐT) → chuyển trang học sinh/giáo viên (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:40`). 2. `POST /api/lop/{id}/vao`: kiểm lớp của tôi ở QLĐT + lớp online (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:69-82`). 3. Kiểm lịch: ngoài giờ → 423 (trừ quản trị, chế độ thử) (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:69-70`). 4. Trả mã vào phòng LiveKit. 5. Máy chủ quét phòng, ghi giờ vào (`hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:228-235`). |
| Luồng thay thế | 2a. Lớp không có trong danh sách → 404; lớp tại trung tâm → 403. 3a. Học sinh: lớp đã kết thúc → 410; bị mời ra → 403 "Giáo viên đã mời bạn ra khỏi lớp…" (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:102-105`, `hoc-online/src/CodeDream.HocOnline/LoiApi.cs:10`). |

### UC-50 · Chấm bài test đầu vào (TH)

| Mục | Nội dung |
| --- | --- |
| Actor | Web tuyển sinh (máy chủ) |
| Luồng chính | 1. Gửi `POST /api/tich-hop/tuyen-sinh/cham` kèm `X-Tich-Hop-Key`. 2. HC kiểm khoá, ngôn ngữ `python`/`cpp`, 1–30 test. 3. Chấm trong hộp cách ly. 4. Trả kết quả từng test (`hoc-code/src/CodeDream.HocCode/Program.cs:490-518`). |
| Luồng thay thế | 2a. Khoá trống → 503; sai → 401. 3a. Không có Docker → 503. |
| Ràng buộc mạng | Route vẫn qua bộ lọc mạng của HC: máy tuyển sinh phải gọi từ mạng được phép (`hoc-code/src/CodeDream.HocCode/Program.cs:109-142`). |

## 9. Yêu cầu về trải nghiệm

| Yêu cầu | Mức độ | Nguồn |
| --- | --- | --- |
| Giao diện tiếng Việt, xưng "em" với học sinh, thông báo lỗi dễ hiểu (ví dụ "Em cần đăng nhập trước.") | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:177`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:28` |
| Trong lúc chờ Robo hiện "Robo đang suy nghĩ…" và tiến trình từng bước | Đã làm | `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:645`, `hoc-code/src/CodeDream.HocCode/Program.cs:290-292` |
| Trình duyệt tự dừng chờ Robo sau 60 giây | Đã làm | `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:654` |
| Tên thương hiệu hiện đúng trên mọi trang (CodeDream/DeepCode) | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:189-203` |
| Chạy tốt trên laptop ≥ 1280 px; điện thoại không phải mục tiêu chính của web học code | ⚠️ Cần xác nhận (bản cũ ghi, chưa tìm thấy căn cứ trong code) | — |
| Phụ huynh dùng app di động QLĐT | Đã làm (bản phát triển) | `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-21` |

## Vấn đề mở

Chỗ code lệch README hoặc tài liệu cũ. Tài liệu này ghi theo code; chưa chọn bên đúng.

| # | Nội dung | Phía code | Phía README / tài liệu cũ | Ai quyết |
| --- | --- | --- | --- | --- |
| 1 | Số lượt "Phân tích lỗi sai" mỗi bài | max(1, số sao − 1) khi `GioiHanPhanTichTheoSao = true` (đang bật) (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:42-48`, `hoc-code/src/CodeDream.HocCode/appsettings.json:99-100`) | URD 1.0 mục 3.2: "Tối đa 2 lần/bài" (`git show HEAD:hoc-code/docs/02-URD.md`) | Chủ dự án, đại diện giáo viên |
| 2 | Máy cùng Wi‑Fi vào web học code | `TruyCap:ChoCungWifi = true` trong cấu hình đang commit (`hoc-code/src/CodeDream.HocCode/appsettings.json:11`) | "Máy cùng Wi‑Fi hay ngoài Internet đều bị từ chối" (`hoc-code/README.md:96`) | Chủ dự án, vận hành |
| 3 | Giám sát AI lớp online mặc định | Lớp chưa có cài đặt → **bật** (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20`) | "mặc định **tắt**" (`hoc-online/README.md:186`) | Chủ dự án, pháp chế |
| 4 | Quyền chương của DeepCode | `BoQuaMucHocCode = false` → giới hạn theo QLĐT DeepCode (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9`) | Chú thích code: web thương hiệu khác "cho học sinh học mọi chương" (`hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:35-39`) | Chủ dự án |
| 5 | Bắt buộc camera / chia sẻ màn hình | Theo cài đặt từng lớp, tắt được từng loại (`hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:30-39`) | "Học sinh phải bật camera và chia sẻ toàn màn hình mới vào được lớp" (`hoc-online/README.md:15`) | Chủ dự án, giáo viên |
| 6 | Hình học sinh trong bản ghi hình | Máy chủ ghi bố cục `speaker`, không lọc track; việc không thu cam/màn hình học sinh dựa vào quyền subscribe trình duyệt học sinh tự đặt (`hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-367`) | "cam / màn hình học sinh không vào bản ghi" (`hoc-online/README.md:42-43`) | Lập trình viên (thử đầu–cuối) |
| 7 | "Sân chơi SQL" | Máy chấm có chế độ `@ghi` (`hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:216-223`); không tìm thấy trang/nút trong `wwwroot` | URD 1.0 mục 3.2 có user story "Sân chơi SQL … Cho sửa dữ liệu" | Lập trình viên |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người duyệt tài liệu (tên chủ dự án, tên đại diện giáo viên)? | Chủ dự án | Bảng thông tin đầu tài liệu |
| 2 | Phạm vi loại trừ: học phí, CRM (sale) có nằm ngoài phạm vi không? (QL-UR-NV-03, QL-UR-NV-05) | Chủ dự án | Mục 5.4, mục 1 |
| 3 | Thứ tự ưu tiên giữa các yêu cầu (bản cũ có MoSCoW không nguồn, đã bỏ) | Chủ dự án, đại diện giáo viên | Kế hoạch phát triển, kiểm thử |
| 4 | Số lượng người dùng dự kiến theo từng actor (bản cũ: vài trăm học sinh, vài chục thầy cô, 1–3 quản trị, 1–2 vận hành; không có căn cứ trong code) | Chủ dự án | Yêu cầu hiệu năng trong SRS |
| 5 | Thời hạn lưu dữ liệu học sinh (bài nộp, phiên Robo, câu hỏi, lượt thi, video, ảnh kiểm tra, ảnh bằng chứng AI)? Code HC không có cơ chế xoá; HO có một số hạn riêng | Chủ dự án, pháp chế | QL-UR-PH-06, tài liệu 10 |
| 6 | Có cần và lấy đồng ý của phụ huynh cho ghi hình, chụp kiểm tra, giám sát AI (mặc định bật) không, theo hình thức nào? (QL-UR-PH-05) — cần pháp chế xác nhận | Chủ dự án, pháp chế | HO-UR-HS-06, HO-UR-HS-08, HO-UR-HS-09, HO-UR-GV-05, HO-UR-GV-10 |
| 7 | Có cần báo cho học sinh khi thầy cô chụp kiểm tra màn hình/camera không? (HO-UR-HS-09) | Đại diện giáo viên, pháp chế | Trải nghiệm học sinh, dữ liệu cá nhân |
| 8 | `GET /api/thong-ke` cho mọi người đã đăng nhập (kể cả học sinh) xem là chủ ý? (HC-UR-VH-02) | Chủ dự án | Ma trận phân quyền |
| 9 | Trợ giảng và quản lý lớp là `thay-co` ở HC/HO, nhưng menu "Hỏi đáp học code" của QLĐT chỉ hiện cho `admin`, `giao_vien` (`qldt/src/CodeDream.Ui/Layout/AppLayout.razor:130`). Có cần hiện cho trợ giảng, quản lý? | Chủ dự án | QL-UR-GV-08, HC-UR-GV-01 |
| 10 | Mọi người dạy sửa/xoá được mọi bài trong ngân hàng bài (HC-UR-GV-08). Có cần giới hạn theo người tạo hoặc có bước duyệt (HC-UR-GV-13)? | Chủ dự án, đại diện giáo viên | Chất lượng nội dung bài |
| 11 | "Sân chơi SQL" (HC-UR-HS-17) còn là nhu cầu không, giao diện ở đâu? | Lập trình viên, giáo viên | Mục 3.2 |
| 12 | Yêu cầu màn hình ≥ 1280 px, điện thoại không phải mục tiêu (bản cũ) còn đúng không? | Đại diện giáo viên | Mục 9 |
| 13 | App di động QLĐT: địa chỉ API khi phát hành, có bản cho DeepCode không? (QL-UR-PH-04, DC-UR-PH-01) | Chủ dự án, vận hành | Phụ huynh DeepCode |
| 14 | Web tuyển sinh thật có đang gọi các API tích hợp không, từ mạng nào (Tailscale, LAN, Cloudflare)? (TH-UR-HT-01 đến TH-UR-HT-04) | Chủ dự án, vận hành | Phạm vi TH, ma trận phân quyền tầng mạng |
| 15 | Cách duyệt đề và gợi ý soạn sẵn do AI soạn (HC-UR-GV-13) | Đại diện giáo viên | Quy trình phát triển (tài liệu 11) |
| 16 | Giao diện Blazor QLĐT có kiểm quyền riêng ngoài việc ẩn/hiện menu không? (mở đầu mục 5) | Lập trình viên | Ma trận phân quyền |
| 17 | Khi nhập Excel, giao diện có bắt buộc bước kiểm tra (`xac_nhan=0`) trước khi ghi không? Máy chủ cho gửi thẳng `xac_nhan=1` (QL-UR-QT-07) | Lập trình viên, chủ dự án | Chất lượng dữ liệu nhập |
| 18 | Quản lý của lớp có cần ghi điểm danh không? Ma trận mặc định chỉ cho `quan_ly` xem `diem_danh`, nên nhánh "quản lý của lớp" trong kiểm phạm vi buổi không có tác dụng với quản lý thuần (QL-UR-GV-02, UC-76) | Chủ dự án | Ma trận phân quyền QLĐT |
| 19 | Trợ giảng ghi được đánh giá cuối khoá và phiếu nhưng không đọc được (GET cần `lop_lich:view`, trợ giảng có ma trận rỗng). Có cần cho trợ giảng đọc không? (QL-UR-GV-04) | Chủ dự án, đại diện giáo viên | Ma trận phân quyền QLĐT |
| 20 | Người dạy thay có được điều khiển lớp online (chụp kiểm tra, mic, chia nhóm, ghi hình, bảng trắng…) ngoài buổi mình dạy thay không? Code hiện chỉ chặn vào lớp, kết thúc, điểm danh (HO-UR-GV-01) | Chủ dự án | Ma trận phân quyền HO, rủi ro dữ liệu học sinh |
| 21 | Web tuyển sinh có kiểm `duoc_tu_van` trước khi gán người tư vấn không? QLĐT chỉ kiểm người dùng tồn tại và chỉ gán khi lead chưa có người (TH-UR-HT-04) | Chủ dự án, đội web tuyển sinh | Phạm vi TH, phân quyền lead |
