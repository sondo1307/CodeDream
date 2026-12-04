# Tự lưu file đánh giá vào thư mục lớp (Lưu trữ / Google Drive)

Mỗi lớp có một thư mục trong **Lưu trữ file** của QLĐT (bảng `tep_luu_tru`, file ở `LUU_TRU_DIR`):

```
Lớp học/
  <tên lớp>/
    Đánh giá cuối giờ/   ← ảnh đánh giá cuối buổi (PNG)
    Đánh giá định kì/    ← phiếu đánh giá cuối khoá (PDF)
    Đánh giá học thử/    ← phiếu đánh giá học thử (PDF)
    Video + ảnh/         ← người dạy / quản lý tải ảnh, video của lớp; tính năng sau (ghi hình lớp online…) đổ file vào đây
```

## 1. Khi nào file được lưu

| Thao tác | File | Tên file |
|---|---|---|
| Bấm **Lưu đánh giá** ở bảng đánh giá buổi học | Ảnh lớp, vẽ bằng đúng hàm "Tải ảnh lớp" (không có cột Ghi chú CSKH) | `2026-12-01 Buổi 5 - <tên lớp>.png` |
| Bấm **Lưu phiếu** ở phiếu cuối khoá | PDF dựng phía máy chủ, cùng bố cục bản "Xuất PDF" | `Phiếu cuối khoá - <tên học viên>.pdf` |
| Bấm **Lưu phiếu** ở phiếu học thử | như trên | `Phiếu học thử - <tên học viên>.pdf` |

- Đánh giá lưu xong trước, file gửi sau: lỗi khi lưu file không làm mất đánh giá; dưới nút lưu hiện dòng báo nhẹ và nút **Thử lại**.
- "Buổi N" đếm các buổi không huỷ của lớp tính tới buổi đó.
- Lưu lại cùng một đánh giá thì **thay** file cũ (khoá theo loại + id đánh giá: id buổi học, id phiếu — bảng `tep_danh_gia_kho`), kể cả khi đã đổi tên lớp / học viên hay file đã bị chuyển đi chỗ khác. File cũ đã vào thùng rác thì tạo file mới.
- Ảnh cuối buổi vẽ trên trình duyệt (canvas có sẵn) rồi gửi lên `POST /buoi-hoc/{id}/danh-gia/anh` (thân request là PNG, tối đa 30 MB).
  Phiếu thì trình duyệt gọi `POST /lop-hoc/{id}/phieu-danh-gia/{hvId}/luu-file?loai=` và máy chủ dựng PDF bằng PDFsharp/MigraDoc
  (bản "Xuất PDF" trên trình duyệt chỉ mở hộp in nên không có file để gửi). Font: Arial (Windows) hoặc DejaVu Sans / Liberation Sans
  (Linux); đặt `PHIEU_FONT_DIR` nếu font nằm chỗ khác.
- Quyền: ai lưu được đánh giá thì việc lưu file chạy theo (buổi học: Admin, Quản lý của lớp, người dạy buổi; phiếu: Admin, Quản lý, GV, trợ giảng của lớp).

## 2. Thư mục lớp

- Tạo khi cần (lần lưu file đầu tiên, hoặc bấm **Thư mục lớp** ở trang chi tiết lớp). Id thư mục nhớ trong `thu_muc_lop_kho` theo (kho, lớp, loại).
- Đổi tên lớp → đổi tên thư mục (không tạo thư mục mới). Hai lớp trùng tên: lớp sau thành `<tên> (1)`.
- Thư mục bị xoá / vào thùng rác → lần lưu sau tự tạo lại. Admin tự tạo sẵn "Lớp học" thì hệ thống dùng luôn.
- Hai yêu cầu cùng lúc cho một lớp không tạo hai thư mục trùng (khoá theo lớp trong máy chủ + chỉ mục duy nhất).
  Hai lần lưu chồng nhau cùng một đánh giá chạy lần lượt (khoá theo đánh giá), nên máy chủ và Google Drive giữ cùng một bản cuối.
