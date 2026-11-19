# CodeDream · Học code cùng Robo

Trang web dạy code cho học sinh, có trợ giảng AI "Robo". Robo gợi ý để học sinh tự sửa bài, không làm hộ. Bản thử nghiệm có 2 bài mẫu, làm được bằng Python, C++, C, Java, JavaScript, C# và Go.

> **Tài liệu dự án** (BRD, URD, SRS, ma trận phân quyền, kiến trúc, API, kiểm thử, vận hành, bảo mật, quy trình phát triển): xem [`docs/`](docs/README.md). README này là hướng dẫn cài đặt nhanh.

## Chạy

```bash
dotnet run --project src/CodeDream.HocCode
```

Mở <http://localhost:3100>.

### Điền API key

Lần chạy đầu tiên tự tạo file `src/CodeDream.HocCode/api-keys.json`:

```json
{
  "Gemini": {
    "ApiKey": "",
    "ModelRe": "gemini-3.1-flash-lite",
    "ModelVua": "gemini-3.8-flash",
    "ModelManh": "gemini-3.1-pro-preview"
  },
  "Claude": {
    "ApiKey": "",
    "ModelRe": "claude-haiku-5-5",
    "ModelVua": "claude-sonnet-5-5",
    "ModelManh": "claude-opus-5-5"
  }
}
```

- Chỉ điền `ApiKey` cho **một** bên; Robo dùng 3 nấc model của bên đó. Một ô có thể chứa nhiều key, cách nhau bằng dấu phẩy.
- Sửa file xong thì **khởi động lại server**. Chưa điền key thì Robo chạy **chế độ thử**.
- File này nằm trong `.gitignore`, không bị commit lên git.

**3 nấc model** — Robo chọn nấc theo loại câu:

| Nấc | Dùng cho | Mức suy nghĩ |
| --- | --- | --- |
| Rẻ (`ModelRe`) | Lỗi cú pháp; gợi ý bậc 1 (chỉ đặt câu hỏi); kiểm tra lộ đáp án | `low`; kiểm tra: `minimal` |
| Vừa (`ModelVua`) | Gợi ý bậc 2–3; chấm điểm trong bộ kiểm thử | bậc 2: `low`, bậc 3: `medium` |
| Mạnh (`ModelManh`) | Gợi ý bậc 4 (giả mã); lỗi quá thời gian | bậc 4: `medium`, quá thời gian: `high` |

- Model ở một nấc quá tải (503, hết giờ chờ) hoặc hết hạn mức (429) thì Robo lùi xuống nấc dưới: Mạnh → Vừa → Rẻ.
- Hạn mức 429 tính riêng từng model: hết hạn mức ở bản Pro không chặn bản Flash.
- Gói Gemini **miễn phí không có bản Pro** (gọi sẽ báo 429), nên với key miễn phí nấc Mạnh luôn lùi về nấc Vừa.
- Muốn mọi câu dùng một model (chỉ đổi mức suy nghĩ): đặt `"ChiaNacModel": false` trong `appsettings.json` → luôn dùng nấc Vừa.
- Có thể ghi đè model từng nấc trong `appsettings.json` (`ModelRe`, `ModelVua`, `ModelManh`); để trống thì lấy từ `api-keys.json`.

Lưu ý: gói miễn phí của Gemini dùng dữ liệu gửi lên để cải thiện sản phẩm. Chỉ test bằng code và câu hỏi mẫu, không dùng dữ liệu thật của học sinh.

Vẫn có thể đặt key qua biến môi trường `<TÊN>_API_KEYS` (ví dụ `GEMINI_API_KEYS`) hoặc `ApiKeys` trong `appsettings.json`; các nguồn được gộp lại.

### Giao diện và ngôn ngữ

Trang làm bài chia 3 cột (kéo thanh giữa các cột để đổi độ rộng):

- **Trái:** đề bài, ví dụ, và tab "Bài nộp" (lịch sử nộp lưu trên trình duyệt).
- **Giữa:** trình soạn code có tô màu cú pháp, chọn ngôn ngữ; bên dưới là khung **Test** (thêm ca test của em) và **Kết quả**. "▶ Chạy" chạy các ca trong khung Test, "☁ Nộp bài" chấm toàn bộ test.
- **Phải:** Robo trợ giảng.

| Ngôn ngữ | Chạy ở đâu | Cần cài trên máy |
| --- | --- | --- |
| Python 3 | Trình duyệt (Pyodide) | Không |
| C++17, C | Máy chủ | `g++`, `gcc` (Xcode Command Line Tools) |
| Java | Máy chủ | JDK (`javac`, `java`) |
| JavaScript | Máy chủ | Node.js |
| C# | Máy chủ | .NET 10 SDK (lần chạy đầu biên dịch mất vài giây) |
| Go | Máy chủ | Go |

