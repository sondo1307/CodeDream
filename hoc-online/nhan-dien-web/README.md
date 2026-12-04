# Phân loại màn hình chạy trên trình duyệt học sinh (`nhan-dien-web`)

Giám sát AI giai đoạn 2: **mọi mô hình chạy trên máy học sinh** (Chrome / Edge; Firefox / Safari xem dưới), máy chủ trung tâm **không chạy
mô hình nào** (không còn sidecar Python lúc chạy) — chỉ nhận kết quả gọn, hợp nhất và ghi sổ như mục 27 của `docs/thiet-ke.md`.
Ảnh màn hình không rời máy học sinh, trừ **một JPEG bằng chứng** gửi về máy chủ hoc-online của trung tâm khi ảnh đó có thể góp vào cảnh báo.
Không gọi API AI bên ngoài. Hợp đồng: `docs/thiet-ke.md` **bản 6** (mục 40–51). Mã chạy thật nằm ở `src/CodeDream.HocOnline/wwwroot/nhan-dien/`
(mô-đun dùng chung trình duyệt + `node --test`, hai Worker) và `wwwroot/giam-sat-ai.js` (điều phối); thư mục này còn script tải,
đánh giá, công cụ tính vector câu mô tả và phép thử.
Ảnh bằng chứng (bản 6, mục 44): chỉ gửi khi máy chủ **đã tạo cảnh báo và xin ảnh** (`canAnh: true`), đúng khung của mẫu đó, một lần.

## Chọn gì (kết luận spike, 25/11/2026)

| | Chọn |
| --- | --- |
| Mô hình ảnh | **MobileCLIP-S0, bản fp16** (`Xenova/mobileclip_s0@757d59c`, `onnx/vision_model_fp16.onnx`, 22,9 MB) — zero-shot với vector câu mô tả **tính sẵn** (`wwwroot/nhan-dien/nhung-mobileclip-s0.json`, 37 KB; học sinh không tải mô hình chữ) |
| OCR | PP-OCRv4 mobile det + rec (đúng hai file sidecar Python dùng, 4,7 + 10,9 MB), bản JS rút gọn của RapidOCR (`wwwroot/nhan-dien/ocr.mjs`), ảnh det cạnh nhỏ **544** (sidecar: 736) |
| Khi nào OCR | **Chỉ khi nhãn cao nhất của mô hình ảnh là nhãn chơi** (`ocr: 'khi-choi'`). Cho **cùng tập cảnh báo** với "luôn OCR" (chứng minh trong `phan-loai-web.mjs`, đo lại: trùng) |
| Luật | L0–L4 y hệt bản Python (`wwwroot/nhan-dien/quyet-dinh.mjs`, khớp 600 ca sinh từ hàm Python) và cùng `wwwroot/nhan-dien/cau-hinh.json` (bản chuẩn duy nhất) |
| Thư viện | `onnxruntime-web@1.31.1` (npm, 26/10/2026), **wasm một luồng** (không cần cross-origin isolation), chạy trong Worker |
| Tải một lần (cache lâu dưới `/lib/`) | màn hình: 22,9 + 4,7 + 10,9 MB mô hình + `ort-wasm-simd-threaded.wasm` 14,8 MB (brotli sẵn 2,4 MB) + JS; camera: MediaPipe wasm 14,6 MB (brotli ≈ 2,8 MB) + mô hình 0,2–8,6 MB ⇒ **≈ 45–50 MB** lần đầu |
| Máy yếu | `wwwroot/nhan-dien/bac-may.mjs`: bậc `day-du` (10 s, một Worker cả buổi) → `nhe` (30 s, Worker mới mỗi mẫu rồi `terminate()`) → `tat` + báo người dạy lý do. Camera: `bac-cam.mjs` (`day-du` / `nhe` / `toi-thieu` / tắt) |