- Quyền xem trong trang Lưu trữ: Admin, Quản lý, văn phòng (lễ tân / kế toán, sale) xem mọi lớp như trước. Tài khoản chỉ là
  giáo viên / trợ giảng chỉ thấy, mở và tải được thư mục `Lớp học / <lớp>` của lớp mình là GV chính hoặc trợ giảng (người chỉ
  dạy thay vài buổi không xem được); thư mục lớp khác bị ẩn khỏi danh sách, tìm kiếm và trả 403 khi mở / tải
  (`LuuFileLopService.BoLoc`). Tài liệu ngoài cây "Lớp học" vẫn để mọi nhân sự xem.

### Tải ảnh / video lớp — "lưu file vào thư mục lớp"

`POST /lop-hoc/{id}/luu-tru/tai-len?thu_muc=video_anh` (multipart, trường `files`): Admin, Quản lý của lớp, GV, trợ giảng của lớp.
Chỉ nhận ảnh (png, jpg, jpeg, gif, webp, heic, heif, bmp), video (mp4, mov, m4v, webm, avi, mkv, 3gp) và PDF; mỗi file tối đa
`LUU_TRU_TOI_DA_MB`. Thư mục đánh giá (`cuoi_gio`, `dinh_ki`, `hoc_thu`) chỉ Admin được tải tay.
Trong trang Lưu trữ, người của lớp mở thư mục "Video + ảnh" sẽ thấy nút **Tải ảnh / video lớp**.
Code phía máy chủ dùng `LuuFileLopService.Luu(new YeuCauLuuFileLop(lopId, ThuMucLop.VideoAnh, ten, loai), stream)`.

## 3. Chọn nơi lưu (Admin)

Trang **Lưu trữ file → Cài đặt lưu**: *Chỉ trên máy chủ* (mặc định) / *Chỉ Google Drive* / *Cả máy chủ và Google Drive*.
Lưu trong bảng `cau_hinh` (mã `luu_tru_che_do`), mỗi thương hiệu một CSDL nên CodeDream và DeepCode cấu hình riêng.

- *Cả hai*: máy chủ ghi ngay, Google Drive gửi nền qua hàng đợi.
- *Chỉ Google Drive*: file giữ tạm trên máy chủ (trong hàng đợi) tới khi gửi xong.
- Chọn Google Drive mà Drive chưa cấu hình xong thì file vẫn lưu trên máy chủ, kèm cảnh báo.

## 4. Bật Google Drive

1. Vào <https://console.cloud.google.com/>, tạo một dự án (vd "QLDT CodeDream").
2. **APIs & Services → Library**: tìm **Google Drive API**, bấm **Enable**.
3. **IAM & Admin → Service Accounts → Create service account** (vd `qldt-luu-tru`), không cần cấp vai trò dự án.
4. Mở tài khoản dịch vụ vừa tạo → **Keys → Add key → Create new key → JSON**. Trình duyệt tải về một file `.json`:
   đây là khoá bí mật, không gửi qua chat, không đưa vào git; tải lên QLĐT xong thì xoá file trên máy.
5. Chọn thư mục gốc để chứa "Lớp học":
   - **Nên dùng Shared Drive** (Drive dùng chung, cần Google Workspace): thêm email tài khoản dịch vụ
     (dạng `qldt-luu-tru@<dự án>.iam.gserviceaccount.com`) làm thành viên **Content manager**, rồi tạo một thư mục trong đó.
   - Thư mục trong Drive cá nhân: bấm **Chia sẻ** cho email đó với quyền **Người chỉnh sửa**. Lưu ý: tài khoản dịch vụ
     không có dung lượng riêng nên Google thường từ chối file do nó tạo trong Drive cá nhân — QLĐT sẽ báo
     "Hết dung lượng Google Drive… hãy dùng Shared Drive".
