# RTM · Ma trận truy vết yêu cầu

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Cách dùng | Mỗi dòng nối mục tiêu nghiệp vụ → yêu cầu người dùng → yêu cầu phần mềm → nơi hiện thực → kiểm thử. Ô "Kiểm thử" trống hoặc ⚠️ là khoảng trống cần bổ sung. |

## 1. Truy vết xuôi (BR → kiểm thử)

| BR | UR | FR / NFR | Hiện thực | Test tự động (L1–L4) | Ca hệ thống (L5) |
| --- | --- | --- | --- | --- | --- |
| BR-01 | UR-HS-07/08/09 | FR-RB-02, FR-RB-09, NFR-10 | `TroGiangService`, `KiemTraDapAn` | `TroGiangTests`: `HocSinhKhongTuNangBacBangLoiNoi`, `TraLoiCoCode_VietLai_RoiChuyenGiaoVien`, `ModelKiemTraBaoLo_VietLaiThanhCong`; bộ kiểm thử Robo (L4) | TC-RB-04 |
| BR-01 | UR-HS-07 | FR-RB-03, FR-RB-04 | `GoiYSoanSan`, `TroGiangService` | `NutGoiY_ChiSoanSan_LenBacQuaCacLanSuaCode_KhongGoiModel`, `NutGoiY_BamLaiChuaSuaCode_PhaiCho`, `MoiGoiYSoanSan_KhongCoKhoiCode` | TC-RB-01/02 |
| BR-02 | UR-HS-08 | FR-RB-05 | `TroGiangService`, `PhienStore` | `PhanTich_ToiDa3LanMoiBai_NhacLaiKhongTinh`, `PhanTich_CungCodeCungKetQua_KhongGoiModelLan2` | TC-RB-03 |
| BR-02 | UR-HS-09 | FR-RB-07, FR-RB-08, NFR-04 | `ProviderRegistry`, `*Provider`, `KeyPool` | `ModelDuPhong_LuiTungNac`, `ModelQuaTai_LuiTungNac`, `ModelTreo_DungDungHan_BaoBan`, `Key429_ChuyenSangKeyKhac` | — |
| BR-02 | UR-HS-10 | FR-RB-13 | `PhienStore` | `Phien_LuuXuongFile_KhoiDongLaiVanCon` | TC-RB-06 |
| BR-02 | UR-VH-03 | FR-KT-01/02 | `KiemThuRunner` | L4 | — |
| BR-03 | UR-HS-01/02 | FR-BH-01/02 | `BaiHocStore` | ⚠️ gián tiếp qua `ChamBaiTests` | — |
| BR-03 | UR-HS-03 | FR-BH-03/04/05 | `Program.cs`, `BaiHocStore` | `DocChuong_TestAnKhongNamTrongBai`; ⚠️ G-07 | — |
| BR-03 | UR-HS-04/05 | FR-CC-01..07 | `BoChayCode`, `ChamBai` | `BoChayCodeTests` (CE, TLE, RE, tiếng Việt); ⚠️ G-08 so-thuc/dong/kiem-tra | TC-CC-01..04, 06 |
| BR-03 | — | Kho bài đúng | `Data/chuong` | `LoiGiaiMauTests` (L3) | — |
| BR-03 | UR-TC-09 | Quy trình soạn bài ([DEV §8](11-quy-trinh-phat-trien.md)) | `NguonBai/`, `Data/chuong/*/goi-y` | `MoiBaiTrongChuong_CoDuGoiYWaVaTleBac1Den3_KhongCoCode`, `MoiGoiYSoanSan_KhongCoKhoiCode` | thầy cô duyệt |
| BR-03 | UR-HS-13/14/15 | FR-SQL-01..07 | `MaySql`, `sql.html`, `goi-y-sql.js` | `SqlTests` | TC-SQL-01..03 |
| BR-04 | UR-HS-05/06 | FR-TD-01..04 | `BaiNopStore`, `Program.cs` | `TienDoTests` | TC-CC-01, 06 |
| BR-04 | UR-TC-06/07, UR-QT-01 | FR-TD-05/06 | `TienDoLopService` | `TienDoLopTests` (4 ca, gồm chặn lớp khác và cho admin) | TC-TD-01..04 |
| BR-05 | UR-HS-11/12 | FR-HD-01..05, 08 | `HoiDapService`, `HoiDapStore` | `HoiDapTests`: `HocSinhGui_GanDungLop_…`, `GioiHanSoCauMoiNgay`, `NhanTiepKemCode_…`, `HocSinhKhac_KhongXemDuoc` | TC-HD-01, 03, 05, 06 |
| BR-05 | UR-TC-01..04 | FR-HD-04, 06, 07, 09 | `HoiDapService`, `thay-co.js` | `ThayCoLopKhac_KhongXemDuoc_QuanTriXemDuoc`, `TraLoiQuaLai_TrangThaiVaChuaDoc`, `ThayCoKhongTraLoiDuoc…` | TC-HD-02, 04, 05 |
| BR-06 | UR-K-01 | FR-XT-01..04 | `HoiDapEndpoints`, `QldtClient`, `NguoiDung` | `DangNhap_DocDungDinhDangQldt`, `DangNhapSai_Nem401`, `HocSinh_DocHocVienVaLop`; ⚠️ G-03 | TC-XT-03 |
| BR-06 | UR-K-02/03 | FR-XT-06/07 | `HoiDapEndpoints`, `QldtClient` | `DatLaiMatKhauHocSinh_…`, `TimTaiKhoanHocSinh_…`; ⚠️ G-04 giới hạn lần thử | TC-XT-05/06 |
| BR-06 | UR-TC-05 | FR-HD-10 | `HoiDapService.LopCuaThayCoAsync` | `LopNguoiDay_DocSnakeCase_VaGuiKhoa` | — |
| BR-06 | UR-TC-08 | FR-TH-03 | `/qldt/kiem-tra` | — | thủ công |
| BR-07 | UR-HS-09, UR-VH-01/02 | FR-RB-06, 10, 11, 14..16, NFR-16 | `TroGiangService`, `PromptBuilder`, `ThongKeToken` | `VuotHanMuc_NemLoi`, `CauHoiLapLai_TraTuBoNho_KhongGoiModel`, `CatCode_…`, `CatLichSu_…`, `HuongDanVaDeBaiTachRieng_DeCacheDuoc` | TC-RB-05, 07 |
| BR-08 | UR-K-04 | FR-XT-05, FR-XT-08 | middleware `Program.cs` | ⚠️ G-01, G-04 | TC-XT-01, 02, 04, 07 |
| BR-08 | UR-VH-05 | FR-MG-01/02 | `LocMang` | ⚠️ G-02 | TC-MG-01/02 |
| BR-08 | UR-HS-05 | FR-CC-04, FR-CC-08, NFR-08 | `DuocChayCode`, `HopDocker` | `HopDockerTests` (L2); ⚠️ G-05 | TC-CC-05 |
| BR-08 | — | FR-SQL-02, 06 | `MaySql` | `CsdlAnKhongCongKhai` | TC-SQL-02 |
| BR-08 | — | NFR-06, NFR-17 | `.gitignore`, `PromptBuilder` | — (rà soát S-08) | — |
| BR-09 | UR-TS-01 | FR-TH-02 | `Program.cs` | ⚠️ G-06 | — |
| BR-08 | UR-VH-04 | NFR-15 | `trien-khai/*` | — | OPS §3 |

