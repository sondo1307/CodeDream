# Bảo lưu và tái tục khoá học

Trang web: **Đào tạo → Bảo lưu & tái tục** (`/bao-luu-tai-tuc`, tab "Cần tái tục" và "Bảo lưu"). Nút **Bảo lưu…** ở panel "Lớp học tham gia" của học viên (chọn "Bảo lưu" ở ô trạng thái cũng mở quy trình này). Ba thẻ trên Tổng quan: cần tái tục, tỉ lệ tái tục, bảo lưu sắp hết hạn.

Mã: `qldt/src/CodeDream.Api/Services/BaoLuuTaiTucService.cs`, `Endpoints/BaoLuuTaiTucEndpoints.cs`, `Services/BaoLuuNen.cs`; model `CodeDream.Shared/Models/BaoLuuTaiTuc.cs`; bảng `bao_luu`, `cham_soc_tai_tuc`, cột `ghi_danh.hoc_phi_chot` (migration `BaoLuuTaiTuc`).

## Ai dùng được

| Vai trò | Quyền |
| --- | --- |
| Admin, Lễ tân/Kế toán | Mọi lớp. Sửa được số tiền bảo lưu (cần `hoc_phi:update`). |
| Quản lý | Chỉ lớp mình quản lý (`lop_hoc.quan_ly_id`). Số tiền bảo lưu theo gợi ý, không sửa được. |
| Sale, Giáo viên, Trợ giảng, PH/HS | Không (API cần `hoc_vien:update`, vai trò khác 403). |

Cấu hình (`PUT /bao-luu-tai-tuc/cau-hinh`): chỉ Admin. Mọi thao tác ghi vào Nhật ký thao tác như các thao tác khác.

## Bảo lưu

1. Từ ghi danh **đang học** → nhập ngày bắt đầu (mặc định hôm nay), hạn (mặc định +90 ngày, cấu hình `han_mac_dinh_ngay`), lý do.
2. Hệ thống tính:
   - **Đã học** = số buổi không huỷ của lớp từ ngày ghi danh tới trước ngày bắt đầu bảo lưu. **Tổng** = số buổi của khoá (khoá chưa đặt số buổi → số buổi không huỷ của lớp). Còn lại = tổng − đã học.
   - **Đã đóng ròng** = đã thu − đã hoàn + chuyển đến − chuyển đi (cùng cách tính với công nợ).
   - **Giá trị đã học** = học phí ÷ tổng buổi × đã học (tròn nghìn đồng). **Tiền gợi ý bảo lưu** = đã đóng ròng − giá trị đã học, không âm.
   - Người có `hoc_phi:update` sửa được số tiền (0 … đã đóng ròng).
3. Ghi danh → `bao_luu`, rời danh sách điểm danh, lớp online, web học code (các nơi này chỉ lấy ghi danh đang học). Học viên không còn lớp đang học → trạng thái học viên `bao_luu`.
4. Ghi danh cũ được **chốt học phí** (`hoc_phi_chot`): còn tiền bảo lưu → đã đóng ròng − tiền bảo lưu; không có → giá trị đã học. Nhờ vậy khi đang bảo lưu ghi danh không hiện là còn nợ (trừ khi đóng thiếu so với phần đã học) và không bị nhắc phí.

Hết hạn: không có trạng thái lưu riêng, tính khi đọc (`het_han` khi hạn < hôm nay, `sap_het_han` khi còn ≤ `nhac_truoc_ngay` = 7 ngày). **Không tự xoá tiền** bảo lưu. Chạy nền mỗi giờ (`BaoLuuNen`, tắt cùng `NHAC_TU_DONG_TAT=1`) gửi **thông báo trong app** một lần cho quản lý của lớp (lớp không có quản lý → Admin). Gia hạn thì nhắc lại theo hạn mới.

### Học lại

- **Chọn chính lớp cũ** (quay lại): ghi danh cũ đang học lại, bỏ học phí chốt (kiểm tra sĩ số).
- **Chọn lớp khác** (cùng khoá hoặc khoá khác, lớp chưa kết thúc): tạo ghi danh mới theo luật ghi danh thường; tiền bảo lưu chuyển bằng cặp thanh toán `chuyen_di` (ghi danh cũ) / `chuyen_den` (ghi danh mới), phương thức `bao_luu`. Đây **không phải doanh thu mới** (báo cáo doanh thu chỉ đếm `da_thanh_toan`). Ghi danh cũ → `nghi`, công nợ 0. Công nợ ghi danh mới = học phí khoá mới − tiền bảo lưu.
- **Huỷ bảo lưu**: như quay lại lớp cũ nhưng không kiểm sĩ số (dùng khi bảo lưu nhầm).
- Bảo lưu quá hạn vẫn học lại được.