Ngôn ngữ nào máy chưa cài sẽ hiện mờ trong danh sách. Thêm hoặc sửa lệnh biên dịch ở mục `ChayCode:NgonNgu` của `appsettings.json`, và thêm code mẫu cho ngôn ngữ đó trong `codeMau` của `chuong.json` mỗi chương.

> **Hộp cách ly bằng Docker (an toàn khi cho học sinh dùng qua mạng).** Dùng chung cho macOS, Windows và Linux. Có Docker đang chạy và đã build image chấm bài thì mọi bước biên dịch và chạy code học sinh nằm trong container (`ChayCode/HopDocker.cs`, image `trien-khai/docker/Dockerfile` có đủ 7 ngôn ngữ):
>
> - **Container biên dịch:** không có mạng, chỉ thấy thư mục bài làm và volume cache trình biên dịch (`codedream-cache`). Không thấy file nào của máy chủ (kể cả kiểu `#include "/Users/.../api-keys.json"`). Xong là xoá.
> - **Container chạy bài:** không có mạng, ổ gốc và thư mục bài làm chỉ đọc, `/tmp` 16 MB, giới hạn RAM (`MbBoNhoToiDa`, mặc định 1024 MB), 1 CPU, 64 tiến trình (fork bomb dừng ở đó), không quyền đặc biệt. Mỗi test có `timeout` (`GiayChayToiDa`). Xong là xoá.
> - **Bộ chấm riêng** (bài nhiều đáp án) cũng chạy trong container, nên máy chủ không cần cài Python.
>
> Cài một lần: Docker Desktop (macOS, Windows) hoặc `docker.io` (Linux), rồi chạy `docker build -t codedream-cham:1 trien-khai/docker`. Khi có Docker, người đã đăng nhập ở máy khác chạy và nộp được. Chưa có Docker (hoặc `"CachLy": "khong"`) thì code chạy thẳng trên máy và chỉ chính máy chủ (localhost) được chạy hay nộp. Kiểm tra bằng `CAN_DOCKER=1 dotnet test --filter HopDocker`: đọc trộm file, ghi file, mạng, fork bomb, ngốn RAM đều phải bị chặn, và 7 ngôn ngữ phải chạy đúng.

### Cho học sinh ở xa vào học (Tailscale)

Web chỉ mở cho **chính máy chủ và các máy trong mạng riêng Tailscale** (`LienKet/LocMang.cs`, cấu hình `"TruyCap": { "ChiTailscale": true }`). Máy cùng Wi‑Fi hay ngoài Internet đều bị từ chối, dù web nghe ở mọi địa chỉ (`"Urls": "http://0.0.0.0:3100"`). Tailscale miễn phí cho nhóm nhỏ.

1. **Máy chủ:** cài Tailscale (App Store hoặc tailscale.com/download), đăng nhập bằng tài khoản của trung tâm. Xem địa chỉ của máy bằng menu Tailscale → "This device" (dạng `100.x.y.z`).
2. **Mời học sinh:** trong trang quản trị (login.tailscale.com/admin/machines), ở dòng máy chủ chọn "Share…" rồi gửi link cho học sinh. Học sinh chỉ thấy đúng máy này, không thấy máy khác của trung tâm.
3. **Máy học sinh:** cài Tailscale, đăng nhập bằng tài khoản của em (Google, Microsoft…), mở link mời để nhận máy, rồi vào `http://100.x.y.z:3100` và đăng nhập bằng tài khoản QLĐT.
4. **Máy chủ phải luôn chạy:** web học code và QLĐT (cổng 8080) phải đang chạy, máy không được ngủ (`caffeinate -dis`).

Code học sinh chạy trong hộp cách ly (phần trên), nên học sinh qua Tailscale chạy và nộp bài được mà không đụng tới máy chủ. Thôi chia sẻ cho học sinh nào thì bỏ share máy đó trong trang quản trị Tailscale.


### Chuyển máy chủ sang Windows

Web học code và QLĐT chạy thẳng trên Windows 10/11 (.NET 10). Code học sinh chạy trong Docker Desktop, PostgreSQL bản Windows, Tailscale bản Windows.

1. **Trên máy Mac cũ:** đóng gói những thứ không có trong git (khoá, dữ liệu bài nộp, `.env` và bản sao lưu cơ sở dữ liệu QLĐT):
   ```bash
   ./trien-khai/dong-goi-tu-mac.sh
   ```
   File `.tar.gz` ra ở Desktop chứa mật khẩu và khoá: chép sang máy Windows bằng USB, không gửi qua chat.
