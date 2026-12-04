# Tự động gửi Zalo OA (nhắc lịch, BTVN, báo vắng, tiến độ, nhắc giáo viên)

Mọi tin Zalo hệ thống **tự gửi** đều có chỗ cấu hình ở trang **Zalo OA → tab "Tự động gửi"** (Admin). Danh mục hành động nằm ở
`HanhDongZalo.DanhSach` (`CodeDream.Shared/Dtos/NhacTuDongDtos.cs`); giao diện dựng ô cấu hình từ đó, nên thêm hành động mới =
thêm một dòng danh mục + một thuộc tính ở `CauHinhNhacTuDong` + chỗ gửi.

| Hành động | Mã | Khi nào | Gửi tới |
| --- | --- | --- | --- |
| Nhắc lịch học | `nhac_buoi` | trước giờ học `TruocPhut` | phụ huynh / học sinh |
| Nhắc BTVN (web học code) | `nhac_btvn` | trước giờ học buổi sau `TruocPhut` | phụ huynh / học sinh |
| Báo vắng học | `vang` | ngay khi điểm danh vắng (tay / lớp online) | phụ huynh / học sinh |
| Báo cáo tiến độ / nhận xét | `tien_do` | ngay khi GV gửi báo cáo | phụ huynh / học sinh |
| Nhắc lịch dạy | `gv_nhac_lich` | trước giờ học `TruocPhut` | người dạy buổi đó (GV, dạy thay, trợ giảng) |
| Nhắc đánh giá cuối buổi | `gv_nhac_danh_gia` | sau giờ kết thúc buổi `SauPhut`, nếu buổi chưa có dòng đánh giá nào, trước hạn 12 tiếng | GV hưởng lương buổi (không gồm trợ giảng) |

**Nhiều giờ gửi:** hành động hẹn giờ có một giờ gửi chính (`truoc_phut` / `sau_phut`) và tối đa 4 giờ thêm (`moc_them`), bấm
"+ Thêm giờ gửi" trong phần Chỉnh. Mỗi lượt quét chỉ một mốc "đang tới lượt" cho mỗi buổi: trước buổi là mốc **nhỏ nhất** còn chứa
buổi (`LuatNhac.MocTruocToiLuot`), sau buổi là mốc **lớn nhất** đã qua (`MocSauToiLuot`). Vd mốc 1 ngày + 2 giờ: tin 1 ngày gửi khi
còn ≤ 24h, tin 2 giờ gửi khi còn ≤ 2h; buổi tạo lúc còn 1h chỉ nhận tin 2 giờ, không dồn cả hai. Chống trùng theo
(loại, buổi, người, `moc_phut`) — migration `20261126035351_NhacTheoMoc`.

Báo vắng và báo cáo tiến độ mặc định **bật, chỉ gửi phụ huynh** (như cơ chế "Gửi kèm qua Zalo" cũ). Cơ chế cũ (`zalo_loai_gui`,
gồm nhắc học phí, lịch, sự kiện, thông báo chung) đã bỏ: nhắc học phí giờ chỉ gửi thông báo trong app, không gửi Zalo.

**Liên kết theo số điện thoại (không cần nhắn mã):** gửi link `https://zalo.me/{oa_id}` (tab Liên kết → "Chép lời nhắn").
Người nhận bấm Quan tâm → webhook `follow` → OA gửi tin mẫu `request_user_info` (POST `/v3.0/oa/message/cs`, tiêu đề ≤ 100, phụ đề
≤ 500 ký tự, ảnh = avatar OA lấy từ getoa) → người nhận bấm Chia sẻ → webhook `user_submit_info` (`info.phone` dạng `84912345678`)
→ `ZaloService.LienKetTheoSdt` chuẩn hoá số (`DocBang.Sdt`) và gắn Zalo vào hồ sơ **phụ huynh** và **giáo viên / trợ giảng đang làm**
trùng số. An toàn: số trong form Zalo không được coi là đã xác minh, nên (1) hồ sơ đã liên kết Zalo khác **không bị ghi đè**
(trả lời "đã liên kết với Zalo khác, liên hệ trung tâm"); (2) **học sinh không liên kết theo số** (số của em thường là số bố mẹ) —
dùng mã; (3) tin trả lời không nêu tên ai; (4) mỗi Zalo tối đa 3 lần chia sẻ / ngày. Người chưa liên kết
nhắn tin bất kỳ cũng được mời (tối đa 1 lần / ngày). Cần bật thêm sự kiện webhook `follow` và `user_submit_info`. Theo tài liệu
Zalo, tin tư vấn gửi được cho người có tương tác trong 7 ngày; người vừa quan tâm dùng hạn mức `welcome_msg`.
Mã `CD-XXXXXX` vẫn giữ làm phương án dự phòng (số trên Zalo khác số trong hồ sơ). Chạy thử với máy chủ giả: `ZALO_OPENAPI_URL`.