Kết quả trên bộ đánh giá (113 ảnh, chạy **trong Chrome thật**, `danh-gia/chay.mjs`): cảnh báo chơi **precision 1,00 (0 báo oan, kể cả
mọi mẫu bẫy) · recall 0,675** (sidecar B/32 fp32: 1,00 · 0,575); bộ kiểm tra `kt-*`: 1,00 · 0,50 (sidecar 1,00 · 0,50).
**Đo lại theo đúng đường ảnh của trang học sinh** (25/11/2026, bản 6.1): mẫu nay chụp ở độ phân giải thật (1280×720 / 1920×1080, JPEG q95) và
`trang.html` thu về 960 bằng `createImageBitmap(…, {resizeQuality: 'medium'})` như `giam-sat-ai.js` (trước đây mẫu vẽ thẳng ở 960, chữ được
hinting ở cỡ nhỏ — dễ đọc hơn thực tế). Kết quả: **precision 1,00 (0 báo oan) · recall 0,625**; phát triển 1,00 · 0,70; `kt-*` 1,00 · 0,40;
recall game / video / MXH 0,81 / 0,42 / 0,58. `thuNho=high` cho đúng cùng số. Độ trễ: 1× ảnh 135 ms, có OCR p95 1,2 s; 6× ảnh 839 ms,
p95 (có OCR) 6,1 s; nạp (chỉ tạo phiên) 0,35 s ở 1×, 1,7 s ở 6×; RSS renderer đỉnh 712 MB (1×).
Một ảnh trên M4 tiết lưu CPU 6× (≈ laptop Celeron / i3 cũ): **0,86 s** khi không cần OCR, **7,5 s** (p95 10,4 s) khi có OCR.

## Số đo

Máy: Mac mini M4 16 GB, Chrome 158 không giao diện, onnxruntime-web 1.31.1 wasm **1 luồng** trên luồng chính (để
`Emulation.setCPUThrottlingRate` có tác dụng), ảnh 960 px. Độ chính xác đo ở 1× trên cả 113 ảnh; độ trễ 4× / 6× trên 14 ảnh chia đều
các nhãn. RSS = tiến trình renderer (trang trống: 116 MB sau nạp, 200 MB đỉnh). "Cảnh báo chơi" như `danh_gia.py`: nhãn chơi với
`doTinCay ≥ 0,6`; báo oan = cảnh báo trên ảnh thật ra là học / khác.

### Độ chính xác (113 ảnh = 83 phát triển + 30 kiểm tra `kt-*`)

