# Khảo sát: tích hợp giữa các hệ thống và dịch vụ ngoài

> Bản đồ để người viết tài liệu dùng, **không phải tài liệu chính thức**. Mọi dòng có nguồn `đường/dẫn:dòng` tính từ gốc repo,
> đã mở file để kiểm (nhánh `gop-monorepo`, ngày khảo sát 02/12/2026). Không sửa code.
> Ký hiệu: **QLĐT** = `qldt/` (API PostgreSQL), **HC** = web học code `hoc-code/` (CodeDream và DeepCode cùng mã),
> **HO** = lớp học online `hoc-online/`, **TS** = web tuyển sinh (không có mã trong repo).

## 1. Tổng quan

| Hệ thống | Gọi ra | Nhận vào | Nguồn |
| --- | --- | --- | --- |
| QLĐT API | HC (`/api/tich-hop/qldt/*`), Zalo OA (OAuth + Open API) | HC, HO (`/api/v1/tich-hop/hoc-code/*`, `/api/v1/auth/login`), TS (`/api/v1/tich-hop/tuyen-sinh/*`), Zalo (webhook, callback) | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:36-40`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:34`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:27-30` |
| Web học code (HC) | QLĐT (đăng nhập, hồ sơ, lớp, thông báo, mật khẩu), AI (Gemini/Claude…), máy QLĐT web (kiểm tra sống) | QLĐT (`/api/tich-hop/qldt/*`), TS (`/api/tich-hop/tuyen-sinh/cham`) | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:61-154`, `hoc-code/src/CodeDream.HocCode/Program.cs:490-539` |
| Lớp học online (HO) | QLĐT (đăng nhập, hồ sơ, lớp, A1–A3, A6), LiveKit (RoomService, Egress) | — (chỉ trình duyệt) | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:96-227`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:26-46` |
| Web tuyển sinh (TS) | QLĐT (khoá học, người dùng, lead), HC (chấm bài test) | — | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:13-18`, `hoc-code/src/CodeDream.HocCode/Program.cs:487-490` |

Cổng mặc định (đối chiếu để vẽ C4):

| Thành phần | CodeDream | DeepCode | Nguồn |
| --- | --- | --- | --- |
| QLĐT API | 8080 (`APP_PORT`) nghe `0.0.0.0` | 4080 (theo cấu hình HC/HO DeepCode) | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:65`, `qldt/src/CodeDream.Api/Program.cs:14`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:13` |
| QLĐT web | 3000 | 4000 | `hoc-code/src/CodeDream.HocCode/appsettings.json:48`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:14` |
| HC | 3100 | 4100 | `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2` |
| HO | 3300 | 4300 | `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:2` |
| LiveKit (máy chủ) | 7880 | (cùng) | `hoc-online/src/CodeDream.HocOnline/appsettings.json:22` |

## 2. Khoá tích hợp (xác thực máy chủ ↔ máy chủ)

Mọi API tích hợp dùng **một header chung `X-Tich-Hop-Key`**, so bằng `CryptographicOperations.FixedTimeEquals`. Không có JWT, không có chữ ký yêu cầu, không có danh sách IP.

| Khoá | Bên giữ (nơi đặt) | Bên kia (phải trùng) | Thiếu khoá | Sai khoá | Đọc khi nào | Nguồn |
| --- | --- | --- | --- | --- | --- | --- |
| `TICH_HOP_HOC_CODE_KEY` (biến môi trường QLĐT, file `qldt/src/CodeDream.Api/.env` / `.env.deepcode`) | QLĐT nhận nhóm `/api/v1/tich-hop/hoc-code/*` | HC `Qldt.KhoaTichHop` trong `api-keys.json` (DeepCode `api-keys.deepcode.json`); HO `Qldt:KhoaTichHop` trong `bi-mat.json` (DeepCode `bi-mat.DeepCode.json`) | 503 `Chưa bật tích hợp web học code` | 401 `Sai khoá tích hợp` | Mỗi yêu cầu (`Environment.GetEnvironmentVariable`) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `qldt/src/CodeDream.Api/.env.example:46` |
| Cùng `TICH_HOP_HOC_CODE_KEY` | QLĐT gọi HC (`/api/tich-hop/qldt/*`) | HC `Qldt.KhoaTichHop` | QLĐT trả câu báo, không gọi | HC 401 | Mỗi lần gọi | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:27-29,85-87`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:37-39` |
| `Qldt.KhoaTichHop` (HC, `api-keys.json`) | HC nhận `/api/tich-hop/qldt/*` và gửi sang QLĐT | QLĐT `TICH_HOP_HOC_CODE_KEY` | Nhận: 503 `Chưa bật tích hợp QLĐT`; gửi: `QldtException(503)` | 401 `Sai khoá tích hợp.` | Một lần lúc khởi động (singleton) — sửa phải khởi động lại | `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:25-38`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:125-130`, `hoc-code/src/CodeDream.HocCode/Program.cs:25-26`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:18-22,116` |
| `Qldt:KhoaTichHop` (HO, `bi-mat.json`, hoặc biến `Qldt__KhoaTichHop`) | HO gửi sang QLĐT | QLĐT `TICH_HOP_HOC_CODE_KEY` | `QldtException(503)`; cảnh báo log lúc khởi động | QLĐT 401 → HO đổi thành 503 | Mỗi lần gọi (đọc lại cấu hình, `ReloadOnChange`) | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:104-105,196-201,220-221`, `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:14-47`, `hoc-online/src/CodeDream.HocOnline/Program.cs:125-127` |
| `TICH_HOP_TUYEN_SINH_KEY` (biến môi trường QLĐT) | QLĐT nhận `/api/v1/tich-hop/tuyen-sinh/*` | TS (không có mã) | 503 | 401 | Mỗi yêu cầu | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`, `qldt/src/CodeDream.Api/.env.example:61` |
| `TuyenSinh.KhoaTichHop` (HC, `api-keys.json`) | HC nhận `/api/tich-hop/tuyen-sinh/cham` | TS ô `HocCode:KhoaTichHop` (theo chú thích) | 503 | 401 | Lúc khởi động | `hoc-code/src/CodeDream.HocCode/Program.cs:492-498`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:24-37,118-122` |

Ghi chú quan trọng:
- **HC và HO dùng chung một khoá** với QLĐT (cùng nhóm route `/tich-hop/hoc-code`). QLĐT không phân biệt bên gọi là HC hay HO; nhật ký chỉ đoán nguồn theo đường dẫn (`/buoi/` → "Lớp học online") `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:169-171`.
- Script `scripts/codedream.py` tự sinh khoá (`secrets.token_urlsafe(32)`) và điền hai bên, lệch thì báo lỗi `scripts/codedream.py:405,495-519,583-616`.
- File bí mật bị git bỏ qua: `.gitignore:62` (`bi-mat*.json`), `hoc-code/.gitignore:27` (`api-keys.json`), `qldt/.gitignore:3` (`*.env`).
- CORS của QLĐT không cho header `X-Tich-Hop-Key` (chỉ Origin, Content-Type, Accept, Authorization) → trình duyệt không gọi được nhóm tích hợp xuyên nguồn `qldt/src/CodeDream.Api/Program.cs:21-26`.

## 3. Bảng route tích hợp đầy đủ

### 3.1 QLĐT nhận — nhóm `/api/v1/tich-hop/hoc-code` (khoá `TICH_HOP_HOC_CODE_KEY`) — 10 route

Nhóm không gắn `RequireLogin` (chỉ có bộ lọc khoá) `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51`. JSON snake_case, bọc `{success, data}`; lỗi `{success:false, message}`.

| # | Phương thức + đường dẫn | Bên gọi (file:dòng) | Bên nhận (file:dòng) | Vào | Ra | Ghi chú |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `GET /api/v1/tich-hop/hoc-code/hoc-sinh/{id}` (`id` = user id QLĐT) | HC `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:80`; HO `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:116` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-79` | — | `hoc_vien{id, ho_ten, truong}`, `lop[LopTomTat]`, `muc_hoc_code` (null = mọi chương) | 404 nếu tài khoản chưa gắn học viên (`:69`); chỉ lớp ghi danh `DangHoc` (`:70-72`) |
| 2 | `GET /api/v1/tich-hop/hoc-code/nguoi-day/{id}/lop` | HC `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:97`; HO `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:124` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:82-136` | — | mảng lớp: `id, ten, ma_lop, trang_thai, khoa_hoc, giao_vien, tro_giang, quan_ly, hinh_thuc, muc_hoc_code, day_thay, day_thay_buoi[], hoc_vien[{id, ho_ten, user_id, ngay_sinh, truong, tai_khoan_hoc_code, mat_khau_hoc_code}]` | Admin thấy mọi lớp chưa `HoanThanh` (`:87-90`); thêm lớp dạy thay trong [đầu ngày hôm qua, +3 ngày) (`:95-112`); **trả mật khẩu học code dạng rõ và ngày sinh** (`:120`) |
| 3 | `POST /api/v1/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau` | HC `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:106-108` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:139-144` → `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:90-120` | `tai_khoan, sdt_phu_huynh, mat_khau_moi` | `OkMsg` | Khớp SĐT bố/mẹ (`QuanHe` `bo`/`me`) (`QuenMatKhauService.cs:109-111`); 5 lần / 30 phút / tài khoản (`:26,101-102`); xoá `MatKhauHocCode` (`:116`) |
| 4 | `POST /api/v1/tich-hop/hoc-code/hoc-sinh/doi-mat-khau` | HC `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:110-112` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:147-152` → `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:126-156` | `user_id, mat_khau_cu, mat_khau_moi` | `OkMsg` | QLĐT tin `user_id` do HC gửi (HC đã xác thực phiên) (`TichHopHocCodeEndpoints.cs:146`); 5 lần sai / 30 phút / user (`QuenMatKhauService.cs:31,138-139`); ≤ 72 byte UTF-8 (`:135`) |
| 5 | `POST /api/v1/tich-hop/hoc-code/hoc-sinh/tim-tai-khoan` | HC `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:114-119` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:155-159` → `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:162-186` | `ho_ten, sdt_phu_huynh` | `tai_khoan` | 5 lần / 30 phút theo SĐT và theo tên (`:28-29,168-169`); không xoá bộ đếm khi đúng (`:184`) |
| 6 | `GET /api/v1/tich-hop/hoc-code/lop/{id}/buoi?tu=&den=` (A1) | HO `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:129-133` (gọi từ `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:145`) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:162-181`, DTO `:247-275` | `tu`, `den` ISO có độ lệch (mặc định −1 ngày / +14 ngày) | `lop_id, bay_gio, buoi[BuoiTichHop]` | Khoảng ≤ 62 ngày (`:174`); kể cả buổi huỷ, `dien_ra` (`:261-262`); `thoi_luong` mặc định 90 (`:260`) |
| 7 | `GET /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh` (A2) | HO `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:135-136` (gọi `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:525`) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:184-205` | — | `buoi(+lop_id)`, `hoc_vien[{id, ho_ten}]`, `diem_danh[]`, `don_bao_nghi[{hoc_vien_id, trang_thai}]` | `diem_danh` từ `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:123-125` |
| 8 | `POST /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online` (A3) | HO `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:138-139` (gọi `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:686`) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:208-213` → `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:132-294` | `items[{hoc_vien_id, trang_thai: co_mat|tre|co_phep|bo_co_phep, gio_vao}]`, `ket_thuc` (`qldt/src/CodeDream.Shared/Dtos/DiemDanhDtos.cs:38-52`) | `buoi_id, ket_qua[], diem_danh[]` (`DiemDanhService.cs:293`) | ≤ 500 dòng (`:145`); giờ vào trong [S−120′, E+240′] (`:157`); 409 huỷ / không online / chưa tới giờ / quá E+48h / chốt trước giờ (`:168-172`); `ket_thuc` → báo vắng cho phụ huynh (`:107,292,296-307`) |
| 9 | `POST /api/v1/tich-hop/hoc-code/buoi/{id}/gv-vao-lop` (A6) | HO `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:141-142` (gọi `hoc-online/src/CodeDream.HocOnline/Lop/VaoLopGv.cs:269`) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:216-221` → `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:27-...` | `items[{nguoi_dung_id, gio_vao}]` (`qldt/src/CodeDream.Shared/Dtos/TruLuongDtos.cs:8-20`) | `buoi_id, ket_qua[{nguoi_dung_id, ket_qua, ly_do, gio_vao, phut_muon, vai_tro, khoan_tru{id, so_tien, trang_thai, ly_do_mien, tinh_vao_luong, buoi_chua_day}}]` (`TruLuongDtos.cs:23-51`) | 1–50 dòng (`GvVaoLopService.cs:39-40`); [S−120′, E+240′], không quá now+5′ (`:47-48`); trùng người lấy giờ sớm nhất (`:52`); 409 (`:55-58`); **sinh khoản trừ lương** |
| 10 | `POST /api/v1/tich-hop/hoc-code/thong-bao` | HC `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:103-104` (gọi `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:66-75`) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:224-231` | `nguoi_nhan_id, tieu_de, noi_dung, link` | `201 {id}` | Thiếu người nhận/tiêu đề → 400 (`:227`); dữ liệu kèm `nguon = "hoc-code"` (`:229`); QLĐT **không kiểm** `nguoi_nhan_id` có phải người dạy lớp |

### 3.2 QLĐT nhận — nhóm `/api/v1/tich-hop/tuyen-sinh` (khoá `TICH_HOP_TUYEN_SINH_KEY`) — 6 route

Không phụ thuộc cờ `TinhNang.Sale` (`qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:17`; còn CRM nội bộ chỉ map khi bật cờ `qldt/src/CodeDream.Api/Endpoints/Routes.cs:23`).

| # | Route | Nguồn | Vào | Ra / hành vi |
| --- | --- | --- | --- | --- |
| 11 | `GET /api/v1/tich-hop/tuyen-sinh/khoa-hoc` | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:67-80` | — | Khoá `KichHoat != false`: `id, ten, mon, cap_do, so_buoi, hoc_phi, mo_ta, mau, tuoi_min, tuoi_max, khoa_tien_quyet_id, diem_test_toi_thieu` |
| 12 | `GET /api/v1/tich-hop/tuyen-sinh/nguoi-dung/{id}` | `:83-90` | — | `id, ho_ten, trang_thai, vai_tro[], duoc_tu_van` (Active và có vai trò `admin|quan_ly|sale|le_tan_ke_toan` `:22`) |
| 13 | `POST /api/v1/tich-hop/tuyen-sinh/lead` | `:93-164` | `ten, ten_phu_huynh, so_dien_thoai, tuoi, dia_chi, trinh_do, diem_test, ket_qua_test (JSON), khoa_goi_y_id, quan_tam, ghi_chu, ma_phien_test` (`:26-40`) | Tạo lead `Nguon = WebTest`, `TrangThai = Moi` (`:134-150`) → 201 `{id, trung:false}`; trùng `ma_phien_test` → cập nhật lead cũ, khôi phục lead xoá mềm khi có kết quả test (`:110-130`) → `{id, trung:true}`; xử lý tranh chấp unique (`:156-161`) |
| 14 | `GET /api/v1/tich-hop/tuyen-sinh/lead?trang_thai=&nguon=&tu_khoa=` + phân trang | `:166-199` | — | Danh sách lead (có SĐT, địa chỉ, tên phụ huynh), `dem` theo trạng thái, `phan_trang` |
| 15 | `GET /api/v1/tich-hop/tuyen-sinh/lead/{id}` | `:201`, `:224-241` | — | Chi tiết lead kể cả `ket_qua_test`, `sale` |
| 16 | `PUT /api/v1/tich-hop/tuyen-sinh/lead/{id}` | `:203-221` | `trang_thai, ghi_chu, lich_goi_ke, xoa_lich_goi_ke, nguoi_id` (`:42-51`) | Trạng thái hợp lệ `moi|dang_tu_van|hoc_thu|chot|mat` (`:24,211`); chốt thì ghi `NgayChot` (`:212`); lead chưa ai nhận thì gán `SaleId = nguoi_id` nếu người dùng tồn tại (`:218`) — **QLĐT không kiểm `nguoi_id` có vai trò tư vấn** |

### 3.3 HC nhận — `/api/tich-hop/*` — 4 route

Bốn route nằm trong danh sách "không cần đăng nhập" (tự kiểm khoá) `hoc-code/src/CodeDream.HocCode/Program.cs:160-165`, **nhưng vẫn qua bộ lọc mạng Tailscale** (mục 5.5) vì bộ lọc mạng chạy trước `hoc-code/src/CodeDream.HocCode/Program.cs:131-141`. JSON camelCase; lỗi `{loi}`.

| # | Route | Bên gọi | Bên nhận | Vào | Ra | Ghi chú |
| --- | --- | --- | --- | --- | --- | --- |
| 17 | `POST /api/tich-hop/tuyen-sinh/cham` | TS (không có mã) | `hoc-code/src/CodeDream.HocCode/Program.cs:490-518`, record `:549-550` | `ngonNgu (python|cpp), code, tests[{dauVao, mongDoi}], soSanh` | `tests[{loai: AC|WA|CE|RE|TLE…, thoiGianMs, dauRa, loi}], soDung, tong` | Khoá `TuyenSinh.KhoaTichHop` (`:492-498`); 1–30 test (`:502`); chỉ chấm khi có hộp cách ly Docker trừ khi `ChoChamKhongCachLy` (`:500-501,506`); cắt đầu ra 500 ký tự (`:511`) |
| 18 | `GET /api/tich-hop/qldt/chuong` | QLĐT `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:35-69` (từ `GET /api/v1/khoa-hoc/muc-hoc-code` `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:33-35`) | `hoc-code/src/CodeDream.HocCode/Program.cs:522-523` → `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:99-101` | — | `[{id, ten, tenDayDu, nhom, thuTu, soBai}]` (`QuyenMuc.cs:81`) | Timeout bên gọi 5 s (`MucHocCodeService.cs:46`) |
| 19 | `GET /api/tich-hop/qldt/bai` | QLĐT `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:79-117` (từ `GET /api/v1/buoi-hoc/{id}/bai-hoc-code` `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:272-274`) | `hoc-code/src/CodeDream.HocCode/Program.cs:527-528` → `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:17-22` | — | `{chuong[], bai[{id, tieuDe, chuong, thuTu, soHienThi, maGoc}]}` (`BaiTichHop.cs:7-10`) | Không kèm đề/test/lời giải (`BaiTichHop.cs:6`); QLĐT giữ 5 phút, lỗi thì dùng bản cũ (`HocCodeClient.cs:69,82-83,98,114`); timeout 8 s (`:91`) |
| 20 | `POST /api/tich-hop/qldt/tien-do-bai` | QLĐT `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:23-61` (từ `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:230`) | `hoc-code/src/CodeDream.HocCode/Program.cs:533-539` → `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs:13-34` | `{userIds[], baiIds[]}` (`TienDoBaiTichHop.cs:7`) | `[{userId, xong, tong, bai[{baiId, tieuDe, trangThai: dung|sai|chua, lanCuoi}]}]` (`:9-11`) | ≤ 500 tài khoản, ≤ 100 bài (`:15,22-23`) → 400; timeout 10 s (`HocCodeClient.cs:33`) |

### 3.4 Dịch vụ ngoài gọi vào QLĐT — 2 route

| # | Route | Nguồn | Xác thực |
| --- | --- | --- | --- |
| 21 | `GET /api/v1/zalo/callback?code=&state=` | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:175-179` | `state` do QLĐT tạo (xem `ZaloService.XuLyCallback`) — ⚠️ chưa đọc chi tiết |
| 22 | `POST /api/v1/zalo/webhook` | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:181-187` → `qldt/src/CodeDream.Api/Services/ZaloService.cs:521-536` | `X-ZEvent-Signature` = sha256(app_id + body + timestamp + OA secret), so thời gian hằng; sai → 401; chưa có OA secret → 401 |

### 3.5 Route người dùng có phát sinh gọi tích hợp (không phải route tích hợp, nhưng cần trong ma trận luồng)

| Hệ thống | Route | Gọi sang | Nguồn |
| --- | --- | --- | --- |
| HC | `POST /api/dang-nhap` | QLĐT `POST /api/v1/auth/login`, rồi `hoc-sinh/{id}` nếu là học sinh | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:23-54` |
| HC | `POST /api/quen-mat-khau` | QLĐT route 3 | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:57-75` |
| HC | `POST /api/doi-mat-khau` | QLĐT route 4 | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:79-91` |
| HC | `POST /api/quen-tai-khoan` | QLĐT route 5 | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:95-108` |
| HC | `GET /api/toi` | QLĐT route 1 hoặc 2 (bỏ `hoc_vien`) | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:116-128` |
| HC | `GET /api/qldt/kiem-tra` | `GET {LienKetQldt:DiaChiWeb}` (web QLĐT), timeout 3 s | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:131-144` |
| HC | `POST /api/hoi-thay-co` | QLĐT route 1 + route 10 cho từng người dạy | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:149-150`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:45-75` |
| HC | `GET /api/thay-co/lop` | QLĐT route 2 (bỏ qua bộ nhớ đệm) — **chuyển nguyên `hocVien` kể cả `matKhauHocCode` xuống trình duyệt thầy cô** | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:176-177`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:163-167`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213,419,424` |
| HC | `GET /api/thay-co/lop/{lopId}/tien-do`, `.../hoc-vien/{userId}/bai-nop/{baiId}` | QLĐT route 2 | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:180-185`, `hoc-code/src/CodeDream.HocCode/TienDo/TienDoLopService.cs:29` |
| HC | Mọi API bài học (quyền chương) | QLĐT route 1 (giữ 60 s) | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:18,23-55` |
| HC | Đề thi (lớp của thầy cô / học sinh) | QLĐT route 2 / route 1 | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:95,414` |
| HO | `POST /api/dang-nhap` | QLĐT `POST /api/v1/auth/login`, rồi route 1 nếu học sinh | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18-70` |
| HO | Mọi API lớp (quyền vào lớp) | QLĐT route 1 / 2 (giữ `GiuBoNhoGiay`, mặc định 120 s) | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:67`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14,113-127` |
| QLĐT | `GET /api/v1/khoa-hoc/muc-hoc-code` (`Can(LopLich, View)`) | HC route 18 | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:33-35` |
| QLĐT | `GET /api/v1/buoi-hoc/{id}/bai-hoc-code` (`Can(DiemDanh, Update)`) | HC route 19 | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:272-274` |
| QLĐT | Nền `NhacTuDongNen` mỗi 1 phút | HC route 20 + Zalo Open API | `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:6,11,24`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:230,477-495` |
| QLĐT | `POST /api/v1/lop-hoc/gan-link-hoc-online` | không gọi HO; chỉ ghi `{HOC_ONLINE_URL}/lop/{id}` vào `link_hoc` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:44-48`, `qldt/src/CodeDream.Api/Services/LopHocService.cs:45-62`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:36-42` |
| QLĐT | `POST /api/v1/hoc-vien/{id}/tai-khoan-hoc-code`, `POST /api/v1/hoc-vien/tai-khoan-hoc-code/cap-bu` (`Can(HocVien, Update)`) | không gọi HC; cấp tài khoản trong CSDL QLĐT | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:55-63` |

**Tổng route đã ghi:** 22 route tích hợp/ngoài (mục 3.1–3.4) + 17 dòng route người dùng phát sinh gọi tích hợp (mục 3.5). Route đăng nhập dùng chung `POST /api/v1/auth/login` thuộc QLĐT `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:18-28`.

## 4. Luồng chi tiết

### 4.1 Đăng nhập HC / HO bằng tài khoản QLĐT

| Bước | HC | HO | QLĐT |
| --- | --- | --- | --- |
| Chặn dò mật khẩu | 10 lần sai / 10 phút / IP, bộ nhớ trong tiến trình (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:16-17,27-28,34`) | 10 lần sai / tài khoản, 30 / IP, cửa sổ 10 phút; giữ lượt trước khi hỏi (`hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-13`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:26,36,39`) | `/auth/login` **không có** giới hạn thử (`qldt/src/CodeDream.Api/Services/AuthService.cs:15-32`; không thấy `RateLimiter` trong `qldt/src`) |
| Gọi | `POST {DiaChiApi}/auth/login {tai_khoan, mat_khau}` không kèm khoá (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:71`) | như HC (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:109`) | Trả JWT + `user{id, ho_ten, vai_tros[{ma}]}` (`AuthService.cs:25-31`); ghi nhật ký đăng nhập (`qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:22-26`). HC/HO **bỏ JWT**, chỉ đọc `user` (`QldtClient.cs:72-75` cả hai bên) |
| Ánh xạ vai trò | `admin`→`quan-tri`; `giao_vien|tro_giang|quan_ly`→`thay-co`; `hoc_sinh`→`hoc-sinh`; khác → 403 (`hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16`, `HoiDapEndpoints.cs:40-41`) | giống HC (`hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:12-15`, `DangNhapEndpoints.cs:41`) | — |
| Học sinh | Gọi route 1 lấy `HocVienId`; 404 → 403 "chưa gắn học viên" (`HoiDapEndpoints.cs:44-48`) | Gọi route 1 (bỏ bộ nhớ) lấy `HocVienId`, `HoTen` (`DangNhapEndpoints.cs:44-56`) | — |
| Phiên | Cookie HttpOnly, SameSite=Lax, bền 7 ngày, trượt hạn (`HoiDapEndpoints.cs:51-52`, `hoc-code/src/CodeDream.HocCode/Program.cs:83-92`) | Ghi nhớ: 30 ngày trượt; không: cookie phiên ≤ 12 giờ (`DangNhapEndpoints.cs:12-14,59-66`) | — |
| Lỗi QLĐT | `QldtException`: 401/404/409/400/429 giữ mã, khác → 502; không kết nối 503; quá giờ 504 (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:133-150`) | 401/404/409/400/429 giữ mã, khác 503; 401 của nhóm tích hợp → 503 (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:204-222`) | — |

Timeout HTTP: HC 15 s (`hoc-code/src/CodeDream.HocCode/Program.cs:67`); HO 15 s, làm mới kết nối 5 phút (`hoc-online/src/CodeDream.HocOnline/Program.cs:27-29`).

### 4.2 Cấp tài khoản học code (nội bộ QLĐT, HC chỉ dùng)

| Việc | Hành vi | Nguồn |
| --- | --- | --- |
| Khi nào cấp | Tạo học viên; chốt lead (CRM) | `qldt/src/CodeDream.Api/Services/HocVienService.cs:46-47`, `qldt/src/CodeDream.Api/Services/CrmService.cs:121-122` |
| Tên đăng nhập | Họ tên viết liền không dấu, < 3 ký tự thì thêm `hocvien`, cắt 17 ký tự, trùng thì thêm số; lưu vào cột `so_dien_thoai` của `nguoi_dung` | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:24-28,124-137` |
| Mật khẩu | **Cố định `123456`** (`MatKhauMacDinh`), băm vào `nguoi_dung.mat_khau`, **lưu rõ** vào `hoc_vien.mat_khau_hoc_code` (≤ 20 ký tự) | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:25-35,139-140`, `qldt/src/CodeDream.Api/Data/AppDb.cs:128-129` |
| Cấp lại | Về `123456` (`POST /api/v1/hoc-vien/{id}/tai-khoan-hoc-code`, trả `tai_khoan_hoc_code`, `mat_khau_hoc_code`) | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:41-59`, `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:55-59` |
| Sửa tay | Tên 3–20 ký tự `[a-z0-9._]`, mật khẩu ≥ 6 | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:65-100` |
| Cấp bù | Học viên chưa có tài khoản | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:103-122` |
| Học sinh tự đặt/đổi | `mat_khau_hoc_code` = null (thầy cô không còn thấy) | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:115-116,149-153` |
| Nhật ký | Che giá trị `MatKhauHocCode` khi ghi nhật ký | `qldt/src/CodeDream.Api/Data/NhatKy.cs:169` |
| Lan truyền | Route 2 trả `mat_khau_hoc_code` cho HC và HO; HC đưa xuống trình duyệt thầy cô, in / tải CSV; HO không đọc trường này (`HocVienQldt` không có trường mật khẩu) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:120`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:26`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213,410-426`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:24` |

### 4.3 Quên mật khẩu / quên tên đăng nhập / đổi mật khẩu (HC → QLĐT)

| Luồng | Kiểm phía HC | Kiểm phía QLĐT |
| --- | --- | --- |
| Quên mật khẩu | 10 lần / 10 phút / IP (đếm trước, nguyên tử; dọn khi > 5000 khoá); tài khoản ≤ 50, SĐT ≤ 30; mật khẩu ≥ 6 (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:18-19,57-75`) | Mật khẩu 6–100; tài khoản ≤ 50; 5 lần / 30 phút / tài khoản; khớp SĐT bố hoặc mẹ (≥ 9 số) và tài khoản Active vai trò `hoc_sinh` (`qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:90-120`) |
| Quên tên đăng nhập | Dùng chung bộ đếm IP; tên ≤ 80, SĐT ≤ 30 (`HoiDapEndpoints.cs:95-108`) | Tên ≤ 60 (không dấu), SĐT 9–15 số; 5 lần / 30 phút theo SĐT và theo tên; trả `tai_khoan` (`QuenMatKhauService.cs:162-186`) |
| Đổi mật khẩu | Phải đăng nhập, vai trò học sinh; cũ ≠ "", mới 6–100 (`HoiDapEndpoints.cs:79-91`) | Mới ≠ cũ; ≤ 72 byte; 5 lần sai / 30 phút / user (`QuenMatKhauService.cs:126-156`) |

Bộ đếm cả hai bên nằm trong bộ nhớ tiến trình; khởi động lại thì mất (`qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:23`).

### 4.4 Quyền học chương (muc_hoc_code) và lớp người dạy

| Việc | Nguồn |
| --- | --- |
| QLĐT tính `muc_hoc_code` = hợp nhóm/chương các khoá của lớp đang học + mở thêm riêng còn hạn; null = không giới hạn | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:62-64,77` |
| Thầy cô cấu hình ma trận khoá × chương ở QLĐT (lấy danh sách chương từ HC route 18) | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:22-32`, `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:33-50` |
| HC giữ kết quả 60 s / học sinh; 404 → không mở chương nào; QLĐT lỗi → dùng kết quả cũ, chưa có thì 503 `ChuaTaiDuocQuyenException` | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:17-55,77-78` |
| DeepCode/thương hiệu khác có thể bỏ qua (`ThuongHieu:BoQuaMucHocCode`; DeepCode đặt `false`) | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:13,25`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9` |
| Nhóm chương theo tiền tố tên (Toán và Python, SQL, Newbie, Basic, DeepCode, còn lại "Đề thi") | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:83-102` |
| HC giữ danh sách lớp người dạy 2 phút | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:95-100` |

### 4.5 Thông báo câu hỏi mới (HC → QLĐT)

Học sinh gửi câu hỏi (≤ `SoCauMoiNgayToiDa` câu/ngày) → HC gọi route 1 → lưu câu hỏi vào `du-lieu/hoi-dap.json` → gửi route 10 cho từng người dạy của lớp; lỗi thông báo chỉ ghi log, không thử lại `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:41-76`, `hoc-code/src/CodeDream.HocCode/Program.cs:73`. Dữ liệu gửi: tiêu đề có **họ tên học sinh và tên lớp**, nội dung ≤ 120 ký tự câu hỏi, link `{DiaChiWebHocCode}/thay-co/#{id}` (`HoiDapService.cs:70-72`).

### 4.6 QLĐT → HC: chương, bài, tiến độ BTVN, nhắc Zalo

| Việc | Hành vi | Nguồn |
| --- | --- | --- |
| Địa chỉ HC | `HOC_CODE_URL` (mặc định `http://localhost:3100`); link gửi phụ huynh dùng `HOC_CODE_PUBLIC_URL` (trống = `HOC_CODE_URL`) | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:44-51,79-80` |
| Danh sách chương | `MucHocCodeService` đọc `HOC_CODE_URL` trực tiếp từ biến môi trường (không qua `AppConfig`); lỗi trả câu báo | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:40-41,50-68` |
| Danh sách bài | Bộ nhớ tĩnh 5 phút; lỗi mà có bản cũ cùng URL → dùng bản cũ | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:63-117` |
| Tiến độ BTVN | Lỗi (chưa khoá, 401/503/404, mạng) → trả câu báo, "lượt quét sau thử lại" | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:19-61` |
| Link bài | `{HOC_CODE_PUBLIC_URL}/bai.html?id={baiId}` | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:143-144` |
| Cảnh báo link nội bộ | Nhắc BTVN bật mà link là localhost/IP nội bộ/Tailscale/http → cảnh báo | `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:539-540,545` |
| Chu kỳ | Nền mỗi 1 phút (trễ 30 s lúc khởi động); tắt bằng `NHAC_TU_DONG_TAT=1` | `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:6-11,21-24` |

### 4.7 HO ↔ QLĐT: lịch, điểm danh, giờ vào lớp, trừ lương

| Việc | Hành vi | Nguồn |
| --- | --- | --- |
| Lịch (A1) | HO hỏi buổi từ now−1 ngày tới now+`XemTruocNgay` (14) | `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:145`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:38-49` |
| Đọc điểm danh (A2) | Khi cần trạng thái QLĐT | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:525` |
| Ghi điểm danh (A3) | Hàng đợi theo buổi, lưu file buổi trước khi gửi; lỗi 400/404/409 → cố định; khác → thử lại 5 s, 15 s, 60 s, rồi mỗi 120 s; quá E + 48 giờ → "Hết hạn ghi sang QLĐT" | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:216-217,288-294,365-396,670-704` |
| QLĐT xử lý A3 | Một transaction, khoá dòng buổi; không đè dòng do người ghi; `ket_thuc` → ghi vắng/có phép và báo phụ huynh | `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:127-131,296-307` |
| Giờ vào lớp người dạy (A6) | HO gửi; 400 nhiều dòng → gửi lại từng dòng; 400 do giờ có thể hết (lời "ngoài khoảng giờ"/"ở tương lai") → thử lại; 404/409/400 khác → cố định | `hoc-online/src/CodeDream.HocOnline/Lop/VaoLopGv.cs:261-286` |
| QLĐT xử lý A6 | Giữ giờ sớm nhất; sinh khoản trừ lương (`TruLuongService.ApVaoLopMuon`); dòng Admin nhập tay không bị đè | `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:27-...`, `qldt/docs/tru-luong-gv.md:243-254` |
| Dạy thay | Route 2 thêm `day_thay`, `day_thay_buoi` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:92-112,131-132`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:26-28` |
| Link lớp | QLĐT tự điền `{HOC_ONLINE_URL}/lop/{id}` cho lớp online khi trống | `qldt/src/CodeDream.Api/Services/LopHocService.cs:44-48` |
| Đọc giờ | `DocGio`: bắt buộc có độ lệch; nhận `+` bị giải mã thành dấu cách | `qldt/src/CodeDream.Api/Services/DiemDanhOnline.cs:98-106` |
| Nhật ký QLĐT | Tên thao tác A3/A6, nguồn "Lớp học online (tích hợp)" | `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:128-129,170` |

### 4.8 TS ↔ QLĐT và TS ↔ HC

- Web tuyển sinh **không có mã trong repo**; mô tả bên gọi chỉ dựa trên chú thích phía nhận: repo "AI tư vấn tuyển sinh", app `CodeDream.TuyenSinh` `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:13-15`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:24-27`.
- Lead tạo từ bài test đầu vào: chuẩn hoá SĐT VN (bỏ ký tự thừa, `84`→`0`, 10–11 số bắt đầu 0) `TichHopTuyenSinhEndpoints.cs:243-249`; tên 1–150, tuổi 3–80, điểm 0–100, mã phiên ≤ 64 (`:98-103`); cắt độ dài tên phụ huynh 150, địa chỉ 300, trình độ 2000, quan tâm 200, ghi chú 4000 (`:137-146,251-255`).
- Bài test chấm ở HC (route 17), chạy code người lạ: chỉ khi có hộp cách ly Docker (mặc định) `hoc-code/src/CodeDream.HocCode/Program.cs:487-489,500-501`.
- Nhật ký QLĐT: nguồn "Web tuyển sinh (tích hợp)"; tên thao tác cho `POST lead`, `PUT lead/{id}` `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:138-139,169`.

## 5. Dịch vụ ngoài

| Dịch vụ | Bên dùng | Điểm cuối | Xác thực / khoá (tên, không chép giá trị) | Dữ liệu gửi đi | Lỗi / thử lại | Nguồn |
| --- | --- | --- | --- | --- | --- | --- |
| Google Gemini | HC (Robo) | `https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent` / `:streamGenerateContent?alt=sse` | Header `x-goog-api-key`; khoá ô `Gemini.ApiKey` trong `api-keys.json` (nhiều khoá cách dấu phẩy) | Đề bài, khái niệm chưa dạy, kết quả chấm, thông báo lỗi, code (cắt quanh dòng lỗi khi > 300 dòng), bậc gợi ý, nhóm tuổi, câu hỏi — **không có họ tên học sinh** trong mẫu prompt | Timeout mỗi lượt 15 s, cả câu 40 s, lùi sang model khác | `hoc-code/src/CodeDream.HocCode/AI/GeminiProvider.cs:20,67-68,73`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:6-16,47,72-73`, `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:119-137`, `hoc-code/src/CodeDream.HocCode/Program.cs:22-23`, `hoc-code/src/CodeDream.HocCode/appsettings.json:101,106` |
| Anthropic Claude | HC (Robo; bộ kiểm thử dùng Message Batches) | SDK `Anthropic` (địa chỉ mặc định của SDK) | Khoá `Claude.ApiKey`; `MaxRetries = 0` | như Gemini | Bắt 429/401/403/404 → `ModelException` | `hoc-code/src/CodeDream.HocCode/AI/ClaudeProvider.cs:12,21,88-101,156-159` |
| Groq, OpenRouter, OpenAI (kiểu OpenAI) | HC — khai báo trong `appsettings.json` | `https://api.groq.com/openai/v1`, `https://openrouter.ai/api/v1`, `https://api.openai.com/v1` | `AI:NhaCungCap:*:ApiKeys` (appsettings) — `api-keys.json` chỉ có ô Gemini, Claude | như trên | ⚠️ chưa xác nhận có đang dùng | `hoc-code/src/CodeDream.HocCode/appsettings.json:13-43`, `hoc-code/src/CodeDream.HocCode/AI/OpenAiCompatProvider.cs:41` |
| LiveKit (tự lưu trữ) | HO | `{LiveKit:UrlMayChu}/twirp/livekit.RoomService/*`, `livekit.Egress/*`; trình duyệt nối `UrlTrinhDuyet` (trống = `ws://<máy>:7880`) | JWT HS256 ký bằng `LiveKit:ApiSecret`; mã học sinh hạn 10 phút, quản trị/ghi hình 5 phút; khoá thử (`secret` hoặc < 32 ký tự) bị từ chối ngoài Development | Tên phòng, danh tính, metadata, dữ liệu lớp gửi qua `SendData` | Timeout 10 s; lỗi → `LoiLiveKit` | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:10-13,31-41,83,88,118`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:26-46,58,170-183`, `hoc-online/src/CodeDream.HocOnline/Program.cs:25,111-123`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:20-28` |
| Zalo OA | QLĐT | OAuth `https://oauth.zaloapp.com/v4/oa` (`/permission`, `/access_token`); Open API `https://openapi.zalo.me` (`/v3.0/oa/message/cs`, `/v2.0/oa/getoa`); có thể đổi bằng `ZALO_OPENAPI_URL` để thử | Header `access_token`; `zalo_app_id`, `zalo_app_secret`, `zalo_oa_secret`, `zalo_access_token`, `zalo_refresh_token` lưu trong bảng `cau_hinh` của QLĐT | Tin nhắn tư vấn tới Zalo user id của phụ huynh / học sinh / giáo viên (nhắc lịch, BTVN, vắng) | Ghi lịch sử mỗi tin | `qldt/src/CodeDream.Api/Services/ZaloService.cs:27-30,104,476-494,675-680,777-800,818-820,865-866`, `qldt/src/CodeDream.Shared/Models/Operations.cs:296-300` |
| Tailscale (mạng riêng, Funnel) | HC (bộ lọc mạng); script cài đặt | Dải 100.64.0.0/10, fd7a:115c:a1e0::/48; Funnel nhận diện qua header `Tailscale-Funnel-Request` | `TruyCap:ChiTailscale` (mặc định true), `ChoCungWifi`, `ChoFunnel`, `ChoCloudflare` (mặc định false) | — | Ngoài mạng → 403 | `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:5-78`, `hoc-code/src/CodeDream.HocCode/Program.cs:106-141`, `hoc-code/src/CodeDream.HocCode/appsettings.json:11`, `hoc-code/trien-khai/cai-dat-linux.sh:269-293` |
| Cloudflare Tunnel | HC (nhận diện `CF-Connecting-IP`), HO (`UseForwardedHeaders` sau Cloudflare Tunnel) | — | `TruyCap:ChoCloudflare` | — | — | `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:33-46`, `hoc-online/src/CodeDream.HocOnline/Program.cs:106-107,129` |
| jsDelivr CDN (Pyodide 0.26.4) | Trình duyệt học sinh (HC) — chạy Python trong trình duyệt | `https://cdn.jsdelivr.net/pyodide/v0.26.4/full/pyodide.js` | — | Không gửi dữ liệu (tải thư viện) | — | `hoc-code/src/CodeDream.HocCode/wwwroot/python-worker.js:3`, `hoc-code/src/CodeDream.HocCode/wwwroot/goi-y-python-worker.js:3`, `hoc-code/src/CodeDream.HocCode/wwwroot/phieu-luu-worker.js:4` |
| npm registry, Hugging Face, storage.googleapis.com (MediaPipe) | Script cài mô hình giám sát AI của HO (chạy lúc cài, không lúc chạy) | `registry.npmjs.org` (onnxruntime-web 1.31.1), `huggingface.co/{repo}/resolve/{rev}/{file}`, `storage.googleapis.com/mediapipe-models` | Ghim phiên bản + kiểm sha256, sai → thoát mã 2 | — | Chạy lại được | `hoc-online/nhan-dien-web/tai-mo-hinh.mjs:1-15,34,48,84-104` |
| Google telemetry MediaPipe | Trình duyệt học sinh (HO) | `odml.pa.googleapis.com/v1/log` | — | **Bị chặn** trong worker | — | `hoc-online/src/CodeDream.HocOnline/wwwroot/nhan-dien/worker-cam.js:30` |
| Cài Tailscale | Script Linux | `https://tailscale.com/install.sh` (curl \| sh) | — | — | — | `hoc-code/trien-khai/cai-dat-linux.sh:270` |

Giám sát AI của HO chạy mô hình **trong trình duyệt học sinh**, máy chủ không gọi nhà cung cấp AI nào `hoc-online/src/CodeDream.HocOnline/Program.cs:32-33`.

## 6. Dữ liệu cá nhân đi qua tích hợp

| Luồng | Trường cá nhân | Đối tượng | Nguồn |
| --- | --- | --- | --- |
| QLĐT → HC/HO (route 1) | họ tên, trường học, lớp, người dạy | học sinh, GV | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:75-77` |
| QLĐT → HC/HO (route 2) | họ tên, user id, **ngày sinh**, trường, **tên đăng nhập + mật khẩu học code dạng rõ** | học sinh | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:120,133-134` |
| HC → trình duyệt thầy cô | tên đăng nhập + mật khẩu học sinh (hiện, in, CSV) | học sinh | `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213,419,424` |
| HC → QLĐT (route 3, 5) | tên đăng nhập, họ tên, **SĐT bố/mẹ**, mật khẩu mới | học sinh, phụ huynh | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:106-117` |
| HC/HO → QLĐT (login) | tài khoản + mật khẩu (rõ, qua HTTP nội bộ) | mọi người dùng | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:71`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:109` |
| HC → QLĐT (route 10) | họ tên học sinh, tên lớp, trích câu hỏi | học sinh | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:70-72` |
| HO → QLĐT (A3, A6) | điểm danh, giờ vào lớp; A6 sinh khoản trừ lương | học sinh, GV | `qldt/src/CodeDream.Shared/Dtos/DiemDanhDtos.cs:38-52`, `qldt/src/CodeDream.Shared/Dtos/TruLuongDtos.cs:8-51` |
| QLĐT → HO (A2) | danh sách học viên, điểm danh, đơn báo nghỉ | học sinh | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:191-204` |
| TS → QLĐT (lead) | tên, tên phụ huynh, SĐT, tuổi, địa chỉ, trình độ, điểm + kết quả test | khách tiềm năng (thường trẻ vị thành niên) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:26-40` |
| QLĐT → TS (lead) | như trên + người phụ trách | — | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:184-187,237-239` |
| TS → HC (chấm) | code bài test (không có định danh) | — | `hoc-code/src/CodeDream.HocCode/Program.cs:549-550` |
| QLĐT ↔ HC (tiến độ) | user id QLĐT, trạng thái bài | học sinh | `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs:7-11` |
| HC → Gemini/Claude | code, câu hỏi học sinh (có thể chứa thông tin tự gõ) — không kèm tên | học sinh | `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:126-137` |
| QLĐT → Zalo | nội dung nhắc (tên học sinh, lớp, giờ, link bài) tới Zalo user id | phụ huynh, học sinh, GV | `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:477-495`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:303-306` |

Tất cả đường gọi giữa hệ thống mặc định dùng `http://localhost:...` (không TLS) `hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-18`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:45`.

## 7. Cấu hình liên quan tích hợp (tên khoá)

| Hệ thống | Khoá | Mặc định | Nguồn |
| --- | --- | --- | --- |
| QLĐT | `TICH_HOP_HOC_CODE_KEY`, `TICH_HOP_TUYEN_SINH_KEY` | trống (tắt) | `qldt/src/CodeDream.Api/.env.example:46,61` |
| QLĐT | `HOC_CODE_URL`, `HOC_CODE_PUBLIC_URL` | `http://localhost:3100` (DeepCode mẫu 4100) | `qldt/src/CodeDream.Api/.env.example:47-49`, `qldt/src/CodeDream.Api/.env.deepcode.example:47-49` |
| QLĐT | `HOC_ONLINE_URL` | trống (tắt) | `qldt/src/CodeDream.Api/.env.example:54-57`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:78` |
| QLĐT | `ZALO_OPENAPI_URL` (chỉ để thử), `NHAC_TU_DONG_TAT` | — | `qldt/src/CodeDream.Api/Services/ZaloService.cs:28-30`, `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:7` |
| QLĐT | `CORS_ORIGINS` | `*` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:18,74` |
| QLĐT Web | `HocCodeUrl` (link menu "Hỏi đáp học code" → `/thay-co/`) | `http://localhost:3100` | `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:7-13`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:109,130` |
| HC | `LienKetQldt:DiaChiApi`, `DiaChiWeb`, `DiaChiWebHocCode` | 8080/api/v1, 3000, 3100 (DeepCode 4080, 4000, 4100) | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:9-17`, `hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:12-15` |
| HC | `ThuongHieu:FileApiKeys` (`api-keys.json` / `api-keys.deepcode.json`): `Gemini`, `Claude`, `Qldt.KhoaTichHop`, `TuyenSinh.KhoaTichHop`, `TuyenSinh.ChoChamKhongCachLy` | trống | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:43-50`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10` |
| HC | `TruyCap:*` | `ChiTailscale=true, ChoCungWifi=true, ChoFunnel=false, ChoCloudflare=false` | `hoc-code/src/CodeDream.HocCode/appsettings.json:11` |
| HO | `Qldt:DiaChiApi`, `Qldt:KhoaTichHop`, `Qldt:GiuBoNhoGiay` | 8080/api/v1, trống, 120 | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:7-15`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-18`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:4-6` |
| HO | `LiveKit:UrlMayChu`, `UrlTrinhDuyet`, `ApiKey`, `ApiSecret` | `http://localhost:7880`, trống, `devkey`, `secret` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:20-28` |
| HO | `LichHoc:*` (MoTruocPhut 15, TuKetThucSauPhut 30, ChuKyGiay 15, GiuLichGiay 60, XemTruocNgay 14) | xem nguồn | `hoc-online/src/CodeDream.HocOnline/appsettings.json:38-49` |

## 8. Con số giới hạn (tích hợp)

| Giới hạn | Giá trị | Nguồn |
| --- | --- | --- |
| A1 khoảng thời gian | ≤ 62 ngày; mặc định −1/+14 ngày | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:172-174` |
| A3 số dòng | ≤ 500 | `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:145` |
| A3/A6 giờ vào hợp lệ | [S − 120 phút, E + 240 phút] | `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:157`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:47` |
| A3/A6 hạn ghi | E + 48 giờ | `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:171`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:58`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:217` |
| A6 số dòng | 1–50; giờ không quá now + 5 phút | `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:39-48` |
| Thời lượng buổi mặc định | 90 phút | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:260`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:43` |
| Thử lại HO → QLĐT | 5 s, 15 s, 60 s, rồi 120 s | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:287-294` |
| Tiến độ BTVN | ≤ 500 tài khoản, ≤ 100 bài | `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs:15` |
| Chấm tuyển sinh | 1–30 test; cắt đầu ra/lỗi 500 ký tự; chỉ python, cpp | `hoc-code/src/CodeDream.HocCode/Program.cs:499,502,511` |
| Lead | tên ≤ 150, tuổi 3–80, điểm 0–100, mã phiên ≤ 64, SĐT 10–11 số | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:98-103,248` |
| Timeout | HC→QLĐT 15 s; HO→QLĐT 15 s; QLĐT→HC chương 5 s, bài 8 s, tiến độ 10 s; HC→web QLĐT 3 s; HO→LiveKit 10 s | `hoc-code/src/CodeDream.HocCode/Program.cs:67`, `hoc-online/src/CodeDream.HocOnline/Program.cs:28`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:46`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:33,91`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:134`, `hoc-online/src/CodeDream.HocOnline/Program.cs:25` |
| Bộ nhớ đệm | HC lớp người dạy 2 phút; HC quyền chương 60 s; HO hồ sơ/lớp 120 s; QLĐT danh sách bài 5 phút | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:96`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:18`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:69` |
| Chặn thử | xem mục 4.1, 4.3 | — |

## 9. Kiểm thử liên quan tích hợp (có trong repo)

| Dự án | File | Phủ | Nguồn |
| --- | --- | --- | --- |
| QLĐT | `qldt/tests/CodeDream.Api.Tests/HocCodeClientTests.cs` | `HocCodeClient` (gọi HC) | file |
| HC | `hoc-code/tests/CodeDream.HocCode.Tests/BaiTichHopTests.cs`, `TienDoBaiTichHopTests.cs`, `QuyenMucTests.cs`, `HoiDapTests.cs`, `DeThiTests.cs`, `SoThuTuSachTests.cs` | route 18–20, quyền chương, hỏi đáp | grep `tich-hop|TichHop` |
| HO | `hoc-online/tests/CodeDream.HocOnline.Tests/QldtClientTests.cs`, `QldtClientV3Tests.cs`; QLĐT giả `hoc-online/tests/qldt-gia/qldt_gia.py`; e2e `hoc-online/tests/e2e/kich-ban.mjs` | đọc JSON A1–A6, hàng đợi | grep |

Không tìm thấy test nào trong `qldt/tests` gọi trực tiếp nhóm `/tich-hop/hoc-code` hay `/tich-hop/tuyen-sinh`; không thấy test cho `POST /api/tich-hop/tuyen-sinh/cham` trong `hoc-code/tests` (grep `tuyen-sinh/cham` không ra kết quả). Kết quả chạy QLĐT gần nhất: 201/201 đạt `docs/_khao-sat/test-qldt.log:20`.

## 10. Lệch giữa code và README / tài liệu cũ

| # | Tài liệu nói | Code làm | Nguồn tài liệu | Nguồn code |
| --- | --- | --- | --- | --- |
| 1 | Mật khẩu học sinh "6 chữ số ngẫu nhiên" | Mật khẩu mặc định cố định `123456` | `hoc-code/README.md:424` | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:12,25,139-140` |
| 2 | API tích hợp bên QLĐT chỉ có 3 route (`hoc-sinh`, `nguoi-day`, `thong-bao`) | Có 10 route trong nhóm (thêm mật khẩu, tìm tài khoản, A1–A3, A6) | `hoc-code/README.md:435-441` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-231` |
| 3 | Chú thích: tiến độ BTVN nhận `{user_ids, bai_ids}` | QLĐT gửi camelCase `{userIds, baiIds}`; record HC là `UserIds, BaiIds` | `hoc-code/src/CodeDream.HocCode/Program.cs:531` | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:14,37`, `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs:7` |
| 4 | `khoan_tru` của A6 chỉ có `so_tien, trang_thai` | DTO trả thêm `id, ly_do_mien, tinh_vao_luong, buoi_chua_day` | `qldt/docs/tru-luong-gv.md:266` | `qldt/src/CodeDream.Shared/Dtos/TruLuongDtos.cs:23-33` |
| 5 | `khoan_tru` A6 có `id, so_tien, trang_thai, ly_do_mien, tinh_vao_luong` (không có `buoi_chua_day`) | như trên | `hoc-online/docs/thiet-ke.md:1585-1586` | `qldt/src/CodeDream.Shared/Dtos/TruLuongDtos.cs:23-33` |
| 6 | "Không gửi mật khẩu học code (`mat_khau_hoc_code`) ra trình duyệt" (nói cho HO) | Đúng ở HO, nhưng HC lại gửi `matKhauHocCode` xuống trình duyệt thầy cô | `hoc-online/docs/thiet-ke.md:62` | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:26`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213` |
| 7 | HC README hướng dẫn chạy nhanh bằng `./run.sh` | README gốc mô tả `scripts/codedream.py` tự tạo khoá; cả hai file đều tồn tại — ⚠️ cần xác nhận cái nào là cách chính thức | `hoc-code/README.md:433`, `README.md:78` | `run.sh`, `scripts/codedream.py:405` |
| 8 | Đăng nhập HO: mô tả `hoc_vien[]` trong `/nguoi-day/{id}/lop` gồm `{id, ho_ten, user_id, truong, ...}` | Code còn trả `ngay_sinh`, `tai_khoan_hoc_code`, `mat_khau_hoc_code` | `hoc-online/docs/thiet-ke.md:54` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:120` |
| 9 | `MucHocCodeService` và `AppConfig` cùng đọc `HOC_CODE_URL` nhưng theo hai cách (biến môi trường trực tiếp vs `AppConfig.HocCodeUrl` đã `TrimEnd('/')`) — không phải lệch tài liệu, ghi để người viết kiến trúc biết | — | — | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:40-41`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79` |

## 11. Rủi ro quan sát được (chỉ ghi nhận, không sửa)

| # | Rủi ro | Nguồn |
| --- | --- | --- |
| 1 | Mật khẩu học sinh mặc định giống nhau (`123456`) và lưu rõ trong CSDL QLĐT, truyền qua API tích hợp, hiển thị/in/CSV ở HC | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:35,140`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:120`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:419-424` |
| 2 | Một khoá chung cho cả HC và HO; lộ khoá ở một bên = toàn quyền nhóm `/tich-hop/hoc-code` (đặt mật khẩu học sinh qua route 4 chỉ cần `user_id` + mật khẩu cũ, ghi điểm danh, sinh khoản trừ lương, gửi thông báo cho bất kỳ ai) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60,147-152,216-231` |
| 3 | QLĐT API nghe `0.0.0.0` không có bộ lọc mạng; nhóm tích hợp chỉ dựa vào khoá; `/auth/login` không giới hạn số lần thử (HC/HO có giới hạn riêng nhưng gọi trực tiếp QLĐT thì không) | `qldt/src/CodeDream.Api/Program.cs:14`, `qldt/src/CodeDream.Api/Services/AuthService.cs:15-32` |
| 4 | Giao tiếp giữa hệ thống mặc định HTTP không mã hoá (mật khẩu người dùng đi qua `/auth/login`) | mục 6 |
| 5 | Thông tin bí mật Zalo lưu trong bảng `cau_hinh` (không thấy mã hoá) | `qldt/src/CodeDream.Api/Services/ZaloService.cs:865-872` |
| 6 | Route 10 cho phép gửi thông báo tới bất kỳ `nguoi_nhan_id`; PUT lead nhận `nguoi_id` mà không kiểm vai trò | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:224-231`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:218` |
| 7 | Chấm tuyển sinh chạy code người lạ; nếu bật `ChoChamKhongCachLy` thì chạy thẳng trên máy chủ | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:32-36`, `hoc-code/src/CodeDream.HocCode/Program.cs:500-506` |
| 8 | Bộ đếm chặn thử nằm trong bộ nhớ, mất khi khởi động lại; không chia sẻ giữa nhiều máy | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:23`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:16-19` |
| 9 | Route 2 trả `ngay_sinh` cho HC/HO dù hai bên không dùng (thừa dữ liệu) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:120`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:26`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:24` |
| 10 | Thông báo câu hỏi (route 10) lỗi thì bỏ, không có hàng đợi | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:65-75` |

## Điều chưa rõ

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Web tuyển sinh: bên gọi gọi những route nào, đăng nhập nhân viên tư vấn bằng gì (có dùng `POST /api/v1/auth/login` của QLĐT không), xử lý lỗi/thử lại ra sao? Mã không có trong repo. | Chủ dự án / người giữ repo tuyển sinh | Đặc tả API tích hợp, ma trận phân quyền tuyển sinh |
| 2 | Web tuyển sinh gọi HC `/api/tich-hop/tuyen-sinh/cham` qua đường nào? Bộ lọc Tailscale của HC chặn mọi IP ngoài loopback/Tailscale/(Wi‑Fi) trừ khi bật Funnel/Cloudflare. | Vận hành | Triển khai, sơ đồ mạng |
| 3 | `XuLyCallback` của Zalo kiểm `state` thế nào (chưa đọc chi tiết)? | Người viết 04/07 QLĐT tự đọc `qldt/src/CodeDream.Api/Services/ZaloService.cs` | Ma trận phân quyền route 21 |
| 4 | Nhà cung cấp AI Groq/OpenRouter/OpenAI khai báo trong `appsettings.json` có thực sự dùng được (khoá chỉ đọc từ `api-keys.json` cho Gemini/Claude)? | Lập trình viên HC | Danh sách bên xử lý dữ liệu (DPA) |
| 5 | Môi trường thật đặt `HOC_CODE_URL`, `LienKetQldt:DiaChiApi`, `Qldt:DiaChiApi` là localhost hay qua mạng? Có TLS không? | Vận hành | Rủi ro 4, kiến trúc triển khai |
| 6 | HC và HO có nên dùng khoá riêng (QLĐT hiện chỉ có một biến cho cả hai)? | Chủ dự án | Rủi ro 2 |
| 7 | Có chính sách nào về việc gửi code/câu hỏi của học sinh (trẻ vị thành niên) sang Google/Anthropic (hợp đồng xử lý dữ liệu, vùng lưu trữ)? — cần pháp chế xác nhận theo Luật BVDLCN 2025 / NĐ 13/2023 | Pháp chế | Hồ sơ dữ liệu cá nhân |
| 8 | `run.sh` hay `scripts/codedream.py` là cách cài đặt chính thức? (README lệch, mục 10 dòng 7) | Chủ dự án | Tài liệu triển khai |
| 9 | Tiêu chí "Đã làm" cho phần trừ lương A6: `GvVaoLopService.GhiTuLopOnline` phần ghi (sau dòng 60) chưa đọc hết trong khảo sát này — người viết đặc tả QLĐT cần đọc `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:60-140` | Người viết 03.x/07.x QLĐT | Đặc tả A6 |
| 10 | Thời hạn lưu lead từ web tuyển sinh và dữ liệu điểm danh/giờ vào lớp: chưa có trong code | Chủ dự án | Chính sách lưu trữ |
