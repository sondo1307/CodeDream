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
hai lần khởi động lại máy chủ). Mã thoát 0 = mọi kịch bản đạt.

| Biến môi trường | Ý nghĩa |
| --- | --- |
| `HOC_ONLINE_URL=http://localhost:3391` | Dùng máy chủ đang chạy sẵn (phải trỏ vào QLĐT giả), không tự bật |
| `CONG`, `CONG_QLDT` | Đổi cổng máy chủ (3391) / QLĐT giả (18081) |
| `HIEN=1` | Mở Chrome có giao diện để xem |
| `CHROME` | Đường dẫn Chrome |
| `CHI=16,23b,25` | Chỉ chạy các kịch bản này (kịch bản bản 3 tự đăng nhập, tự đặt buổi nên chạy riêng được; bản 2 phụ thuộc nhau) |
| `BUILD` | Thư mục `--artifacts-path` khi build máy chủ |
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

Khi kết thúc, file ghi hình mới của bộ thử (kể cả của kịch bản hỏng giữa chừng) đều bị xoá.
