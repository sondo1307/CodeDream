# Thiết kế lớp học online (hoc-online) – bản 3: lịch học, điểm danh, bảng trắng, sân khấu

Tài liệu này là **hợp đồng chung** giữa máy chủ (`src/CodeDream.HocOnline`), trang web (`wwwroot`) và QLĐT.
Đổi API thì sửa tài liệu này trước.

Bản 3 giữ nguyên mọi hành vi bản 2, trừ chỗ ghi **(v3)**. Phần mới ở mục 12–21; mục 21 chia việc cho ba người làm song song.

## 1. Tổng quan

- Lớp học lấy từ QLĐT (bảng `lop_hoc`). **Chỉ lớp hình thức `online`** dùng web này.
- Mỗi lớp online có **link cố định**: `{HOC_ONLINE_URL}/lop/{lopId}` (lopId = Guid của lớp trong QLĐT).
  QLĐT ghi link này vào ô `LinkHoc` của lớp (xem mục 9).
- Ai cũng phải **đăng nhập bằng tài khoản QLĐT** (học sinh dùng tài khoản/mật khẩu học code – chính là tài khoản QLĐT vai trò `hoc_sinh`).
  Có ô **"Ghi nhớ đăng nhập"**.
- Tên hiển thị lấy từ QLĐT, **không sửa được** (học sinh: `hoc_vien.ho_ten`; thầy cô: `user.ho_ten`).
- Bỏ hẳn mật khẩu giáo viên chung và kho lớp trong bộ nhớ của bản 1 (`LopStore`, `/api/giao-vien/*`, `/api/vao-lop`, `/api/anh` dùng Bearer).

## 2. Vai trò và quyền vào lớp

Đổi vai trò QLĐT (`user.vai_tros[].ma`) như web học code (`hoc-code/.../HoiDap/NguoiDung.cs`):

| QLĐT | hoc-online | Vào lớp nào |
| --- | --- | --- |
| `admin` | `quan-tri` | mọi lớp online đang mở (QLĐT trả qua `/nguoi-day/{id}/lop`) |
| `giao_vien`, `tro_giang`, `quan_ly` | `thay-co` | lớp mình là GV / trợ giảng / quản lý, **(v3)** và lớp có buổi mình dạy thay / là người dạy của buổi trong khoảng hôm qua → ngày kia (mục 12.1, A4) |
| `hoc_sinh` | `hoc-sinh` | lớp mình đang học (ghi danh `dang_hoc`) |
| khác | – | 403 "Tài khoản này không dùng cho lớp học online" |

`quan-tri` và `thay-co` gọi chung là **người dạy**: cùng giao diện giáo viên, cùng quyền trong lớp.
**(v3)** Giờ vào lớp theo lịch QLĐT (mục 12): học sinh và `thay-co` chỉ vào được khi lớp đang mở; `quan-tri` vào được mọi lúc.

Danh tính LiveKit (không đổi giữa các lần vào, trùng danh tính thì LiveKit tự đá kết nối cũ):
- học sinh: `hv-{hocVienId:N}` (Guid dạng 32 ký tự, không gạch)
- người dạy: `gv-{userId:N}`
- Bên trình duyệt: `danhTinh.startsWith('gv-')` = người dạy, `startsWith('hv-')` = học sinh; còn lại (egress `EG_...`) bỏ qua.

## 3. Gọi QLĐT

Cấu hình `Qldt:DiaChiApi` (mặc định `http://localhost:8080/api/v1`), khoá tích hợp `Qldt:KhoaTichHop`
(đọc từ file `bi-mat.json` cạnh project, không đưa lên git; giống `TICH_HOP_HOC_CODE_KEY` của QLĐT).

- `POST /auth/login {tai_khoan, mat_khau}` → `data.user {id, ho_ten, vai_tros:[{ma}]}`. Sai → 401.
- `GET /tich-hop/hoc-code/hoc-sinh/{userId}` (header `X-Tich-Hop-Key`) → `data {hoc_vien:{id, ho_ten, truong}, lop:[LopTomTat]}`.
- `GET /tich-hop/hoc-code/nguoi-day/{userId}/lop` → `data [LopTomTat + hoc_vien:[{id, ho_ten, user_id, truong, ...}]]`.
- `LopTomTat = {id, ten, ma_lop, trang_thai, khoa_hoc, giao_vien:{id,ho_ten}|null, tro_giang, quan_ly, hinh_thuc}`
  (`hinh_thuc` là trường mới, xem mục 9; thiếu trường thì coi như `online` để chạy được với QLĐT cũ).
  **(v3)** `/nguoi-day/{id}/lop` thêm `day_thay: bool` (thiếu = false), xem A4.
- **(v3)** `GET /tich-hop/hoc-code/lop/{lopId}/buoi`, `GET /tich-hop/hoc-code/buoi/{buoiId}/diem-danh`,
  `POST /tich-hop/hoc-code/buoi/{buoiId}/diem-danh-online`: hợp đồng đầy đủ ở mục 13.
  Không giữ bộ nhớ 2 phút như trên: lịch giữ `LichHoc:GiuLichGiay` (mục 18), điểm danh không giữ.
- JSON snake_case, bọc trong `{success, data}`; lỗi có `message`.
- Giữ kết quả 2 phút theo userId (danh sách lớp ít đổi; **(v3)** đổi được bằng `Qldt:GiuBoNhoGiay`, mặc định 120, bộ thử đặt 3). Không gửi mật khẩu học code (`mat_khau_hoc_code`) ra trình duyệt.

## 4. Đăng nhập (cookie)

- `POST /api/dang-nhap {taiKhoan, matKhau, ghiNho}` → `{hoTen, vaiTro}`.
  - Chặn dò mật khẩu → 429: 10 lần sai / 10 phút / tài khoản (cắt khoảng trắng, chữ thường), 30 lần sai / 10 phút / IP.
    Giữ lượt trước khi hỏi QLĐT (gửi song song không vượt được); đúng mật khẩu chỉ xoá đếm của tài khoản đó, không xoá đếm của IP.
  - Học sinh: gọi thêm `/hoc-sinh/{userId}` lấy `hocVienId` + `hoTen` từ hồ sơ học viên (404 → 403 "chưa gắn học viên").
  - Cookie HttpOnly, SameSite=Lax, Secure khi HTTPS. `ghiNho=true` → cookie bền 30 ngày, trượt hạn;
    `ghiNho=false` → cookie phiên (đóng trình duyệt là mất), tối đa 12 giờ.
  - Claim: `sub`=userId, `name`=hoTen, `vai_tro`, `hoc_vien_id` (học sinh).
- `POST /api/dang-xuat`, `GET /api/toi` → `{hoTen, vaiTro}` hoặc 401.
- Trang HTML chưa đăng nhập → chuyển `/dang-nhap.html?tiep=<đường dẫn gốc>`. API chưa đăng nhập → 401 JSON.
- Form đăng nhập có `autocomplete="username"` / `"current-password"` để trình duyệt lưu mật khẩu.

## 5. Trang

| Đường dẫn | Nội dung |
| --- | --- |
| `/dang-nhap.html` | Đăng nhập (tài khoản, mật khẩu, ☑ Ghi nhớ đăng nhập – mặc định bật) |
| `/` (`index.html`) | "Lớp của tôi": các lớp online của người đang đăng nhập, nút "Vào lớp", đăng xuất |
| `/lop/{id}` | Máy chủ chuyển sang `/giao-vien.html?lop={id}` (người dạy) hoặc `/hoc-vien.html?lop={id}` (học sinh) |
| `/hoc-vien.html?lop=` | Phòng chờ (bật cam + chia sẻ toàn màn hình) → trong lớp |
| `/giao-vien.html?lop=` | Bảng điều khiển của người dạy |

## 6. Phòng LiveKit và trạng thái lớp

- Phòng chính: `lop-{lopId:N}`. Phòng nhóm (chia lớp): `lop-{lopId:N}-n{so}` (so = 1, 2, …).
- Máy chủ giữ **trạng thái lớp** trong bộ nhớ theo lopId (khởi động lại thì về mặc định; **(v3)** trừ phần lưu đĩa ở mục 18.2):

```json
TrangThaiLop = {
  "khoaMic": false,
  "cheDoChat": "ca-lop",            // "ca-lop" | "chi-gv" | "tat"
  "ghiHinh": false,                  // đang ghi hình phòng chính
  "nhom": null | { "hetLuc": "2026-11-22T12:00:00Z" | null,
                   "ds": [ { "so": 1, "ten": "Nhóm 1", "hocVien": ["hv-…"] } ] },
  // ----- (v3) -----
  "ghiTuDong": false,                // egress đang chạy là do máy chủ tự bật (mục 17); false khi không ghi
  "buoi": null | {                   // buổi QLĐT đang diễn ra (mục 12); null = không có buổi → không điểm danh, không tự ghi
      "id": "guid", "batDau": "2026-11-22T19:30:00+07:00", "ketThuc": "2026-11-22T21:30:00+07:00",
      "tuDongLuc": "2026-11-22T22:00:00+07:00", "nhan": "Chủ nhật 22/11 · 19:30–21:30" },
  "sapKetThuc": null | "2026-11-22T15:00:00Z",   // có khi còn ≤ CanhBaoTruocPhut tới lúc tự kết thúc
  "bang": { "hien": false, "hocSinhVe": false }, // bảng trắng (mục 15)
  "trinhChieu": null | { "danhTinh": "hv-…", "hoTen": "…" }   // học sinh đang được trình chiếu (mục 16)
}
```

  Mốc giờ của buổi luôn có đuôi `+07:00`; mốc giờ máy chủ (hetLuc, sapKetThuc, luc…) giữ dạng UTC `Z` như bản 2.
  `TrangThaiLopDto` C# thêm các trường theo đúng thứ tự trên (thêm vào cuối record).

- `TrangThaiLop` được ghi vào **metadata của mọi phòng của lớp** (phòng chính + phòng nhóm) mỗi khi đổi
  (`CreateRoom` lúc cấp mã vào phòng, `UpdateRoomMetadata` khi đổi). Trình duyệt nghe `RoomEvent.RoomMetadataChanged`.
- Máy chủ nhớ học sinh đang ở phòng nào (phòng của mã truy cập cấp gần nhất) để gửi lệnh / sửa thuộc tính.
- Phòng chỉ do máy chủ tạo (`room.auto_create: false` trong `livekit.yaml`): mã vào phòng không tự tạo phòng.
- Mã vào phòng của học sinh hạn 10 phút (người dạy 6 giờ); đang trong phòng thì LiveKit tự cấp mã mới.

### Quyền trong mã truy cập

| | phát | nguồn được phát | nhận | gửi dữ liệu | sửa tên/metadata/thuộc tính |
| --- | --- | --- | --- | --- | --- |
| học sinh | có | camera, microphone, screen_share | có | **không** | **không** |
| người dạy | có | mọi nguồn | có | có | có |

Học sinh không tự gửi dữ liệu và không tự sửa thuộc tính: mọi thứ đi qua máy chủ (chat, báo ảnh, chuyển tab, giơ tay),
nên máy chủ kiểm được chế độ chat và tên không giả được.

### Ai xem được gì (học sinh tự đặt `setTrackSubscriptionPermissions(false, …)`)

- Người dạy (`gv-…`): mọi track.
- Học sinh khác ở **phòng chính**: chỉ mic.
- Học sinh khác ở **phòng nhóm**: mic + camera (để làm việc nhóm). Màn hình chỉ người dạy xem.
- Người khác (egress ghi hình…): chỉ mic.
- **(v3)** Học sinh đang được trình chiếu (`trangThai.trinhChieu.danhTinh` = mình) và đang ở phòng chính: thêm track
  màn hình (`screen_share`) cho **mọi** người trong phòng (kể cả egress, nên bản ghi có màn hình đó). Hết trình chiếu thì bỏ.
- Gọi lại mỗi khi có người vào/ra phòng, sau khi phát track mới, **(v3)** và khi `trinhChieu` đổi.

### Dữ liệu máy chủ gửi xuống (RoomService `SendData`, `kind` RELIABLE, JSON UTF-8)

| topic | tới | nội dung |
| --- | --- | --- |
| `kiem-tra` | học sinh | `{yc}` – chụp màn hình + cam gửi về |
| `moi-mic` | học sinh | `{}` – hiện hộp "Giáo viên mời bạn phát biểu" |
| `chuyen-phong` | học sinh | `{}` – gọi lại `POST /api/lop/{id}/vao` rồi kết nối phòng mới (giữ nguyên track cam/màn hình, không hỏi lại quyền) |
| `anh` | người dạy | `{danhTinh, loai, ten?, loi?, tab, yc}` |
| `chat` | theo phạm vi | `TinNhan` (mục 7) |
| `moi-ra` | học sinh bị mời ra | `{}` – tự ngắt kết nối, hiện "Giáo viên đã mời bạn ra khỏi lớp…" (máy chủ đợi ~1 giây rồi vẫn RemoveParticipant) |
| `ket-thuc` | mọi người | `{}` – lớp đã kết thúc: tự ngắt kết nối, hiện "Lớp học đã kết thúc" (máy chủ đợi ~1,5 giây rồi mới xoá phòng). **(v3)** `{tuDong: true}` khi máy chủ tự kết thúc → hiện "Lớp học đã kết thúc (hết giờ học)" |
| `sap-ket-thuc` **(v3)** | mọi người | `{luc}` (UTC Z) – lớp sẽ tự kết thúc lúc `luc` (mục 12.4) |
| `diem-danh` **(v3)** | người dạy | `{hocVien:[DongDiemDanh], daChot}` – các dòng vừa đổi (mục 14.4) |
| `bang` **(v3)** | mọi người | `TinBang` (mục 15.3) |

Trình duyệt học sinh chỉ làm theo dữ liệu **không có người gửi** (máy chủ) hoặc người gửi là `gv-…`.
Gửi tới mọi phòng của lớp (phòng chính + nhóm đang có), lọc bằng `destination_identities`; phòng chưa có (404) thì bỏ qua.