Liên kết Zalo (tab "Liên kết"): học sinh & phụ huynh (mỗi em 3 dòng HS / Bố / Mẹ) và giáo viên & trợ giảng đang làm. Tạo mã
`CD-XXXXXX`, người nhận quan tâm OA và nhắn mã; webhook gắn Zalo vào đúng hồ sơ (học sinh → giáo viên → phụ huynh theo mã).

## Luồng

```
NhacTuDongNen (BackgroundService, mỗi phút)
  └─ NhacTuDongService.QuetVaGui(Vn.Now)          (các hành động hẹn giờ; báo vắng / tiến độ đi qua ThongBaoService → GuiTheoSuKien)
       ├─ đọc cau_hinh.nhac_tu_dong (JSON CauHinhNhacTuDong); cả hai loại tắt → thôi
       ├─ Zalo OA chưa kết nối → thôi (không giữ chỗ: kết nối xong sẽ nhắc bù buổi chưa bắt đầu)
       ├─ lập kế hoạch: buổi có  bây giờ < NgayGio ≤ bây giờ + TruocPhut, không hủy / nghỉ, lớp đang học;
       │    học viên ghi danh đang học (bỏ em đã được duyệt báo nghỉ buổi đó); bỏ (loại, buổi, học viên) đã có dòng nhac_tu_dong
       │    BTVN: buổi liền trước (không hủy) có BtvnHocCode → POST hoc-code /api/tich-hop/qldt/tien-do-bai cả lớp một lần
       ├─ giữ chỗ: INSERT nhac_tu_dong (trạng thái dang_gui) — chỉ mục duy nhất (loai, buoi_hoc_id, hoc_vien_id) chặn gửi trùng
       └─ gửi tin tư vấn Zalo (ZaloService.GuiTinToi) tới PH đã liên kết / HS đã liên kết → da_gui | khong_gui_duoc | bo_qua
```

- Lượt quét bị lỡ (API tắt) vẫn nhắc bù **miễn buổi chưa bắt đầu** (`LuatNhac.ToiLuot`).
- Đổi `TruocPhut` lớn hơn → các buổi vừa lọt vào cửa sổ được nhắc ngay ở lượt sau.
- Cùng một Zalo (PH dùng chung máy với con) chỉ nhận một tin mỗi lần nhắc.
- hoc-code lỗi / tắt → **không giữ chỗ** các việc BTVN của buổi đó, lượt sau thử lại (lỗi hiện ở "Xem trước").
- Học viên chưa có tài khoản web học code → ghi `bo_qua` một lần. Bật "Không nhắc em đã làm đủ bài" → em làm đủ ghi `bo_qua`.
- Chạy nhiều máy cùng CSDL không gửi trùng (giữ chỗ). Tắt hẳn trên một máy: `NHAC_TU_DONG_TAT=1`.

## Dữ liệu

| Chỗ | Thêm |
| --- | --- |
| `cau_hinh` | khoá `nhac_tu_dong` = JSON `CauHinhNhacTuDong` (`nhac_buoi`, `nhac_btvn`: `bat`, `truoc_phut`, `gui_phu_huynh`, `gui_hoc_sinh`, `mau_phu_huynh`, `mau_hoc_sinh`, `bo_qua_khi_xong`). Không có tiền tố `zalo_` để "Xóa cấu hình Zalo" không xóa. |
| `buoi_hoc.btvn_hoc_code` | jsonb, mã bài web học code giao ở buổi này (GV nhập ở "Đánh giá học sinh" của buổi) |
| `hoc_vien.zalo_*` | `zalo_user_id`, `zalo_lien_ket_luc`, `zalo_ma_lien_ket`, `zalo_ma_het_han`: học sinh tự liên kết Zalo như phụ huynh |
| `zalo_tin_nhan.hoc_vien_id` | tin gửi thẳng cho học sinh |
| `nhac_tu_dong` | nhật ký + giữ chỗ mỗi lần nhắc hẹn giờ (trạng thái, số tin PH/HS/GV, BTVN x/y, nội dung, ghi chú lỗi). Học viên: `hoc_vien_id`; giáo viên: `nguoi_dung_id` (mỗi loại một chỉ mục duy nhất) |
| `nguoi_dung.zalo_*` | Zalo của giáo viên / trợ giảng (không trả ra JSON chung) |
| `zalo_tin_nhan.nguoi_dung_id` | tin gửi giáo viên |

