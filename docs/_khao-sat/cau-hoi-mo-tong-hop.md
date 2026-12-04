# Tổng hợp Câu hỏi mở (trích tự động từ mục "Câu hỏi mở" của từng tài liệu, 2026-12-03)

## docs/00-thuat-ngu.md (9 câu)

| 1 | Ai duyệt tài liệu thuật ngữ: chủ dự án, đại diện giáo viên, hay cả hai? | Chủ dự án | Trạng thái tài liệu, bảng phê duyệt |
| 2 | Quy ước mã tài liệu chung cho bộ `docs/` là gì (đang tạm dùng `TL-00-TN`)? | Chủ dự án | Phần đầu mọi tài liệu (Vấn đề mở số 5) |
| 3 | Tên gọi chính thức dùng với người ngoài (đối tác, cơ quan quản lý): "web học code" hay "HocCode"; "lớp học online" hay "HocOnline"; "QLĐT" viết đầy đủ thế nào? | Chủ dự án | Cách viết trong BRD và hồ sơ dữ liệu học sinh |
| 4 | Thống nhất dùng "học sinh" (người dùng đăng nhập) và "học viên" (hồ sơ QLĐT) như tài liệu này đề xuất, hay gộp một từ? | Chủ dự án, đại diện giáo viên | Câu chữ trong URD, giao diện |
| 5 | Tên chính thức và chủ sở hữu của web tuyển sinh (repo "AI tư vấn tuyển sinh", app `CodeDream.TuyenSinh` theo chú thích code) là gì? Repo đó có thuộc phạm vi bộ tài liệu không? | Chủ dự án | Phạm vi tích hợp, mục 1 và 6 |
| 6 | Có đổi tên một trong hai "chế độ thử" để tránh nhầm (Vấn đề mở số 4)? | Chủ dự án, lập trình viên | Thuật ngữ trong SRS và giao diện |
| 7 | Sau khi Nộp, web học code trả về trình duyệt đầu vào, đầu ra mong đợi của từng test ẩn (cắt 2000 ký tự), chỉ che khi bài nằm trong đề thi chưa đóng (`hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:36-50`, `hoc-code/src/CodeDream.HocCode/Program.cs:478-480`), trong khi chú thích ở `hoc-code/src/CodeDream.HocCode/Program.cs:255` nói test ẩn ở lại máy chủ. Đây là chủ ý (để học sinh tự sửa) hay cần che? | Chủ dự án, đại diện giáo viên | Định nghĩa "test ẩn"; rủi ro lộ test ẩn ([10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md)) |
| 8 | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs` (thiết bị bắt buộc) chưa được commit lúc viết. Tính năng này có thuộc bản phát hành không, khi nào commit? | Lập trình viên | Thuật ngữ "Thiết bị bắt buộc"; nguồn kiểm được của mục 5 |
| 9 | Danh sách học sinh bị mời ra (`BiMoiRa`, giữ trong trạng thái lớp ở bộ nhớ, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:62`) có tự xoá khi buổi kết thúc hoặc máy chủ khởi động lại không? Code chỉ thấy chỗ thêm (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:360`) và chỗ bỏ bằng "cho vào lại" (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:389`). | Lập trình viên | Định nghĩa "Mời ra" |

## docs/01-BRD.md (20 câu)

| 1 | Ai là người duyệt BRD (chủ dự án, đại diện Ban giám đốc, đại diện giáo viên)? | Chủ dự án | Mục 10; hiệu lực tài liệu |
| 2 | Thời hạn lưu dữ liệu học sinh (bài nộp, phiên Robo, hỏi đáp, lượt thi, ghi hình, ảnh kiểm tra, thư mục lớp, dữ liệu QLĐT)? Hiện trạng code: HC và QLĐT không có cơ chế xoá theo thời gian; HO có cảnh báo / ảnh AI chưa đánh giá xoá sau 7 ngày, file buổi điểm danh online xoá sau 30 ngày, chat lớp xoá khi kết thúc lớp, ảnh kiểm tra xoá ảnh cũ nhất theo trần dung lượng (không theo thời gian); ảnh AI đã gắn nhãn (`nhan/`, kèm định danh học sinh), ghi hình và thư mục lớp **không** bị xoá tự động (chi tiết và nguồn ở HO-BR-04, HO-BR-07) | Chủ dự án, pháp chế | HC-BR-14, HO-BR-04, HO-BR-07; hồ sơ tuân thủ |
| 3 | Thứ tự ưu tiên rủi ro (ví dụ sao lưu, mật khẩu lưu rõ, quên mật khẩu)? | Ban giám đốc | Mục 8; kế hoạch xử lý ở tài liệu 10 |
| 4 | Danh sách ngoài phạm vi (học phí? CRM? web tuyển sinh?) | Ban giám đốc | Mục 5.2; QL-BR-04, QL-BR-12 |
| 5 | Các chỉ tiêu chưa có trong code (0 sự cố an ninh, số bài tối thiểu, ngân sách AI/tháng, chỉ số động lực) có được chấp nhận không, giá trị bao nhiêu? | Ban giám đốc | HC-BR-03, HC-BR-06, HC-BR-07, HC-BR-11 |
| 6 | P6–P9 có đúng là vấn đề nghiệp vụ Ban giám đốc đặt ra? Mô tả AS-IS của bản 1.0 còn đúng? | Ban giám đốc | Mục 2, mục 6.1 |
| 7 | App di động có cần phục vụ DeepCode không? | Chủ dự án | DC-BR-04 |
| 8 | Có cần khoá tích hợp riêng cho HC và HO thay vì dùng chung? | Chủ dự án | TH-BR-09 |
| 9 | Yêu cầu RPO/RTO cho sao lưu QLĐT và dữ liệu file của HC, HO? | Ban giám đốc, vận hành | QL-BR-13 |
| 10 | Web tuyển sinh có đang chạy và gọi API tích hợp thật không; ai sở hữu mã của nó? | Chủ dự án | TH-BR-02, TH-BR-03; giả định A-05 |
| 11 | LiveKit chạy trên VPS bên ngoài có phải cấu hình chính thức không (liên quan ràng buộc "không thuê cloud" và dữ liệu hình ảnh học sinh ra khỏi trung tâm)? | Chủ dự án, vận hành | Giả định A-06; vấn đề mở 4 |
| 12 | Cơ sở pháp lý cho giám sát AI, ghi hình, gửi dữ liệu tới nhà cung cấp AI (đồng ý của phụ huynh, chuyển dữ liệu ra nước ngoài) theo Luật BVDLCN 2025 và NĐ 13/2023/NĐ-CP | Pháp chế | Ràng buộc C-04; mục 8 |
| 13 | Các giả định A-01 đến A-04 (QLĐT luôn sẵn sàng, quy mô, trình duyệt, gói AI miễn phí) còn đúng? | Chủ dự án | Mục 7 |
| 14 | Lớp thí điểm (HC và HO) nào, thời gian nào để nghiệm thu? | Ban giám đốc, đại diện giáo viên | Mục 9 |
| 15 | Bắt buộc camera / chia sẻ màn hình (HO-BR-06) đang chưa commit: có đưa vào bản phát hành không? | Chủ dự án | HO-BR-06 |
| 16 | Lead từ web tuyển sinh được lưu vào QLĐT, nhưng module CRM (nơi sale / tư vấn xem lead) đang tắt bằng cờ `TinhNang.Sale = false`: hiện ai xem và xử lý lead, qua giao diện nào? | Chủ dự án, bộ phận tư vấn | TH-BR-03, QL-BR-12; mục 6.2 |
| 17 | Khoá tích hợp `TICH_HOP_HOC_CODE_KEY` của hai thương hiệu trên máy chủ thật có khác nhau không? | Vận hành | DC-BR-03 |
| 18 | Máy chủ dùng PostgreSQL cài riêng (portable / Homebrew) thay cho Docker compose thì PostgreSQL nghe ở địa chỉ nào? | Vận hành | Ràng buộc C-03 |
| 19 | Ảnh giám sát AI đã gắn nhãn (`nhan/`, `manifest.jsonl` kèm định danh học sinh) giữ vô thời hạn: mục đích là gì (huấn luyện mô hình?), có cần thời hạn xoá và đồng ý của phụ huynh không? | Chủ dự án, pháp chế | HO-BR-04, HO-BR-07 |
| 20 | Nhật ký thao tác QLĐT bỏ sót thao tác qua API tích hợp, SQL thô và một số bảng: mức này có đủ cho yêu cầu truy vết không? | Chủ dự án | QL-BR-07 |

## docs/02-URD.md (21 câu)

| 1 | Ai là người duyệt tài liệu (tên chủ dự án, tên đại diện giáo viên)? | Chủ dự án | Bảng thông tin đầu tài liệu |
| 2 | Phạm vi loại trừ: học phí, CRM (sale) có nằm ngoài phạm vi không? (QL-UR-NV-03, QL-UR-NV-05) | Chủ dự án | Mục 5.4, mục 1 |
| 3 | Thứ tự ưu tiên giữa các yêu cầu (bản cũ có MoSCoW không nguồn, đã bỏ) | Chủ dự án, đại diện giáo viên | Kế hoạch phát triển, kiểm thử |
| 4 | Số lượng người dùng dự kiến theo từng actor (bản cũ: vài trăm học sinh, vài chục thầy cô, 1–3 quản trị, 1–2 vận hành; không có căn cứ trong code) | Chủ dự án | Yêu cầu hiệu năng trong SRS |
| 5 | Thời hạn lưu dữ liệu học sinh (bài nộp, phiên Robo, câu hỏi, lượt thi, video, ảnh kiểm tra, ảnh bằng chứng AI)? Code HC không có cơ chế xoá; HO có một số hạn riêng | Chủ dự án, pháp chế | QL-UR-PH-06, tài liệu 10 |
| 6 | Có cần và lấy đồng ý của phụ huynh cho ghi hình, chụp kiểm tra, giám sát AI (mặc định bật) không, theo hình thức nào? (QL-UR-PH-05) — cần pháp chế xác nhận | Chủ dự án, pháp chế | HO-UR-HS-06, HO-UR-HS-08, HO-UR-HS-09, HO-UR-GV-05, HO-UR-GV-10 |
| 7 | Có cần báo cho học sinh khi thầy cô chụp kiểm tra màn hình/camera không? (HO-UR-HS-09) | Đại diện giáo viên, pháp chế | Trải nghiệm học sinh, dữ liệu cá nhân |
| 8 | `GET /api/thong-ke` cho mọi người đã đăng nhập (kể cả học sinh) xem là chủ ý? (HC-UR-VH-02) | Chủ dự án | Ma trận phân quyền |
| 9 | Trợ giảng và quản lý lớp là `thay-co` ở HC/HO, nhưng menu "Hỏi đáp học code" của QLĐT chỉ hiện cho `admin`, `giao_vien` (`qldt/src/CodeDream.Ui/Layout/AppLayout.razor:130`). Có cần hiện cho trợ giảng, quản lý? | Chủ dự án | QL-UR-GV-08, HC-UR-GV-01 |
| 10 | Mọi người dạy sửa/xoá được mọi bài trong ngân hàng bài (HC-UR-GV-08). Có cần giới hạn theo người tạo hoặc có bước duyệt (HC-UR-GV-13)? | Chủ dự án, đại diện giáo viên | Chất lượng nội dung bài |
| 11 | "Sân chơi SQL" (HC-UR-HS-17) còn là nhu cầu không, giao diện ở đâu? | Lập trình viên, giáo viên | Mục 3.2 |
| 12 | Yêu cầu màn hình ≥ 1280 px, điện thoại không phải mục tiêu (bản cũ) còn đúng không? | Đại diện giáo viên | Mục 9 |
| 13 | App di động QLĐT: địa chỉ API khi phát hành, có bản cho DeepCode không? (QL-UR-PH-04, DC-UR-PH-01) | Chủ dự án, vận hành | Phụ huynh DeepCode |
| 14 | Web tuyển sinh thật có đang gọi các API tích hợp không, từ mạng nào (Tailscale, LAN, Cloudflare)? (TH-UR-HT-01 đến TH-UR-HT-04) | Chủ dự án, vận hành | Phạm vi TH, ma trận phân quyền tầng mạng |
| 15 | Cách duyệt đề và gợi ý soạn sẵn do AI soạn (HC-UR-GV-13) | Đại diện giáo viên | Quy trình phát triển (tài liệu 11) |
| 16 | Giao diện Blazor QLĐT có kiểm quyền riêng ngoài việc ẩn/hiện menu không? (mở đầu mục 5) | Lập trình viên | Ma trận phân quyền |
| 17 | Khi nhập Excel, giao diện có bắt buộc bước kiểm tra (`xac_nhan=0`) trước khi ghi không? Máy chủ cho gửi thẳng `xac_nhan=1` (QL-UR-QT-07) | Lập trình viên, chủ dự án | Chất lượng dữ liệu nhập |
| 18 | Quản lý của lớp có cần ghi điểm danh không? Ma trận mặc định chỉ cho `quan_ly` xem `diem_danh`, nên nhánh "quản lý của lớp" trong kiểm phạm vi buổi không có tác dụng với quản lý thuần (QL-UR-GV-02, UC-76) | Chủ dự án | Ma trận phân quyền QLĐT |
| 19 | Trợ giảng ghi được đánh giá cuối khoá và phiếu nhưng không đọc được (GET cần `lop_lich:view`, trợ giảng có ma trận rỗng). Có cần cho trợ giảng đọc không? (QL-UR-GV-04) | Chủ dự án, đại diện giáo viên | Ma trận phân quyền QLĐT |
| 20 | Người dạy thay có được điều khiển lớp online (chụp kiểm tra, mic, chia nhóm, ghi hình, bảng trắng…) ngoài buổi mình dạy thay không? Code hiện chỉ chặn vào lớp, kết thúc, điểm danh (HO-UR-GV-01) | Chủ dự án | Ma trận phân quyền HO, rủi ro dữ liệu học sinh |
| 21 | Web tuyển sinh có kiểm `duoc_tu_van` trước khi gán người tư vấn không? QLĐT chỉ kiểm người dùng tồn tại và chỉ gán khi lead chưa có người (TH-UR-HT-04) | Chủ dự án, đội web tuyển sinh | Phạm vi TH, phân quyền lead |

## docs/03-SRS.md (23 câu)