## 7. API

Mọi API dưới `/api/lop/{id}` kiểm: đã đăng nhập, lớp có trong danh sách lớp của người đó (mục 2), lớp `online`.
Không đủ quyền → 403; lớp không có / không phải của mình → 404. Lỗi trả `{title}` (ProblemDetails) với lời tiếng Việt dễ hiểu.
LiveKit / Egress không kết nối được → 502 "Không kết nối được máy chủ video…". QLĐT lỗi → 503 kèm lời QLĐT.
Chống CSRF: mọi `/api` không phải GET/HEAD phải có header `X-Requested-With: hoc-online` (hàm `api()` trong `chung.js` luôn gửi)
hoặc trình duyệt báo `Sec-Fetch-Site: same-origin`; thiếu → 403 (sau bước kiểm đăng nhập, nên chưa đăng nhập vẫn là 401).

### Chung

- `GET /api/lop` → `[{id, ten, maLop, khoaHoc, giaoVien, link}]` lớp online của tôi.
- `POST /api/lop/{id}/vao` (người dạy thêm `?phong=chinh|{so}`, mặc định `chinh`; học sinh **không** chọn được: máy chủ
  xếp theo nhóm đang chia) →
  `{token, url, phong, nhomSo|null, vaiTro, ban:{danhTinh, hoTen}, lop:{id, ten, maLop, khoaHoc}, trangThai, nguoiDay:[danhTinh], lich}`
  (**(v3)** `lich` = `LichLop`, mục 12.3). **(v3)** Lớp đang khoá theo lịch → **423** (mục 12.3), kiểm trước mọi bước khác
  (sau quyền lớp); `quan-tri` không bị khoá.
  Học sinh đang bị mời ra → 403 "Giáo viên đã mời bạn ra khỏi lớp…". Lớp vừa kết thúc (`ket-thuc`) → học sinh 410
  "Lớp học đã kết thúc." cho tới khi người dạy `/vao` lại (mở lại lớp), tối đa 6 giờ; không dựng lại trạng thái lớp.
- **(v3)** `GET /api/lop/{id}/lich` → `LichLop` (mục 12.3). Ai trong lớp cũng gọi được, kể cả khi lớp khoá / đã kết thúc.
- **(v3)** `GET /api/lop/{id}/bang`, `POST /bang/net`, `POST /bang/hoan-tac` (mục 15.2).
- `GET /api/lop/{id}/chat` → `TinNhan[]` (tối đa 300 tin gần nhất mà người hỏi được xem).
- `POST /api/lop/{id}/chat {noiDung, toi?}` → `TinNhan`. 1–1000 ký tự; tối đa 10 tin / 10 giây / người (429).
  Tin đã lưu thì luôn trả về (gửi qua LiveKit lỗi chỉ ghi log).
  - Học sinh: `cheDoChat="tat"` → 403; `"chi-gv"` → tin riêng gửi người dạy; `"ca-lop"` → cả lớp. `toi` bị bỏ qua.
  - Người dạy: `toi` trống → cả lớp; `toi="hv-…"` → riêng học sinh đó.

```json
TinNhan = { "id": "…", "luc": "ISO", "tu": {"danhTinh", "ten", "vaiTro"},
            "noiDung": "…", "pham": "ca-lop" | "rieng", "toi": {"danhTinh", "ten"} | null }
```

  Tin `rieng` của học sinh: người gửi + mọi người dạy thấy (`toi=null`). Tin `rieng` của người dạy: người dạy + học sinh `toi` thấy.
  Lưu thêm vào `du-lieu/chat/{lopId}/{yyyy-MM-dd}.jsonl`.

### Học sinh

Mọi API học sinh (kể cả chat): bị mời ra → 403; lớp vừa kết thúc → 410 (như `/vao`).

- `POST /api/lop/{id}/trang-thai {tab?: "an"|"hien", tay?: bool}` → máy chủ đặt thuộc tính `tab`, `tay` ("1"/"")
  cho học sinh (RoomService `UpdateParticipant`). Tối đa 20 lần / 10 giây / người (429).
- `POST /api/lop/{id}/anh?loai=man-hinh|cam&yc=…&tab=an|hien` (thân `image/jpeg`, ≤ 3 MB) → lưu
  `du-lieu/anh/{lopId:N}/{danhTinh}-{loai}-{thời điểm}.jpg`, báo `anh` cho người dạy → `{ten}`.
  Thân phải bắt đầu bằng `FF D8 FF` (415). Mỗi lớp giữ tối đa 500 MB ảnh, quá thì xoá ảnh cũ nhất.
- `POST /api/lop/{id}/anh-loi {loai, loi, yc, tab}` → báo `anh` (có `loi`) cho người dạy.
- **(v3)** `POST /api/lop/{id}/da-vao` (mục 14.2): gọi ngay sau khi kết nối phòng xong (và sau mỗi lần chuyển phòng).
- `anh` / `anh-loi` chỉ nhận khi `yc` là mã của lệnh `kiem-tra` gần nhất gửi tới học sinh này, trong 2 phút, mỗi `loai`
  một lần (ảnh lưu lỗi thì vẫn báo lỗi được); không có → 409.

### Người dạy

- `GET /api/lop/{id}/hoc-vien` → `[{danhTinh, hocVienId, hoTen, truong, biMoiRa}]` (cả học sinh chưa vào lớp).
- `POST /api/lop/{id}/lenh {loai: "kiem-tra"|"moi-mic", toi: ["hv-…"]}` → `{yc}`.
- `POST /api/lop/{id}/tat-mic {danhTinh, trackSid}`; `POST /api/lop/{id}/tat-mic-ca-lop` (tắt mọi mic học sinh ở mọi phòng).
- `PUT /api/lop/{id}/khoa-mic {khoa}`; `PUT /api/lop/{id}/che-do-chat {cheDo}`.
- `POST /api/lop/{id}/ha-tay {danhTinh}`.
- `POST /api/lop/{id}/moi-ra {danhTinh}` (cấm vào lại, gửi `moi-ra`, rồi RemoveParticipant ở mọi phòng của lớp); `POST /api/lop/{id}/cho-vao-lai {danhTinh}`.
- `POST /api/lop/{id}/nhom {ds:[{ten, hocVien:["hv-…"]}], phut: int|null}` → bắt đầu chia nhóm (2–20 nhóm; học sinh không
  có trong `ds` ở lại phòng chính). Gửi `chuyen-phong` cho học sinh. `phut` > 0 → máy chủ tự kết thúc khi hết giờ.
- `DELETE /api/lop/{id}/nhom` → gom về phòng chính (gửi `chuyen-phong` cho học sinh ở các nhóm).
- `POST /api/lop/{id}/ghi-hinh` → bắt đầu ghi phòng chính (Egress RoomComposite, layout `speaker`, MP4). Đang ghi hoặc
  đang bắt đầu ghi → 409. Trong lúc ghi, máy chủ hỏi lại Egress mỗi 15 giây; egress đã dừng / lỗi / không còn (404)
  thì bỏ trạng thái ghi và cập nhật metadata phòng.
  `DELETE /api/lop/{id}/ghi-hinh` → dừng. `GET /api/lop/{id}/ghi-hinh` → `{dangGhi, batDauLuc, files:[{ten, coByte, luc}]}`.
  `GET /api/lop/{id}/ghi-hinh/{ten}` → tải / xem file (hỗ trợ Range).
- `GET /api/lop/{id}/anh/{ten}` → ảnh kiểm tra.
- `POST /api/lop/{id}/ket-thuc` → xoá trạng thái lớp (đánh dấu đã kết thúc, xem `/vao`), dừng ghi hình, gửi `ket-thuc`
  tới mọi phòng của lớp, rồi xoá mọi phòng. **(v3)** Có buổi thì chốt điểm danh (mục 14.3), ghi `ketThucLuc` vào file
  buổi (học sinh 410 cả sau khi máy chủ khởi động lại), xoá bảng trắng. Trả `{diemDanh: {daChot: bool, loi: string|null}}`
  (không có buổi / kết thúc trước S: `{daChot: false, loi: null}`; dấu "đã kết thúc" giữ tới D của buổi, không có buổi thì 6 giờ).
- **(v3)** `GET /api/lop/{id}/diem-danh`, `POST /diem-danh/co-phep`, `POST /diem-danh/dong-bo` (mục 14.4).
- **(v3)** `PUT /api/lop/{id}/bang/che-do`, `DELETE /api/lop/{id}/bang` (mục 15.2).
- **(v3)** `POST /api/lop/{id}/trinh-chieu {danhTinh}`, `DELETE /api/lop/{id}/trinh-chieu` (mục 16.2).
- **(v3)** `DELETE /ghi-hinh` trong buổi đang diễn ra đánh dấu "người dạy đã tự dừng" → không tự ghi lại trong buổi đó (mục 17).
  `GET /ghi-hinh` → mỗi file thêm `buoiLuc` (ISO +07:00 hoặc null, đọc từ tên file); danh sách xếp theo thời điểm ghi mới nhất trước.

## 8. Giao diện

Chung: nút tự viết bằng `taoTheTag` (không `innerHTML` với dữ liệu người dùng). LiveKit client `lib/livekit-client-2.23.0.umd.js`.
**Camera của chính mình hiện như gương** (`transform: scaleX(-1)`): ô xem trước ở phòng chờ, ô "Bạn" của học sinh và giáo viên.
Người khác vẫn thấy hình đúng chiều; ảnh chụp kiểm tra không lật.

Học sinh (`hoc-vien.html?lop=`):
- Không có ô nhập tên. Phòng chờ hiện tên lớp + "Bạn: {hoTen}". Bật cam + chia sẻ **toàn màn hình** mới vào được (như bản 1).
- Trong lớp: khung chính là màn hình/cam giáo viên; ở phòng nhóm thì lưới cam các bạn cùng nhóm (+ giáo viên nếu có).
- Thanh dưới (8.1): trái giờ + tên lớp, tên nhóm (đồng hồ đếm ngược nếu `hetLuc`), **🔴 Đang ghi hình** khi `ghiHinh`;
  giữa mic, trạng thái cam/màn hình (chỉ báo, không tắt được), giơ tay, rời lớp; phải nút thu/mở khung chat.
- Khung chat bên phải: ô nhập ghi rõ "Gửi cho giáo viên" / "Gửi cả lớp" / "Giáo viên đã tắt chat"; tin riêng đánh dấu.
- `chuyen-phong`: `room.disconnect(false)` (không dừng track) → gọi `/vao` → kết nối phòng mới → phát lại cam + màn hình (+ mic nếu đang bật).
  Sau khi vào / chuyển xong vẫn lệch nhóm so với `trangThai.nhom` thì tự chuyển lại. `/vao` trả 410 (lớp đã kết thúc) → hiện "Lớp học đã kết thúc".
- Ảnh kiểm tra: màn hình và cam chụp độc lập, mỗi ảnh tối đa ~4 giây; quá hạn báo `anh-loi` "hết thời gian chụp (tab ẩn?)".

Người dạy (`giao-vien.html?lop=`):
- Kết nối **phòng chính và mọi phòng nhóm** cùng lúc (mỗi phòng một `Room`, `autoSubscribe:false`); chỉ phát cam/mic/màn hình
  ở **phòng đang đứng** (tab "Lớp chính | Nhóm 1 | …"). Đổi tab = gỡ track ở phòng cũ, phát ở phòng mới.
- Lưới thẻ: **mọi học sinh của lớp** (theo `/hoc-vien`), học sinh chưa vào hiện "Chưa vào lớp", có nhãn nhóm.
  Chụp / xem trực tiếp / tắt mic / mời nói / hạ tay / mời ra / cho vào lại như bản 1, chạy được ở mọi phòng.
- Thanh dưới (8.1): mic, camera, chia sẻ màn hình, Kiểm tra cả lớp, Bảng trắng, **Ghi hình** (đỏ khi đang ghi), **Chia nhóm**,
  menu "⋮ Thêm" (Hiện cam cả lớp, Khoá mic cả lớp, Tắt mic cả lớp, Bản ghi hình), Rời lớp (đỏ), Kết thúc lớp;
  góc phải: Chat / Điểm danh (mở đúng tab bảng bên; bấm lại thì thu bảng bên).
- Hộp **Chia nhóm**: số nhóm, "Chia ngẫu nhiên", chọn nhóm cho từng học sinh, thời gian (phút, để trống = không giới hạn),
  Bắt đầu / Kết thúc chia nhóm.
- Khung **Chat**: chọn chế độ (Cả lớp / Chỉ gửi giáo viên / Tắt), gửi cả lớp hoặc riêng một học sinh, tin riêng có nhãn.
- Nhật ký như bản 1.

**(v3)** Phòng chờ khoá theo lịch, dòng "Buổi học: …" trên thanh, bảng Điểm danh, bảng trắng, sân khấu, trình chiếu: mục 19.

### 8.1 Thanh điều khiển nổi ở đáy (kiểu Google Meet)

Hai thanh trên cũ (tên + nút của mình, thanh công cụ lớp) gộp thành **một thanh nổi** `#thanh-duoi` ở đáy cột sân khấu
(không đè bảng bên phải — khung chat giữ nguyên, cao hết trang). Thanh là một băng tối bo tròn duy nhất (như Meet), ở cả giao diện sáng.
- Trái `.td-trai`: giờ `#dong-ho` (giờ VN theo đồng hồ máy chủ) | `#tieu-de-lop`, `#tt-ghi` (chấm đỏ nhấp nháy, chữ chỉ cho trình đọc màn hình); dòng nhỏ: `#dem`, `#tt-buoi`, `#tt-mo`, …
- Giữa `.td-giua`: nút tròn `.nut-tron` — chữ của nút ẩn đi (vẫn là tên cho trình đọc màn hình), `chung.js` chép chữ đó vào
  `title` + `aria-label` mỗi khi trang đổi chữ nút. Biểu tượng là SVG nội tuyến trong `app.css` (mask, theo `data-bieu-tuong`).
  Trạng thái: mic / camera tắt → nền đỏ, biểu tượng gạch chéo; đang chia sẻ / bảng trắng / giơ tay → xanh; đang ghi → đỏ nhấp nháy.