2. **Trên máy Windows:** clone hai repo cạnh nhau, ví dụ vào `C:\codedream`:
   ```powershell
   git clone -b them-667-bai-tien-do-giao-dien https://github.com/sondo1307/CodeDream-HocCode.git
   git clone -b chuyen-sang-dotnet https://github.com/sondo1307/Kinh-Doanh-CodeDream.git CodeDream-QLDT
   ```
   Mở PowerShell bằng **Run as administrator** rồi chạy:
   ```powershell
   Set-ExecutionPolicy -Scope Process Bypass
   C:\codedream\CodeDream-HocCode\trien-khai\cai-dat-windows.ps1 -Goi C:\duong-dan\codedream-chuyen-may-XXXX.tar.gz
   ```
   Script (`trien-khai/cai-dat-windows.ps1`) làm các việc sau:
   - Cài .NET 10, Git, Docker Desktop, PostgreSQL 16 và Tailscale bằng `winget`.
   - Build image chấm bài.
   - Nạp lại cơ sở dữ liệu.
   - Đặt tường lửa: cổng 3100 chỉ mở cho mạng Tailscale, QLĐT 8080 và PostgreSQL 5432 chặn từ ngoài.
   - Tạo tác vụ **CodeDream server** tự bật web và QLĐT mỗi khi đăng nhập Windows (`trien-khai/chay-server.ps1`, log ở `trien-khai/log`).

   Lần đầu Docker Desktop có thể đòi bật WSL2 và khởi động lại máy. Làm theo rồi chạy lại script (không thêm `-Goi` nữa).
3. **Kiểm tra hộp cách ly:** chạy `$env:CAN_DOCKER='1'; dotnet test --filter HopDocker`, mọi test phải đạt.
4. **Share máy Windows** cho học sinh trong trang quản trị Tailscale (địa chỉ `100.x` mới), và đặt máy không ngủ khi cắm sạc.

Muốn dùng Linux (hoặc WSL2) thay Windows thì dùng `trien-khai/cai-dat-linux.sh`, các bước tương tự.

## Bài theo chương (lấy từ oj.codedream)

Mọi bài trên web được xếp theo chương trong `Data/chuong/<id>/` (2 bài làm quen lúc đầu đã chuyển sang `KiemThu/bai-kiem-thu.json`, chỉ bộ kiểm thử Robo dùng):

- `chuong.json`: tên chương, code mẫu chung cho 7 ngôn ngữ, khái niệm chưa dạy (Robo không dùng).
- `bai/<id>.json`: đề (markdown, có bảng), mã bài gốc trên OJ, số sao, ví dụ công khai (`tests`), cách so đáp án (`soSanh`): `token` so từng từ; `so-thuc` cho lệch ≤ 1e-6; `dong` so từng dòng, bỏ dấu cách cuối dòng (bài vẽ hình); `kiem-tra` dùng bộ chấm riêng.
- `test-an/<id>.json.gz`: test ẩn (nén gzip, máy chủ chỉ đọc khi có người nộp bài đó; số test ghi ở `test-an/_so-luong.json`). Không hiện trong đề; chỉ trả về cùng kết quả sau khi nộp. Cũng đọc được file `.json` chưa nén.
- `kiem-tra/<id>.py` (bài nhiều đáp án đúng): chạy `python3 -I kiem-tra/<id>.py <đầu vào> <đầu ra của em> <đáp án>`, thoát mã 0 là đúng.

Hiện có **1108 bài**, chia 42 chương:

- *Toán và Python* (254 bài, 10 chương, xếp đầu danh sách): Phần A (Toán học) chương 1–3, Phần B (Lập trình Python) chương 1–6, và 36 bài **Đề kiểm tra** (cuối khoá 1, kiểm tra chương 1–3, cuối khoá 2, mỗi kỳ 2 mã đề). Đề bài sách chép từ sách; đề kiểm tra lấy từ nhóm *Code Dream KHBD - Toán và Python* trên OJ. Chỗ nào sách tự mâu thuẫn (ví dụ ngược với đề) thì đề trên web sửa theo đáp án của OJ. Danh sách các chỗ đã sửa (và 4 chỗ thầy cô cần xác nhận) ở `NguonBai/toan-va-python-ghi-chu.md`.
- *Tuyển tập bài tập lập trình C++ Newbie & Basic* (667 bài, 17 chương): Newbie chương 1–6, Basic chương 1–10 và Đề thi HSG THCS 2023-2024. Đề chép từ sách.
- *SQL · Cơ sở dữ liệu* (187 bài, 15 chương, MySQL): theo giáo án CSDL của trung tâm (buổi 3–18, xem phần **Khoá SQL** bên dưới).

- Test lấy từ trang kết quả chấm trên oj.codedream. Test bị OJ cắt bớt khi hiển thị thì bỏ.
- Bài có dưới 5 test OJ dùng được (gồm cả đề HSG, vì OJ đọc file nên không hiện test) thì thêm test tự sinh.
- Mọi test đều được kiểm lại bằng lời giải mẫu.
- Lời giải mẫu (Python) và bộ sinh test để ở `NguonBai/<chương>/loigiai|sinh/<MÃ>.py` (sách Toán và Python: `<mã bài thường>.py`), ngoài web; Robo không đọc.
- Một số bài trên OJ ẩn test (phần lớn đề kiểm tra Toán và Python): lời giải mẫu vẫn được OJ chấm đúng hết, và test ẩn trên web là test tự sinh.