| Cấu hình (trình duyệt trừ dòng có *) | Tải | Cảnh báo: precision | recall | báo oan | recall game / video / MXH | `kt-*` prec · recall | Đúng 7 nhãn |
| --- | --- | --- | --- | --- | --- | --- | --- |
| *Sidecar hiện tại: B/32 fp32 + RapidOCR (Python) | — | 1,00 | 0,575 | 0 | — | 1,00 · 0,50 | 0,735 |
| **S0 fp16 + OCR v4 det 544, OCR khi chơi (chọn)** | 38,5 MB | **1,00** | **0,675** | **0** | 0,81 / 0,50 / 0,67 | 1,00 · 0,50 | 0,628 |
| S0 fp16 + OCR v4 det 544, luôn OCR | 38,5 MB | 1,00 | 0,675 | 0 | 0,81 / 0,50 / 0,67 | 1,00 · 0,50 | 0,717 |
| S0 fp16 + OCR v4 det 736 (như sidecar) | 38,5 MB | 1,00 | 0,675 | 0 | 0,81 / 0,50 / 0,67 | 1,00 · 0,50 | 0,708 |
| S0 fp16 + OCR tiếng Anh v3 (det 2,4 + rec 9,0 MB) det 544 | 34,3 MB | 1,00 | 0,675 | 0 | 0,81 / 0,50 / 0,67 | 1,00 · 0,50 | 0,708 |
| S0 fp16 + det v4 + rec tiếng Anh v3, det 544 | 36,6 MB | 1,00 | 0,675 | 0 | như trên | 1,00 · 0,50 | 0,699 |
| S0 fp16, không OCR | 22,9 MB | 0,92 | 0,575 | **2** (trang đăng nhập web học code) | 0,81 / 0,33 / 0,50 | 1,00 · 0,40 | 0,549 |
| S0 fp32 (45,5 MB) — kết quả trùng fp16 | 45,6 MB | = fp16 | | | | | |
| S0 q4 (36,7 MB) + OCR v4 | 52,3 MB | 1,00 | 0,575 | 0 | 0,81 / 0,33 / 0,50 | 1,00 · 0,30 | 0,717 |
| *S0 int8 (`_quantized`, 11,8 MB) + OCR — **hỏng** (top-1 0,12) | — | 0,51 | 0,45 | 17 | | | 0,345 |
| *S1 fp32 (86 MB) + OCR | — | 0,93 | 0,625 | 2 | | | 0,708 |
| *S1 int8 (22,4 MB) + OCR — hỏng | — | 0,53 | 0,675 | 24 | | | 0,336 |
| B/32 int8 (89 MB) + OCR v4 | 104,8 MB | 1,00 | 0,525 | 0 | 0,75 / 0,33 / 0,42 | 1,00 · 0,50 | 0,735 |
| B/32 q4 (63,6 MB) + OCR v4 | 79,3 MB | 1,00 | 0,65 | 0 | 0,81 / 0,67 / 0,42 | 1,00 · 0,60 | 0,664 |
| TinyCLIP-ViT-8M/16 int8 (24,3 MB, gồm cả mô hình chữ) + OCR v4 | 39,9 MB | 1,00 | 0,225 | 0 | 0,44 / 0,17 / 0 | 1,00 · 0,20 | 0,496 |
| Chỉ OCR v4, luật thường (không có xác suất ảnh) | 15,6 MB | — (0 cảnh báo) | 0 | 0 | | | 0,540 |
| *Chỉ OCR, cho từ khoá một mình đủ báo (0,9) | — | **0,70** | 0,525 | **9** (mọi mẫu bẫy) | | 0,67 · 0,40 | |

(Precision từng nhãn chơi của bản chọn: game 0,80 · video 1,00 · MXH 0,80 — "sai" ở đây là báo đúng là chơi nhưng nhầm loại, ví dụ
game ↔ mạng xã hội, không phải báo oan.) Mọi số * đo bằng Python (`onnxruntime` 1.32, cùng tiền xử lý); số Python của S0 fp16 + RapidOCR
trùng số trình duyệt (1,00 · 0,675), tức bản JS của OCR + luật cho cùng cảnh báo với sidecar.

### Độ trễ, nạp, bộ nhớ (một ảnh = giải JPEG + mô hình ảnh + OCR; trung vị / p95, ms)

| Cấu hình | 1× | 4× | 6× | Nạp (6×) | RSS renderer sau nạp / đỉnh |
| --- | --- | --- | --- | --- | --- |
| **S0 fp16 (không OCR)** | 139 / 144 | 572 / 579 | **857 / 874** | 1,1 s | 406 / 527 MB |
| **S0 fp16 + OCR v4 det 544** (ảnh nghi chơi) | 1 204 / 1 660 (det 162 + rec 902) | 5 024 / 6 862 | **7 499 / 10 378** | 1,7 s | 449 / 689 MB |
| OCR v4 det 736 (như sidecar) | 1 264 / 2 052 | 5 243 / 8 493 | 7 879 / 12 781 | 1,3 s | 365 / 672 MB |
| S0 fp32 | 136 / 138 | 563 / 571 | 845 / 851 | 1,0 s | 408 / 468 MB |
| B/32 int8 | 184 / 185 | 759 / 764 | 1 140 / 1 145 | 1,2 s | 550 / 607 MB |
| TinyCLIP-8M int8 | 86 / 88 | 353 / 358 | 530 / 541 | 1,1 s | 374 / 513 MB |
| Bản chọn, cả bộ 113 ảnh (OCR ở 36 % ảnh) | 139 / 1 304 | | | | 496 / 726 MB |
| S0 fp16 + OCR, **4 luồng** (cần COOP/COEP) | 483 / 661 | | 2 859 / 4 098 | | 465 / 642 MB |
| S0 fp16 + OCR, **WebGPU** (M4) | 335 / 691 (ảnh 11, OCR 319) | | | 0,8 s (1×) | 687 / 755 MB |