- Menu "⋮ Thêm" (`#nut-them`, `#menu-them`) mở lên trên; Escape hoặc bấm ra ngoài thì đóng; bấm một mục nút cũng đóng.
- Thiếu chỗ: ẩn khối trái, rồi khối phải, rồi dồn các nút có `data-tran` (số nhỏ trước) vào đầu menu Thêm (chuyển nguyên phần tử,
  giữ id). ≤ 760px: thanh cố định ở đáy màn hình. Nội dung phía trên chừa chỗ (đệm dưới) để không bị thanh che.
- Không có thanh trên nữa; các dải báo (chế độ thử, sắp kết thúc, đang được chiếu) và tab phòng vẫn ở trên cùng.

Cả hai trang: trình duyệt chặn tự phát tiếng (`!room.canPlaybackAudio`) thì hiện nút **🔊 Bấm để bật âm thanh** (`room.startAudio()`, người dạy: mọi phòng đang nối).

## 9. QLĐT

- API: biến `HOC_ONLINE_URL` (trống = tắt tính năng). Có giá trị thì:
  - Tạo lớp `online`, hoặc sửa lớp sang `online`, mà ô Link học trống → tự điền `{HOC_ONLINE_URL}/lop/{id}`.
  - Admin có thao tác **"Gán link học online cho các lớp online"**: sao lưu link cũ (lớp và buổi chưa dạy có link
    giống link cũ của lớp) ra `du-lieu/sao-luu/link-hoc-{thời điểm}.json`, rồi thay bằng link mới. Chạy lại nhiều lần không sao.
  - `TomTatLop` của API tích hợp thêm `hinh_thuc`.
- Web: hiện link học online trên trang chi tiết lớp (đã có sẵn chỗ "Link học ↗"), nút chép link.
- **(v3)** API tích hợp lịch + điểm danh online, dạy thay, hiện điểm danh từ lớp online trong hộp điểm danh: mục 13.
- **Không** tự chạy thao tác gán hàng loạt lúc khởi động: máy này đang phục vụ thật, link `localhost` sẽ làm hỏng link học
  hiện tại. Chỉ chạy khi `HOC_ONLINE_URL` là địa chỉ công khai.

## 10. Ghi hình (LiveKit Egress)

- Docker: `redis` + `livekit` (cấu hình `livekit/livekit.yaml`, có redis) + `egress` (`network_mode: service:livekit`
  để egress gọi `ws://127.0.0.1:7880` và nhận media qua 127.0.0.1). Egress ghi vào `/out`, gắn với `hoc-online/livekit/ghi-hinh`.
- Máy chủ hoc-online gọi Twirp `livekit.Egress/StartRoomCompositeEgress` với mã có quyền `roomRecord`,
  `filepath = /out/{thuongHieu}/{lopId:N}/{yyyyMMdd-HHmmss-fff}.mp4` (**giờ VN +07:00 cố định**, không theo múi giờ của máy chủ
  web: `Vn.Gio(UtcNow)`; thư mục lớp đọc lại tên này như giờ VN, mục 22.2); đọc file ở `GhiHinh:ThuMuc` (= thư mục gắn ở trên + thương hiệu).
- Chỉ ghi phòng chính. Học sinh không cho egress xem cam/màn hình (quyền mục 6) nên video chỉ có giáo viên, tiếng có cả lớp
  (**(v3)** trừ màn hình học sinh đang được trình chiếu).
- **(v3)** Có buổi: tên file `buoi-{yyyyMMdd-HHmm của giờ bắt đầu buổi, giờ VN}_{yyyyMMdd-HHmmss-fff}.mp4`
  (vd `buoi-20261122-1930_20261122-193012-345.mp4`); không có buổi: như cũ. Tự ghi hình: mục 17.

## 11. Thương hiệu và cổng

| | web | QLĐT API |
| --- | --- | --- |
| CodeDream | 3300 | 8080 |
| DeepCode (`--environment DeepCode`, `appsettings.DeepCode.json`) | 4300 | 4080 |

Hai thương hiệu dùng chung một LiveKit (tên phòng là Guid lớp nên không trùng).
Khoá API LiveKit lấy từ `hoc-online/livekit/.env` (`LIVEKIT_API_KEY`, `LIVEKIT_API_SECRET` ≥ 32 ký tự, `codedream.py` tự sinh,
chép sang `LiveKit:ApiKey/ApiSecret` của web). Web ngoài môi trường Development không chạy với khoá thử (`secret` / < 32 ký tự).
Cổng 7880 chỉ mở ở 127.0.0.1 (`LIVEKIT_BIND`); 7881/tcp, 7882/udp (media) mở mọi địa chỉ.

---

# Bản 3

## 12. Lịch học từ QLĐT (mở lớp, khoá lớp, tự kết thúc)

### 12.1 Buổi và các mốc giờ

Máy chủ lấy danh sách buổi của lớp từ QLĐT (A1), từ `bayGio − 1 ngày` tới `bayGio + LichHoc:XemTruocNgay` ngày,
giữ `LichHoc:GiuLichGiay` giây theo lớp. QLĐT lỗi thì dùng bản cũ còn trong bộ nhớ (≤ 6 giờ); không có bản cũ → 503 như bản 2.
Chỉ dùng buổi có `dien_ra = true` (bỏ buổi `huy`, buổi tình trạng nghỉ). Giờ Việt Nam cố định `+07:00` (không theo múi giờ máy).

Với mỗi buổi B: `S = ngay_gio`, `E = ket_thuc` (= S + thoi_luong), và

| mốc | công thức | ý nghĩa |
| --- | --- | --- |
| `moLuc` M | S − `MoTruocPhut` (15) | link lớp mở |
| `canhBaoLuc` | D − `CanhBaoTruocPhut` (5) | báo "lớp sắp tự kết thúc" |
| `tuDongLuc` D | E + `TuKetThucSauPhut` (30) | máy chủ tự kết thúc lớp nếu người dạy chưa bấm |

**Buổi hiện tại** tại thời điểm `t`: các buổi có `M ≤ t < D`; nếu nhiều buổi, bỏ buổi đã có `ketThucLuc` (người dạy bấm
kết thúc, mục 18.2) khi còn buổi khác, rồi lấy buổi **chưa hết giờ học** (`t < E`) có S sớm nhất; hết giờ cả thì buổi có S sớm
nhất. Vd A 08:00–09:30 (D 10:00) và B 09:45–11:15 (M 09:30): từ 09:30 buổi hiện tại là B (học sinh vào lúc 09:44 được ghi cho B,
không thành "muộn 104 phút" của A). Không có buổi hiện tại thì xét **buổi tới** = buổi đầu tiên có S > t.

**Đổi giờ trong QLĐT** (sửa giờ, dời buổi): mỗi chu kỳ (và trước khi tự kết thúc) máy chủ chép S / E / D mới của buổi vào file
buổi (mục 18.2) nếu khác: phút muộn tính theo S mới (dòng có giờ vào được gửi lại), D mới dùng cho tự kết thúc / báo sắp kết
thúc, lần chốt lỗi chưa chốt được thử lại ở D mới. Giờ vào ghi trước lúc mở lớp mới (buổi dời sang giờ / ngày khác) bị bỏ;
em còn trong phòng thì lần quét sau ghi lại.

### 12.2 Trạng thái mở cửa (`moCua`)

| `moCua` | khi nào | lời khoá (`title` của 423) |
| --- | --- | --- |
| `mo` | có buổi hiện tại | – |
| `chua-mo` | không có buổi hiện tại, buổi tới bắt đầu (S) trong ngày hôm nay theo giờ VN, hoặc M của nó đã sang hôm nay | `Lớp mở lúc {HH:mm dd/MM} (15 phút trước giờ học).` |
| `het-buoi` | không như trên, hôm nay có buổi và mọi buổi hôm nay đã qua D | `Buổi học hôm nay đã kết thúc.` + ` Buổi tiếp theo: {nhan}.` nếu có |
| `khong-co-buoi` | còn lại | `Hôm nay lớp không có buổi học.` + ` Buổi tiếp theo: {nhan}.` nếu có |
| `tat` | `LichHoc:Bat = false` | – (như bản 2: luôn mở, không điểm danh, không tự ghi, `buoi` luôn null) |

Số "15" trong lời lấy theo `MoTruocPhut`. Học sinh và `thay-co` chỉ vào được khi `mo`/`tat` (hoặc chế độ thử bật, mục 12.5). `quan-tri` luôn vào được;
khi đó `trangThai.buoi` vẫn là buổi hiện tại (null nếu không có) và trang hiện "Ngoài giờ học (quản trị)" khi `moCua ≠ mo`.
Đã qua D thì người dạy cũng không mở lại được buổi đó (chỉ `quan-tri`).

Thứ trong tuần: `Chủ nhật`, `Thứ hai`, `Thứ ba`, `Thứ tư`, `Thứ năm`, `Thứ sáu`, `Thứ bảy`.
`nhan` = `{Thứ} {dd/MM} · {HH:mm S}–{HH:mm E}` (dấu `·` U+00B7, gạch `–` U+2013), vd `Chủ nhật 22/11 · 19:30–21:30`.
Máy chủ tạo sẵn mọi chuỗi giờ (trình duyệt có thể không ở múi +07).

### 12.3 `LichLop` và 423

```json
LichLop = {
  "bayGio": "2026-11-22T12:14:05.123Z",          // giờ máy chủ: trình duyệt tính lệch giờ từ đây để đếm ngược
  "moCua": "mo" | "chua-mo" | "het-buoi" | "khong-co-buoi" | "tat",
  "loi": null | "Lớp mở lúc 19:15 22/11 (15 phút trước giờ học).",   // = title của 423, null khi mo/tat
  "buoi": null | BuoiDto,                         // mo: buổi hiện tại; chua-mo: buổi sắp mở; còn lại: null
  "buoiToi": null | BuoiDto,                      // buổi kế tiếp sau `buoi` (hoặc buổi tới nếu buoi null)
  "moLuc": null | "ISO +07:00",                   // M của `buoi` khi chua-mo
  "duocVaoNgoaiGio": false,                       // true với quan-tri, hoặc khi cheDoThu
  "cheDoThu": false                               // (mục 12.5) chế độ thử đang bật: ai trong lớp cũng vào được ngoài giờ
}
BuoiDto = { "id": "guid", "batDau": "2026-11-22T19:30:00+07:00", "ketThuc": "2026-11-22T21:30:00+07:00",
            "moLuc": "…+07:00", "tuDongLuc": "…+07:00", "thoiLuong": 120,
            "ngay": "Chủ nhật 22/11", "gio": "19:30–21:30", "nhan": "Chủ nhật 22/11 · 19:30–21:30",
            "nguoiDay": [ { "id": "guid", "hoTen": "…" } ] }
```

`POST /vao` khi khoá: **423** ProblemDetails `{title, status: 423, lich: LichLop}` (thêm `lich` bằng `extensions`).
Thứ tự kiểm của `/vao`: đăng nhập → quyền lớp (403/404) → lịch (423; chế độ thử bỏ qua) → kết thúc (410, học sinh) → mời ra (403) → như bản 2.
Các API học sinh khác (chat, trang-thai, anh, bang…) **không** kiểm lịch (đang trong lớp thì lớp chỉ đóng bằng `ket-thuc`).

### 12.4 Hẹn giờ (dịch vụ chạy nền `DongHoLop`)

`BackgroundService` chạy mỗi `LichHoc:ChuKyGiay` giây (mặc định 15), xét mọi lớp có `LopDangHoc` trong bộ nhớ và mọi file
buổi chưa chốt (mục 18.2) trong 48 giờ gần đây. Mỗi lớp, theo thứ tự, mỗi bước bắt lỗi riêng (ghi log, không chặn bước sau):

1. Lấy lịch, tính buổi hiện tại; khác `trangThai.buoi` thì đặt lại và `PhatTrangThai`. Đổi sang buổi khác thì bỏ `sapKetThuc`.
2. Có buổi hiện tại và phòng của lớp đang có: `ListParticipants` mọi phòng của lớp → ghi vào lớp cho học sinh (mục 14.2).
3. Kiểm người đang trình chiếu còn ở phòng chính và còn track màn hình (mục 16.2).
4. Tự ghi hình (mục 17).
5. `t ≥ canhBaoLuc` và chưa báo: đặt `sapKetThuc = D`, `PhatTrangThai`, gửi `sap-ket-thuc {luc: D}` (một lần mỗi buổi).
   Có buổi khác của lớp mở trước D (M ≤ D, chưa kết thúc) thì không báo (tới D lớp không tự kết thúc).
6. `t ≥ D`, buổi đã bắt đầu online (có file buổi, mục 18.2) và chưa `ketThucLuc`: tự kết thúc = `KetThucLop(lopId, tuDong: true)`
   (gửi `ket-thuc {tuDong:true}`) rồi chốt điểm danh. File buổi chưa chốt mà lớp không còn trong bộ nhớ: chỉ chốt điểm danh.
   Buổi không ai vào (không có file) thì **không** ghi gì sang QLĐT. **Tự chốt chỉ khi buổi có thầy cô** (`gvCoMatLuc`: lần quét
   đầu tiên thấy người dạy ở một phòng của lớp từ S): không có thì không gửi `ket_thuc` (không ghi vắng, không báo phụ huynh,
   không đổi buổi sang `da_day`), đặt `chot.loi` = "Buổi học không có thầy cô vào lớp nên chưa tự chốt điểm danh…" để người kiểm
   trong QLĐT (bấm "Ghi lại sang QLĐT" thì chốt). Người dạy bấm kết thúc thì vẫn chốt như cũ.
