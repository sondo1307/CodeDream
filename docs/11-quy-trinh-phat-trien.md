# Quy trình phát triển

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | CD-TL-11 |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026 của repo `hoc-code/docs/`) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án, đại diện giáo viên (tên chưa được đưa) |
| Trạng thái | Bản nháp chờ duyệt |
| Chuẩn tham chiếu | ISO/IEC/IEEE 12207 (quy trình vòng đời, tham khảo), ISO/IEC/IEEE 29119-3 (tài liệu kiểm thử), OWASP ASVS 4.0 L1 (checklist review) |

## Phạm vi

Áp dụng cho mọi thay đổi trong repo `CodeDream` (nhánh đang dùng: `gop-monorepo`), gồm:

| Thư mục | Hệ thống | Tiền tố mã yêu cầu |
| --- | --- | --- |
| `hoc-code/` | Web học code (CodeDream và DeepCode dùng chung mã, khác cấu hình) | HC, DC |
| `qldt/` | Quản lý đào tạo: API PostgreSQL, web Blazor, app di động | QL |
| `hoc-online/` | Lớp học online (LiveKit, giám sát AI trong trình duyệt) | HO |
| (không có mã trong repo) | Web tuyển sinh: chỉ có API tích hợp phía web học code (`POST /api/tich-hop/tuyen-sinh/cham`, `hoc-code/src/CodeDream.HocCode/Program.cs:490`) và QLĐT (nhóm `/api/tich-hop/tuyen-sinh`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-93`) | TH |
| `docs/` | Bộ tài liệu này | — |
| `scripts/`, file gốc repo | Cài đặt, chạy, solution chung | — |

Tài liệu này không định nghĩa mã yêu cầu nào. Yêu cầu, kiểm thử, rủi ro nằm ở các tài liệu sở hữu ([SRS](03-SRS.md), [kế hoạch kiểm thử](08-ke-hoach-kiem-thu.md), [bảo mật và rủi ro](10-bao-mat-va-rui-ro.md)); liên kết giữa chúng ở [ma trận truy vết](12-ma-tran-truy-vet.md).

**Cách đọc mức độ.** Mỗi mục tách hai nhóm:

- **Đã làm**: có trong repo (code, script, file cấu hình, lịch sử git), kèm nguồn.
- **Đề xuất**: quy trình chưa có trong repo. Phần lớn lấy từ bản 1.0 (`git show HEAD:hoc-code/docs/11-quy-trinh-phat-trien.md`), đã sửa đường dẫn cho monorepo. Đề xuất chỉ có hiệu lực khi chủ dự án duyệt.

---

## 1. Cấu trúc monorepo

### 1.1 Đã làm

| Đường dẫn | Dùng để | Nguồn |
| --- | --- | --- |
| `CodeDream.slnx` | Solution chung: `/hoc-code/` (HocCode + Tests), `/hoc-online/` (HocOnline + Tests), `/qldt/` (Api, Shared, Ui, Web, Api.Tests). Không có app di động | `CodeDream.slnx:2-16` |
| `hoc-code/CodeDream.HocCode.slnx` | Solution riêng web học code (src + tests) | `hoc-code/CodeDream.HocCode.slnx:1-8` |
| `qldt/CodeDream.slnx` | Solution riêng QLĐT (Api, Shared, Ui, Web + tests) | `qldt/CodeDream.slnx:1-11` |
| `global.json` | Ghim .NET SDK `10.0.100`, `rollForward: latestFeature` | `global.json:2-5` |
| `compose.yaml` | PostgreSQL 16 cho QLĐT, chỉ nghe `127.0.0.1`, cổng mặc định 5433 | `compose.yaml:8-25` |
| `scripts/codedream.py` | Cài và chạy (chỉ thư viện chuẩn Python); lệnh `cai`, `chay`, `api`, `web`, `hoc`, `online`, `nhan-dien` (đã bỏ), `kiem-tra` | `scripts/codedream.py:1249-1251` |
| `run.sh`, `run.ps1` | Gọi `scripts/codedream.py chay` | `run.sh:6`, `run.ps1:8-17` |
| `.claude/launch.json` | 10 cấu hình chạy từng server cho Claude Code | `.claude/launch.json:5-118` |
| `.gitattributes` | Giữ xuống dòng LF cho `*.sh`, `scripts/*.py`, `compose.yaml`, Dockerfile chấm bài, file `.py` của bài | `.gitattributes:3-9` |
| `.gitignore` | Gộp quy tắc của `hoc-code/.gitignore` và `qldt/.gitignore`, thêm `hoc-online/` | `.gitignore:1-82` |
| `hoc-code/` | `src/CodeDream.HocCode`, `tests/CodeDream.HocCode.Tests`, `NguonBai/` (nguồn bài), `trien-khai/` (cài máy chủ), `CHANGELOG.md` | `CodeDream.slnx:3-4` (src, tests); `hoc-code/README.md:321` (`NguonBai/`); `hoc-code/README.md:252` (`trien-khai/`); `hoc-code/CHANGELOG.md:1` |
| `qldt/` | `src/CodeDream.Api`, `CodeDream.Shared`, `CodeDream.Ui`, `CodeDream.Web`, `CodeDream.Mobile`; `tests/CodeDream.Api.Tests`; `.config/dotnet-tools.json` (dotnet-ef 10.0.14) | `CodeDream.slnx:11-15` (Api, Shared, Ui, Web, Api.Tests); `qldt/README.md:19,48`, `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4` (Mobile, ngoài solution); `qldt/.config/dotnet-tools.json:5-6` |
| `hoc-online/` | `src/CodeDream.HocOnline`, `tests/CodeDream.HocOnline.Tests`, `tests/e2e`, `tests/qldt-gia`, `livekit/`, `nhan-dien-web/`, `nhan-dien/` | `CodeDream.slnx:7-8`, `hoc-online/README.md:107-111` (tests); `.gitignore:64,71,81` (`livekit/`, `nhan-dien/`, `nhan-dien-web/`) |
| `docs/` | Bộ tài liệu; `docs/cong-cu/kiem-tra-tai-lieu.cs` kiểm nhất quán; `docs/adr/`, `docs/mau/` | `docs/cong-cu/kiem-tra-tai-lieu.cs:1-11` |

App di động `qldt/src/CodeDream.Mobile` cố ý không nằm trong solution để `dotnet build` chạy được trên máy chưa cài công cụ mobile (`qldt/README.md:48`).

### 1.2 Những gì không vào git (Đã làm)

| Nhóm | Mẫu bị bỏ qua | Nguồn |
| --- | --- | --- |
| Bí mật, cấu hình máy | `.env`, `*.env`, `.env.*` (trừ `*.example`) | `.gitignore:4-10` |
| API key AI | `hoc-code/src/CodeDream.HocCode/api-keys.json`, `api-keys.*.json` | `.gitignore:39-40` |
| Dữ liệu thật web học code | `du-lieu/`, `du-lieu-deepcode/` | `.gitignore:42-43` |
| Kho file QLĐT | `qldt/**/du-lieu/` | `.gitignore:49` |
| Bí mật, dữ liệu hoc-online | `hoc-online/src/CodeDream.HocOnline/du-lieu/`, `bi-mat*.json`, `hoc-online/livekit/.env` | `.gitignore:60-64` |
| Gói chuyển máy | `codedream-chuyen-may-*.tar.gz` | `.gitignore:29` |
| Log | `*.log`, `/log/` | `.gitignore:23,33` |
| Cấu hình Claude Code riêng máy | `.claude/settings.local.json` | `.gitignore:56` |

---

## 2. Vòng đời một thay đổi

### 2.1 Đã làm (thực tế quan sát từ lịch sử git)

| Điều | Thực tế | Nguồn |
| --- | --- | --- |
| Nơi thay đổi đi vào | Lịch sử git không có commit "Merge pull request" nào trong 93 commit. Điều này không chứng minh là không dùng PR (PR gộp bằng squash/rebase không để lại dòng này) — xem Câu hỏi mở 2 | `git log --oneline` (0 dòng khớp "merge pull request") |
| Gộp nhánh | Bằng `git merge` thủ công (ví dụ `3fb55dc Merge branch 'gop-monorepo' of ...`, `640f70c Merge nhánh deepcode; ...`) | `git log --merges` |
| Ghi nhận yêu cầu | Không có thư mục `.github/` (không mẫu issue, PR, CI) | thư mục gốc repo |

⚠️ Cần xác nhận: có dùng GitHub Issues / Pull Request ngoài repo (trên giao diện GitHub) để theo dõi yêu cầu không?

### 2.2 Đề xuất

```
Yêu cầu (Issue hoặc mẫu yêu cầu thay đổi docs/mau/yeu-cau-thay-doi.md)
  → Phân tích: cập nhật URD/SRS nếu đổi hành vi; ma trận phân quyền nếu đổi quyền hoặc thêm API
  → Nhánh mới từ main
  → Code + test + tài liệu (cùng một PR)
  → Chạy dotnet test các dự án bị ảnh hưởng + script kiểm tra tài liệu
  → Pull Request → (CI khi có) → Review → Merge vào main
  → Phát hành (tag) → Triển khai (xem 09-trien-khai-van-hanh.md) → Theo dõi
```

Nhóm nhỏ nên dùng **GitHub Flow**: `main` luôn chạy được; mọi việc làm trên nhánh ngắn, merge bằng PR. Mẫu yêu cầu thay đổi: [docs/mau/yeu-cau-thay-doi.md](mau/yeu-cau-thay-doi.md); mẫu báo lỗi: [docs/mau/bao-loi.md](mau/bao-loi.md).

---

## 3. Nhánh

### 3.1 Đã làm

| Nhánh | Ghi chú | Nguồn |
| --- | --- | --- |
| `main` | Nhánh mặc định (`origin/HEAD -> origin/main`); `gop-monorepo` đi trước `main` 68 commit tại ngày khảo sát | `git branch -a`, `git log main..gop-monorepo` |
| `gop-monorepo` | Nhánh đang làm việc (gộp `hoc-code/`, `qldt/`, `hoc-online/` vào một repo) | `git branch -a` |
| `origin/deepcode` | Nhánh cũ của DeepCode (cách làm của ADR-0007), đã được thay bằng cấu hình thương hiệu theo ADR-0008; `git log gop-monorepo..origin/deepcode` ra 0 commit (mọi commit của nhánh đã có trong `gop-monorepo`) | `git branch -a`, `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:3,10`, `git log gop-monorepo..origin/deepcode` |

Không có quy ước tên nhánh nào được áp dụng trong thực tế: `git branch -a` chỉ có `main`, `gop-monorepo`, `origin/deepcode`, `origin/gop-monorepo`, `origin/main`; không nhánh nào theo mẫu `tinh-nang/...`, `sua-loi/...` của bản 1.0.

### 3.2 Đề xuất

| Loại | Mẫu tên | Ví dụ |
| --- | --- | --- |
| Tính năng | `tinh-nang/<hệ>-<mô-tả-ngắn>` | `tinh-nang/qldt-don-tu` |
| Sửa lỗi | `sua-loi/<hệ>-<mô-tả>` | `sua-loi/hoc-code-tle-java` |
| Nội dung bài | `noi-dung/<chương>` | `noi-dung/sql-c15` |
| Tài liệu | `tai-lieu/<mô-tả>` | `tai-lieu/chuan-hoa` |
| Vá khẩn | `va/<mô-tả>` | `va/lo-mat-khau` |

`<hệ>` là một trong `hoc-code`, `deepcode`, `qldt`, `hoc-online`, `tich-hop`. Không đẩy thẳng lên `main`. Nhánh sống ≤ 1 tuần; dài hơn thì chia nhỏ. Nhánh `gop-monorepo` hiện gom nhiều việc — nên merge vào `main` rồi áp dụng quy ước từ đó.

⚠️ Cần xác nhận: nhánh `origin/deepcode` còn dùng không, có xoá được không?

---

## 4. Commit

### 4.1 Đã làm

| Điều | Thực tế | Nguồn |
| --- | --- | --- |
| Số commit | 93 trên `gop-monorepo` | `git log --oneline` |
| Conventional Commits | 0 commit theo dạng `feat:`, `fix:`, `docs:`... | `git log --oneline` lọc theo tiền tố |
| Cách viết thực tế | Tiếng Việt có dấu, thường mở đầu bằng tên hệ thống hoặc tính năng rồi dấu hai chấm, ví dụ `QLĐT: giáo viên điểm danh cùng học viên...` (`3c6448e`), `Lớp online: chat chỉ giữ trong buổi...` (`30edfa1`), `DeepCode: script cài đặt trên máy mới` (`0ed6c00`), `Robo phiêu lưu: ...` (`f6c7913`) | `git log --oneline` |
| Commit không mô tả | Có commit tên `1` (`bdc2330`) | `git log --oneline` |

### 4.2 Đề xuất

Theo [Conventional Commits](https://www.conventionalcommits.org/), mô tả bằng tiếng Việt:

```
<loại>(<phạm vi>): <mô tả ngắn, thể mệnh lệnh>

<giải thích vì sao, nếu cần>
```

| Loại | Dùng khi |
| --- | --- |
| `feat` | Thêm tính năng |
| `fix` | Sửa lỗi |
| `content` | Thêm/sửa bài, test, gợi ý soạn sẵn |
| `docs` | Tài liệu |
| `test` | Chỉ thêm/sửa test |
| `refactor` | Đổi cấu trúc, không đổi hành vi |
| `perf` | Hiệu năng, giảm token |
| `chore` | Script, cấu hình, phụ thuộc |
| `security` | Vá bảo mật |

Phạm vi gợi ý cho monorepo: hệ thống trước, module sau — `hoc-code/robo`, `hoc-code/cham`, `hoc-code/de-thi`, `deepcode`, `qldt/luong`, `qldt/lop`, `hoc-online/giam-sat-ai`, `hoc-online/chat`, `tich-hop`, `trien-khai`, `docs`.

Ví dụ: `feat(qldt/lop): giáo viên điểm danh cùng học viên trong buổi`, `fix(hoc-code/cham): TLE sai khi Java khởi động chậm`.

Nếu chủ dự án muốn giữ cách viết hiện tại (tên hệ thống + dấu hai chấm), tối thiểu nên cấm commit không mô tả như `1`.

---

## 5. Build

### 5.1 Đã làm

| Việc | Lệnh | Nguồn |
| --- | --- | --- |
| Build toàn bộ (máy làm việc) | `dotnet build CodeDream.slnx -v q --nologo` (cấu hình Debug mặc định), chạy trong bước `cai` của script | `scripts/codedream.py:789-797` |
| Khôi phục công cụ EF | `dotnet tool restore` trong `qldt/` (chỉ cần khi tạo migration; lỗi chỉ cảnh báo) | `scripts/codedream.py:790-793` |
| Chạy từng server khi phát triển | `dotnet run --project <dự án> --no-launch-profile`; API nhận `ENV_FILE`, web QLĐT nhận `ASPNETCORE_ENVIRONMENT`, hoc-online nghe `0.0.0.0` | `scripts/codedream.py:917-943` |
| Build cho máy chủ chạy nền | `dotnet build ... -c Release` cho web học code và API QLĐT; máy chủ Windows chạy hai dịch vụ này bằng file `bin/Release/net10.0/*.dll`. Ngoại lệ: web QLĐT (Blazor) trên máy chủ Windows chạy bằng `dotnet run --project ...`, không chạy dll Release | `hoc-code/trien-khai/cai-dat-windows.ps1:145-146`, `hoc-code/trien-khai/chay-server.ps1:68,74,77`, `hoc-code/trien-khai/cai-dat-linux.sh:127-128` |
| Lớp online trên máy chủ Windows | Chỉ bật khi đã có `bi-mat.json` và đã build Release | `hoc-code/trien-khai/chay-server.ps1:82-90` |
| Thay đổi lược đồ CSDL QLĐT | `dotnet tool restore` rồi `cd src/CodeDream.Api && dotnet ef migrations add <TenMigration> -o Data/Migrations`; API tự áp dụng migration khi khởi động | `qldt/README.md:66-70` |
| App di động | Build riêng (MAUI workload, Android SDK/JDK 17 hoặc Xcode) | `qldt/README.md:48-55` |

Các dự án trong `CodeDream.slnx` nhắm `net10.0` và bật `Nullable` (ví dụ `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:4-5`, `qldt/src/CodeDream.Api/CodeDream.Api.csproj:23-24`, `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:4-5`); app di động (ngoài solution) nhắm `net10.0-android;net10.0-ios` (`qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4`).

⚠️ Cần xác nhận: script cài máy chủ Windows chỉ build Release web học code và API QLĐT (`hoc-code/trien-khai/cai-dat-windows.ps1:145-146`); ai/lệnh nào build Release `hoc-online` mà `chay-server.ps1` cần?

### 5.2 Đề xuất

- Trước khi đẩy: `dotnet build CodeDream.slnx` không lỗi (từ gốc repo).
- Khi đã ổn định số cảnh báo: thêm `--warnaserror` trong CI (mục 11).

---

## 6. Kiểm thử từng dự án

### 6.1 Đã làm: lệnh

| Dự án | Lệnh (chạy từ gốc repo) | Điều kiện | Nguồn |
| --- | --- | --- | --- |
| Web học code | `dotnet test hoc-code/tests/CodeDream.HocCode.Tests` | Một số test gọi `python`/`python3`, trình biên dịch thật | `hoc-code/README.md:481` (chạy trong `hoc-code/`), `docs/_khao-sat/test-hoc-code.log` dòng 1 |
| Web học code: lời giải mẫu mọi bài | `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau` (trong `hoc-code/`) | Mặc định test `return` sớm khi không đặt biến; bài SQL dùng `SQL_QUAN_TRI` nếu có | `hoc-code/tests/CodeDream.HocCode.Tests/LoiGiaiMauTests.cs:11-12,22,28-30`, `hoc-code/README.md:324` |
| Web học code: hộp cách ly Docker | `CAN_DOCKER=1 dotnet test --filter HopDocker` | Không có Docker thì test bỏ qua, trừ khi `CAN_DOCKER=1` | `hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:33-37`, `hoc-code/README.md:92,264-265` |
| Web học code: chất lượng Robo | `dotnet run --project src/CodeDream.HocCode -- kiem-thu` (tuỳ chọn `--gioi-han`, `--lo`, `--nghi`) | Chưa có API key AI thì Robo chạy chế độ thử, và ở chế độ thử kết luận của bộ kiểm thử không có giá trị | `hoc-code/README.md:484-493`, `README.md:77` |
| QLĐT | `dotnet test qldt/tests/CodeDream.Api.Tests` | EF Core InMemory | `qldt/tests/CodeDream.Api.Tests/CodeDream.Api.Tests.csproj:11-15` |
| Lớp online: đơn vị | `dotnet test hoc-online/tests/CodeDream.HocOnline.Tests` | — | `hoc-online/README.md:107` |
| Lớp online: e2e | `cd hoc-online/tests/e2e && npm install && node chay.mjs` | Node 18+, Chrome, Python 3 (QLĐT giả), LiveKit đang chạy; cả bộ ~13–14 phút | `hoc-online/README.md:108`, `hoc-online/tests/e2e/README.md:10-12,17-20` (điều kiện), `hoc-online/tests/e2e/README.md:26-27` (thời lượng) |
| Giám sát AI (trình duyệt) | `node --test hoc-online/nhan-dien-web/test/*.test.mjs` | Node | `hoc-online/nhan-dien-web/README.md:164` |

Công cụ test .NET: xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1 (`hoc-code/tests/CodeDream.HocCode.Tests/CodeDream.HocCode.Tests.csproj:11-14`, `qldt/tests/CodeDream.Api.Tests/CodeDream.Api.Tests.csproj:11-15`, `hoc-online/tests/CodeDream.HocOnline.Tests/CodeDream.HocOnline.Tests.csproj:11-13`).

### 6.2 Đã làm: kết quả đo ngày 2026-12-02 (Windows 10, dotnet 10.0.404)

| Dự án | Kết quả | Nguồn |
| --- | --- | --- |
| Web học code | 515 ca: 447 đạt, 68 hỏng (56 s) | `docs/_khao-sat/test-hoc-code.log` dòng 844 |
| QLĐT | 201 ca: 201 đạt (5 s); có cảnh báo xung đột phiên bản `Microsoft.EntityFrameworkCore.Relational` 10.0.4 / 10.0.14 | `docs/_khao-sat/test-qldt.log` dòng 5-20 |
| Lớp online | 344 ca: 344 đạt (4 s) | `docs/_khao-sat/test-hoc-online.log` dòng 8 |

68 ca hỏng của web học code đều thuộc `PhieuLuuTests` và `PhieuLuuNgonNguTests`: test gọi `python` / `python3` (`hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuTests.cs:27`, `hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuNgonNguTests.cs:28`) nhưng máy đo chỉ có bí danh Microsoft Store, không có Python thật. Phân tích chi tiết và kết quả chính thức ở [kế hoạch kiểm thử](08-ke-hoach-kiem-thu.md).

Lưu ý cho người đọc số liệu: nhiều test `return` sớm khi thiếu công cụ (Docker, trình biên dịch, biến `CHAM_TOAN_BO`) và xUnit vẫn tính là "đạt", ví dụ `hoc-code/tests/CodeDream.HocCode.Tests/LoiGiaiMauTests.cs:22`, `hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:33-37`.

### 6.3 Đề xuất: test bắt buộc theo loại thay đổi

| Thay đổi | Phải chạy |
| --- | --- |
| Bất kỳ thay đổi code | `dotnet test` của mọi dự án test bị ảnh hưởng (bảng 6.1) |
| Đổi bài, test, lời giải mẫu | `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau` |
| Đổi hộp cách ly, bộ chạy code | `CAN_DOCKER=1 dotnet test --filter HopDocker` |
| Đổi prompt, model, kiểm tra lộ đáp án của Robo | Bộ kiểm thử `kiem-thu`, ghi kết quả vào PR |
| Đổi giao diện / luồng lớp online | e2e `node chay.mjs` và `node --test` của `nhan-dien-web` |
| Đổi API tích hợp giữa các hệ thống | Test client hai phía (ví dụ `HocCodeClientTests` của QLĐT, `QldtClientTests` của web học code và lớp online) |

---

## 7. Pull Request và review

### 7.1 Đã làm

Chưa có PR, mẫu PR hay quy tắc bảo vệ nhánh trong repo (xem mục 2.1).

### 7.2 Đề xuất

**Mô tả PR gồm:** việc gì, vì sao, mã yêu cầu liên quan (dạng `<HỆ>-FR-<MODULE>-<số>`, `<HỆ>-UR-<ACTOR>-<số>`), hệ thống bị ảnh hưởng (web học code / DeepCode / QLĐT / lớp online / tích hợp), cách đã kiểm thử, ảnh chụp nếu đổi giao diện.

**Checklist review** (bám OWASP ASVS 4.0 L1 ở mức tối thiểu):

- [ ] Kiểm quyền ở máy chủ cho mọi API mới; đã cập nhật ma trận phân quyền của đúng hệ thống ([04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md) và tài liệu 04.x) và đặc tả API ([07-dac-ta-api.md](07-dac-ta-api.md) và 07.x).
- [ ] API tích hợp (khoá `X-Tich-Hop-Key`) không lộ thêm dữ liệu ngoài phạm vi đã đặc tả; hai phía (QLĐT, web học code, lớp online) cùng được cập nhật.
- [ ] Không gửi xuống trình duyệt: test ẩn, gợi ý soạn sẵn, lời giải, mật khẩu, khoá.
- [ ] Không gửi dữ liệu cá nhân (họ tên, SĐT, lớp) sang nhà cung cấp AI.
- [ ] Không commit file bí mật hay dữ liệu thật (mục 1.2): `api-keys*.json`, `.env*`, `bi-mat*.json`, `du-lieu*/`, gói chuyển máy.
- [ ] Đầu vào có giới hạn độ dài/số lượng.
- [ ] Đổi lược đồ CSDL QLĐT có migration đi kèm.
- [ ] Có test cho hành vi mới / lỗi đã sửa; `dotnet test` đạt (mục 6).
- [ ] Cập nhật tài liệu liên quan trong `docs/`, chạy script kiểm tra tài liệu (mục 12) và ghi `CHANGELOG` (mục 9).

Ít nhất **1 người duyệt** (khi chỉ có một lập trình viên: tự review sau ≥ 1 giờ hoặc dùng công cụ review tự động).

⚠️ Cần xác nhận: ai là người duyệt PR cho từng hệ thống?

---

## 8. Definition of Done (Đề xuất)

Một việc chỉ "xong" khi:

1. Code đã merge vào `main` qua PR.
2. `dotnet test` của các dự án bị ảnh hưởng đạt; các bộ có điều kiện (mục 6.3) đạt khi liên quan.
3. Tài liệu (SRS, ma trận phân quyền, đặc tả API, ma trận truy vết) khớp hành vi mới; `dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs` không báo lỗi.
4. Đã chạy thử trên trình duyệt với ít nhất 2 vai trò (ví dụ học sinh và giáo viên) nếu đổi giao diện/quyền; với cả hai thương hiệu nếu đổi phần dùng chung.
5. CHANGELOG của hệ thống liên quan có dòng mô tả.

---

## 9. Phiên bản, CHANGELOG và phát hành

### 9.1 Đã làm

| Điều | Thực tế | Nguồn |
| --- | --- | --- |
| CHANGELOG | Chỉ có `hoc-code/CHANGELOG.md`, theo Keep a Changelog, đánh số SemVer; có mục `[Chưa phát hành]` và `[0.1.0] · 2026-11` | `hoc-code/CHANGELOG.md:3,5,15` |
| QLĐT, lớp online | Không có CHANGELOG | thư mục `qldt/`, `hoc-online/` |
| Tag | 0 tag | `git tag` |
| Phát hành lên máy chủ | Không có quy trình phát hành theo phiên bản; máy chủ chạy từ bản checkout repo và build Release tại chỗ (chi tiết ở [triển khai – vận hành](09-trien-khai-van-hanh.md)) | `hoc-code/trien-khai/cai-dat-windows.ps1:145-146`, `hoc-code/trien-khai/cai-dat-linux.sh:127-128` |

### 9.2 Đề xuất

- Đánh số theo **SemVer** `MAJOR.MINOR.PATCH`, mỗi hệ thống một dòng phiên bản:
  - MAJOR: đổi phá vỡ API tích hợp (web tuyển sinh, QLĐT, lớp online đang dùng), hoặc đổi định dạng dữ liệu (`du-lieu/`, lược đồ CSDL) cần chuyển đổi.
  - MINOR: tính năng mới, thêm chương/bài.
  - PATCH: sửa lỗi, sửa nội dung nhỏ.
- Tag theo hệ thống trên `main`: `hoc-code/vX.Y.Z`, `qldt/vX.Y.Z`, `hoc-online/vX.Y.Z`.
- Thêm `qldt/CHANGELOG.md`, `hoc-online/CHANGELOG.md` theo cùng mẫu Keep a Changelog (*Thêm*, *Thay đổi*, *Sửa*, *Bảo mật*).
- API tích hợp đổi phá vỡ: báo đội liên quan trước ≥ 1 tuần; nếu được thì hỗ trợ song song cả hai dạng một thời gian.
- Lịch phát hành gợi ý: mỗi 2 tuần, ngoài giờ học; vá khẩn bất kỳ lúc nào.

⚠️ Cần xác nhận: một CHANGELOG chung cho monorepo hay mỗi hệ thống một file; một số phiên bản chung hay riêng?

---

## 10. Quy ước code

### 10.1 Đã làm (quan sát được trong code)

| Chủ đề | Quan sát | Nguồn |
| --- | --- | --- |
| Đặt tên | Tiếng Việt không dấu, PascalCase cho kiểu và thành viên (ví dụ `NhaCungCapOptions`, `ChayCodeOptions`, `LiveKitOptions`) | `hoc-code/src/CodeDream.HocCode/AI/NhaCungCapOptions.cs:4`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChayCodeOptions.cs:20`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:8` |
| Cấu trúc module | Web học code và lớp online: mỗi module một thư mục, phần lớn endpoints trong `<Module>Endpoints*.cs` (ví dụ `DeThi/DeThiEndpoints.cs`; lớp online tách một module ra nhiều file `LopEndpoints.cs`, `LopEndpointsThietBi.cs`, `LopEndpointsThuMuc.cs`, `LopEndpointsV3.cs`). Ngoại lệ: một phần route web học code khai báo thẳng trong `Program.cs`; lớp online khai báo `GET /api/che-do-thu` trong `Lop/CheDoThu.cs`. QLĐT: mọi lệnh `Map*` của API nằm trong thư mục `Endpoints/` (grep `Map(Get\|Post\|Put\|Delete\|Group)` ngoài `Endpoints/` không thấy) | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:17-19`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:37`, `hoc-code/src/CodeDream.HocCode/Program.cs:242-245`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:75`, thư mục `qldt/src/CodeDream.Api/Endpoints/` |
| Cấu hình | Lớp `*Options` gắn với `appsettings*.json`; bí mật ở `api-keys*.json` (web học code), `.env` (QLĐT), `bi-mat*.json` (lớp online) — đều không vào git | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:8`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:7`, `.gitignore:39-40,62` |
| Giờ Việt Nam | Cố định UTC+7 ở nhiều nơi | `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:102`, `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:25`, `qldt/src/CodeDream.Api/Infrastructure/Vn.cs:6` |
| Thời gian tiêm được | Một số service nhận `TimeProvider` (ví dụ đề thi, thử thách) | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:56`, `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:100,105` |
| Giao diện | Web học code và lớp online: file HTML/JS/CSS tĩnh trong `wwwroot/`, phục vụ bằng `UseDefaultFiles` + `UseStaticFiles`; không có `package.json` hay bước build JavaScript trong hai dự án này (`find hoc-code/src hoc-online/src -name package.json` không ra file nào). QLĐT: Blazor + Tabler (CSS thuần, không cần Node) | `hoc-code/src/CodeDream.HocCode/Program.cs:228-229`, `hoc-online/src/CodeDream.HocOnline/Program.cs:225,236`, `qldt/README.md:61` |
| Định dạng | Không có `.editorconfig`, không có cấu hình `dotnet format` | thư mục gốc repo |

### 10.2 Đề xuất

| Chủ đề | Quy ước |
| --- | --- |
| Phân quyền | Kiểm trong service / endpoint ở máy chủ, không chỉ ở giao diện |
| Thời gian | Dùng `TimeProvider` được tiêm vào ở code mới; "hôm nay" tính UTC+7 |
| Chú thích | Viết vì sao, bằng tiếng Việt; câu thông báo cho học sinh xưng "em" |
| Định dạng | Thêm `.editorconfig` ở gốc rồi chạy `dotnet format` trước khi commit |
| Giao diện | Không thêm framework/bước build JavaScript khi chưa có ADR |
| Phụ thuộc mới | Cần lý do trong PR; ưu tiên thư viện chính thức, đang được bảo trì; ghim phiên bản |

---

## 11. CI (Đề xuất, chưa có trong repo)

Repo không có `.github/workflows/` (mục 2.1). Bản đề xuất cho monorepo:

```yaml
# .github/workflows/ci.yml (đề xuất, chưa thêm vào repo)
name: CI
on: [pull_request, push]
jobs:
  dotnet:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { global-json-file: global.json }
      - run: dotnet build CodeDream.slnx
      - run: dotnet test hoc-code/tests/CodeDream.HocCode.Tests
      - run: dotnet test qldt/tests/CodeDream.Api.Tests
      - run: dotnet test hoc-online/tests/CodeDream.HocOnline.Tests
      - run: dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs
      - run: dotnet list CodeDream.slnx package --vulnerable --include-transitive
  node:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-node@v4
        with: { node-version: 20 }
      - run: node --test hoc-online/nhan-dien-web/test/*.test.mjs
  bi-mat:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
        with: { fetch-depth: 0 }
      - uses: gitleaks/gitleaks-action@v2
```

Ghi chú (Đề xuất, chưa kiểm): các test Robo phiêu lưu hỏng trên máy đo Windows vì thiếu Python thật (mục 6.2) có thể đạt trên máy chạy CI có `python3` — ⚠️ Cần xác nhận: chạy thử `dotnet test hoc-code/tests/CodeDream.HocCode.Tests` trên `ubuntu-latest` để biết 68 ca này có đạt không. E2e lớp online và bộ `kiem-thu` của Robo (cần LiveKit, Chrome, API key) không nên chạy mỗi commit.

---

## 12. Quản lý thay đổi tài liệu

### 12.1 Đã làm

| Điều | Thực tế | Nguồn |
| --- | --- | --- |
| Vị trí | `docs/` ở gốc monorepo (chuyển từ `hoc-code/docs/`); README của web học code trỏ về đây | `hoc-code/README.md:5` |
| Script kiểm tra | `dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs` từ gốc repo; thoát 0 khi không lỗi, 1 khi có lỗi | `docs/cong-cu/kiem-tra-tai-lieu.cs:1-3` |
| Các loại lỗi | `MA` (mã tham chiếu phải được định nghĩa, không định nghĩa hai lần, không dùng mã cũ không tiền tố), `RTM` (mọi mã UR, FR có trong ma trận truy vết), `LIENKET` (liên kết nội bộ và `#mục` mở được), `NGUON` (trích dẫn `đường-dẫn:dòng` trỏ đúng file, dòng nằm trong file), `API` (mọi route `Map*` trong code có trong 07*.md và 04*.md), `CHM` (có "Cần xác nhận" thì phải có mục "Câu hỏi mở") | `docs/cong-cu/kiem-tra-tai-lieu.cs:5-11` |
| Tiền tố mã | Script chỉ nhận mã có tiền tố `HC`, `DC`, `QL`, `HO`, `TH` và loại `BR`, `UR`, `FR`, `NFR`, `TC`, `RR` | `docs/cong-cu/kiem-tra-tai-lieu.cs:26-28` |
| Phạm vi quét | Mọi `*.md` trong `docs/`, trừ thư mục bắt đầu bằng `.` hoặc `_` (ví dụ `docs/_khao-sat/`) | `docs/cong-cu/kiem-tra-tai-lieu.cs:42-44` |
| ADR | Mỗi quyết định một file `NNNN-ten.md`, số tăng dần, không dùng lại số. Không sửa phần **Quyết định** của ADR đã chấp nhận; được phép thêm nguồn, sửa đường dẫn cho đúng bố cục repo, đổi trạng thái và thêm mục "Ghi chú cập nhật". Quyết định mới thay thế hoặc nới quyết định cũ thì tạo ADR mới và ghi quan hệ ở trường Trạng thái của cả hai | `docs/adr/README.md:27-29` |
| Biểu mẫu | Trong `docs/mau/`: yêu cầu thay đổi, báo lỗi, biên bản nghiệm thu, biên bản sự cố dữ liệu, đánh giá tác động dữ liệu, yêu cầu của chủ thể dữ liệu; danh mục ở [mau/README.md](mau/README.md) | [mau/yeu-cau-thay-doi.md](mau/yeu-cau-thay-doi.md), [mau/bao-loi.md](mau/bao-loi.md), [mau/bien-ban-nghiem-thu.md](mau/bien-ban-nghiem-thu.md), [mau/bien-ban-su-co-du-lieu.md](mau/bien-ban-su-co-du-lieu.md), [mau/danh-gia-tac-dong-du-lieu.md](mau/danh-gia-tac-dong-du-lieu.md), [mau/yeu-cau-chu-the-du-lieu.md](mau/yeu-cau-chu-the-du-lieu.md) |

### 12.2 Đề xuất

1. Tài liệu sống cùng code: sửa hành vi thì sửa tài liệu trong cùng PR (đổi quyền → 04.x; thêm/đổi route → 07.x và 04.x; đổi dữ liệu → 06.x; đổi yêu cầu → URD/SRS và [ma trận truy vết](12-ma-tran-truy-vet.md)).
2. Mỗi khẳng định mới về hành vi kèm nguồn `đường/dẫn/từ/gốc/repo:dòng`; khi sửa code làm lệch số dòng, chạy lại script và sửa trích dẫn (`NGUON` chỉ bắt dòng vượt quá file, không bắt dòng lệch nội dung).
3. Mã yêu cầu chỉ định nghĩa một lần trong tài liệu sở hữu; không tái sử dụng mã đã huỷ.
4. Chỗ code không trả lời được ghi "⚠️ Cần xác nhận" và đưa vào mục "Câu hỏi mở" cuối tài liệu.
5. Chạy `dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs` trước khi đẩy; đưa vào CI (mục 11).
6. Quyết định kiến trúc mới → thêm ADR theo [mẫu](adr/0000-mau.md).
7. Rà soát toàn bộ `docs/` mỗi quý; cập nhật bảng lịch sử phiên bản ở [README](README.md).

---

## 13. Nội dung bài (đề, test, gợi ý) của web học code

### 13.1 Đã làm

| Điều | Thực tế | Nguồn |
| --- | --- | --- |
| Bài trên web | Xếp theo chương trong `Data/chuong/<id>/` (DeepCode: `DataDeepCode/`) | `hoc-code/README.md:305` (`Data/`), `hoc-code/README.md:370` (`DataDeepCode/`) |
| Nguồn bài | Lời giải mẫu và bộ sinh test ở `NguonBai/<chương>/loigiai` và `sinh`. README ghi "ngoài web; Robo không đọc", nhưng trang Soạn bài của web có đọc lời giải trong `NguonBai/` khi bài chưa có bản soạn (xem Vấn đề mở 9). Không thấy code trợ giảng (`TroGiang/`) gọi `NguonBai` hay `LoiGiai` (grep) | `hoc-code/README.md:321`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:165-170`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:92` |
| Ghi chú chỗ cần thầy cô xác nhận | Ví dụ `NguonBai/toan-va-python-ghi-chu.md` | `hoc-code/README.md:314` |
| Kiểm bài DeepCode | `python3 NguonBai/deepcode/cong-cu/kiem_bai.py --buoi N`, rồi `tao_data.py` dựng lại `DataDeepCode/` | `hoc-code/README.md:369-370` |
| Kiểm lời giải mẫu | `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau` | `hoc-code/README.md:324,371` |
| Gợi ý soạn sẵn không chứa khối code | Test `MoiGoiYSoanSan_KhongCoKhoiCode` | `hoc-code/tests/CodeDream.HocCode.Tests/TroGiangTests.cs:931` |
| Soạn bài trên web | Trang Soạn bài cho thầy cô, quản trị; bản soạn lưu ở `du-lieu/soan-bai/`, không ghi vào `Data/`; tính năng nằm ở mục `[Chưa phát hành]` của CHANGELOG. Mã nguồn chưa commit tại ngày khảo sát (thư mục `SoanBai/`, `wwwroot/thay-co/soan-bai.html` và test `SoanBaiTests.cs` chưa được git theo dõi) | `hoc-code/CHANGELOG.md:5,8`; `git status` (`?? hoc-code/src/CodeDream.HocCode/SoanBai/`) |

### 13.2 Đề xuất

1. Bài do AI soạn: một agent khác **giải mù** (chỉ đọc đề) để bắt đề mơ hồ.
2. Bài có ít test: thêm test tự sinh trước khi dùng.
3. Thầy cô đọc lại trước khi dùng rộng; ghi chỗ cần xác nhận vào `NguonBai/*ghi-chu.md`.
4. Bản soạn trên web (`du-lieu/soan-bai/`) cần được đưa ngược vào `Data/` / `NguonBai/` theo quy trình có review — ⚠️ Cần xác nhận: có đưa ngược không, hay bản soạn là nguồn chính?

---

## 14. Ngày đầu tiên của lập trình viên mới (checklist 1 ngày)

Mục tiêu: cuối ngày chạy được cả ba hệ thống trên máy mình, chạy được test, hiểu chỗ đọc tiếp. Các bước dưới đây chỉ dùng lệnh đã có trong repo (Đã làm); thứ tự và thời lượng là Đề xuất.

### Buổi sáng: cài và chạy (≈ 3 giờ)

- [ ] Cài git, .NET 10 SDK, Docker Desktop, Python 3 (bảng cài theo hệ điều hành ở `README.md:24-29`). Trên Windows cài Python thật (`winget install Python.Python.3.12`), không dùng bí danh Microsoft Store — thiếu Python thật làm 68 ca test web học code hỏng (mục 6.2).
- [ ] (Tuỳ chọn) Node.js ≥ 18 để tải mô hình AI cho lớp online và chạy test `node --test` (`README.md:61-62`).
- [ ] Clone repo, chạy `python3 scripts/codedream.py kiem-tra` để xem máy còn thiếu gì (chỉ báo, không sửa) — `scripts/codedream.py:1134-1237`.
- [ ] Chạy `./run.sh` (Windows: `.\run.ps1`): tạo file cấu hình còn thiếu, bật PostgreSQL, build image chấm bài (lần đầu 5–10 phút), build `CodeDream.slnx`, bật API QLĐT → web QLĐT → web học code, và thêm lớp online chỉ khi đủ ba điều kiện: Docker đang chạy, cổng lớp online còn trống, bật được LiveKit — `README.md:41-50`, `scripts/codedream.py:1049-1101` (điều kiện lớp online: `scripts/codedream.py:1053-1061`).
- [ ] Lưu **mật khẩu admin QLĐT** in ra ở lần đầu (tài khoản `admin`) — `README.md:45`. Không dán mật khẩu này vào chat, issue, commit.
- [ ] Mở http://localhost:3000 (web QLĐT), http://localhost:3100 (web học code); thử DeepCode bằng `./run.sh --thuong-hieu deepcode` (cổng 4000/4100) — `README.md:13-16`.
- [ ] (Tuỳ chọn) Nạp dữ liệu mẫu QLĐT: `cd qldt/src/CodeDream.Api && dotnet run -- seed --giu` (chỉ thêm). **Không** chạy `seed` không kèm `--giu` trên CSDL có dữ liệu thật: lệnh này xoá sạch dữ liệu nghiệp vụ — `qldt/README.md:40-41`.
- [ ] Chưa có API key AI thì Robo chạy chế độ thử, web vẫn dùng được — `README.md:77`.

### Buổi chiều: test và đọc (≈ 4 giờ)

- [ ] Chạy ba bộ test .NET (mục 6.1) và so với kết quả mục 6.2.
- [ ] Đọc theo thứ tự: [thuật ngữ](00-thuat-ngu.md) → [SRS](03-SRS.md) phần hệ thống mình làm (03.x) → [kiến trúc](05-kien-truc.md) → [đặc tả API](07-dac-ta-api.md) (07.x) → [ma trận phân quyền](04-ma-tran-phan-quyen.md) (04.x) → các [ADR](adr/README.md).
- [ ] Đọc README của hệ thống mình làm: [hoc-code](../hoc-code/README.md), [qldt](../qldt/README.md), [hoc-online](../hoc-online/README.md).
- [ ] Chạy `dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs` để biết tình trạng tài liệu.
- [ ] Biết những gì không được commit (mục 1.2) và những gì chứa dữ liệu cá nhân học sinh (xem [bảo mật và rủi ro](10-bao-mat-va-rui-ro.md)).
- [ ] Trong Claude Code: dùng cấu hình chạy từng server ở `.claude/launch.json` (`qldt-api`, `qldt-web`, `hoc-code`, `hoc-online`, bản `*-deepcode`, `hoc-code-thu` với dữ liệu thử ở `bin/du-lieu-thu`) — `.claude/launch.json:5-118` (`hoc-code-thu` ở dòng 76-94).

### Cuối ngày

- [ ] Làm một thay đổi nhỏ trên nhánh riêng (mục 3.2), chạy test liên quan, tự đi qua checklist review (mục 7.2) — chưa đẩy lên `main`.

⚠️ Cần xác nhận: lập trình viên mới được cấp dữ liệu thật (gói chuyển máy `--goi`, API key AI) hay chỉ dùng dữ liệu mẫu? Gói chuyển máy chứa mật khẩu, khoá và toàn bộ CSDL (`README.md:91`).

---

## Vấn đề mở

| # | Vấn đề | Nguồn A | Nguồn B |
| --- | --- | --- | --- |
| 1 | Bản 1.0 của tài liệu này quy định GitHub Flow, PR, Conventional Commits, tag `vX.Y.Z`, `dotnet format`; lịch sử git có 0 PR merge, 0 commit dạng Conventional Commits, 0 tag, không có `.editorconfig` | `git show HEAD:hoc-code/docs/11-quy-trinh-phat-trien.md` (mục 1, 3, 6, 7) | `git log`, `git tag` |
| 2 | `CodeDream.slnx` (bản đang sửa, chưa commit) tham chiếu `qldt/tests/CodeDream.Api.Tests`, nhưng thư mục `qldt/tests/` chưa được git theo dõi: clone mới sẽ không có dự án test này | `CodeDream.slnx:15` | `git status` (`?? qldt/tests/`) |
| 3 | README gốc mô tả solution chung chỉ gồm "web học code + test, API, Shared, Ui, Web"; solution thực có thêm lớp online + test và test QLĐT | `README.md:108` | `CodeDream.slnx:6-9,15` |
| 4 | README gốc nói `run.sh` bật ba server và "Ctrl+C để tắt cả ba"; script bật thêm lớp online khi có Docker | `README.md:48-50` | `scripts/codedream.py:1049-1061` |
| 5 | README gốc nói `.claude/launch.json` có `qldt-api`, `qldt-web`, `hoc-code` và bản `*-deepcode`; file thực có 10 cấu hình (thêm `hoc-code-cloudflare`, `hoc-code-thu`, `hoc-online`, `hoc-online-deepcode`) | `README.md:71` | `.claude/launch.json:31-41,75-118` |
| 6 | `.gitignore` gốc ghi quy tắc "giống nhau" với `hoc-code/.gitignore`, nhưng thiếu `trien-khai/thuong-hieu.txt` (file con vẫn có hiệu lực trong thư mục của nó) | `.gitignore:1` | `hoc-code/.gitignore:36` |
| 7 | `hoc-code/README.md` ghi lệnh test `dotnet test tests/CodeDream.HocCode.Tests` (đường dẫn tính từ `hoc-code/`); bản 1.0 kế hoạch CI dùng cùng đường dẫn nhưng chạy từ gốc repo sẽ không tìm thấy | `hoc-code/README.md:481` | `CodeDream.slnx:4` |
| 8 | README e2e lớp online mặc định đường dẫn Chrome và thư mục build của macOS; trên Windows phải đặt biến `CHROME`, `BUILD` | `hoc-online/tests/e2e/README.md:10,22` | `hoc-online/tests/e2e/chay.mjs:27` |
| 9 | README web học code ghi lời giải mẫu trong `NguonBai/` nằm "ngoài web"; code trang Soạn bài đọc lời giải từ `NguonBai/` khi chưa có bản soạn và trả qua API Soạn bài (chỉ thầy cô, quản trị). ADR-0002 bản cũ cũng ghi lời giải chỉ ở `NguonBai/` | `hoc-code/README.md:321`, `docs/adr/README.md:72` | `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:165-170`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:92` |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Người duyệt tài liệu này (chủ dự án, đại diện giáo viên) là ai? | Chủ dự án | Trạng thái tài liệu |
| 2 | Có dùng GitHub Issues / Pull Request trên giao diện GitHub để theo dõi yêu cầu không? | Chủ dự án | Mục 2, 7 |
| 3 | Quy ước nhánh và commit nào thực sự áp dụng: Conventional Commits (đề xuất) hay giữ cách viết "Hệ thống: mô tả" hiện tại? | Chủ dự án | Mục 3, 4 |
| 4 | Nhánh `origin/deepcode` còn dùng không, có xoá được không? Khi nào merge `gop-monorepo` vào `main`? | Chủ dự án | Mục 3 |
| 5 | Ai là người duyệt PR cho từng hệ thống (web học code, QLĐT, lớp online, tích hợp)? | Chủ dự án | Mục 7 |
| 6 | Một CHANGELOG chung hay mỗi hệ thống một file; một số phiên bản chung hay riêng? | Chủ dự án / lập trình viên | Mục 9 |
| 7 | Ai/lệnh nào build Release `hoc-online` trên máy chủ Windows (script cài chỉ build web học code và API QLĐT)? | Vận hành | Mục 5, triển khai |
| 8 | Thư mục `qldt/tests/` có được commit không? | Lập trình viên | Build solution trên máy mới, CI |
| 9 | Bản soạn bài trên web (`du-lieu/soan-bai/`) có được đưa ngược vào `Data/` / `NguonBai/` không, hay là nguồn chính? | Chủ dự án / giáo viên | Mục 13, sao lưu |
| 10 | Lập trình viên mới được cấp dữ liệu thật (gói chuyển máy, API key) hay chỉ dữ liệu mẫu? Cần cam kết bảo mật nào (cần pháp chế xác nhận theo Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP)? | Chủ dự án / pháp chế | Mục 14, dữ liệu cá nhân học sinh |
| 11 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) để chọn kiểm thử bắt buộc trong CI? | Chủ dự án | Mục 6.3, 11 |
| 12 | Trên máy chạy CI Linux có `python3` thật, 68 ca `PhieuLuuTests` / `PhieuLuuNgonNguTests` có đạt không (chưa chạy thử)? | Lập trình viên | Mục 11, kế hoạch CI |