## 2. Truy vết ngược (module → yêu cầu)

| Module / file | Yêu cầu |
| --- | --- |
| `Program.cs` | FR-XT-04, 08, 10 · FR-MG-01/02 · FR-BH-02/03 · FR-CC-03/04 · FR-TD-03/04 · FR-RB-01, 08, 12 · FR-TH-02 |
| `HoiDap/HoiDapEndpoints.cs` | FR-XT-01..03, 05..09 · FR-HD-09 · FR-TH-03 |
| `HoiDap/HoiDapService.cs`, `HoiDapStore.cs` | FR-HD-01..10 |
| `HoiDap/NguoiDung.cs` | FR-XT-02 |
| `TienDo/BaiNopStore.cs` | FR-TD-01/02, NFR-05 |
| `TienDo/TienDoLopService.cs` | FR-TD-05/06 |
| `ChayCode/BoChayCode.cs`, `HopDocker.cs` | FR-CC-01..05, 08, 09, NFR-08 |
| `ChayCode/ChamBai.cs` | FR-CC-06/07 |
| `ChayCode/MaySql.cs` | FR-SQL-01..07 |
| `TroGiang/*` | FR-RB-02..13, 16 · NFR-10 |
| `AI/*` | FR-RB-07, 14, 15 |
| `Services/BaiHocStore.cs`, `GoiYSoanSan.cs` | FR-BH-01, 05 · FR-RB-03 |
| `LienKet/QldtClient.cs` | FR-TH-01 |
| `LienKet/LocMang.cs` | FR-MG-01/02 |
| `KiemThu/KiemThuRunner.cs` | FR-KT-01/02 |

## 3. Thống kê độ phủ

| Nhóm | Số FR | Có test tự động | Chỉ kiểm thủ công / chưa |
| --- | --- | --- | --- |
| XT (xác thực) | 10 | 5 | 5 (FR-XT-02, 04, 05, 08, 10) |
| MG (mạng) | 2 | 0 | 2 |
| BH (bài học) | 5 | 3 | 2 |
| CC (chạy, chấm) | 9 | 6 | 3 (FR-CC-04, 06 một phần, 09) |
| SQL | 7 | 5 | 2 |
| TD (tiến độ) | 6 | 6 | 0 |
| RB (Robo) | 16 | 14 | 2 (FR-RB-12 qua NDJSON endpoint, 16) |
| HD (hỏi thầy cô) | 10 | 10 | 0 |
| TH (tích hợp) | 3 | 1 | 2 |
| KT (kiểm thử Robo) | 2 | — (là công cụ kiểm thử) | — |

Mục tiêu: phủ toàn bộ FR mức `M` bằng test tự động — làm các mục G-01..G-08 trong [kế hoạch kiểm thử](08-ke-hoach-kiem-thu.md).