7. Hàng đợi gửi điểm danh lại (mục 14.5).

Mọi phép so giờ dùng `TimeProvider` (thử bằng đồng hồ giả). Bước 4 cũng chạy ngay sau `/vao` của người dạy (không đợi chu kỳ).

### 12.5 Chế độ thử (bỏ qua giờ học)

Công tắc chung cho cả máy chủ (không theo lớp), mặc định **tắt**. Lưu ở `du-lieu/che-do-thu.json` `{bat, doiLuc, nguoiDoi}`
(còn sau khi khởi động lại); chưa có file thì lấy `LichHoc:CheDoThu` (mặc định false).

- `GET /api/che-do-thu` → `{bat, doiLuc: "ISO Z"|null, nguoiDoi: string|null}` (ai đã đăng nhập cũng gọi được).
- `PUT` (hoặc `POST`) `/api/che-do-thu {bat: bool}` → như trên. Chỉ `quan-tri` (khác → 403 `Chỉ quản trị bật / tắt được chế độ thử.`),
  cần header chống CSRF như mọi API đổi dữ liệu; thiếu `bat` → 400. Ghi log mỗi lần đổi.
- Bật: `/vao` **không trả 423** cho ai (học sinh, `thay-co`); `LichLop.cheDoThu = true`, `duocVaoNgoaiGio = true`. Kiểm quyền
  giữ nguyên: đăng nhập, lớp của mình (403/404), lớp online, dạy thay đúng buổi, mời ra (403).
- **Buổi hiện tại vẫn tính theo lịch thật** (`moCua` không đổi). Ngoài cửa sổ `[M, D)` của mọi buổi thì không có buổi hiện tại
  (`trangThai.buoi = null`) → không tạo file buổi, không điểm danh, **không ghi gì sang QLĐT**, không tự ghi hình, không báo
  sắp kết thúc, không tự kết thúc (như quản trị vào ngoài giờ). Buổi hôm nay đã hết (`het-buoi`) vào lại trong chế độ thử
  không mở lại / không chốt lại buổi đó, không ghi giờ vào dưới buổi đó. Trong cửa sổ của một buổi thật: mọi thứ như thường
  (điểm danh, tự ghi, tự kết thúc lúc D, 410 của buổi đã bấm kết thúc cho tới khi người dạy vào lại).
- Ngoài mọi buổi, học sinh `/vao` khi lớp có dấu "đã kết thúc" (mục 18.2) thì bỏ dấu và vào lượt thử mới (không 410).
- Kết thúc lớp lúc không có buổi (lượt thử, quản trị ngoài giờ): dấu "đã kết thúc" 6 giờ nhưng **không quá M** của buổi chưa hết
  của lớp (học sinh của buổi thật vào được ngay lúc mở lớp).
- `DongHoLop` bước 6 khi chế độ thử bật: file buổi đã qua D mà chưa kết thúc, trạng thái lớp trong bộ nhớ chưa từng có buổi đó
  làm buổi hiện tại **và được dựng từ D trở đi** (lượt thử ngoài giờ) → chỉ đánh dấu buổi kết thúc + chốt như thường (nếu có thầy cô),
  **không đóng lớp** đang thử. Trạng thái lớp dựng trước D (vd khôi phục sau khởi động lại khi QLĐT chưa trả lịch) vẫn tự kết thúc như thường.
- Giao diện: trang "Lớp của tôi" của `quan-tri` có công tắc `#che-do-thu` "Chế độ thử (bỏ qua giờ học)" (người khác không thấy);
  khi bật mọi trang hiện dải vàng `.bao-che-do-thu` "Chế độ thử: bỏ qua giờ học" (Lớp của tôi, phòng chờ, trong lớp học sinh và
  người dạy; trong lớp hỏi lại `GET /api/che-do-thu` mỗi 60 giây); phòng chờ không khoá nút Vào lớp; người dạy `#tt-mo`
  "Ngoài giờ học (chế độ thử)" khi `moCua ≠ mo`. Tắt chế độ thử không đá ai ra khỏi lớp; lần `/vao` sau khoá như thường.

## 13. QLĐT (người làm A)

Mọi API dưới nhóm `/api/v1/tich-hop/hoc-code` (header `X-Tich-Hop-Key`, như bản 2), JSON snake_case bọc `{success, data}`,
lỗi `{success:false, message}`. Mốc giờ trả ra luôn `ToOffset(Vn.Offset)` (`+07:00`); mốc giờ nhận vào phải có độ lệch
(`2026-11-22T19:37:12+07:00` hoặc `…Z`), thiếu → 400. **Không đổi lược đồ, không thêm migration.**

### A1. `GET /lop/{lopId}/buoi?tu=&den=`

- `tu`, `den` (ISO có độ lệch, nhớ mã hoá `+` thành `%2B`; QLĐT cũng nhận `+` bị giải mã thành dấu cách) tuỳ chọn; mặc định `Vn.Now − 1 ngày` / `Vn.Now + 14 ngày`. `den < tu` hoặc `den − tu > 62 ngày`
  → 400 `Khoảng thời gian không hợp lệ (tối đa 62 ngày)`. Lớp không có (kể cả đã xoá mềm) → 404 `Không có lớp này`.
- Buổi của lớp có `NgayGio` trong `[tu, den]`, chưa xoá mềm, sắp theo `NgayGio`, **kể cả buổi `huy`**.

```json
data = { "lop_id": "guid", "bay_gio": "…+07:00", "buoi": [ BuoiTichHop ] }
BuoiTichHop = {
  "id": "guid", "ngay_gio": "2026-11-22T19:30:00+07:00", "thoi_luong": 120,       // ThoiLuong ?? 90
  "ket_thuc": "2026-11-22T21:30:00+07:00", "trang_thai": "theo_ke_hoach|da_day|huy|day_bu",
  "tinh_trang": "hoc_theo_lich|…",                // TinhTrangBuoi.Hieu(b)
  "dien_ra": true,                                // trang_thai != huy && !TinhTrangBuoi.LaNghi(tinh_trang)
  "link_hoc": "…" | null,
  "giao_vien_thay": { "id", "ho_ten" } | null,
  "nguoi_day": [ { "id", "ho_ten" } ]             // BuoiHoc.NguoiDay(lop, GiaoViens)
}
```

### A2. `GET /buoi/{buoiId}/diem-danh`

Buổi không có / đã xoá → 404 `Không tìm thấy buổi học`.

```json
data = {
  "buoi": BuoiTichHop + { "lop_id": "guid" },
  "hoc_vien": [ { "id", "ho_ten" } ],             // ghi danh dang_hoc của lớp, sắp theo tên
  "diem_danh": [ DiemDanhTichHop ],               // mọi dòng chưa xoá mềm của buổi
  "don_bao_nghi": [ { "hoc_vien_id", "trang_thai": "cho_duyet|da_duyet|tu_choi" } ]
}
DiemDanhTichHop = { "hoc_vien_id", "trang_thai": "co_mat|tre|vang|co_phep", "gio_vao": "…+07:00" | null,
                    "ghi_chu": "…", "tu_lop_online": true, "updated_at": "…+07:00" }
```

### A3. `POST /buoi/{buoiId}/diem-danh-online` — ghi điểm danh từ lớp online (atomic, idempotent)

```json
YeuCau = { "items": [ { "hoc_vien_id": "guid", "trang_thai": "co_mat|tre|co_phep|bo_co_phep", "gio_vao": "ISO" | null } ],
           "ket_thuc": false }
```

**Ghi chú chuẩn** (QLĐT tự tạo, khớp nguyên văn; đây cũng là dấu nhận biết dòng do lớp online ghi):

| trang_thai | ghi_chu | gio_vao |
| --- | --- | --- |
| `co_mat` | `Có mặt (lớp online)` | gio_vao gửi lên |
| `tre` | `Muộn {N} phút (lớp online)`, N = ⌊(gio_vao − ngay_gio) / 1 phút⌋ | gio_vao gửi lên |
| `vang` | `Không vào lớp (lớp online)` | null |
| `co_phep` | `Có phép (lớp online)` | null |

`LaCuaLopOnline(dong)` = ghi_chu khớp **đúng** mẫu của chính trang_thai của dòng (regex `^Muộn \d+ phút \(lớp online\)$` cho `tre`).
Người sửa trạng thái hoặc ghi chú trong QLĐT → dòng thành **do người ghi** và lớp online không bao giờ đè nữa.
Hàm `DiemDanhOnline.LaCuaLopOnline` và `DiemDanhOnline.QuyetDinh` là hàm thuần (static) trong `CodeDream.Api/Services/DiemDanhOnline.cs`.

**Kiểm (cả yêu cầu, không ghi gì):**
- 400: `items` > 500; trang_thai lạ (kể cả `vang`: vắng chỉ do QLĐT tự tính khi `ket_thuc`); `co_mat`/`tre` thiếu `gio_vao`;
  `gio_vao` ngoài `[ngay_gio − 120 phút, ket_thuc + 240 phút]`. Lời: `Dữ liệu điểm danh online không hợp lệ: …`.
  `tre` mà N < 1 (vd giờ buổi vừa đổi, lớp online chưa biết) **không** còn là 400: QLĐT ghi như `co_mat` (một dòng sai không
  làm hỏng cả yêu cầu, các em khác vẫn được ghi).
- 404 buổi không có. 409: buổi `huy` (`Buổi học đã hủy, không điểm danh được`); lớp không phải `online`
  (`Lớp này không học online`); `Vn.Now < ngay_gio − 120 phút` (`Chưa đến giờ học`); `Vn.Now > ket_thuc + 48 giờ`
  (`Đã quá hạn ghi điểm danh online (48 giờ sau buổi học)`); `ket_thuc = true` mà `Vn.Now < ngay_gio`
  (`Buổi học chưa bắt đầu, chưa chốt điểm danh được`).
- Trùng `hoc_vien_id` trong `items`: lấy dòng cuối. Học viên không ghi danh `dang_hoc` ở lớp → kết quả `bo_qua` / `khong_thuoc_lop`.
  (Đã làm, A) Thứ tự kiểm: 404 (buổi hoặc lớp của buổi không có) → mọi 400 (từng dòng, theo thứ tự) → 409; `gio_vao` của `co_phep`/`bo_co_phep` bỏ qua.

**Luật ghi từng dòng** (`H` = dòng đang có, chưa xoá mềm; dòng xoá mềm coi như không có, ghi thì đặt lại `deleted_at = NULL`):

| yêu cầu | H không có | H của lớp online | H do người ghi |
| --- | --- | --- | --- |
| `co_mat`/`tre` (g) | ghi | H là `vang`/`co_phep` → ghi; H là `co_mat`/`tre`: g sớm hơn `H.gio_vao` ≥ 1 giây → ghi (giữ giờ vào sớm nhất), không thì `giu_nguyen`/`som_hon_da_co` | `giu_nguyen`/`nguoi_da_ghi` |
| `co_phep` | ghi | H `vang` → ghi; H `co_phep` → `giu_nguyen`; H `co_mat`/`tre` → `giu_nguyen`/`da_vao_lop` | `giu_nguyen`/`nguoi_da_ghi` |
| `bo_co_phep` | `giu_nguyen` | H `co_phep` → **xoá hẳn dòng** (`da_xoa`); khác → `giu_nguyen` | `giu_nguyen`/`nguoi_da_ghi` |

Sau khi áp `items`, nếu `ket_thuc = true`: mỗi học viên ghi danh `dang_hoc` của lớp **chưa có dòng** → ghi `co_phep` nếu có
`DonBaoNghi` `da_duyet` cho buổi này, không thì `vang`. Dòng đã có (của ai cũng vậy) giữ nguyên. Buổi đang `theo_ke_hoach`
→ `da_day` (qua change tracker; `day_bu` giữ nguyên). Gọi `BaoVang` (như `DiemDanhBuoi`) cho đúng những học viên vừa được ghi `vang`
trong yêu cầu này, ngoài transaction. Không bao giờ gửi báo vắng khi `ket_thuc = false`.

**Đồng thời:** một transaction; đầu tiên `SELECT … FROM buoi_hoc WHERE id = @id FOR UPDATE` (các lần ghi online của cùng buổi
xếp hàng). Sửa dòng có sẵn bằng `UPDATE … WHERE id = @id AND updated_at = @daDoc` (0 dòng = người vừa sửa → `giu_nguyen`/`nguoi_da_ghi`);
thêm dòng bằng `INSERT … ON CONFLICT (buoi_hoc_id, hoc_vien_id) DO NOTHING` (0 dòng → đọc lại, coi như người ghi). Không đi qua
`DiemDanhBuoi` (hàm đó đè mọi thứ và đòi `Vn.Now ≥ NgayGio`).

**Idempotent:** gửi lại y hệt → mọi dòng `giu_nguyen`, không thêm vắng, không báo phụ huynh lần nữa.

```json
data = {
  "buoi_id": "guid",
  "ket_qua": [ { "hoc_vien_id", "yeu_cau": "co_mat|tre|co_phep|bo_co_phep|vang",   // vang: dòng QLĐT tự thêm khi ket_thuc (kể cả dòng thành co_phep do đơn đã duyệt; trạng thái thật xem diem_danh)
                 "ket_qua": "da_ghi|da_xoa|giu_nguyen|bo_qua",
                 "ly_do": null | "nguoi_da_ghi" | "da_vao_lop" | "som_hon_da_co" | "khong_thuoc_lop" } ],
  "diem_danh": [ DiemDanhTichHop ]               // toàn bộ điểm danh của buổi sau khi ghi (như A2)
}
```