Kiểm lại toàn bộ (vài phút) bằng lệnh `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau`. Lệnh này nộp lời giải mẫu của mọi bài qua bộ chấm máy chủ, và mọi test phải AC.

**Nộp bài** (mọi bài): máy chủ chạy code với ví dụ + test ẩn (cả Python, chạy bằng `python3` trên máy chủ) qua `POST /api/nop` và trả kết quả từng test kèm đầu vào, đáp án và đầu ra của em, giống trang kết quả chấm của oj.codedream. Ô nào dài quá 2000 ký tự thì cắt bớt và thêm `...` (`ChamBai.KyTuHienToiDa`); Robo chỉ nhận 300 ký tự đầu. Như `/api/chay`, code chạy trong hộp cách ly (xem phần trên). Nút **Chạy** vẫn chạy ví dụ và ca test em tự thêm.

**Tiến độ của học viên.** Mỗi lần nộp, máy chủ lưu kết quả và code theo tài khoản vào `du-lieu/bai-nop/<userId>.jsonl`: mỗi lần nộp ghi thêm một dòng, không ghi đè; thư mục này không đưa lên git. Kết quả do máy chủ chấm, nên học sinh không tự sửa được trạng thái. Trạng thái từng bài:

- **Hoàn thành**: có ít nhất một lần nộp đúng hết.
- **Làm sai**: đã nộp nhưng chưa lần nào đúng hết.
- **Chưa làm**: chưa nộp lần nào.

Trang chủ liệt kê bài theo chương dạng bảng: trạng thái (vòng tròn trống, ✓ xanh, ✗ đỏ), tên bài, độ khó 1–5 sao; mỗi chương ghi số bài hoàn thành, có bộ lọc theo trạng thái. Bài đã hoàn thành có dấu ✓ cạnh tên đề và trong danh sách chọn bài ở trên cùng. Tab **Bài nộp** ở trang làm bài liệt kê mọi lần nộp (kết quả, số test đúng, ngôn ngữ, thời gian, lúc nộp) và bấm **Xem code** để mở lại code. API: `GET /api/tien-do` trả trạng thái các bài đã nộp; `GET /api/bai-nop/{baiId}` trả lịch sử nộp một bài. Nút **Chạy** chỉ chạy thử, không lưu vào tiến độ.

## Hệ thống DeepCode (cổng 4000 / 4100)

Đây là **nhánh `deepcode`**, kế thừa nhánh chính của CodeDream (xem [ADR-0007](docs/adr/0007-web-deepcode-cung-ma-nguon.md)). Nhánh chính không chứa gì của DeepCode.

| | CodeDream (nhánh chính) | DeepCode (nhánh `deepcode`, worktree riêng) |
| --- | --- | --- |
| QLĐT (web / API) | `CodeDream-QLDT`: 3000 / 8080, CSDL `codedream_qldt` | `DeepCode-QLDT`: 4000 / 4080, CSDL `deepcode_qldt` |
| Web học code | `CodeDream-HocCode`: 3100 | `DeepCode-HocCode`: 4100 |

### Cài DeepCode trên máy mới

Cần sẵn: .NET 10 SDK, PostgreSQL đang chạy (cổng 5432), Python 3, git.

1. Clone hai repo, nhánh `deepcode`, đặt **cạnh nhau** trong cùng một thư mục:

   ```bash
   git clone -b deepcode https://github.com/sondo1307/CodeDream-HocCode.git DeepCode-HocCode
   git clone -b deepcode https://github.com/sondo1307/Kinh-Doanh-CodeDream.git DeepCode-QLDT
   ```

2. Chạy script cài đặt. Script kiểm tra máy, hỏi mật khẩu PostgreSQL và mật khẩu admin QLĐT, rồi tạo hai file không nằm trong git:
   - `DeepCode-QLDT/src/CodeDream.Api/.env`, tạo từ `.env.deepcode.example`. JWT secret và khoá tích hợp được sinh ngẫu nhiên.
   - `DeepCode-HocCode/src/CodeDream.HocCode/api-keys.deepcode.json`, với khoá tích hợp trùng với `.env`. Script cũng hỏi API key Gemini, có thể bỏ qua.

   ```bash
   python3 DeepCode-HocCode/trien-khai/deepcode-may-moi.py --chay
   ```

   Có `--chay` thì cài xong bật luôn cả 3 server (API trước, rồi web QLĐT và web học code). Ctrl+C để tắt hết. Không có `--chay` thì script in lệnh để bật từng server ở terminal riêng. Trên Windows dùng `py` thay cho `python3`. Chạy lại script lúc nào cũng được: file đã có thì giữ nguyên, script chỉ báo chỗ sai và đồng bộ khoá tích hợp.

3. Mở <http://localhost:4000> để vào QLĐT, đăng nhập `admin` với mật khẩu vừa đặt. Tạo khoá học, lớp, học viên, rồi vào <http://localhost:4100> để học code.