Migration: `20261125154857_NhacTuDongZalo`, `20261126032706_ZaloGiaoVien` (thêm cột / chỉ mục; `nhac_tu_dong.hoc_vien_id` cho phép null).

## Mẫu tin

Mỗi hành động có danh sách biến riêng (hiện ngay dưới ô mẫu tin). Tin giáo viên có thêm `{nguoi_nhan}`, `{danh_xung}` (Thầy / Cô theo
hồ sơ; họ tên đã kèm "Thầy/Cô/GV" thì để trống), `{si_so}`, và `{han_gui}` (nhắc đánh giá). Báo cáo tiến độ có `{tieu_de}`, `{noi_dung}`,
`{tien_do_tuan}` ("Tuần này {tên} làm đúng N bài mới trên web học code (tuần trước M)."): mẫu có biến thì thay tại chỗ, câu rỗng thì bỏ
cả dòng chứa biến; mẫu cũ không có biến thì câu nối xuống cuối tin. Câu rỗng khi em chưa có tài khoản học code hoặc hai tuần không nộp bài
nào; web học code lỗi / quá 5 giây thì gửi tin như cũ (`HocCodeTuanService.CauTuanNay`).
Biến của nhắc học sinh: `{hoc_sinh} {ten} {lop} {ma_lop} {gio} {ngay} {thu} {dia_diem} {giao_vien}`; riêng BTVN thêm
`{da_lam} {tong_bai} {con_lai} {tinh_trang} {bai_chua_xong} {link_btvn}` (danh sách đầy đủ: `BienMauNhac` trong
`CodeDream.Shared/Dtos/NhacTuDongDtos.cs`). Biến gõ sai được giữ nguyên trong tin để dễ thấy.
`{link_btvn}` = `{HOC_CODE_PUBLIC_URL}/bai.html?id=<bài đầu tiên chưa xong>` (đủ rồi thì trang chủ); chưa đăng nhập, hoc-code tự
chuyển qua trang đăng nhập rồi quay lại bài.

## API (Admin)

| Route | |
| --- | --- |
| `GET/PUT /api/v1/zalo/nhac-tu-dong` | đọc / lưu cấu hình (kiểm ở `LuatNhac.KiemTra`) |
| `GET /api/v1/zalo/nhac-tu-dong/xem-truoc` | tin sẽ gửi nếu bây giờ tới lượt quét (không gửi; dòng đã nhắc đánh dấu `da_nhac`) |
| `GET /api/v1/zalo/nhac-tu-dong/lich-su?loai=` | nhật ký nhắc, phân trang |
| `GET /api/v1/zalo/lien-ket?tim=&lien_ket=` | bảng liên kết gộp theo học sinh (HS, bố, mẹ, người khác) |
| `GET /api/v1/zalo/giao-vien?tim=&lien_ket=` | giáo viên / trợ giảng đang làm + liên kết; `POST …/{id}/ma-lien-ket`, `DELETE …/{id}/lien-ket`, `POST …/{id}/gui-thu` |
| `GET /api/v1/zalo/hoc-sinh?tim=&lien_ket=` | học sinh + trạng thái liên kết Zalo |
| `POST /api/v1/zalo/hoc-sinh/{id}/ma-lien-ket` / `DELETE …/lien-ket` | tạo mã `CD-XXXXXX` cho học sinh / hủy liên kết |

Webhook `user_send_text`: mã khớp học sinh thì gắn Zalo cho học sinh, không thì tìm phụ huynh như cũ. `unfollow` gỡ cả hai.

### hoc-code: `POST /api/tich-hop/qldt/tien-do-bai`