- OCR chiếm gần hết thời gian, trong đó **rec** (đọc từng hộp chữ) ≈ 85 %; det 544 thay 736 nhanh hơn ~45 % mà không mất cảnh báo nào.
  OCR tiếng Anh (bảng 97 ký tự thay 6 623) **không** nhanh hơn rõ (rec phụ thuộc số hộp chữ, không phải cỡ bảng chữ).
- Ở bộ đánh giá ~35 % ảnh là chơi nên OCR chạy ở 36 % ảnh; trong lớp thật đa số học sinh đang học → OCR hiếm. Tính trên một nhân CPU
  của laptop yếu (≈ M4@6×), chu kỳ 30 s: học sinh đang học ≈ 0,86 s / 30 s ≈ **3 %**; học sinh đang chơi (OCR mỗi ảnh) ≈ 7,5 s / 30 s ≈ 25 %
  (chỉ trong lúc chơi; bậc `nhe` 60 s thì ~12 %).
- RSS: mô hình ảnh + onnxruntime ≈ +300 MB so với trang trống, OCR đỉnh thêm ≈ +250 MB. `graphOptimizationLevel: 'basic'` bớt ~50 MB lúc nạp;
  `enableMemPattern: false` không đổi. Bộ nhớ wasm không trả lại được trong một Worker ⇒ bậc `nhe` mở OCR trong **Worker riêng** và
  `terminate()` ngay sau lần đọc (trả lại bộ nhớ).
- Nhiều luồng (cần `Cross-Origin-Opener-Policy: same-origin` + `Cross-Origin-Embedder-Policy: require-corp`): nhanh hơn 2,6× theo đồng hồ
  nhưng **tổng công CPU như cũ** và chiếm nhiều nhân cùng lúc khi học sinh đang gọi video. Trang lớp online chỉ nạp tài nguyên cùng gốc
  (livekit-client trong `/lib/`, WebSocket / WebRTC tới LiveKit không bị COEP chặn) nên **bật được** về kỹ thuật, nhưng **không nên**:
  việc nền nên nhẹ, không cần nhanh. Giữ 1 luồng.
- WebGPU (tuỳ chọn): kết quả trùng wasm (1,00 · 0,675), nhanh ~4× trên M4. Trên laptop yếu GPU tích hợp còn phải mã hoá video LiveKit,
  driver Windows hay bị Chrome chặn, lần đầu biên dịch shader lâu (MediaPipe: 3,5 s). Cần `ort.webgpu.min.mjs` + wasm asyncify 28,7 MB nữa.
  Đề xuất: **tắt** ở giai đoạn 2; nếu bật sau thì chỉ cho mô hình ảnh và phải tạo phiên lần lượt (EP WebGPU không cho tạo hai phiên cùng lúc).

### Vì sao không phải mô hình khác

- **MobileCLIP-S0 phẳng ~0,17 ở spike giai đoạn 1** vì **đệm câu mô tả bằng `<|endoftext|>` (49407)**: bộ mã hoá chữ của S0 trộn token bằng tích
  chập (không có mặt nạ nhân quả), phải đệm bằng **0** như open_clip (cos giữa các câu từ 0,99 xuống 0,70–0,77). Tiền xử lý đúng: ép vuông 256×256,
  bilinear, chỉ chia 255 (**không** mean/std); nhiệt độ 100 như CLIP. Sau khi sửa: top-1 0,54 (B/32 0,51), recall cảnh báo cao nhất bảng.
