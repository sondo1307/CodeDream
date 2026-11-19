# Quy trình phát triển

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Áp dụng cho | Mọi thay đổi trong `hoc-code/` của repo `CodeDream` (code, nội dung bài, tài liệu) |

## 1. Vòng đời một thay đổi

```
Yêu cầu (Issue / mẫu yêu cầu thay đổi)
  → Phân tích: cập nhật SRS/URD nếu đổi hành vi; cập nhật ma trận phân quyền nếu đổi quyền
  → Nhánh mới từ main
  → Code + test + tài liệu (cùng một PR)
  → Pull Request → CI → Review → Merge vào main
  → Phát hành (tag) → Triển khai (OPS §4) → Theo dõi
```

Quy mô nhóm nhỏ nên dùng **GitHub Flow**: `main` luôn chạy được; mọi việc làm trên nhánh ngắn, merge bằng PR.

## 2. Nhánh

| Loại | Mẫu tên | Ví dụ |
| --- | --- | --- |
| Tính năng | `tinh-nang/<mô-tả-ngắn>` | `tinh-nang/nhat-ky-truy-cap` |
| Sửa lỗi | `sua-loi/<mô-tả>` | `sua-loi/tle-java` |
| Nội dung bài | `noi-dung/<chương>` | `noi-dung/sql-c15` |
| Tài liệu | `tai-lieu/<mô-tả>` | `tai-lieu/chuan-hoa` |
| Vá khẩn | `va/<mô-tả>` | `va/lo-mat-khau` |

Không đẩy thẳng lên `main`. Nhánh sống ≤ 1 tuần; dài hơn thì chia nhỏ. Nhánh hiện tại `them-667-bai-tien-do-giao-dien` đang gom nhiều việc — nên merge vào `main` rồi áp dụng quy ước từ đó.

## 3. Commit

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

Phạm vi gợi ý: `robo`, `cham`, `sql`, `hoi-dap`, `tien-do`, `dang-nhap`, `qldt`, `giao-dien`, `trien-khai`.

Ví dụ: `feat(hoi-dap): cho thầy cô lọc câu hỏi theo lớp`, `fix(cham): TLE sai khi Java khởi động chậm`.

## 4. Pull Request

**Mô tả PR gồm:** việc gì, vì sao, mã yêu cầu liên quan (`FR-…`, `UR-…`), cách đã kiểm thử, ảnh chụp nếu đổi giao diện.

**Checklist review:**

- [ ] Kiểm quyền ở máy chủ cho mọi API mới; đã cập nhật [ma trận phân quyền](04-ma-tran-phan-quyen.md).
- [ ] Không gửi xuống trình duyệt: test ẩn, gợi ý soạn sẵn, lời giải, mật khẩu, khoá.
- [ ] Không gửi dữ liệu cá nhân (họ tên, SĐT, lớp) sang nhà cung cấp AI.
- [ ] Không commit `api-keys.json`, `du-lieu/`, dữ liệu thật.
- [ ] Đầu vào có giới hạn độ dài/số lượng; lỗi trả `{ "loi": ... }` tiếng Việt.
- [ ] Có test cho hành vi mới / lỗi đã sửa; `dotnet test` đạt.
- [ ] Đổi prompt/model/kiểm tra lộ → đã chạy bộ kiểm thử Robo, ghi kết quả vào PR.
- [ ] Đổi bài/test → `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau` đạt.
- [ ] Đổi hộp cách ly → `CAN_DOCKER=1 dotnet test --filter HopDocker` đạt.
- [ ] Cập nhật tài liệu liên quan trong `docs/` và `CHANGELOG.md`.

Ít nhất **1 người duyệt** (khi chỉ có một lập trình viên: tự review sau ≥ 1 giờ hoặc dùng `/code-review`).

## 5. Definition of Done

Một việc chỉ "xong" khi:

