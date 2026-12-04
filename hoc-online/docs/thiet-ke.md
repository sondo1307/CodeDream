# Thiết kế lớp học online (hoc-online) – bản 3: lịch học, điểm danh, bảng trắng, sân khấu

Tài liệu này là **hợp đồng chung** giữa máy chủ (`src/CodeDream.HocOnline`), trang web (`wwwroot`) và QLĐT.
Đổi API thì sửa tài liệu này trước.

Bản 3 giữ nguyên mọi hành vi bản 2, trừ chỗ ghi **(v3)**. Phần mới ở mục 12–21; mục 21 chia việc cho ba người làm song song.

**(v4)** Giám sát AI (giai đoạn 1): mục 23–33 ở cuối tài liệu (sidecar `nhan-dien`, camera phân tích trên trình duyệt,
hợp nhất tín hiệu, cảnh báo cho người dạy, thu dữ liệu có nhãn). Mục 33 chia việc A / B / C.

**(v5)** Giờ vào lớp của giáo viên (gửi QLĐT để quản lý và trừ lương khi vào muộn): mục 34–39 ở cuối tài liệu;
phía QLĐT ở `qldt/docs/tru-luong-gv.md`.

**(v6)** Giám sát AI giai đoạn 2: **mọi mô hình chạy trên trình duyệt học sinh** (MobileCLIP-S0 fp16 + PP-OCRv4, MediaPipe BlazeFace / FaceLandmarker,
bậc theo sức máy), máy chủ không chạy mô hình (bỏ sidecar lúc chạy), ảnh bằng chứng chỉ gửi khi máy chủ xin; **cảnh báo AI vào khung chat, chỉ người dạy
thấy**. Mục 40–51 ở cuối tài liệu; mục 40 liệt kê phần bản 4 bị thay. Mục 51 chia việc A / B / C.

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
  Chat **chỉ dùng trong một buổi**: lưu tạm vào `du-lieu/chat/{lopId}/{yyyy-MM-dd}.jsonl` (khởi động lại máy chủ giữa buổi không mất
  tin, vào lại lớp trong buổi vẫn thấy lịch sử). **Kết thúc lớp** (người dạy bấm hoặc tự kết thúc) → xoá hết chat của lớp (bộ nhớ + thư mục).
  Tin gửi tới sau khi lớp đã kết thúc (chưa mở lại) bị bỏ (`POST /chat` → 410). Buổi không kết thúc đúng cách (máy chủ tắt): lớp không
  đang mở và tin cuối cũ hơn 6 giờ thì không đọc lại và bị xoá (khi đọc và bởi lần dọn mỗi giờ, `KhoChat.DonNgayCu`); buổi học qua nửa
  đêm không mất tin. Tên file theo ngày giờ VN (+07:00).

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
  **(v7)** nút **AI** (bảng nổi ba công tắc giám sát AI, mục 52; chỉ khi `NhanDien:Bat`),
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
- **(v7)** Người dạy: nút tròn **AI** `#nut-ai` (`data-bieu-tuong="ai-chu"`, chữ "AI") đứng ngay trước "⋮ Thêm", trong `div.boc-them.boc-ai.muc-ai`;
  bấm → bảng nổi `#menu-ai` (cùng kiểu, cùng cách đóng với `#menu-them`; bấm ô chọn không đóng) gồm dòng tình trạng `#ai-tinh-trang-nut`
  (cùng chữ với `#ai-tinh-trang`) và ba công tắc `#ai-giam-sat`, `#ai-lam-game`, `#ai-bao-chat` (không còn ở menu Thêm). Nút **xanh** khi lớp đang
  giám sát. Không có `data-tran`: không bao giờ bị dồn vào menu Thêm (thanh hẹp vẫn còn mic, cam, AI, ⋮, Rời lớp). `NhanDien:Bat = false` → gỡ hẳn khỏi DOM.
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

---

# Bản 4 — v4 Giám sát AI (giai đoạn 1)

> **(v6)** Phần lớn luồng của bản 4 đã bị **thay** bởi bản 6 (mục 40–51): sidecar Python không còn chạy lúc học (mục 23, 25.1, 25.2, 25.4, 32.1, 32.3),
> `POST /ai/man-hinh` nhận JSON nhãn thay cho JPEG, camera chạy trong Worker theo bậc và **dấu pitch của 26.2 bị ngược** (sửa ở 41.3).
> Luật 25.3, hợp nhất 27 (trừ chỗ mục 43.3 đổi), cảnh báo / đánh giá / lưu trữ 27.2, 28.2, 29 vẫn dùng. Bảng đối chiếu: mục 40.

Mục tiêu: người dạy biết **học sinh đang học hay đang chơi** mà không phải nhìn từng màn hình. Máy chỉ **gợi ý + đưa bằng chứng**,
**không bao giờ tự phạt** (không tự mời ra, không tự tắt mic, không ghi gì sang QLĐT). Người dạy quyết định, và bấm **Đúng / Sai**
để thu dữ liệu có nhãn cho giai đoạn 2 (tự huấn luyện).

Nguyên tắc riêng tư (học sinh là trẻ vị thành niên):
- **Ảnh không rời máy chủ của trung tâm**: không gọi API AI bên ngoài; mô hình chạy tại chỗ (sidecar Python ở 127.0.0.1, trình duyệt).
- **Camera không gửi hình**: phân tích ngay trên trình duyệt học sinh (MediaPipe), chỉ gửi **tín hiệu gọn** (số lần thấy mặt…).
- Ảnh màn hình chỉ đi qua bộ nhớ để phân loại; **chỉ lưu** ảnh làm bằng chứng của cảnh báo (giữ 7 ngày) và ảnh người dạy đã gắn nhãn
  (giữ tới khi xoá). Chỉ người dạy của lớp và quản trị xem được (như ảnh kiểm tra đột xuất).
- Tắt mặc định: cấu hình chung `NhanDien:Bat` + công tắc từng lớp `giamSat` (mặc định **tắt**). Lớp bật thì học sinh thấy rõ thông báo.
  **(v7: thay)** lớp chưa có cài đặt → `giamSat` **bật** (tự động), mục 52.

## 23. Tổng quan luồng

```
Trình duyệt học sinh                              hoc-online (C#)                         nhan-dien (Python, 127.0.0.1:3350)
 ├─ mỗi 30 s: chụp 1 khung track màn hình  ──POST /ai/man-hinh (JPEG ≤ 1 MB)──▶  chuyển tiếp ──POST /phan-loai──▶ CLIP + OCR + luật
 │   (đang chia sẻ sẵn, rộng 960 px)                                         ◀── {nhan, xacSuat, tuKhoa, doTre} ◀─┘
 ├─ mỗi 2,5 s: MediaPipe trên cam (tại chỗ)       HopNhatAi (mỗi học sinh): dòng thời gian + cảnh báo
 │   mỗi 12 s gửi tín hiệu gọn ──POST /ai/cam──▶      │   ảnh bằng chứng → du-lieu/nhan-dien/bang-chung/
 └─ tab ẩn/hiện (đã có, POST /trang-thai) ──────▶     └─▶ SendData `ai`, `ai-canh-bao` ──▶ người dạy (thẻ + bảng "Cảnh báo AI")
```

## 24. Kết quả thử khả thi (spike, Mac mini Apple M4, 16 GB, CPU, onnxruntime 1.32.0, 4 luồng)

| Hạng mục | Số đo |
| --- | --- |
| CLIP ViT-B/32 fp32 (`vision_model.onnx` 352 MB) | nạp 0,45 s; **14 ms/ảnh** (ảnh đã thu về 224×224); RSS chỉ phần ảnh ≈ 420 MB |
| CLIP ViT-B/32 int8 (`vision_model_quantized.onnx` 89 MB) | 10 ms/ảnh, nhưng **sai** trang YouTube (→ code) — không dùng |
| CLIP ViT-B/16 fp32 | 34 ms/ảnh; trang web học code đúng hơn (0,91) nhưng YouTube sai (→ khac) — để tuỳ chọn, A đánh giá lại |
| MobileCLIP-S0 (Xenova) | phân bố phẳng (~0,17 mọi lớp) với cách nạp đơn giản — bỏ |
| Bộ mã hoá chữ CLIP (`text_model.onnx` 254 MB) | 0,15 s cho 30 câu mô tả; **không giữ trong RAM lúc chạy** (nạp xong không trả bộ nhớ cho hệ điều hành: RSS lên 655 MB) → tính sẵn lúc cài (mục 25.3) |
| OCR RapidOCR 3.10.0 + PP-OCRv4 (det 4,7 MB, rec 10,9 MB) | ảnh rộng 960 px: **90–390 ms/ảnh** (ảnh nhiều chữ chậm hơn); bỏ dấu tiếng Việt và hay dính chữ (`Doanchat`, `Videodexuat1`) → so từ khoá sau khi bỏ dấu + bỏ khoảng trắng |
| Sidecar khi chạy (CLIP ảnh + OCR, arena tắt) | **RSS ≈ 0,9 GB**, khởi động ≈ 3 s; thông lượng ≈ 3 ảnh/s/luồng → 30 học sinh × 1 ảnh/30 s = 1 ảnh/s, dư sức |
| Zero-shot trên 9 ảnh giả (1280×720, chiến lược "ép vuông") | trò chơi canvas 0,99 ✓, khối kiểu Minecraft 0,99 ✓, chat kiểu Messenger 0,95 ✓, VS Code 0,99 ✓, terminal 0,80 ✓, slide 0,51 ✓, tài liệu 0,52 ✓, YouTube 0,58 ✓, web học code → code 0,52 / hoc-code 0,43 (OCR "CodeDream" sửa được) |
| Cách thu ảnh về 224 | **ép vuông (squash)** tốt hơn cắt giữa (cắt giữa làm mất mép: tài liệu → hoc-code, slide → hoc-code) và tốt hơn thêm viền đen |
| MediaPipe tasks-vision 1.2.2 (Chrome không giao diện, CPU, khung 320×240) | nạp 0,16 s; FaceLandmarker 3 ms (không có mặt; có mặt ước +10–20 ms); ObjectDetector EfficientDet-Lite0 int8 **44 ms**; GPU: lần đầu 3,5 s rồi 30 ms → dùng **CPU** |

Kết luận: khả thi trên máy này. Điểm yếu: trang video / mạng xã hội nhận theo hình còn yếu → **từ khoá OCR** là tín hiệu chính
cho `video`, `mang-xa-hoi`; trò chơi nhận theo hình rất tốt. Số trên là 9 ảnh nhanh, **không phải** độ chính xác thật; A phải đo
lại trên bộ đánh giá (mục 31) và báo trung thực.

## 25. Sidecar `nhan-dien` (người làm A)

### 25.1 Thư mục

```
hoc-online/nhan-dien/
  README.md                 cài, chạy, đánh giá
  requirements.txt          ghim phiên bản (mục 25.2)
  cau-hinh.json             câu mô tả từng nhãn, từ khoá OCR, ngưỡng luật (đổi được, không cần sửa mã)
  may_chu.py                máy chủ HTTP (thư viện chuẩn ThreadingHTTPServer, không FastAPI)
  phan_loai.py              CLIP + OCR + luật (hàm thuần `quyet_dinh(xs_clip, chu_ocr, cau_hinh)` để thử)
  tai_mo_hinh.py            tải + kiểm tra sha256 mọi mô hình (idempotent), tính sẵn vector câu mô tả
  test_phan_loai.py         thử luật (unittest, không cần mô hình)
  danh-gia/                 mục 31
  .venv/        (gitignore) virtualenv riêng; KHÔNG dùng site-packages hệ thống
  mo-hinh/      (gitignore) mô hình tải về
```

Chạy: `.venv/bin/python -I may_chu.py --cong 3350 --mo-hinh mo-hinh` (cwd = `nhan-dien/`; `-I` không nạp mã từ thư mục hiện tại).
Chỉ nghe `127.0.0.1` (không có tham số đổi host). Không ghi ảnh ra đĩa, không log nội dung OCR.

### 25.2 Gói và mô hình (nguồn, phiên bản, kích thước)

`requirements.txt` (PyPI, Python ≥ 3.10; máy này 3.13.0):
`onnxruntime==1.32.0`, `numpy==2.5.5`, `pillow==13.0.0`, `tokenizers==0.23.3`, `huggingface_hub==2.4.0`, `rapidocr==3.10.0`
(kéo theo `opencv-python-headless`). Không cài `torch` / `transformers`.

| Tệp trong `mo-hinh/` | Nguồn | Cỡ |
| --- | --- | --- |
| `clip-vit-base-patch32/onnx/vision_model.onnx` | Hugging Face `Xenova/clip-vit-base-patch32`, revision `6b7c523703ae26e39be4b03774966f8571c7f523` | 351 685 709 B |
| `clip-vit-base-patch32/onnx/text_model.onnx` | như trên (chỉ dùng lúc tính vector câu mô tả) | 254 058 553 B |
| `clip-vit-base-patch32/tokenizer.json`, `preprocessor_config.json` | như trên | 2,2 MB |
| `ocr/ch_PP-OCRv4_det_infer.onnx`, `ocr/ch_PP-OCRv4_rec_infer.onnx`, `ocr/ch_ppocr_mobile_v2.0_cls_infer.onnx` | trích từ wheel PyPI `rapidocr_onnxruntime==1.4.4` (`pip download rapidocr_onnxruntime==1.4.4 --no-deps --only-binary=:all: --python-version 3.12`, chỉ giải nén 3 file `.onnx`) | 4 745 517 / 10 857 958 / 585 532 B |
| `nhung-van-ban.json` | tự tính (mục 25.3) | ~ 30 KB |

- **Không** để RapidOCR tự tải mô hình: mặc định của `rapidocr` 3.x tải từ modelscope.cn (không thuộc nguồn được phép). Luôn truyền
  `Det.model_path`, `Rec.model_path`, `Cls.model_path`, `Det.ocr_version = Rec.ocr_version = PP-OCRv4`, `Global.use_cls = False`,
  `EngineConfig.onnxruntime.enable_cpu_mem_arena = False`. Bảng chữ của `rec` nằm trong metadata `character` của file onnx (6623 ký tự).
- `tai_mo_hinh.py` ghi `mo-hinh/kiem-tra.json` `{tep: sha256}` sau lần tải đầu; chạy lại thấy đủ file đúng sha256 thì không tải.
  Thiếu mạng / lỗi tải → thoát mã 2 với lời rõ ràng (codedream.py chỉ cảnh báo, không dừng cài).
- Tuỳ chọn `--clip b16` (Xenova/clip-vit-base-patch16, revision `342fdf2f67aded64d138ff074745fb4a5d2bba5f`) để A so trong đánh giá;
  mặc định **B/32 fp32**. Không dùng bản lượng tử hoá int8 (sai trang video).

### 25.3 Phân loại ảnh