**Nhật ký:** mỗi dòng đổi một `db.ThemNhatKy(Tao|Sua|Xoa, "diem_danh", id, tên học viên, {trang_thai:[cũ,mới], ghi_chu:[cũ,mới]})`
như `DiemDanhBuoi`. `TenThaoTac`: `"POST /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online"` = `Lớp học online ghi điểm danh`.
Nguồn: đường dẫn bắt đầu `/api/v1/tich-hop/hoc-code/buoi/` → `Lớp học online (tích hợp)` (đặt trước luật `hoc-code` chung).

### A4. Dạy thay trong `/nguoi-day/{id}/lop`

Ngoài lớp hiện có, thêm lớp (chưa `hoan_thanh`) có buổi chưa xoá, không `huy`, `NgayGio ∈ [DauNgay(Vn.Now) − 1 ngày, DauNgay(Vn.Now) + 2 ngày)`
mà người này là `GiaoVienThayId` hoặc có dòng `BuoiHocGiaoVien`. Mỗi lớp thêm `day_thay: true` khi người này **không** là GV /
trợ giảng / quản lý của lớp (admin: luôn `false`). `hoc_vien` kèm như cũ. hoc-online: `LopQldt` thêm `bool DayThay = false`
(cuối record); người dạy thay là `thay-co` (vào được khi lớp mở theo lịch).
**`day_thay_buoi: [guid]`** (mọi lớp, `[]` khi không dạy thay): id các buổi trong khoảng trên mà người này dạy thay / là người dạy
của buổi, sắp theo giờ. hoc-online (`LopQldt.DayThayBuoi`): người `day_thay: true` chỉ `/vao`, tích / bỏ có phép, "Ghi lại",
kết thúc lớp khi buổi hiện tại có trong danh sách; buổi khác của lớp → **403** `Bạn dạy thay buổi khác của lớp này…`
(QLĐT cũ không gửi trường này thì như trước).

### A5. Giao diện QLĐT

- `LopDiemDanhModal`: dưới tên học viên, dòng có `GhiChu` khớp `LaCuaLopOnline` hiện chữ nhỏ `🖥 {GhiChu}` + ` · vào HH:mm` nếu có `GioVao`
  (`DiemDanh` đã có `GhiChu`, `GioVao` trong `/buoi-hoc/{id}/diem-danh`). Dòng `tu_lop_online` mà người bấm đổi trạng thái thì
  ghi chú online bị bỏ (đúng luật: thành dòng do người ghi).
- `DiemDanhBuoi`: item không gửi `ghi_chu` (null) và trạng thái **không đổi** so với dòng đang có → giữ nguyên `ghi_chu` và `gio_vao`
  cũ (trong `ON CONFLICT … DO UPDATE` dùng `CASE WHEN diem_danh.trang_thai = excluded.trang_thai …`). Hộp điểm danh hiện không gửi
  `ghi_chu`, nên bấm "Lưu" không xoá dấu online của các em không đổi trạng thái.
- Trang nhật ký tự hiện nguồn `Lớp học online (tích hợp)`.

## 14. Điểm danh (hoc-online)

### 14.1 Tính trạng thái

Chỉ khi `trangThai.buoi ≠ null`. Với mỗi học sinh (theo danh sách học viên QLĐT của lớp):
- `vaoLuc` = lần **đầu tiên** máy chủ thấy em ở bất kỳ phòng nào của lớp trong lúc buổi là buổi hiện tại; không bao giờ đổi về muộn hơn
  (`joined_at` sớm hơn lúc mở lớp M — em còn ở phòng từ trước — thì lấy M).
- `phutMuon` = max(0, ⌊(vaoLuc − S) / 1 phút⌋). Gửi `tre` khi `phutMuon > NguongMuonPhut` (mặc định 0, tức muộn từ 1 phút), không thì `co_mat`.
- `coPhepGv`: người dạy tích "Có phép" (mục 14.4).

`DongDiemDanh.trangThai` (hiện trên giao diện): có `vaoLuc` → `muon` / `co-mat`; không thì `coPhepGv` hoặc QLĐT có `co_phep` →
`co-phep`; không thì đã chốt hoặc QLĐT có `vang` → `vang`; còn lại `chua-vao`.

### 14.2 Ghi nhận vào lớp

- Học sinh gọi `POST /api/lop/{id}/da-vao` (không thân) sau khi kết nối phòng xong. Máy chủ `ListParticipants` phòng hiện tại của em,
  thấy danh tính thì lấy `joined_at` (giây Unix; Twirp có thể trả dạng chuỗi; có `joined_at_ms` thì lấy mili giây) làm giờ vào, không có thì giờ máy chủ.
  Không thấy trong phòng → 409 `Bạn chưa vào phòng`. Không có buổi → 200 `{diemDanh: null}`. Có → `{diemDanh: {trangThai, vaoLuc, phutMuon}}`.
  Chung giới hạn 20 lần / 10 giây với `/trang-thai`. Học sinh: kiểm như mọi API học sinh (410, 403).
- Ngoài ra bước 2 của `DongHoLop` quét người trong phòng (bắt cả em mà `/da-vao` lỗi). `NguoiTrongPhong` thêm
  `DateTimeOffset? VaoLuc` (từ `joined_at`) và `TrackTrongPhong` thêm `string? Nguon` (`SCREEN_SHARE`/`3`, `CAMERA`/`1`…).
- Lần đầu có `vaoLuc` → lưu file (mục 18.2) **trước**, rồi gửi ngay A3 `{items:[{hoc_vien_id, co_mat|tre, gio_vao: vaoLuc}], ket_thuc:false}`
  (qua hàng đợi, mục 14.5), rồi gửi `diem-danh` cho người dạy.

### 14.3 Chốt điểm danh

Khi `ket-thuc` (người dạy bấm, có buổi và `t ≥ S`) hoặc tự kết thúc (mục 12.4 bước 6): gửi A3 với `ket_thuc: true` và `items` =
**mọi** học sinh có `vaoLuc` (co_mat/tre) + mọi em `coPhepGv` (co_phep). Thành công → `chotLuc` = giờ chốt, cập nhật dòng theo
`diem_danh` QLĐT trả về, gửi `diem-danh` cho người dạy. Lỗi tạm → hàng đợi gửi lại tới khi được. Người dạy bấm kết thúc trước S:
không chốt (buổi còn mở lại được); tới D máy chủ tự chốt (chỉ khi buổi có thầy cô, mục 12.4 bước 6). Mở lại lớp sau khi chốt: em vào muộn vẫn được ghi (`vang` của lớp online → `tre`),
lần kết thúc sau chốt lại.

### 14.4 API cho người dạy

```json
DongDiemDanh = {
  "danhTinh": "hv-…", "hocVienId": "guid", "hoTen": "…",
  "trangThai": "chua-vao" | "co-mat" | "muon" | "co-phep" | "vang",
  "vaoLuc": "ISO Z" | null, "phutMuon": 7 | null,
  "coPhep": null | "gv" | "qldt",            // gv: thầy cô tích ở đây; qldt: QLĐT đã có co_phep mà thầy cô không tích ở đây (người ghi, hoặc chốt theo đơn đã duyệt)
  "dangTrongLop": true,                      // đang ở một phòng của lớp (theo lần quét gần nhất)
  "qldt": null | { "trangThai": "co_mat|tre|vang|co_phep", "ghiChu": "…", "tuLopOnline": true },
  "dongBo": null | "cho-ghi" | "da-ghi" | "giu-qldt" | "loi",   // giu-qldt: QLĐT có dòng do người ghi, không đè
  "loi": null | "…"
}
```

- `GET /api/lop/{id}/diem-danh` → `{buoi: BuoiDto|null, lyDo: null|"khong-co-buoi"|"tat", nguongMuonPhut, daChot, chotLuc,
  tomTat: {coMat, muon, chuaVao, coPhep, vang}, hocVien: [DongDiemDanh] (sắp theo tên), loiQldt: string|null}`.
  Có buổi thì máy chủ đọc A2 (giữ 20 giây) để điền `qldt`/`coPhep: "qldt"`; A2 lỗi → `loiQldt`, vẫn trả phần của mình.
  Không có buổi → `lyDo`, `hocVien` vẫn đủ danh sách với `trangThai: "chua-vao"`, mọi trường khác null.
- `POST /api/lop/{id}/diem-danh/co-phep {danhTinh, coPhep: bool}` → `DongDiemDanh`. 409 khi: không có buổi
  (`Không có buổi học trong QLĐT lúc này`), em đã vào lớp (`Học sinh đã vào lớp`), QLĐT có dòng do người ghi
  (`QLĐT đã có điểm danh do thầy cô ghi, sửa trong QLĐT`). Gửi A3 ngay (đợi tối đa 5 giây): `coPhep` true → `co_phep`;
  false → `bo_co_phep`, và nếu đã chốt thì cùng yêu cầu `ket_thuc: true` (để em lại thành `vang`). Lỗi tạm → trả `dongBo: "cho-ghi"`, gửi lại sau.
- `POST /api/lop/{id}/diem-danh/dong-bo` → gửi ngay mọi dòng đang chờ / lỗi tạm → `{hocVien:[DongDiemDanh]}`.
- Dữ liệu `diem-danh` (tới người dạy): `{hocVien:[DongDiemDanh vừa đổi], daChot}`.

### 14.5 Hàng đợi gửi QLĐT

Mỗi buổi một hàng đợi (một yêu cầu A3 một lúc, gộp mọi dòng đang chờ vào một yêu cầu). QLĐT 503 / không kết nối / quá giờ:
thử lại sau 5 s, 15 s, 60 s, rồi mỗi 120 s, tới `E + 48 giờ` thì thôi (`loi: "Hết hạn ghi sang QLĐT"`). 400/404/409: lỗi cố định,
ghi `loi` = lời QLĐT, không thử lại (trừ khi người dạy bấm "Ghi lại"). Kết quả `giu_nguyen/nguoi_da_ghi` → `dongBo: "giu-qldt"`;
`bo_qua` → `dongBo: "loi"`, `loi: "Học sinh không thuộc lớp này trong QLĐT"`; `giu_nguyen` khác → `da-ghi`. Lần chốt lỗi tạm thử lại cùng nhịp (lưu `chot.lanThu/thuLaiLuc`).
Mọi thay đổi trạng thái hàng đợi lưu vào file buổi.

## 15. Bảng trắng

### 15.1 Mô hình

Một bảng mỗi lớp, tỉ lệ cố định **16:9**, toạ độ chuẩn hoá `x, y ∈ [0, 1]` theo khung bảng (máy chủ kẹp vào [0,1], làm tròn 4 chữ số).

```json
Net = { "tu": "gv-…|hv-…", "ma": "a1b2c3d4",          // ma: ^[a-z0-9]{8,24}$, trình duyệt tự sinh mỗi lần đặt bút; khoá = (tu, ma)
        "loai": "but" | "tay" | "chu",                 // tay = tẩy (vẽ destination-out); chu = chữ (tuỳ chọn ở giao diện)
        "mau": "#e53935",                              // một trong BangTrang:Mau
        "co": 4,                                       // 1..80: nét rộng = co/1000 × bề rộng bảng; chữ: cỡ chữ = co/1000 × bề rộng
        "diem": [[0.1234, 0.5], …],                    // chu: đúng 1 điểm (góc trên trái)
        "chu": null | "…" }                            // chỉ loai chu, 1–200 ký tự
Mau mặc định = ["#111111", "#e53935", "#1e88e5", "#43a047", "#fdd835", "#fb8c00", "#8e24aa", "#ffffff"]
```

Học sinh chỉ được `loai: "but"`, `co ≤ 20`. Máy chủ giữ bảng trong bộ nhớ, ghi `du-lieu/bang/{lopId:N}.json` (gộp, tối đa 3 giây một lần,
và ngay khi xoá); khởi động lại thì nạp lại. `phienBan` (int) tăng 1 mỗi thay đổi được nhận. Giới hạn (`BangTrang:*`):
tối đa `NetToiDa` = 3000 nét, `DiemToiDa` = 200 000 điểm cả bảng, `DiemMotNetToiDa` = 5000, `DiemMotLanGuiToiDa` = 300.
Bảng bị xoá khi lớp kết thúc (`ket-thuc` hoặc tự kết thúc).

### 15.2 API

- `GET /api/lop/{id}/bang` (mọi người trong lớp) → `{phienBan, hien, hocSinhVe, net: [Net]}`.
- `POST /api/lop/{id}/bang/net {ma, loai, mau, co, diem, chu?}` → `{phienBan, tuDiem}`. Chưa có `(tu, ma)` → nét mới;
  đã có → **nối thêm** `diem` vào nét đó (`loai/mau/co` phải giống lần đầu, không thì 400). `tuDiem` = chỉ số điểm đầu tiên của lần gửi này.
  Trình duyệt gửi từng đoạn khi đang vẽ (mỗi ≤ 150 ms hoặc ≤ 100 điểm), nên mọi người thấy gần như trực tiếp.
  Lỗi: 400 dữ liệu sai; 403 học sinh khi `!hien || !hocSinhVe` (`Thầy cô chưa cho học sinh vẽ`), khi học sinh đang ở phòng nhóm,
  khi học sinh gửi `tay`/`chu`; 413 vượt giới hạn (`Bảng trắng đã đầy, thầy cô hãy xoá bớt`); 429 > 8 lần / giây / người hoặc > 40 lần / giây / lớp
  (phần của lớp chỉ tính học sinh: học sinh vẽ đông không chặn được nét của người dạy).
  Học sinh: kiểm như mọi API học sinh. Người dạy vẽ được cả khi `hien = false` (học sinh không thấy).
- `POST /api/lop/{id}/bang/hoan-tac` → xoá nét **mới nhất của chính mình** → `{phienBan, ma: string|null}` (tính chung giới hạn 429 với `/bang/net`;
  học sinh hoàn tác được cả khi thầy cô đã tắt "Cho học sinh vẽ").