- Bản int8 `_quantized` của MobileCLIP (S0 và S1) hỏng (lượng tử hoá động các lớp tích chập) → nhỏ nhất (11,8 MB) nhưng không dùng được.
  Bản fp16 chạy trên wasm CPU (onnxruntime tự đổi sang fp32), kết quả trùng fp32, tải bằng nửa.
- TinyCLIP-8M nhanh nhất (0,53 s ở 6×) nhưng recall 0,225; B/32 int8 nặng gấp 4 lần tải và recall thấp hơn; B/32 q4 gần bằng S0 nhưng 64 MB,
  chậm 2×. SigLIP / SigLIP2 chỉ có bản base (> 90 MB), không nhẹ hơn. Các repo ONNX khác (MobileCLIP2 của người lạ) không thuộc nguồn tin cậy.
- **Chỉ OCR** không thay được mô hình ảnh: luật thường thì không bao giờ cảnh báo (L2 cần mô hình ảnh đồng ý); cho từ khoá một mình đủ báo
  thì báo oan **9** ảnh (precision 0,70: tab YouTube khi viết code, bài báo về Facebook, màn hình nền có biểu tượng Roblox…).
- **Chỉ mô hình ảnh** báo oan 2 ảnh (trang đăng nhập web học code bị coi là mạng xã hội) → OCR vẫn cần làm bước xác nhận (L0 / L1 sửa được).

## Bậc theo sức máy (`wwwroot/nhan-dien/bac-may.mjs`; bản 6 mục 41.3 là hợp đồng)

1. Trước khi tải: `kiemTraHoTro()` — WebAssembly SIMD (onnxruntime-web 1.31 chỉ có bản SIMD: Chrome / Edge ≥ 91, Firefox ≥ 89, Safari ≥ 16.4),
   `Worker`, `OffscreenCanvas` (Safari ≥ 16.4, Firefox ≥ 105). Thiếu → `tat`, lý do `khong-ho-tro`. `navigator.deviceMemory` (chỉ Chrome / Edge)
   ≤ 1 GB → `tat` (`may-yeu`); ≤ 2 GB → bắt đầu ở `nhe`.
2. `day-du`: mỗi 30 s mô hình ảnh; OCR khi nghi chơi, cùng Worker.
3. Hạ xuống `nhe` (60 s, tạo Worker cho mỗi mẫu, `terminate()` sau mẫu) khi `qualityLimitationReason === 'cpu'` của track gửi liên tục
   ≥ 30 s, hoặc trung vị 3 lần gần nhất (bỏ lần đầu) của mô hình ảnh > **1,5 s** hoặc
   OCR > **12 s** (≈ 1,8 × M4@6×).
4. `tat` + báo `may-yeu` khi mô hình ảnh > **3,5 s** hoặc OCR > **25 s** (≈ 4 × M4@6×), một lần > 45 s, tạo phiên > 60 s, hay lỗi 3 lần liên tiếp.
   Chỉ hạ, không nâng lại trong một lượt vào lớp. Người dạy thấy "Máy yếu — tắt AI màn hình". Lý do tắt khác: `khong-ho-tro`,
   `thieu-thu-vien` (tải `/lib` 404), `loi` (Worker hỏng). Khi tắt vẫn gửi mẫu `bac: "tat"` mỗi `chuKyNheGiay`; máy chủ không báo `tab-an` cho học sinh đó.
5. Mọi ngưỡng ms nhân với `heSoMayYeu` (`GET /ai/cau-hinh`; mặc định 1, e2e 10). Thời gian quan sát (30 s CPU) là giờ thật.
- Bậc `nhe` làm cảnh báo `man-hinh-choi` (2 ảnh liên tiếp) đến chậm hơn (~2 phút); mẫu mang `chuKyGiay` của chính nó (máy chủ xét
  "còn hiệu lực ≤ 2 × chuKyGiay").