1. Giải JPEG (Pillow), `convert('RGB')`. Ảnh rộng > 1280 px thì thu về 1280 (máy chủ C# đã giới hạn 1 MB). Đọc kích thước trước khi giải:
   cạnh > 4096 px hoặc > 16 triệu điểm ảnh → 415 (`LoiAnh`, chặn "bom giải nén": JPEG ~1 MB 9400×9400 làm RAM tăng ~0,7 GB);
   ảnh rộng hơn 1280 thì `draft('RGB', …)` để libjpeg giải ở tỉ lệ nhỏ (1/2, 1/4…) nhưng vẫn ≥ 1280.
2. **CLIP**: ép vuông 224×224 (bicubic, *không* cắt giữa), chia 255, chuẩn hoá mean `[0.48145466, 0.4578275, 0.40821073]`,
   std `[0.26862954, 0.26130258, 0.27577711]` → `vision_model` → `image_embeds` chuẩn hoá L2. Mỗi nhãn = **trung bình** vector các câu mô tả
   (đã chuẩn hoá) rồi chuẩn hoá lại. `xacSuat = softmax(100 · T·e)`.
   Câu mô tả: tokenizer CLIP, dài 77, đệm bằng id 49407 (`<|endoftext|>`, mô hình lấy vị trí argmax đầu tiên). Vector câu mô tả tính
   lúc cài (`tai_mo_hinh.py`) vào `nhung-van-ban.json` `{moHinh, bam: sha256(cau-hinh.cauMoTa + moHinh), nhan: {nhan: [512 số]}}`;
   khởi động thấy `bam` lệch (vừa sửa câu mô tả) thì chạy `tai_mo_hinh.py --chi-van-ban` trong **tiến trình con** rồi đọc lại
   (để bộ nhớ của mô hình chữ được trả lại).
3. **OCR** (song song với bước 2 không bắt buộc): ảnh rộng tối đa 960 px → danh sách dòng chữ. RapidOCR coi mảng numpy 3 kênh là **BGR**
   (chỉ tự đổi kênh khi nhận ảnh PIL / đường dẫn / bytes) nên đưa vào `ảnh RGB[:, :, ::-1]`. Chuẩn hoá **từng dòng** = chữ thường, bỏ dấu
   (NFD bỏ dấu, `đ→d`), bỏ mọi ký tự không phải `[a-z0-9]` (bỏ khoảng trắng trong dòng). `tuKhoa` = các từ khoá (đã chuẩn hoá cùng cách)
   là chuỗi con của **một** dòng đã chuẩn hoá (không ghép cuối dòng này với đầu dòng sau: "…12 ms" + "Team đỏ" không thành `steam`).
   Chữ giao diện (`giaoDien`, L0) so cùng cách.
   Đếm **từ mã** trên chữ thường có khoảng trắng bằng regex `\b(def|import|return|class|print|include|int|void|public|static|function|const|let|var|elif|console|cout|cin|printf|scanf)\b`.
4. **Luật hợp nhất** (`quyet_dinh`, thứ tự áp dụng, ngưỡng trong `cau-hinh.json`):
   - `CHOI = {game, video, mang-xa-hoi}`, `HOC = {code, hoc-code, tai-lieu}`.
   - **L0 giao diện trung tâm** (A thêm khi đánh giá): ≥ `giaoDienSoTu` (2) chữ giao diện của một trang trung tâm (`cau-hinh.json` → `giaoDien`;
     web học code: debai, bainop, dauvao, mongdoi, trogiang…, chữ thương hiệu tính 1 chữ → `hoc-code`; trang lớp online của học sinh:
     giamsatai, giotay, roilop… → `tai-lieu`) → nhãn đó, bất kể CLIP, `luat: "giao-dien"`. (Trang làm bài có khung chat Robo nên CLIP
     hay gọi là mạng xã hội; chữ này nằm trong trang, không phải tiêu đề tab.)
   - **L1 thương hiệu**: có từ khoá `hoc-code` (`codedream`, `deepcode`, `hoirobo`) và (nhãn CLIP cao nhất ∉ `CHOI` **hoặc** `xacSuat` của nó < `l1ChoiToiDa` 0.6,
     A nới khi đánh giá) → `hoc-code`.
   - **L2 từ khoá chơi**: có từ khoá **mạnh** của nhãn `k ∈ CHOI` (từ trong `tuKhoaYeu` — `danghoatdong`, `nhaptinnhan` — chỉ tính khi có
     thêm một từ mạnh cùng nhãn) và (`k` là nhãn CLIP cao nhất **hoặc** `xacSuat[k] ≥ 0.15`)
     và **không** có bằng chứng code mạnh (`soTuMa ≥ 6` hoặc CLIP `code ≥ 0.6`) → `k` (nhiều `k` thì lấy `xacSuat` lớn nhất).
     (Chặn trường hợp tab "YouTube" trên thanh tab trình duyệt khi đang viết code.) Bỏ hẳn L2 khi thấy dù chỉ **1** chữ giao diện trang lớp
     online (`giaoDien.tai-lieu`): khung chat của lớp có tin nhắn của bạn khác ("chơi Liên Quân không?").
     (Bản trước cho qua cả khi nhãn CLIP cao nhất là `khac` với `xacSuat[k]` bất kỳ và nâng lên 0,9: màn hình nền có biểu tượng Zalo / Roblox,
     trang có "Bài viết liên quan" thành cảnh báo chơi — đã bỏ.)
   - **L3 code theo chữ**: `soTuMa ≥ 6` và nhãn CLIP cao nhất ∉ `CHOI` → `code`.
   - **L4 CLIP**: còn lại lấy nhãn CLIP cao nhất; nếu `xacSuat < 0.40` → `khac` (giữ `clip.nhan` để xem).
   - `doTinCay` = `xacSuat` CLIP của nhãn cuối, **nhưng** nhãn do L0/L1/L3 quyết định thì `max(xacSuat, 0.9)`; L2 thì `max(xacSuat, 0.9)` chỉ khi
     nhãn CLIP cao nhất ∈ `CHOI` (CLIP thấy chơi, từ khoá chỉ rõ loại), còn lại `max(xacSuat, l2DoTinCayChiTuKhoa = 0.5)` — từ khoá một mình
     luôn dưới `NguongChoi` 0,6 nên không góp vào cảnh báo.
   - Nhãn cuối ∈ `CHOI` mà có ≥ 1 chữ giao diện trang lớp online → `doTinCay = min(doTinCay, 0.5)` (trang lớp trong cửa sổ hẹp / chỉ khung chat:
     CLIP hay gọi khung video + chat là mạng xã hội).
   - `luat` ghi luật đã dùng: `"giao-dien" | "thuong-hieu" | "tu-khoa" | "tu-ma" | "clip" | "clip-yeu"`.
5. Từ khoá khởi đầu (`cau-hinh.json`, A bổ sung khi đánh giá; mọi từ đã bỏ dấu + bỏ khoảng trắng):
   - `game`: roblox, minecraft, freefire, lienquanmobile, garenalienquan, arenaofvalor, pubg, fortnite, genshin, valorant, leagueoflegends, amongus, steampowered, epicgames, garena, poki, friv, y8com, krunker, agario, slitherio, subwaysurfers, gamevui
     (bỏ `lienquan` — "Bài viết liên quan", "Tìm kiếm liên quan" — và `steam` — "khoá học STEAM")
   - `video`: youtube, tiktok, netflix, luotxem, fptplay, vieon, twitch, bilibili, phimmoi, motphim, animevietsub
   - `mang-xa-hoi`: facebook, messenger, zalo, instagram, discord, telegram, doanchat, danghoatdong*, nhaptinnhan*, threadsnet
     (* = `tuKhoaYeu`; bỏ `threads` — "Python threads")
   - `code`: visualstudiocode, vscode, pycharm, thonny, codeblocks, devc, replit, terminal, powershell, scratchmit (Scratch là lập trình)
   - `hoc-code`: codedream, deepcode, hoirobo
6. Câu mô tả khởi đầu (tiếng Anh, CLIP hiểu tiếng Anh; A chỉnh khi đánh giá — bản dùng thật là `nhan-dien/cau-hinh.json`, thêm 2–4 câu mỗi nhãn):
   - `code`: "a screenshot of a code editor with source code", "a screenshot of Visual Studio Code with a program", "a screenshot of a terminal window with command line text", "a screenshot of programming code with syntax highlighting", "a screenshot of the Scratch block programming editor"
   - `hoc-code`: "a screenshot of an online coding exercise website with a problem description and a code box", "a screenshot of a programming lesson web page with a run button"
   - `tai-lieu`: "a screenshot of a document with paragraphs of text", "a screenshot of a presentation slide", "a screenshot of a web page with an article to read", "a screenshot of a video call meeting"
   - `game`: "a screenshot of a video game", "a screenshot of a computer game with a character and score", "a screenshot of Minecraft", "a screenshot of Roblox gameplay", "a screenshot of a mobile game"
   - `video`: "a screenshot of YouTube watching a video", "a screenshot of a video player playing a movie", "a screenshot of TikTok videos", "a still frame from a movie or cartoon"
   - `mang-xa-hoi`: "a screenshot of a chat app with message bubbles", "a screenshot of Facebook news feed", "a screenshot of Messenger conversation", "a screenshot of a social media website"
   - `khac`: "a screenshot of a computer desktop", "a screenshot of a file explorer window", "a screenshot of a settings window"

### 25.4 API HTTP của sidecar (JSON UTF-8, camelCase, chỉ 127.0.0.1)

- `GET /suc-khoe` → `200 {sanSang: true, phienBan: "1", moHinh: {clip: "Xenova/clip-vit-base-patch32@6b7c523", ocr: "PP-OCRv4"}, nhan: ["code","hoc-code","tai-lieu","game","video","mang-xa-hoi","khac"], dangXuLy: 0}`.
  Đang nạp mô hình → `503 {sanSang: false, loi: "Đang nạp mô hình"}`.
- `POST /phan-loai?ocr=1` (thân `image/jpeg`, ≤ 2 MB; `ocr=0` bỏ OCR) →
  ```json
  { "nhan": "game", "doTinCay": 0.93, "luat": "tu-khoa",
    "xacSuat": { "code": 0.01, "hoc-code": 0.00, "tai-lieu": 0.02, "game": 0.93, "video": 0.03, "mang-xa-hoi": 0.01, "khac": 0.00 },
    "clip": { "nhan": "game", "doTinCay": 0.93 },
    "ocr": { "tuKhoa": ["roblox"], "soDong": 7, "soTuMa": 0 },        // không trả nguyên văn chữ đọc được
    "doTre": { "clipMs": 14, "ocrMs": 180, "tongMs": 210 },
    "kichThuoc": [960, 540] }
  ```
  `xacSuat` là của CLIP (đủ 7 nhãn, tổng 1). Lỗi: không phải JPEG / giải không được → 415; quá cỡ → 413; chưa sẵn sàng → 503;
  quá tải (≥ 4 yêu cầu đang chờ) → 429. Xử lý tối đa 2 ảnh cùng lúc (semaphore), mỗi ảnh một luồng.
- Không có API nào khác; không xác thực (chỉ nghe 127.0.0.1).

## 26. Camera trên trình duyệt (người làm C)

### 26.1 Thư viện và mô hình (tải bằng script vào thư mục gitignore, phục vụ dưới `/lib/` như livekit-client)

| Tệp (dưới `wwwroot/lib/mediapipe-tasks-vision-1.2.2/`) | Nguồn | Cỡ |
| --- | --- | --- |
| `vision_bundle.mjs` | npm `@mediapipe/tasks-vision@1.2.2` (`https://registry.npmjs.org/@mediapipe/tasks-vision/-/tasks-vision-1.2.2.tgz`, integrity `sha512-Z7BikxnTvlKgc3d/Nw+LV6B0xyAACxYeAHHUu/xUhm1SV7jlExa9M37beiF/wZFoy0H+cs1PlIT2Z4km02UEHQ==`) | 156 062 B |
| `wasm/vision_wasm_internal.js`, `wasm/vision_wasm_internal.wasm` | như trên | 334 128 / 14 603 354 B |
| `face_landmarker.task` | `https://storage.googleapis.com/mediapipe-models/face_landmarker/face_landmarker/float16/1/face_landmarker.task` (sha256 `64184e229b263107bc2b804c6625db1341ff2bb731874b0bcc2fe6544e0bc9ff`) | 3 758 596 B |
| `efficientdet_lite0.tflite` | `https://storage.googleapis.com/mediapipe-models/object_detector/efficientdet_lite0/int8/1/efficientdet_lite0.tflite` (sha256 `0720bf247bd76e6594ea28fa9c6f7c5242be774818997dbbeffc4da460c723bb`) | 4 602 795 B |

- 1.2.2 (03/11/2026) chứ không phải 1.2.3 (11/11/2026, còn quá mới). wasm 14,6 MB nên **không** đưa vào git: cả thư mục gitignore,
  `tai_mo_hinh.py --trinh-duyet <wwwroot/lib>` tải (kiểm integrity / sha256). Thiếu thư mục → trang học sinh bỏ qua phân tích camera
  (báo `tat: "thieu-thu-vien"`), không lỗi.
- B thêm kiểu MIME cho static files: `.mjs` → `text/javascript`, `.task` / `.tflite` → `application/octet-stream` (`.wasm` đã có).
  `/lib/` đã không cần đăng nhập và được giữ đệm lâu (tên thư mục có phiên bản).
- Nạp lười bằng `import('/lib/mediapipe-tasks-vision-1.2.2/vision_bundle.mjs')` từ `hoc-vien.js` (script thường), chỉ khi lớp bật giám sát.
  `FilesetResolver.forVisionTasks('/lib/mediapipe-tasks-vision-1.2.2/wasm')`; `delegate: 'CPU'`; `runningMode: 'VIDEO'`.
  (C) Wasm in dòng `INFO: Created TensorFlow Lite XNNPACK delegate for CPU.` bằng `console.error`: `giam-sat-ai.js` chuyển đúng các dòng bắt đầu `INFO: `
  sang `console.info` (cài trước khi nạp wasm) để e2e không thấy lỗi console giả. Thư mục thư viện có `.gitignore` riêng (`*`) để không lỡ đưa vào git.

### 26.2 Lấy mẫu

- `FaceLandmarker`: `numFaces: 3`, `outputFacialTransformationMatrixes: true`, `outputFaceBlendshapes: true`.
  `ObjectDetector`: `scoreThreshold: 0.45`, `categoryAllowlist: ['cell phone']`, `maxResults: 2`.
- Mỗi `MauCamGiay` (2,5 s): lấy một khung của `camTrack` bằng `ImageCapture.grabFrame()` (chạy cả khi tab ẩn — học sinh làm bài ở
  cửa sổ khác là bình thường), dự phòng `<video>` ẩn như `chupKhung`; thu về **vừa trong** 320×240, giữ tỉ lệ (cam 16:9 → 320×180; ép méo làm sai góc đầu) trên `OffscreenCanvas` (không lật).
  Mặt: mỗi lần; điện thoại: **cách một lần** (5 s) để nhẹ máy.
- Một mẫu cho các cờ:
  - `coMat` = ≥ 1 mặt; `nhieuMat` = ≥ 2 mặt.
  - Góc đầu: ma trận 4×4 `facialTransformationMatrixes[i].data` (theo cột) của mặt lớn nhất; R = phần quay 3×3, `R[r][c] = data[c*4 + r]`;
    `yaw = asin(-R[2][0])`, `pitch = atan2(R[2][1], R[2][2])` (đổi ra độ). `nhinNgoai` = `|yaw| > nguongYawDo` (35)
    hoặc `pitch < -nguongCuiDo` (cúi sâu hơn mức nhìn bàn phím) hoặc `pitch > nguongNgangDo` (ngửa). Dấu của `pitch` theo MediaPipe:
    C kiểm bằng cách cúi / ngửa đầu thật một lần, sửa dấu nếu ngược và ghi vào README; e2e không kiểm góc.
  - `nhamMat` = `eyeBlinkLeft > 0.6` và `eyeBlinkRight > 0.6` (blendshapes).
  - `dienThoai` = có phát hiện `cell phone` (chỉ ở mẫu có chạy bộ phát hiện).
- Đo thời gian suy luận mỗi mẫu (`performance.now()`). **Tự tắt** khi trung vị 5 mẫu gần nhất > `CamToiDaMs` (300 ms) hoặc lỗi 3 lần liên tiếp:
  dừng vòng lặp, `close()` hai bộ dò, báo `tat: "cham"` / `"loi"` ở lần gửi kế; không bật lại trong lượt vào lớp đó. (C) Bỏ 2 mẫu đầu (khởi động wasm) khi xét chậm;
  sau khi tắt vẫn gửi `/ai/cam` mỗi chu kỳ với `soMau: 0` và `tat`; `msTrungVi` = 0 khi cửa sổ không có mẫu; cửa sổ dài hơn 60 s (tab bị bóp giờ) thì `tu` = `den − 59 s`.
- Mỗi `ChuKyCamGiay` (12 s) gửi `POST /ai/cam` (mục 28.1) bản tóm tắt cửa sổ vừa qua; gửi lỗi thì bỏ (không dồn).
- Không bao giờ gửi ảnh camera trong luồng AI. (Ảnh kiểm tra đột xuất là tính năng cũ, giữ nguyên.)

## 27. Hợp nhất tín hiệu và cảnh báo (máy chủ, người làm B)

### 27.1 Trạng thái từng học sinh

`trangThai` ∈ `hoc` (xanh) · `khong-ro` (vàng) · `choi` (đỏ) · `vang-mat` (xám). Tính lại mỗi khi có tín hiệu mới (ảnh màn hình,
tín hiệu cam, tab, vào/ra phòng) và mỗi giây bằng vòng nền riêng của `DieuPhoiAi` (để hết hạn tín hiệu cũ; *quyết định B*: không dùng chu kỳ
`DongHoLop` vì `LichHoc:ChuKyGiay` 15 s quá thưa cho ngưỡng vài giây của bộ thử; `DangTrongPhong` vẫn do `DongHoLop` / `/da-vao` cập nhật). Ưu tiên từ trên xuống:

1. `vang-mat`: học sinh không ở phòng nào của lớp (`DangTrongPhong` không có) **hoặc** không có tín hiệu nào (ảnh / cam) trong `MatTinHieuGiay` (90 s)
   **hoặc** camera báo không thấy mặt liên tục ≥ `VangMatGiay` (60 s).
2. `choi`: ảnh màn hình **còn hiệu lực** (≤ 2 × `ChuKyManHinhGiay` tuổi) có `nhan ∈ CHOI` (bỏ `game` nếu lớp `lamGame`) và `doTinCay ≥ NguongChoi` (0,6).
3. `hoc`: ảnh màn hình còn hiệu lực có `nhan ∈ HOC` (và `game` khi lớp `lamGame`), **và** camera (nếu đang phân tích) không báo nhìn ra ngoài
   ≥ `NhinNgoaiGiay` / không nhắm mắt ≥ `NhamMatGiay` / không có điện thoại trong cửa sổ cuối.
4. `khong-ro`: còn lại (nhãn `khac`, độ tin cậy thấp, AI chưa sẵn sàng, chưa có ảnh, camera báo nhìn ngoài / điện thoại nhưng màn hình là học…).

"Liên tục ≥ N giây" tính bằng nối các cửa sổ cam: cửa sổ có `soMau ≥ 2` và tỉ lệ cờ ≥ 0,8 (`coMat`: tỉ lệ **không** mặt ≥ 0,8) thì kéo dài
mốc `tu` của cờ đó; cửa sổ không đạt thì xoá mốc; cửa sổ `soMau < 2` (máy chậm / tab bị bóp giờ) giữ nguyên mốc, không kéo dài, không xoá.
Camera `tat ≠ null` → bỏ mọi luật camera (trạng thái chỉ theo màn hình + tab).

**Dòng thời gian** `doan`: mỗi học sinh danh sách `{tu, den, trangThai}` (UTC Z), nối đoạn liền nhau cùng trạng thái; giữ **giờ học hiện tại**
(xoá khi kết thúc lớp, khi `/vao` của người dạy mở lại lớp đã kết thúc), tối đa 500 đoạn (bỏ đoạn cũ nhất). Chỉ trong bộ nhớ; khởi động lại thì mất
(cảnh báo vẫn còn trên đĩa).

### 27.2 Cảnh báo

| `loai` | Điều kiện | `lyDo` (ví dụ) | Ảnh bằng chứng |
| --- | --- | --- | --- |
| `man-hinh-choi` | `NguongChoiLienTiep` (2) ảnh màn hình **liên tiếp** cùng thuộc `CHOI` (không nhất thiết cùng nhãn; bỏ `game` khi `lamGame`), mỗi ảnh `doTinCay ≥ NguongChoi` | "Màn hình: trò chơi (roblox) — 2 lần liên tiếp, khoảng 1 phút" | ảnh cuối |
| `khong-thay-mat` | không thấy mặt liên tục ≥ `VangMatGiay` (60) | "Không thấy mặt trước camera 1 phút" | ảnh màn hình gần nhất (≤ 60 s) nếu có |
| `nhin-ngoai` | nhìn ra ngoài liên tục ≥ `NhinNgoaiGiay` (60) | "Nhìn ra chỗ khác hơn 1 phút" | như trên |
| `nham-mat` | nhắm mắt liên tục ≥ `NhamMatGiay` (30) | "Nhắm mắt hơn 30 giây" | như trên |
| `dien-thoai` | ≥ `DienThoaiSoLan` (3) mẫu có điện thoại trong `DienThoaiCuaSoGiay` (120) | "Có điện thoại trong tay (3 lần trong 2 phút)" | như trên |
| `tab-an` | tab lớp học ẩn liên tục ≥ `TabAnGiay` (60) **và** ảnh màn hình còn hiệu lực gần nhất **không** thuộc `HOC` (không có ảnh còn hiệu lực cũng tính, **trừ** khi sidecar chưa sẵn sàng: lúc đó không báo `tab-an` — học sinh làm bài ở cửa sổ khác là bình thường) | "Rời trang lớp học hơn 1 phút, màn hình: khác" | như trên |

- Mỗi `(học sinh, loai)` không báo lại trong `ChanLapPhut` (5) khi điều kiện **vẫn còn**; điều kiện hết rồi xuất hiện lại sau ≥ 1 chu kỳ thì báo mới
  (vẫn tôn trọng `ChanLapPhut`).
- Lớp tắt giám sát / không có tín hiệu → không tạo cảnh báo. Không tự làm gì với học sinh.
- `nhan` tiếng Việt cho `lyDo`: code "viết code", hoc-code "web học code", tai-lieu "tài liệu", game "trò chơi", video "xem video",
  mang-xa-hoi "mạng xã hội / chat", khac "khác". Có `tuKhoa` thì thêm trong ngoặc (tối đa 2 từ).

```json
CanhBaoAi = { "id": "20261125-143012-123-a1b2c3", "luc": "ISO Z", "lopId": "guid", "danhTinh": "hv-…", "hoTen": "…",
              "loai": "man-hinh-choi", "lyDo": "…", "nhan": "game" | null, "doTinCay": 0.93 | null, "tuKhoa": ["roblox"],
              "anh": "20261125-143012-123-a1b2c3.jpg" | null,                        // GET /ai/anh/{anh}
              "danhGia": null | { "dung": true, "nhanDung": "game" | null, "luc": "ISO Z", "boi": {"danhTinh", "hoTen"} },
              "luat": "tu-khoa" | null }   // (B thêm) luật sidecar của ảnh, để ghi manifest; dung = true thì nhanDung = null
```

`id` = `{yyyyMMdd-HHmmss-fff UTC}-{6 hex ngẫu nhiên}`, cũng là tên ảnh (`TenFileAnToan`).

## 28. API hoc-online (B; quyền như mục 7: đăng nhập, lớp của mình, CSRF cho API đổi dữ liệu)

Toàn cục `NhanDien:Bat = false` → mọi API dưới đây trừ `GET /ai/cau-hinh` và `GET /ai` trả **404** "Tính năng giám sát AI đang tắt.";
`GET /ai/cau-hinh` trả `{bat: false}`, `GET /ai` trả `{bat: false}`.

### 28.1 Học sinh (bị mời ra → 403, lớp vừa kết thúc → 410, như mục 7)

- `GET /api/lop/{id}/ai/cau-hinh` → `{bat, chuKyManHinhGiay, rongAnh, chatLuongAnh, mauCamGiay, chuKyCamGiay, camToiDaMs, nguongYawDo, nguongCuiDo, nguongNgangDo}`.
  `bat` = toàn cục bật **và** lớp `giamSat`. Gọi được cả khi lớp đang khoá (phòng chờ cần để hiện thông báo); *B*: không trả 410,
  chỉ 403 khi đang bị mời ra (lớp có trạng thái), người dạy gọi cũng được.
- `POST /api/lop/{id}/ai/man-hinh?tab=an|hien` (thân `image/jpeg`, ≤ 1 MB, phải bắt đầu `FF D8 FF`) →
  `200 {xuLy: "da-phan-loai" | "ai-chua-san-sang" | "bo-qua"}` (không trả nhãn cho học sinh).
  409 "Lớp không bật giám sát AI" khi lớp tắt; 411 / 413 / 415 như `/anh`; 429 khi gửi sớm hơn `0.5 × ChuKyManHinhGiay` so với ảnh trước —
  kiểm **trước khi đọc thân** (giữ chỗ; đọc thân lỗi 413 / 415 thì trả chỗ), bộ đệm cấp theo `Content-Length` đã kiểm (thân dài hơn → 413).
  Trong lúc chờ sidecar mà người dạy tắt giám sát (trạng thái AI của lớp bị thay để xoá ảnh) → bỏ khung, trả `bo-qua`, không ghi ảnh / dòng
  thời gian vào trạng thái mới; cảnh báo cũng chỉ lưu khi lớp còn giám sát và trạng thái AI chưa bị thay.
  Máy chủ gọi sidecar (hết giờ `HetGioGiay` = 10 s); sidecar lỗi / hết giờ → `ai-chua-san-sang`, đánh dấu sidecar chưa sẵn sàng tới lần kiểm sức khoẻ sau
  (*B*: trong lúc đó không gọi sidecar, trả ngay `ai-chua-san-sang`; ảnh vẫn tính là tín hiệu). `bo-qua` = sidecar trả 429 (quá tải) / 413 / 415.
  Ảnh giữ trong bộ nhớ (ảnh gần nhất mỗi học sinh, ≤ 1 MB, bỏ khi rời lớp / kết thúc lớp) để làm bằng chứng; chỉ ghi đĩa khi có cảnh báo.
- `POST /api/lop/{id}/ai/cam` `{tu, den, soMau, coMat, nhieuMat, nhinNgoai, nhamMat, soMauDienThoai, dienThoai, msTrungVi, tat}` →
  `200 {}`. `tu`/`den` ISO, `den − tu ≤ 60 s`; các số là **số mẫu** (0 ≤ x ≤ soMau ≤ 60; `dienThoai ≤ soMauDienThoai`); `tat`: `null | "cham" | "loi" | "thieu-thu-vien" | "khong-cam"`.
  Sai → 400; lớp tắt → 409; nhanh hơn 3 s/lần → 429 (*B*: `min(3 s, 0.5 × ChuKyCamGiay)` để bộ thử với chu kỳ 3 s không bị 429 vì lệch giờ).
  Mốc `tu`/`den` chỉ dùng lấy độ dài cửa sổ; máy chủ quy cửa sổ về giờ của mình (kết thúc lúc nhận) để không phụ thuộc đồng hồ máy học sinh.
- Tab: `POST /trang-thai {tab}` (đã có) cũng ghi vào trạng thái AI (`tabAnTu`).

### 28.2 Người dạy

- `GET /api/lop/{id}/ai` →
  ```json
  { "bat": true, "sanSang": true, "lop": { "giamSat": true, "lamGame": false },
    "hocVien": [ DongAi ], "canhBao": [ CanhBaoAi ] }   // cảnh báo của lớp trong 24 giờ gần nhất, mới trước, tối đa 200
  DongAi = { "danhTinh": "hv-…", "trangThai": "hoc|khong-ro|choi|vang-mat", "tu": "ISO Z",
             "manHinh": null | { "nhan", "doTinCay", "tuKhoa": [], "luc" },
             "cam": null | { "luc", "coMat": bool, "nhieuMat": bool, "nhinNgoai": bool, "nhamMat": bool, "dienThoai": bool, "tat": null|"cham"|… },
                                                     // cửa sổ cuối: coMat/nhinNgoai/nhamMat = ≥ nửa số mẫu; nhieuMat/dienThoai = ≥ 1 mẫu
             "tabAn": bool, "doan": [ { "tu", "den", "trangThai" } ] }
  ```
- `PUT /api/lop/{id}/ai/cai-dat {giamSat?: bool, lamGame?: bool}` → `{giamSat, lamGame, canhBao?}`; thiếu cả hai → 400. Lưu `du-lieu/nhan-dien/lop/{lopId:N}.json`
  `{giamSat, lamGame, doiLuc, nguoiDoi}`; cập nhật `TrangThaiLop.ai` (metadata mọi phòng). Tắt `giamSat` → xoá ảnh trong bộ nhớ + dòng thời gian của lớp.
  Phát metadata lỗi (LiveKit) → vẫn 200, thêm `canhBao: "Đã lưu cài đặt nhưng chưa báo được tới học sinh trong lớp; máy chủ sẽ tự gửi lại."`
  (giao diện người dạy hiện thông báo); lớp được đánh dấu và chu kỳ nền 1 s của `DieuPhoiAi` phát lại tới khi được.
- `POST /api/lop/{id}/ai/canh-bao/{canhBaoId}/danh-gia {dung: bool, nhanDung?: string}` → `CanhBaoAi` (đã có `danhGia`).
  `nhanDung` ∈ 7 nhãn hoặc `"hoc"` (học, không rõ loại; `dung = false` mà thiếu / sai `nhanDung` → 400); `dung = true` thì bỏ qua `nhanDung` và dùng `nhan` của cảnh báo
  (cảnh báo không có `nhan`, vd `khong-thay-mat`, thì nhãn là `loai`). Đánh giá lại được (ghi đè, ghi thêm dòng manifest).
  Không có cảnh báo → 404; cảnh báo không có ảnh vẫn lưu đánh giá (không có mẫu ảnh).
- `GET /api/lop/{id}/ai/anh/{ten}` → `image/jpeg` (ảnh bằng chứng; `ChiNguoiDay()`; 404 khi không có / đã hết hạn). Học sinh → 403.

### 28.3 Dữ liệu gửi người dạy (SendData, như mục 6) và `TrangThaiLop`

| topic | tới | nội dung |
| --- | --- | --- |
| `ai` | người dạy | `{hocVien: [DongAi]}` — các dòng vừa đổi (đổi `trangThai`, ảnh màn hình mới, cửa sổ cam mới, tab); gộp tối đa 1 tin / 2 s / lớp; *B*: `doan` trong tin chỉ gồm đoạn kết thúc trong 30 phút gần nhất, tối đa 10 dòng / tin (nhiều hơn thì tách tin) để tin nhỏ; `GET /ai` trả đủ |
| `ai-canh-bao` | người dạy | `CanhBaoAi` mới (hoặc vừa được đánh giá — để các người dạy khác cùng thấy) |
| `ai-san-sang` | người dạy | `{sanSang: bool}` khi sức khoẻ sidecar đổi |

`TrangThaiLop` thêm (cuối record, mục 6): `"ai": { "giamSat": false, "lamGame": false }` (toàn cục tắt → luôn `giamSat: false`).
Học sinh dùng trường này để bật / tắt vòng lấy mẫu và hiện thông báo.

## 29. Lưu trữ, giữ hạn, cấu hình

```
du-lieu/nhan-dien/
  lop/{lopId:N}.json                               cài đặt lớp (giamSat, lamGame)
  canh-bao/{lopId:N}/{yyyy-MM-dd}.jsonl            CanhBaoAi, mỗi dòng một bản (đánh giá = dòng mới cùng id; đọc thì lấy dòng sau cùng)
  bang-chung/{lopId:N}/{id}.jpg                    ảnh bằng chứng
  nhan/{nhan}/{lopId:N}-{id}.jpg                   mẫu có nhãn (chép từ bằng chứng lúc đánh giá; đánh giá lại khác nhãn thì chuyển file)
  nhan/manifest.jsonl                              {tep, nhan, nhanAi, doTinCay, luat, tuKhoa, dung, loai, lopId, danhTinh, luc, danhGiaLuc, boi}
                                                   (tep = "{nhan}/{lopId:N}-{id}.jpg" | null khi cảnh báo không có ảnh; boi = danhTinh người dạy)
```

- Dọn (dịch vụ chạy nền mới `DonDepNhanDien`, lúc khởi động + mỗi giờ): xoá `bang-chung` và `canh-bao/*.jsonl` cũ hơn `GiuBangChungNgay` (7).
  `nhan/` **không tự xoá** (dữ liệu huấn luyện; xoá tay). Mỗi lớp tối đa `BangChungToiDaMb` (300) MB bằng chứng, quá thì xoá cũ nhất.
- `manifest.jsonl` không chứa họ tên (chỉ `danhTinh`); `hoTen` chỉ nằm trong file cảnh báo (hết hạn 7 ngày).
- (Tích hợp) Mọi `*.jsonl` ghi UTF-8 **không BOM** (bản đầu ghi BOM ở dòng đầu file mới → `json.loads` / `JSON.parse` từng dòng hỏng).
- Cấu hình `appsettings.json`:

```json
"NhanDien": {
  "Bat": true,                         // tắt hẳn tính năng (mọi API 404, giao diện ẩn)
  "DiaChi": "http://127.0.0.1:3350",   // sidecar; codedream.py đặt NhanDien__DiaChi theo thương hiệu
  "HetGioGiay": 10, "KiemSucKhoeGiay": 30,
  "ChuKyManHinhGiay": 30, "RongAnh": 960, "ChatLuongAnh": 0.7,
  "MauCamGiay": 2.5, "ChuKyCamGiay": 12, "CamToiDaMs": 300,
  "NguongYawDo": 35, "NguongCuiDo": 35, "NguongNgangDo": 30,
  "NguongChoi": 0.6, "NguongChoiLienTiep": 2,
  "VangMatGiay": 60, "NhinNgoaiGiay": 60, "NhamMatGiay": 30, "DienThoaiSoLan": 3, "DienThoaiCuaSoGiay": 120,
  "TabAnGiay": 60, "MatTinHieuGiay": 90, "ChanLapPhut": 5,
  "GiuBangChungNgay": 7, "BangChungToiDaMb": 300
}
```

  Giây / phút nhận số thập phân (bộ thử đặt nhỏ). Sidecar có `cau-hinh.json` riêng (câu mô tả, từ khoá, ngưỡng luật mục 25.3).

## 30. Giao diện (người làm C; không `innerHTML`, dựng bằng `taoTheTag`)

### 30.1 Học sinh (`hoc-vien.html`, `hoc-vien.js`)

- Phòng chờ: `#bao-ai` (trong `#buoc-cho`, dưới `#ban-la`), hiện khi `GET /ai/cau-hinh` → `bat`:
  **"Lớp có bật giám sát AI (camera và màn hình)"** + dòng nhỏ "Máy của trung tâm xem ảnh màn hình mỗi 30 giây để biết bạn đang học hay
  đang chơi; camera chỉ được phân tích ngay trên máy bạn, không gửi hình. Thầy cô là người xem và quyết định."
- Trong lớp: dải `#dai-ai` (`bao-dai`, như `#bao-sap-ket-thuc`) cùng chữ đậm ở trên, hiện khi `tt.ai.giamSat`; nút ✕ thu nhỏ thành chấm
  `#cham-ai` ở khối trái thanh dưới (title = chữ thông báo) — không ẩn hẳn được.
- `tt.ai.giamSat` bật (metadata hoặc `/vao`) và đang ở `lop` → gọi `/ai/cau-hinh`, chạy:
  - vòng **màn hình**: mỗi `chuKyManHinhGiay` (lệch ngẫu nhiên lần đầu 0–chu kỳ để cả lớp không gửi cùng lúc): `chupKhung(manTrack, rongAnh)`
    (hàm có sẵn; thêm tham số chất lượng, mặc định 0,72 như cũ, ở đây `chatLuongAnh`) → `POST /ai/man-hinh?tab=` (fetch như `guiMotAnh`). Lỗi bỏ qua; 409 → dừng vòng
    (C: cả 403 / 404 / 410; vòng camera cũng vậy với `/ai/cam`; vòng chạy lại khi metadata bật lại `giamSat`).
    `GET /ai/cau-hinh` lỗi tạm (mạng, 5xx, 401 thoáng qua) → không bỏ cuộc: thử lại sau 10 s, 20 s rồi mỗi 30 s tới khi được (dừng thì huỷ);
    403 / 404 / 410 hoặc `bat: false` → thôi.
  - vòng **camera** (mục 26). Tắt `giamSat` / rời lớp / kết thúc → dừng cả hai, `close()` bộ dò.
- Chuyển phòng (nhóm) không dừng vòng.

### 30.2 Người dạy (`giao-vien.html`, `giao-vien.js`)

- `GET /ai` khi vào lớp; `bat: false` → **gỡ hẳn** mọi phần AI dưới đây khỏi trang (C: để `#ai-giam-sat` không còn trong DOM); `GET /ai` lỗi → giữ ẩn (mặc định `hidden`). Kết quả `GET /ai` trả về sau khi `giamSat` / `lamGame` đã đổi (metadata hoặc PUT của chính mình) bị bỏ (đếm lượt tải), để không ghi đè trạng thái mới.
- Menu "⋮ Thêm" **(v7: chuyển sang bảng nút AI `#menu-ai`, mục 52)**: `<label class="muc-chon"><input type="checkbox" id="ai-giam-sat"> Giám sát AI</label>` và
  `<label class="muc-chon"><input type="checkbox" id="ai-lam-game"> Lớp học làm game (không báo trò chơi)</label>` → `PUT /ai/cai-dat`
  (bật lần đầu trong phiên: hỏi lại bằng `confirm` "Học sinh sẽ thấy thông báo lớp đang được giám sát AI. Bật?").
- Thẻ học sinh (`veThe`): khi `giamSat`, thêm
  - huy hiệu `span.ai-nhan[data-trang-thai]`: "Đang học" / "Không rõ" / "Có thể đang chơi" / "Vắng mặt"; `title` = chi tiết
    ("Màn hình: trò chơi (roblox) 93% · 14:30:12; Camera: thấy mặt, không điện thoại").
  - dải `div.ai-dai` (cao 6 px, rộng hết thẻ) gồm `span[data-trang-thai]` rộng theo tỉ lệ thời gian của 30 phút gần nhất (đoạn cũ hơn bị cắt);
    màu: `hoc` xanh, `khong-ro` vàng, `choi` đỏ, `vang-mat` xám. `title` mỗi đoạn "14:20–14:31 · Đang học".
  - Thẻ `choi` thêm lớp `ai-choi` (viền đỏ nhạt). Không thay đổi thứ tự thẻ.
- Bảng bên: nút tab `button[data-ben="ai"]` "Cảnh báo AI" + `#ai-chua-xem` (`dem-tin`, số cảnh báo chưa mở tab), thanh dưới góc phải
  `#nut-ben-ai` (`data-mo-ben="ai"`, `data-bieu-tuong="ai"`). Phần `<section id="ben-ai" class="ben-ai" hidden>`:
  - `#ai-tinh-trang`: "Giám sát AI đang tắt" / "AI chưa sẵn sàng (máy nhận diện chưa chạy)" khi `sanSang = false` / "Đang giám sát · {n} học sinh".
  - `ol#ai-ds`: mỗi `li.ai-canh-bao[data-id][data-loai]`: ảnh thu nhỏ `img.ai-anh` (`src = /api/lop/{id}/ai/anh/{anh}`, bấm → phóng to trong `#hop-xem`
    như ảnh kiểm tra), `b` họ tên, `span.ai-ly-do`, `time` (HH:mm:ss), nút `button.ai-dung` "Đúng", `button.ai-sai` "Sai" → hiện
    `select.ai-nhan-dung` (Học / Viết code / Web học code / Tài liệu / Trò chơi / Xem video / Mạng xã hội / Khác) + `button.ai-luu` "Lưu";
    đã đánh giá → `span.ai-da-danh-gia` "✓ Đúng" / "✗ Sai → {nhãn}" (bấm để sửa).
  - Tin `ai-canh-bao` thêm lên đầu danh sách (cùng `id` thì thay), ghi một dòng vào Nhật ký, và tăng `#ai-chua-xem` khi tab đang đóng.
  - Tin `ai` cập nhật thẻ; `ai-san-sang` cập nhật `#ai-tinh-trang`.

## 31. Đánh giá (`nhan-dien/danh-gia/`, người làm A)

- `tao-mau.mjs` (Node + `playwright-core` của `tests/e2e/node_modules`, Chrome hệ thống): dựng HTML giả tại chỗ, chụp 1280×720 và 1920×1080,
  JPEG q 0.7 rộng 960 → `danh-gia/mau/{nhan}/{ten}.jpg` (gitignore). (6.1: chụp ở độ phân giải thật, JPEG q95; đánh giá trình duyệt thu về 960
  bằng đúng `createImageBitmap` của trang học sinh — mục 41.1.) Tối thiểu 8 mẫu / nhãn, đa dạng (sáng / tối, có / không thanh tab trình duyệt):
  - `code`: editor kiểu VS Code (Python, C++, JS), terminal, editor Scratch giả (khối màu); `hoc-code`: trang web học code thật nếu
    `http://localhost:3100` trả lời (chỉ **đọc**: trang chủ, danh sách khoá học, một bài; không đăng nhập, không gửi form) + bản giả có "CodeDream";
  - `tai-lieu`: tài liệu, slide, bài báo, trang họp video; `game`: canvas 2D (platformer), khối kiểu Minecraft, WebGL đơn giản, trang game có chữ
    "Roblox"/"Free Fire"/"Liên Quân"; `video`: trình phát giả kiểu YouTube / TikTok dọc / khung phim toàn màn hình;
    `mang-xa-hoi`: Messenger / Zalo / Facebook giả; `khac`: desktop, cửa sổ thư mục, cài đặt.
  - Mẫu "bẫy" cho độ chính xác: editor đang mở file có chữ `minecraft`, thanh tab trình duyệt có tab "YouTube" khi đang ở web học code,
    tài liệu nói về Facebook. Các mẫu này phải **không** thành nhãn chơi.
  - Tên `kt-*` = bộ kiểm tra viết sau khi đã chỉnh câu mô tả / luật trên phần còn lại (không chỉnh theo nó); `danh_gia.py` báo riêng hai phần
    (`boPhatTrien`, `boKiemTra`) để số không lạc quan (A thêm, vẫn chung thư mục `mau/{nhan}/`).
  - Trang lớp online của học sinh (`hoc-vien.html`): luật L0 cho trang này (`giaoDien.tai-lieu`) được rút ra từ 2 ảnh `kt-*`. Đợt sửa sau
    thêm biến thể vào bộ phát triển (`lop-hoc-vien*`, cửa sổ hẹp, chat có tên trò chơi) và ảnh `kt-lop-hoc-vien-*` mới (chỉ khung chat,
    nút không chữ, cửa sổ hẹp); `danh_gia.py --khong-l0-lop` đo lại khi bỏ luật này. Bẫy thêm: màn hình nền có biểu tượng Zalo / Roblox /
    Garena, bài báo có "Bài viết liên quan", trang kết quả Google ("Tìm kiếm liên quan"), trang khoá học STEAM.
- `danh_gia.py` (`.venv/bin/python -I`): gọi `phan_loai` trực tiếp (không qua HTTP) → in và ghi `danh-gia/ket-qua/{thời điểm}.json` (gitignore):
  độ chính xác tổng, **precision / recall từng nhãn**, ma trận nhầm lẫn, trung vị / p95 độ trễ (CLIP, OCR, tổng), so `--clip b32|b16`, `--khong-ocr`.
- Mục tiêu: **precision ≥ 0,90** cho `game`, `video`, `mang-xa-hoi` trên bộ mẫu (ưu tiên precision hơn recall: thà bỏ sót còn hơn báo oan).
  Không đạt thì báo đúng số, không chỉnh bộ mẫu cho đẹp. Kết quả cuối ghi vào `nhan-dien/README.md` (bảng số, ngày, máy).

## 32. Vận hành (`scripts/codedream.py`, người làm A) và thử

### 32.1 codedream.py

- Thương hiệu thêm `nhan_dien`: CodeDream **3350**, DeepCode **4350** (chỉ 127.0.0.1).
- `cai`: bước mới "Nhận diện AI (giám sát lớp online)" sau bước build: tạo `hoc-online/nhan-dien/.venv` bằng `sys.executable -m venv`
  (Python ≥ 3.10, không thì cảnh báo + bỏ qua), `pip install -r requirements.txt` (chỉ khi `requirements.txt` đổi: lưu sha256 vào
  `.venv/.da-cai`), rồi `.venv/bin/python -I tai_mo_hinh.py --mo-hinh mo-hinh --trinh-duyet <wwwroot/lib>`. Lỗi → `canh_bao`, **không dừng** cài
  (lớp online vẫn chạy, giao diện báo "AI chưa sẵn sàng").
- `chay`: thêm dịch vụ `('nhan-dien', 'Nhận diện AI', th.nhan_dien)` **trước** `online` khi `.venv` + mô hình có đủ và cổng còn trống
  (cổng đang có người giữ → coi như đang chạy sẵn, không bật). Sẵn sàng = `GET /suc-khoe` 200 (chờ tối đa 60 s, quá thì cảnh báo, vẫn tiếp tục).
- Lệnh mới `nhan-dien` (bật riêng ở cửa sổ này, như `online`). `online` (một mình) bật sidecar chạy nền trước khi `exec` web nếu cổng trống
  (log `log/{ma}-nhan-dien.log`), không thì dùng cái đang chạy.
- Web lớp online nhận `NhanDien__DiaChi=http://127.0.0.1:{nhan_dien}`. `kiem-tra` báo tình trạng `.venv`, mô hình, cổng sidecar.
- `.gitignore` thêm: `hoc-online/nhan-dien/.venv/`, `hoc-online/nhan-dien/mo-hinh/`, `hoc-online/nhan-dien/danh-gia/mau/`,
  `hoc-online/nhan-dien/danh-gia/ket-qua/`, `hoc-online/src/CodeDream.HocOnline/wwwroot/lib/mediapipe-tasks-vision-*/`, `__pycache__/`.
- README (gốc + `hoc-online/README.md`): mục "Giám sát AI": bật thế nào, riêng tư, RAM ~0,9 GB mỗi sidecar (hai thương hiệu = hai sidecar;
  DeepCode có thể trỏ `NhanDien:DiaChi` về 3350 để dùng chung), độ chính xác đo được.

### 32.2 Thử đơn vị (B, `tests/CodeDream.HocOnline.Tests`)

`HopNhatAi` là lớp thuần (nhận `TimeProvider`, cấu hình, tín hiệu; trả trạng thái + cảnh báo mới) nên thử không cần sidecar:
thứ tự ưu tiên trạng thái; `lamGame`; `NguongChoi`; 2 ảnh liên tiếp → 1 cảnh báo, 1 ảnh chơi xen ảnh học → không; nối cửa sổ cam
(đạt / không đạt / `soMau < 2`); `tat` bỏ luật camera; điện thoại 3 lần / 120 s; tab ẩn + màn hình học → không báo; `ChanLapPhut`;
mất tín hiệu 90 s → `vang-mat`; nối đoạn `doan`, cắt 500. Kho: lưu / đọc cài đặt lớp, `jsonl` lấy dòng sau cùng, đánh giá chép / chuyển
file mẫu + manifest, dọn theo ngày và theo MB, `TenFileAnToan` cho `ten` ảnh. API: quyền (học sinh 403 với API người dạy và ảnh),
404 khi `Bat=false`, 409 lớp tắt, 413 / 415 / 429, sidecar giả (`HttpMessageHandler` giả) trả 503 / hết giờ → `ai-chua-san-sang`.
Python (A): `test_phan_loai.py` thử L1–L4 với xác suất / chữ OCR giả, chuẩn hoá bỏ dấu (`Liên Quân` → `lienquan`).

### 32.3 Sidecar giả cho e2e (A, `tests/nhan-dien-gia/nhan_dien_gia.py`, thư viện chuẩn)

Cùng API mục 25.4 (`--cong 3398`). Nhãn lấy từ **comment JPEG** (marker `FF FE`, ASCII) dạng `nhan=game;tu=roblox`: kịch bản tạo JPEG nhỏ
bằng canvas rồi chèn đoạn COM (`FF FE`, độ dài 2 byte big-endian gồm cả 2 byte độ dài, rồi chữ) ngay sau `FF D8`. Trả `doTinCay` 0,95,
`xacSuat` 0,95 cho nhãn đó, phần còn lại chia đều; `luat: "gia"`. Không có comment → `khac` 0,5. `POST /_loi {ma: 503 | 0}` bật / tắt
trả lỗi cho cả `/suc-khoe` và `/phan-loai` (thử "AI chưa sẵn sàng").
A thêm (chỉ bản giả, tuỳ chọn): `tin=0.7` trong comment đổi `doTinCay`; `/_loi {treMs}` chờ thêm mỗi ảnh (thử hết giờ); `GET /_thong-ke`
→ `{soAnh, cuoi}` (kiểm máy chủ có chuyển tiếp).
Máy chủ C# **không** được bỏ comment JPEG (chuyển nguyên thân ảnh).

### 32.4 E2E (C, `tests/e2e`)

`chay.mjs` bật sidecar giả ở cổng `CONG_AI` (mặc định **3398**) và hoc-online với `--NhanDien:DiaChi=http://127.0.0.1:3398
--NhanDien:ChuKyManHinhGiay=3 --NhanDien:ChuKyCamGiay=3 --NhanDien:MauCamGiay=1 --NhanDien:VangMatGiay=6 --NhanDien:NhinNgoaiGiay=6
--NhanDien:TabAnGiay=6 --NhanDien:MatTinHieuGiay=15 --NhanDien:ChanLapPhut=0.2 --NhanDien:KiemSucKhoeGiay=2`.
Học sinh gửi ảnh thật từ track màn hình (Chrome tự chọn "Entire screen", nội dung không kiểm soát được), nên kịch bản **chặn** yêu cầu
`/ai/man-hinh` của trang học sinh bằng `page.route` để đếm / kiểm JPEG rồi cho đi tiếp, và **gửi thêm ảnh có kiểm soát** bằng
`page.request.post` (cùng cookie học sinh) với JPEG có comment `nhan=game;tu=roblox`.

| # | Kiểm |
| --- | --- |
| 30 | Mặc định tắt: `tt.ai.giamSat = false`, không có `#bao-ai` / `#dai-ai`, trang học sinh không gọi `/ai/man-hinh`; `POST /ai/man-hinh` tay → 409 **(v7: thay, mục 52.3)** |
| 31 | gv1 bật "Giám sát AI" → hs1 thấy `#dai-ai`; phòng chờ của hs2 (chưa vào) thấy `#bao-ai` sau khi tải lại; trang hs1 gửi `/ai/man-hinh` (JPEG `FF D8 FF`, rộng ≤ 960) ít nhất 2 lần trong 10 s |
| 32 | hs1 gửi 2 ảnh `nhan=game;tu=roblox` cách 3 s → gv1 thấy `li.ai-canh-bao[data-loai=man-hinh-choi]` có ảnh tải được (200 image/jpeg), thẻ hs1 `ai-nhan[data-trang-thai=choi]`, `.ai-dai` có đoạn đỏ; hs1 GET `/ai/anh/{ten}` → 403 |
| 33 | gv1 bấm Đúng → `du-lieu/nhan-dien/nhan/game/` có file + manifest 1 dòng `dung: true`; bấm sửa → Sai, chọn "Viết code" → file chuyển sang `nhan/code/`, manifest thêm dòng |
| 34 | Bật "Lớp học làm game" → 2 ảnh `game` không tạo cảnh báo, trạng thái `hoc`; ảnh `video` vẫn báo |
| 35 | Camera giả của Chrome (không có mặt) và đủ thư viện MediaPipe (`wwwroot/lib/mediapipe-tasks-vision-1.2.2` có; thiếu thì bỏ qua kịch bản, in "BỎ QUA") → trong ≤ 20 s gv1 nhận `khong-thay-mat`, thẻ `vang-mat` |
| 36 | Tín hiệu cam gửi tay (`page.request`) `nhinNgoai = soMau` mỗi 3 s → `nhin-ngoai`; `soMauDienThoai = 2, dienThoai = 2` hai lần → `dien-thoai`; tab ẩn (`/trang-thai {tab:"an"}`) 6 s với ảnh `khac` → `tab-an`, với ảnh `code` → không |
| 37 | Sidecar giả trả 503 → `#ai-tinh-trang` "AI chưa sẵn sàng" trong ≤ 5 s, `/ai/man-hinh` → `ai-chua-san-sang`, không cảnh báo; hết lỗi → "Đang giám sát" |
| 38 | `NhanDien:Bat=false` (khởi động lại máy chủ bộ thử): menu không có `#ai-giam-sat`, `/ai/*` 404, `/ai/cau-hinh` `{bat:false}` |
| 39 | Không lỗi trang / console (thêm 409 / 403 / 404 cố ý ở trên) |

(Tích hợp) Bộ thử chạy được với **sidecar thật** (mặc định khi đã cài `.venv` + mô hình; `AI=gia` ép dùng bản giả, `AI=that` bắt buộc thật):
hs1 chia sẻ một canvas vẽ trang giả (`tests/e2e/man-hinh-gia.mjs`: VS Code / game "Roblox" / YouTube) thay cho "Entire screen" giả của Chrome,
nên ảnh đi trọn đường thật (chupKhung → máy chủ → sidecar); với sidecar giả, kịch bản chèn comment nhãn vào ảnh trên đường đi (`page.route`)
thay vì `page.request.post`. Camera hs1 bị chặn thư viện MediaPipe (`tat: thieu-thu-vien`) để trạng thái chỉ theo màn hình; hs2 dùng camera giả
(không có mặt). Thêm `--NhanDien:CamToiDaMs=3000` (nhiều Chrome trên một máy). Kịch bản "AI chưa sẵn sàng" với sidecar thật tắt hẳn tiến trình rồi bật lại.
Bộ kịch bản thực tế: 30 tắt mặc định (v7: tự bật, người dạy tắt) · 31 bật + thông báo · 32 code → `hoc` · 33 game → cảnh báo + ảnh + học sinh 403 · 34 Đúng / Sai → `nhan/` + manifest ·
35 lớp làm game · 36 không thấy mặt · 37 sidecar ngừng / chạy lại · 37b tắt giám sát · 38 `Bat=false` · 39 lỗi console. Cam tay (`nhin-ngoai`,
`dien-thoai`) và `tab-an` chỉ có thử đơn vị (vòng lấy mẫu thật của trang học sinh gửi đè tín hiệu tay).

Thử tay một lần với sidecar thật (A ghi kết quả vào README): `python3 scripts/codedream.py chay`, bật giám sát, học sinh mở một game web /
YouTube toàn màn hình ~1 phút → có cảnh báo đúng; mở VS Code → không.

## 33. Chia việc v4 (song song, chỉ theo tài liệu này)

| Người | Phạm vi | File chính |
| --- | --- | --- |
| **A – sidecar + đánh giá + vận hành** | Mục 24, 25, 26.1 (tải thư viện / mô hình trình duyệt), 31, 32.1, 32.3, phần Python của 32.2 | `hoc-online/nhan-dien/**`, `hoc-online/tests/nhan-dien-gia/**`, `scripts/codedream.py`, `.gitignore`, `README.md` (gốc), `hoc-online/README.md` (mục Giám sát AI) |
| **B – máy chủ hoc-online + thử đơn vị** | Mục 27, 28, 29, MIME ở 26.1, 32.2 | `src/CodeDream.HocOnline/NhanDien/*.cs` (mới: `NhanDienOptions`, `MayNhanDien` (HttpClient + kiểm sức khoẻ), `HopNhatAi`, `KhoAi`, `NhanDienEndpoints`, `DonDepNhanDien`), móc nhỏ ở `Program.cs`, `Lop/TrangThaiLop.cs` (`ai`), `Lop/LopEndpoints.cs` (`/trang-thai` → tab; kết thúc lớp → xoá trạng thái AI), `DongHoLop` (gọi tính lại mỗi chu kỳ), `appsettings.json`, `tests/CodeDream.HocOnline.Tests/NhanDien*.cs` |
| **C – giao diện + e2e** | Mục 26.2, 30, 32.4 | `wwwroot/hoc-vien.*`, `giao-vien.*`, `app.css`, (mới) `wwwroot/giam-sat-ai.js` (vòng lấy mẫu của học sinh, dùng chung hàm `chupKhung`), `tests/e2e/*` |

Chỗ nối: B trả đúng JSON / mã lỗi mục 28, `TrangThaiLop.ai`, topic mục 28.3; C chỉ dựa vào các mục đó; B gọi sidecar đúng mục 25.4
(thử bằng handler giả, không cần A xong); e2e dùng sidecar giả (32.3) nên không cần mô hình thật. Ai đổi hợp đồng thì sửa tài liệu này trước.

# Bản 5 — Giờ vào lớp của giáo viên (gửi QLĐT để quản lý và trừ lương)

Lớp học online ghi **giờ vào lớp lần đầu của người dạy** trong mỗi buổi QLĐT và gửi sang QLĐT. QLĐT lưu, hiện cho quản lý và
tự sinh khoản trừ lương "vào lớp muộn" theo cấu hình (hợp đồng phía QLĐT: `qldt/docs/tru-luong-gv.md`). Bản 5 giữ nguyên mọi hành vi
bản 2–4 (điểm danh học sinh, `gvCoMatLuc` để tự chốt… không đổi), chỉ thêm phần dưới đây.

## 34. Định nghĩa

- Chỉ khi có **buổi hiện tại** (mục 12.1; `LichHoc:Bat = true`). Chế độ thử ngoài cửa sổ mọi buổi (`trangThai.buoi = null`) → không ghi gì (như 12.5).
- **Người dạy** = danh tính `gv-{userId:N}` (mục 2): `thay-co` và `quan-tri`. Ghi **mọi** người dạy vào phòng; QLĐT tự quyết ai là người dạy
  của buổi (`vai_tro`) và ai bị trừ lương — hoc-online không lọc theo `nguoiDay`.
- **Giờ vào** của một người trong buổi B = lần đầu máy chủ thấy người đó ở **bất kỳ phòng nào của lớp** khi B là buổi hiện tại, lấy
  `joined_at` của LiveKit (`NguoiTrongPhong.VaoLuc`, như học sinh mục 14.2), không có thì giờ máy chủ; sớm hơn lúc mở lớp M thì lấy M
  (`LuatDiemDanh.GioVaoGhiNhan`). Giữ **sớm nhất**, không bao giờ đổi về muộn hơn (thoát ra vào lại không đổi).
- **Lần đầu vào từ giờ kết thúc E trở đi** (giờ vào đã kẹp ≥ E, vd vào chào lớp / xem phòng sau giờ học, hoặc `quan-tri` vào chế độ thử
  sau buổi) → **không ghi** (không tạo dòng `gvVao`, không gửi QLĐT): coi như chưa vào lớp, để vào sau giờ học không bị tính "muộn"
  (trừ lương mức cao nhất) nặng hơn không vào. Đã có dòng (vào trước E) thì vẫn giữ / sửa sớm hơn như thường. QLĐT cũng không trừ lương
  cho giờ vào ≥ E (`qldt/docs/tru-luong-gv.md` §1, §6).
- **Phút muộn** = max(0, ⌊(giờ vào − S) / 1 phút⌋) (`LuatDiemDanh.PhutMuon`); muộn khi ≥ 1. Vào từ M tới trước S = đúng giờ.
  hoc-online tính chỉ để hiện cho người dạy (mục 37); QLĐT tự tính lại theo giờ buổi của nó.

## 35. Ghi nhận (máy chủ)

### 35.1 Lúc nào

1. **`DongHoLop` bước 2** (`QuetPhong`, mỗi `ChuKyGiay`): khi `b ≠ null` và `now ≥ b.M`, mỗi danh tính `gv-…` thấy trong các phòng của lớp
   → `VaoLopGv.GhiVao(lopId, b, userId, n.VaoLuc ?? now)`. (Phần `gvCoMatLuc` giữ nguyên: vẫn chỉ tính từ S.)
2. **`POST /api/lop/{id}/da-vao`** mở cho **người dạy** (bản 3 chỉ học sinh): trang giáo viên gọi một lần sau khi kết nối phòng xong
   (như `hoc-vien.js`). Người dạy: `ListParticipants` phòng chính (người dạy luôn ở phòng chính; không thấy thì xét mọi phòng của lớp),
   thấy danh tính → `GhiVao` với `joined_at`; không thấy → 409 `Bạn chưa vào phòng`. Chung giới hạn 20 lần / 10 giây. Trả:
   ```json
   { "diemDanh": null,
     "gvVaoLop": null | { "vaoLuc": "ISO Z", "phutMuon": 12, "batDau": "…+07:00", "gioBatDau": "19:30" } }
   ```
   `gvVaoLop = null` khi không có buổi hiện tại, khi lần đầu vào từ E trở đi (mục 34), và khi người gọi **không dạy buổi này**: không có
   trong `nguoi_day` của buổi (A1; QLĐT cũ thiếu trường thì `giao_vien_thay ?? giáo viên lớp` + trợ giảng) — vd `quan-tri` / quản lý vào xem,
   giáo viên lớp trong buổi có người dạy thay. Những người này vẫn được ghi giờ vào và gửi QLĐT (QLĐT xếp `vai_tro = khac`, không trừ lương),
   chỉ không nhận thông báo "vào muộn". Học sinh: như cũ, không có trường `gvVaoLop`.

`GhiVao` lần đầu (hoặc sớm hơn) → lưu file buổi **trước**, rồi xếp hàng gửi QLĐT (mục 35.3). `LayHoacTao` file buổi nếu chưa có
(người dạy vào trước học sinh vẫn có file, như mục 18.2).

### 35.2 File buổi (thêm vào mục 18.2, `phienBanFile` giữ 1; file cũ thiếu trường = rỗng)

```json
"gvVao": { "<userId:N>": { "vaoLuc": "ISO Z", "canGui": true, "daGuiGioVao": "ISO Z" | null,
                           "dongBo": "cho-ghi|da-ghi|loi" | null, "loi": null, "lanThu": 0, "thuLaiLuc": null,
                           "phutMuonQldt": null | 12, "vaiTroQldt": null | "nguoi_day|khac" } }
```

C#: `FileBuoi.GvVao: Dictionary<string, GvVaoBuoi>` (`GvVaoBuoi` cạnh `HocVienBuoi` trong `DiemDanhLop.cs`). Mọi thao tác giữ `FileBuoi.Khoa`.

Luật thuần trong `static class LuatVaoLopGv` (file mới `Lop/VaoLopGv.cs`):
- `GhiVao(GvVaoBuoi d, DateTimeOffset luc)` → `true` khi đổi (chưa có hoặc sớm hơn ≥ 1 giây): đặt `vaoLuc`, `canGui = true`, `lanThu = 0`,
  `thuLaiLuc = null`, `dongBo = "cho-ghi"`, `loi = null`.
- `DoiMoc(FileBuoi f, MocBuoi m)` (gọi trong `LuatDiemDanh.DoiMoc` khi S đổi): `vaoLuc < m.M` → bỏ dòng (quét sau ghi lại nếu còn trong phòng);
  còn lại → `canGui = true` (QLĐT tính lại phút muộn theo giờ mới).
- `DungYeuCau(FileBuoi f, now, batBuoc)` → `YeuCauGvVaoLop { items: [{nguoi_dung_id, gio_vao}] }` gộp mọi dòng `canGui` tới hạn
  (`gio_vao` = `vaoLuc` đổi sang `+07:00` bằng `Vn.Gio`), null khi không có gì.
- `ApKetQua` / `ApLoi`: như điểm danh (mục 14.5).

### 35.3 Hàng đợi gửi QLĐT (A6)

Dùng chung nhịp với hàng đợi điểm danh (mục 14.5), **yêu cầu riêng**: mỗi buổi tối đa một yêu cầu A6 đang bay (khoá riêng, không chặn A3).
- Thành công: mỗi dòng đã gửi `canGui = false`, `daGuiGioVao = gio_vao`, `dongBo = "da-ghi"` (kết quả `da_ghi` / `giu_nguyen`),
  `phutMuonQldt`, `vaiTroQldt` theo trả về; `bo_qua` → `dongBo = "loi"`, `loi = "QLĐT không có người dùng này"` (không thử lại).
  Dòng có `vaoLuc` đổi trong lúc yêu cầu đang bay thì giữ `canGui = true` (so `daGuiGioVao` với `vaoLuc`).
- QLĐT 503 / không kết nối / hết giờ chờ: thử lại sau 5 s, 15 s, 60 s, rồi mỗi 120 s (`LuatDiemDanh.ThuLaiSau`), tới `E + 48 giờ` thì thôi
  (`loi = "Hết hạn ghi sang QLĐT"`, `canGui = false`).
- QLĐT kiểm **cả yêu cầu**: một dòng sai → 400 cho mọi dòng. Yêu cầu nhiều dòng bị 400 → **gửi lại từng dòng** (`VaoLopGv.Gui`) để dòng đúng
  vẫn được ghi, chỉ dòng sai nhận lỗi.
- 400 do kiểm giờ (`LuatVaoLopGv.LoiGioCoTheHet`: lời có "ngoài khoảng giờ" — QLĐT vừa đổi giờ buổi mà lịch ở đây chưa đồng bộ — hoặc
  "ở tương lai" — lệch đồng hồ): **lỗi tạm**, thử lại theo lịch lùi như 503 (tới `E + 48 giờ`).
- 404 / 409 / 400 khác: lỗi cố định, ghi `loi` = lời QLĐT, `canGui = false`, không thử lại.
- Gửi: ngay sau `GhiVao` (không đợi; lỗi thì để chu kỳ sau), và `DongHoLop` bước 7 (hàng đợi) xét cả `gvVao`. Khởi động: file buổi nạp lại
  (mục 18.2) → dòng `canGui` vào hàng đợi (an toàn khi khởi động lại; QLĐT giữ giờ sớm nhất nên gửi lại không hại).
- Không gửi gì cho buổi không có file. Không phụ thuộc chốt điểm danh: gửi được cả khi buổi đã chốt / đã kết thúc (tới `E + 48 giờ`).
- Ghi log `Information` mỗi lần gửi thành công (lớp, buổi, số dòng) và `Warning` khi lỗi.

### 35.4 QldtClient

`IQldtClient.GhiGvVaoLopAsync(Guid buoiId, YeuCauGvVaoLop yc, CancellationToken ct)` → `KetQuaGvVaoLop`:
```csharp
public sealed record MucGvVaoLop(Guid NguoiDungId, DateTimeOffset GioVao);
public sealed record YeuCauGvVaoLop(List<MucGvVaoLop> Items);
public sealed record KhoanTruQldt(decimal SoTien, string TrangThai);
public sealed record KetQuaMucGvVaoLop(Guid NguoiDungId, string KetQua, string? LyDo, DateTimeOffset? GioVao, int? PhutMuon,
    string? VaiTro, KhoanTruQldt? KhoanTru);
public sealed record KetQuaGvVaoLop(Guid BuoiId, List<KetQuaMucGvVaoLop> KetQua);
```
`POST {DiaChiApi}/tich-hop/hoc-code/buoi/{buoiId}/gv-vao-lop` (header `X-Tich-Hop-Key`), JSON snake_case (`QldtClient.Json`), lỗi như mục 18.3.

## 36. Hợp đồng QLĐT (A6, người làm QLĐT)

Đầy đủ ở `qldt/docs/tru-luong-gv.md` §4. Tóm tắt cho phía này:

```json
POST /tich-hop/hoc-code/buoi/{buoiId}/gv-vao-lop
YeuCau = { "items": [ { "nguoi_dung_id": "guid", "gio_vao": "2026-11-22T19:42:10+07:00" } ] }       // ≤ 50 dòng
data = { "buoi_id": "guid",
         "ket_qua": [ { "nguoi_dung_id", "ket_qua": "da_ghi|giu_nguyen|bo_qua", "ly_do": null|"som_hon_da_co"|"khong_co_nguoi",
                        "gio_vao": "…+07:00"|null, "phut_muon": 0|null, "vai_tro": "nguoi_day"|"khac"|null,
                        "khoan_tru": null|{ "id": "guid", "so_tien": 50000, "trang_thai": "ap_dung|mien",
                                       "ly_do_mien": null|"…", "tinh_vao_luong": true|false } } ] }
```

- 400: `items` rỗng / > 50, Guid sai, `gio_vao` thiếu / không có độ lệch / ngoài `[S − 120 phút, E + 240 phút]` / sau `bây giờ + 5 phút`.
- 404 buổi không có. 409: buổi `huy`, lớp không `online`, trước `S − 120 phút`, sau `E + 48 giờ`.
- Giữ giờ vào sớm nhất theo (buổi, người); gửi lại y hệt → `giu_nguyen` (idempotent, không thêm khoản trừ).
- `khoan_tru.tinh_vao_luong = false` cả khi buổi còn `theo_ke_hoach` (chưa ghi đã dạy: chờ, chưa trừ). Giờ vào ≥ E không sinh khoản trừ.
- 36.4 QLĐT đổi giờ buổi: QLĐT tự tính lại; giờ vào cũ < S mới − 120 phút bị QLĐT xoá → hoc-online gửi lại theo `DoiMoc` (mục 35.2).

## 37. Giao diện người dạy (`giao-vien.js`, `giao-vien.html`, `app.css`; không `innerHTML`, dựng bằng `taoTheTag`)

- Sau khi kết nối phòng xong: `api(apiLop('/da-vao'), { method: 'POST', chuyen401: false })` (lỗi bỏ qua, như học sinh).
- `gvVaoLop.phutMuon ≥ 1` → dải nhẹ màu vàng `#bao-vao-muon.bao-vao-muon` ở đầu vùng lớp:
  "Bạn vào lớp muộn {N} phút so với giờ học ({gioBatDau})." + nút "Đã hiểu" (`#bao-vao-muon-dong`) ẩn dải. Mỗi buổi hiện một lần
  (nhớ `sessionStorage` khoá `vao-muon-{buoiId}`, bọc try/catch). Đúng giờ / không có buổi / `quan-tri` ngoài giờ / người không dạy buổi
  này (máy chủ trả `gvVaoLop = null`, mục 35.1) → không hiện gì.
- Không thêm gì cho học sinh. Không hiện số tiền trừ trong lớp (xem ở QLĐT "Lương của tôi").

## 38. Kế hoạch thử

### 38.1 QLĐT giả (`tests/qldt-gia/qldt_gia.py`)

- Phục vụ A6 đúng mục 36: kiểm 400 / 404 / 409 như A3 (dùng chung `doc_gio`, khoảng giờ), lưu `GV_VAO[(buoi_id, nguoi_dung_id)] = gio_vao`
  giữ sớm nhất, `phut_muon` = max(0, ⌊(gio_vao − ngay_gio)/60⌋), `vai_tro` = `nguoi_day` nếu người đó trong `nguoi_day` của `buoi_json`, không
  thì `khac`; người không có trong `NGUOI_THEO_ID` → `bo_qua`/`khong_co_nguoi`. `khoan_tru`: mức cài sẵn `MUC_TRU = [(1, 5, 20000), (6, None, 50000)]`
  chỉ cho `nguoi_day` (đủ để thử hình dạng JSON).
- API thử: `GET /_thu/gv-vao-lop?buoi_id=` → `{ "gv_vao": [{nguoi_dung_id, gio_vao, phut_muon, vai_tro, khoan_tru}], "so_lan_goi": n, "so_lan_doi": m }`
  (`so_lan_goi` đếm mọi yêu cầu A6 của buổi, kể cả lỗi giả / bị từ chối);
  `POST /_thu/loi {duong: "gv-vao-lop", so_lan, ma}` (thêm `gv-vao-lop` vào danh sách `duong` hợp lệ); `/_thu/buoi` và `/_thu/dat-lai` xoá `GV_VAO` của buổi bị thay.

### 38.2 Thử đơn vị (`tests/CodeDream.HocOnline.Tests/VaoLopGvTests.cs`)

`LuatVaoLopGv`: giữ giờ sớm nhất (muộn hơn → không đổi, sớm hơn < 1 giây → không đổi), kẹp về M, phút muộn (S + 59 giây → 0, S + 60 giây → 1,
trước S → 0); `DoiMoc` (S dời muộn → bỏ dòng trước M mới; dời ít → gửi lại); `DungYeuCau` gộp dòng, bỏ dòng chưa tới hạn, `batBuoc`;
`ApKetQua` (`da_ghi`, `giu_nguyen`, `bo_qua`, `vaoLuc` đổi lúc đang bay vẫn `canGui`); `ApLoi` (tạm → thử lại 5/15/60/120 s; cố định → không thử;
quá `E + 48 giờ` → hết hạn). Lưu → nạp file buổi giữ `gvVao`; file cũ không có `gvVao` nạp được. `QuetPhong` với đồng hồ giả: người dạy
`gv-…` vào trước M → ghi M; vào sau S 3 phút → ghi đúng; `b = null` → không ghi; `quan-tri` cũng được ghi. `/da-vao` của người dạy: 409 khi chưa
ở phòng, trả `gvVaoLop` đúng; `quan-tri` không dạy buổi và GV lớp trong buổi có người dạy thay → vẫn ghi, `gvVaoLop = null`.
Lần đầu vào từ E → không ghi, dòng đã có vẫn giữ. 400 cả yêu cầu → gửi lại từng dòng (dòng đúng `da-ghi`, dòng sai giờ chờ thử lại,
dòng 400 khác → `loi`); `LoiGioCoTheHet`. `QldtClient` đọc JSON A6 (có / không `khoan_tru`).

### 38.3 E2E (`tests/e2e/kich-ban.mjs`, sau kịch bản 39; mỗi kịch bản tự đặt buổi qua `/_thu/buoi`, tự đăng nhập, chạy riêng bằng `CHI=40,41…`)

| # | Kiểm |
| --- | --- |
| 40 | Đúng giờ: buổi bắt đầu sau 60 giây (lớp đã mở) → gv1 vào lớp → trong ≤ 3 giây QLĐT giả có gv1 `gio_vao` ≈ lúc vào, `phut_muon = 0`, `vai_tro = nguoi_day`; không có `#bao-vao-muon` |
| 41 | Muộn: buổi bắt đầu 3 phút trước → gv1 vào → QLĐT giả `phut_muon = 3`, trang hiện "Bạn vào lớp muộn 3 phút so với giờ học (HH:mm)"; "Đã hiểu" ẩn dải; gv1 thoát rồi vào lại → `gio_vao` không đổi (`so_lan_doi` = 1), dải không hiện lại |
| 42 | Thử lại + khởi động lại: QLĐT giả lỗi 503 hai lần ở `gv-vao-lop` → gv1 vào → sau vài giây QLĐT giả vẫn ghi được; lỗi 503 kéo dài, gv1 vào, khởi động lại hoc-online (cổng 3391, như kịch bản 22), bỏ lỗi → giờ vào được gửi với đúng giờ vào ban đầu |
| 43 | Người khác: admin1 vào lớp trong giờ (gv1 là người dạy) → QLĐT giả có admin1 `vai_tro = khac`, không `khoan_tru`; học sinh vào không tạo dòng `gv_vao` |
| 44 | Không có lỗi trang / console (trừ lỗi cố ý), như kịch bản 29 |

Chạy: build `--artifacts-path /private/tmp/claude-502/tl-design`, runner theo mẫu `chay-7m-fix.sh` (khoá LiveKit chỉ vào biến môi trường), lọc `CHI=40,41,42,43,44`
khi làm; chạy toàn bộ bộ e2e đúng một lần ở cuối. Không khởi động lại các máy chủ đang chạy (3000/3100/3300/8080, cloudflared, `hoc-online-vps`).

## 39. Chia việc bản 5

| Người | Phạm vi | File chính |
| --- | --- | --- |
| **QLĐT** | A6 + toàn bộ `qldt/docs/tru-luong-gv.md` | xem tài liệu đó §12 |
| **hoc-online máy chủ + thử đơn vị** | Mục 34, 35, 38.2 | `Lop/VaoLopGv.cs` (mới: `GvVaoBuoi`, `LuatVaoLopGv`, dịch vụ gửi `VaoLopGv`), `Lop/DiemDanhLop.cs` (`FileBuoi.GvVao`, gọi `LuatVaoLopGv.DoiMoc`), `Lop/DongHoLop.cs` (bước 2, 7), `Lop/LopEndpoints.cs` (`/da-vao` cho người dạy), `Qldt/QldtClient.cs`, `Program.cs` (đăng ký dịch vụ), `tests/CodeDream.HocOnline.Tests/VaoLopGvTests.cs` |
| **hoc-online giao diện + QLĐT giả + e2e** | Mục 37, 38.1, 38.3 | `wwwroot/giao-vien.js`, `giao-vien.html`, `app.css`, `tests/qldt-gia/qldt_gia.py`, `tests/e2e/kich-ban.mjs`, `tests/e2e/README.md` |

Chỗ nối: máy chủ trả đúng `/da-vao` mục 35.1; QLĐT giả và QLĐT thật cùng hợp đồng mục 36; giao diện chỉ dựa vào `gvVaoLop`.

# Bản 6 — Giám sát AI chạy trên máy học sinh + báo cảnh báo vào chat (AI giai đoạn 2)

Yêu cầu: (1) chọn mô hình **nhẹ nhất còn dùng được**, chạy được cả trên máy yếu của học sinh; **không chạy mô hình trên máy chủ trung tâm**
(tiết kiệm chi phí); (2) cảnh báo AI **báo vào khung chat của lớp cho người dạy**.
Bản 6 giữ mọi hành vi bản 2–5, trừ phần v4 ghi "(v6: thay …)" ở mục 40. Nguyên tắc v4 (chỉ gợi ý, không tự phạt; Đúng / Sai; tắt mặc định;
học sinh thấy thông báo) giữ nguyên. (v7: "tắt mặc định" đổi thành **bật mặc định**, mục 52.)

Nguyên tắc riêng tư **mới** (thay đoạn "Ảnh không rời máy chủ của trung tâm" của bản 4):
- **Mọi mô hình chạy trong trình duyệt học sinh.** Ảnh màn hình và camera **không rời máy học sinh**, trừ **một JPEG bằng chứng** mỗi cảnh báo, gửi về
  máy chủ hoc-online của trung tâm **chỉ khi máy chủ đã tạo cảnh báo và xin ảnh** (mục 44). Không có ảnh "lấy mẫu ngẫu nhiên", không có ảnh
  của mẫu không thành cảnh báo. Camera không bao giờ gửi hình (như v4).
- Học sinh chỉ gửi **nhãn + số** (mục 43.1); **không bao giờ gửi chữ OCR đọc được**: `tuKhoa` chỉ là từ trong danh sách `cau-hinh.json`, máy chủ
  từ chối từ lạ.
- Không gọi API AI bên ngoài. Máy chủ không chạy mô hình nào, không còn sidecar lúc chạy.
- Cảnh báo trong chat **chỉ người dạy thấy** (mục 45), qua mọi đường: API lịch sử, gói dữ liệu LiveKit, file jsonl.

## 40. Phần bản 4 bị thay

| Mục v4 | v6 |
| --- | --- |
| 23 luồng, 24 spike, 25 sidecar (25.1, 25.2, 25.4) | **Bỏ lúc chạy.** Thay bằng mục 41–42. `hoc-online/nhan-dien/` (Python) chỉ còn là **công cụ đánh giá ngoại tuyến** (mục 48). Luật 25.3 (L0–L4, từ khoá, ngưỡng) **vẫn là luật chuẩn**, nay chạy bằng `wwwroot/nhan-dien/quyet-dinh.mjs` (khớp 600 ca sinh từ Python) |
| 26.1 thư viện | Thêm ORT web + mô hình màn hình + BlazeFace (mục 42); script tải mới bằng Node |
| 26.2 lấy mẫu camera | Thay bằng mục 41.3 (Worker, ba bậc, **sửa dấu pitch**, mốc chuẩn). Bỏ luật tự tắt `CamToiDaMs` |
| 27.1 "còn hiệu lực ≤ 2 × `ChuKyManHinhGiay`" | ≤ 2 × `chuKyGiay` **của mẫu** + 30 s (mục 43.3, 53). "Sidecar chưa sẵn sàng" → "AI màn hình của học sinh đó đang tắt" |
| 27.2 ảnh bằng chứng | Xin ảnh từ máy học sinh (mục 44); `tab-an` ngoại lệ theo mục 43.3 |
| 28.1 `POST /ai/man-hinh` (JPEG) | JSON nhãn (mục 43.1) + `POST /ai/man-hinh/{maMau}/anh` (mục 44). `/ai/cam` thêm trường (mục 43.2) |
| 28.2 `GET /ai` `sanSang`; `PUT /ai/cai-dat` | Bỏ `sanSang`; thêm `baoChat`, `may` (mục 46) |
| 28.3 topic `ai-san-sang` | Bỏ. Thêm `ai-cai-dat`; tin chat `nguoi-day` (mục 45, 46) |
| 29 cấu hình | Mục 47 |
| 30.1 chữ thông báo học sinh, 30.2 `#ai-tinh-trang` | Mục 41.5, 49 |
| 31 đánh giá | Đánh giá chính bằng Chrome thật: `nhan-dien-web/danh-gia/chay.mjs`; Python giữ để so (mục 48) |
| 32.1 codedream.py, 32.3 sidecar giả, 32.4 e2e | Mục 48, 50; **xoá** `tests/nhan-dien-gia/` |

## 41. Phía học sinh (người làm A)

### 41.1 Chọn mô hình (từ hai spike, 25/11/2026; số đầy đủ ở `nhan-dien-web/README.md`)

| Việc | Chọn | Tải (một lần, giữ đệm 1 năm) | Bỏ vì |
| --- | --- | --- | --- |
| Màn hình — ảnh | **MobileCLIP-S0 fp16** (`Xenova/mobileclip_s0@757d59c`, `onnx/vision_model_fp16.onnx`), zero-shot với vector câu mô tả **tính sẵn** | 22,9 MB | int8 của S0/S1 hỏng (17–24 báo oan); TinyCLIP-8M recall 0,225; B/32 int8/q4 to gấp 3–4 lần; SigLIP ≥ 90 MB |
| Màn hình — OCR | PP-OCRv4 mobile det + rec (cùng file sidecar cũ), det cạnh nhỏ **544**, **chỉ chạy khi nhãn cao nhất của mô hình ảnh là nhãn chơi** (`ocr: 'khi-choi'`, cùng tập cảnh báo với "luôn OCR") | 4,7 + 10,9 MB | Chỉ OCR: 9 báo oan; chỉ ảnh: 2 báo oan |
| Runtime màn hình | `onnxruntime-web@1.31.1`, wasm SIMD **1 luồng**, không COOP/COEP, **không WebGPU** | wasm 14,8 MB (brotli ≈ 4 MB) | đa luồng chiếm nhiều lõi lúc gọi video; GPU tích hợp đang mã hoá video |
| Camera | MediaPipe tasks-vision 1.2.2 (có sẵn): **BlazeFace short-range** (mới, 230 KB) + FaceLandmarker + EfficientDet-Lite0 int8 (chỉ bậc `day-du`) | wasm 14,6 MB (brotli 2,8 MB) | EfficientDet fp16 không nhanh hơn; BlazeFace full-range chậm hơn |

Kết quả màn hình trong Chrome thật (113 ảnh): cảnh báo chơi **precision 1,00 · recall 0,675** (sidecar cũ 1,00 · 0,575); bộ `kt-*` 1,00 · 0,50.
(6.1) Đo lại trên **đúng đường ảnh của trang học sinh** (mẫu chụp ở 1280×720 / 1920×1080 rồi `createImageBitmap(…, resizeQuality: 'medium')` về 960;
trước đây mẫu được vẽ thẳng ở 960): **precision 1,00 · recall 0,625** (0 báo oan); `kt-*` 1,00 · 0,40. `resizeQuality: 'high'` cho cùng số.
Máy yếu (M4 tiết lưu CPU 6× ≈ Celeron/i3 cũ): 0,86 s/ảnh không OCR, 7,5 s (p95 10,4 s) có OCR; ở chu kỳ 30 s ≈ 3 % một lõi khi đang học.
Camera: BlazeFace 13,9 ms ở 6×; bộ phát hiện điện thoại là 75–85 % chi phí camera.

### 41.2 Tệp (mọi file JS dùng chung trình duyệt + `node --test`)

```
src/CodeDream.HocOnline/wwwroot/nhan-dien/          (trong git, phục vụ "no-cache" như mọi js của trang)
  quyet-dinh.mjs, tien-xu-ly.mjs, ocr.mjs, phan-loai-web.mjs, bac-may.mjs   CHUYỂN từ nhan-dien-web/src/ (xoá bản cũ)
  bac-cam.mjs            (mới) chính sách bậc camera mục 41.3 — thuần, thử bằng node
  tu-the-dau.mjs         (mới) gocDau (ma trận, ĐÃ SỬA DẤU), gocBlaze (6 điểm), MocChuan (trung vị 60 s đầu) — thuần
  worker-man-hinh.mjs    (mới) module Worker: ort.wasm.min.mjs + phan-loai-web.mjs
  worker-cam.js          (mới) classic Worker: `await import('/lib/mediapipe-tasks-vision-1.2.2/vision_bundle.mjs')` + bac-cam.mjs + tu-the-dau.mjs
  cau-hinh.json          CHUYỂN từ hoc-online/nhan-dien/cau-hinh.json — bản chuẩn duy nhất (Python, máy chủ, trình duyệt cùng đọc)
  nhung-mobileclip-s0.json   CHUYỂN từ nhan-dien-web/nhung/mobileclip-s0.json (37 KB; `bam` phải khớp cau-hinh — node test kiểm)
src/CodeDream.HocOnline/wwwroot/lib/                (gitignore, script tải, "immutable")
  onnxruntime-web-1.31.1/        ort.wasm.min.mjs, ort-wasm-simd-threaded.{mjs,wasm} (+ .br, .gz)
  mo-hinh-man-hinh-1/            mobileclip-s0/vision_model_fp16.onnx, ocr/ch_PP-OCRv4_{det,rec}_infer.onnx   (đổi file ⇒ đổi tên thư mục -2)
  mediapipe-tasks-vision-1.2.2/  như v4 + blaze_face_short_range.tflite (+ .br, .gz cho .wasm/.js/.mjs)
```

`wwwroot/giam-sat-ai.js` (script thường, như v4) điều phối: tạo Worker, chụp khung, gửi API, giữ bậc. `nhan-dien-web/` còn: `tai-mo-hinh.mjs`,
`danh-gia/`, `cong-cu/`, `nhung/` (các mô hình thử), `test/` (import từ `../../src/CodeDream.HocOnline/wwwroot/nhan-dien/`), README.
`nhung-mobileclip-s0.json` ở `wwwroot/nhan-dien/` (không ở `/lib/`) để sửa câu mô tả không phải đổi thư mục mô hình.

### 41.3 Bậc theo sức máy (chỉ hạ trong một lượt vào lớp, trừ camera được nâng theo luật dưới)

Mọi ngưỡng thời gian dưới đây nhân với `heSoMayYeu` (mục 47; mặc định 1, e2e đặt 10).

**Màn hình** (`bac-may.mjs`, `TheoDoiMay`, ngưỡng `NGUONG` của spike):

| Bậc | Khi | Làm |
| --- | --- | --- |
| `day-du` | mặc định | mỗi `chuKyManHinhGiay` (10; bản 8, mục 53): mô hình ảnh; OCR khi nghi chơi. **Một** Worker sống suốt buổi |
| `nhe` | `navigator.deviceMemory ≤ 2`; trung vị 3 mẫu (bỏ mẫu đầu) ảnh > 1,5 s hoặc OCR > 12 s (6.1: bỏ cả **lần OCR đầu** của phiên — det / rec còn lạnh; trừ khi mẫu đầu đã có OCR); hoặc `qualityLimitationReason === 'cpu'` của track gửi liên tục ≥ 30 s | mỗi `chuKyNheGiay` (30; bản 8): **tạo Worker cho mỗi mẫu, `terminate()` sau khi xong mẫu** (trả hết ~300–450 MB RAM; tạo phiên ≈ 1–2 s, đã gồm vào chi phí) |
| `tat` | `kiemTraHoTro()` thiếu SIMD / Worker / OffscreenCanvas → `khong-ho-tro`; `deviceMemory ≤ 1`, ảnh > 3,5 s, OCR > 25 s, một lần > 45 s, tạo phiên > 60 s (6.1: Worker tải hết qua mạng trước — kể cả wasm, đưa vào `env.wasm.wasmBinary` — rồi mới đo **chỉ** phần tạo phiên), lỗi 3 lần liên tiếp → `may-yeu`; tải `/lib` 404 / 410 → `thieu-thu-vien`. (6.1) Lỗi mạng / 5xx / đứt giữa chừng **không** tắt: vẫn `dang-tai`, thử lại sau 30 s, 60 s… tối đa 5 phút | không chạy mô hình; vẫn gửi mẫu trạng thái mỗi `chuKyNheGiay` (mục 43.1) |

**Camera** (`bac-cam.mjs`; một classic Worker `worker-cam.js`, khung 320×240 vừa khung, giữ tỉ lệ, chuyển `ImageBitmap`):

| Bậc | Chạy | Tín hiệu có | `thieu` gửi máy chủ |
| --- | --- | --- | --- |
| `day-du` | FaceLandmarker `numFaces: 2` mỗi `mauCamGiay` (2,5 s); điện thoại mỗi 10 s, chỉ khi có mặt | đủ | `[]` |
| `nhe` | BlazeFace mỗi 2,5 s (có mặt, số mặt, nhìn ngang `|bYaw| > 0,5`); FaceLandmarker mỗi 10 s (cúi / ngửa, nhắm mắt); điện thoại mỗi 30 s | đủ (thưa hơn) | `[]` |
| `toi-thieu` | BlazeFace mỗi 5 s | có mặt, nhiều mặt, nhìn ngang | `["cui","nham-mat","dien-thoai"]` |
| tắt | | | gửi `tat: "cham"` như v4 |

- Bậc đầu: `hardwareConcurrency ≤ 2` **hoặc** `deviceMemory ≤ 2` → `nhe`; cả hai → `toi-thieu`. Sau khi nạp: BlazeFace 3 lần trên khung hiện tại,
  lấy lần 3, `k = t / 3,8 ms`: `k ≤ 3` giữ, `≤ 8` tối đa `nhe`, `≤ 20` tối đa `toi-thieu`, `> 20` tắt. Bậc đầu = thấp hơn của hai cách.
- Đổi bậc: trung vị 5 lần gần nhất mỗi mô hình; ngân sách = Σms ÷ chu kỳ ≤ **4 %** một lõi và không lần nào > 250 ms. Vượt 2 cửa sổ liền → hạ một bậc
  (thứ tự: giảm tần suất → bỏ điện thoại → bỏ landmarker). Dưới 1,5 % suốt 2 phút → nâng một bậc (không vượt bậc đầu do đo `k`).
  `qualityLimitationReason === 'cpu'` liên tục ≥ 30 s → hạ một bậc. Tắt hẳn chỉ khi ở `toi-thieu` mà trung vị BlazeFace > 150 ms hoặc lỗi 3 lần liền.
- **Sửa dấu pitch** (đo bằng mặt dựng xoay biết góc): `pitch` **dương khi cúi**. `cui` = `pitch − moc.pitch > nguongCuiDo`;
  `ngua` = `pitch − moc.pitch < −nguongNgangDo`; `nhinNgang` = `|yaw − moc.yaw| > nguongYawDo` (bậc `toi-thieu`/`nhe` dùng `|bYaw| > 0,5` cho mẫu
  BlazeFace). `nhinNgoai` = `nhinNgang || cui || ngua` (bậc `toi-thieu`: chỉ `nhinNgang`).
- **Mốc chuẩn** (`MocChuan`): trung vị yaw/pitch của các mẫu có đúng 1 mặt trong `camMocChuanGiay` (60 s) đầu; mốc có `|yaw| > 20` hoặc
  pitch ngoài [−15, 30] → dùng 0 (học sinh đang không nhìn màn hình lúc vào). Chưa đủ 60 s → mốc 0.
- `nhamMat` (blendshapes > 0,6 cả hai mắt) chỉ tính trên mẫu có landmarker → đếm vào `soMauMat` (mục 43.2).
- Tab ẩn: Worker vẫn chạy; luật `soMau < 2` của 27.1 giữ nguyên cho cửa sổ bị bóp giờ.

### 41.4 Vòng màn hình (`giam-sat-ai.js`)

1. Chỉ khi `tt.ai.giamSat` và đang ở `lop` (như v4). Lần đầu: chờ ngẫu nhiên 0–30 s (cả lớp không cùng tải ~45 MB), `kiemTraHoTro()`, rồi
   tạo Worker. Trong lúc tải / tạo phiên: gửi mẫu `bac: "tat", lyDo: "dang-tai"` mỗi `chuKyNheGiay`. (6.1) Bậc `nhe`: nạp xong lần đầu thì
   `terminate()` ngay (mỗi mẫu tự tạo Worker). Camera cũng lệch ngẫu nhiên 0–min(15 s, `chuKyCamGiay`); lỗi mạng khi nạp camera → thử lại
   (30 s → 5 phút), không đặt `tat`. FaceLandmarker / EfficientDet nạp **nền** (Worker tự `fetch` → `modelAssetBuffer`), khung đang xử lý không chờ
   (nhịp đó dùng BlazeFace), nên hạn 60 s × `heSo` của mỗi khung không gồm thời gian tải.
2. Mỗi chu kỳ (lệch ngẫu nhiên lần đầu): `manTrack` không sống → gửi mẫu `bac: "tat", lyDo: "khong-chia-se"` (không chụp). Có → lấy khung
   (`ImageCapture.grabFrame()`, dự phòng `<video>` như `chupKhung`) → `createImageBitmap(khung, {resizeWidth: ≤ rongAnh (960), resizeQuality: 'medium'})`
   → chuyển (transfer) sang Worker `{loai: 'phan-loai', maMau, anh}`. `maMau` = 16 hex ngẫu nhiên (`crypto.getRandomValues`).
3. Worker: `OffscreenCanvas` → `ImageData` → `BoPhanLoaiWeb.phanLoai(…, {ocr: 'khi-choi'})` → trả `{maMau, nhan, doTinCay, luat, xacSuat, tuKhoa, coOcr, doTre}`
   (bỏ `_dong`: **chữ OCR không ra khỏi Worker**). Worker **giữ khung của `maMau` này** (bitmap) tới khi nhận `{loai: 'bo-anh'}` / mẫu kế.
4. `POST /ai/man-hinh` (mục 43.1). Trả `canAnh: true` → gửi `{loai: 'jpeg', maMau, chatLuong}` cho Worker → `convertToBlob({type: 'image/jpeg', quality: chatLuongAnh})`
   → `POST /ai/man-hinh/{maMau}/anh` (mục 44), một lần, không thử lại. Rồi `bo-anh` (bậc `nhe`: `terminate()`).
   Mẫu `bac: "tat"` mà được xin ảnh → chụp tươi bằng `chupKhung(manTrack, rongAnh, chatLuongAnh)` (mẫu không có nhãn nên không có "khung của mẫu").
   Quá 15 s chưa có phản hồi → bỏ khung.
5. Ghi thời gian vào `TheoDoiMay`; đổi bậc thì mẫu kế mang `bac` mới. 409 / 403 / 404 / 410 → dừng như v4; 429 → bỏ mẫu.
6. Tắt `giamSat` / rời lớp / kết thúc → `terminate()` cả hai Worker, bỏ mọi khung đang giữ. (6.1) Mọi lần chờ Worker đang dở bị huỷ ngay (Worker đã
   `terminate()` không bao giờ trả lời): mẫu đang dở không được kết luận "máy yếu", không đụng Worker của lượt bật lại sau đó.

### 41.5 Giao diện học sinh (`hoc-vien.html`, `hoc-vien.js`)

- `#bao-ai`: **"Lớp có bật giám sát AI (camera và màn hình)"** + dòng nhỏ **"AI chạy ngay trên máy của bạn để biết bạn đang học hay đang chơi;
  hình camera và màn hình không được gửi đi. Chỉ khi có cảnh báo, máy gửi một ảnh màn hình lúc đó cho thầy cô xem. Thầy cô là người xem và quyết định."**
  Dải `#dai-ai` dùng cùng chữ.
- `#cham-ai` `title` thêm trạng thái máy: "Đang tải mô hình AI (lần đầu khoảng 45 MB)…" / "AI chạy chế độ nhẹ vì máy hơi chậm" /
  "Máy bạn chưa đủ mạnh nên AI màn hình đã tắt" / "Trình duyệt này chưa chạy được AI màn hình". Không hiện nhãn AI cho học sinh.

## 42. Tải, phục vụ, giữ đệm (A: script; B: máy chủ)

- `nhan-dien-web/tai-mo-hinh.mjs` (Node ≥ 18, không thư viện ngoài) là **script tải duy nhất** cho trình duyệt: ORT 1.31.1 (tarball npm, kiểm integrity),
  bộ màn hình (HF `Xenova/mobileclip_s0@757d59c`, `SWHL/RapidOCR@1cfba2e`, sha256), MediaPipe 1.2.2 (chuyển từ `tai_mo_hinh.py --trinh-duyet`, giữ
  integrity / sha256 của mục 26.1) + `blaze_face_short_range.tflite`
  (`https://storage.googleapis.com/mediapipe-models/face_detector/blaze_face_short_range/float16/1/blaze_face_short_range.tflite`, 229 746 B,
  sha256 `b4578f35940bf5a1a655214a1cce5cab13eba73c1297cd78e1a04c2380b0152f`). Ghi `kiem-tra.json` mỗi thư mục; idempotent; lỗi → mã 2.
  Sau khi tải: ghi bản nén sẵn `X.br` (brotli q11) và `X.gz` (gzip -9) cho mọi `.wasm`, `.mjs`, `.js` dưới các thư mục trên (không nén `.onnx` / `.tflite` / `.task`).
  `--thu`, `--webgpu` giữ như spike (chỉ đánh giá). Mỗi thư mục `/lib/*` có `.gitignore` riêng `*`.
- Máy chủ (`Program.cs`, B): thêm MIME `.onnx` → `application/octet-stream`. **Phục vụ bản nén sẵn** cho `GET/HEAD /lib/**`: nếu `Accept-Encoding` có `br`
  và có `X.br` → trả `X.br` với `Content-Encoding: br`, `Content-Type` của `X`, `Vary: Accept-Encoding`; không thì `gzip` + `X.gz`; không thì `X`.
  Không nén lúc chạy. Giữ `Cache-Control: public, max-age=31536000, immutable` cho `/lib`, `no-cache` cho phần còn lại (gồm `/nhan-dien/`).
  Không bật COOP/COEP, không Service Worker (giai đoạn này).
- **Không gì ra khỏi máy học sinh ngoài API hoc-online** (kiểm tích hợp 25/11/2026): MediaPipe tasks-vision 1.2.2 tự gửi thống kê sử dụng
  (`POST https://odml.pa.googleapis.com/v1/log`, protobuf, mỗi 60 s và lúc đóng) — không có tuỳ chọn tắt. Chặn hai lớp: `worker-cam.js` và
  `worker-man-hinh.mjs` bọc `self.fetch` từ chối mọi URL khác gốc (bộ ghi MediaPipe tự tắt sau lần lỗi đầu, không lỗi console); máy chủ gửi
  `Content-Security-Policy: connect-src 'self' blob: data:` cho `/nhan-dien/worker-*` (`PhucVuNenSan.SuaPhanHoi`). E2E coi mọi yêu cầu
  trang / Worker tới máy khác `localhost` là lỗi trang.
- Cỡ lần đầu một học sinh: màn hình ≈ 38,5 MB mô hình (nén không đáng kể) + ≈ 4 MB wasm/JS (brotli); camera ≈ 3,2–6,7 MB ⇒ **≈ 45–50 MB**,
  sau đó lấy từ đệm trình duyệt. Lớp 30 học sinh lần đầu ≈ 1,4 GB băng thông máy chủ (một lần; vì vậy chờ ngẫu nhiên 0–30 s, mục 41.4). Camera bậc không phải `day-du`
  không tải EfficientDet.

## 43. Gửi lên máy chủ (B: máy chủ; A: trình duyệt)

### 43.1 `POST /api/lop/{id}/ai/man-hinh` (thay hẳn JPEG của v4; `Content-Type: application/json`, thân ≤ 4096 B, header `X-Requested-With` như cũ)

```json
{ "maMau": "9f2c4e1a7b3d5c60",            // 16 hex, học sinh tự sinh, mỗi mẫu một mã
  "tab": "hien",                           // "an" | "hien" (thay ?tab= của v4)
  "bac": "day-du",                         // "day-du" | "nhe" | "tat"
  "lyDo": null,                            // bac "tat": "dang-tai" | "may-yeu" | "khong-ho-tro" | "thieu-thu-vien" | "loi" | "khong-chia-se"; còn lại null
  "chuKyGiay": 30,                         // chu kỳ học sinh đang chạy
  "nhan": "game", "doTinCay": 0.93, "luat": "tu-khoa",          // null cả ba khi bac "tat"
  "xacSuat": { "code": 0.01, "hoc-code": 0, "tai-lieu": 0.02, "game": 0.93, "video": 0.03, "mang-xa-hoi": 0.01, "khac": 0 },  // 3 chữ số; null khi tat
  "tuKhoa": ["roblox"],                    // ≤ 5, mỗi từ PHẢI có trong cau-hinh.json (tuKhoa + giaoDien); [] khi không có
  "coOcr": true,
  "doTre": { "anhMs": 820, "ocrMs": 6900, "tongMs": 7800 },
  "moHinh": "mobileclip-s0-fp16+ppocrv4-det544" }
```

→ `200 {"xuLy": "da-nhan" | "bo-qua", "canAnh": false | true}` (không trả nhãn cho học sinh; `bo-qua` = lớp vừa tắt giám sát trong lúc xử lý).
Lỗi: 400 "Kết quả AI không hợp lệ." (thiếu / sai kiểu; trường lạ; `nhan` ∉ 7 nhãn; `luat` ∉ `giao-dien|thuong-hieu|tu-khoa|tu-ma|clip|clip-yeu`;
số ngoài [0, 1]; `xacSuat` thiếu nhãn hoặc tổng ngoài [0,97; 1,03]; `tuKhoa` có từ không thuộc danh sách; `chuKyGiay` ngoài
[`ChuKyManHinhGiay`, `ChuKyNheGiay`]; `doTre` âm / > 600 000; `moHinh` > 64 ký tự); 409 lớp tắt; 413 quá 4096 B; 415 không phải JSON;
429 sớm hơn `0,5 × ChuKyManHinhGiay` so với mẫu trước (kiểm trước khi đọc thân, như v4); 403 / 410 như mục 7.
Máy chủ đọc `wwwroot/nhan-dien/cau-hinh.json` lúc khởi động (`IWebHostEnvironment.WebRootPath`) để lấy danh sách từ; thiếu file → log cảnh báo
và coi mọi `tuKhoa` là rỗng.

### 43.2 `POST /api/lop/{id}/ai/cam` (thêm trường, giữ mọi trường v4)

Thêm `bac` (`"day-du" | "nhe" | "toi-thieu"`, thiếu = `day-du`), `soMauMat` (số mẫu có chạy landmarker, `nhamMat ≤ soMauMat ≤ soMau`; thiếu = `soMau`),
`thieu` (mảng ⊆ `["cui","nham-mat","dien-thoai"]`, thiếu = `[]`). `tat` thêm `"khong-ho-tro"`. Sai → 400.
Luật "liên tục": `nhamMat` xét tỉ lệ trên `soMauMat` (cửa sổ có `soMauMat ≥ 1` mới kéo dài / xoá mốc); tín hiệu nằm trong `thieu` thì bỏ luật đó
(giữ nguyên mốc như `tat`). `soMauDienThoai = 0` → không đổi đếm điện thoại.

### 43.3 Hợp nhất (`HopNhatAi`, thay đổi so với mục 27)

- Mẫu màn hình `bac ≠ "tat"`: như ảnh đã phân loại của v4 (nhãn, `doTinCay`, `tuKhoa`, `luat`). **Kiểm hợp lý**: `nhan ∈ CHOI` và `doTinCay ≥ NguongChoi`
  mà `xacSuat[nhan]` không phải lớn nhất → hạ `doTinCay` về 0,5 (theo luật L0–L4 không thể xảy ra — mục 41.1); `luat ∈ {giao-dien, thuong-hieu, tu-ma}`
  mà `nhan ∉ HOC` → coi `nhan = khac`, `doTinCay` 0.
- "Còn hiệu lực" = tuổi ≤ 2 × `chuKyGiay` **của mẫu đó** + 30 s (như hạn mẫu kế; mục 53). `NguongChoiLienTiep` giữ (bậc `nhe` ⇒ cảnh báo chậm ~2 phút — chấp nhận).
- Mẫu `bac = "tat"`: là tín hiệu (không `vang-mat` vì mất tín hiệu), không có nhãn → màn hình không quyết định trạng thái; **không báo `tab-an`**
  cho học sinh này (giống "sidecar chưa sẵn sàng" của v4); ghi `may.manHinh`.
- Học sinh đang trong phòng, lớp giám sát ≥ 2 phút, mà không có mẫu màn hình nào trong `2 × chuKyGiay` (mẫu trước; chưa có thì `ChuKyNheGiay`) + 30 s →
  `may.manHinh = {bac: "tat", lyDo: "mat-tin-hieu"}` (người dạy thấy "Chưa nhận kết quả AI màn hình" — bắt được trường hợp học sinh chặn yêu cầu).
  (6.1) Chu kỳ nền tạo dòng cho **mọi** danh tính `hv-…` đang trong phòng chưa có dòng (lớp bật giám sát sau khi em đã vào, hoặc tắt rồi bật lại).
- Không còn `sanSang` toàn cục, không còn kiểm sức khoẻ.

### 43.4 Giả mạo (ghi rõ để không ai hiểu nhầm)

Nhãn nay do máy học sinh tự báo: học sinh rành kỹ thuật **có thể** gửi nhãn giả (vd luôn `code`) hoặc chặn mẫu. Chấp nhận vì AI chỉ là trợ giúp,
người dạy quyết định. Giảm thiểu, **không** dùng ảnh ngẫu nhiên (không chấp nhận về riêng tư):
máy chủ kiểm kiểu / phạm vi / danh sách từ / nhất quán (43.1, 43.3); `mat-tin-hieu` hiện cho người dạy; công cụ cũ của người dạy
(xem trực tiếp màn hình, kiểm tra cả lớp bằng ảnh) vẫn đủ để kiểm khi nghi ngờ. Không thêm phát hiện "kết quả lặp lại" (màn hình đứng yên cho
kết quả trùng thật, sẽ báo oan).

## 44. Ảnh bằng chứng theo yêu cầu (B + A)

- Máy chủ chỉ xin ảnh khi **đã tạo cảnh báo**:
  - `man-hinh-choi`: xin **đúng mẫu** làm cảnh báo bật (mẫu thứ `NguongChoiLienTiep`) — trả `canAnh: true` ngay trong phản hồi của mẫu đó.
  - cảnh báo khác (`khong-thay-mat`, `nhin-ngoai`, `nham-mat`, `dien-thoai`, `tab-an`): đánh dấu học sinh "cần ảnh mẫu kế" (hạn
    `2 × chuKyGiay + 30 s`); **mẫu màn hình kế tiếp** (kể cả mẫu `tat`) nhận `canAnh: true`. Hết hạn mà chưa có mẫu → thôi.
  - Mỗi học sinh tối đa **một** `maMau` đang chờ ảnh; các cảnh báo chờ cùng lúc dùng chung ảnh đó.
- Cảnh báo được lưu + gửi người dạy **ngay** (không đợi ảnh) với `anh: null, choAnh: true`.
- `POST /api/lop/{id}/ai/man-hinh/{maMau}/anh` (thân `image/jpeg` ≤ 1 MB, bắt đầu `FF D8 FF`, rộng ≤ 1280 **và cao 1–2048** theo SOF — 6.1: ảnh
  1280×65500 một màu nén còn vài KB nhưng giải nén ~335 MB trên trang người dạy) →
  `200 {"canhBao": ["id", …]}`. Ghi `bang-chung/{lopId:N}/{idĐầu}.jpg`; mọi cảnh báo chờ được đặt `anh = "{idĐầu}.jpg", choAnh: false`, ghi thêm dòng
  jsonl (đọc lấy dòng sau cùng, như đánh giá) và gửi lại `ai-canh-bao` (cùng `id` → người dạy thay).
  `maMau` sai dạng → 400; không đang chờ / của học sinh khác / đã nhận / hết `HanAnhGiay` (30 s từ lúc trả `canAnh`) → 404 "Máy chủ không cần ảnh này.";
  lớp tắt → 409; 411 / 413 / 415 như `/anh`. Đọc thân theo `Content-Length` đã kiểm (như v4).
- Hết `HanAnhGiay` không có ảnh → `choAnh: false`, `anh: null`, gửi lại `ai-canh-bao`. Máy chủ **không** giữ ảnh nào trong bộ nhớ ngoài lúc đang ghi.
- `CanhBaoAi` thêm cuối: `"choAnh": bool`, `"moHinh": string | null` (của mẫu). Manifest (`nhan/manifest.jsonl`) thêm `moHinh`.
- (6.1) Người dạy bấm Đúng / Sai khi còn "Đang chờ ảnh…" (manifest `tep: null`): ảnh tới sau được chép vào `nhan/{nhãn}/` và thêm một dòng manifest có `tep`.
- (6.1) Lớp tắt giám sát đúng lúc máy chủ đang lưu / gửi cảnh báo mới (trước khi kịp ghi vào hàng chờ ảnh): các cảnh báo đó được đặt `choAnh: false`
  và gửi lại `ai-canh-bao` ngay (không treo "Đang chờ ảnh…" ở trang người dạy).

## 45. Cảnh báo AI vào khung chat (B: máy chủ; C: giao diện)

### 45.1 Tin nhắn

- Phạm vi mới `LuatChat.NguoiDay = "nguoi-day"`: **chỉ người dạy** (thầy cô, trợ giảng, quản lý, quản trị — `LaNguoiDay`). Chỉ máy chủ tạo được;
  `LuatChat.Tao` (người dùng gửi) không bao giờ ra phạm vi này.
- Người gửi `LuatChat.TroLyAi = new NguoiGuiTin("tro-ly-ai", "Trợ lý AI", "he-thong")`.
- `TinNhan` thêm tham số cuối `IReadOnlyList<CanhBaoTrongTin>? CanhBao = null`; `record CanhBaoTrongTin(string Id, string DanhTinh, string HoTen, string Loai, string LyDo)`.
  Dòng jsonl cũ thiếu trường → `null`.
- `XemDuoc`: `t.Pham == NguoiDay ? laNguoiDay : (luật cũ)` — đặt **trước** mọi luật khác. `NguoiNhan`: `Pham == NguoiDay` → `new HashSet(nguoiDay)` (không thêm
  `Tu`, không bao giờ `null`); tập rỗng → `DieuPhoiLop.Gui` không gửi (đã có `toi is { Count: 0 }`). Topic LiveKit vẫn là `chat`.
- `GET /chat` lọc bằng `XemDuoc` (đã có) ⇒ học sinh không thấy. File `du-lieu/chat/{lopId}/*.jsonl` không phục vụ qua HTTP; mọi tính năng xuất chat
  sau này **phải** lọc bằng `XemDuoc`.
- (6.1) **Hạn giữ**: tin `nguoi-day` (họ tên học sinh + kết luận AI) theo cùng hạn với cảnh báo (mục 29, `GiuBangChungNgay` = 7 ngày). `DonDepNhanDien`
  (lúc khởi động rồi mỗi giờ) gọi `KhoChat.DonTinNguoiDay`: file ngày đã quá hạn hẳn được ghi lại bỏ mọi dòng `nguoi-day` (file rỗng thì xoá), bộ nhớ
  bỏ tin `nguoi-day` cũ hơn hạn. Tin chat thường không đụng tới.
- Nội dung (`noiDung`, ≤ 1000 ký tự, cắt danh sách thêm "… và {k} cảnh báo khác"):
  - 1 cảnh báo: `"{hoTen} — {lyDo}"`, vd "Trần Bé An — Màn hình: trò chơi (roblox) — 2 lần liên tiếp, khoảng 1 phút". Giờ = `luc` của tin.
  - nhiều: `"{n} cảnh báo AI: {hoTen1} ({loaiNgan1}); {hoTen2} ({loaiNgan2}); …"`. `loaiNgan`: `man-hinh-choi` "màn hình: {nhãn tiếng Việt}",
    `khong-thay-mat` "không thấy mặt", `nhin-ngoai` "nhìn ra chỗ khác", `nham-mat` "nhắm mắt", `dien-thoai` "điện thoại", `tab-an` "rời trang lớp học".
  - Không ảnh, không chữ OCR trong chat.

### 45.2 Gom và chống tràn (`NhanDien/BaoChatAi.cs`, gọi từ `DieuPhoiAi`)

- Chỉ cảnh báo **mới tạo** (đã qua `ChanLapPhut` như mục 27.2) vào hàng chờ chat của lớp; đánh giá Đúng / Sai, cập nhật ảnh **không** tạo tin.
- Vòng 1 s của `DieuPhoiAi`: hàng chờ có cảnh báo cũ nhất ≥ `ChatGomGiay` (10) **và** lớp gửi < `ChatToiDaMoiPhut` (4) tin AI trong 60 s gần nhất →
  gộp **cả** hàng chờ thành **một** tin (liệt kê tối đa 20), `KhoChat.Them` + `Gui(l, "chat", tin, NguoiNhan)`. Không mất cảnh báo, chỉ gộp.
- Bỏ hàng chờ khi: tắt `baoChat`, tắt `giamSat`, kết thúc lớp. `cheDoChat` (kể cả `tat`) **không** ảnh hưởng tin AI.

### 45.3 Công tắc

`CaiDatLopAi` thêm `BaoChat` (mặc định **true**; file cũ thiếu trường = true). Không đưa vào metadata `TrangThaiLop.ai` (học sinh không cần biết).

## 46. API người dạy (thay đổi so với mục 28.2 / 28.3)

- `GET /api/lop/{id}/ai` → `{bat, lop: {giamSat, lamGame, baoChat}, hocVien: [DongAi], canhBao: [CanhBaoAi]}` (bỏ `sanSang`). `DongAi` thêm
  ```json
  "may": { "manHinh": null | { "bac": "day-du|nhe|tat", "lyDo": null | "dang-tai|may-yeu|khong-ho-tro|thieu-thu-vien|loi|khong-chia-se|mat-tin-hieu", "chuKyGiay": 10 },
           "cam": null | { "bac": "day-du|nhe|toi-thieu", "thieu": ["cui"], "tat": null | "cham|loi|thieu-thu-vien|khong-cam|khong-ho-tro" } }
  ```
  `manHinh` (trong `DongAi`) thêm `"bac"`. Tin `ai` mang cùng `DongAi` (đổi `may` cũng tính là dòng đổi).
- `PUT /api/lop/{id}/ai/cai-dat {giamSat?, lamGame?, baoChat?}` → `{giamSat, lamGame, baoChat, canhBao?}`; thiếu cả ba → 400. Mọi lần đổi → gửi topic
  **`ai-cai-dat`** `{giamSat, lamGame, baoChat}` tới người dạy (để người dạy khác cập nhật công tắc).
- Bỏ topic `ai-san-sang`. `ai`, `ai-canh-bao` giữ (cảnh báo có thêm `choAnh`, `moHinh`).
- `GET /api/lop/{id}/ai/cau-hinh` → `{bat, chuKyManHinhGiay, chuKyNheGiay, rongAnh, chatLuongAnh, mauCamGiay, chuKyCamGiay, nguongYawDo, nguongCuiDo,
  nguongNgangDo, camMocChuanGiay, heSoMayYeu}` (bỏ `camToiDaMs`). Đường dẫn mô hình là hằng trong `giam-sat-ai.js`.

## 47. Cấu hình (`appsettings.json` → `NhanDien`)

Bỏ: `DiaChi`, `HetGioGiay`, `KiemSucKhoeGiay`, `CamToiDaMs` (và mọi `NhanDien__DiaChi` ở `appsettings.DeepCode.json`, codedream.py). Thêm:

```json
"ChuKyNheGiay": 30, "HanAnhGiay": 30, "HeSoMayYeu": 1, "CamMocChuanGiay": 60,
"ChatGomGiay": 10, "ChatToiDaMoiPhut": 4
```

Giữ mọi khoá khác của mục 29 (`ChuKyManHinhGiay` = chu kỳ bậc `day-du`). Thư mục `du-lieu/nhan-dien/` giữ nguyên cấu trúc.

## 48. Vận hành và đánh giá (B: codedream.py; A: Python / đánh giá)

- `scripts/codedream.py`: bỏ dịch vụ `nhan-dien`, cổng `nhan_dien`, lệnh `nhan-dien` (gọi thì in "Đã bỏ: AI chạy trên trình duyệt học sinh"),
  biến `NhanDien__DiaChi`, bước tạo `.venv`. `cai`: bước "Mô hình AI cho trình duyệt (giám sát lớp online)" chạy
  `node hoc-online/nhan-dien-web/tai-mo-hinh.mjs` (thiếu Node / lỗi → `canh_bao`, không dừng cài). `kiem-tra`: báo có / thiếu
  `wwwroot/lib/onnxruntime-web-1.31.1`, `mo-hinh-man-hinh-1`, `mediapipe-tasks-vision-1.2.2` (+ `blaze_face_short_range.tflite`).
  **Không** tắt sidecar đang chạy của người dùng; chỉ thôi bật.
- `hoc-online/nhan-dien/` (Python): **giữ làm công cụ đánh giá ngoại tuyến** (sinh mẫu `danh-gia/tao-mau.mjs`, `danh_gia.py` để so, `cong-cu` tính
  vector câu mô tả cần mô hình chữ). **Xoá `may_chu.py`**; `phan_loai.py` đọc `../src/CodeDream.HocOnline/wwwroot/nhan-dien/cau-hinh.json`;
  bỏ `--trinh-duyet` khỏi `tai_mo_hinh.py`. README ghi rõ "không chạy lúc học".
- Đánh giá chuẩn: `node hoc-online/nhan-dien-web/danh-gia/chay.mjs` (Chrome thật, import mô-đun từ `wwwroot/nhan-dien/`); kết quả cuối ghi README.
- Xoá `hoc-online/tests/nhan-dien-gia/`.

## 49. Giao diện người dạy (C; không `innerHTML`, dựng bằng `taoTheTag`)

- Menu "⋮ Thêm" **(v7: bảng nút AI `#menu-ai`, mục 52)**: thêm `<label class="muc-chon"><input type="checkbox" id="ai-bao-chat"> Báo cảnh báo AI vào chat</label>` ngay dưới `#ai-lam-game`;
  `disabled` khi `giamSat` tắt; đổi → `PUT /ai/cai-dat {baoChat}`. Nhận `ai-cai-dat` → cập nhật cả ba công tắc (bỏ kết quả `GET /ai` cũ như v4).
- Chat (`chung.js` `veTinNhan` / `taoKhungChat(dsEl, ban, layTraLoi, moCanhBao)` — tham số thứ tư mới, trang học sinh không truyền):
  tin `pham === 'nguoi-day'` → `li.tin.tin-ai[data-canh-bao="id1 id2 …"]`: `div.dau-tin` (`b` "🤖 Trợ lý AI", `span.nhan-rieng` "Chỉ người dạy thấy",
  `time`), `p` `noiDung`, `div.tin-ai-nut` với tối đa 5 `button.mo-canh-bao[data-id]` "Xem bằng chứng" (1 cảnh báo) / "Xem: {hoTen}" (nhiều).
  Không nút trả lời. Bấm → `moBen('ai')`, cuộn tới `li.ai-canh-bao[data-id]`, thêm lớp `ai-noi-bat` 3 s; không có trong danh sách → Nhật ký
  "Cảnh báo này không còn trong danh sách (quá 24 giờ)." Đúng / Sai vẫn ở bảng "Cảnh báo AI". Tin AI tăng `#chua-doc` như tin thường.
- Bảng "Cảnh báo AI": `li.ai-canh-bao` có `choAnh` → `span.ai-cho-anh` "Đang chờ ảnh…" thay cho `img.ai-anh`; nhận lại cùng `id` → thay; `choAnh` false
  và `anh` null → "Không có ảnh".
- `#ai-tinh-trang`: "Giám sát AI đang tắt" / "Đang giám sát · {n} học sinh" + (nếu `k > 0`) " · {k} máy tắt AI màn hình" (`k` = số `may.manHinh.bac === 'tat'`
  với `lyDo ≠ 'dang-tai'`). Bỏ chữ "AI chưa sẵn sàng (máy nhận diện chưa chạy)".
- Thẻ học sinh: `span.ai-may[data-loai="man-hinh"|"cam"][data-bac][data-ly-do]` (chỉ hiện khi khác `day-du`), chữ:
  màn hình — `nhe` "AI nhẹ", `tat` + `dang-tai` "Đang tải AI", `may-yeu` "Máy yếu — tắt AI màn hình", `khong-ho-tro` "Trình duyệt không chạy được AI",
  `thieu-thu-vien` "Máy chủ thiếu mô hình AI", `loi` "AI màn hình lỗi", `khong-chia-se` "Không chia sẻ màn hình", `mat-tin-hieu` "Chưa nhận kết quả AI màn hình";
  camera — `nhe` "AI camera nhẹ", `toi-thieu` "AI camera tối thiểu", `tat: "cham"` "Máy yếu — tắt AI camera". `title` giải thích thêm
  (vd "Máy chạy chậm nên AI chỉ xem màn hình mỗi 60 giây"). `title` của `span.ai-nhan` thêm "· AI: bậc nhẹ" khi cần.

## 50. Thử

### 50.1 Đơn vị (B, `tests/CodeDream.HocOnline.Tests`)

Kiểm `/ai/man-hinh` JSON: 400 từng loại sai (gồm `tuKhoa` lạ, trường lạ, tổng `xacSuat`), 413 > 4096 B, 415, 429, 409; mẫu `tat` không tạo `tab-an`;
`mat-tin-hieu`; hiệu lực theo `chuKyGiay` của mẫu; kiểm hợp lý hạ `doTinCay`. Bằng chứng: 2 mẫu chơi → mẫu thứ 2 `canAnh: true`, mẫu 1 `false`;
upload đúng → `anh` + dòng jsonl mới + `ai-canh-bao`; sai `maMau` / học sinh khác / lần 2 / hết `HanAnhGiay` → 404; cảnh báo cam → mẫu kế `canAnh`.
`/ai/cam` trường mới (`soMauMat`, `thieu`). Chat: `XemDuoc` (học sinh không thấy `nguoi-day`, kể cả khi `danhTinh` trùng "tro-ly-ai"), `NguoiNhan` không
bao giờ null / không chứa học sinh, `LichSu` học sinh, jsonl cũ đọc được; gom `ChatGomGiay`, `ChatToiDaMoiPhut`, `baoChat` tắt, tắt `giamSat` bỏ hàng chờ;
`PUT /ai/cai-dat {baoChat}`. Bản nén sẵn `/lib` (br, gzip, không nén, `Vary`), `.onnx` 200. Xoá mọi thử sidecar / `MayNhanDien`.
A: `node --test hoc-online/nhan-dien-web/test/*.test.mjs` (thêm `bac-cam`, `tu-the-dau` gồm dấu pitch, `nhung` khớp `bam`).

### 50.2 E2E (C, `tests/e2e`)

`chay.mjs`: bỏ sidecar (`CONG_AI`, `AI=`), tham số `--NhanDien:ChuKyManHinhGiay=3 --NhanDien:ChuKyNheGiay=6 --NhanDien:ChuKyCamGiay=3
--NhanDien:MauCamGiay=1 --NhanDien:VangMatGiay=6 --NhanDien:NhinNgoaiGiay=6 --NhanDien:TabAnGiay=6 --NhanDien:MatTinHieuGiay=15
--NhanDien:ChanLapPhut=0.2 --NhanDien:HanAnhGiay=10 --NhanDien:HeSoMayYeu=10 --NhanDien:ChatGomGiay=1 --NhanDien:ChatToiDaMoiPhut=30`.
Có mô hình thật (`wwwroot/lib/mo-hinh-man-hinh-1` đủ) thì kịch bản cần mô hình chạy, thiếu thì in "BỎ QUA". Kịch bản cần nhãn có kiểm soát chặn
`/ai/man-hinh` của trang (`page.route` → `fulfill {xuLy:'bo-qua', canAnh:false}`) và gửi mẫu JSON bằng `page.request.post` (cookie học sinh), upload ảnh
bằng JPEG canvas nhỏ.

| # | Kiểm |
| --- | --- |
| 30–31 | như v4; 31: mẫu trang gửi là JSON (không còn `image/jpeg`), khoá ⊆ danh sách mục 43.1, **không có** trường chữ OCR; `#bao-ai` đúng chữ mới |
| 32 | hs1 chia sẻ canvas VS Code giả (mô hình thật) → `nhan ∈ HOC`, thẻ `hoc`; không có yêu cầu `/anh` nào |
| 33 | 2 mẫu `game` (JSON tay) → mẫu 1 `canAnh: false`, mẫu 2 `canAnh: true` → upload → `li.ai-canh-bao[data-loai=man-hinh-choi]` "Đang chờ ảnh…" rồi có ảnh 200; hs1 GET ảnh 403; upload lần 2 / `maMau` lạ → 404 |
| 34, 35, 36 | như v4 (Đúng / Sai, làm game, không thấy mặt — camera trong Worker) |
| 37 | Chặn `/lib/onnxruntime-web-1.31.1/**` (404) → mẫu `bac:"tat", lyDo:"thieu-thu-vien"`; thẻ `span.ai-may[data-ly-do=thieu-thu-vien]`; lớp vẫn chạy |
| 37b, 38, 39 | như v4 (38: `#ai-bao-chat` cũng không có) |
| 45 | Đường trang thật: trang hs1 (mô hình thật) gửi mẫu; kịch bản sửa phản hồi thành `canAnh: true` → trang gửi `POST /ai/man-hinh/{maMau}/anh` **cùng `maMau`** với mẫu đó, JPEG, rộng ≤ 960; khi `canAnh: false` thì không gửi |
| 46 | Cảnh báo → gv1 thấy `li.tin.tin-ai` (tên hs1 + lý do) trong ≤ 5 s; `GET /chat` và DOM chat của hs1, hs2 không có tin `nguoi-day`; ghi mọi gói `chat` LiveKit hs1/hs2 nhận (`RoomEvent.DataReceived`) → không có `pham: 'nguoi-day'`; bấm `button.mo-canh-bao` → `#ben-ai` mở, `li.ai-canh-bao[data-id]` có `ai-noi-bat` |
| 47 | Tắt `#ai-bao-chat` → cảnh báo mới chỉ ở bảng AI, chat không có; gv2 (nếu có) thấy công tắc đổi theo `ai-cai-dat`; bật lại → có. 3 cảnh báo trong 1 s (`ChatGomGiay=1`) → 1 tin "3 cảnh báo AI: …" |
| 48 | `addInitScript` đặt `navigator.deviceMemory = 1` cho hs2 → mẫu `bac:"tat", lyDo:"may-yeu"`, thẻ "Máy yếu — tắt AI màn hình", `#ai-tinh-trang` có "1 máy tắt AI màn hình"; `deviceMemory = 2` → `bac:"nhe"`, `chuKyGiay` 6 |
| 49 | Không lỗi trang / console (trừ lỗi cố ý 409 / 403 / 404) |

Kịch bản 40–44 (bản 5) giữ số; bản 6 dùng 45–49.

## 51. Chia việc bản 6 (song song, chỉ theo tài liệu này; không ai sửa file của người khác)

| Người | Phạm vi | File (chỉ người này sửa) |
| --- | --- | --- |
| **A – trình duyệt học sinh** | 41, 42 (script), 48 (Python / đánh giá), 50.1 phần node | `wwwroot/nhan-dien/**` (mới / chuyển), `wwwroot/giam-sat-ai.js`, `wwwroot/hoc-vien.js`, `wwwroot/hoc-vien.html`, `hoc-online/nhan-dien-web/**`, `hoc-online/nhan-dien/**`, `.gitignore`, `hoc-online/README.md` (mục Giám sát AI) |
| **B – máy chủ** | 42 (máy chủ), 43, 44, 45, 46, 47, 48 (codedream.py), 50.1 | `NhanDien/*.cs` (xoá `MayNhanDien.cs`; mới `BaoChatAi.cs`), `Lop/ChatLop.cs`, `Lop/LopEndpoints.cs` (chỉ nếu cần móc), `Program.cs`, `appsettings*.json`, `tests/CodeDream.HocOnline.Tests/**`, `scripts/codedream.py`, xoá `tests/nhan-dien-gia/`, `README.md` gốc |
| **C – giao diện người dạy + e2e** | 49, 50.2 | `wwwroot/giao-vien.js`, `wwwroot/giao-vien.html`, `wwwroot/app.css`, `wwwroot/chung.js`, `tests/e2e/**` |

Chỗ nối: A ↔ B qua JSON mục 43.1 / 43.2 / 44 và `GET /ai/cau-hinh` mục 46; B ↔ C qua `GET /ai`, `PUT /ai/cai-dat`, topic `ai`, `ai-canh-bao`, `ai-cai-dat`,
`chat` (tin `nguoi-day`) mục 45–46; A ↔ C chỉ qua phần tử học sinh (`#bao-ai`, `#dai-ai`, `#cham-ai`) và hình dạng mẫu (e2e 31, 45, 48).
B có thể thử bằng mẫu JSON tay, không cần A xong; C dùng mẫu JSON tay cho mọi kịch bản trừ 32 và 45. Ai đổi hợp đồng thì sửa tài liệu này trước.

## 52. Bản 7: giám sát AI tự bật, nút "AI" trên thanh

Lý do: người dùng hỏi "sao phải bật giám sát AI, sao không để tự động?" và muốn ba công tắc AI ở **một nút riêng ghi "AI"** thay vì
nằm trong menu "⋮ Thêm". Mọi hành vi bản 6 giữ nguyên, trừ các điểm dưới.

### 52.1 Mặc định bật (máy chủ)
- `CaiDatLopAi.MacDinh` = `{giamSat: true, lamGame: false, baoChat: true}`: lớp **chưa có** `du-lieu/nhan-dien/lop/{lopId:N}.json`
  coi như đang giám sát. Không ghi file cho tới khi người dạy đổi công tắc.
- Người dạy tắt → file lưu `giamSat: false` → lớp giữ tắt (cả sau khởi động lại). Cài đặt **ghi từ v7** luôn thắng mặc định.
- Mọi lần ghi từ v7 có `phienBan: 7`. File **trước v7** (không có `phienBan`): v6 ghi cả bản ghi khi người dạy chỉ đổi "làm game" / "báo chat",
  nên `giamSat: false` trong đó thường là mặc định tắt cũ thừa hưởng, không phải người dạy chọn — và không phân biệt được. Vì thế khi đọc file
  cũ: giữ `lamGame` / `baoChat`, **bỏ `giamSat`, dùng mặc định v7 (bật)**. Người dạy muốn tắt thì tắt lại một lần (nút "AI" xanh cho thấy
  đang bật; học sinh vẫn thấy thông báo).
- File có nhưng **đọc lỗi** (IO, quyền, JSON hỏng hoặc `null`): tạm coi **tắt** giám sát (`CaiDatLopAi.LoiDoc`, an toàn như trước v7), ghi log,
  **không** nhớ vào bộ đệm — lần sau đọc lại. Người dạy đổi công tắc khác lúc file lỗi → ghi `giamSat: false` (không bao giờ tự thành bật).
- `NhanDien:Bat = false` vẫn chặn tất cả như cũ (`TrangThaiLop.ai` luôn tắt, `/ai/*` 404, giao diện gỡ phần AI).
- Hệ quả: `TrangThaiLop.ai.giamSat`, metadata phòng, `GET /ai/cau-hinh` `bat`, `GET /ai` `lop.giamSat` đều `true` ngay khi lớp mở; trang học sinh
  bắt đầu AI (mục 41) và hiện thông báo `#bao-ai` / `#dai-ai` như khi người dạy bật — **học sinh vẫn luôn thấy rõ lớp đang được giám sát AI**.
- Hộp `confirm` "Học sinh sẽ thấy thông báo…" chỉ còn khi người dạy bật lại sau khi đã tắt.

### 52.2 Nút "AI" (giao diện người dạy)
- Xem mục 8.1 (v7): `#nut-ai` + bảng `#menu-ai` (dòng tình trạng `#ai-tinh-trang-nut` + ba công tắc giữ nguyên id), nút xanh (`.bat`) khi `giamSat`.
  `chung.js` dùng chung một hàm mở / đóng cho `#menu-them` và `#menu-ai`; mỗi lúc chỉ mở một menu — mở menu này (bằng chuột **hoặc bàn phím**)
  thì menu kia đóng, Escape đóng menu đang mở và trả focus về nút của nó.

### 52.3 Thử
- Đơn vị: lớp chưa cài đặt → `TrangThai` `(true, false)`, `CauHinh.bat` true, nhận mẫu không cần bật; tắt → lưu + giữ tắt sau khởi động lại; `Bat=false` → tắt;
  file trước v7 `giamSat:false` → bật (giữ lamGame / baoChat), file v7 tắt → giữ tắt; file hỏng / `null` → tắt, không nhớ, đổi công tắc khác không thành bật.
- e2e 30 (thay): lớp mới → `tt.ai.giamSat = true` (không có `baoChat`), `#dai-ai` hiện, `/ai/cau-hinh` `bat:true`; `#nut-ai.bat`, `aria-label="AI"`;
  menu ⋯ không còn `input[id^="ai-"]`; bảng AI: giám sát ✓, làm game ✗, báo chat ✓ mở khoá, tình trạng "Đang giám sát…"; Escape / mở menu ⋯ đóng bảng AI
  (cả bằng bàn phím: Enter mở menu này thì menu kia đóng, Escape trả focus đúng nút);
  người dạy tắt → `#nut-ai` hết xanh, `#dai-ai` ẩn, `#ai-bao-chat` khoá, 7 s không gửi mẫu, `POST /ai/man-hinh` tay → 409.
  31 bật **lại**; `datCongTac`, 37b dùng bảng AI; 38 kiểm thêm không còn `#nut-ai` / `#menu-ai`.

## 53. Bản 8: chu kỳ quét màn hình 10 s (máy khỏe) / 30 s (máy yếu)

Lý do: mô hình AI màn hình đã nhỏ hơn, quét dày hơn để phát hiện sớm. Chỉ đổi chu kỳ; bậc máy, ngưỡng sức máy, API giữ nguyên.

- `NhanDien:ChuKyManHinhGiay` (bậc `day-du`, "máy khỏe") **30 → 10**; `NhanDien:ChuKyNheGiay` (bậc `nhe` và mẫu trạng thái bậc `tat`, "máy yếu")
  **60 → 30**. Đổi đồng bộ ở: `NhanDienOptions` (mặc định C#), `appsettings.json` (dùng chung cho cả CodeDream và DeepCode —
  `appsettings.DeepCode.json` không ghi đè `NhanDien`), `bac-may.mjs` `NGUONG.chuKyDayDuGiay` / `chuKyNheGiay` (dự phòng khi
  `/ai/cau-hinh` thiếu số), `giam-sat-ai.js` (dự phòng `soGiay(ch.chuKyManHinhGiay, 10)`, `tamMayKhongModule` 30). Trình duyệt vẫn luôn lấy
  số từ `GET /ai/cau-hinh`, nên đổi cấu hình máy chủ là đủ; số trong JS chỉ là dự phòng.
- Các giới hạn phụ đã xét để chu kỳ 10 s có hiệu lực:
  - `TheoDoiMay`: `chuKyNheGiay = max(chuKyDayDuGiay, chuKyNheGiay)` → 30; ngưỡng máy yếu (ảnh 1,5 s / OCR 12 s → `nhe`; 3,5 s / 25 s / 45 s → tắt)
    tính theo **thời gian một mẫu**, không theo chu kỳ → giữ nguyên. Vòng màn hình hẹn mẫu kế **sau khi** mẫu trước xong (xử lý + gửi), nên không
    bao giờ chồng mẫu; máy cần > 10 s cho một mẫu chỉ làm khoảng cách thực dài hơn 10 s.
  - Lệch ngẫu nhiên lần đầu: tải mô hình 0–min(30 s, chu kỳ) = 0–10 s; vòng màn hình đầu 0–min(chu kỳ bậc, `chuKyManHinhGiay`) = 0–10 s.
  - Máy chủ 429 khi mẫu đến sớm hơn `0,5 × ChuKyManHinhGiay` = **5 s** so với mẫu trước. Trình duyệt chỉ gửi mẫu kế ≥ 10 s sau khi **nhận**
    trả lời mẫu trước, nên hai lần đến máy chủ luôn cách ≥ 10 s — không chặn nhầm. Kiểm `chuKyGiay` của mẫu ∈ [10, 30].
  - Hợp nhất: ảnh màn hình còn hiệu lực ≤ 2 × `chuKyGiay` của mẫu + 30 s (50 s / 90 s — mẫu kế hẹn chu kỳ **sau khi** mẫu trước xong,
    có OCR tới ~12 s nên khoảng cách thật ở 10 s có thể ~22 s > 20 s; không cộng thì nhãn "chơi" chớp sang `khong-ro`); hạn mẫu kế cho ảnh bằng chứng / mất tín hiệu
    `2 × chuKyGiay + 30 s` (50 s / 90 s; chưa có mẫu thì theo `ChuKyNheGiay` = 90 s); "N lần liên tiếp, khoảng …" trong lý do cảnh báo tính theo
    chu kỳ của mẫu (2 mẫu ở 10 s → "khoảng 20 giây").
- Chi phí: máy kiểu M4@6× (0,86 s/ảnh) ở 10 s ≈ 9 % một lõi khi đang học (trước 3 %); OCR chỉ chạy khi nghi chơi. Máy chậm hơn ngưỡng tự xuống
  bậc `nhe` (30 s) như cũ.
- e2e (`chay.mjs`) đặt chu kỳ riêng (3 / 6 s) nên không đổi.
- Thử: `NhanDienApiTests` theo mặc định mới (cấu hình 10 / 30, 429 trước 5 s, `chuKyGiay` ngoài [10, 30] → 400, hạn mẫu kế 50 s); `NhanDienHopNhatTests.Chu_ky_10_giay_mau_ke_den_tre_vi_OCR_van_giu_choi` (mẫu kế tới sau 22 s vẫn `choi`);
  `nhan-dien-web/test/bac-may.test.mjs` kiểm `NGUONG` = 10 / 30 và khớp `NhanDienOptions.cs` + `appsettings.json`.

## 54. Người dạy vào lớp không bắt buộc camera / micro

Yêu cầu: giáo viên và admin (`thay-co`, `quan-tri` — cùng trang `giao-vien.html`) vào được lớp online khi máy không có camera / micro,
từ chối quyền, hoặc thiết bị đang bị ứng dụng khác dùng. **Học sinh không đổi** (vẫn phải bật cam + chia sẻ toàn màn hình, mục 15).

- Máy chủ: không có điều kiện nào về thiết bị. `POST /vao` của người dạy chỉ kiểm quyền lớp / lịch; mã LiveKit `QuyenPhong.NguoiDay`
  được phát nhưng **không** giới hạn nguồn (`canPublishSources` trống), vẫn `canSubscribe` + `canPublishData` (chat, điều khiển lớp) dù không
  phát gì; điểm danh giáo viên (`VaoLopGv`) ghi theo `/vao` + `/da-vao`, không theo track. → Không sửa máy chủ.
- Trước đây phía trình duyệt cũng không chặn vào lớp, nhưng: tự bật cam lúc vào mà không có cam hiện lỗi thô "Requested device not found";
  bấm Bật mic không có mic → lỗi thô qua hàng đợi; không có chỗ nào cho biết vì sao cam / mic tắt; cắm thiết bị / cho quyền không được nhận ra.
- `wwwroot/thiet-bi.js` (script thường, nạp trước `giao-vien.js`; Node nạp bằng `require`) — hàm thuần `ThietBi`:
  - `phanLoaiLoi(err)`: `NotFoundError` / `OverconstrainedError` → `khong-co`; `NotAllowedError` / `SecurityError` → `bi-chan`;
    `NotReadableError` / `AbortError` → `dang-ban`; `TypeError` về `mediaDevices` (trang không https) → `khong-ho-tro`; còn lại `loi`.
  - `moTa`, `goiY` (câu tiếng Việt), `tomTat({cam, mic})` (dòng trên ô "Bạn"), `theoDanhSach(k, enumerateDevices(), cu)` (không có thiết bị
    loại đó → `khong-co`; vừa cắm → `''`; `bi-chan` / `dang-ban` giữ nguyên vì danh sách vẫn liệt kê thiết bị), `theoQuyen(state, cu)`
    (`granted` gỡ `bi-chan`, `denied` → `bi-chan`), `vuaCoLai`.
- `giao-vien.js`: `thietBi = {cam, mic}`. Tự bật cam lúc vào lỗi → chỉ ghi trạng thái (không thông báo lỗi); bấm Bật camera / Bật mic lỗi
  → trạng thái + thông báo kèm cách khắc phục, **không** ném ra hàng đợi. Sau khi vào: `enumerateDevices()` (biết ngay "không có micro"),
  quyền đã chặn từ trước (`navigator.permissions`) → `bi-chan`. `devicechange` và `permissions.onchange` cập nhật trạng thái; thiết bị dùng
  được lại thì nhắc "Đã có camera. Bấm “Bật camera” để bật." (không tự bật). Mic có thêm `Ended` → tự tắt như cam (rút mic giữa giờ).
- Giao diện: `#tt-thiet-bi` trên ô "Bạn" ("Không có camera và micro", "Chưa cho phép dùng camera · Không tìm thấy micro"…); nút cam / mic thêm
  lớp `thieu` (chấm vàng) và chữ ẩn (= title / aria-label) "Bật camera (không tìm thấy camera – bấm để thử lại)". Nút vẫn bấm được để thử lại.
- Thử: `ThietBiNguoiDayTests` (mã người dạy `thay-co` / `quan-tri` không giới hạn nguồn, học sinh giữ giới hạn; `giao-vien.html` nạp
  `thiet-bi.js` trước `giao-vien.js`, `hoc-vien.html` không nạp; xin cam / mic bắt lỗi tại chỗ); `nhan-dien-web/test/thiet-bi.test.mjs`
  (phân loại lỗi, danh sách thiết bị, đổi quyền, tóm tắt).

## 55. "Máy mình không hiện cam của người khác"

Đã rà toàn bộ đường đi video từ xa: mã LiveKit (`canSubscribe` của người dạy và học sinh đều bật, `MaTruyCap.cs`), `autoSubscribe: false`
+ `setSubscribed` theo `chonNhan`, `adaptiveStream` / `dynacast`, quyền nhận track của học sinh (`setTrackSubscriptionPermissions`: người
dạy `allowAll`), gắn / gỡ `<video>` khi `TrackSubscribed` / `TrackUnsubscribed` / `TrackMuted` / người vào sau, phân biệt `Track.Source`,
`autoplay muted playsinline`, phát lại video bị dừng khi gỡ khỏi trang (`phatLaiVideo`), quên lớp chất lượng cũ khi đổi phòng
(`quenChatLuongCu`). Hai nguyên nhân có thật trong code, đã sửa:

1. **Người dạy không bao giờ nhận cam của người dạy khác.** `chonNhan` (giao-vien.js) với người dạy khác chỉ nhận tiếng ở phòng đang
   đứng + màn hình ở phòng chính; trang cũng không có chỗ nào hiện cam đó (chỉ dòng chữ "Thầy cô khác: …"). Hai thầy cô / admin cùng
   vào lớp (vd. thử cùng lúc ở hai máy) không ai thấy cam của nhau. → Nhận cam người dạy khác ở **mọi phòng** (họ chỉ phát ở phòng
   họ đang đứng) và hiện ở `#cam-gv-khac` dưới ô "Bạn" (mỗi track một ô dùng lại, ghi tên + phòng nhóm nếu không ở phòng chính);
   vẽ lại khi `TrackSubscribed` / `Unsubscribed` / `Muted` / `Unmuted` / `Unpublished` của người dạy.
2. **Học sinh: ô cam giáo viên (`#cam-gv`) đen mãi sau khi cam tạm tắt.** Ô được "tắt" bằng `v.srcObject = null` nhưng track vẫn giữ phần
   tử trong `attachedElements`; lần sau chỉ kiểm `attachedElements.includes(v)` nên không gắn lại. Xảy ra khi cam thầy cô bị tắt tạm
   (`TrackMuted`: trình duyệt / hệ điều hành ngắt camera, máy ngủ…) rồi có lại — cùng track, ô đen tới khi tải lại trang. → `ganCamGv`:
   gỡ track cũ bằng `detach`, gắn lại khi `VideoXa.canGanLai` (chưa gắn, hoặc `srcObject` không còn chứa đúng `MediaStreamTrack`).
   Thêm: hai thầy cô cùng bật cam thì ô bên hiện cam người **khác** người đang ở sân khấu (trước đây luôn người đầu tiên, ẩn khi sân khấu là
   cam → học sinh chỉ thấy một người); nhãn ô là tên thầy cô.

`wwwroot/video-xa.js` (script thường, nạp trước `giao-vien.js` / `hoc-vien.js`; Node nạp bằng `require`) — hàm thuần `VideoXa`:
`canGanLai(track, el)`, `nhanTuNguoiDayKhac({phong, phongDung, nguon, loai})` → `{can, cao}`, `chonCamGv(coCam, dangNoi, sanKhauLaCam)`
→ `{sanKhau, ben, anBen}`.

Không đổi (theo thiết kế, không phải lỗi): trang giáo viên **không** nhận cam học sinh cho tới khi bấm 📷 / 🖥 trong thẻ hoặc bật "Hiện cam
cả lớp" (mục 1, tiết kiệm mạng); học sinh ở phòng chính chỉ thấy cam thầy cô, cam bạn khác chỉ ở phòng nhóm.

Chỉ kiểm được khi chạy thật (mạng):
- LiveKit tại chỗ (`livekit/compose.yaml`) mặc định `LIVEKIT_NODE_IP=127.0.0.1` (`scripts/codedream.py` cũng đặt mặc định này): máy khác
  vào được (tín hiệu qua 7880 / Cloudflare) nhưng media gửi tới 127.0.0.1 → thấy người trong lớp, ô "Đang kết nối…", không có hình.
  Kiểm: `chrome://webrtc-internals` → ứng viên ICE được chọn; hoặc log LiveKit. Sửa: `LIVEKIT_NODE_IP=<IP LAN / công khai>`.
- VPS (`livekit/vps/livekit.yaml`) chưa bật TURN: mạng chặn UDP 7882 **và** TCP 7881 (trường học, công ty, một số 4G) thì không có hình dù
  vào lớp được. Kiểm: máy lỗi mở `chrome://webrtc-internals`, xem `iceConnectionState` (failed / checking mãi) và cặp ứng viên; thử
  `nc -vz <IP VPS> 7881`. Sửa: bật TURN của LiveKit (`turn: enabled, domain, tls_port: 443/5349` + chứng chỉ, hoặc `udp_port: 3478`) và mở
  cổng ở security list + iptables.

Thử: `VideoXaTests` (hai trang nạp `video-xa.js`, `giao-vien.js` nhận + vẽ cam người dạy khác, `hoc-vien.js` gắn lại `#cam-gv`);
`nhan-dien-web/test/video-xa.test.mjs`.

## 56. Học sinh tắt camera / chia sẻ màn hình: cảnh báo, cho ra theo cài đặt của giáo viên

Trước đây học sinh luôn phải bật cả camera lẫn chia sẻ toàn màn hình. Tắt giữa giờ thì trang học sinh hiện khung chặn tới khi bật lại, và
giáo viên chỉ thấy một dòng nhật ký. Không có cách cho em ra khỏi lớp, và máy chủ không kiểm gì: trình duyệt sửa được thì bỏ qua được.

### 56.1 Cài đặt theo lớp

`du-lieu/thiet-bi-lop/{lopId:N}.json` (`KhoCaiDatThietBi`, như cài đặt AI của lớp; DeepCode có thư mục dữ liệu riêng):
`{cam, manHinh, hanhDong: "canh-bao" | "moi-ra", choGiay, doiLuc, nguoiDoi}`. Chưa có file = mặc định như trước:
`cam = manHinh = true`, `hanhDong = "canh-bao"`, `choGiay = 60`. `choGiay` nhận 10–600. File hỏng thì dùng mặc định, không lưu bộ đệm.
Metadata phòng (TrangThaiLop) thêm `thietBi {cam, manHinh, hanhDong, choGiay}` (dựng trạng thái lớp thì lấy theo file).

API (`LopEndpointsThietBi.cs`):

| | Ai | |
|---|---|---|
| `GET /api/lop/{id}/thiet-bi` | mọi người trong lớp | học sinh: `{cam, manHinh, hanhDong, choGiay}` (phòng chờ cần biết phải bật gì). Người dạy: thêm `doiLuc, nguoiDoi, viPham[]` |
| `PUT /api/lop/{id}/thiet-bi` | người dạy | `{cam?, manHinh?, hanhDong?, choGiay?}`; sai → 400. Lưu file, đổi `thietBi` của lớp đang học, phát metadata (lỗi LiveKit → trả `canhBao`). Vi phạm không còn bắt buộc thì bỏ, báo `bat-lai` |
| `POST /api/lop/{id}/thiet-bi/bao` | học sinh | `{thieu: ["cam" \| "man-hinh"], hetGio?}`; giới hạn chung với `/trang-thai` (20 / 10 s → 429). Trả `{thieu, tu, hetLuc, roi}` |

Giáo viên chỉnh ở menu "Thêm tuỳ chọn" → "Thiết bị học sinh": hai ô "Bắt bật camera", "Bắt chia sẻ toàn màn hình", "Khi tắt" (Chỉ cảnh
báo / Cảnh báo rồi cho ra khỏi lớp, chọn "cho ra" thì hỏi xác nhận), "Cho ra sau N giây". Người dạy khác thấy đổi qua metadata (nhật ký).

### 56.2 Trang học sinh (`hoc-vien.js`)

- Phòng chờ lấy `GET /thiet-bi`: chỉ bắt bật thiết bị bắt buộc mới vào được; nút còn lại ghi "(không bắt buộc)".
- Trong lớp: `kiemThietBi()` chạy mỗi giây, khi track chết (`Ended`: tắt / rút camera, nút "Dừng chia sẻ" của trình duyệt, thu hồi quyền)
  và khi đổi cài đặt. Thiếu thiết bị bắt buộc → khung `#chan` ghi việc em đã làm, `moi-ra` thì đếm ngược `#dem-chan`; báo máy chủ
  `/thiet-bi/bao {thieu}`. Bấm "Bật lại" chỉ bật thiết bị đang thiếu; đủ thì bỏ khung, báo `{thieu: []}`. Phát lên phòng lỗi thì dừng
  track vừa tạo (track sống mà chưa phát không tính là đã bật lại — khung cảnh báo và lỗi giữ nguyên).
- Hết giờ (`moi-ra`): `/thiet-bi/bao {thieu, hetGio: true}` (đợi tối đa 3 s) rồi rời lớp, nút "Vào lại" về phòng chờ, nơi phải bật lại
  mới vào được. Thời điểm bắt đầu tắt giữ qua chuyển phòng nhóm.
- Tin `thiet-bi-moi-ra {thieu, lyDo}` của máy chủ → rời lớp với lý do (trước khi máy chủ gỡ khỏi phòng, như `moi-ra`).
- Logic thuần ở `wwwroot/bat-buoc-thiet-bi.js` (`BatBuocThietBi`: `chuan`, `thieu`, `duVao`, `moTa`, `conLaiGiay`, `loiCanhBao`,
  `moTaCaiDat`), script thường nạp trước `hoc-vien.js` / `giao-vien.js`, Node nạp bằng `require`.

### 56.3 Máy chủ không tin trình duyệt (`GiamSatThietBi`)

- Mỗi lần `DongHoLop.QuetPhong` (LichHoc:ChuKyGiay, 15 s) đã có danh sách người + track của mọi phòng của lớp. `Quet` xét từng học sinh:
  không có track `CAMERA` / `SCREEN_SHARE`, hoặc track đang `muted` = tắt. Mới vào phòng dưới 20 s thì chưa xét (đang phát lúc vào).
  Em ở hai phòng một lúc (đang chuyển phòng) thì lấy chỗ phát đủ nhất.
- Bắt đầu tắt / đổi loại → tin `thiet-bi` tới người dạy (người dạy đã vào lớp + người `gv-…` đang trong phòng):
  `{danhTinh, hoTen, thieu, tu, hetLuc, ketQua}` với `ketQua` = `vi-pham` | `bat-lai` | `da-roi` (em rời lớp, bỏ theo dõi) | `moi-ra`.
  Kèm tin chat phạm vi `nguoi-day` từ "Nhắc thiết bị" (`LuatChat.NhacThietBi`), mỗi em tối đa một tin "đã tắt" / 2 phút; tin "đã bị cho
  ra" luôn gửi. Chat của lớp vẫn xoá khi kết thúc lớp như mục 45.
- Học sinh tự báo "đang tắt" được tin ngay (bất lợi cho chính em). Báo "đã bật lại" thì máy chủ hỏi LiveKit; chỉ bỏ vi phạm khi LiveKit
  cũng thấy em phát đủ. Không có cách tự báo để kéo dài thời gian chờ: `tu` chỉ đặt lúc vi phạm bắt đầu.
- `moi-ra`: trình duyệt tự xin ra đúng `choGiay`. Máy chủ tự cho ra khi đã tắt quá `choGiay + 15 s` (trình duyệt sửa đổi / treo), nên
  thực tế muộn nhất khoảng `choGiay + 15 s + một chu kỳ quét`. Cho ra = gửi `thiet-bi-moi-ra` tới em, đợi 1 s, `RemoveParticipant` ở mọi
  phòng của lớp. **Không** thêm vào `BiMoiRa`: em vào lại được, nhưng phòng chờ bắt bật lại. Máy chủ ghi em vào `RaViThietBi`
  (bỏ khi thấy em phát đủ): trình duyệt sửa đổi vào lại không bật thì chỉ được chờ `ChoLucVaoLai` (10 s) rồi bị gỡ ngay ở lần quét kế,
  không được thêm `choGiay`.
- Đổi cài đặt sang `moi-ra` hoặc đổi `choGiay` (khi đang `moi-ra`) lúc có em đang tắt: hạn của em tính lại từ lúc đổi
  (`ViPhamThietBi.HanTu`; `tu` vẫn là lúc bắt đầu tắt), gửi lại tin `vi-pham` có `hetLuc` mới cho người dạy; trình duyệt em cũng đặt lại
  mốc đếm ngược khi nhận metadata mới — em được đủ `choGiay` giây như hộp xác nhận ghi, không bị cho ra ngay. `RaViThietBi` xoá khi đổi.
- `canh-bao`: chỉ báo, không gỡ ai (như trước, kèm báo người dạy).

### 56.4 Trang giáo viên

Tin `thiet-bi` → nhật ký (⚠), thông báo nổi, thẻ học sinh có huy hiệu "⚠ tắt camera · ra lúc HH:MM:SS" và viền "thiếu" (chỉ tính thiết bị
bắt buộc). `GET /thiet-bi` lúc vào lớp và khi kết nối lại lấy danh sách đang vi phạm (tin có thể đã lỡ). Máy chủ gửi tin vào mọi phòng
của lớp mà người dạy nối cả phòng chính lẫn phòng nhóm, nên `nhanThietBi` bỏ tin trùng (cùng `ketQua`, `tu`, `hetLuc`, `thieu` với tin
gần nhất của em đó).

Thử: `BatBuocThietBiTests` (luật, kiểm dữ liệu PUT, lưu file, metadata, quyền, quét LiveKit: muted, mới vào, bật lại, rời lớp, cho ra
sau `choGiay + 15 s` không cấm vào lại, tự báo có hỏi LiveKit, `hetGio`, giới hạn tần suất, `DongHoLop` gọi kiểm, các trang nạp script);
`nhan-dien-web/test/bat-buoc-thiet-bi.test.mjs` (hàm thuần, mặc định khớp C#).
## 57. Câu hỏi trắc nghiệm / bình chọn nhanh trong lớp

Người dạy hỏi nhanh cả lớp (kể cả học sinh đang ở phòng nhóm), học sinh trả lời trên thẻ nổi, người dạy thấy kết quả trực tiếp.
Dùng lại đúng cơ chế sẵn có: REST để ghi (máy chủ kiểm quyền / dữ liệu) + `SendData` của LiveKit qua `DieuPhoiLop.Gui` (mọi phòng của lớp,
lọc theo danh tính) để đẩy xuống; không thêm kênh mới.

### 57.1 Dữ liệu (`Lop/CauHoiNhanh.cs`)

- `KhoCauHoi`: **chỉ trong bộ nhớ, chỉ trong buổi** (như chat). Kết thúc lớp (`DongHoLop.KetThuc`) gọi `XoaLop`. Không ghi đĩa: máy chủ khởi
  động lại giữa buổi thì mất câu hỏi của buổi đó (chat thì còn). Lớp không được kết thúc đúng cách (không đang mở, hoạt động cuối cũ hơn 6 giờ)
  thì bỏ khi đọc lại. Lớp đã kết thúc (dấu `DaKetThuc`) → tạo câu 410.
- Câu hỏi: `noiDung` ≤ 300 ký tự; 2–6 lựa chọn, mỗi lựa chọn 1–100 ký tự, không trùng (không phân biệt hoa thường); `nhieuDapAn`;
  `dapAnDung` (chỉ số; rỗng = **bình chọn**; câu một đáp án tối đa một đáp án đúng); `henGiay` null/0 hoặc 10–600; `anKetQua`.
  Tối đa **một câu đang mở** mỗi lớp (409; câu đã tới giờ hẹn không chặn) và 100 câu mỗi buổi.
- Trả lời: danh tính lấy từ cookie (không ai trả lời hộ), chỉ học sinh đang học trong lớp (`HocSinhDangHoc`: bị mời ra 403, lớp kết thúc 410),
  chọn đúng 1 (câu một đáp án) hoặc ≥ 1 không lặp; gửi lại là đổi đáp án (câu thi đua mục 59: chỉ gửi một lần, lần hai 409); câu đã đóng / đã tới giờ hẹn → 409; 10 lần / 10 s / người → 429.
- Chấm: đúng khi chọn đúng y tập đáp án đúng (thiếu hay thừa đều sai); bình chọn không chấm.
- Đóng: người dạy bấm, hoặc tới giờ hẹn (hẹn giờ chạy nền + mọi thao tác câu hỏi đều đóng câu quá giờ trước, nên không phụ thuộc hẹn giờ).
  Tự đóng ghi `dongLuc` = giờ hẹn, `tuDong = true`.

### 57.2 Ai thấy gì

| | Học sinh (đang mở) | Học sinh (đã đóng) | Người dạy |
|---|---|---|---|
| Câu hỏi, lựa chọn, hẹn giờ, là bình chọn hay không | ✅ | ✅ | ✅ |
| Đáp án đúng | ❌ | ✅ | ✅ |
| Lựa chọn của mình, đúng / sai | lựa chọn của mình | ✅ | — |
| Số em chọn từng lựa chọn | ❌ | ✅ trừ khi `anKetQua` | ✅ luôn |
| Ai chọn gì, ai chưa trả lời | ❌ | ❌ | ✅ |

### 57.3 API và tin LiveKit

| | Ai | |
|---|---|---|
| `GET /api/lop/{id}/cau-hoi` | mọi người trong lớp | học sinh: `{hienTai}` câu mới nhất (đang mở hoặc đã đóng, kèm `cuaToi`, `dung`) — vào muộn / kết nối lại / chuyển phòng nhóm đều gọi lại; người dạy: `{ds}` mọi câu của buổi |
| `POST /api/lop/{id}/cau-hoi` | người dạy | `{noiDung, luaChon[], nhieuDapAn, dapAnDung[], henGiay, anKetQua}` → `CauHoiGvDto` |
| `POST /api/lop/{id}/cau-hoi/{cauHoiId}/tra-loi` | học sinh | `{chon: [i]}` → `CauHoiHsDto` của em |
| `POST /api/lop/{id}/cau-hoi/{cauHoiId}/dong` | người dạy | đóng + công bố; đóng lần hai trả trạng thái, không phát lại |
| `GET /api/lop/{id}/cau-hoi/csv` | người dạy | CSV UTF-8 có BOM: mỗi câu × mỗi học sinh trong danh sách lớp (cả em chưa trả lời); ô bắt đầu `= + - @` thêm `'` |

Tin: `cau-hoi` (mọi người mọi phòng, `CauHoiHsDto` không phần riêng — khi mở không có `dapAnDung`, `ketQua`), `cau-hoi-gv` (người dạy,
đủ dữ liệu, lúc tạo / đóng), `cau-hoi-tl` (người dạy, `{id, traLoi}` mỗi lần một em trả lời). Người dạy nối nhiều phòng nhận trùng tin: trang
gộp theo `id` / danh tính nên không sao.

### 57.4 Giao diện (`wwwroot/cau-hoi.js`, nạp trước `hoc-vien.js` / `giao-vien.js`)

- Người dạy: tab bên "Câu hỏi" (và nút "Câu hỏi" góc phải thanh dưới). Mẫu nhanh **Đúng / Sai**, **A / B / C / D**, **Em hiểu chưa?**
  (Hiểu rồi / Chưa hiểu, bình chọn). Ô "Đúng" cạnh từng lựa chọn, "Cho chọn nhiều đáp án", "Ẩn kết quả cả lớp với học sinh", hẹn giờ
  (không / 15 / 30 / 60 / 120 giây; câu thi đua mục 59 bắt buộc hẹn giờ). Câu đang mở: đếm ngược, `n/tổng đã trả lời` (tổng = danh sách lớp), biểu đồ thanh HTML, ai chọn gì, ai chưa trả lời,
  nút "Đóng & công bố kết quả". Các câu cũ thu gọn bên dưới; "⬇ Tải CSV".
- Học sinh: thẻ nổi góc dưới trái sân khấu (không che giữa màn hình thầy cô), thu nhỏ được; chọn rồi "Gửi" / "Đổi đáp án". Đóng → thẻ tự mở,
  hiện đúng / sai của em, đáp án đúng, biểu đồ (nếu không ẩn), nút ✕ để tắt.
- Chế độ thử: câu hỏi không phụ thuộc buổi học (chạy cả khi `Buoi = null`).

Thử: `CauHoiTests` (kiểm dữ liệu, chấm, ẩn đáp án trước khi đóng, ẩn kết quả, đổi đáp án, 409 khi đã đóng / hết giờ, một câu đang mở, 410 sau
kết thúc, dọn buổi cũ, quyền, tin LiveKit tới cả phòng nhóm và người nhận đúng, tự đóng khi hết giờ, giới hạn tần suất, CSV, kết thúc lớp xoá —
chế độ thử ngoài giờ).

## 58. Điện thoại / máy tính bảng (không chia sẻ được màn hình)

Trình duyệt trên điện thoại và máy tính bảng (Safari iOS / iPadOS, Chrome Android) không có `getDisplayMedia`: không chia sẻ được màn
hình. Trước đây lớp bắt buộc màn hình (mục 56) thì em dùng điện thoại kẹt ở phòng chờ, nút "Chia sẻ" báo lỗi khó hiểu. Nay có thông báo rõ,
và giáo viên chọn được cho phép hay không.

### 58.1 Cài đặt và luật

- Cài đặt thiết bị của lớp (mục 56.1) thêm `choDiDong` (mặc định `false`; file cũ thiếu trường = `false`). Metadata `thietBi`, `GET` / `PUT
  /thiet-bi` thêm `choDiDong`. Chỉ có nghĩa khi `manHinh = true`.
- Thiết bị "di động" = trình duyệt không có `navigator.mediaDevices.getDisplayMedia` trong ngữ cảnh an toàn
  (`BatBuocThietBi.chiaSeManHinhDuoc`; ngoài HTTPS thì không biết được nên coi như máy tính). Học sinh tự khai lúc vào:
  `POST /api/lop/{id}/vao?diDong=true`.
- Yêu cầu riêng từng em (`ThietBiLop.Cua(diDong)` ↔ `BatBuocThietBi.cuaToi`): em di động + `choDiDong` + `manHinh` → bỏ `manHinh`
  (camera vẫn theo lớp). Áp dụng ở mọi chỗ xét vi phạm: phòng chờ, `kiemThietBi`, `/thiet-bi/bao`, `Quet`, bỏ vi phạm khi đổi cài đặt.
- Chặn (`ThietBiLop.ChanDiDong` ↔ `BatBuocThietBi.chanDiDong`): em di động + `manHinh` + **không** `choDiDong` → `/vao` trả **403** với
  `LuatThietBi.LoiDiDong` (bản JS `LOI_DI_DONG`, test kiểm hai bản giống nhau).

### 58.2 Báo người dạy

- `LopDangHoc.DiDong` (danh tính → họ tên) giữ em nào đang vào bằng di động. Mỗi lần `/vao` máy chủ gọi `GiamSatThietBi.GhiDiDong`; chỉ
  khi **đổi** (vào lần đầu bằng điện thoại, hoặc đổi máy) mới gửi tin `thiet-bi` với `ketQua` = `di-dong` | `may-tinh` (`thieu: []`).
  Chuyển sang điện thoại còn có tin chat phạm vi `nguoi-day` từ "Nhắc thiết bị": "{tên} vào lớp bằng điện thoại / máy tính bảng nên không
  chia sẻ màn hình (lớp đang cho phép)."
- `GET /thiet-bi` của người dạy thêm `diDong: [{danhTinh, hoTen}]` (vào lớp / kết nối lại).
- Trang giáo viên: thẻ học sinh hiện "📱 Điện thoại" thay huy hiệu "Màn hình", không tính viền "thiếu" màn hình cho em đó; nhật ký ghi lúc
  em vào bằng điện thoại / đổi sang máy tính. Menu "Thiết bị học sinh" thêm ô **"Cho học sinh dùng điện thoại, máy tính bảng (không chia sẻ
  màn hình)"**, tắt (mờ) khi không bắt màn hình.
- Đổi `choDiDong` từ bật sang tắt giữa giờ: em di động đang trong lớp thành thiếu màn hình → vi phạm như mục 56 (cảnh báo / cho ra), trang
  em hiện "Lớp cần vào bằng máy tính" (không có nút "Bật lại", vì bật không được). Bật lại `choDiDong` thì bỏ vi phạm.

### 58.3 Trang học sinh

- Phòng chờ, khối `#bao-di-dong`: lớp chặn → "📱 Lớp này cần vào bằng máy tính" + `LOI_DI_DONG` (nền cảnh báo, nút "Vào lớp" tắt); lớp
  cho phép / không bắt màn hình → "📱 Bạn đang dùng điện thoại / máy tính bảng" + thầy cô sẽ thấy. Ô xem màn hình ẩn; nút màn hình tắt,
  ghi "2. Không chia sẻ được màn hình" (ngắn để vừa một hàng 375 px).
- Thanh dưới: chỉ báo màn hình ghi "(thiết bị này không chia sẻ được)".

### 58.4 Giả mạo

Trình duyệt máy tính sửa được để tự khai `diDong=true` và vào không chia sẻ màn hình. Chấp nhận: `choDiDong` mặc định tắt (lúc đó khai di
động chỉ khiến em bị chặn), và khi bật thì người dạy luôn thấy "📱" trên thẻ em, kèm tin chat — thầy cô thấy em đang dùng máy tính (qua
camera) mà hiện 📱 thì xử lý được. Khai di động không làm giảm yêu cầu camera.

Thử: `BatBuocThietBiTests` (luật miễn / chặn và lời báo — chưa có test HTTP cho `/vao` vì cần LiveKit, báo người dạy một lần rồi `may-tinh` khi vào lại bằng máy tính,
em điện thoại không bị bắt màn hình khi lớp cho phép, thôi cho phép giữa giờ thì thành thiếu / bật lại thì bỏ, em máy tính vẫn bị bắt màn
hình, trang nạp `diDong`); `nhan-dien-web/test/bat-buoc-thiet-bi.test.mjs` (`chiaSeManHinhDuoc`, `cuaToi`, `chanDiDong`, `moTaCaiDat`,
`LOI_DI_DONG` khớp C#). Đã xem phòng chờ trên Chrome giả lập 375×812 (bỏ `getDisplayMedia`) cả hai chế độ; chưa thử trên điện thoại thật.

## 59. Thi đua kiểu Kahoot trong câu hỏi nhanh

Câu hỏi nhanh (mục 57) thêm chế độ **thi đua**: trả lời đúng càng nhanh càng nhiều điểm, đóng câu thì cả lớp thấy bảng xếp hạng của buổi.
Không thêm kênh, không thêm API: vẫn `POST /cau-hoi`, `/tra-loi`, `/dong`, `GET /cau-hoi` và các tin `cau-hoi*` của mục 57.3.

### 59.1 Luật (`LuatCauHoi`, `Lop/CauHoiNhanh.cs`)

- Tạo câu: `tinhDiem: true` (vắng = câu thường). Câu thi đua **phải có đáp án đúng** và **phải hẹn giờ** (thiếu → 400).
- Điểm (`LuatCauHoi.Diem`): sai / thiếu / thừa đáp án → 0; đúng → `1000 × (1 − t / (2 × hẹn giờ))`, làm tròn, `t` = giây từ lúc mở câu tới lúc
  **máy chủ nhận** (kẹp 0..hẹn giờ). Đúng ngay: 1000; đúng sát giờ: 500. Điểm tính một lần lúc nhận, lưu trong `TraLoiCauHoi.Diem`.
- **Chỉ gửi một lần**: gửi lại câu thi đua → 409 (câu thường vẫn đổi đáp án được tới khi đóng). Không có đồng hồ trình duyệt tham gia.
- Bảng xếp hạng (`LuatCauHoi.BangXepHang`): cộng điểm các câu thi đua **đã đóng** của buổi (câu đang mở không tính, để không lộ đúng / sai),
  chỉ em đã trả lời ít nhất một câu thi đua. Xếp theo điểm, rồi số câu đúng; cùng cả hai thì cùng hạng (1, 1, 3); tên chỉ để sắp thứ tự.
  Chỉ trong bộ nhớ như câu hỏi: kết thúc lớp là xoá.

### 59.2 Ai thấy gì (thêm vào bảng mục 57.2)

| | Học sinh (đang mở) | Học sinh (đã đóng) | Người dạy |
|---|---|---|---|
| Điểm của mình | ❌ (lộ đúng / sai) | ✅ `diem` | ✅ điểm từng em (`traLoi[].diem`) |
| Top 5 bảng xếp hạng (họ tên + điểm, **không** danh tính) | ❌ | ✅ trừ khi `anKetQua` | ✅ cả bảng, kèm số câu đúng |
| Hạng của mình | ❌ | ✅ `bangXepHang.toi` (cả khi `anKetQua`) | — |

`CauHoiHsDto` thêm `thiDua`, `diem`, `bangXepHang {top, soNguoi, soCau, toi}`; tin `cau-hoi` phát cả lớp có `top` nhưng `diem` và `toi` luôn
null. `CauHoiGvDto` thêm `thiDua`; `TraLoiCauHoi` thêm `diem`; `GET /cau-hoi` của người dạy thêm `bangXepHang: [{hang, danhTinh, hoTen, diem, soDung}]`.
CSV thêm cột cuối "Điểm thi đua" (câu thi đua: em chưa trả lời ghi 0), cột "Loại" có tiền tố "Thi đua · ".

### 59.3 Giao diện (`wwwroot/cau-hoi.js`)

- Người dạy: ô "🏆 Thi đua: tính điểm theo tốc độ, mỗi em gửi một lần" (chỉ bật được khi đã đánh dấu đáp án đúng; bật thì tự hẹn 30 giây và
  bỏ lựa chọn "Không hẹn giờ"; hẹn giờ thêm 15 giây), mẫu nhanh "🏆 Thi đua A/B/C/D". Khối "🏆 Bảng xếp hạng thi đua" (cả bảng, số câu đúng)
  dưới ô soạn câu; tải lại `GET /cau-hoi` mỗi khi một câu thi đua vừa đóng. Danh sách "ai chọn gì" ghi điểm từng em.
- Học sinh: dòng "🏆 Thi đua…" trên câu; gửi xong thì khoá lựa chọn, ghi "chờ thầy cô công bố". Đóng: "✓ Bạn trả lời đúng! +870 điểm", top 5
  (🥇🥈🥉, dòng của mình có viền) và "Bạn: hạng 2/4 · 1.720 điểm". Tin cả lớp không có hạng riêng nên trang gọi `GET /cau-hoi` **một lần**
  mỗi câu, rải ngẫu nhiên trong 1,5 s để cả lớp không gọi cùng lúc.

Thử: `CauHoiTests` (thiếu đáp án đúng / hẹn giờ → 400, điểm theo giây và làm tròn, sai / thiếu đáp án = 0, câu thường không điểm, JSON
`tinhDiem`, chỉ gửi một lần, điểm lúc máy chủ nhận, bảng xếp hạng chỉ tính câu đã đóng, cùng hạng, tin cả lớp có top không danh tính, hạng
riêng qua GET, `anKetQua` bỏ top nhưng giữ hạng mình, câu thường sau đó không có bảng, CSV). Trang: đã chạy `cau-hoi.js` thật trên Chrome với
API giả (khoá sau khi gửi, một lần hỏi hạng, thân `POST` có `tinhDiem`); chưa thử với LiveKit và nhiều học sinh thật.