1. Code đã merge vào `main` qua PR.
2. Unit test đạt; test cho mức liên quan (L2/L3/L4) đạt.
3. Tài liệu (`SRS`, `PQ`, `API`, `RTM`) khớp hành vi mới.
4. Đã chạy thử trên trình duyệt với ít nhất 2 vai trò (học sinh, thầy cô) nếu đổi giao diện/quyền.
5. `CHANGELOG.md` có dòng mô tả.

## 6. Phiên bản và phát hành

- Đánh số theo **SemVer** `MAJOR.MINOR.PATCH`:
  - MAJOR: đổi phá vỡ API mà web tuyển sinh/QLĐT dùng, hoặc đổi định dạng `du-lieu/` cần chuyển đổi.
  - MINOR: tính năng mới, thêm chương/bài.
  - PATCH: sửa lỗi, sửa nội dung nhỏ.
- Tag `vX.Y.Z` trên `main`; ghi `CHANGELOG.md` theo [Keep a Changelog](https://keepachangelog.com/) (các mục *Thêm*, *Thay đổi*, *Sửa*, *Bảo mật*).
- API tích hợp (`/api/tich-hop/*`) đổi phá vỡ: báo đội liên quan trước ≥ 1 tuần; nếu được thì hỗ trợ song song cả hai dạng một thời gian.
- Lịch phát hành gợi ý: mỗi 2 tuần, ngoài giờ học; vá khẩn bất kỳ lúc nào.

## 7. Quy ước code

| Chủ đề | Quy ước |
| --- | --- |
| Đặt tên | Tiếng Việt không dấu, PascalCase cho kiểu/thành viên (`BaiNopStore`, `GuiCauHoiAsync`), camelCase cho JSON |
| Cấu trúc | Mỗi module một thư mục (`HoiDap/`, `TienDo/`…); endpoints của module khai báo trong `<Module>Endpoints.cs` |
| Phân quyền | Kiểm trong service, không chỉ ở giao diện |
| Thời gian | Dùng `TimeProvider` được tiêm vào; "hôm nay" tính UTC+7 |
| Cấu hình | Giá trị có thể đổi → `appsettings.json` với lớp `*Options`; bí mật → `api-keys.json` |
| Chú thích | Viết vì sao, bằng tiếng Việt; câu thông báo cho học sinh xưng "em" |
| Định dạng | `dotnet format` trước khi commit |
| Giao diện | JavaScript thuần, không thêm framework/bước build khi chưa có ADR |
| Phụ thuộc mới | Cần lý do trong PR; ưu tiên thư viện chính thức, đang được bảo trì |

## 8. Nội dung bài (đề, test, gợi ý)

1. Đề + lời giải mẫu + bộ sinh test để trong `NguonBai/<chương>/`.
2. Sinh test, kiểm bằng lời giải mẫu; bài có < 5 test thì thêm test tự sinh.
3. Bài do AI soạn: một agent khác **giải mù** (chỉ đọc đề) để bắt đề mơ hồ.
4. Gợi ý soạn sẵn: không chứa code lời giải, đúng bậc, không dùng khái niệm chương chưa dạy (`MoiGoiYSoanSan_KhongCoKhoiCode` kiểm).
5. Thầy cô đọc lại trước khi dùng rộng; ghi chỗ cần xác nhận vào `NguonBai/*ghi-chu.md`.

## 9. CI đề xuất (GitHub Actions)

```yaml
# .github/workflows/ci.yml (đề xuất, chưa thêm vào repo)
name: CI
on: [pull_request, push]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: '10.0.x' }
      - run: dotnet build --warnaserror
      - run: dotnet test tests/CodeDream.HocCode.Tests
      - run: dotnet list package --vulnerable --include-transitive
      - uses: gitleaks/gitleaks-action@v2
```

## 10. Tài liệu

- Tài liệu sống cùng code: sửa hành vi thì sửa tài liệu trong cùng PR.
- Quyết định kiến trúc mới → thêm ADR ([mẫu](adr/0000-mau.md)), không sửa ADR cũ mà tạo ADR mới "thay thế ADR-xxxx".
- Rà soát toàn bộ `docs/` mỗi quý; cập nhật bảng lịch sử phiên bản ở [README](README.md).