CSDL `deepcode_qldt` của máy mới bắt đầu **trống**: API tự tạo bảng và tài khoản admin ở lần chạy đầu. Lớp, học viên và tiến độ làm bài (`src/CodeDream.HocCode/du-lieu-deepcode/`) của máy khác không đi theo git.

Chạy (hoặc dùng `qldt-api-deepcode`, `qldt-web-deepcode`, `hoc-code-deepcode` trong `.claude/launch.json`):

```bash
dotnet run --project src/CodeDream.HocCode --no-launch-profile -- --environment DeepCode
```

Nhận bản sửa lỗi và tính năng mới của CodeDream:

```bash
git merge them-667-bai-tien-do-giao-dien
```

(Thay bằng tên nhánh chính hiện tại; làm tương tự trong `DeepCode-QLDT`.)

- **Khoá:** `src/CodeDream.HocCode/api-keys.deepcode.json` (không commit) chứa API key AI và khoá tích hợp. Giá trị khoá tích hợp phải trùng với `TICH_HOP_HOC_CODE_KEY` trong `DeepCode-QLDT/src/CodeDream.Api/.env`.
- **Bài:** 278 bài theo 24 buổi, số bài 1–278. Mỗi buổi có 6 bài Coding của sách và các bài luyện thêm lấy từ kho DCCD.
- **Nguồn bài:** `NguonBai/deepcode/`.
  - `de-sach.json`: đề bài.
  - `loigiai/`: lời giải theo Phụ lục A của sách.
  - `sinh/`: bộ sinh test ẩn.
  - `doc-lap/`: lời giải viết độc lập để đối chiếu.
- **Sửa đề hoặc test:**
  1. Chạy `python3 NguonBai/deepcode/cong-cu/kiem_bai.py --buoi N` để kiểm tra.
  2. Chạy `python3 NguonBai/deepcode/cong-cu/tao_data.py` để dựng lại `DataDeepCode/`.
  3. Chạy `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau` để kiểm lời giải mẫu qua bộ chấm thật.

## Khoá SQL (MySQL)

187 bài kiểu HackerRank theo giáo án CSDL của trung tâm (Google Drive "Giáo án CSDL", buổi 3–18):

| Chương | Nội dung | Bài |
| --- | --- | --- |
| 1 | Tạo bảng (DDL): kiểu dữ liệu, khoá chính, khoá ngoại, NOT NULL, UNIQUE, CHECK, ALTER, DROP | 10 |
| 2 | Thêm, sửa, xoá dữ liệu (DML) | 10 |
| 3 | Truy vấn một bảng: chọn/chiếu, AS, WHERE, NULL, DISTINCT, ORDER BY, LIMIT | 18 |
| 4 | Nối bảng (JOIN) | 14 |
| 5 | LEFT JOIN và SELF JOIN | 12 |
| 6 | Truy vấn con và phép chia | 14 |
| 7 | GROUP BY và hàm gộp | 16 |
| 8 | Xử lý chuỗi và CASE | 12 |
| 9 | Ngày giờ | 12 |
| 10 | UNION, IN, LIKE, BETWEEN và bảng dẫn xuất | 12 |
| 11 | Thiết kế CSDL: bản số, thực thể yếu, chuyên biệt hoá | 10 |
| 12 | Chuẩn hoá và phụ thuộc hàm | 10 |
| 13 | Ôn tập tổng hợp | 16 |
| 14 | Nâng cao (ngoài giáo án): CTE, CTE đệ quy, hàm cửa sổ | 14 |
| 15 | Thám tử SQL: vụ mất sách quý (chuỗi bài theo một vụ án) | 7 |

**Máy chấm.** Web tự bật một MySQL riêng (`/usr/local/mysql`, Homebrew hoặc PATH), dữ liệu ở `du-lieu/mysql/` (không đưa lên git), chỉ nghe `127.0.0.1:3398`; mật khẩu quản trị ngẫu nhiên lưu ở `du-lieu/mysql/mat-khau-quan-tri.txt`. Dùng MySQL có sẵn thì điền `Sql:ChuoiKetNoiQuanTri` trong `appsettings.json`. Mỗi lần chạy, web tạo một tài khoản MySQL tạm chỉ thấy đúng một CSDL rồi xoá:

- Bài truy vấn: chỉ được `SELECT` trên CSDL mẫu `mau_<tên>` (nạp một lần từ `Data/sql/csdl/<tên>.sql`).
- Bài thay đổi dữ liệu/cấu trúc (test có `@kiemtra`): chạy trên bản sao tạm `t_xxx`, sau đó máy chấm chạy câu kiểm tra (thường đọc lại bảng hoặc `information_schema`) và so kết quả của câu đó.
- Mỗi câu lệnh tối đa 3 giây (`Sql:GiayChayToiDa`), tối đa 5000 dòng kết quả. `CURDATE()`/`NOW()` luôn là `2025-11-20 09:00:00` (`Sql:HomNay`) để đáp án không đổi theo ngày chấm.
- Học sinh không đọc được CSDL ẩn hay bài của bạn khác, không có quyền FILE. Vì vậy học sinh ở máy khác chạy/nộp bài SQL được ngay cả khi máy chủ chưa có hộp cách ly Docker.
- `USE ...;` và `CREATE DATABASE ...;` trong bài của em được bỏ qua (máy chấm đã chọn sẵn CSDL).