Khoá `X-Tich-Hop-Key` (như `/api/tich-hop/qldt/chuong`). Body camelCase `{ "userIds": [QLĐT user id], "baiIds": ["pnio1", …] }`
(≤ 500 tài khoản, ≤ 100 bài) → `[{ userId, xong, tong, bai: [{ baiId, tieuDe, trangThai: dung|sai|chua, lanCuoi }] }]`.
"dung" = có ít nhất một lần nộp AC (kể cả trước khi được giao). Code: `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs`.

### hoc-code: `POST /api/tich-hop/qldt/tien-do-tuan`

Cùng khoá. Body `{ "userIds": [...], "baiIds": null, "soTuan": 8 }` (≤ 200 tài khoản, ≤ 500 bài, `baiIds` null = mọi bài, `soTuan` 1–26)
→ `{ tuan: ["yyyy-MM-dd" thứ Hai, cũ → mới], hocSinh: { userId: [{ soNop, soDungMoi }] } }`. `soDungMoi` = số bài có lần AC đầu tiên trong
tuần. QLĐT (`HocCodeClient.TienDoTheoTuan`) chia lô 200, chờ 8 giây, lỗi thì trả câu báo chứ không ném. Dùng cho tab "Học code theo tuần"
ở chi tiết lớp (`GET /api/v1/lop-hoc/{id}/hoc-code-tuan`), biểu đồ ở cổng phụ huynh (`GET /api/v1/cong-ph/con/{hvId}/hoc-code-tuan`) và
biến `{tien_do_tuan}`. Code: `hoc-code/src/CodeDream.HocCode/LienKet/TienDoTuanTichHop.cs`, `qldt/src/CodeDream.Api/Services/HocCodeTuanService.cs`.

### Chọn bài BTVN: hoc-code `GET /api/tich-hop/qldt/bai`

Cùng khoá `X-Tich-Hop-Key` → `{ chuong: [{ id, ten, tenDayDu, nhom, thuTu, soBai }], bai: [{ id, tieuDe, chuong, thuTu, soHienThi, maGoc }] }`:
mọi bài trong kho (kể cả bài thêm / sửa ở trang Soạn bài), không kèm đề, test, lời giải; không có bài riêng của đề thi.
Code: `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs`.

QLĐT: `HocCodeClient.LayDanhSachBai` giữ danh sách 5 phút (web học code lỗi thì dùng tiếp bản cũ nếu có);
`GET /api/v1/buoi-hoc/{id}/bai-hoc-code` (người đánh giá được buổi) trả danh sách kèm chương khoá học của lớp được học (`ChuongCuaKhoa`).
Ô "BTVN trên web học code" ở bảng đánh giá buổi (`BtvnHocCodeChon.razor`): duyệt nhóm → chương → bài (chương của khoá lên trước),
tìm không dấu theo tên / mã, tick nhiều bài, bài chọn thành thẻ; vẫn dán mã tay được, mã không có trên web học code thì cảnh báo nhẹ.
Dữ liệu lưu vẫn là danh sách mã bài (`BuoiHoc.BtvnHocCode`).

## Cấu hình máy chủ

| Biến (.env API) | |
| --- | --- |
| `TICH_HOP_HOC_CODE_KEY`, `HOC_CODE_URL` | sẵn có: khoá + địa chỉ máy chủ gọi máy chủ |
| `HOC_CODE_PUBLIC_URL` | địa chỉ web học code phụ huynh / học sinh mở được (link trong tin); trống = `HOC_CODE_URL` |
| `NHAC_TU_DONG_TAT` | `1` = máy này không quét / gửi |

## Giới hạn hiện tại / việc tiếp theo

- **Tin tư vấn Zalo (`message/cs`) chỉ tới người đã tương tác với OA gần đây** (Zalo quy định cửa sổ thời gian). Nhắc định kỳ cho người
  lâu không nhắn OA sẽ bị từ chối (ghi ở cột kết quả). Muốn chắc tới nơi cần **ZNS** (tin mẫu duyệt trước, tính phí): thêm một kênh gửi
  trong `NhacTuDongService.Gui` (mẫu ZNS + tham số lấy từ cùng bộ biến).
- Chưa có giờ "không làm phiền" (vd không gửi 22:00–6:00): `TruocPhut` lớn với buổi sáng sớm có thể gửi lúc đêm.
- BTVN giao theo cả lớp (một danh sách mã bài mỗi buổi). Mục "BTVN" chữ tự do của đánh giá buổi vẫn giữ, không dùng để đếm.
- Chưa có trang chọn bài theo chương cho GV (đang gõ mã bài).