6. Mở thư mục đó, chép **folder id** trên thanh địa chỉ: `https://drive.google.com/drive/folders/<folder id>` (dán cả link cũng được).
7. Trong QLĐT (Admin): **Lưu trữ file → Cài đặt lưu** → dán folder id, chọn file khoá JSON, bấm **Kiểm tra kết nối**
   (tự lưu cấu hình Drive rồi tạo một file thử trong thư mục gốc và chuyển nó vào thùng rác — không xoá vĩnh viễn vì Content manager không có quyền đó), rồi chọn chế độ *Cả hai* hoặc *Chỉ Google Drive* và bấm **Lưu**.
   Sau khi lưu chỉ hiện email tài khoản dịch vụ; khoá không bao giờ được trả lại (muốn đổi thì chọn file khoá mới, hoặc **Xoá khoá**).
8. Làm riêng cho từng thương hiệu (CodeDream, DeepCode): mỗi bên một CSDL nên một cấu hình riêng, mỗi bên một thư mục gốc;
   có thể dùng chung một tài khoản dịch vụ.

Lỗi thường gặp khi kiểm tra kết nối (thông báo tiếng Việt hiện ngay trong hộp cài đặt):

| Thông báo | Cách sửa |
|---|---|
| Không thấy thư mục gốc… chưa được chia sẻ cho … | Sai folder id, hoặc chưa chia sẻ thư mục / chưa thêm vào Shared Drive |
| Tài khoản dịch vụ không có quyền ghi… | Chia sẻ với quyền Người chỉnh sửa (Shared Drive: Content manager) |
| Dự án Google Cloud chưa bật Google Drive API | Bước 2 |
| Google từ chối khoá… / Khoá tài khoản dịch vụ không hợp lệ | Khoá đã bị xoá, tạo khoá mới (bước 4) và tải lên lại; kiểm tra đồng hồ máy chủ |
| Hết dung lượng Google Drive… | Dùng Shared Drive (bước 5) |
| Không giải mã được khoá đã lưu… | Máy chủ mới hoặc mất thư mục `KHOA_BAO_VE_DIR`: tải lại file khoá |

## 5. Google Drive chạy thế nào

### Khoá và cấu hình

- Bảng `cau_hinh`: `drive_thu_muc_goc` (folder id), `drive_email` (email tài khoản dịch vụ), `drive_khoa_secret`
  (nội dung file khoá, **mã hoá bằng ASP.NET Data Protection**; tên có "secret" nên Nhật ký thao tác ẩn giá trị).
- Khoá Data Protection nằm ở `KHOA_BAO_VE_DIR` (mặc định `du-lieu/khoa-bao-ve` dưới thư mục chạy API, ngoài git;
  Windows bọc thêm DPAPI của máy). Sao lưu CSDL mà không có thư mục này thì khoá Drive không giải mã được — chỉ cần tải lại file khoá.
- API không bao giờ trả khoá: `GET /luu-tru/cau-hinh` chỉ có chế độ, folder id, email, trạng thái và số việc trong hàng đợi.
- Đổi folder id gốc thì quên các id thư mục / file Drive đã nhớ: lần gửi sau dựng lại cây trong thư mục mới.

### Cây thư mục và thay file cũ

Drive dùng đúng code dựng cây của máy chủ (`ThuMucLopService` với `KhoDrive`): "Lớp học / &lt;tên lớp&gt; / 4 thư mục con" trong
thư mục gốc, id thư mục nhớ trong `thu_muc_lop_kho` (kho = `drive`), đổi tên lớp thì đổi tên thư mục, thư mục bị xoá / vào thùng rác
thì tạo lại, hai lớp trùng tên thì `<tên> (1)`. Lưu lại cùng một đánh giá thì **cập nhật** file Drive cũ (`files.update`, cùng file id,
đưa về đúng thư mục nếu bị chuyển đi) theo `tep_danh_gia_kho`. Mọi lời gọi dùng `supportsAllDrives` (Shared Drive được).