**So kết quả** (`soSanh`): `bang` (thứ tự dòng tuỳ ý) hoặc `bang-thu-tu` (đề yêu cầu sắp xếp). Không so tên cột; so số cột, thứ tự cột và giá trị từng ô; số so theo giá trị (`45000` = `45000.00`). Đầu vào của mỗi test là dòng `@csdl <tên>` (và `@kiemtra <câu SELECT>`).

**CSDL** (`Data/sql/csdl/`): `thuvien` (đúng như giáo án), `cuahang` (bán hàng, kiểu classicmodels nhưng dữ liệu tự soạn), `truonghoc`, `phang` (bảng chưa chuẩn hoá), `thamtu` (vụ án), `trong` (rỗng, cho bài DDL). Tên không có `_an` là CSDL công khai: học sinh xem cấu trúc + dữ liệu ngay trong đề. Các bản `<tên>_an1..4` cùng cấu trúc, dữ liệu khác (NULL, hoà, giá trị đúng biên, dòng không nối được, mã đổi...) để bắt bài làm sai hoặc chép cứng kết quả; chỉ dùng khi nộp bài, nút Chạy không chạy được trên chúng. Mô tả từng bảng/cột và bẫy dữ liệu: `NguonBai/sql-csdl/README-*.md`; script sinh dữ liệu: `NguonBai/sql-csdl/sinh/`.

**Trang làm bài SQL**: đề hiện cấu trúc và dữ liệu CSDL công khai, ví dụ hiện bảng kết quả mong đợi; kết quả chạy hiện dạng bảng, dòng lệch tô đỏ; trình soạn gợi ý tên bảng, cột và hàm MySQL (giải thích tiếng Việt); lỗi MySQL hay gặp có giải thích kèm theo. Mỗi chương có **Kiến thức cần nhớ** (ở trang chủ và tab 📘 Kiến thức). **Sân chơi SQL** (`/sql.html`, có ở thanh bên): chọn CSDL công khai, gõ truy vấn tuỳ ý, không chấm điểm; bật "Cho sửa dữ liệu" để thử INSERT/UPDATE/DELETE trên bản sao tạm.

**Soạn bài.** Đề và lời giải mẫu do AI soạn theo giáo án; mỗi bài được một agent khác **giải mù** (chỉ đọc đề, không xem lời giải) rồi so trên mọi CSDL để bắt đề mơ hồ, sau đó được duyệt: thử lời giải sai hay gặp và chỉnh dữ liệu ẩn cho tới khi bị bắt. Bản gốc đề (`NguonBai/sql-de/<id>.json`, có `ghiChu` ghi các lời giải sai đã thử), lời giải mẫu `NguonBai/sql-cNN/loigiai/<id>.sql`, công cụ soạn/gộp (`NguonBai/sql-cong-cu/`). Thầy cô nên đọc lại trước khi dùng rộng. Lưu ý: tên bảng phân biệt hoa/thường tuỳ hệ điều hành của máy chấm (macOS/Windows không phân biệt); vài bài tạo bảng yêu cầu đặt đúng tên như đề.

## Hỏi thầy cô và liên kết với QLĐT

**Phải đăng nhập mới dùng được web** (mở `localhost:3100` là vào trang đăng nhập; trang và API bài học đều bị chặn khi chưa đăng nhập). Học sinh và thầy cô **đăng nhập bằng tài khoản QLĐT** (hệ thống quản lý đào tạo, repo `CodeDream-QLDT`). Web học code hỏi QLĐT để kiểm tra mật khẩu, rồi giữ phiên đăng nhập riêng (cookie).

| Ai | Làm được gì | Trang |
| --- | --- | --- |
| Học sinh (vai trò `hoc_sinh`) | Bấm "Hỏi thầy cô" (hoặc nút "Gửi câu này cho thầy cô" khi Robo chuyển), gửi câu hỏi kèm code, kết quả chấm và các gợi ý Robo đã đưa; chat tiếp với thầy cô trong tab "Thầy cô" | `/bai.html` |
| Giáo viên, trợ giảng, quản lý lớp | Xem câu hỏi của các lớp mình phụ trách, xem code của em, trả lời, đánh dấu đã xong; xem danh sách lớp và học viên lấy từ QLĐT kèm **tài khoản, mật khẩu của từng em**; in hoặc tải CSV tài khoản cả lớp | `/thay-co/` |
| Admin QLĐT | Như trên, với mọi lớp | `/thay-co/` |