- `DELETE /api/lop/{id}/bang?chi=hoc-sinh` (người dạy; không có `chi` = xoá hết) → `{phienBan}`.
- `PUT /api/lop/{id}/bang/che-do {hien?: bool, hocSinhVe?: bool}` (người dạy) → `TrangThaiLopDto` (đổi `trangThai.bang`, `PhatTrangThai`).

### 15.3 Dữ liệu `bang` (máy chủ gửi mọi phòng của lớp, mọi người)

```json
TinBang = { "kieu": "them", "phienBan": 12, "net": Net (chỉ phần điểm mới), "tuDiem": 0 }
        | { "kieu": "xoa-net", "phienBan": 13, "tu": "…", "ma": "…" }
        | { "kieu": "xoa-het", "phienBan": 14, "chi": "tat-ca" | "hoc-sinh" }
```

Trình duyệt giữ `phienBanCuoi` (từ `GET /bang` và tin `bang`): tin `phienBan ≤ phienBanCuoi` bỏ; `> phienBanCuoi + 1` → tải lại `GET /bang`
(gộp, ≤ 1 lần / giây); còn lại áp rồi đặt `phienBanCuoi`. `them` với `tuDiem` < số điểm đang có của nét (nét của chính mình đã vẽ sẵn) → bỏ phần trùng.
Không cập nhật `phienBanCuoi` từ phản hồi của POST. Vào lớp / kết nối lại phòng chính (`RoomEvent.Reconnected`, cả trang người
dạy: tải lại cả bảng Điểm danh) → `GET /bang`. Nét của mình vẽ ngay (không đợi máy chủ). POST lỗi 429 / mạng / 5xx → giữ nét,
gửi lại đúng đoạn đó sau 0,3–3 giây (tăng dần, có ngẫu nhiên; tối đa 8 lần); 400/403/413 → bỏ nét, `thongBao` lời lỗi, phần đầu
đã gửi thì tải lại `GET /bang` cho khớp máy chủ. Nét của mình bị xoá (hoàn tác, `xoa-net`, `xoa-het`) mà còn đoạn chưa gửi →
thôi gửi (không để máy chủ tạo lại mẩu nét). Hoàn tác đợi gửi xong các nét đã vẽ (≤ 5 giây) rồi mới gọi `/bang/hoan-tac`.
Người dạy bấm Xoá: chỉ xoá trên máy mình khi `phienBan` trả về đúng bằng `phienBanCuoi + 1` (tin `xoa-het` tới trước thì
thôi, không xoá mất nét vẽ ngay sau lần xoá). Học sinh: thầy cô tắt "Cho học sinh vẽ" mà em còn nét trên bảng → thanh công cụ
chỉ còn nút Hoàn tác (lớp `chi-hoan-tac`).

## 16. Sân khấu và trình chiếu

### 16.1 Thứ tự ưu tiên của sân khấu (phòng chính)

1. `trangThai.trinhChieu` → màn hình của học sinh đó (`trinh-chieu`).
2. Màn hình của người dạy (nguồn `screen_share`) — nhiều người dạy cùng chia sẻ thì lấy track được phát **sau cùng** (theo thứ tự sự kiện thấy được) (`man-hinh-gv`).
3. `trangThai.bang.hien` → bảng trắng (`bang`).
4. Camera người dạy (người đang nói trong số người dạy, không có thì người dạy đầu tiên có cam) (`cam-gv`).
5. Chữ chờ (`cho`).

Phần tử sân khấu có `data-noi-dung` = mã trong ngoặc. Phòng nhóm: giữ như bản 2 (lưới cam), không hiện bảng / trình chiếu.

### 16.2 Trình chiếu màn hình học sinh

- `POST /api/lop/{id}/trinh-chieu {danhTinh}` (người dạy) → `TrangThaiLopDto`. 409 `Học sinh này chưa chia sẻ màn hình ở lớp chính`
  khi em không ở phòng chính (đang chia nhóm có em) hoặc `ListParticipants` phòng chính không có em với track `SCREEN_SHARE`.
  Thay người đang trình chiếu (chỉ một người). `DELETE /api/lop/{id}/trinh-chieu` → bỏ.
- Máy chủ tự bỏ `trinhChieu` khi: bắt đầu chia nhóm, em không còn ở phòng chính hoặc hết track màn hình (bước 3 của `DongHoLop`, **hai lần quét liền nhau**
  để không bỏ nhầm lúc em kết nối lại),
  bị mời ra, lớp kết thúc.
- Trình duyệt học sinh được trình chiếu: thêm track màn hình vào quyền cho mọi người (mục 6), hiện dải "📽 Màn hình của bạn đang được
  chiếu cho cả lớp". Học sinh khác: `setSubscribed(true)` đúng track `screen_share` của em đó, bỏ khi hết trình chiếu.
  Cam, mic, màn hình của học sinh khác vẫn như bản 2. Không có tin dữ liệu riêng: mọi thứ theo metadata.

## 17. Tự ghi hình

Hàm thuần `CanTuGhi(...)` → bật egress khi **tất cả** đúng: có buổi hiện tại; `S ≤ t < D`; buổi chưa `ketThucLuc`; phòng chính
có ít nhất một người dạy (`gv-…` trong `ListParticipants`); đang không ghi và không đang bắt đầu ghi; người dạy chưa tự dừng trong
buổi này (`gvDaDung`); `soLanTuGhi < 3`; lần bật lỗi gần nhất cách ≥ 60 giây.
Bật: dùng chung đường bật ghi của `POST /ghi-hinh` (tách thành `DieuPhoiLop.BatDauGhi(l, tuDong)`), đặt `ghiTuDong = true`,
`soLanTuGhi++`. Egress tự dừng (không do người dạy) thì lần sau tự bật lại (tới 3 lần).
`DELETE /ghi-hinh` khi có buổi hiện tại, đã tới S **và** đang ghi → `gvDaDung = true` (lưu file buổi); dừng bản ghi thử trước giờ
học không tắt tự ghi. Người dạy vẫn bật tay được (`POST`) bất cứ lúc nào (`ghiTuDong = false`). Kết thúc lớp dừng ghi như bản 2.
Buổi chồng nhau: tự ghi của buổi trước còn chạy khi buổi mới đã tới S → dừng, bật file mới theo buổi mới.
**Máy chủ khởi động lại giữa buổi**: lần đầu cần tới ghi hình của mỗi lớp (tự ghi hoặc `POST /ghi-hinh`) máy chủ hỏi Egress
`ListEgress {room_name: phòng chính, active: true}`; có egress đang chạy thì nhận lại (`egressId`, giờ bắt đầu từ `started_at`,
theo dõi như thường; dừng được bằng `DELETE /ghi-hinh`), thừa thì dừng bớt; không bật egress thứ hai.

## 18. Cấu hình, trạng thái, lưu trữ

### 18.1 Cấu hình (`appsettings.json`; số phút nhận số thập phân để thử)

```json
"LichHoc": { "Bat": true, "MoTruocPhut": 15, "TuKetThucSauPhut": 30, "CanhBaoTruocPhut": 5, "NguongMuonPhut": 0,
             "ChuKyGiay": 15, "GiuLichGiay": 60, "XemTruocNgay": 14, "CheDoThu": false },   // CheDoThu: mục 12.5
"BangTrang": { "NetToiDa": 3000, "DiemToiDa": 200000, "DiemMotNetToiDa": 5000, "DiemMotLanGuiToiDa": 300,
               "Mau": ["#111111", "#e53935", "#1e88e5", "#43a047", "#fdd835", "#fb8c00", "#8e24aa", "#ffffff"] }
```

### 18.2 Trạng thái mới

- `LopDangHoc` thêm: `BuoiQldt? Buoi`, `DateTimeOffset? SapKetThuc`, `bool GhiTuDong`, `(bool Hien, bool HocSinhVe) Bang`,
  `(string DanhTinh, string HoTen)? TrinhChieu`, `BangTrang` (nét + phienBan), và `AnhChup()` trả các trường mới.
- **File buổi** `du-lieu/buoi/{lopId:N}/{buoiId:N}.json` (tạo lần đầu có người vào lớp — học sinh hoặc người dạy — trong buổi,
  hoặc lần đầu tích có phép; ghi thay nguyên file: viết file tạm rồi đổi tên; xoá file > 30 ngày khi khởi động):

```json
{ "phienBanFile": 1, "lopId": "guid", "buoiId": "guid", "batDau": "…+07:00", "ketThuc": "…+07:00", "tuDongLuc": "…+07:00",
  "batDauOnlineLuc": "ISO Z",
  "hocVien": { "<hocVienId:N>": { "vaoLuc": "ISO Z" | null, "coPhepGv": false,
                                  "daGui": null | { "trangThai": "co_mat|tre|co_phep|bo_co_phep", "gioVao": "ISO" | null },
                                  "canGui": true, "dongBo": "cho-ghi|da-ghi|giu-qldt|loi" | null, "loi": null,
                                  "lanThu": 0, "thuLaiLuc": null } },
  "chot": { "canChot": false, "chotLuc": null, "loi": null, "lanThu": 0, "thuLaiLuc": null },
  "daCanhBao": false,
  "ghiHinh": { "gvDaDung": false, "soLanTuGhi": 0, "loiCuoiLuc": null },
  "ketThucLuc": null | "ISO Z",            // người dạy bấm kết thúc / tự kết thúc; người dạy /vao lại trong cửa sổ → null
  "gvCoMatLuc": null | "ISO Z" }           // lần đầu thấy người dạy ở phòng của lớp từ S (cần để tự chốt, mục 12.4)
```

- `batDau` / `ketThuc` / `tuDongLuc` chép từ QLĐT mỗi khi buổi đổi giờ (mục 12.1), không cố định từ lúc tạo file.
  Ghi file: mỗi lần lưu chụp trạng thái dưới khoá của buổi kèm số thứ tự tăng dần; bản chụp cũ hơn bản đã ghi thì bỏ
  (hai lần lưu chen nhau không đè bản mới bằng bản cũ, "lưu trước rồi mới gửi" giữ đúng).
- Dấu "đã kết thúc" của lớp (học sinh 410 ở mọi API học sinh): có buổi → tới D của buổi (tự kết thúc: thêm 2 phút), nhưng không
  quá lúc mở M của buổi khác chưa hết của lớp (buổi chiều cùng ngày, buổi chồng nhau vào được ngay); không có buổi → 6 giờ như bản 2,
  **(12.5)** nhưng không quá M của buổi chưa hết của lớp.

- Khởi động: nạp mọi file buổi có `tuDongLuc` trong 48 giờ gần đây; dòng `canGui` / `chot.canChot` đưa lại vào hàng đợi; buổi đã qua D
  mà chưa chốt thì chốt ở chu kỳ đầu. `/vao` của học sinh: file buổi hiện tại có `ketThucLuc` → 410 (thay cho dấu trong bộ nhớ bản 2).

### 18.3 QldtClient

Thêm vào `IQldtClient`: `LichCuaLopAsync(Guid lopId, DateTimeOffset tu, DateTimeOffset den, ct)` → `List<BuoiQldt>`;
`DiemDanhBuoiAsync(Guid buoiId, ct)` → `DiemDanhBuoiQldt`; `GhiDiemDanhOnlineAsync(Guid buoiId, YeuCauDiemDanhOnline, ct)` →
`KetQuaDiemDanhOnline` (record đọc đúng JSON mục 13 bằng `QldtClient.Json`). Lỗi như bản 2 (`QldtException`, 400/404/409 giữ lời).

## 19. Giao diện (người làm C)

Không `innerHTML`; dựng bằng `taoTheTag`/`thayCon`. Cam của mình vẫn lật gương; màn hình, bảng, cam người khác không lật.
`chung.js`: `api()` gắn thêm `loi.duLieu = dl` (để đọc `lich` của 423); thêm `lechGio` (= `Date.parse(lich.bayGio) − Date.now()`)
và hàm đếm ngược `demNguocToi(iso)` → `"mm:ss"` / `"h:mm:ss"`.

### 19.1 Phòng chờ / khoá lớp

- Học sinh (`#buoc-cho`): khởi động gọi `GET /lich`. Thêm khối `#khoa-lop` gồm `#buoi-nhan` ("Buổi học: {nhan}"), `#khoa-chu`
  (= `lich.loi`), `#dem-mo` ("Lớp mở sau 12:34", chỉ khi `chua-mo`). Vẫn bật cam / chia sẻ màn hình được trong lúc chờ;
  `#nut-vao` khoá với chữ "Lớp chưa mở" khi `moCua ∉ {mo, tat}`. Tới `moLuc` (theo `lechGio`) hoặc mỗi 60 giây → gọi lại `/lich`;
  mở → bật nút, `thongBao('Lớp đã mở, bạn vào được rồi')`. `/vao` trả 423 → hiện lại khối khoá từ `loi.duLieu.lich`.
- Người dạy (`#dang-tai`): `/vao` 423 → hiện `#khoa-lop` như trên (thay "Đang vào lớp…"), tới giờ **tự gọi `/vao` lại** và vào lớp.
  `/vao` lỗi tạm (mạng = status 0, 5xx: QLĐT / LiveKit chưa trả lời) → hiện lỗi kèm "Đang thử vào lại…" và thử lại sau 8 giây;
  401 / 403 / 404 thì dừng.
  `quan-tri` không bao giờ nhận 423; `moCua ≠ mo` thì thanh trên hiện `#tt-mo` "Ngoài giờ học (quản trị)".
- Trang "Lớp của tôi": mỗi lớp gọi `GET /lich` (song song) và hiện một dòng nhỏ `.buoi`: `mo` → "Đang học · {nhan}";
  `chua-mo` → "Buổi tới: {nhan}"; còn lại → `loi`. Lỗi thì bỏ dòng.

### 19.2 Giờ học, trạng thái (khối trái của thanh dưới, mục 8.1)