### Hàng đợi gửi nền

- Request của người dùng chỉ chép file vào `LUU_TRU_DIR/hang-doi-drive/<id>.tam` và thêm một dòng `hang_doi_kho_ngoai` rồi trả về ngay;
  `HangDoiDriveNen` gửi đi (thức dậy ngay khi có việc mới, quét lại mỗi 30 giây). Gửi xong thì xoá dòng và file tạm.
- Lưu lại cùng một đánh giá khi bản trước chưa gửi: bản cũ bị bỏ khỏi hàng đợi, chỉ gửi bản mới.
- Đổi tên lớp (khi đang dùng Drive) cũng là một việc trong hàng đợi.
- Lỗi tạm thời (mạng, Google quá tải / giới hạn tốc độ): thử lại sau 30 giây, gấp đôi mỗi lần, tối đa 1 giờ; quá 10 lần thì dừng.
- Lỗi cấu hình (khoá sai, chưa chia sẻ, chưa bật API, hết dung lượng): dừng cả lượt (file khác cũng sẽ lỗi như vậy), thử lại theo giãn cách như trên.
- Lỗi vĩnh viễn của riêng file (vd lớp đã bị xoá, file tạm mất): dừng ngay.
- Chưa cấu hình xong Drive: việc nằm chờ, không tính lần thử.
- Admin xem trong **Cài đặt lưu → Hàng đợi gửi Google Drive**: số việc đang chờ / lỗi, lỗi gần nhất của từng file, và các nút
  **Gửi lại** (một file hoặc tất cả file lỗi), **Lưu vào máy chủ** (đưa file vào Lưu trữ trên máy chủ rồi bỏ khỏi hàng đợi — dùng khi
  chế độ *Chỉ Google Drive* mà Drive hỏng lâu), **Bỏ**.

### API (Admin)

| Route | Việc |
|---|---|
| `GET /luu-tru/cau-hinh`, `PUT /luu-tru/cau-hinh` | Xem / đổi chế độ lưu |
| `PUT /luu-tru/cau-hinh/drive` | `{ thu_muc_goc, khoa_json?, xoa_khoa? }`: folder id (hoặc link), nội dung file khoá (bỏ trống = giữ khoá cũ) |
| `POST /luu-tru/cau-hinh/drive/kiem-tra` | Tạo file thử trong thư mục gốc rồi chuyển vào thùng rác |
| `GET /luu-tru/hang-doi-drive` | File / việc chưa gửi xong |
| `POST /luu-tru/hang-doi-drive/gui-lai`, `POST /luu-tru/hang-doi-drive/{id}/gui-lai` | Gửi lại tất cả file lỗi / một việc |
| `POST /luu-tru/hang-doi-drive/{id}/luu-may-chu` | Lưu file vào máy chủ thay vì Drive |
| `DELETE /luu-tru/hang-doi-drive/{id}` | Bỏ khỏi hàng đợi |

### Code

- `Services/DriveApi.cs`: `IDriveApi` (thao tác Drive tối thiểu, lỗi quy về `LoiDrive` tạm thời / cấu hình / vĩnh viễn) và bản thật
  `DriveApiGoogle` (Google.Apis.Drive.v3, tài khoản dịch vụ); test dùng bản giả trong bộ nhớ (`tests/.../DriveLuuTruTests.cs`).
- `Services/KhoDrive.cs`: `IKhoLuuFile` trên Drive (thư mục cha null = thư mục gốc).
- `Services/DriveLuuTruService.cs`: `IKhoNgoai` (trạng thái, xếp hàng, đổi tên lớp), cấu hình + mã hoá khoá, kiểm tra kết nối, một lượt gửi.
- `Services/HangDoiDriveNen.cs`: dịch vụ nền. Giao diện: `CodeDream.Ui/Components/CaiDatLuuModal.razor`.
