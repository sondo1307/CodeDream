# QLĐT giả (thử hoc-online)

`qldt_gia.py` giả lập các API QLĐT mà hoc-online dùng, chỉ cần Python 3 (≥ 3.11), không cần cơ sở dữ liệu:

- `/auth/login`, `/tich-hop/hoc-code/hoc-sinh/{id}`, `/tich-hop/hoc-code/nguoi-day/{id}/lop` (bản 2; **(v3)** thêm `day_thay`, `day_thay_buoi`, A4);
- **(v3)** `/tich-hop/hoc-code/lop/{id}/buoi` (A1), `/buoi/{id}/diem-danh` (A2), `POST /buoi/{id}/diem-danh-online` (A3),
  cùng hình dạng JSON và **cùng luật ghi** như `hoc-online/docs/thiet-ke.md` mục 13 (hàm `quyet_dinh` là bản Python của
  `DiemDanhOnline.QuyetDinh`: ghi chú chuẩn, `tu_lop_online`, giữ giờ vào sớm nhất, không đè dòng do người ghi, `ket_thuc`
  thêm vắng / có phép theo đơn, buổi `theo_ke_hoach` → `da_day`, 400/404/409 theo giờ).
- Lời lỗi 400/404, thứ tự kiểm, cách đọc mốc giờ (bắt buộc có độ lệch, `+` bị giải mã thành dấu cách vẫn nhận), dạng mốc giờ trả ra
  (phần lẻ giây dài ngắn tuỳ giá trị) và thứ tự dòng đã so khớp với QLĐT thật (build từ `qldt/`, DB tạm) cho A1–A4.

```bash
python3 hoc-online/tests/qldt-gia/qldt_gia.py 18080 [--buoi-sau-giay 600] [--thoi-luong 240]
dotnet run --project hoc-online/src/CodeDream.HocOnline -- \
  --urls http://localhost:3390 \
  --Qldt:DiaChiApi=http://localhost:18080/api/v1 --Qldt:KhoaTichHop=khoa-gia
```

Tham số dòng lệnh ghi đè `bi-mat.json` (không cần sửa file khoá thật). LiveKit: `docker compose -f hoc-online/livekit/compose.yaml up -d`.

Lúc chạy (và sau `POST /_thu/dat-lai`), lớp online có **một buổi mặc định** bắt đầu sau `--buoi-sau-giay` giây (600), dài
`--thoi-luong` phút (240): lớp đã mở (mở trước 15 phút) mà chưa tới giờ học, nên kịch bản bản 2 vào được và không tự ghi hình.
Mã buổi mặc định sinh ngẫu nhiên mỗi lần đặt lại.

| Tài khoản | Mật khẩu | Vai trò |
| --- | --- | --- |
| `gv1` | `matkhau1` | giáo viên lớp "Python tối T3" (online) và "Scratch sáng T7" (offline) |
| `gv2` | `matkhau1` | giáo viên "Đỗ Văn Thay", không phụ trách lớp nào; thấy lớp có buổi mình dạy thay (A4, `day_thay: true`) |
| `admin1` | `matkhau1` | admin (thấy mọi lớp) |
| `hs1`, `hs2`, `hs3` | `matkhau1` | học sinh lớp "Python tối T3"; `hs1` học thêm lớp offline |
| `ph1` | `matkhau1` | phụ huynh (bị từ chối: 403) |

Lớp online: `http://localhost:3390/lop/40000000-0000-0000-0000-000000000001`.
Học viên: hs1 `30000000-…-000000000001`, hs2 `…-000000000002`, hs3 `…-000000000003`. Khoá tích hợp: `khoa-gia`.

## API chỉ để thử (`/api/v1/_thu`, cùng header `X-Tich-Hop-Key: khoa-gia`)

| API | Việc |
| --- | --- |
| `POST /_thu/buoi {lop_id, buoi:[{bat_dau_sau_giay, thoi_luong?=60, trang_thai?="theo_ke_hoach", giao_vien_thay?: userId, id?}]}` | Thay toàn bộ buổi của lớp (giờ = bây giờ + giây, giữ mili giây) → `{buoi:[BuoiTichHop]}`. Điểm danh của buổi bị bỏ cũng bị xoá |
| `POST /_thu/diem-danh {buoi_id, hoc_vien_id, trang_thai, ghi_chu?="", gio_vao?}` | Đặt một dòng điểm danh "do người ghi" (ghi chú không khớp mẫu online thì `tu_lop_online = false`) |
| `POST /_thu/don-bao-nghi {buoi_id, hoc_vien_id, trang_thai}` | Đơn báo nghỉ (`da_duyet` → chốt ghi `co_phep` thay vì `vang`) |
| `GET /_thu/diem-danh?buoi_id=` | `{diem_danh:[DiemDanhTichHop], bao_vang:{hoc_vien_id: so_lan}, so_lan_ghi_online, trang_thai_buoi}`; `so_lan_ghi_online` = số yêu cầu A3 có đổi ít nhất một dòng |
| `GET /_thu/tong-ghi` | `{theo_lop: {lop_id: so_lan}, tong}`: số yêu cầu A3 (`diem-danh-online`) đã nhận, kể cả bị từ chối (buổi không có: khoá `"?"`). Bộ thử chế độ thử kiểm số này không tăng |
| `POST /_thu/loi {duong: "diem-danh-online"\|"buoi", so_lan, ma}` | `so_lan` lần gọi tới A3 / A1 trả mã `ma` (vd 503, 409); `so_lan: 0` bỏ lỗi đã cài |
| `POST /_thu/dat-lai` | Về dữ liệu mặc định (một buổi mặc định mới, xoá điểm danh, đơn, đếm báo vắng, lỗi cài sẵn) |