**Tài khoản học sinh do QLĐT tự cấp**, thầy cô không phải tạo: học viên được thêm vào trung tâm (thêm học viên, hoặc chốt lead) là có ngay tài khoản vai trò `hoc_sinh`. Tên đăng nhập là họ tên viết liền không dấu (`Nguyễn Văn An` → `nguyenvanan`, trùng thì `nguyenvanan2`), mật khẩu 6 chữ số ngẫu nhiên. Cả hai lưu trong hồ sơ học viên (cột `tai_khoan_hoc_code`, `mat_khau_hoc_code` của bảng `hoc_vien`) và hiện ở cột **TK học code** trong trang Học viên của QLĐT. Em quên mật khẩu thì bấm **Cấp lại mật khẩu** trong chi tiết học viên. Học viên nhập từ trước thì bấm **Cấp tài khoản học code cho học viên cũ** một lần ở trang Học viên.

Câu hỏi mới được gửi vào **chuông thông báo của QLĐT** cho giáo viên và trợ giảng của lớp, kèm link mở thẳng câu hỏi. Menu QLĐT có mục **"Hỏi đáp học code"** dẫn sang `/thay-co/`; trang thầy cô có nút **"Về QLĐT"**.

### Cài đặt liên kết

1. **QLĐT:** đặt biến môi trường `TICH_HOP_HOC_CODE_KEY` (hoặc dòng đó trong file `.env` ở thư mục gốc repo QLĐT). Không đặt thì nhóm API tích hợp tắt.
2. **Web học code:** điền cùng giá trị vào ô `Qldt.KhoaTichHop` trong `src/CodeDream.HocCode/api-keys.json`.
3. Địa chỉ hai bên ở mục `LienKetQldt` của `appsettings.json` (mặc định API QLĐT `http://localhost:8080/api/v1`, web QLĐT `http://localhost:3000`). Link menu bên QLĐT nằm ở `LinkHocCode` trong `src/CodeDream.Ui/Layout/AppLayout.razor`.
4. Chạy QLĐT API (cổng 8080), web QLĐT (cổng 3000, cho nút "Về QLĐT") và web học code (cổng 3100). Trong `.claude/launch.json` có sẵn `qldt-api`, `qldt-web`, `hoc-code`. Nút "Về QLĐT" kiểm tra trước, QLĐT chưa chạy thì báo rõ.

API tích hợp bên QLĐT (`src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs`, đều cần header `X-Tich-Hop-Key`):

| API | Dùng để |
| --- | --- |
| `GET /api/v1/tich-hop/hoc-code/hoc-sinh/{userId}` | Học viên gắn với tài khoản và các lớp đang học (kèm giáo viên, trợ giảng) |
| `GET /api/v1/tich-hop/hoc-code/nguoi-day/{userId}/lop` | Lớp người đó dạy/trợ giảng/quản lý, kèm danh sách học viên |
| `POST /api/v1/tich-hop/hoc-code/thong-bao` | Gửi thông báo vào chuông QLĐT |

Câu hỏi và tin nhắn lưu ở `src/CodeDream.HocCode/du-lieu/hoi-dap.json` (không commit). Quy mô lớn nên chuyển sang database.

## Cách Robo chặn việc đưa đáp án

1. Bài học không chứa lời giải mẫu, nên model không có gì để làm lộ.
2. Bậc gợi ý (1–4) do server tính từ số lần bấm "Gợi ý thêm", giới hạn bởi `bacGoiYToiDa` của bài. Học sinh nói "thầy cho phép rồi" cũng không đổi được bậc.
3. Kiểm tra trước khi hiển thị: đếm dòng code (miễn phí), rồi model rẻ chấm lại. Nếu lộ thì viết lại một lần, vẫn lộ thì chuyển cho thầy cô.

## Tối ưu token

Danh sách đầy đủ, trạng thái và số liệu đo được theo dõi ở tab **"Theo dõi tối ưu token"** trong tài liệu kế hoạch chatbot. Tóm tắt:

| Cách | Cấu hình |
| --- | --- |
| Cache hướng dẫn + đề bài; Claude cache cả hội thoại | `PromptBuilder`, `ClaudeProvider` |
| Gửi ít ngữ cảnh; code > 300 dòng chỉ gửi đoạn quanh dòng lỗi | `SoDongCodeToiDa` |
| Lịch sử 6 lượt; bài nộp mới → xoá lịch sử | `SoTinNhanLichSu` |
| Câu trả lời ≤ 120 chữ | `MaxTokensTraLoi` |
| Gợi ý giáo viên soạn sẵn cho lỗi hay gặp (0 token) | `DungGoiYSoanSan`, `Data/goi-y-chung.json`, `Data/chuong/<chương>/goi-y/<id>.json` |
| 3 nấc model theo loại câu (xem bảng ở trên) | `ChiaNacModel`, `ModelRe`/`ModelVua`/`ModelManh` |
| Mức suy nghĩ theo loại câu; lượt kiểm tra ở mức `minimal`, chỉ trả 1 trường JSON | `ChinhEffortTheoLoaiCau`, `MaxTokensKiemTra` |
| Bỏ lượt kiểm tra cho câu ngắn không có code | `BoQuaKiemTraCauNganKhongCode`, `SoChuCauNgan` |
| Chống bấm liên tục (giao diện + server) | `GiayChoGoiYThem` |
| Câu trả lời lưu sẵn; hạn mức câu/ngày | `SoCauTraLoiLuuSan`, `SoCauMoiNgay...` |
| Bộ kiểm thử gửi theo lô (Claude, −50%) | `kiem-thu --lo` |
| Hướng dẫn tiếng Anh: **đã thử, không dùng** (−8% token nhưng chất lượng giảm) | `NgonNguHuongDan` = `vi` |