| 1 | Ai duyệt tài liệu này (tên chủ dự án, tên đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thời hạn lưu dữ liệu học sinh ở từng hệ thống (bài nộp, phiên chat, hỏi đáp, lượt thi, nhật ký thao tác, bản ghi hình, ảnh kiểm tra, mẫu có nhãn AI)? Code không có cơ chế xoá theo thời hạn ở HC, QL; HO chỉ có cho một số kho | Chủ dự án, pháp chế | HC-NFR-28, QL-NFR-08, HO-NFR-13 |
| 3 | Thứ tự ưu tiên rủi ro và ưu tiên các NFR "Đề xuất"? | Chủ dự án | Kế hoạch làm tiếp |
| 4 | Danh mục ngoài phạm vi (ví dụ học phí, CRM)? | Chủ dự án | Mục 1.2 |
| 5 | Mục tiêu hiệu năng (p95, số người dùng đồng thời) có giữ như bản 1.0 không, và cấu hình máy chủ thật là gì? | Chủ dự án, vận hành | HC-NFR-06, HC-NFR-10 |
| 6 | RPO/RTO mong muốn; có sao lưu ngoài code không? | Vận hành | HC-NFR-15, QL-NFR-22 |
| 7 | Máy chủ thật có Docker và image `codedream-cham:1` không? Hệ điều hành nào? | Vận hành | HC-NFR-22, HC-NFR-23, TH-NFR-06 |
| 8 | `ChoCungWifi: true` là chủ ý cho môi trường thật hay chỉ để thử? | Chủ dự án | HC-NFR-21 |
| 9 | Các web có luôn chạy sau HTTPS (Cloudflare Tunnel, Tailscale Funnel) không? Lời gọi tích hợp có đi qua mạng không? | Vận hành | HC-NFR-27, HO-NFR-02, QL-NFR-13, TH-NFR-08 |
| 10 | Danh sách trình duyệt và mức trợ năng mục tiêu? | Chủ dự án, đại diện giáo viên | HC-NFR-32, HC-NFR-34 |
| 11 | DeepCode có nên bỏ qua quyền học chương (`BoQuaMucHocCode`)? | Chủ dự án | Vấn đề mở số 8 |
| 12 | API QLĐT hai thương hiệu có đang dùng chung thư mục khoá Data Protection và kho file không? | Vận hành | DC-NFR-06 |
| 13 | App di động QLĐT đã phát hành chưa, dùng cho DeepCode không? | Chủ dự án | DC-NFR-07, QL-NFR-15 |
| 14 | Tài khoản trong khối "Đăng nhập nhanh (test)" có còn đúng trên máy chủ thật không? | Chủ dự án | QL-NFR-16 |
| 15 | Đã có thoả thuận xử lý dữ liệu với nhà cung cấp AI (Google, Anthropic) và nơi đặt máy chủ LiveKit (theo README là VPS ở nước ngoài) chưa? Chuyển dữ liệu ra nước ngoài đã đánh giá chưa? | Pháp chế | HC-NFR-25, HO-NFR-22 |
| 16 | Đã có căn cứ đồng ý của phụ huynh cho giám sát AI (mặc định bật), ghi hình, ảnh kiểm tra chưa? | Pháp chế, chủ dự án | HO-NFR-07, HO-NFR-15 |
| 17 | HC và HO có nên dùng khoá tích hợp riêng? Web tuyển sinh gọi HC/QLĐT qua đường mạng nào, xử lý lỗi thế nào (không có mã bên gọi)? | Chủ dự án, vận hành | TH-NFR-01, TH-NFR-09 |
| 18 | 68 ca hỏng của `dotnet test` hoc-code ngày 2026-12-02 có đúng do máy chạy test thiếu `python3` (test Robo phiêu lưu gọi thẳng `python3`) không? Máy chạy test có bắt buộc cài Python thật không? | Lập trình viên | HC-NFR-35 |
| 19 | Log ứng dụng ghi ở đâu, giữ bao lâu (có thể chứa danh tính học sinh)? Code không cấu hình nơi ghi log | Vận hành, pháp chế | HO-NFR-13, QL-NFR-08 |
| 20 | Khi QLĐT ngừng, người đã có cookie đăng nhập HC/HO còn dùng được chức năng nào (đăng nhập mới thì hỏng; chức năng cần lớp/quyền chương phải gọi QLĐT)? | Lập trình viên, vận hành | Mục 2.5, HC-NFR-13 |
| 21 | Web học code CodeDream và DeepCode (không cấu hình Data Protection) chạy trên máy chủ thật có dùng chung vòng khoá ký cookie không, tức phiếu đăng nhập của thương hiệu này có được thương hiệu kia giải mã không? | Lập trình viên, vận hành | DC-NFR-01, DC-NFR-08 |
| 22 | QLĐT có (hoặc cần) chức năng khôi phục bản ghi đã xoá mềm không? | Chủ dự án, lập trình viên | QL-NFR-21 |
| 23 | Giao diện HC/HO có quy ước cấm dùng framework hoặc bước build không, hay chỉ là hiện trạng? | Lập trình viên | RB-03 |

## docs/03.1-SRS-hoc-code.md (16 câu)

| 1 | ⚠ Cần xác nhận: lời giải DeepCode có ở `hoc-code/NguonBai/deepcode/loigiai` nhưng trang soạn bài tìm ở `NguonBai/<id chương>/loigiai`, nên không thấy. Có cần cho trang soạn bài đọc `NguonBai/deepcode/loigiai` (hoặc sắp xếp lại thư mục) không? | Chủ dự án, người soạn nội dung DeepCode | DC-FR-SB-01, HC-FR-SB-05 |
| 2 | ⚠ Cần xác nhận: luật đúng cho số lần "Phân tích lỗi sai" là 2 lần/bài hay max(1, số sao − 1)? | Chủ dự án | HC-FR-RB-05, VD-02 |
| 3 | ⚠ Cần xác nhận: mặc định có cho máy cùng Wi‑Fi vào không? | Chủ dự án | HC-FR-MG-02, VD-01 |
| 4 | ⚠ Cần xác nhận: học sinh có được gọi `GET /api/thong-ke` và `GET /api/trang-thai` không? | Chủ dự án | HC-FR-RB-15, HC-FR-RB-16 |
| 5 | ⚠ Cần xác nhận: trang thầy cô hiện và cho xuất mật khẩu học code dạng chữ thường (`hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:419-424`). Đây có phải hành vi mong muốn không? Cần rà soát pháp lý về dữ liệu cá nhân trẻ em. | Chủ dự án, người rà soát pháp lý | HC-FR-LOP-01 |
| 6 | ⚠ Cần xác nhận: mọi thầy cô có được sửa mọi bài trong kho (không kiểm người tạo) không? | Chủ dự án | HC-FR-SB-02 |
| 7 | ⚠ Cần xác nhận: thầy cô DeepCode có nên thấy lối vào Robo phiêu lưu khi lộ trình còn rỗng không (đặt `CoPhieuLuu = false` cho DeepCode)? | Chủ dự án | DC-FR-PL-01, HC-FR-PL-01 |
| 8 | ⚠ Cần xác nhận: khi chạy thật, `DiaChiWebHocCode` của DeepCode là gì? Hiện là `http://localhost:4100`, nên link trong thông báo chỉ mở được trên máy chủ. | Người vận hành | DC-FR-LK-01, HC-FR-HD-04 |
| 9 | ⚠ Cần xác nhận: nếu sau này bật SQL cho DeepCode, máy chấm có được dùng CSDL mẫu ở `Data/` của CodeDream không? | Chủ dự án | HC-FR-SQL-06, DC-FR-SQL-01, VD-06 |
| 10 | ⚠ Cần xác nhận: quản trị có cần xem tiến độ mọi lớp không, hay chỉ lớp QLĐT trả về? | Chủ dự án | HC-FR-LOP-02, VD-07 |
| 11 | ⚠ Cần xác nhận: giới hạn độ dài câu trả lời Robo là 120 chữ (theo hướng dẫn) hay theo `MaxTokensTraLoi = 3000`? Có cần sửa README không? | Chủ dự án | HC-FR-RB-11, VD-03 |
| 12 | ⚠ Cần xác nhận: khoá bảo vệ cookie (ASP.NET DataProtection) chưa được cấu hình trong code. Hai web chạy trên cùng máy có cần khoá riêng, và phiên có cần giữ qua lần cài lại máy chủ không? | Người vận hành | HC-FR-XT-04, DC-FR-XT-01 |
| 13 | ⚠ Cần xác nhận: tiền tố nhóm chương ("DeepCode", "Newbie"…) đang viết cứng trong code và trong `wwwroot/index.html`. Có cần chuyển vào cấu hình thương hiệu không? | Chủ dự án | HC-FR-BH-07, HC-FR-TT-02 |
| 14 | ⚠ Cần xác nhận: câu hỏi cho thầy cô dài hơn 2.000 ký tự nên cắt (như code) hay từ chối? | Chủ dự án | HC-FR-HD-01, VD-08 |
| 15 | ⚠ Cần xác nhận: `POST /api/chay` không bị khoá khi học sinh đang làm bài kiểm tra (chỉ chạy với đầu vào tự nhập, không có test ẩn). Có cần khoá không? | Chủ dự án | HC-FR-CC-03, HC-FR-DT-09 |
| 16 | ⚠ Cần xác nhận: với nhà cung cấp Claude, thời hạn mỗi lượt gọi là bao nhiêu? Code không đặt timeout cho client SDK Anthropic (`hoc-code/src/CodeDream.HocCode/AI/ClaudeProvider.cs:21`), nên trong code chỉ thấy hạn chung 40 s của cả câu. | Lập trình viên | HC-FR-RB-08 |

## docs/03.2-SRS-qldt.md (17 câu)

| 1 | Người duyệt tài liệu này là ai (chủ dự án, đại diện giáo viên)? | Chủ dự án | Bảng thông tin tài liệu |
| 2 | Các yêu cầu đề xuất (push FCM, thanh toán online, Misa, app học sinh) và CRM (đang tắt) có thuộc phạm vi không? Danh sách "ngoài phạm vi" chưa có | Chủ dự án | Mục 28, mục 32 |
| 3 | Giáo viên / sale / lễ tân xem được mọi học viên theo id và mọi phụ huynh (không lọc phạm vi lớp), kèm mật khẩu web học code dạng rõ trong hồ sơ học viên — có phải chủ ý? | Chủ dự án | QL-FR-HV-04, QL-FR-PH-01, ma trận phân quyền |
| 4 | Quản lý sửa / xoá / đóng / mở lại lớp, ghi danh vào lớp, đổi quản lý của lớp **không** do mình quản lý (route không kiểm phạm vi) — có phải chủ ý? | Chủ dự án | QL-FR-LOP-06, QL-FR-LOP-10, QL-FR-GD-01, QL-FR-PB-03 |
| 5 | Hạn 12 giờ gửi đánh giá buổi có cần chặn ở API không, hay chỉ là nhắc? | Đại diện giáo viên / chủ dự án | QL-FR-DG-02 |
| 6 | Số lớp tối đa mỗi quản lý có cần áp khi hệ thống tự giao lớp không? | Chủ dự án | QL-FR-LOP-02, QL-FR-PB-02 |
| 7 | App di động dành cho ai (nhân viên, phụ huynh, học sinh), đã phát hành lên cửa hàng chưa, địa chỉ API thật (có HTTPS không)? DeepCode có app riêng không? | Chủ dự án / vận hành | QL-FR-APP-01, QL-FR-APP-03 |
| 8 | Khối "Đăng nhập nhanh (test)" có được phép hiện trên bản chạy thật không? Tài khoản trong đó còn đúng mật khẩu trên máy chủ thật không? | Chủ dự án | QL-FR-WEB-05 |
| 9 | Mã tải xuống lưu trữ dùng lại được trong 10 phút — có cần dùng một lần không? | Lập trình viên / chủ dự án | QL-FR-LT-02 |
| 10 | Đăng nhập không giới hạn số lần sai — có cần bổ sung không (thuộc NFR / bảo mật)? | Chủ dự án | QL-FR-XT-01 |
| 11 | Thời hạn lưu dữ liệu học sinh, nhật ký thao tác, file "đã xoá vĩnh viễn" (bản ghi còn xoá mềm) — code không có cơ chế xoá cứng / hết hạn. Cần quyết định và pháp chế xác nhận (Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP) | Chủ dự án / pháp chế | QL-FR-HV-08, QL-FR-NK-01, QL-FR-LT-03 |
| 12 | Chuyển học viên sang lớp khác chỉ kiểm phạm vi lớp hiện tại, không kiểm lớp đích — quản lý / giáo viên có được chuyển học viên vào lớp không do mình phụ trách không? | Chủ dự án | QL-FR-GD-03 |
| 13 | `GET /api/v1/auth/nhan-vien` trả mọi tài khoản đang hoạt động (kể cả phụ huynh, học sinh, kèm SĐT) cho mọi nhân viên — có cần giới hạn không? | Chủ dự án / lập trình viên | QL-FR-XT-07 |
| 14 | Quản lý có quyền xoá khoá học, xoá lớp (do có `lop_lich:manage`) — có phải chủ ý? | Chủ dự án | QL-FR-KH-04, QL-FR-LOP-07 |
| 15 | Ngày nghỉ lễ trên lịch chỉ để hiển thị; sinh lịch buổi học không bỏ ngày nghỉ lễ (Tết, 30/4, 1/5, 2/9, Giỗ Tổ) — có phải ý định không, hay cần bỏ / đánh dấu buổi rơi vào ngày nghỉ lễ? Danh sách ngày lễ có cần cấu hình được (nghỉ bù, lịch riêng của trung tâm) không? | Chủ dự án | QL-FR-BUOI-05 |
| 16 | Hạn mức 3 lần / 24 giờ của liên kết Zalo theo số điện thoại đếm mọi tin loại `lien_ket` (kể cả tin trả lời luồng nhắn mã và tin gửi lỗi), nên nhắn mã sai nhiều lần sẽ chặn chia sẻ số trong 24 giờ — có phải ý định không, hay chỉ nên đếm số lần chia sẻ số? | Chủ dự án / lập trình viên | QL-FR-ZALO-02 |
| 17 | Mẫu `request_user_info` của Zalo có thật sự bắt buộc ảnh, và hạn mức `welcome_msg` cho người vừa quan tâm OA là bao nhiêu? (chỉ có chú thích trong code, chưa có nguồn tài liệu Zalo) | Lập trình viên / vận hành | QL-FR-ZALO-03 |

## docs/03.3-SRS-hoc-online.md (12 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thời hạn lưu file ghi hình, ảnh kiểm tra, ảnh thư mục lớp là bao lâu (ví dụ hết khoá + N năm)? Code không có hạn theo thời gian. | Chủ dự án + pháp chế | Đề xuất HO-FR-GHI-07, HO-FR-KT-06; chính sách dữ liệu cá nhân |
| 3 | Có văn bản đồng ý của phụ huynh / học sinh cho ghi hình, ảnh kiểm tra tự chụp, giám sát AI mặc định bật không? Cần pháp chế xác nhận theo Luật BVDLCN 2025, NĐ 13/2023. | Chủ dự án + pháp chế | Đề xuất HO-FR-AI-12; hồ sơ với cơ quan quản lý |
| 4 | QLĐT trả lớp nào cho tài khoản `admin` qua danh sách lớp người dạy (mọi lớp online?). hoc-online chỉ dùng danh sách QLĐT trả về; chú thích code ghi "vào mọi lớp online đang mở" (`hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:9`). | Người làm QLĐT | Quyền của `quan-tri` (HO-FR-LOP-03) |
| 5 | Bản ghi bố cục `speaker` có thật sự không chứa camera học sinh khi em nói? Phụ thuộc quyền xem đặt ở trình duyệt, không kiểm được bằng đọc code máy chủ. | Lập trình viên (thử e2e) | HO-FR-GHI-01, Vấn đề mở số 3 |
| 6 | Các file chưa được git theo dõi (thiết bị bắt buộc, `thiet-bi.js`, `video-xa.js`…) và các file đang sửa chưa commit (`LopEndpoints.cs`, `DongHoLop.cs`, `hoc-vien.js`… liệt kê ở mục 1) có được commit trước khi phát hành tài liệu không? Số dòng nguồn có thể đổi, cần soát lại sau commit. | Chủ dự án | Nguồn của gần như mọi nhóm, đặc biệt TB, LICH, AI, CB, HO-FR-VAO-07 |
| 7 | Ai được đọc `du-lieu/nhan-dien/nhan/` (ảnh màn hình học sinh + danh tính) và dùng vào việc gì (huấn luyện mô hình?), giữ bao lâu? | Chủ dự án | Đề xuất HO-FR-CB-08 |
| 8 | README và chú thích `appsettings.json` ghi giám sát AI mặc định tắt; code bật. Bên nào là ý định của chủ dự án? | Chủ dự án | HO-FR-AI-03, Vấn đề mở số 1 |
| 9 | Có cần máy chủ chặn học sinh vào lớp khi thiếu thiết bị bắt buộc (hiện chỉ trình duyệt chặn ở phòng chờ)? | Chủ dự án | Đề xuất HO-FR-TB-11 |
| 10 | File buổi chỉ bị xoá (quá 30 ngày) lúc khởi động máy chủ; máy chạy lâu không khởi động lại thì file nằm lâu hơn. Đây có phải ý định không? | Chủ dự án | HO-FR-DD-08 |
| 11 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ của bộ tài liệu chưa được chủ dự án đưa. | Chủ dự án | Mức ưu tiên của các đề xuất ở mục 4 |
| 12 | Câu "giờ vào người dạy ghi theo `/vao` + `/da-vao`" trong `thiet-ke.md` mục 54 có ý chỉ việc `/vao` kích hoạt quét phòng (gián tiếp) không? Nếu đúng thì bỏ Vấn đề mở số 7. | Lập trình viên hoc-online | Vấn đề mở số 7, HO-FR-GV-01, HO-FR-GV-02 |

## docs/03.4-SRS-tich-hop.md (13 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên, người phụ trách kỹ thuật từng hệ thống)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Web tuyển sinh: gọi những route nào, đăng nhập nhân viên tư vấn bằng gì (có dùng `POST /api/v1/auth/login` của QLĐT rồi gọi `nguoi-dung/{id}` không), thử lại khi lỗi ra sao, lưu gì ở phía TS? Mã không có trong repo. | Chủ dự án, người giữ repo tuyển sinh | TH-FR-TS-01 … TH-FR-TS-08, ma trận phân quyền |
| 3 | TS gọi `POST /api/tich-hop/tuyen-sinh/cham` qua đường mạng nào (cùng máy, Tailscale, Funnel, Cloudflare)? Bộ lọc mạng HC chặn mọi nguồn khác. | Vận hành | TH-FR-CHAM-01, TH-FR-KHOA-06, triển khai |
| 4 | Thời hạn lưu dữ liệu học sinh và dữ liệu đi qua tích hợp (lead, điểm danh, giờ vào lớp, lịch sử tin Zalo, bản ghi hình, file lớp trên Google Drive)? Code không có quy định. | Chủ dự án, pháp chế | Mục 9, chính sách lưu trữ |
| 5 | Thứ tự ưu tiên xử lý các đề xuất TH-FR-DX-01 … TH-FR-DX-08 và phạm vi loại trừ của tích hợp? | Chủ dự án | Mục 10, kế hoạch |
| 6 | Ngoài hai mẫu `NguCanhBai`, `TinNhanHienTai`, các phần khác của prompt gửi Gemini/Claude (hướng dẫn, lịch sử 12 tin) có chứa họ tên hay dữ liệu định danh học sinh không? | Lập trình viên HC | TH-FR-AI-04, hồ sơ dữ liệu cá nhân |
| 7 | Môi trường thật có đặt API key cho nhà cung cấp kiểu OpenAI (`ApiKeys` của `groq`, `openrouter`, `openai` trong `AI:NhaCungCap` ở appsettings, hoặc biến môi trường `GROQ_API_KEYS`, `OPENROUTER_API_KEYS`, `OPENAI_API_KEYS`) không? Có key thì code tạo nhà cung cấp thật dù file khoá không có ô cho chúng. | Vận hành, lập trình viên HC | TH-FR-AI-01, danh sách bên nhận dữ liệu |
| 8 | Việc gửi code/câu hỏi của học sinh (có thể là trẻ vị thành niên) sang Google, Anthropic; hình/tiếng qua LiveKit; tin nhắn qua Zalo; file đánh giá, ảnh / video lớp lên Google Drive cần căn cứ pháp lý, thoả thuận xử lý dữ liệu, đồng ý của phụ huynh thế nào theo Luật BVDLCN 2025 và NĐ 13/2023? | Pháp chế | Mục 9 |
| 9 | Môi trường thật đặt `HOC_CODE_URL`, `LienKetQldt:DiaChiApi`, `Qldt:DiaChiApi`, `LiveKit:UrlMayChu` là localhost hay qua mạng? Có TLS không? | Vận hành | TH-FR-DX-04, kiến trúc triển khai |
| 10 | Cách cài đặt chính thức là `run.sh` hay `scripts/codedream.py` (Vấn đề mở số 8)? | Chủ dự án | Tài liệu triển khai |
| 11 | Bên nào đúng ở các Vấn đề mở số 3, 4, 5, 7, 10 (chú thích, README và tài liệu thiết kế khác code)? | Lập trình viên QLĐT, HO, HC | Đặc tả API, TH-FR-TB-01 |
| 12 | Thời gian chờ mặc định của SDK Anthropic (phiên bản HC đang dùng) cho mỗi lượt gọi Claude là bao nhiêu, và có cần đặt `Timeout` riêng như HttpClient `ai` (15 s) không? | Lập trình viên HC | TH-FR-AI-03 |
| 13 | OA đang dùng có được Zalo cho gửi tin mời chia sẻ thông tin (mẫu `request_user_info`) tới người vừa quan tâm theo hạn mức "welcome_msg" như chú thích code không, và giới hạn của hạn mức đó là bao nhiêu? | Vận hành, người quản lý OA | TH-FR-ZL-06 |

## docs/04-ma-tran-phan-quyen.md (14 câu)

| 1 | Ai duyệt tài liệu này (tên chủ dự án, tên đại diện giáo viên)? | Chủ dự án | Bảng thông tin, trạng thái tài liệu |
| 2 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM có nằm ngoài phạm vi phân quyền không)? | Chủ dự án | Cột ưu tiên mục 6; phạm vi 04.2 |
| 3 | Máy chủ thật đang mở HocCode ở tầng nào: chỉ Tailscale, có Funnel, có Cloudflare Tunnel? Thương hiệu nào? (Vấn đề mở 2) | Vận hành | Mục 4.2, 4.3 |
| 4 | HocOnline (3300/4300) dự kiến mở ở tầng nào? Có cần bộ lọc mạng như HocCode hay luật tường lửa riêng? | Chủ dự án / vận hành | Mục 4.2, PQ-05 |
| 5 | Nhân viên ở máy khác vào web QLĐT bằng cách nào, khi web nghe `localhost` và `ApiUrl` mặc định là `localhost`? | Vận hành | Mục 4.2, 04.2 |
| 6 | App di động QLĐT khi phát hành gọi API ở địa chỉ nào, qua tầng mạng nào (mã hiện ghi cứng `10.0.2.2`/`localhost`, `http`)? | Lập trình viên QLĐT | Mục 4.2 |
| 7 | Web tuyển sinh gọi QLĐT và HocCode từ đâu (cùng máy, Tailscale, Internet)? Bộ lọc mạng HocCode chặn mọi nguồn ngoài loopback/Tailscale/LAN trừ khi bật Funnel/Cloudflare. | Người giữ repo web tuyển sinh / vận hành | Mục 4.3, 5 |
| 8 | Zalo gọi `/api/v1/zalo/webhook` và `/api/v1/zalo/callback` qua đường nào, khi tường lửa do script đặt chặn 8080/4080 từ ngoài? | Vận hành | Mục 4.2, 4.4 |
| 9 | Độ trễ khi khoá tài khoản / đổi vai trò / đổi phân công lớp lan sang HocCode và HocOnline (mục 3.2) có chấp nhận được không? | Chủ dự án | PQ-02 |
| 10 | Trợ giảng ở HocCode/HocOnline được quyền như giáo viên là chủ đích hay sót? (mục 3.3) | Chủ dự án / đại diện giáo viên | PQ-01 |
| 11 | Có tách khoá tích hợp riêng cho HocCode và HocOnline không? | Chủ dự án | PQ-03 |
| 12 | Máy chủ Windows có dùng IPv6 không? Luật tường lửa của `cai-dat-windows.ps1` cho 3100/4100 chỉ nói IPv4; yêu cầu IPv6 (Tailscale `fd7a:115c:a1e0::/48`, LAN IPv6) chỉ còn bộ lọc ở ứng dụng. Có cần thêm luật IPv6? | Vận hành | Mục 4.4 |
| 13 | Web tuyển sinh xác thực nhân viên thế nào (đăng nhập qua QLĐT hay cách khác), có hỏi lại `duoc_tu_van` mỗi phiên hoặc mỗi yêu cầu không? QLĐT gán lead cho `NguoiId` mà không kiểm vai trò/trạng thái: có cần kiểm không? | Người giữ repo web tuyển sinh / chủ dự án | Mục 2.4, 3.1, 3.2 |
| 14 | Việc người dạy xem mật khẩu, ngày sinh học viên có cần căn cứ pháp lý hay ghi nhật ký theo Luật Bảo vệ dữ liệu cá nhân 2025 / NĐ 13/2023/NĐ-CP không? (chỉ tóm tắt kỹ thuật, **cần pháp chế xác nhận**) | Pháp chế | PQ-01, PQ-07; [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |

## docs/04.1-PQ-hoc-code.md (18 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | `ChoCungWifi: true` trong `appsettings.json` là chủ ý cho máy chủ thật hay chỉ để thử? | Chủ dự án / vận hành | Phạm vi tầng mạng §2 |
| 3 | Máy chủ thật có chạy Docker + image `codedream-cham:1` không? Nếu không, chỉ loopback chạy/nộp được (điều kiện CL) | Vận hành | Ai làm bài được; mức rủi ro chạy code trên máy chủ |
| 4 | Cho HS xem `/api/thong-ke` và tên model ở `/api/trang-thai` có phải chủ ý? | Chủ dự án | PQ-HC-01 |
| 5 | Người dạy thay một buổi (và admin với mọi lớp chưa hoàn thành) được xem tài khoản + mật khẩu học code, tiến độ, code bài nộp của cả lớp: có phải chủ ý? | Chủ dự án, đại diện giáo viên | PQ-HC-02, điều kiện LOP |
| 6 | Giáo viên đã rời lớp vẫn thấy và trả lời câu hỏi cũ: chấp nhận hay thu hẹp? | Đại diện giáo viên | PQ-HC-03 |
| 7 | Mọi thầy cô sửa/xoá được mọi bài trong ngân hàng bài: có phải chủ ý? | Chủ dự án | PQ-HC-07 |
| 8 | DeepCode `BoQuaMucHocCode: false` có đúng ý (chú thích code nói ngược lại)? | Chủ dự án | Điều kiện QM ở DeepCode |
| 9 | Web tuyển sinh gọi `/api/tich-hop/tuyen-sinh/cham` qua đường mạng nào (Tailscale, LAN, Cloudflare)? Có web tuyển sinh riêng cho DeepCode không? | Chủ dự án / vận hành | Cột Tích hợp, §2.2 |
| 10 | Thứ tự ưu tiên khoảng trống (S/C/W ở §8) và phạm vi loại trừ có được chủ dự án chấp nhận không? | Chủ dự án | §8 |
| 11 | Thời hạn lưu dữ liệu học sinh (bài nộp, phiên chat, hỏi đáp, lượt thi) là bao lâu? Code không có route hay tác vụ xoá theo thời hạn | Chủ dự án, pháp chế | Cột D của §5; Luật BVDLCN 2025 / NĐ 13/2023/NĐ-CP (cần pháp chế xác nhận) |
| 12 | Tài khoản kiêm cả vai trò `hoc_sinh` và vai trò người dạy (hoặc `admin`) vẫn đặt lại được mật khẩu bằng SĐT bố/mẹ ở QLĐT, rồi đăng nhập web học code với vai trò cao hơn: có tài khoản như vậy trong thực tế không, và có chấp nhận không? | Chủ dự án / lập trình viên QLĐT | #24, #25; quy tắc ưu tiên vai trò §1 |
| 13 | Đối chiếu từng ô ❌/🔸 ở §4 với ca kiểm thử cụ thể | Người viết kế hoạch kiểm thử | §9 |
| 14 | Dữ liệu học sinh phần lớn là trẻ vị thành niên: quyền người dạy xem code, chat, mật khẩu có cần thêm căn cứ (đồng ý của cha mẹ, thông báo xử lý) theo NĐ 13/2023/NĐ-CP và Luật BVDLCN 2025 không? (chỉ tóm tắt kỹ thuật, cần pháp chế xác nhận) | Pháp chế | §5, PQ-HC-02, PQ-HC-04 |
| 15 | Cookie đăng nhập đặt `ExpiresUtc` = 7 ngày lúc đăng nhập, bật `SlidingExpiration` nhưng không đặt `ExpireTimeSpan`: sau khi được làm mới theo cơ chế trượt, hạn là 7 ngày hay 14 ngày (mặc định ASP.NET Core)? Cần thử thực tế (`hoc-code/src/CodeDream.HocCode/Program.cs:83-92`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:51-52`) | Lập trình viên | §1 Phiên đăng nhập |
| 16 | QLĐT DeepCode (`localhost:4080`) có dùng cơ sở dữ liệu riêng với QLĐT CodeDream không (tài khoản hai thương hiệu có tách biệt)? | Vận hành / lập trình viên QLĐT | §7 |
| 17 | Các lớp `AI/*Provider.cs` có gửi kèm trường nào ngoài nội dung yêu cầu model (mã học viên, IP, tên học sinh) không? Code mới cho thấy yêu cầu dựng từ đề, code, kết quả chấm, câu hỏi, lịch sử chat | Lập trình viên | §5 dữ liệu gửi ra ngoài; tài liệu bảo mật |
| 18 | Có kế hoạch đặt proxy cục bộ nào khác ngoài tailscale serve / Funnel / Cloudflare (proxy không gửi `X-Forwarded-For`) không? | Vận hành | §2.1, PQ-HC-11 |

## docs/04.2-PQ-qldt.md (25 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện quản lý vận hành, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Nhân viên ở máy khác dùng web QLĐT bằng cách nào, khi web chạy `localhost:3000`, `ApiUrl` mặc định `localhost:8080` và tường lửa chặn 8080? | Vận hành | §3; cột tầng mạng ở tài liệu tổng quan |
| 3 | Zalo (callback, webhook) và web tuyển sinh tới API bằng đường nào, khi 8080 bị chặn và Cloudflare Tunnel không trỏ tới 8080? | Vận hành | §3, §6.2, §7 |
| 4 | Thứ tự ưu tiên xử lý các đề xuất ở §10 và mức rủi ro chấp nhận được? | Chủ dự án | §10; sổ rủi ro ở tài liệu 10 |
| 5 | QL không bị giới hạn lớp khi sửa/xoá/đóng lớp, sinh lịch, tạo ghi danh, phân bổ chia đều, xem phản hồi lương và doanh thu: đây là chủ ý (QL vận hành toàn trung tâm) hay thiếu sót? | Chủ dự án, lập trình viên QLĐT | §5.4–§5.9, đề xuất 3 |
| 6 | QL và GV đọc chi tiết mọi học viên và phụ huynh theo id: có chấp nhận không? | Chủ dự án | §5.2, §8.2, đề xuất 2 |
| 7 | Trả mật khẩu web học code dạng rõ cho nhân viên, phụ huynh và học sinh là chủ ý (để phát lại tài khoản) không? | Chủ dự án | §8.2, đề xuất 1 |
| 8 | Quyền dự kiến của trợ giảng là gì? TG có cần "Lương của tôi" không (hiện bị chặn)? | Chủ dự án | §1, §4, đề xuất 5 |
| 9 | QL có cần điểm danh và nhận xét buổi không (hiện chỉ xem)? | Quản lý vận hành | §5.5 |
| 10 | LT có cần tự ghi danh học viên vào lớp không (mô tả vai trò nói có, quyền không có)? | Quản lý vận hành | §5.6, Vấn đề mở số 4 |
| 11 | Web tuyển sinh lấy `{id}` người dùng ở đâu để gọi `nguoi-dung/{id}`, và việc gán người phụ trách lead không kiểm vai trò có chủ ý không? | Người phát triển web tuyển sinh | §6.2, đề xuất 6 |
| 12 | Web học code và lớp học online có dùng chung một giá trị `TICH_HOP_HOC_CODE_KEY` không? Có cần tách quyền giữa hai bên gọi? | Vận hành, lập trình viên | §6.1 |
| 13 | Thời hạn lưu dữ liệu cá nhân, nhật ký và cách ghi nhận đồng ý của phụ huynh theo NĐ 13/2023 và Luật BVDLCN 2025 là gì? | Pháp chế | §8.3 |
| 14 | Có kế hoạch bật `TinhNang.Sale` ở bản triển khai nào không? Khi bật, SA có cần thấy "Lương của tôi" không? | Chủ dự án | §5.8, §5.14 |
| 15 | Địa chỉ API (và HTTPS) của app di động khi phát hành là gì, khi hiện tại dùng HTTP và cho phép lưu lượng không mã hoá trên Android? | Lập trình viên app | §3 |
| 16 | SA và LT xem mọi lớp, mọi phiếu đánh giá và toàn bộ kho file (ảnh, video học viên): có chủ ý không? | Chủ dự án | §8.2 mục 4 |
| 17 | Máy chủ đang chạy thật được cài bằng script nào (Windows, Linux, WSL) và tường lửa có bật không, tức cổng 8080/4080 có thực sự bị chặn từ ngoài? | Vận hành | §3 |
| 18 | Web học code, lớp học online, web tuyển sinh kiểm gì về người dùng cuối trước khi gọi route tích hợp (ví dụ đổi mật khẩu theo `user_id`, gán người phụ trách lead)? | Lập trình viên web học code, lớp học online, web tuyển sinh | §6 |
| 19 | Hạn gửi đánh giá buổi 12 giờ có cần API chặn không, hay chỉ để nhắc? | Chủ dự án, quản lý vận hành | §5.5, Vấn đề mở số 8 |
| 20 | Phụ huynh, học sinh nhận SĐT, email, ngày sinh của giáo viên qua lịch học, và mọi nhân viên thấy SĐT, email, ngày sinh của tài khoản phụ huynh/học sinh qua `GET /api/v1/auth/nhan-vien`: có chủ ý không? | Chủ dự án | §8.1, §8.2 mục 5, 6 |
| 21 | QL chuyển học viên từ lớp mình sang lớp không do mình quản lý (lớp đích không bị kiểm): có chủ ý không? | Chủ dự án | §5.6 |
| 22 | Tài khoản chỉ có vai trò `tro_giang` bị `KiemTraBuoi` từ chối dù đang dạy buổi: có chủ ý không? | Lập trình viên QLĐT | §2 |
| 23 | Các tài khoản trong khối "Đăng nhập nhanh (test)" (admin, quản lý, sale, lễ tân, một giáo viên thật) có còn đúng mật khẩu ghi trong mã trên máy chủ thật không? Máy chủ thật có nạp dữ liệu mẫu không? Tài khoản SĐT giáo viên có vai trò gì? Khối này có được phép hiện ở bản chạy thật không? | Chủ dự án | §3, §7, §9; đề xuất 9 |
| 24 | Web QLĐT có lúc nào được chạy nghe trên địa chỉ khác `localhost` hoặc phát hành gói WebAssembly ra mạng (ngoài cách chạy của `chay-server.ps1`) không? | Vận hành | §3 |
| 25 | App di động QLĐT đã/sẽ phát hành cho ai, và bản phát hành có còn khối "Đăng nhập nhanh (test)" không? | Chủ dự án, lập trình viên app | §3, §7, §9 |

## docs/04.3-PQ-hoc-online.md (15 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Quản trị (`admin` QLĐT) được vào, xem ghi hình, ảnh kiểm tra, ảnh bằng chứng AI của **mọi** lớp online chưa hoàn thành — có đúng chủ ý không? | Chủ dự án | §1, §3, §6 |
| 3 | Người dạy thay chỉ bị giới hạn theo buổi ở 4 route; các route xem ghi hình, ảnh, AI, danh sách học sinh không giới hạn — có chủ ý không? | Chủ dự án + đại diện giáo viên | §3, §4.3; Đề xuất 2 |
| 4 | Khi tài khoản QLĐT bị khoá hoặc đổi vai trò, cookie HocOnline vẫn hiệu lực tới hết hạn (30 ngày nếu "Ghi nhớ"); route QLĐT `/tich-hop/hoc-code/hoc-sinh/{id}` không kiểm tài khoản còn hoạt động (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-79`). Chấp nhận được không? | Chủ dự án + người làm QLĐT | §1 Phiên đăng nhập |
| 5 | Khoá mic cả lớp chỉ áp ở trình duyệt — có cần ép ở máy chủ không? | Đại diện giáo viên | §5.1; Đề xuất 1 |
| 6 | Ở máy chủ thật, cổng 3300/4300 có bị chặn từ LAN và Internet (chỉ vào qua Cloudflare Tunnel) không? Code không lọc IP. | Vận hành | §2 |
| 7 | CodeDream và DeepCode có dùng chung cặp khoá LiveKit (`ApiKey/ApiSecret`) không? | Vận hành | §7 |
| 8 | Thời hạn lưu dữ liệu học sinh (ghi hình, ảnh kiểm tra, thư mục lớp, mẫu có nhãn `nhan/` — code không có hạn) là bao lâu? | Chủ dự án + pháp chế | §6 |
| 9 | Có văn bản đồng ý của phụ huynh cho ghi hình, chụp kiểm tra tự động, giám sát AI mặc định bật không? | Chủ dự án + pháp chế | §6, tài liệu 10 |
| 10 | Ai (người, máy) được đọc thư mục `du-lieu/nhan-dien/nhan/` (không có API) và dùng vào việc gì? | Chủ dự án | §6.2 |
| 11 | LiveKit Egress (ghi hình) có xuất hiện trong `remoteParticipants` của trình duyệt học sinh và chịu `setTrackSubscriptionPermissions` không, danh tính của nó là gì? Bản ghi thực tế có chứa mic, màn hình (khi trình chiếu), cam học sinh không? Code repo không trả lời được. | Lập trình viên (thử đầu–cuối) | §1, §5.2, §5.3, Vấn đề mở 2 |
| 12 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ của bộ tài liệu chưa được chủ dự án đưa. | Chủ dự án | §8 |
| 13 | Người dạy (kể cả dạy thay, quản trị) có được phép gửi lệnh trực tiếp qua LiveKit (`moi-ra`, `ket-thuc`, `chat`, `bang`…) tới trình duyệt học sinh, bỏ qua route HTTP và kiểm tra phía máy chủ, không? | Chủ dự án + đại diện giáo viên | §5.5; Đề xuất 8 |
| 14 | Tin dữ liệu LiveKit gửi không chọn người nhận (`destinationIdentities` rỗng) có tới mọi người trong phòng không (tức tin `ket-thuc` tự gửi có áp cho cả phòng)? Đây là hành vi SDK/máy chủ LiveKit, code repo không chứng minh. | Lập trình viên (thử đầu–cuối) | §5.5 |
| 15 | Người giữ mã `gv-…` có gửi được tin dữ liệu tới học sinh bằng mã nhận từ `POST /api/lop/{id}/vao` (console trình duyệt hoặc SDK riêng) không? | Lập trình viên (thử đầu–cuối) | §5.5; Đề xuất 8 |

## docs/05-kien-truc.md (13 câu)

| 1 | Người duyệt tài liệu kiến trúc là ai (chủ dự án, người phụ trách kỹ thuật)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thứ tự ưu tiên mục tiêu chất lượng (mục 1.1) còn đúng không? Chủ dự án chưa đưa thứ tự ưu tiên rủi ro. | Chủ dự án | Đánh đổi kiến trúc, sổ rủi ro |
| 3 | Phạm vi loại trừ của bộ tài liệu (học phí, CRM đang tắt bằng cờ Sale...)? | Chủ dự án | Mục 0, SRS |
| 4 | Web tuyển sinh: gọi những route nào, đăng nhập nhân viên tư vấn bằng gì, chạy ở đâu, vào web học code qua đường mạng nào khi bộ lọc Tailscale chặn IP ngoài? | Chủ dự án / người giữ repo tuyển sinh | Ngữ cảnh C4, luồng 5.7, triển khai |
| 5 | Máy chủ thật đang chạy theo cách nào (Windows tác vụ, Linux systemd, `scripts/codedream.py` trên Mac)? LiveKit có đang ở VPS Oracle Cloud Singapore như README ghi? | Vận hành | Mục 6, chuyển dữ liệu ra nước ngoài (cần pháp chế xác nhận) |
| 6 | Nhân viên ở máy khác dùng web QLĐT bằng đường nào khi `ApiUrl` là `http://localhost:8080`, tường lửa chặn 8080 và `chay-server.ps1` cho web QLĐT chỉ nghe `localhost` (`hoc-code/trien-khai/chay-server.ps1:77`)? | Vận hành | Mục 6.2 |
| 7 | Nhà cung cấp AI kiểu OpenAI (Groq, OpenRouter, OpenAI) khai báo trong `appsettings.json` có đang dùng thật không? | Lập trình viên web học code | Danh sách bên xử lý dữ liệu, ngữ cảnh C4 |
| 8 | Có cần ADR cho các quyết định còn lại ở mục 8.2 (PostgreSQL + EF Core, Blazor/MAUI, lớp online lưu file) không? | Chủ dự án / người phụ trách kỹ thuật | Hồ sơ quyết định |
| 9 | App di động QLĐT có đang được phát hành không (đang ghi cứng `ApiUrl` máy phát triển, không có trong solution)? | Chủ dự án | Container, TD-07 |
| 10 | QLĐT có gửi ảnh/video lớp lên Google Drive không, hay chỉ file thư mục lớp (gồm file đánh giá)? | Lập trình viên QLĐT | Ngữ cảnh C4, danh sách dữ liệu gửi bên thứ ba (cần pháp chế xác nhận) |
| 11 | Có dữ liệu bài nào gửi tới CDN (jsDelivr, cdnjs, Google Fonts) không; có cần ghi các CDN vào danh sách bên nhận dữ liệu (địa chỉ IP người dùng) không? | Lập trình viên web học code / pháp chế | Ngữ cảnh C4, hồ sơ dữ liệu cá nhân |
| 12 | Theo chú thích csproj, từ bản 6.5 PDFsharp có cơ chế kiểm tra giấy phép: hệ quả cụ thể là gì (điều kiện giấy phép, hành vi khi thiếu giấy phép); dự án có chấp nhận được để nâng cấp không? | Chủ dự án / pháp chế | Mục 9.1, khả năng nhận bản vá của PDFsharp |
| 13 | Lỗ hổng cụ thể (mã CVE/GHSA) của `System.Security.Cryptography.Pkcs` 8.0.1 mà bản ghim 10.0.14 vá là gì? | Lập trình viên QLĐT | Mục 9.1, hồ sơ chuỗi cung ứng (xem [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md)) |

## docs/06-thiet-ke-du-lieu.md (19 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên, pháp chế)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thời hạn lưu từng loại dữ liệu học sinh ở mục 6.2 (hồ sơ, bài nộp, phiên Robo, hỏi đáp, điểm danh, đánh giá, ảnh, ghi hình, mẫu AI)? Có dùng con số "Đề xuất bản 1.0" không? | Chủ dự án, pháp chế | Chính sách dữ liệu cá nhân; công cụ xoá cần viết |
| 3 | Log ứng dụng của ba hệ thống ghi ở đâu trên máy chủ thật, giữ bao lâu? Nhật ký thao tác QLĐT giữ bao lâu? | Vận hành, pháp chế | Dung lượng đĩa; log có danh tính học sinh |
| 4 | Độ tuổi thực tế của học viên (có học sinh dưới 16 tuổi, dưới 7 tuổi không)? Trung tâm đã có văn bản đồng ý của cha mẹ/người giám hộ cho từng mục đích (học, Robo gửi code sang AI, ghi hình, ảnh kiểm tra, giám sát AI mặc định bật) chưa? | Chủ dự án, pháp chế | Căn cứ xử lý dữ liệu trẻ em |
| 5 | Có sao lưu định kỳ ngoài code không? Lịch, nơi lưu, ai giữ gói chuyển máy (không mã hoá), RPO/RTO bao nhiêu? | Vận hành | Rủi ro mất dữ liệu và lộ dữ liệu |
| 6 | Web tuyển sinh tự lưu dữ liệu lead/bài test ở đâu, bao lâu? Lead không chuyển thành học viên thì xoá khi nào? | Chủ dự án / người giữ repo tuyển sinh | Dữ liệu trẻ em đi qua tích hợp |
| 7 | Hai thương hiệu QLĐT chạy cùng thư mục có dùng chung kho file và khoá Data Protection không ([Vấn đề mở](#vấn-đề-mở), số 5)? | Vận hành | Tách dữ liệu hai thương hiệu |
| 8 | Khoá Data Protection của HocCode (mã hoá cookie) nằm ở đâu trên máy chủ thật, có sao lưu không? | Vận hành | Đăng xuất hàng loạt khi chuyển máy |
| 9 | Ai được đọc `du-lieu/nhan-dien/nhan/` (ảnh màn hình học sinh, không tự xoá), dùng vào việc gì? | Chủ dự án | Mục đích xử lý, thời hạn |
| 10 | Đã đánh giá chuyển dữ liệu ra nước ngoài chưa: code/câu hỏi học sinh tới Google/Anthropic, video học sinh qua VPS LiveKit (README ghi Singapore), file lên Google Drive? Có hợp đồng xử lý dữ liệu không? — **cần pháp chế xác nhận** | Pháp chế | Hồ sơ dữ liệu cá nhân |
| 11 | Có tiếp tục lưu mật khẩu học code và `mat_khau_ban_dau` dạng rõ trong CSDL QLĐT không? | Chủ dự án | Phân loại mức S; sổ rủi ro |
| 12 | Groq, OpenRouter, OpenAI khai báo trong `hoc-code/src/CodeDream.HocCode/appsettings.json:13-43` có thực sự được dùng (có nhận dữ liệu học sinh) không? | Lập trình viên HocCode | Danh sách bên nhận dữ liệu |
| 13 | Thứ tự ưu tiên rủi ro dữ liệu và phạm vi loại trừ (ví dụ học phí, CRM/lead có thuộc phạm vi tài liệu dữ liệu không)? | Chủ dự án | Mức chi tiết mục 2.3, 6.2 |
| 14 | Thư mục Google Drive của QLĐT giữ file bao lâu, ai có quyền, xoá file trên QLĐT có xoá trên Drive không? | Vận hành | Thời hạn lưu M4 |
| 15 | Khi phụ huynh yêu cầu xoá dữ liệu của con, quy trình xoá xuyên QLĐT, HocCode, HocOnline, bản sao lưu là gì? | Chủ dự án, pháp chế | Quyền của chủ thể dữ liệu |
| 16 | Thư mục khoá Data Protection `khoa-bao-ve/` (QLĐT) và `khoa-cookie/` (HocOnline) có quyền file thế nào trên máy chủ thật (script không đặt quyền; trên macOS/Linux khoá QLĐT không được bọc DPAPI)? | Vận hành | Phân loại mức S, mục 5.3 |
| 17 | Một người dùng QLĐT có thể gắn với nhiều hồ sơ học viên không (CSDL không ép `user_id` duy nhất trên `hoc_vien`)? | Lập trình viên QLĐT | Mô hình khái niệm mục 3; file HocCode theo `userId` có thể gộp dữ liệu nhiều học viên |
| 18 | Ngoài `userId`, `hocVienId`, `lopId`, `buoiId`, danh tính `hv-…` và họ tên, HocCode/HocOnline còn giữ định danh học sinh nào khác không? | Lập trình viên HocCode, HocOnline | Phạm vi dữ liệu cá nhân, mục 3 |
| 19 | Cookie đăng nhập HocCode dựa vào bảo vệ mặc định của ASP.NET (không cấu hình trong code): có chấp nhận như vậy không, khoá nằm ở đâu (xem số 8)? | Lập trình viên HocCode, vận hành | Bảo vệ cookie chứa họ tên, vai trò |

## docs/06.1-DL-hoc-code.md (17 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Phạm vi loại trừ của bộ tài liệu (ví dụ học phí, CRM) là gì? | Chủ dự án | Mục 1 |
| 3 | Thời hạn lưu từng loại dữ liệu học sinh (bài nộp, phiên Robo, hỏi đáp, lượt làm đề, đánh dấu, thử thách, sao game) và đề, bản soạn trong `da-bo/`? Có giống nhau giữa CodeDream và DeepCode không? | Chủ dự án, pháp chế | Mục 10.2, tuân thủ Luật BVDLCN 2025 / NĐ 13/2023 |
| 4 | Ai và bằng cách nào xử lý yêu cầu xoá / xuất dữ liệu của một học sinh (code không có chức năng)? | Chủ dự án, vận hành, pháp chế | Mục 8.4 |
| 5 | Trên máy chủ thật, khoá Data Protection của web học code nằm ở đâu, có sao lưu không, hai thương hiệu có dùng chung không? | Vận hành, lập trình viên | Mục 9.2: đăng xuất hàng loạt, cookie dùng chéo thương hiệu |
| 6 | Có sao lưu định kỳ `<DL>/` và `api-keys*.json` ngoài code không? Lịch, nơi lưu, có mã hoá không? | Vận hành | Mục 11, rủi ro mất dữ liệu |
| 7 | `du-lieu/du-lieu-thu.json` và `du-lieu/mysql-hong-tu-mac/` trên máy là gì, có chứa dữ liệu học sinh, có cần giữ? Không có mã nào đọc / ghi chúng | Vận hành | Mục 3, phạm vi sao lưu và xoá |
| 8 | Nhà cung cấp AI có lưu, dùng để huấn luyện code và câu hỏi của học sinh không; máy chủ ở đâu; đã có thoả thuận xử lý dữ liệu chưa? | Pháp chế, chủ dự án | Mục 8.3, chuyển dữ liệu ra nước ngoài |
| 9 | Có cần lưu bằng chứng đồng ý của cha mẹ cho học sinh dưới 16 tuổi không, và lưu ở hệ thống nào? | Pháp chế | Mục 8.4 |
| 10 | Việc chép đầu vào / đáp án test ẩn vào `hoi-dap.json` (cờ `an`) có phải chủ ý? | Chủ dự án | Mục 6.4, lộ test ẩn |
| 11 | Log máy chủ trên máy thật ghi ở đâu, giữ bao lâu, có chứa userId hay họ tên không? | Vận hành | Mục 10.2 |
| 12 | Thứ tự ưu tiên xử lý các điểm yếu ở mục 13 (ví dụ sao lưu > mật khẩu rõ > quên mật khẩu)? | Chủ dự án | Kế hoạch khắc phục |
| 13 | Trường nào của `chuong.json` là bắt buộc về nghiệp vụ (code không kiểm khi đọc)? | Người soạn bài, lập trình viên | Mục 6.1, kiểm tra kho bài |
| 14 | Test ẩn của kho CodeDream do công cụ nào sinh (chỉ thấy công cụ của DeepCode ghi `test-an/*.json.gz`)? | Người soạn bài | Mục 4, quy trình soạn bài |
| 15 | Thư mục MySQL máy chấm có tạo lại được hoàn toàn từ `Data/sql/csdl/*.sql` không, có cần sao lưu không? | Vận hành, lập trình viên | Mục 6.11, mục 11 |
| 16 | Bội số quan hệ phía QLĐT (một tài khoản có tối đa một học viên? học viên – lớp, lớp – người dạy) là gì? | Lập trình viên QLĐT | Mục 5 |
| 17 | Gửi đầu vào và đáp án test ẩn về trình duyệt người nộp qua `POST /api/nop` có phải chủ ý (lệch chú thích `BaiHocStore.cs:12`)? | Chủ dự án, lập trình viên | Mục 4, Vấn đề mở số 6 |

## docs/06.2-DL-qldt.md (11 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên, pháp chế)? | Chủ dự án | Trạng thái tài liệu |
| 2 | 6 migration chưa commit (`20261201153533_TraLuong` … `20261202005255_CongViec`) đã áp lên CSDL thật chưa, có đưa vào commit trước khi triển khai không? | Lập trình viên | Mục 5.2; khớp lược đồ giữa các máy |
| 3 | Thời hạn lưu nhật ký thao tác là bao lâu, và khi hết hạn xoá bằng cách nào (trigger đang chặn `DELETE`)? | Chủ dự án / pháp chế | Mục 6; dữ liệu cá nhân trong `thay_doi` |
| 4 | Thời hạn lưu dữ liệu học sinh (gợi ý của người yêu cầu: "hết khoá + 2 năm" — chưa là quyết định) và quy trình xoá cứng khi phụ huynh yêu cầu xoá dữ liệu (hiện chỉ có xoá mềm)? | Chủ dự án / pháp chế | Mục 7, 9 |
| 5 | Lịch sao lưu định kỳ CSDL QLĐT và kho file trên máy chủ thật; nơi giữ bản sao lưu; ai đọc được; kho file và khoá Data Protection được chép khi chuyển máy bằng cách nào? | Vận hành | Mục 8.3; mất file đánh giá / khoá Drive |
| 6 | Thứ tự ưu tiên xử lý rủi ro dữ liệu (ví dụ của người yêu cầu: sao lưu > mật khẩu rõ > quên mật khẩu — chưa là quyết định)? | Chủ dự án | Mục 9 |
| 7 | Hai thương hiệu (CodeDream, DeepCode) chạy cùng thư mục làm việc có dùng chung `du-lieu/luu-tru` và `du-lieu/khoa-bao-ve` không? Hai file `.env` mẫu đặt cùng đường dẫn tương đối | Vận hành | Tách dữ liệu hai thương hiệu (mục 1) |
| 8 | Lưu `mat_khau_ban_dau` và `mat_khau_hoc_code` dạng rõ là chủ ý nghiệp vụ (để đưa mật khẩu cho nhân sự/học sinh) được chấp nhận lâu dài, hay cần đổi (mục 9, đề xuất 3)? | Chủ dự án | Mục 8.2 |
| 9 | Bảng `lead` (dữ liệu trẻ em từ web tuyển sinh) giữ bao lâu khi không thành học viên? Tính năng Sale đang tắt nhưng dữ liệu vẫn được ghi qua tích hợp (`POST /api/v1/tich-hop/tuyen-sinh/lead`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:93`) | Chủ dự án / pháp chế | Mục 3.1, 8.1 |
| 10 | Các phạm vi loại trừ khỏi tài liệu dữ liệu (ví dụ học phí `thanh_toan`, CRM `lead`) — chủ dự án chưa đưa quyết định | Chủ dự án | Phạm vi tài liệu |
| 11 | Máy chủ thật có mã hoá ổ đĩa hoặc mã hoá ở mức CSDL (ngoài code) cho dữ liệu QLĐT và bản sao lưu không? | Vận hành | Mục 8.2 dòng 7 |

## docs/06.3-DL-hoc-online.md (13 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Phạm vi loại trừ chung của bộ tài liệu (ví dụ học phí, CRM)? | Chủ dự án | Mục 1 |
| 3 | Thời hạn lưu dữ liệu học sinh theo chính sách (ví dụ "hết khoá + 2 năm") cho ghi hình, ảnh kiểm tra, thư mục lớp, file buổi, cài đặt? Code hiện không có hạn cho nhiều kho | Chủ dự án + pháp chế | Mục 7, đề xuất 1; sổ rủi ro |
| 4 | Ai được đọc `<DL>/nhan-dien/nhan/` (ảnh màn hình học sinh + danh tính), dùng vào việc gì (huấn luyện mô hình?), giữ bao lâu? Không có API, không tự xoá | Chủ dự án | Mục đích xử lý dữ liệu, mục 6.7 |
| 5 | Bản ghi `speaker` có thật sự không chứa camera học sinh trong mọi trường hợp? Quyền nhận track do trình duyệt học sinh đặt, không kiểm được bằng đọc code máy chủ | Lập trình viên (thử đầu–cuối) | Mô tả nội dung bản ghi, mục 6.6 |
| 6 | Triển khai thật có đang dùng LiveKit trên VPS ở Singapore như README không; đã đánh giá chuyển dữ liệu cá nhân ra nước ngoài chưa? | Vận hành + pháp chế | Mục 9, hồ sơ dữ liệu |
| 7 | Log ứng dụng ghi ở đâu, giữ bao lâu (có danh tính học sinh, loại cảnh báo AI, họ tên)? | Vận hành | Mục 6.10, sổ dữ liệu cá nhân |
| 8 | LiveKit server (mức log `info`) và redis trên VPS có ghi log danh tính người tham gia, tên phòng không; log ghi ở đâu, giữ bao lâu? | Vận hành | Mục 2 |
| 9 | Có văn bản đồng ý của phụ huynh cho ghi hình, ảnh kiểm tra chụp tự động, giám sát AI mặc định bật không? Học sinh lớp online ở độ tuổi nào? | Chủ dự án + pháp chế | Mục 9; tuân thủ NĐ 13/2023, Luật BVDLCN 2025 |
| 10 | Lớp không có buổi QLĐT mà người dạy không bấm kết thúc thì không có luồng tự kết thúc nào áp vào trạng thái lớp: trạng thái và chat ở lại tới khi nào trong thực tế (khởi động lại máy chủ, hay buổi QLĐT sau của lớp tự kết thúc)? Có chấp nhận được không? | Chủ dự án + lập trình viên | Mục 5.1, 6.1 |
| 11 | Có sao lưu `<DL>/` và thư mục ghi hình không; ai giữ bản sao, có mã hoá không? | Vận hành | Mục 10 |
| 12 | Thư mục dữ liệu DeepCode `du-lieu/DeepCode` nằm trong thư mục dữ liệu CodeDream có chủ ý không (sao lưu / xoá chung)? | Chủ dự án + vận hành | Mục 3 |
| 13 | Các file chưa commit (bắt buộc thiết bị `GiamSatThietBi.cs`, `LopEndpointsThietBi.cs`…) có được commit trước khi phát hành tài liệu không? Số dòng nguồn có thể đổi | Chủ dự án | Nguồn trích dẫn mục 5, 6.8, 8 |

## docs/07-dac-ta-api.md (6 câu)

| 1 | Ai duyệt bộ đặc tả API (chủ dự án, đại diện giáo viên, trưởng nhóm lập trình)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Ngoài "không có bài" và "không có CSDL mẫu", HocCode còn trả 404 trong tình huống nào (câu hỏi không có, không thuộc quyền xem)? Bảng 3.2 chỉ ghi các tình huống đã kiểm nguồn | Người viết 07.1 / lập trình viên HocCode | Bảng 3.2 |
| 3 | Có cam kết tương thích ngược cho các route mà web tuyển sinh và app di động QLĐT gọi không? Bao lâu thì được bỏ một route cũ? | Chủ dự án | Mục 5, quy trình thay đổi ở 11 |
| 4 | Thứ tự ưu tiên các đề xuất ở mục 9 (chủ dự án chưa đưa thứ tự ưu tiên rủi ro)? | Chủ dự án | Kế hoạch phát triển |
| 5 | Máy chủ thật có luôn chạy sau HTTPS (Funnel/Cloudflare) không? Nếu có, cookie HocCode có cần `Secure` bắt buộc? | Vận hành | Mục 4.1, đề xuất 4 |
| 6 | Web tuyển sinh (không có mã trong repo) gọi đúng những route nào, qua đường mạng nào? | Chủ dự án | 07.4, bảng đếm route |

## docs/07.1-API-hoc-code.md (10 câu)

| 1 | ⚠️ Cần xác nhận: người duyệt tài liệu (chủ dự án, đại diện giáo viên) là ai? | Chủ dự án | Trạng thái tài liệu |
| 2 | ⚠️ Cần xác nhận: khi gắn tham số thất bại (thiếu thân, JSON hỏng, thiếu `baiId`/`chuong`), máy chủ trả 400 với thân gì ở môi trường chạy thật? Giao diện có cần `{loi}` cho các trường hợp này không? | Lập trình viên | §1.3, xử lý lỗi phía giao diện và web tuyển sinh |
| 3 | ⚠️ Cần xác nhận: `GET /api/thong-ke` mở cho mọi tài khoản đã đăng nhập (kể cả học sinh) là chủ ý? | Chủ dự án | §7, Đề xuất 2 |
| 4 | ⚠️ Cần xác nhận: `GET /api/thay-co/lop` trả mật khẩu học code dạng rõ của học sinh cho mọi người dạy của lớp (kể cả người dạy thay trong khoảng ±1 ngày, và QT với mọi lớp đang mở, §9) có được giữ không? | Chủ dự án, pháp chế | §9, dữ liệu cá nhân học sinh |
| 5 | ⚠️ Cần xác nhận: `POST /api/nop` trả đầu vào, đáp án, đầu ra của test ẩn cho học sinh (trừ bài trong đề chưa đóng) là chủ ý nghiệp vụ? | Đại diện giáo viên | §5 |
| 6 | ⚠️ Cần xác nhận: người dùng đến qua Funnel/Cloudflare mà không xác định được IP đều mang `IPAddress.None`, nên dùng chung bộ đếm đăng nhập sai / quên mật khẩu theo IP. Có chấp nhận việc một người khoá cả nhóm này trong 10 phút không? | Lập trình viên, chủ dự án | §3, chặn dò mật khẩu |
| 7 | ⚠️ Cần xác nhận: các route ở Vấn đề mở số 1 có được commit nguyên trạng không? Nếu thay đổi, tài liệu phải cập nhật lại số route và nguồn | Chủ dự án | Toàn bộ §11–§13, §14 |
| 8 | ⚠️ Cần xác nhận: hệ thống ngoài (web tuyển sinh, QLĐT) cần chính sách phiên bản / báo trước khi đổi các route `/api/tich-hop/...`? | Chủ dự án | §14, Đề xuất 4 |
| 9 | ⚠️ Cần xác nhận: DeepCode có cần áp "Quyền học code" theo khoá học (cấu hình hiện tại) hay cho học mọi chương (theo chú thích code)? | Chủ dự án | Vấn đề mở số 6, kết quả `GET /api/bai-hoc` của DeepCode |
| 10 | ⚠️ Cần xác nhận: bộ tuần tự JSON mặc định của minimal API (camelCase, đọc không phân biệt hoa thường) là giả định của mọi trang giao diện; có cần cố định bằng cấu hình trong code không? | Lập trình viên | §1.2 |

## docs/07.2-API-qldt.md (10 câu)

| 1 | Ai là người duyệt tài liệu này (chủ dự án, đại diện lập trình viên)? | Chủ dự án | Bảng thông tin đầu tài liệu |
| 2 | `GET /api/v1/hoc-vien/{id}` trả `mat_khau_hoc_code` (dạng rõ) cho mọi vai trò có `hoc_vien:view` (giáo viên, sale, lễ tân, quản lý) — có chủ ý để thầy cô đưa mật khẩu cho học sinh, hay cần giới hạn? | Chủ dự án | Ma trận phân quyền dữ liệu, rủi ro dữ liệu cá nhân |
| 3 | Giáo viên xem được mọi phụ huynh (`GET /api/v1/phu-huynh`) và mọi học viên theo id (`GET /api/v1/hoc-vien/{id}`, `GET /api/v1/hoc-vien/{id}/chuyen-can`) dù danh sách học viên có lọc theo lớp — có phải chủ ý? | Chủ dự án | Ma trận phân quyền, URD giáo viên |
| 4 | Quản lý sửa/xoá/đóng/mở lại/chuyển chính thức được lớp không do mình quản lý (`PUT`/`DELETE /api/v1/lop-hoc/{id}`, `POST /api/v1/lop-hoc/{id}/dong-lop`, `/mo-lai`, `/chuyen-chinh-thuc`), và ghi danh vào lớp bất kỳ (`POST /api/v1/ghi-danh`) — có phải chủ ý? | Chủ dự án | Ma trận phân quyền |
| 5 | Quản lý chuyển được lớp của quản lý khác qua `POST /api/v1/phan-bo-quan-ly/chia-deu` và `PUT /api/v1/phan-bo-quan-ly/lop/{id}` — có phải chủ ý? | Chủ dự án | Ma trận phân quyền |
| 6 | `PUT /api/v1/giao-vien/{id}` trả 200 khi id không tồn tại; `GET /api/v1/lop-hoc/{id}/buoi-hoc` trả 500 khi id sai — có cần giữ hành vi tương thích bản Go cũ cho client hiện tại không? | Lập trình viên / chủ dự án | Hợp đồng API với web Blazor, app di động |
| 7 | Danh sách mã lỗi đầy đủ theo từng route (lỗi ném trong service ngoài các dòng đã đọc) có cần đưa vào tài liệu hay chấp nhận "xem code"? | Lập trình viên | Độ đầy đủ của đặc tả |
| 8 | Khi nào bật lại cờ `TinhNang.Sale`? 8 route [Sale] có thuộc phạm vi duyệt của bộ tài liệu này không? | Chủ dự án | Phạm vi tài liệu, ma trận phân quyền |
| 9 | Có cam kết phiên bản / tương thích ngược cho `/api/v1` với app di động không (chưa thấy cơ chế phiên bản nào ngoài tiền tố)? | Chủ dự án / lập trình viên | Quy trình phát triển, phát hành app |
| 10 | Giá trị `CORS_ORIGINS` và địa chỉ công khai thực tế khi triển khai (mặc định `*`, HTTP thường)? | Vận hành | Bảo mật, triển khai |

## docs/07.3-API-hoc-online.md (11 câu)

| 1 | Ai là người duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái phê duyệt |
| 2 | Xác nhận các hành vi mặc định của ASP.NET Core minimal API mà code dựa vào: tên trường JSON camelCase, đọc không phân biệt hoa thường; thời điểm ghi dạng chuỗi ISO 8601; `{id}` không phải Guid → 404 | Lập trình viên (chạy thử) | Đặc tả định dạng §1.2, §2 |
| 3 | ProblemDetails do `Results.Problem` sinh có thêm `type`, `traceId` không, `Content-Type` là gì? Thân JSON hỏng / thiếu thân ở môi trường Production trả 400 có `title` tiếng Việt (qua `BadHttpRequestException`) hay 400 rỗng (`ThrowOnBadRequest` không được đặt trong code)? | Lập trình viên (chạy thử ở Production) | Hợp đồng lỗi §1.3 |
| 4 | QLĐT trả những lớp nào cho tài khoản `admin` qua `GET /tich-hop/hoc-code/nguoi-day/{userId}/lop` (mọi lớp online đang mở?) | Người phụ trách QLĐT | Phạm vi quyền của `quan-tri` ở mọi route KT |
| 5 | `PUT .../khoa-mic` thiếu `khoa`, `POST .../diem-danh/co-phep` thiếu `coPhep` (kiểu bool không null): bị coi là `false` hay trả 400? | Lập trình viên (chạy thử) | Đầu vào §7.5, §8.2 |
| 6 | Máy chủ có luôn chạy sau HTTPS với proxy (Cloudflare Tunnel) trên cùng máy để `X-Forwarded-Proto` được tin và cookie có `Secure` không? | Vận hành | Bảo mật cookie §1.4; Vấn đề mở số 4 |
| 7 | Ngoài giao diện `wwwroot/` của chính HocOnline, có bên nào (app di động, QLĐT, web tuyển sinh) gọi trực tiếp API HocOnline không? Nếu có thì cần phiên bản API | Chủ dự án | Chính sách phiên bản API §1.1 |
| 8 | Việc `tat-mic`, `ha-tay`, `moi-ra`, `cho-vao-lai` chỉ kiểm định dạng danh tính (không kiểm thuộc lớp) có phải chủ ý không? | Lập trình viên phụ trách HocOnline | §7.3, Đề xuất số 3 |
| 9 | Các file chưa được git theo dõi của tính năng thiết bị bắt buộc (phía máy chủ: `Lop/GiamSatThietBi.cs`, `Lop/LopEndpointsThietBi.cs`; ngoài ra `wwwroot/bat-buoc-thiet-bi.js`, `wwwroot/thiet-bi.js` và các bộ thử đi kèm) có được commit trước khi phát hành tài liệu không? | Chủ dự án | Số dòng nguồn §10.5–§10.7; Vấn đề mở số 1 |
| 10 | Phản hồi lỗi do middleware đổi lỗi sinh ra (sau `ctx.Response.Clear()`, `hoc-online/src/CodeDream.HocOnline/Program.cs:138`) có còn header `Permissions-Policy` không? | Lập trình viên (chạy thử) | §1.4 bước 3 |
| 11 | Thư mục `hoc-online/tests/qldt-gia/` (QLĐT giả, có khoá tích hợp cố định) có chắc không được triển khai lên máy chủ thật không? | Vận hành | §13 |

## docs/07.4-API-tich-hop.md (13 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Web tuyển sinh gọi những route nào trong R11–R17, đăng nhập nhân viên tư vấn bằng gì (có dùng `POST /api/v1/auth/login` của QLĐT để lấy `id`/`nguoi_id` không), thời gian chờ, xử lý lỗi, thử lại ra sao? Mã không có trong repo. | Chủ dự án / người giữ repo tuyển sinh | §1, §2.4, §4, §5.1; ma trận phân quyền |
| 3 | Web tuyển sinh tới HC (R17) qua đường mạng nào? Bộ lọc mạng của HC chặn mọi địa chỉ ngoài máy chủ, Tailscale, (Wi‑Fi) trừ khi bật Funnel/Cloudflare. | Vận hành | §2.1, §5.1, triển khai |
| 4 | Ở môi trường chạy thật, `HOC_CODE_URL`, `LienKetQldt:DiaChiApi`, `Qldt:DiaChiApi` là localhost hay qua mạng? Có TLS không? | Vận hành | §2.5, §6.1, rủi ro lộ mật khẩu |
| 5 | HC và HO có nên dùng khoá tích hợp riêng (QLĐT hiện có một biến cho cả hai)? | Chủ dự án | §2.1, Đề xuất 1 |
| 6 | R10: `nguoi_nhan_id` không tồn tại thì CSDL có từ chối (khoá ngoại) và trả 500 không? | Lập trình viên QLĐT | §3.10 |
| 7 | R17: JSON sai có bị minimal API trả 400 trước bước kiểm khoá không (tham số được gắn trước khi chạy thân hàm)? | Lập trình viên HC | §5.1, kiểm thử |
| 8 | HC trả camelCase nhờ mặc định của ASP.NET Core minimal API (không có dòng cấu hình trong repo) — có cần cố định bằng cấu hình để tránh đổi khi nâng cấp không? | Lập trình viên HC | §2.2, hợp đồng với QLĐT |
| 9 | Gửi code/câu hỏi của học sinh (trẻ vị thành niên) sang Google/Anthropic, file lớp sang Google Drive, tin nhắn sang Zalo: đã có thoả thuận xử lý dữ liệu, vùng lưu trữ, cơ sở pháp lý chưa? — cần pháp chế xác nhận theo Luật BVDLCN 2025 / NĐ 13/2023 | Pháp chế | §7.2, §9 |
| 10 | Thời hạn lưu dữ liệu học sinh, lead từ web tuyển sinh, điểm danh và giờ vào lớp là bao lâu (code chưa có)? | Chủ dự án | §9, thiết kế dữ liệu |
| 11 | Lead/CRM (R11–R16) và học phí (trường `hoc_phi` ở R11) có thuộc phạm vi bộ tài liệu không? Chủ dự án chưa đưa danh sách loại trừ. | Chủ dự án | §4 |
| 12 | Thứ tự ưu tiên xử lý các rủi ro ở §11 (khoá chung, mật khẩu rõ ở R02, HTTP không mã hoá, không chặn dò ở QLĐT)? | Chủ dự án | Kế hoạch sửa, [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |
| 13 | R18: khi `HOC_CODE_URL` không phải địa chỉ tuyệt đối, `HttpClient` có ném ngoại lệ ngoài danh sách bắt của `MucHocCodeService` (ví dụ `InvalidOperationException`) khiến route trả 500 thay vì câu báo không? | Lập trình viên QLĐT | §2.4, §5.2 |

## docs/08-ke-hoach-kiem-thu.md (22 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Máy / hệ điều hành chuẩn để chạy M1 là gì; có dựng CI không; phạm vi loại trừ ở mục 1.1 có đúng không? | Chủ dự án, trưởng kỹ thuật | Tiêu chí ra M1, mục 1.1, mục 10 |
| 3 | Máy chạy test HocCode có bắt buộc cài Python 3 thật không? Sau khi cài, hai ca `IOException` có hết không (xác nhận cùng nguyên nhân)? | Lập trình viên | Mục 7.1, HC-TC-PL-01 |
| 4 | Thứ tự ưu tiên rủi ro ở mục 2 và thứ tự làm các ca "Đề xuất" | Chủ dự án | Kế hoạch bổ sung test |
| 5 | Số người dùng đồng thời mục tiêu, cấu hình máy chủ và công cụ đo hiệu năng | Chủ dự án, vận hành | M10, HC-TC-HN-01, HO-TC-HN-01 |
| 6 | Có được dùng bản sao dữ liệu học sinh thật cho UAT không; thời hạn giữ dữ liệu thử và dữ liệu học sinh (cần pháp chế xác nhận theo Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP) | Chủ dự án, pháp chế | Mục 2, mục 4, M8 |
| 7 | Có commit `qldt/tests/` và các file test chưa được git theo dõi không? | Lập trình viên | Số dòng trích dẫn, rủi ro số 3 |
| 8 | Ai chạy E2E HocOnline, trên máy nào (README mặc định macOS), tần suất? | Lập trình viên HocOnline | M5, rủi ro số 4 |
| 9 | Lịch âm / ngày lễ trong QLĐT có cần một yêu cầu chức năng riêng không (đang có test `LichAmTests` nhưng không có FR)? | Người viết SRS QLĐT | QL-TC-LICH-01, truy vết |
| 10 | Video xa (`VideoXaTests`: người dạy thấy cam người dạy khác, học sinh gắn lại cam giáo viên) thuộc yêu cầu chức năng nào? | Người viết SRS HocOnline | HO-TC-VAO-02, truy vết |
| 11 | Lần chạy 2026-12-02 có đặt `CHAM_TOAN_BO`, `CAN_DOCKER` không? | Người chạy test | Mục 7, HC-TC-CC-06, DC-TC-BH-02 |
| 12 | Kiểm thử app di động QLĐT bằng máy ảo hay thiết bị thật, những phiên bản nào? | Chủ dự án | QL-TC-APP-01 |
| 13 | Web tuyển sinh (không có mã trong repo): ai cung cấp môi trường và dữ liệu để kiểm thử hợp đồng API? | Chủ dự án | TH-TC-CHAM-01, TH-TC-TS-01, TH-TC-TS-02 |
| 14 | Lỗi mức "Nghiêm trọng" liên quan dữ liệu cá nhân có phải theo quy trình báo cáo sự cố riêng không? (cần pháp chế xác nhận) | Chủ dự án, pháp chế | Mục 5.4 |
| 15 | Lớp thí điểm nào làm UAT, ai ký biên bản nghiệm thu? | Chủ dự án | M8 |
| 16 | Ai chạy và chạy khi nào cho từng mức, nhất là M5–M9 (bản 2.0 mới đề xuất)? | Chủ dự án, trưởng kỹ thuật | Mục 3 |
| 17 | Giữ quy tắc "lỗi đã sửa phải có test hồi quy mức 1" và duyệt định nghĩa mức độ lỗi, thời hạn xử lý ở mục 5.4? | Chủ dự án | Mục 2, mục 5.4 |
| 18 | Lưu TRX / log của mỗi lần chạy test ở đâu để kiểm lại được? Gói nào kéo `Microsoft.EntityFrameworkCore.Relational` 10.0.4 vào dự án test QLĐT (API dùng 10.0.14), có cần ghim cùng phiên bản không? | Lập trình viên | Mục 7 |
| 19 | Ai dựng và giữ bộ tài khoản thử cho mỗi vai trò trên QLĐT thật (cho M7)? | Chủ dự án, vận hành | Mục 4 |
| 20 | Bản triển khai thật của web học code kết thúc HTTPS ở đâu (Kestrel hay Tailscale Funnel / Cloudflare Tunnel)? Nếu ở đường hầm thì cookie phiên thiếu `Secure` | Vận hành | HC-TC-XT-07, S-10 |
| 21 | Có yêu cầu sau khi đăng xuất bấm Back không hiện lại trang bài (chặn bộ nhớ đệm back-forward) không? | Chủ dự án | HC-TC-XT-05 |
| 22 | Học sinh có được xem `GET /api/thong-ke` (thống kê token) và nhà cung cấp / model ở `GET /api/trang-thai` không? | Chủ dự án | HC-TC-RB-13, Vấn đề mở số 4 |

## docs/09-trien-khai-van-hanh.md (23 câu)

| 1 | Ai duyệt tài liệu này (chủ dự án, người phụ trách vận hành, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Máy chủ thật hiện chạy bằng cách nào: Windows (`chay-server.ps1`), macOS (`run.sh`) hay Linux (systemd)? Trên máy khảo sát có thư mục `hoc-code/trien-khai/log/` (dấu hiệu Windows), nhưng README lớp online nói "máy Mac" | Chủ dự án / vận hành | Mục 2, 4, 7, 12; sơ đồ triển khai |
| 3 | Có sao lưu định kỳ nào ngoài code không? RPO/RTO mục tiêu (bản cũ đề xuất 24 giờ / 4 giờ) có được duyệt? | Chủ dự án / vận hành | Mục 8; rủi ro mất dữ liệu |
| 4 | Thời hạn lưu dữ liệu học sinh (CSDL, bài nộp, ảnh kiểm tra, bằng chứng AI, file ghi hình, log, bản sao lưu)? Cần pháp chế xác nhận theo Luật Bảo vệ dữ liệu cá nhân 2025 và NĐ 13/2023/NĐ-CP | Chủ dự án + pháp chế | Mục 8.3, số bản sao lưu giữ lại |
| 5 | Gói chuyển máy không mã hoá (chứa CSDL, khoá, dữ liệu học sinh): quy định giữ/xoá sau khi chuyển? | Chủ dự án | Mục 9; dữ liệu cá nhân |
| 6 | Tác vụ Windows chỉ chạy khi người dùng đăng nhập (`-AtLogOn`): chấp nhận máy chủ không tự bật sau khi khởi động lại mà không ai đăng nhập? | Vận hành | Tính sẵn sàng |
| 7 | Web QLĐT chạy bằng `dotnet run` (máy chủ dev), chỉ nghe `localhost`, và gọi API `http://localhost:8080` từ trình duyệt: giáo viên, nhân viên vào QLĐT từ máy khác bằng cách nào? Có kế hoạch publish bản Release? | Lập trình viên / vận hành | Mục 2.1, 6.2; hiệu năng, bảo mật |
| 8 | Cổng 3300/4300 (lớp online, nghe `0.0.0.0`), 3000/4000, 7881/7882 không có luật tường lửa trên Windows: có chủ ý? | Vận hành / bảo mật | Mục 6.3; bề mặt tấn công |
| 9 | Máy chủ đã cài MySQL (`mysqld`) cho máy chấm SQL chưa? Không script cài nào cài MySQL | Vận hành | Bài SQL của CodeDream |
| 10 | Có dùng Linux làm máy chủ không? Script Linux thiếu dịch vụ web QLĐT, lớp online, LiveKit và tên miền `online.`/`livekit.` | Chủ dự án | Mục 4.3 |
| 11 | Chính sách giữ log: log không xoay vòng, có thể chứa dữ liệu cá nhân (cần pháp chế xác nhận) | Vận hành / pháp chế | Mục 7; dung lượng đĩa |
| 12 | Thứ tự ưu tiên rủi ro vận hành và phạm vi loại trừ (vd. app di động, học phí) do chủ dự án quyết định | Chủ dự án | Toàn bộ tài liệu, [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |
| 13 | Web tuyển sinh (không có mã trong repo) triển khai ở đâu, ai vận hành, gọi tới địa chỉ nào của web học code và QLĐT? | Chủ dự án | Mục 5.2; cấu hình khoá tích hợp |
| 14 | Ngân sách token AI mỗi tháng (ngưỡng giám sát `GET /api/thong-ke`)? | Chủ dự án | Mục 10 |
| 15 | Ai nhận cảnh báo khi dịch vụ dừng, và qua kênh nào? | Vận hành | Mục 10.2 |
| 16 | Cấu hình tối thiểu máy chủ (CPU, RAM, đĩa) và ngưỡng đĩa trống cảnh báo (bản cũ: 10 GB)? | Vận hành | Mục 3, 10.2 |
| 17 | Lưu bản sao lưu ở dịch vụ lưu trữ ngoài, kho ngoài Google Drive của QLĐT (file học sinh: ảnh, video, phiếu đánh giá), và LiveKit chạy trên VPS ở nước ngoài (cấu hình ví dụ nói Oracle Cloud, Singapore): có phải là chuyển dữ liệu cá nhân ra nước ngoài không, cần thủ tục gì? Cần pháp chế xác nhận | Pháp chế | Mục 4.4, 8.3 |
| 18 | Bước "nộp C++ và SQL qua Tailscale" sau khi cài có cần thành kịch bản kiểm thử tự động không? | Lập trình viên | Mục 4.5 |
| 19 | Thư mục `qldt/src/CodeDream.Api/du-lieu/sao-luu/` (link học cũ; đường dẫn tương đối với thư mục chạy API) có chứa dữ liệu cá nhân không, giữ bao lâu? | Lập trình viên | Mục 8.1 |
| 20 | Kho ngoài Google Drive của QLĐT: có đang bật không, có coi là bản sao lưu kho file không, và quy trình khôi phục từ Drive? | Chủ dự án / vận hành | Mục 8.1, 8.2 |
| 21 | Chuyển máy chủ Windows: khoá Data Protection QLĐT bọc DPAPI theo máy nên không chép sang được; có chấp nhận nhập lại khoá Google Drive sau mỗi lần chuyển, hay cần cơ chế khác? | Lập trình viên / vận hành | Mục 9.1; kho ngoài Google Drive |
| 22 | Máy chủ Linux / macOS (nếu dùng) đã có font DejaVu Sans / Liberation Sans / Arial ở thư mục API QLĐT dò tới chưa? Có thêm gói font vào `cai-dat-linux.sh` và thêm `PHIEU_FONT_DIR` vào `.env.example` không? `Environment.GetFolderPath(SpecialFolder.Fonts)` trả về thư mục nào trên Linux/macOS (thư mục font của người dùng hay của hệ thống) với tài khoản chạy dịch vụ? Máy chủ Windows hiện có `arial.ttf` không? Trên từng bản phân phối Linux, gói font nào chứa `DejaVuSans.ttf` / `LiberationSans-Regular.ttf` và gói đó đặt file vào thư mục nào trong danh sách dò? | Vận hành / lập trình viên | Mục 3, 4.3, 5.4; PDF phiếu đánh giá |
| 23 | Khi máy chủ không có font nào, lỗi thực tế ghi trong log là thông báo "Máy chủ không có font … (đặt PHIEU_FONT_DIR)" hay lỗi riêng của PDFsharp (bộ dò font trả `null`)? | Lập trình viên (chạy thử trên máy không có font) | Mục 11; chẩn đoán sự cố |

## docs/10-bao-mat-va-rui-ro.md (37 câu)

| 1 | Ai là người duyệt tài liệu này (chủ dự án, đại diện giáo viên, pháp chế)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thứ tự ưu tiên xử lý rủi ro là gì? Ai chịu trách nhiệm từng rủi ro? Điểm K/A trong mục 9 có được chấp nhận? | Chủ dự án | Mục 9, 10 |
| 3 | Thời hạn lưu dữ liệu học sinh (bài nộp, chat Robo, hỏi đáp, ghi hình, ảnh kiểm tra, ảnh bằng chứng, mẫu `nhan/`, lead, nhật ký)? | Chủ dự án + pháp chế | DP-05, HO-RR-02, QL-RR-08 |
| 4 | Phạm vi loại trừ của bộ tài liệu (ví dụ học phí, CRM)? | Chủ dự án | Phạm vi |
| 5 | Có sao lưu nào ngoài code không? RPO / RTO mong muốn? | Vận hành | QL-RR-01, HC-RR-03, HO-RR-08 |
| 6 | Các tài khoản "Đăng nhập nhanh (test)" có còn đúng mật khẩu trên máy chủ thật không? Giáo viên có SĐT trong mã có biết không? | Chủ dự án | QL-RR-02 |
| 7 | Máy chủ thật đặt `APP_ENV` là gì, `CORS_ORIGINS` là gì? | Vận hành | QL-RR-05 |
| 8 | Máy chủ thật có Docker + image `codedream-cham:1` chạy thường trực không? `ChoPhepChayTrenMay` đang bật? Có proxy nào trên máy chủ chuyển yêu cầu vào HC mà không gắn header IP? | Vận hành | HC-RR-04 |
| 9 | `ChoCungWifi: true` là chủ ý cho môi trường thật? Wi‑Fi học sinh có tách riêng không? | Chủ dự án / vận hành | HC-RR-09, Vấn đề mở #1 |
| 10 | Khoá Data Protection của HC lưu ở đâu trên máy chủ thật? Hai thương hiệu có dùng chung khoá không (thử: chép cookie CodeDream sang tên cookie DeepCode)? | Lập trình viên | DC-RR-01, mục 8 |
| 11 | Hai QLĐT có chạy cùng thư mục làm việc (chung `du-lieu/luu-tru`, `du-lieu/khoa-bao-ve`) trên máy chủ thật không? | Vận hành | DC-RR-02 |
| 12 | Gói AI đang dùng trên máy chủ thật là trả phí hay miễn phí, có cam kết không dùng dữ liệu để huấn luyện? | Chủ dự án | DP-03, HC-RR-08 |
| 13 | Đã có văn bản đồng ý của phụ huynh cho ghi hình, ảnh kiểm tra, giám sát AI, gửi dữ liệu sang nhà cung cấp AI chưa? | Chủ dự án + pháp chế | DP-01, HO-RR-01 |
| 14 | Hình ảnh camera / màn hình học sinh có là dữ liệu cá nhân nhạy cảm không? Số hiệu, ngày hiệu lực Luật BVDLCN 2025 và phần NĐ 13/2023 còn áp dụng? | Pháp chế | Mục 7.4 |
| 15 | LiveKit có thật chạy trên VPS Oracle Singapore như README không? Đã đánh giá chuyển dữ liệu ra nước ngoài chưa? | Vận hành + pháp chế | HO-RR-03 |
| 16 | Zalo OA lưu dữ liệu ở đâu (trong nước / nước ngoài)? | Pháp chế | Mục 7.3 |
| 17 | App di động QLĐT đã phát hành chưa, địa chỉ API thật có HTTPS không? | Chủ dự án | QL-RR-09 |
| 18 | Có nên tách khoá tích hợp riêng cho HC và HO (QLĐT hiện chỉ có một biến)? | Chủ dự án | TH-RR-01 |
| 19 | Web tuyển sinh do ai vận hành, gọi QLĐT / HC qua đường mạng nào, khoá lưu ở đâu? | Chủ dự án | TH-RR-04 |
| 20 | `GET /api/v1/hoc-vien/{id}` trả mật khẩu học code cho Sale, Lễ tân, Giáo viên lớp khác — có chủ ý không? | Chủ dự án | QL-RR-03 |
| 21 | Ai được đọc thư mục `nhan/` (mẫu có nhãn) và dùng vào việc gì? | Chủ dự án | HO-RR-02, mục 7.2 |
| 22 | Cổng 3000 / 4000 (web QLĐT) và 3300 / 4300 (HO) không có luật tường lửa trong script cài Windows — có chủ ý? | Vận hành | Mục 2.1 |
| 23 | Đầu mối nhận báo cáo sự cố bảo mật và liên hệ cơ quan chuyên trách là ai? | Chủ dự án | Mục 8 |
| 24 | PostgreSQL của QLĐT chạy ở đâu trên máy chủ thật (script khởi động `chay-server.ps1` không bật PostgreSQL)? | Vận hành | Mục 2 |
| 25 | Cookie HO có luôn đi qua proxy HTTPS (Cloudflare / Tailscale) không, hay còn truy cập HTTP qua LAN cổng 3300 / 4300? | Vận hành | Mục 4 (V3) |
| 26 | Test tự động hiện phủ những route phân quyền nào của HC, QL, HO? | Lập trình viên | Mục 4 (V4), HC-RR-11 |
| 27 | Route của phụ huynh trong QLĐT có áp phạm vi lớp / con của mình không? | Lập trình viên | QL-RR-07 |
| 28 | Quy trình nghỉ việc của giáo viên có khoá tài khoản QLĐT ngay không? Có cần thu hồi cookie HC khi đó? | Chủ dự án | HC-RR-11 |
| 29 | Danh sách đầy đủ trường dữ liệu trong từng mẫu tin nhắn Zalo gửi phụ huynh / học sinh / giáo viên? | Lập trình viên | Mục 7.3 |
| 30 | Zalo có xác minh số điện thoại trong sự kiện `user_submit_info` (số đúng của tài khoản Zalo) không, hay người dùng sửa được số trước khi chia sẻ? | Lập trình viên (đọc tài liệu Zalo OA) | QL-RR-14 |
| 31 | Máy chủ thật dùng Cloudflare Tunnel / Tailscale Funnel cho những hệ thống nào (HC, HO, tín hiệu LiveKit)? Có cần đưa vào hồ sơ bên xử lý và chuyển dữ liệu ra nước ngoài không? | Vận hành + pháp chế | Mục 7.3, DP-12 |
| 32 | Web tuyển sinh có thu đồng ý của phụ huynh trước khi gửi lead sang QLĐT không? QLĐT có cần lưu bằng chứng đồng ý không? | Chủ dự án + pháp chế | DP-11, TH-RR-05 |
| 33 | CodeDream và DeepCode trên máy chủ thật có dùng chung cặp khoá LiveKit không? | Vận hành | DC-RR-03 |
| 34 | Người dạy có cần quyền gửi dữ liệu LiveKit trực tiếp (`canPublishData`) không, hay mọi lệnh đều đi qua máy chủ? | Lập trình viên | HO-RR-09 |
| 35 | Máy chủ HC chạy trên Linux / macOS có luật tường lửa nào cho cổng 3100 / 4100 không (script cài chỉ có cho Windows, nơi tường lửa chặn cả LAN dù `ChoCungWifi: true`)? | Vận hành | Mục 2.1, HC-RR-09 |
| 36 | Có cần nâng điểm ảnh hưởng của HC-RR-11, vì người dạy đã bị khoá ở QLĐT vẫn xem được mật khẩu học code dạng rõ và ngày sinh học sinh qua `GET /api/thay-co/lop`? | Chủ dự án | HC-RR-11 |
| 37 | Guid lớp (tên phòng LiveKit) của thương hiệu này có thể lộ sang người dùng thương hiệu kia không (ví dụ qua đường dẫn chia sẻ, ghi hình)? | Lập trình viên | DC-RR-03 |

## docs/11-quy-trinh-phat-trien.md (12 câu)

| 1 | Người duyệt tài liệu này (chủ dự án, đại diện giáo viên) là ai? | Chủ dự án | Trạng thái tài liệu |
| 2 | Có dùng GitHub Issues / Pull Request trên giao diện GitHub để theo dõi yêu cầu không? | Chủ dự án | Mục 2, 7 |
| 3 | Quy ước nhánh và commit nào thực sự áp dụng: Conventional Commits (đề xuất) hay giữ cách viết "Hệ thống: mô tả" hiện tại? | Chủ dự án | Mục 3, 4 |
| 4 | Nhánh `origin/deepcode` còn dùng không, có xoá được không? Khi nào merge `gop-monorepo` vào `main`? | Chủ dự án | Mục 3 |
| 5 | Ai là người duyệt PR cho từng hệ thống (web học code, QLĐT, lớp online, tích hợp)? | Chủ dự án | Mục 7 |
| 6 | Một CHANGELOG chung hay mỗi hệ thống một file; một số phiên bản chung hay riêng? | Chủ dự án / lập trình viên | Mục 9 |
| 7 | Ai/lệnh nào build Release `hoc-online` trên máy chủ Windows (script cài chỉ build web học code và API QLĐT)? | Vận hành | Mục 5, triển khai |
| 8 | Thư mục `qldt/tests/` có được commit không? | Lập trình viên | Build solution trên máy mới, CI |
| 9 | Bản soạn bài trên web (`du-lieu/soan-bai/`) có được đưa ngược vào `Data/` / `NguonBai/` không, hay là nguồn chính? | Chủ dự án / giáo viên | Mục 13, sao lưu |
| 10 | Lập trình viên mới được cấp dữ liệu thật (gói chuyển máy, API key) hay chỉ dữ liệu mẫu? Cần cam kết bảo mật nào (cần pháp chế xác nhận theo Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP)? | Chủ dự án / pháp chế | Mục 14, dữ liệu cá nhân học sinh |
| 11 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) để chọn kiểm thử bắt buộc trong CI? | Chủ dự án | Mục 6.3, 11 |
| 12 | Trên máy chạy CI Linux có `python3` thật, 68 ca `PhieuLuuTests` / `PhieuLuuNgonNguTests` có đạt không (chưa chạy thử)? | Lập trình viên | Mục 11, kế hoạch CI |

## docs/12-ma-tran-truy-vet.md (12 câu)

| 1 | Ai duyệt ma trận truy vết (chủ dự án? đại diện giáo viên cho phần UR?) | Chủ dự án | Trạng thái tài liệu |
| 2 | Các liên kết UR ↔ FR đánh dấu `†` (gắn theo nội dung tiêu chí chấp nhận, không trùng đoạn mã) có đúng ý người dùng không | Đại diện giáo viên, chủ dự án | Độ tin cậy cột UR ở mục 2–3 |
| 3 | Cách gán BR theo nhóm chức năng (ký hiệu `°`) có được chấp nhận làm truy vết lên mục tiêu nghiệp vụ không | Ban giám đốc, chủ dự án | Cột BR ở mục 1–3 |
| 4 | 43 FR không có UR (mục 5.3): bổ sung UR vào URD, hay chấp nhận là yêu cầu kỹ thuật không cần nhu cầu người dùng | Chủ dự án | Độ phủ UR → FR |
| 5 | 6 UR chưa có FR: HC-UR-HS-17 (giao diện "Sân chơi SQL"), HC-UR-GV-13 (duyệt đề do AI soạn), HC-UR-VH-05 và DC-UR-VH-01 (script cài đặt / chạy hai thương hiệu — chỉ có NFR hoặc tài liệu vận hành), QL-UR-PH-05 và QL-UR-PH-06 (đồng ý và quyền của phụ huynh với dữ liệu của con — cần pháp chế xác nhận theo Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP) — có cần viết FR không | Chủ dự án, pháp chế | Độ phủ; hồ sơ dữ liệu học sinh |
| 6 | Thứ tự ưu tiên viết test tự động cho 210 FR chưa có test (76 có ca Đề xuất, 134 chưa có ca nào; QLĐT chiếm 126 = 32 + 94) — số liệu lấy từ bảng [mục 5.1](#51-theo-hệ-thống) | Chủ dự án | Kế hoạch kiểm thử, rủi ro phát hành |
| 7 | QL-BR-13 (sao lưu, khôi phục QLĐT) không có UR/FR nào; RPO/RTO chưa quyết; phần khôi phục khi cài đặt đã có trong script ([Vấn đề mở](#vấn-đề-mở) số 6) — có cần viết UR/FR cho phần này và đổi mức độ BR không | Chủ dự án, Ban giám đốc | Truy vết BR; vận hành |
| 8 | Thời hạn lưu dữ liệu học sinh (HC-BR-14, HO-BR-07) chưa quyết, nên các FR/NFR Đề xuất liên quan chưa có TC | Chủ dự án, pháp chế | Truy vết và kiểm thử phần lưu trữ |
| 9 | Hai tính năng còn trong code nhưng mất UR (Vấn đề mở số 1, 2): giữ trong phạm vi và viết lại UR/FR, hay coi là ngoài phạm vi | Chủ dự án, đại diện giáo viên | Bảng đổi mã cũ → mới, độ phủ |
| 10 | Bản 1.0 có NFR khả chuyển (macOS/Windows/Linux); bản mới không có — có cần NFR riêng | Chủ dự án | Mục 7.4 |
| 11 | Phạm vi loại trừ (học phí; CRM đang tắt bằng cờ `TinhNang.Sale = false` — `qldt/src/CodeDream.Shared/TinhNang.cs:7`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:23`; học phí **không** có cờ, nhóm route Tài chính luôn được đăng ký — `qldt/src/CodeDream.Api/Endpoints/Routes.cs:22`) chưa quyết; nếu loại trừ thì các dòng QL-FR-TC-*, QL-FR-CRM-*, TH-FR-TS-* bị gạch khỏi ma trận | Chủ dự án | Số liệu độ phủ ở mục 5 |
| 12 | QL-UR-GV-04 ghi "Đã làm" cho "giáo viên hoặc trợ giảng": trợ giảng thuần ghi được (PUT) nhưng GET đánh giá cuối khoá và GET phiếu đánh giá đòi `lop_lich:view`, mà vai trò `tro_giang` có ma trận quyền rỗng (`qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:79-80`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:85-86`, `qldt/src/CodeDream.Shared/Models/Permission.cs:95-97`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:12-22`). Mức "Đã làm" có áp cho trợ giảng không, hay cần cấp quyền đọc cho trợ giảng? | Chủ dự án, đại diện giáo viên | Mức độ QL-UR-GV-04, ma trận phân quyền QLĐT |

## docs/README.md (7 câu)

| 1 | Người duyệt từng tài liệu là ai (chủ dự án, đại diện giáo viên, trưởng nhóm kỹ thuật, pháp chế)? | Chủ dự án | Mục 8.1, bảng Phê duyệt, trạng thái mọi tài liệu |
| 2 | Quy ước mã tài liệu chung (ví dụ `TL-<số>-<viết tắt>`) là gì, để thống nhất bảng thông tin đầu các file? | Chủ dự án | Bảng thông tin mọi tài liệu, Vấn đề mở số 5 |
| 3 | Ký duyệt tài liệu bằng cách nào: duyệt PR trên GitHub, biên bản giấy, hay bảng Phê duyệt trong file? | Chủ dự án | Mục 8.2 |
| 4 | Thời hạn lưu dữ liệu học sinh, thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) của bộ tài liệu là gì? | Chủ dự án, pháp chế | Phạm vi 01, 02, 06.x, 08, 10 |
| 5 | Lập trình viên mới được cấp dữ liệu thật (gói chuyển máy, API key AI) hay chỉ dữ liệu mẫu; cần cam kết bảo mật nào (cần pháp chế xác nhận)? | Chủ dự án, pháp chế | Mục 7 |
| 6 | Bộ tài liệu có cần bản xuất (PDF, Word) để làm hồ sơ với đối tác / cơ quan quản lý về dữ liệu học sinh không; nếu có thì những tài liệu nào? | Chủ dự án | Mục 3, cách phát hành bộ tài liệu |
| 7 | Bản 1.0 ghi viết từ commit `b981a3c` (nhánh `them-667-bai-tien-do-giao-dien`), nhưng commit này không có trong lịch sử monorepo; bản 1.0 có ứng với commit `ad6bae7` không, hay commit gốc nằm ở repo/nhánh cũ đã xoá? | Chủ dự án | Mục 9 (lịch sử phiên bản), truy vết nguồn bản 1.0 |

## docs/adr/0000-mau.md (1 câu)

| 1 | | | |

## docs/adr/0001-dung-tai-khoan-qldt.md (1 câu)

| 1 | Ai là người quyết định ADR này (chủ dự án, ngày quyết định chính xác)? | Chủ dự án | Hồ sơ ADR |

## docs/adr/0002-robo-khong-giu-loi-giai.md (2 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Có cần thêm kiểm thử tự động khẳng định Robo không đọc lời giải mẫu (bản soạn, `NguonBai/`, màn phiêu lưu) không? | Trưởng nhóm phát triển | Giữ quyết định khi code đổi |

## docs/adr/0003-luu-file-json.md (2 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Ngưỡng "500 học sinh hoạt động" lấy từ đâu, hiện đã có bao nhiêu học sinh hoạt động trên mỗi thương hiệu? | Chủ dự án | Thời điểm xem lại ADR |

## docs/adr/0004-hop-cach-ly-docker.md (2 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật có đang chạy Docker và image `codedream-cham:1` không (nếu không, học sinh từ xa không chạy/nộp được)? | Vận hành | Tính sẵn sàng chấm bài |

## docs/adr/0005-nhieu-nha-cung-cap-ai-3-nac.md (1 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |

## docs/adr/0006-truy-cap-qua-tailscale.md (3 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật đang để `TruyCap:ChoCungWifi` bật hay tắt (file `appsettings.json` để `true`, mặc định trong code là `false`)? | Vận hành | Ai trong mạng nội bộ vào được web |
| 3 | Lớp học online và web QLĐT có cần bộ lọc mạng như web học code không? | Chủ dự án | Bề mặt tấn công |

## docs/adr/0007-web-deepcode-cung-ma-nguon.md (2 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Nhánh `origin/deepcode` còn dùng không, có xoá được không? | Chủ dự án | Tránh có người làm tiếp trên nhánh cũ |

## docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md (2 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật chạy hệ điều hành nào (Windows chỉ bật một thương hiệu, Linux bật cả hai)? Hiện cả hai thương hiệu có đang phục vụ học sinh cùng lúc không? | Vận hành | Tính sẵn sàng của DeepCode |

## docs/adr/0009-monorepo-ba-he-thong.md (4 câu)

| 1 | Ai là người quyết định ADR này, và đã cân nhắc phương án nào khác (ví dụ repo riêng cho lớp học online)? | Chủ dự án | Hồ sơ ADR |
| 2 | Khi nào gộp `gop-monorepo` vào `main`? | Chủ dự án | Người clone nhánh mặc định nhận đúng bản |
| 3 | File solution nào là chuẩn (gốc `CodeDream.slnx` hay các file `.slnx` con)? Có bỏ các file con không? | Trưởng nhóm phát triển | Lệnh build, test, CI |
| 4 | Có commit `qldt/tests/` không (solution gốc đã tham chiếu)? | Trưởng nhóm phát triển | `dotnet test` ở gốc repo |

## docs/adr/0010-mo-internet-qua-funnel-cloudflare.md (3 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật đang bật `ChoCloudflare`, `ChoFunnel` hay cả hai? README ghi Cloudflare Tunnel `hoccode.uk` "đang dùng" (`hoc-code/README.md:184-193`). | Vận hành | Bề mặt tấn công thực tế |
| 3 | Có cần thêm lớp xác thực trước web (ví dụ Cloudflare Access) khi mở Internet không? | Chủ dự án | Bảo vệ trang đăng nhập của trẻ em |

## docs/adr/0011-hoc-online-dung-livekit.md (3 câu)

| 1 | Ai là người quyết định ADR này, và đã so sánh LiveKit với giải pháp nào khác (Zoom, Google Meet, Jitsi…)? | Chủ dự án | Hồ sơ ADR |
| 2 | Đưa hình, tiếng của học sinh qua VPS ở Singapore có cần thủ tục chuyển dữ liệu ra nước ngoài không? | Pháp chế | Tuân thủ dữ liệu cá nhân trẻ em |
| 3 | Đã thử thật (e2e) rằng bản ghi `speaker` không chứa camera học sinh khi học sinh nói chưa? | Người phát triển | Nội dung dữ liệu trong bản ghi |

## docs/adr/0012-giam-sat-ai-trong-trinh-duyet.md (3 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Giám sát AI tự bật (chụp, phân loại màn hình và camera của trẻ em) cần thông báo / đồng ý của phụ huynh dưới hình thức nào? | Pháp chế | Tuân thủ dữ liệu cá nhân trẻ em |
| 3 | Mẫu có nhãn (`du-lieu/nhan-dien/nhan/`) dùng vào việc gì, ai được đọc, giữ bao lâu? | Chủ dự án | Mục đích xử lý, thời hạn lưu |

## docs/adr/0013-hoc-online-xac-thuc-qldt.md (2 câu)

| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Có cần một giới hạn đăng nhập sai chung ở QLĐT (thay vì mỗi hệ thống tự đếm) không? | Trưởng nhóm phát triển | Chống dò mật khẩu học sinh |

## docs/adr/0014-khoa-tich-hop-may-chu.md (4 câu)

| 1 | Ai là người quyết định ADR này, và có cân nhắc mTLS, OAuth client credentials hay khoá riêng cho từng bên gọi không? | Chủ dự án | Hồ sơ ADR |
| 2 | Có tách khoá riêng cho lớp học online (chỉ mở các route nó dùng) không? | Trưởng nhóm phát triển | Giảm quyền của một khoá bị lộ |
| 3 | Web tuyển sinh chạy ở đâu, gọi QLĐT và web học code qua đường nào (localhost, Tailscale, Internet)? | Chủ dự án / đơn vị làm web tuyển sinh | Khoá có đi qua mạng không mã hoá không |
| 4 | Quy trình xoay khoá khi nghi lộ là gì? | Vận hành | Ứng phó sự cố |

## docs/adr/README.md (19 câu)

| 1 | Ai duyệt bộ ADR này, và ai là người quyết định từng ADR 0001–0014? | Chủ dự án | Hồ sơ ADR có giá trị khi làm việc với đối tác, cơ quan quản lý |
| 2 | Ngưỡng "500 học sinh hoạt động" để xem lại ADR-0003 lấy từ đâu; hiện có bao nhiêu học sinh hoạt động mỗi thương hiệu? | Chủ dự án | Thời điểm chuyển sang CSDL |
| 3 | Máy chủ thật chạy hệ điều hành nào, đang bật `ChoCungWifi`, `ChoFunnel`, `ChoCloudflare` ra sao, và cả hai thương hiệu có phục vụ cùng lúc không? | Vận hành | Bề mặt tấn công, tính sẵn sàng (ADR-0006, 0008, 0010) |
| 4 | Máy chủ thật có Docker và image `codedream-cham:1` không? | Vận hành | Học sinh từ xa chạy / nộp được bài (ADR-0004) |
| 5 | Lớp học online và web QLĐT có cần bộ lọc mạng như web học code không? | Chủ dự án | Bề mặt tấn công (ADR-0006, 0011) |
| 6 | Khi mở Internet có cần thêm lớp xác thực trước web (ví dụ Cloudflare Access) không? | Chủ dự án | Bảo vệ trang đăng nhập của trẻ em (ADR-0010) |
| 7 | Đưa hình, tiếng học sinh qua VPS ở Singapore có cần thủ tục chuyển dữ liệu cá nhân ra nước ngoài không? | Pháp chế | Tuân thủ Luật BVDLCN 2025, NĐ 13/2023 (ADR-0011) |
| 8 | Giám sát AI tự bật với trẻ em cần thông báo / đồng ý của phụ huynh dưới hình thức nào? | Pháp chế | Tuân thủ dữ liệu cá nhân trẻ em (ADR-0012) |
| 9 | Mẫu có nhãn (`du-lieu/nhan-dien/nhan/`) dùng vào việc gì, ai được đọc, giữ bao lâu? | Chủ dự án | Mục đích xử lý, thời hạn lưu (ADR-0012) |
| 10 | Đã thử thật rằng bản ghi hình không chứa camera học sinh chưa? | Người phát triển | Nội dung dữ liệu trong bản ghi (ADR-0011) |
| 11 | Khi nào gộp `gop-monorepo` vào `main`; file solution nào là chuẩn; có commit `qldt/tests/` không? | Chủ dự án, trưởng nhóm phát triển | Build, test, người clone mới (ADR-0009) |
| 12 | Có tách khoá tích hợp riêng cho lớp học online và cho từng bên gọi không; quy trình xoay khoá khi nghi lộ là gì? | Trưởng nhóm phát triển, vận hành | Giảm thiệt hại khi lộ khoá (ADR-0014) |
| 13 | Web tuyển sinh chạy ở đâu và gọi QLĐT, web học code qua đường nào? | Chủ dự án | Khoá tích hợp có đi qua mạng không mã hoá không (ADR-0014) |
| 14 | Có cần giới hạn đăng nhập sai chung ở QLĐT thay vì mỗi hệ thống tự đếm không? | Trưởng nhóm phát triển | Chống dò mật khẩu học sinh (ADR-0013) |
| 15 | Có cần kiểm thử tự động khẳng định Robo không đọc lời giải mẫu không? | Trưởng nhóm phát triển | Giữ ADR-0002 khi code đổi |
| 16 | Nhánh `origin/deepcode` còn dùng không? | Chủ dự án | Tránh làm tiếp trên nhánh cũ (ADR-0007) |
| 17 | ADR-0009, 0011, 0014: đã cân nhắc phương án nào khác (repo riêng cho lớp online; Zoom/Meet/Jitsi; mTLS/OAuth)? | Chủ dự án | Phần "Các phương án" của hồ sơ |
| 18 | Thời hạn lưu dữ liệu học sinh, thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) chưa được chủ dự án đưa ra; các ADR về lưu trữ (0003, 0012) cần con số này. | Chủ dự án | Thời hạn lưu, ưu tiên xử lý rủi ro |
| 19 | Cloudflare Tunnel cho `online.`/`livekit.` trên máy Mac được cấu hình ở đâu (không có script trong repo), và máy chủ thật đang chạy lớp học online là máy nào? | Vận hành | Tái lập triển khai; Vấn đề mở #7 (ADR-0010, 0011) |

## docs/mau/README.md (7 câu)

| 1 | Người duyệt và người ký các biểu mẫu (chủ dự án, đại diện giáo viên, trưởng kỹ thuật) là ai? | Chủ dự án | Trường "Người duyệt" và khối chữ ký của mọi mẫu |
| 2 | Thời hạn lưu dữ liệu học sinh (ví dụ hết khoá cộng một khoảng thời gian) là bao lâu? ⚠️ Cần xác nhận: các kho dữ liệu có cơ chế tự xoá theo thời hạn nào không (chưa rà hết). Đã thấy một ngoại lệ xoá theo sự kiện, không theo thời hạn: lớp online xoá bảng trắng và chat khi kết thúc lớp (`hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:428-431`) | Chủ dự án, cần pháp chế xác nhận; trưởng kỹ thuật rà kho dữ liệu | Phiếu yêu cầu chủ thể dữ liệu, DPIA |
| 3 | Phiếu đã điền lưu ở đâu (hệ thống theo dõi lỗi, thư mục nội bộ, giấy)? Phiếu về dữ liệu cá nhân có được lưu trong repo không? | Chủ dự án | Mọi mẫu |
| 4 | Ai là đầu mối tiếp nhận yêu cầu của chủ thể dữ liệu và báo cáo sự cố; kênh liên hệ công bố cho phụ huynh là gì? | Chủ dự án | Phiếu yêu cầu chủ thể dữ liệu, biên bản sự cố |
| 5 | Thời hạn phản hồi yêu cầu của chủ thể dữ liệu, thời hạn và cơ quan nhận thông báo sự cố, hồ sơ đánh giá tác động phải nộp ở đâu theo Luật BVDLCN 2025 và NĐ 13/2023? | Pháp chế | Các mẫu dữ liệu cá nhân |
| 6 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) do chủ dự án quyết định là gì? | Chủ dự án | Mức khẩn trong yêu cầu thay đổi, mức độ sự cố |
| 7 | Ký hiệu DC chỉ áp dụng cho web học code bản DeepCode, hay bao trùm cả cấu hình DeepCode của lớp online và web QLĐT? | Chủ dự án | Trường "Hệ thống" của mọi mẫu |

## docs/mau/bien-ban-su-co-du-lieu.md (4 câu)

| 1 | Khi nào phải thông báo sự cố cho cơ quan quản lý, gửi cho cơ quan nào, trong thời hạn bao lâu và với nội dung gì theo Luật BVDLCN 2025 và NĐ 13/2023? | Pháp chế | Mục E |
| 2 | Khi nào phải thông báo cho chủ thể dữ liệu (với học sinh là trẻ em: cho phụ huynh), bằng kênh nào? | Pháp chế, chủ dự án | Mục E |
| 3 | Ai là đầu mối nhận báo sự cố ngoài giờ, và ai có quyền quyết định tắt dịch vụ? | Chủ dự án | Mục D |
| 4 | Có bản sao lưu định kỳ nào ngoài gói chuyển máy thủ công để khôi phục khi mất dữ liệu không? | Vận hành | Mục D |

## docs/mau/danh-gia-tac-dong-du-lieu.md (5 câu)

| 1 | Hệ sinh thái có thuộc diện phải lập hồ sơ đánh giá tác động xử lý dữ liệu cá nhân (và hồ sơ chuyển dữ liệu ra nước ngoài khi gửi cho nhà cung cấp AI) không; mẫu, nơi nộp, thời hạn? | Pháp chế | Toàn bộ phiếu |
| 2 | Hình ảnh khuôn mặt học sinh trong ghi hình, ảnh kiểm tra camera, và dữ liệu trẻ em có được xếp là dữ liệu nhạy cảm không; cần đồng ý của ai? | Pháp chế | Mục B, C |
| 3 | Thời hạn lưu cho từng loại dữ liệu (file ghi hình, ảnh kiểm tra, bài nộp, hội thoại trợ giảng, nhật ký, lead) là bao lâu? | Chủ dự án, cần pháp chế xác nhận | Mục B |
| 4 | Đã có hợp đồng hoặc điều khoản xử lý dữ liệu với các nhà cung cấp AI, Zalo, Google chưa; dữ liệu được lưu ở vùng nào? | Chủ dự án, pháp chế | Mục B, phụ lục |
| 5 | Nhà cung cấp AI nào đang thực sự được bật trên máy chủ thật (code cấu hình sẵn nhiều nhà cung cấp)? | Vận hành | Phụ lục |

## docs/mau/yeu-cau-chu-the-du-lieu.md (5 câu)

| 1 | Những quyền nào của chủ thể dữ liệu phải hỗ trợ theo Luật BVDLCN 2025 và NĐ 13/2023, và với học sinh là trẻ em thì ai được thay mặt yêu cầu, xác minh thế nào? | Pháp chế | Mục A, B |
| 2 | Thời hạn phải trả lời từng loại yêu cầu là bao lâu? | Pháp chế | Mục D |
| 3 | Thời hạn lưu dữ liệu học sinh là bao lâu; yêu cầu xoá có được từ chối khi còn trong thời hạn lưu hoặc nghĩa vụ khác (ví dụ chứng từ tài chính)? | Chủ dự án, cần pháp chế xác nhận | Mục D |
| 4 | Ai được xoá tay dữ liệu trên máy chủ (file web học code, lớp online; xoá cứng bản ghi đã xoá mềm và nhật ký trong QLĐT); có quy trình hoặc công cụ chính thức không? | Chủ dự án, vận hành | Mục C, D |
| 5 | Ngoài các kho trong code, dữ liệu cá nhân còn nằm ở đâu (bản sao lưu ngoài code, nhà cung cấp AI, Zalo, Google Drive, web tuyển sinh) và làm sao yêu cầu xoá ở đó? | Chủ dự án, vận hành, pháp chế | Mục C.4 |