- Cả hai trang: `#tt-buoi` = "Buổi học: {trangThai.buoi.nhan}" (ẩn khi `buoi` null). Người dạy thêm `#tt-mo`: trước S
  "Còn {mm:ss} tới giờ học"; S–E "Đang học"; sau E "Hết giờ · tự kết thúc lúc {HH:mm tuDongLuc}".
- `trangThai.sapKetThuc` → dải `#bao-sap-ket-thuc` cả hai trang: "Lớp sẽ tự kết thúc lúc {HH:mm} (còn {mm:ss})".
- `ket-thuc {tuDong:true}` → "Lớp học đã kết thúc (hết giờ học)". Học sinh: `#tt-trinh-chieu` "📽 Đang trình chiếu: {hoTen}" khi có.
- Học sinh gọi `POST /da-vao` sau `ketNoi` thành công (cả sau chuyển phòng); lỗi bỏ qua.

### 19.3 Bảng Điểm danh (người dạy)

- `.tab-ben` thêm nút `data-ben="diem-danh"` → `#ben-diem-danh`: `#dd-buoi` (nhan hoặc "Không có buổi học trong QLĐT lúc này nên không
  điểm danh."), `#dd-tom-tat` ("Có mặt 10 · Muộn 2 · Chưa vào 3 · Có phép 1 · Vắng 0"), `#dd-ds` (`ol`), nút `#dd-ghi-lai`
  "Ghi lại sang QLĐT" (hiện khi có dòng `loi`/`cho-ghi`) → `POST /diem-danh/dong-bo`.
- Mỗi dòng `li[data-danh-tinh][data-trang-thai]`: tên; nhãn trạng thái "Chưa vào" / "Có mặt 19:28" / "Muộn 7 phút (19:37)" /
  "Có phép" (+ " (QLĐT)" khi `coPhep = "qldt"`) / "Vắng"; ô `input.co-phep[type=checkbox]` "Có phép" chỉ khi chưa vào
  (`chua-vao`/`vang`/`co-phep`), tắt khi `coPhep = "qldt"` hoặc `dongBo = "giu-qldt"`; biểu tượng đồng bộ `.dong-bo` với `title`:
  ✓ "Đã ghi QLĐT", ⏳ "Đang ghi", ⚠ `loi`, 🔒 "QLĐT đã có: {qldt.trangThai} – {qldt.ghiChu}".
- Tải `GET /diem-danh` khi vào lớp và khi mở tab; gộp tin `diem-danh` theo `danhTinh`. Thẻ học sinh ở lưới thêm nhãn nhỏ "Muộn 7'" khi muộn.

### 19.4 Bảng trắng

- `canvas` trong khung 16:9 (đặt giữa, viền), nền trắng là lớp `div` dưới canvas (tẩy = `destination-out` làm lộ nền).
  Kích thước điểm ảnh = kích thước CSS × `devicePixelRatio`; đổi cỡ thì vẽ lại toàn bộ từ danh sách nét. `touch-action: none`, pointer events.
  Bỏ điểm cách điểm trước < 0,002; nét vẽ `lineCap/lineJoin = round`.
- Người dạy: nút `#nut-bang` "🧑‍🏫 Bảng trắng" ở thanh công cụ (bật/tắt `hien`). Thanh công cụ bảng `#thanh-bang`: Bút, Tẩy, (Chữ – tuỳ chọn),
  8 màu, cỡ (2, 4, 8, 16; tẩy 20, 40, 80), Hoàn tác, "Xoá nét học sinh", "Xoá hết" (hỏi lại), công tắc `#cho-hs-ve` "Cho học sinh vẽ".
  (C đã làm: nút `button[data-loai=but|tay|chu]`, `button.o-mau[data-mau]`, `button.co[data-co]`, `.hoan-tac`, `.xoa-hs`, `.xoa-het`; Chữ hỏi bằng `prompt()`, cỡ chữ 24/36/56.)
- Học sinh: khi `hien && hocSinhVe` và đang ở phòng chính, hiện thanh nhỏ `#thanh-bang-hs` (dưới `#khung-chinh`, cùng lớp nút như trên): Bút, màu, cỡ (2, 4, 8, 16), Hoàn tác; không thì bảng chỉ xem.

### 19.5 Sân khấu

- Học sinh: `#khung-chinh` là sân khấu (thứ tự mục 16.1, `data-noi-dung`), dải bên `.hai-o` giữ `#o-cam-gv` (ẩn khi cam người dạy
  đang ở sân khấu) và `#cam-minh` ("Bạn"). Học sinh đang được trình chiếu thấy màn hình của mình trên sân khấu (không lật);
  dải "📽 Màn hình của bạn đang được chiếu cho cả lớp" là `#dang-duoc-chieu`.
- Người dạy: thêm `<section id="san-khau" data-noi-dung>` phía trên `#luoi` (cùng cột), chỉ hiện khi đang đứng ở tab "Lớp chính" và
  nội dung là `trinh-chieu` / `man-hinh-gv` (kể cả màn hình của chính mình: xem trước track của mình) / `bang`. Dòng chú thích
  `#chu-san-khau`: "Bạn đang chia sẻ màn hình" / "Đang trình chiếu màn hình của {hoTen}" + nút `#dung-trinh-chieu` "⏹ Dừng trình chiếu".
  Người dạy nhận màn hình học sinh đang trình chiếu ở chất lượng HIGH (thêm vào `chonNhan`).
- Thẻ học sinh ở phòng chính đang chia sẻ màn hình có nút "📽 Trình chiếu" (đang trình chiếu: "⏹ Dừng trình chiếu").
- (bản 7) Video sân khấu luôn hiện **trọn** (`object-fit: contain`; lưới của `#khung-chinh` / `#noi-san-khau` / `#noi-xem` là một ô
  `minmax(0, 1fr)` để kích thước gốc của video không kéo ô to hơn khung rồi bị cắt đáy). Nút **⛶** (`#toan-man-hs` nổi góc phải
  sân khấu học sinh khi đang có video; `#toan-man-san-khau` ở dòng chú thích sân khấu người dạy) và bấm đúp vào video → Fullscreen API.
  Sân khấu người dạy hết video (dừng chia sẻ / dừng trình chiếu) lúc đang toàn màn hình → tự `exitFullscreen()` (e2e 26b).
- (bản 7) Phần tử `<video>` của một track được dùng lại (`videoCua`); trình duyệt **tạm dừng** video khi nó bị gỡ khỏi trang và không
  tự phát lại khi gắn lại → trước đây dừng chia sẻ màn hình thì cam người dạy ở học sinh đứng hình. `datCon` / `thayCon` (chung.js)
  gọi `phatLaiVideo()` sau mỗi lần thay nội dung (e2e 26b kiểm tra số khung hình tăng).
- (bản 7) Xem trực tiếp trong thẻ (người dạy): "🖥 Xem" / "📷 Cam" phát video **ngay trong ô ảnh của thẻ** (`.xem-the[data-nguon]`,
  chất lượng HIGH, nút ✕ đóng, ⤢ / bấm video để phóng to bằng `#hop-xem`); bấm lại nút = đóng; xem nhiều thẻ cùng lúc được.
  Học sinh rời lớp (sau 5 giây không ở phòng nào — chuyển phòng nhóm không tính) → tự bỏ xem trong thẻ: vào lại không tự phát (e2e 12).
  "Hiện màn hình cả lớp" (`#hien-man`, menu Thêm): mọi thẻ phát màn hình học sinh ở lớp thấp (học sinh phát màn hình simulcast:
  lớp cao 1,5 Mbps 10 khung/giây + lớp `h360fps3` 640×360 3 khung/giây). Thứ tự trong ô: xem riêng > màn hình cả lớp > cam cả lớp >
  ảnh chụp; bật cả hai "cả lớp" → màn hình to, cam nhỏ ở góc (`.goc-cam`). Tắt / đóng → bỏ nhận, học sinh dừng gửi (dynacast).
- (bản 7) Biểu tượng nút tròn của thanh nổi đặt tuyệt đối giữa nút (`inset: 0; margin: auto`), không phụ thuộc chữ ẩn của nút.

## 20. Kế hoạch thử

### 20.1 QLĐT giả (`tests/qldt-gia/qldt_gia.py`, người làm B)

- Thêm `GV2` `10000000-0000-0000-0000-000000000004` tài khoản `gv2` "Đỗ Văn Thay" (`giao_vien`, không phụ trách lớp nào).
- Phục vụ A1, A2, A3, A4 đúng hình dạng mục 13, **cùng luật ghi** (cổng Python của `QuyetDinh`, kể cả ghi chú chuẩn, `tu_lop_online`,
  `ket_thuc`, 409 theo giờ), đếm số lần "báo vắng" theo học viên.
- Lúc chạy: mỗi lớp online mặc định một buổi bắt đầu sau `--buoi-sau-giay` (mặc định 600) giây, dài `--thoi-luong` (240) phút, nên bộ thử
  bản 2 vẫn vào được (lớp mở) mà không tự ghi hình.
- API chỉ để thử (cùng khoá `X-Tich-Hop-Key`), dưới `/api/v1/_thu`:
  - `POST /buoi {lop_id, buoi:[{bat_dau_sau_giay, thoi_luong?=60, trang_thai?="theo_ke_hoach", giao_vien_thay?: userId, id?}]}`
    → thay toàn bộ buổi của lớp (giờ = bây giờ + giây, giữ giây chính xác) → `{buoi:[BuoiTichHop]}`.
  - `POST /diem-danh {buoi_id, hoc_vien_id, trang_thai, ghi_chu?=""}` → đặt dòng "do người ghi"; `POST /don-bao-nghi {buoi_id, hoc_vien_id, trang_thai}`.
  - `GET /diem-danh?buoi_id=` → `{diem_danh:[DiemDanhTichHop], bao_vang:{hoc_vien_id: so_lan}, so_lan_ghi_online, trang_thai_buoi}`
    (`so_lan_ghi_online` = số yêu cầu A3 có đổi ít nhất một dòng).
  - `POST /loi {duong: "diem-danh-online"|"buoi", so_lan, ma}` → `so_lan` lần gọi tới trả mã `ma`.
  - `POST /dat-lai` → về dữ liệu mặc định.
- `chay.mjs` (người làm C) chạy hoc-online với `--LichHoc:ChuKyGiay=1 --LichHoc:GiuLichGiay=0 --LichHoc:TuKetThucSauPhut=0.5
  --LichHoc:CanhBaoTruocPhut=0.25`, và có hàm khởi động lại máy chủ của bộ thử (cổng 3391, cùng thư mục dữ liệu) cho kịch bản 22.
  (Đã làm) Thêm `--Qldt:GiuBoNhoGiay=3` (kịch bản 28: bỏ dạy thay thấy ngay) và `--BangTrang:NetToiDa=40` (kịch bản 25: thử 413);
  máy chủ build bằng `dotnet build --artifacts-path` (mặc định `/private/tmp/claude-502/v3-e2e`, biến `BUILD`) rồi chạy file dll.

### 20.2 Thử đơn vị (`tests/CodeDream.HocOnline.Tests`, người làm B)

Lịch: chọn buổi hiện tại / buổi tới, bỏ `huy`/`dien_ra=false`, buổi chồng nhau, `ketThucLuc`, từng `moCua` và lời khoá, nhãn ngày (đủ 7 thứ,
qua nửa đêm), giờ +07 khi máy ở múi khác. Điểm danh: phút muộn và ngưỡng, giữ giờ vào sớm nhất, không hạ trạng thái, có phép / bỏ có phép
(trước và sau chốt), nội dung yêu cầu chốt, xử lý `ket_qua` (`giu-qldt`), hàng đợi và thời gian thử lại, lưu → nạp file buổi.
Bảng: kiểm dữ liệu, kẹp toạ độ, màu, quyền học sinh, nối nét, giới hạn 413, tần suất 429, hoàn tác chỉ nét của mình, xoá nét học sinh,
`phienBan`. `CanTuGhi` mọi nhánh. Tên file ghi hình có buổi và `buoiLuc`. `QldtClient` đọc JSON A1–A3, `DocNguoi` đọc `joined_at` (số và chuỗi) và nguồn track.

### 20.3 E2E (`tests/e2e/kich-ban.mjs`, người làm C; chạy sau các kịch bản bản 2, mỗi kịch bản tự đặt buổi qua `/_thu/buoi` và kết thúc lớp)

| # | Kiểm |
| --- | --- |
| 1–15 | Như bản 2, với buổi mặc định (không đổi kết quả) |
| 16 | Khoá lớp: buổi bắt đầu sau `15 phút + 20 giây` → `/vao` 423 cho hs1 và gv1 (`lich.moCua = chua-mo`), phòng chờ hiện `#khoa-chu`, `#dem-mo` đếm ngược, `#nut-vao` khoá; ~20 giây sau gv1 tự vào lớp, nút của hs1 tự mở; admin1 vào được trước giờ với "Ngoài giờ học (quản trị)" |
| 17 | Không có buổi: chỉ có buổi ngày mai (và một buổi `huy` hôm nay) → "Hôm nay lớp không có buổi học. Buổi tiếp theo: {nhan}" ở cả hai trang; buổi hôm nay đã qua D → "Buổi học hôm nay đã kết thúc." |
| 18 | Giờ học: phòng chờ, `#tt-buoi` của học sinh và giáo viên hiện đúng `nhan` tính từ `ngay_gio`/`ket_thuc` QLĐT giả trả về (tự tính thứ, dd/MM, HH:mm giờ +07 trong kịch bản) |
| 19 | Điểm danh vào lớp: buổi bắt đầu 3 phút trước → hs1 vào → QLĐT giả có `tre` "Muộn 3 phút (lớp online)", `gio_vao` gần lúc vào; hs1 thoát, vào lại → giờ vào không đổi, không thêm lần ghi có thay đổi; bảng Điểm danh của gv1 hiện "Muộn 3 phút" và ✓ trong ≤ 3 giây; buổi khác bắt đầu sau 2 phút → hs2 vào → `co_mat` "Có mặt (lớp online)" |
| 20 | Có phép và chốt: hs3 có `co_phep` do người ghi sẵn → dòng "Có phép (QLĐT)" ô khoá; hs2 chưa vào → tích Có phép → QLĐT `co_phep` ngay; bỏ tích → dòng bị xoá; tích lại; một học viên có `co_mat` do người ghi mà không vào → giữ nguyên (🔒); Kết thúc lớp → em chưa vào còn lại thành `vang` "Không vào lớp (lớp online)", báo vắng đúng một lần mỗi em, buổi `da_day`, gửi lại chốt → không báo vắng thêm |
| 21 | Thử lại: QLĐT giả lỗi 503 hai lần ở `diem-danh-online` → dòng ⏳ rồi ✓ sau khi gửi lại; lỗi 409 → ⚠ với lời QLĐT, bấm "Ghi lại sang QLĐT" sau khi hết lỗi → ✓ |
| 22 | Khởi động lại: hs1 vào (đã ghi), QLĐT giả lỗi 503 cho lần ghi của hs2, khởi động lại hoc-online → dòng hs2 được gửi lại, giờ vào của hs1 giữ nguyên; Kết thúc lớp, khởi động lại → hs1 `/vao` vẫn 410 |
| 23 | Tự ghi hình: buổi bắt đầu sau 20 giây, gv1 trong lớp → tới giờ tự ghi (`ghiHinh`, `ghiTuDong`, học sinh thấy "Đang ghi hình"); gv1 dừng → 3 chu kỳ sau không tự bật lại; file tên `buoi-{yyyyMMdd-HHmm}_…mp4` > 100 KB; xoá file thử |
| 23b | Giáo viên vào sau giờ bắt đầu → ghi hình bật trong ≤ 3 giây; Kết thúc lớp → dừng ghi |
| 24 | Tự kết thúc: buổi kết thúc đúng lúc này (`TuKetThucSauPhut = 0.5`) → dải "sắp tự kết thúc" ở cả hai trang (~15 giây), rồi mọi người thấy "Lớp học đã kết thúc (hết giờ học)", điểm danh đã chốt, `/vao` của gv1 → 423 `het-buoi` |
| 25 | Bảng trắng: gv1 bật bảng và vẽ → hs1 (cửa sổ 1280×720) và hs2 (800×600) có điểm ảnh tô màu tại cùng toạ độ chuẩn hoá; hs3 vào sau thấy đủ nét; hs1 POST nét → 403 tới khi bật "Cho học sinh vẽ"; nét của hs1 hiện ở gv1 và hs2; hs1 Hoàn tác chỉ xoá nét của mình; hs1 gửi `tay` → 403; tẩy, Xoá nét học sinh, Xoá hết; chữ có `<img onerror>` hiện thành chữ; gửi quá giới hạn → 413; tắt bảng → sân khấu học sinh về `cam-gv` |
| 26 | Sân khấu: gv1 chia sẻ màn hình → sân khấu hs1 `data-noi-dung = man-hinh-gv` với video `videoWidth > 0`, cam gv1 vẫn ở dải bên; sân khấu gv1 hiện màn hình của mình; bảng đang bật + dừng chia sẻ → `bang`; tắt bảng → `cam-gv` |
| 27 | Trình chiếu: gv1 bấm "Trình chiếu" ở thẻ hs1 → sân khấu hs2 `trinh-chieu` có video màn hình hs1, hs1 thấy dải "đang được chiếu"; hs2 vẫn `not_allowed` với cam hs1 và màn hình hs3; Dừng trình chiếu → màn hình hs1 lại `not_allowed` với hs2; trình chiếu rồi chia nhóm → `trinhChieu` về null; trình chiếu học sinh chưa chia sẻ → 409 |
| 28 | Dạy thay: buổi hôm nay có `giao_vien_thay = gv2` → gv2 thấy lớp ("Lớp của tôi"), vào bằng giao diện giáo viên, học sinh làm theo lệnh của gv2; bỏ dạy thay → gv2 nhận 404 |
| 29 | Không có lỗi trang / console (như kịch bản 15, thêm 423 / 409 / 403 / 413 cố ý) |

QLĐT thật (người làm A): chỉ build với `--artifacts-path /private/tmp/claude-502/v3-design-qldt` (đang chạy thật từ mã nguồn, không khởi
động lại, không đụng DB / `.env`); luật ghi đã được thử qua bản Python ở QLĐT giả, nên giữ `DiemDanhOnline.QuyetDinh` là hàm thuần,
giống hệt bảng ở A3.

## 21. Chia việc (làm song song, chỉ theo tài liệu này)

| Người | Phạm vi | File chính |
| --- | --- | --- |
| **A – QLĐT** | Mục 13 (A1–A5) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs`, `Services/DiemDanhOnline.cs` (mới), `Services/DiemDanhService.cs` (giữ ghi chú, A5), `Infrastructure/TenThaoTac.cs`, `CodeDream.Ui/Components/LopDiemDanhModal.razor`, `qldt/README.md` |
| **B – máy chủ hoc-online** | Mục 6 (v3), 7 (v3), 12, 14, 15.1–15.3 (máy chủ), 16.2 (máy chủ), 17, 18, 20.1, 20.2 | `Program.cs`, `Qldt/QldtClient.cs`, `Lop/*.cs` (mới: `LichHoc.cs`, `DiemDanhLop.cs`, `BangTrang.cs`, `DongHoLop.cs`), `LiveKit/QuanTriPhong.cs`, `appsettings.json`, `tests/qldt-gia/*`, `tests/CodeDream.HocOnline.Tests/*` |
| **C – giao diện + e2e** | Mục 8 (v3), 15.3 (trình duyệt), 16.1, 16.2 (trình duyệt), 19, 20.3 | `wwwroot/*.html`, `*.js`, `*.css`, `tests/e2e/*` |

Chỗ nối: B trả đúng JSON/mã lỗi ở mục 7, 12.3, 14.4, 15.2, 16.2; C chỉ dựa vào các mục đó và `TrangThaiLop` ở mục 6;
B dựa vào JSON QLĐT ở mục 13 (đã có bản giả ở 20.1 để thử trước khi A xong). Đổi hợp đồng thì sửa tài liệu này trước.

## 22. Thư mục lớp (video buổi học + ảnh giáo viên chọn)

Mỗi lớp có một **Thư mục lớp** lâu dài, chia theo buổi: video ghi hình của buổi đó và các ảnh kiểm tra giáo viên bấm
**⭐ Lưu vào thư mục lớp**. Chỉ người dạy (giáo viên, trợ giảng, quản lý, quản trị có lớp này trong danh sách QLĐT) dùng được:
học sinh gọi mọi API dưới đây → **403**; lớp không phải của mình → 404/403 như `/vao` (mục 2). Không cần lớp đang học.
Lỗi trả ProblemDetails `{title}` như mục 7; API thay đổi dữ liệu phải có header `X-Requested-With: hoc-online` (`api()` của `chung.js`).

### 22.1 Lưu trữ

- Ảnh: `du-lieu/thu-muc-lop/{lopId:N}/{khoa}/{ten}.jpg` + file kèm `{ten}.json`
  `{ten, danhTinh, hocVienId, hoTen, loai, chupLuc, luuLuc, luuBoi: {danhTinh, hoTen}}` (giờ UTC `Z`).
  Ảnh được **chép** ra khỏi kho ảnh kiểm tra tạm (`du-lieu/anh/…`, kho này tự xoá ảnh cũ khi quá 500 MB) nên không mất khi kho tạm dọn.
  Thư mục lớp **không tự xoá**; tối đa 2 GB ảnh mỗi lớp (quá → 507 "Thư mục lớp đã đầy, xoá bớt ảnh cũ").
- Buổi QLĐT: thư mục có thêm `buoi.json` `{buoiId, batDau, ketThuc}` (+07:00) để hiện nhãn đủ giờ.
- Video: **không chép, không chuyển** MP4 (file lớn, egress đang ghi vào đó): vẫn nằm ở `ghi-hinh/{thương hiệu}/{lopId:N}/`
  (mục 10), thư mục lớp chỉ **gắn** video vào buổi theo tên file. Xem / tải video vẫn bằng `GET /api/lop/{id}/ghi-hinh/{ten}` (có Range).
- `khoa` (tên nhóm buổi, cũng là tên thư mục con):
  - `buoi-{yyyyMMdd-HHmm}` — giờ bắt đầu buổi QLĐT, giờ VN (trùng tiền tố tên file ghi hình có buổi, mục 10).
  - `ngoai-gio-{yyyyMMdd}` — ngoài buổi học, gom theo **ngày** (giờ VN).

### 22.2 Ảnh thuộc buổi nào

Lấy theo **lúc chụp** ảnh (`chupLuc`, đọc từ tên ảnh `{danhTinh}-{loai}-{yyyyMMdd-HHmmss-fff}.jpg`, UTC), không theo lúc bấm lưu
(lưu sau khi lớp đã kết thúc vẫn vào đúng buổi). Các buổi xét: buổi hiện tại của lớp (trạng thái lớp đang học) và các file buổi
máy chủ còn giữ (`du-lieu/buoi`, 48 giờ gần đây). Ảnh thuộc buổi có `batDau − 30 phút ≤ chupLuc ≤ ketThuc + 30 phút`;
nhiều buổi khớp thì lấy buổi có `batDau` gần `chupLuc` nhất; không buổi nào khớp → `ngoai-gio-{ngày VN của chupLuc}`.
Video: có `buoiLuc` (tên `buoi-…_…mp4`) → `buoi-{yyyyMMdd-HHmm}`; không → `ngoai-gio-{8 số đầu tên file}`. Tên file video
luôn theo giờ VN (mục 10) nên máy chủ web chạy ở múi giờ nào (vd container UTC) cũng gom đúng ngày.
Đọc danh sách cùng khoá với lưu / xoá ảnh; một thư mục buổi biến mất / không đọc được giữa chừng thì bỏ qua (không 500);
xoá ảnh mà không xoá được thư mục buổi rỗng (quyền) vẫn trả 204.

### 22.3 API

- `GET /api/lop/{id}/thu-muc` →
  ```
  { buoi: [ {
      khoa: "buoi-20261124-1930" | "ngoai-gio-20261124",
      loai: "buoi" | "ngoai-gio",
      buoiId: Guid | null,             // chỉ khi biết (buoi.json)
      batDau: ISO +07:00,              // buổi: giờ bắt đầu buổi; ngoài giờ: mục sớm nhất trong ngày
      ketThuc: ISO +07:00 | null,      // buổi có buoi.json, hoặc buổi QLĐT máy chủ còn biết (buổi hiện tại / file buổi 48 giờ) — kể cả buổi chỉ có video
      nhan: "Thứ ba 24/11 · 19:30–21:00" | "Thứ ba 24/11 · 19:30" | "Ngoài giờ 24/11 14:05",
      video: [ { ten, coByte, luc /* UTC Z, lúc file ghi xong lần cuối */, url: "/api/lop/{id}/ghi-hinh/{ten}" } ],   // cũ trước
      anh:   [ { ten, url: "/api/lop/{id}/thu-muc/anh/{ten}", danhTinh, hocVienId: Guid|null, hoTen: string|null,
                 loai: "cam"|"man-hinh", chupLuc, luuLuc, luuBoi: {danhTinh, hoTen} } ]                                  // chụp trước lên trước
  } ] }
  ```
  `buoi` xếp **mới nhất trước** theo `batDau`. Chỉ có nhóm có ít nhất một video hoặc một ảnh. Lớp chưa có gì → `{buoi: []}`.
- `POST /api/lop/{id}/thu-muc/anh {ten}` — `ten` là tên ảnh kiểm tra (trường `ten` của dữ liệu `anh`, mục 6; cũng là phần cuối
  của `GET /api/lop/{id}/anh/{ten}`). Chép ảnh vào thư mục của buổi (mục 22.2). **Idempotent**: ảnh đã lưu rồi → 200 trả bản đã có.
  → `200 {khoa, nhan, daCo: bool, anh: {…như trên}}`. Tên sai dạng → 400; ảnh không còn trong kho tạm → 404; đầy → 507.
- `GET /api/lop/{id}/thu-muc/anh/{ten}` → `image/jpeg` (404 nếu không có).
- `DELETE /api/lop/{id}/thu-muc/anh/{ten}` → `204` (xoá ảnh + file kèm; thư mục buổi rỗng thì xoá luôn); không có → 404.
- `ten` chỉ nhận chữ/số ASCII, `-`, `_`, `.`, đuôi `.jpg`, không `..`, không bắt đầu bằng `.` (`TenFileAnToan`); máy chủ tự tìm
  `khoa` nên đường dẫn người dùng gửi không bao giờ chứa tên thư mục.

### 22.4 Giao diện (trang)

- Người dạy: mục **"Thư mục lớp"** trong menu "⋮ Thêm" của `giao-vien.html`; trang chủ (`index.html`) có link "Thư mục lớp" cho
  mỗi lớp khi người đăng nhập là người dạy. Cả hai mở `thu-muc.html?lop={id}` (trang mới, cần đăng nhập như mọi trang `.html`).
- `thu-muc.html`: danh sách buổi (`nhan`), mỗi buổi: video (`<video controls preload="metadata">` + link tải), lưới ảnh
  (bấm để phóng to; trong khung phóng to: Sao chép ảnh, Tải ảnh, Xoá).
- Khung phóng to ảnh kiểm tra ở `giao-vien.html`: Sao chép ảnh, Tải ảnh, **⭐ Lưu vào thư mục lớp** (`POST …/thu-muc/anh`).

### 22.5 Hiện màn hình cả lớp

Không cần API mới: người dạy được xem mọi track của học sinh (mục 6, "Ai xem được gì"), trình duyệt người dạy tự đăng ký
track `screen_share` của từng học sinh (lớp chất lượng thấp) khi bật và huỷ khi tắt.
