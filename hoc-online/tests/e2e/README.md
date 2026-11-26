# Thử hoc-online từ đầu đến cuối (Chrome thật)

Bộ thử dùng [Playwright](https://playwright.dev) (`playwright-core` 1.56.1, không tải trình duyệt riêng) điều khiển
**Google Chrome đã cài trên máy** với camera / micro / màn hình giả
(`--use-fake-device-for-media-stream --use-fake-ui-for-media-stream --auto-select-desktop-capture-source="Entire screen"`).
Mỗi người (gv1, hs1, hs2, hs3) một browser context riêng (cookie riêng), cùng vào lớp "Python tối T3" của QLĐT giả.

## Cần có

- Node 18+ và Google Chrome ở `/Applications/Google Chrome.app` (khác thì đặt `CHROME=/đường/dẫn/chrome`).
- .NET SDK (chạy `dotnet run` máy chủ), Python 3 (QLĐT giả `../qldt-gia/qldt_gia.py`).
- LiveKit + egress đang chạy: `docker compose -f hoc-online/livekit/compose.yaml up -d`.

## Chạy

```bash
cd hoc-online/tests/e2e
npm install          # lần đầu
node chay.mjs        # hoặc: npm test
```

`chay.mjs` build máy chủ (`dotnet build --artifacts-path /private/tmp/claude-502/v3-e2e`, không đụng `bin/obj` của project),
tự bật QLĐT giả (cổng 18081) và máy chủ hoc-online (chạy file dll, cổng 3391, thư mục dữ liệu tạm, khoá tích hợp `khoa-gia`,
lịch rút ngắn `--LichHoc:ChuKyGiay=1 --LichHoc:GiuLichGiay=0 --LichHoc:TuKetThucSauPhut=0.5 --LichHoc:CanhBaoTruocPhut=0.25`,
`--Qldt:GiuBoNhoGiay=3 --BangTrang:NetToiDa=40`), chạy hết kịch bản trong `kich-ban.mjs`, in bảng ĐẠT / HỎNG rồi tắt cả hai.
Mất khoảng 8–9 phút (bản 2 ~4 phút; bản 3 có đợi mở lớp ~25 giây, tự ghi hình, tự kết thúc ~40 giây, thử lại 503 ~20 giây,
hai lần khởi động lại máy chủ; bản 4 + 6 ~5 phút với hai lần khởi động lại nữa — cả bộ ~13–14 phút). (v6) Không còn sidecar nhận diện:
AI chạy trong trình duyệt học sinh; kịch bản cần mô hình thật (32, 45, phần "nhẹ" của 48) tự in "BỎ QUA" nếu chưa tải
`wwwroot/lib` (`node hoc-online/nhan-dien-web/tai-mo-hinh.mjs`). Mã thoát 0 = mọi kịch bản đạt.

| Biến môi trường | Ý nghĩa |
| --- | --- |
| `HOC_ONLINE_URL=http://localhost:3391` | Dùng máy chủ đang chạy sẵn (phải trỏ vào QLĐT giả), không tự bật |
| `CONG`, `CONG_QLDT` | Đổi cổng máy chủ (3391) / QLĐT giả (18081) |
| `HIEN=1` | Mở Chrome có giao diện để xem |
| `CHROME` | Đường dẫn Chrome |
| `CHI=16,23b,25` | Chỉ chạy các kịch bản này (kịch bản bản 3 tự đăng nhập, tự đặt buổi nên chạy riêng được; bản 2 phụ thuộc nhau) |
| `BUILD` | Thư mục `--artifacts-path` khi build máy chủ |
| `THAM_SO` | Tham số cấu hình thêm cho máy chủ thử, vd `THAM_SO='--LiveKit:UrlTrinhDuyet=ws://localhost:7880'` khi tên miền LiveKit công khai lỗi mà đường hầm cục bộ còn chạy |
| `QLDT_URL` | API của QLĐT giả (mặc định `http://localhost:${CONG_QLDT}/api/v1`), cho API `/_thu` |

Kết quả: `ket-qua/ket-qua.json`, log máy chủ `ket-qua/may-chu.log`, ảnh chụp mọi trang khi một kịch bản hỏng
(`ket-qua/<số>-<người>.png`). Thư mục `ket-qua/` và `node_modules/` không đưa lên git.

Không đụng cổng 3300 / 4300 (web thật), không đụng cơ sở dữ liệu. File ghi hình thử (ở
`hoc-online/livekit/ghi-hinh/CodeDream/<lớp>/`) bị xoá ngay sau khi kiểm.

## Kịch bản

| # | Kiểm |
| --- | --- |
| 1 | Sai mật khẩu báo lỗi; "Ghi nhớ" → cookie bền ~30 ngày, không ghi nhớ → cookie phiên (HttpOnly, SameSite=Lax); phụ huynh → 403; mở `/lop/{id}` khi chưa đăng nhập → đăng nhập → về đúng lớp |
| 2, 2b | Tên học sinh lấy từ hồ sơ học viên QLĐT, không có ô nhập tên; giáo viên thấy đúng tên; `setName` của học sinh bị LiveKit chặn |
| 3 | Phòng chờ: chỉ vào được khi đã bật cam + chia sẻ toàn màn hình (`displaySurface=monitor`) |
| 4 | Giáo viên thấy đủ 3 thẻ, em chưa vào hiện "Chưa vào lớp", thẻ cập nhật khi các em vào |
| 5 | Kiểm tra cả lớp → ảnh màn hình + cam; xem trực tiếp màn hình (videoWidth > 0); không ai xem thì học sinh ngừng gửi (dynacast, < 2 KB/s) |
| 6 | Học sinh không nhận được màn hình / cam của bạn ở lớp chính (`permissionStatus = not_allowed`) |
| 7 | Mic: bật → thẻ báo; giáo viên Tắt mic; Mời nói → hộp mời; Khoá mic → nút mic học sinh bị khoá |
| 8 | Chuyển tab và giơ tay (REST `trang-thai`) hiện trên thẻ + nhật ký; Hạ tay |
| 9 | Chat cả lớp / chỉ giáo viên / riêng / tắt (máy chủ 403), không trùng tin, XSS hiện thành chữ |
| 10 | Chia nhóm: học sinh chuyển phòng **không** gọi lại `getDisplayMedia` (cùng `MediaStreamTrack`), cùng nhóm thấy cam nhau, vẫn không xem được màn hình nhau; giáo viên đổi tab phòng, chụp + xem trực tiếp học sinh ở phòng nhóm; kết thúc nhóm → về lớp chính |
| 10b | Chia nhóm 1 phút: hết giờ máy chủ tự gom về lớp chính |
| 11 | Ghi hình: học sinh thấy "Đang ghi hình"; dừng → file MP4 > 100 KB tải được (Range 206, học sinh 403); xoá file thử |
| 12 | Mời ra → học sinh thấy thông báo, vào lại bị 403; Cho vào lại → vào được |
| 13 | Kết thúc lớp → mọi người thấy "Lớp học đã kết thúc", cam tắt |
| 14 | Cam của mình như gương (`matrix(-1, 0, 0, 1, 0, 0)`) ở phòng chờ và ô "Bạn"; giáo viên thấy cam học sinh đúng chiều |
| 15 | Không có lỗi trang / lỗi console nào (trừ 401 lần đầu của `/api/toi` và các lỗi 401/403 mà kịch bản cố ý gây ra) |

Bản 3 (`docs/thiet-ke.md` mục 20.3; mỗi kịch bản tự đặt buổi qua `/_thu/buoi` của QLĐT giả rồi kết thúc lớp):

| # | Kiểm |
| --- | --- |
| 16 | Buổi bắt đầu sau 15 phút 25 giây: `/vao` 423 `chua-mo` (hs1, gv1) với đúng lời khoá; phòng chờ hiện giờ học, lời khoá, `#dem-mo` đếm ngược, nút "Lớp chưa mở" khoá cả khi đã bật cam + màn hình; trang giáo viên khoá; admin1 vào được ("Ngoài giờ học (quản trị)"); tới giờ mở gv1 tự vào lớp, nút hs1 tự mở + thông báo |
| 17 | Chỉ có buổi ngày mai (+ buổi hủy hôm nay) → "Hôm nay lớp không có buổi học. Buổi tiếp theo: …"; buổi hôm nay đã qua giờ tự kết thúc → "Buổi học hôm nay đã kết thúc. …" ở cả hai trang |
| 17b | Chế độ thử (mục 12.5): gv1, hs1 `PUT`/`POST /api/che-do-thu` → 403, admin thiếu `X-Requested-With` → 403; chỉ có buổi ngày mai → hs1 `/vao` 423; admin1 bật công tắc ở "Lớp của tôi" (dải vàng) → hs1 (phòng chờ + trong lớp có dải vàng) và gv1 ("Ngoài giờ học (chế độ thử)") vào lớp; 5 giây sau không tự kết thúc, `diem-danh` `khong-co-buoi`, không tự ghi, QLĐT giả `/_thu/tong-ghi` không tăng; Kết thúc lớp → vào lại lượt mới được; admin1 tắt → hs1, gv1 `/vao` 423 `khong-co-buoi`, phòng chờ khoá lại |
| 18 | "Buổi học: {thứ dd/MM · HH:mm–HH:mm}" (kịch bản tự tính từ `ngay_gio`/`ket_thuc`, giờ +07) ở phòng chờ, thanh trên học sinh + giáo viên, "Còn mm:ss tới giờ học"; vào trước giờ → QLĐT `co_mat` "Có mặt (lớp online)", `gio_vao` đúng lúc vào; kết thúc trước giờ học → không chốt |
| 19 | Buổi bắt đầu 3 phút trước: hs1 vào → QLĐT `tre` "Muộn 3 phút (lớp online)"; bảng Điểm danh "Muộn 3 phút (HH:mm)" ✓, thẻ "Muộn 3'"; vào lại → giờ vào, ghi chú, số lần ghi không đổi |
| 20 | hs3 có phép do người ghi → "Có phép (QLĐT)", ô khoá; tích / bỏ tích Có phép hs2 → QLĐT `co_phep` / xoá dòng; Kết thúc lớp → hs2 `vang` "Không vào lớp (lớp online)", hs3 giữ nguyên, báo vắng đúng 1 lần, buổi `da_day`; mở lại + kết thúc lần nữa → QLĐT không đổi |
| 21 | QLĐT 503 hai lần → ⏳ rồi tự ✓; 409 → ⚠ với lời QLĐT, không tự gửi lại; "Ghi lại sang QLĐT" → ✓ |
| 22 | QLĐT 503 lúc hs2 vào, khởi động lại máy chủ → dòng hs2 được gửi lại, giờ vào hs1 giữ nguyên; kết thúc lớp sau khởi động lại → chốt đủ (hs3 vắng); khởi động lại lần nữa → hs1 `/vao` 410 |
| 23 | Buổi bắt đầu sau 25 giây, gv1 + hs1 trong lớp → tới giờ tự ghi (`ghiTuDong`, hs1 thấy "Đang ghi hình (tự động)"), không sớm; gv1 dừng → 4 chu kỳ sau không tự bật lại; file `buoi-{yyyyMMdd-HHmm}_….mp4` > 100 KB, `buoiLuc`; xoá file thử |
| 23b | gv1 vào sau giờ bắt đầu → tự ghi trong vài giây; Kết thúc lớp → egress dừng (file kê khai `.json`); xoá file thử |
| 24 | Buổi hết giờ ngay (tự kết thúc sau 30 giây): dải "Lớp sẽ tự kết thúc lúc HH:mm (còn 00:ss)" ở cả hai trang, rồi "Lớp học đã kết thúc (hết giờ học)"; QLĐT đã chốt (hs2, hs3 vắng, `da_day`); gv1 `/vao` → 423 `het-buoi` |
| 25 | Bảng trắng: gv1 vẽ → hs1 (1280×720) và hs2 (800×600) có điểm ảnh đỏ ở cùng toạ độ chuẩn hoá; hs3 vào sau thấy đủ; hs1 POST nét → 403 tới khi bật "Cho học sinh vẽ", rồi vẽ được (gv1 + hs2 thấy); hs1 gửi tẩy / chữ → 403; Hoàn tác chỉ xoá nét của mình; tẩy, "Xoá nét học sinh", chữ có `<img onerror>` (không tạo thẻ, không chạy), "Xoá hết", nét thứ 41 → 413; tắt bảng → sân khấu học sinh `cam-gv` |
| 26 | gv1 chia sẻ màn hình → sân khấu hs1, hs2 `man-hinh-gv`: video lớn, đúng track màn hình gv1, không lật; cam gv1 ở dải bên; sân khấu gv1 hiện màn hình của mình; bảng bật vẫn ưu tiên màn hình; dừng chia sẻ → `bang`; tắt bảng → `cam-gv` |
| 27 | "📽 Trình chiếu" hs1 → sân khấu hs2 `trinh-chieu` = track màn hình hs1, `#tt-trinh-chieu`; hs1 thấy dải "đang được chiếu" + màn hình mình; hs2 vẫn `not_allowed` với cam hs1, màn hình hs3; gv1 chia sẻ màn hình vẫn không đè trình chiếu; Dừng → `cam-gv`, màn hình hs1 lại `not_allowed`; chia nhóm → `trinhChieu` null; trình chiếu hs3 đã rời lớp → 409 |
| 28 | Buổi có `giao_vien_thay = gv2`: "Lớp của tôi" của gv2 có lớp + "Đang học · …", vào bằng giao diện giáo viên, khoá mic → hs1 bị khoá; bỏ dạy thay → gv2 không còn lớp, `/vao` 404 |
| 29 | Bản 3 không có lỗi trang / console (trừ lỗi cố ý 423 / 409 / 403 / 413 / mất kết nối lúc khởi động lại) |

Bản 4 + Bản 6 — giám sát AI (`docs/thiet-ke.md` mục 32.4, 50.2). Mọi mô hình chạy trong trình duyệt học sinh (MobileCLIP-S0 + PP-OCRv4
qua onnxruntime-web, MediaPipe trong Worker); máy chủ chỉ nhận nhãn + số (JSON) và xin **một** ảnh bằng chứng khi đã tạo cảnh báo.
`chay.mjs` chạy máy chủ với chu kỳ rút ngắn (`--NhanDien:ChuKyManHinhGiay=3 --NhanDien:ChuKyNheGiay=6 --NhanDien:ChuKyCamGiay=3
--NhanDien:MauCamGiay=1 --NhanDien:VangMatGiay=6 --NhanDien:NhinNgoaiGiay=6 --NhanDien:TabAnGiay=6 --NhanDien:MatTinHieuGiay=15
--NhanDien:ChanLapPhut=0.2 --NhanDien:HanAnhGiay=10 --NhanDien:HeSoMayYeu=10 --NhanDien:ChatGomGiay=1 --NhanDien:ChatToiDaMoiPhut=30`).
hs1 chia sẻ một **canvas** vẽ trang giả (`man-hinh-gia.mjs`: VS Code, game "Roblox", YouTube) thay cho "Entire screen" giả của Chrome.
Kịch bản cần nhãn có kiểm soát chặn `/ai/man-hinh` của trang (`page.route` → `{xuLy:'bo-qua', canAnh:false}`, vẫn ghi lại mẫu trang gửi)
rồi gửi mẫu JSON tay bằng cookie học sinh; ảnh bằng chứng tay là JPEG canvas nhỏ. Camera hs1 bị chặn thư viện MediaPipe
(`tat: thieu-thu-vien`, bỏ luật camera) để trạng thái chỉ theo màn hình; hs2 dùng camera giả (không có mặt).

| # | Kiểm |
| --- | --- |
| 30 | (v7) Lớp chưa cài đặt → tự bật: `tt.ai.giamSat = true` (metadata không có `baoChat`), `#dai-ai` hiện, `/ai/cau-hinh` `bat:true`; nút `#nut-ai` xanh (`aria-label` "AI"), menu ⋯ không còn công tắc AI, bảng `#menu-ai`: giám sát ✓, làm game ✗, báo chat ✓; Escape / mở menu ⋯ đóng bảng; người dạy tắt → nút hết xanh, `#dai-ai` ẩn, `#ai-bao-chat` khoá, 7 s không gửi mẫu, `POST /ai/man-hinh` (JSON) tay → 409 |
| 31 | gv1 bật lại "Giám sát AI" (bảng nút AI) → `#ai-bao-chat` mở khoá + bật sẵn; hs1 thấy `#dai-ai`, hs2 (phòng chờ) thấy `#bao-ai` với chữ bản 6 (AI chạy trên máy, hình không gửi đi…); mẫu trang là JSON ≤ 4096 B, khoá ⊆ mục 43.1, không trường chữ OCR, `tuKhoa` ⊆ `cau-hinh.json`; không có `/anh` |
| 32 | (mô hình thật) Màn hình VS Code → mẫu trang `nhan` ∈ {code, hoc-code, tai-lieu}, thẻ `ai-nhan[data-trang-thai=hoc]` + đoạn xanh, không cảnh báo, không yêu cầu `/anh` |
| 33 | 2 mẫu `game` tay → mẫu 1 `canAnh:false`, mẫu 2 `canAnh:true`; `li.ai-canh-bao[data-loai=man-hinh-choi]` "Đang chờ ảnh…" (`choAnh:true`), thẻ `choi`; upload JPEG `/ai/man-hinh/{maMau}/anh` → 200 `{canhBao:[id]}`, ảnh hiện + tải được + file trên đĩa; upload lần 2 / `maMau` lạ / mẫu không xin → 404; hs1 GET `/ai`, `/ai/anh/…`, đánh giá, cài đặt → 403 |
| 34 | Đúng → `du-lieu/nhan-dien/nhan/game/{lop}-{id}.jpg` + manifest `dung: true` (có `moHinh`, không họ tên); sửa → Sai "Viết code" → file sang `nhan/code/`, manifest thêm dòng |
| 35 | "Lớp học làm game": 16 s mẫu `game` → không cảnh báo, trạng thái `hoc`; mẫu `video` → cảnh báo `video` |
| 36 | hs2 vào lớp, camera giả không có mặt, MediaPipe trong Worker → cảnh báo `khong-thay-mat`, thẻ `vang-mat`; `/ai/cam` chỉ số đếm (+ `bac`, `soMauMat`, `thieu`) (thiếu thư viện → BỎ QUA) |
| 37 | hs3 bị chặn `/lib/onnxruntime-web-1.31.1/**` (404) → mẫu `bac:"tat", lyDo:"thieu-thu-vien"`, thẻ `span.ai-may[data-ly-do=thieu-thu-vien]` "Máy chủ thiếu mô hình AI", không `tab-an`, hs3 vẫn trong lớp đủ Cam + Màn hình |
| 45 | (mô hình thật) Kịch bản sửa phản hồi một mẫu trang thành `canAnh:true` → trang gửi `POST /ai/man-hinh/{maMau}/anh` **cùng `maMau`**, JPEG ≤ 960 px, ≤ 1 MB; 2 mẫu `canAnh:false` → không gửi ảnh |
| 46 | Cảnh báo game hs1 → gv1 thấy `li.tin.tin-ai` ("🤖 Trợ lý AI", "Chỉ người dạy thấy", tên hs1 + lý do, không nút trả lời) ≤ 5 s; hs1, hs2: `GET /chat`, DOM chat, mọi gói LiveKit `DataReceived` không có tin `nguoi-day`; bấm `button.mo-canh-bao` → `#ben-ai` mở, `li.ai-canh-bao` có `ai-noi-bat` |
| 47 | Tắt `#ai-bao-chat` → cảnh báo mới chỉ ở bảng AI; `PUT /ai/cai-dat {baoChat:true}` ngoài trang → topic `ai-cai-dat` bật lại công tắc; cảnh báo mới vào chat; hs1, hs2, hs3 cùng 2 mẫu game → **một** tin "n cảnh báo AI: …" chứa cả 3 tên, nút "Xem: {họ tên}" |
| 48 | hs2 `navigator.deviceMemory = 1` → mẫu `tat/may-yeu`, thẻ "Máy yếu — tắt AI màn hình", `#ai-tinh-trang` "… · k máy tắt AI màn hình"; (mô hình thật) `deviceMemory = 2` → mẫu `bac:"nhe"`, `chuKyGiay` 6, thẻ "AI nhẹ" |
| 49 | Bản 6 không có lỗi trang / console (trừ 409 / 403 / 404 cố ý) |
| 37b | Tắt "Giám sát AI" → `#dai-ai` ẩn, `#ai-bao-chat` khoá, ngừng gửi mẫu, `GET /ai` không còn dòng học sinh; kết thúc lớp |
| 38 | Khởi động lại máy chủ với `--NhanDien:Bat=false`: không có `#nut-ai` / `#menu-ai` / `#ai-giam-sat` / `#ai-bao-chat` / tab "Cảnh báo AI", `/ai/cau-hinh` `{bat:false}`, `/ai/man-hinh`, `/anh`, `/ai/cai-dat` → 404; rồi khởi động lại như cũ |
| 39 | Bản 4 + 6 không có lỗi trang / console (trừ 409 / 403 / 404 cố ý) |

Thứ tự chạy: 30–37, 45–49, 37b, 38, 39 (kịch bản 40–44 là bản 5). Chọn riêng bằng `CHI=30,31,33,46`
(kịch bản AI phụ thuộc nhau: luôn kèm 30, 31).

Dọn bằng chứng theo ngày / theo MB có thử đơn vị (`NhanDienKhoTests`), không thử ở e2e.

Bản 5 — giờ vào lớp của người dạy (`docs/thiet-ke.md` mục 38.3). QLĐT giả phục vụ A6 (`buoi/{id}/gv-vao-lop`, mức trừ cài sẵn
1–5 phút 20.000đ, 6 phút trở lên 50.000đ, chỉ cho `nguoi_day`); kịch bản đọc lại bằng `GET /_thu/gv-vao-lop?buoi_id=`
(`gv_vao`, `so_lan_goi`, `so_lan_doi`) và cài lỗi bằng `POST /_thu/loi {duong: "gv-vao-lop"}`:

| # | Kiểm |
| --- | --- |
| 40 | Buổi bắt đầu sau 60 giây (lớp đã mở) → gv1 vào → ≤ 3 giây QLĐT giả có gv1, `gio_vao` ≈ lúc vào, `phut_muon` 0, `nguoi_day`; không có `#bao-vao-muon` |
| 41 | Buổi bắt đầu 3 phút trước → QLĐT giả `phut_muon` 3, `khoan_tru` 20.000 `ap_dung`; dải "Bạn vào lớp muộn 3 phút so với giờ học (HH:mm)."; "Đã hiểu" ẩn dải; rời lớp rồi vào lại → `gio_vao` không đổi, `so_lan_doi` 1, dải không hiện lại |
| 42 | A6 lỗi 503 hai lần → tự thử lại (5 s, 15 s), ghi được ở lần gọi thứ 3; A6 lỗi kéo dài, gv1 vào rồi rời lớp, khởi động lại máy chủ, bỏ lỗi → QLĐT giả nhận đúng giờ vào ban đầu (từ file buổi) |
| 43 | admin1 vào lớp trong giờ (gv1 là người dạy) → QLĐT giả `vai_tro` `khac`, không `khoan_tru`; hs2 vào không tạo dòng |
| 44 | Bản 5 không có lỗi trang / console (trừ lỗi mạng cố ý lúc khởi động lại) |

Khi kết thúc, file ghi hình mới của bộ thử (kể cả của kịch bản hỏng giữa chừng) đều bị xoá.