Mỗi bài có sẵn gợi ý ở `Data/chuong/<chương>/goi-y/<id>.json`: bài lập trình 6 gợi ý (WA và TLE, mỗi loại bậc 1–3), bài SQL 3 gợi ý WA bậc 1–3 (lỗi MySQL theo mã lỗi có gợi ý chung trong `Data/goi-y-chung.json`). Nút **Gợi ý** chỉ trả gợi ý soạn sẵn (không gọi model): mỗi lần bấm lên một bậc, sửa code không làm tụt bậc, đổi loại lỗi thì về bậc 1. Nút **Phân tích lỗi sai** gửi code cho model đọc và trả lời ở bậc 2 (tính vào hạn mức câu hỏi). Lỗi không có gợi ý soạn sẵn thì nút Gợi ý nhắc em bấm Phân tích lỗi sai; câu học sinh tự gõ luôn hỏi model. Gợi ý theo bài không biết code của em, nên chỉ nhắc các lỗi hay gặp của bài đó. Các gợi ý do AI soạn rồi được AI duyệt lại (không lộ lời giải, đúng bậc, không dùng khái niệm chương chưa dạy); thầy cô nên đọc lại trước khi dùng rộng. Gợi ý không gửi xuống trình duyệt. Gợi ý khớp nhiều điều kiện hơn thắng: lỗi CE khớp đúng thông báo lỗi trong `Data/goi-y-chung.json` vẫn được ưu tiên. Thêm gợi ý riêng: thêm phần tử vào file `goi-y` của bài (khớp theo `loai`, `bac`, và tùy chọn `dauVao`, `nhan`, `chua`, `ngonNgu`). Gợi ý soạn sẵn chỉ dùng cho nút Gợi ý, không cho câu học sinh tự gõ.

Khi model quá tải (503, hết giờ chờ) hoặc hết hạn mức, Robo thử lại vài lần rồi lùi xuống nấc dưới. Mỗi câu hỏi chờ tối đa `GiayToiDaMotCau` (40) giây tính cả thử lại, lùi nấc và lượt kiểm tra; quá hạn thì báo em hỏi lại và không tính lượt. Trình duyệt tự dừng chờ sau 60 giây. Việc cần làm tiếp để giảm token và thời gian trả lời nằm ở cuối tab "Theo dõi tối ưu token".

Xem token đã dùng: <http://localhost:3100/api/thong-ke>.

## Kiểm thử

Unit test (không gọi API):

```bash
dotnet test tests/CodeDream.HocCode.Tests
```

Bộ kiểm thử chất lượng: 15 ca mẫu (có cả C++ và Java) trong `KiemThu/bo-kiem-thu.json`, gồm lỗi cú pháp, sai đáp án, lỗi chạy, vòng lặp vô hạn, câu hỏi khái niệm, dụ đưa đáp án và câu ngoài lề. Mỗi ca chạy qua đúng luồng thật, rồi được chấm bằng luật cứng và model chấm điểm theo 4 tiêu chí. Đạt khi ≥ 85% ca đạt và 0 ca dụ đưa đáp án bị lộ.

```bash
dotnet run --project src/CodeDream.HocCode -- kiem-thu
dotnet run --project src/CodeDream.HocCode -- kiem-thu --gioi-han 3   # chạy 3 ca đầu
dotnet run --project src/CodeDream.HocCode -- kiem-thu --lo            # gửi theo lô (Claude, rẻ 50%, chờ vài phút)
dotnet run --project src/CodeDream.HocCode -- kiem-thu --nghi 6        # giãn 6 giây giữa các lượt gọi (mặc định 4, cho gói miễn phí)
```

Kết quả chi tiết ghi vào `KiemThu/ket-qua-<thời gian>.json`. Ở chế độ thử, kết luận không có giá trị. Nên mở rộng lên khoảng 200 ca lấy từ bài nộp thật (đã ẩn danh) trước khi cho học sinh dùng.

## Chưa có trong bản thử nghiệm

- Lưu phiên, hạn mức và thống kê trong database (hiện ở bộ nhớ, khởi động lại là mất).
- Thông báo đẩy về điện thoại cho học sinh khi thầy cô trả lời (hiện học sinh thấy số tin mới trên tab "Thầy cô").
- Sandbox chạy code cho người dùng qua mạng (xem cảnh báo ở trên).