- Lần đầu vào lớp: chờ ngẫu nhiên 0–min(30 s, `chuKyManHinhGiay`) rồi mới tải (cả lớp không cùng tải), trong lúc đó gửi `bac: "tat", lyDo: "dang-tai"`.

## Firefox / Safari

Chưa đo được ở đây (máy chỉ có Chrome; Playwright chưa cài Firefox / WebKit). Theo tài liệu: onnxruntime-web wasm chạy trên cả hai (cần SIMD);
`getDisplayMedia` có trên cả hai; `ImageCapture.grabFrame` **không có** → chụp khung bằng `<video>` + canvas (đường dự phòng đã có trong
`giam-sat-ai.js`); `performance.memory`, `navigator.deviceMemory` không có (bỏ qua, dựa vào đo thời gian). WebGPU: Safari 26 có, Firefox
chỉ Windows — không dùng. Máy không đủ → `tat` với lý do rõ, lớp học vẫn chạy bình thường.

## Tệp

Mô-đun chạy thật (`src/CodeDream.HocOnline/wwwroot/nhan-dien/`, trong git, máy chủ phục vụ `no-cache`):

| Tệp | Gì |
| --- | --- |
| `quyet-dinh.mjs` | Luật L0–L4 (bản JS của `quyet_dinh`), chuẩn hoá chữ, đếm từ mã (`\b` theo unicode như Python), softmax zero-shot, `quyetDinhChiOcr`. |
| `tien-xu-ly.mjs` | Đổi cỡ kiểu Pillow (bicubic / bilinear, khử răng cưa, lệch ≤ 1 mức xám), kiểu `cv2.resize` cho OCR, tensor NCHW "ép vuông". JS thuần, không canvas. |
| `ocr.mjs` | PP-OCR det (DBNet: nhị phân 0,3, giãn 2×2, vùng liên thông → hộp ngang, nở 1,6) + rec (cao 48, lô 6, CTC tham lam, bỏ dòng điểm < 0,5); bảng chữ đọc từ metadata `.onnx`. Không xoay chữ dọc. |
| `phan-loai-web.mjs` | `BoPhanLoaiWeb.tao(ort, {...})` → `phanLoai(ImageData, {ocr: 'khi-choi'})`; `ketQuaGui()` rút về đúng trường gửi máy chủ (không chữ OCR, `tuKhoa` ≤ 5 thuộc danh sách). Bảng `MO_HINH_ANH` (các ứng viên chỉ để đánh giá). |
| `bac-may.mjs` | `kiemTraHoTro()`, `TheoDoiMay` (bậc màn hình), `DemCpu`. |
| `bac-cam.mjs` | `ChinhSachCam`: bậc camera (phần cứng + đo BlazeFace, ngân sách 4 % một lõi, nâng / hạ, `thieu`). |
| `tu-the-dau.mjs` | `gocDau` (pitch **dương khi cúi**), `gocBlaze`, `MocChuan` (trung vị 60 s đầu), `coTuThe`. |
| `worker-man-hinh.mjs` | Module Worker: onnxruntime-web 1 luồng + `phan-loai-web.mjs`; giữ khung của mẫu tới khi trang xin JPEG / bỏ. Chữ OCR không ra khỏi Worker. |
| `worker-cam.js` | Classic Worker (MediaPipe cần `importScripts`): BlazeFace / FaceLandmarker / EfficientDet theo bậc; chỉ trả cờ / số. |
| `cau-hinh.json` | Câu mô tả, từ khoá, chữ giao diện, ngưỡng luật — bản chuẩn duy nhất (trình duyệt, máy chủ, Python cùng đọc). |
| `nhung-mobileclip-s0.json` | Vector câu mô tả tính sẵn của MobileCLIP-S0 (`moHinh`, `bam` = sha256 câu mô tả + mô hình, `nhan`). |

Thư mục này (`hoc-online/nhan-dien-web/`):