## Tái tục

**Cần tái tục** = ghi danh đang học / hoàn thành ở lớp (không phải lớp học thử):

- lớp đang học còn ≤ `nguong_buoi` (4) buổi không huỷ chưa tới giờ (lớp chưa sinh buổi nào thì bỏ qua), hoặc
- lớp hoàn thành có ngày kết thúc (không có thì buổi cuối) trong `so_ngay_sau_ket_thuc` (60) ngày qua,

bỏ học viên nghỉ hẳn, học viên đang có bảo lưu mở, và học viên đã có ghi danh đang học ở lớp khác đang học / sắp mở / tạm dừng (trừ lớp cũng đang sắp/vừa kết thúc).

Chăm sóc (`PUT /tai-tuc/{ghi_danh_id}/cham-soc`): chưa liên hệ / đã liên hệ / hẹn (cần ngày hẹn) / không tái tục (cần lý do). Danh sách mặc định ẩn "không tái tục".

**Tái tục**: gợi ý **khoá tiếp theo** = khoá có "Khoá tiên quyết" là khoá hiện tại (chưa đặt → chọn tay mọi lớp), kèm lớp sắp mở / đang học còn chỗ của các khoá đó. Tạo ghi danh mới như ghi danh thường (khoản phải thu = học phí khoá mới), chăm sóc → `da_tai_tuc`.

**Tỉ lệ tái tục** (kỳ `ky_ty_le_ngay` = 90 ngày) = số học viên có lớp hoàn thành trong kỳ đã ghi danh lớp khác sau ngày ghi danh lớp đó ÷ số học viên có lớp hoàn thành trong kỳ.

## API

| Phương thức | Đường dẫn | Mô tả |
| --- | --- | --- |
| GET | `/api/v1/bao-luu?trang_thai=&hoc_vien_id=` | Danh sách: trống = đang mở; `dang_bao_luu`/`sap_het_han`/`het_han` (hiệu lực); `da_hoc_lai`; `da_huy`; `tat_ca` |
| GET | `/api/v1/bao-luu/goi-y?ghi_danh_id=&ngay_bat_dau=` | Số buổi, tiền gợi ý trước khi bảo lưu |
| POST | `/api/v1/bao-luu` | Bảo lưu `{ghi_danh_id, ngay_bat_dau?, han_bao_luu?, ly_do, so_tien_bao_luu?, ghi_chu?}` |
| PUT | `/api/v1/bao-luu/{id}` | Gia hạn / sửa `{han_bao_luu?, ly_do?, so_tien_bao_luu?, ghi_chu?}` |
| POST | `/api/v1/bao-luu/{id}/hoc-lai` | `{lop_hoc_id, ngay_ghi_danh?, ghi_chu?}` |
| POST | `/api/v1/bao-luu/{id}/huy` | `{ly_do?}` |
| GET | `/api/v1/tai-tuc?cham_soc=` | Cần tái tục: trống = trừ không tái tục; `tat_ca`; hoặc mã trạng thái chăm sóc |
| GET | `/api/v1/tai-tuc/thong-ke` | Số liệu (cũng nằm trong `GET /bao-cao/tong-quan` → `bao_luu_tai_tuc`) |
| GET | `/api/v1/tai-tuc/goi-y?ghi_danh_id=` | Khoá tiếp theo, lớp đang tuyển |
| POST | `/api/v1/tai-tuc` | `{ghi_danh_id, lop_hoc_id, ngay_ghi_danh?, ghi_chu?}` |
| PUT | `/api/v1/tai-tuc/{ghi_danh_id}/cham-soc` | `{trang_thai, ngay_hen?, ly_do?, ghi_chu?}` |
| GET / PUT | `/api/v1/bao-luu-tai-tuc/cau-hinh` | `{han_mac_dinh_ngay, nhac_truoc_ngay, nguong_buoi, so_ngay_sau_ket_thuc, ky_ty_le_ngay}`; PUT chỉ Admin |