| Tệp | Gì |
| --- | --- |
| `tai-mo-hinh.mjs` | **Script tải duy nhất** cho trình duyệt (mục 42): `onnxruntime-web-1.31.1` (npm, kiểm integrity), `mo-hinh-man-hinh-1` (S0 fp16, OCR v4 det/rec từ HF `SWHL/RapidOCR@1cfba2e`), `mediapipe-tasks-vision-1.2.2` (npm + `face_landmarker.task`, `efficientdet_lite0.tflite`, `blaze_face_short_range.tflite` từ storage.googleapis.com, sha256). Ghi `kiem-tra.json`, `.gitignore` (`*`) mỗi thư mục, bản nén sẵn `.br` (q11) / `.gz` (-9) cho `.wasm/.mjs/.js`. `--thu` thêm ứng viên spike vào `mo-hinh-thu/`; `--webgpu` thêm wasm WebGPU (chỉ đánh giá). Idempotent, lỗi → mã 2. |
| `nhung/*.json` | Vector câu mô tả các mô hình **thử** (B/32, S1, TinyCLIP); có trong git. |
| `cong-cu/nhung_van_ban.py` | Tính lại vector sau khi sửa `cauMoTa` (S0 ghi thẳng `wwwroot/nhan-dien/nhung-mobileclip-s0.json`; cần `--thu` để có mô hình chữ; venv của `nhan-dien`). |
| `danh-gia/chay.mjs`, `trang.html`, `chi-so.mjs` | Đánh giá chuẩn trong Chrome thật có tiết lưu CPU, import mô-đun từ `wwwroot/nhan-dien/` (mục "Chạy"). |
| `test/` | `node --test hoc-online/nhan-dien-web/test/*.test.mjs` — luật (600 ca sinh từ Python), đổi cỡ (so Pillow), OCR phụ trợ, bậc màn hình, bậc camera, tư thế đầu (dấu pitch), `bam` vector câu mô tả, trường gửi máy chủ; `thiet-bi` (camera / micro của người dạy, mục 54 thiet-ke.md); `video-xa` (nhận / gắn cam người khác, mục 55); `bat-buoc-thiet-bi` (học sinh tắt cam / màn hình bắt buộc, mục 56; điện thoại / máy tính bảng, mục 58). |

## Chạy

```bash
node hoc-online/nhan-dien-web/tai-mo-hinh.mjs [--thu] [--webgpu]
node --test hoc-online/nhan-dien-web/test/*.test.mjs
# cần mẫu: node hoc-online/nhan-dien/danh-gia/tao-mau.mjs
node hoc-online/nhan-dien-web/danh-gia/chay.mjs --cau-hinh 'anh=mobileclip-s0-fp16 ocr=v4 det=544 ocrKhi=choi' --tiet-luu 1
node hoc-online/nhan-dien-web/danh-gia/chay.mjs --chi-tre --tiet-luu 1,4,6 --so-mau-tre 14 --cau-hinh 'anh=mobileclip-s0-fp16 ocr=v4 det=544'
#   thêm: webgpu=1, luong=4 (với --coi), toiUu=basic, ocr=en-v3, anh=- (chỉ OCR), ocr=- (chỉ ảnh). Kết quả: danh-gia/ket-qua/*.json (gitignore)
# sinh lại dữ liệu thử (cwd hoc-online/nhan-dien): .venv/bin/python -I ../nhan-dien-web/test/tao_mau_luat.py ; …/tao_mau_doi_co.py
```

## Đã dựng (bản 6)

Phần này đã nối vào trang học sinh theo `docs/thiet-ke.md` mục 41–44: Worker màn hình / camera, mẫu JSON `POST /ai/man-hinh` (nhãn + số),
ảnh bằng chứng chỉ khi máy chủ trả `canAnh: true`, chữ `#bao-ai` / `#dai-ai` / `#cham-ai` mới. Máy chủ phục vụ bản nén sẵn và `.onnx`,
`codedream.py cai` gọi `tai-mo-hinh.mjs`, không còn sidecar lúc chạy.
