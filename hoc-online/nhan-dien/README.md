# Nhận diện màn hình — công cụ đánh giá ngoại tuyến (`nhan-dien`, Python)

**Không chạy lúc học.** Từ bản 6 (`hoc-online/docs/thiet-ke.md` mục 40–51) mọi mô hình giám sát AI chạy **trên trình duyệt học sinh**
(`src/CodeDream.HocOnline/wwwroot/nhan-dien/`, xem `../nhan-dien-web/README.md`); máy chủ trung tâm không chạy mô hình nào, không còn
sidecar (`may_chu.py` đã xoá, `codedream.py` không bật dịch vụ này nữa).

Thư mục này còn giữ để **đo và so** (mục 48):

- `phan_loai.py`: bản Python gốc của luật L0–L4 (`quyet_dinh`) + CLIP B/32 + RapidOCR. Bản JS chạy thật (`wwwroot/nhan-dien/quyet-dinh.mjs`)
  phải khớp từng ca với hàm này (`../nhan-dien-web/test/tao_mau_luat.py` sinh 600 ca → `node --test`).
- Cấu hình **dùng chung một file**: `src/CodeDream.HocOnline/wwwroot/nhan-dien/cau-hinh.json` (trình duyệt, máy chủ hoc-online, Python cùng đọc).
- `danh-gia/tao-mau.mjs` sinh bộ ảnh màn hình giả có nhãn; `danh-gia/danh_gia.py` đánh giá bản Python để so với đánh giá chuẩn trong Chrome
  thật (`node hoc-online/nhan-dien-web/danh-gia/chay.mjs`).
- `../nhan-dien-web/cong-cu/nhung_van_ban.py` (dùng venv này) tính vector câu mô tả cần mô hình chữ.
- Không gọi API AI bên ngoài; không ghi ảnh ra đĩa ngoài bộ mẫu giả; không log chữ đọc được.

## Cài (chỉ khi cần đánh giá bằng Python)

cwd = `hoc-online/nhan-dien`:

```bash
python3 -m venv .venv && .venv/bin/python -m pip install -r requirements.txt
.venv/bin/python -I tai_mo_hinh.py --mo-hinh mo-hinh [--clip b16]     # CLIP + OCR cho Python (≈ 625 MB, gitignore)
.venv/bin/python -I test_phan_loai.py -v                               # luật L0–L4, chuẩn hoá chữ (không cần mô hình)
```

| Tệp | Gì |
| --- | --- |
| `phan_loai.py` | CLIP + OCR + luật. `quyet_dinh(xs_clip, chu_ocr, cau_hinh)` là hàm thuần (thử không cần mô hình). Đọc `wwwroot/nhan-dien/cau-hinh.json`. |
| `tai_mo_hinh.py` | Tải + kiểm sha256 mô hình **cho Python** (idempotent, `mo-hinh/kiem-tra.json`), tính vector câu mô tả B/32 (`mo-hinh/nhung-van-ban.json`). Thư viện / mô hình cho trình duyệt (onnxruntime-web, MobileCLIP, MediaPipe) tải bằng `node hoc-online/nhan-dien-web/tai-mo-hinh.mjs`. Thiếu mạng → mã 2. |
| `test_phan_loai.py` | Thử luật L0–L4, chuẩn hoá chữ. |
| `danh-gia/` | Bộ ảnh giả có nhãn + đánh giá (bên dưới). |

Nguồn mô hình Python (ghim phiên bản + sha256 trong `tai_mo_hinh.py`): CLIP ViT-B/32 `Xenova/clip-vit-base-patch32` @`6b7c523`
(Hugging Face, 352 + 254 MB), OCR PP-OCRv4 (3 file `.onnx` lấy từ wheel PyPI `rapidocr_onnxruntime==1.4.4`).

## Cách phân loại (mục 25.3)

1. Ảnh → RGB, rộng > 1280 thì thu về 1280 (giải JPEG ở tỉ lệ nhỏ bằng `draft`; cạnh > 4096 px hoặc > 16 triệu điểm ảnh → 415, chặn
   ảnh "bom giải nén"). **CLIP**: ép vuông 224×224 (không cắt giữa), so với vector câu mô tả của 7 nhãn → `xacSuat` (softmax ×100).
   **OCR** (RapidOCR, đưa ảnh dạng BGR như mô hình PP-OCR cần) trên ảnh rộng ≤ 960: **từng dòng** được chuẩn hoá (chữ thường, bỏ dấu,
   bỏ khoảng trắng) để so từ khoá (OCR hay bỏ dấu tiếng Việt và dính chữ); không ghép cuối dòng này với đầu dòng sau.
2. Luật (theo thứ tự, ngưỡng trong `cau-hinh.json` → `nguong`):
   - **L0 giao diện trung tâm** (`giao-dien`): ≥ 2 chữ giao diện của một trang trung tâm (`giaoDien`) → nhãn đó, bất kể CLIP.
     Web học code: "Đề bài", "Bài nộp", "Đầu vào", "Mong đợi", "Robo trợ giảng"… (chữ thương hiệu CodeDream/DeepCode tính là 1 chữ)
     → `hoc-code`. Trang lớp online của học sinh: "Lớp có bật giám sát AI", "Giơ tay", "Rời lớp", "Gửi cả lớp"… → `tai-lieu`. Lý do: các chữ này
     nằm **trong** trang (không phải tiêu đề tab), và trang làm bài có khung chat Robo nên CLIP hay nhầm thành mạng xã hội.
     **Thật thà**: chữ của trang lớp online được thêm sau khi thấy 2 ảnh của bộ kiểm tra (`kt-lop-online*`); số đo khi bỏ luật này ở dưới.
     Thấy dù chỉ 1 chữ của trang lớp online thì bỏ L2 và nhãn chơi (nếu có) bị hạ dưới ngưỡng: tin nhắn của bạn trong khung chat lớp không
     làm học sinh bị báo.
   - **L1 thương hiệu** (`thuong-hieu`): có chữ CodeDream / DeepCode / Hỏi Robo, và CLIP không thấy chơi rõ (nhãn cao nhất không
     thuộc chơi, hoặc < `l1ChoiToiDa` 0,6) → `hoc-code`. (Tab "CodeDream" trên thanh tab khi đang chơi game ở tab khác vẫn là game.)
   - **L2 từ khoá chơi** (`tu-khoa`): có từ khoá game / video / mạng xã hội **và** CLIP đồng ý một phần (nhãn đó cao nhất, hoặc
     ≥ 0,15) **và** không có bằng chứng code mạnh (≥ 6 từ mã hoặc CLIP code ≥ 0,6). Độ tin cậy 0,9 **chỉ khi** nhãn CLIP cao nhất
     là một nhãn chơi; còn lại 0,5 (dưới ngưỡng cảnh báo 0,6): **từ khoá một mình không bao giờ đủ để báo**. Từ chung chung bị bỏ / thu hẹp
     (`lienquan` → `lienquanmobile`, `garenalienquan`; `steam` → `steampowered`; `threads` → `threadsnet`); "Nhập tin nhắn", "Đang hoạt
     động" (`tuKhoaYeu`) chỉ tính khi có thêm từ khoá mạng xã hội khác. Tab "YouTube" khi đang viết code, bài báo nói về Facebook,
     màn hình nền có biểu tượng Zalo / Roblox, "Bài viết liên quan": không thành cảnh báo.
   - **L3 code theo chữ** (`tu-ma`): ≥ 6 từ mã (`def`, `import`, `cout`…) và CLIP không thấy chơi → `code`.
   - **L4 CLIP** (`clip`): nhãn CLIP cao nhất; < 0,40 → `khac` (`clip-yeu`).
   - Nhãn do L0, L1, L3 (và L2 khi CLIP thấy chơi) quyết định có `doTinCay` ≥ 0,9.

## Đánh giá (`danh-gia/`, mục 31; bản 6: số chuẩn là của trình duyệt, `../nhan-dien-web/README.md`)

```bash
node danh-gia/tao-mau.mjs                    # dựng ~100 màn hình giả (HTML tại chỗ, Chrome hệ thống) → danh-gia/mau/{nhan}/*.jpg
.venv/bin/python -I danh-gia/danh_gia.py     # → bảng số + danh-gia/ket-qua/{thời điểm}.json   (--clip b16, --khong-ocr, --loi)
```

`tao-mau.mjs` không tải gì từ mạng (chặn mọi yêu cầu ra ngoài). Web học code: chỉ **đọc** trang không cần đăng nhập ở
`localhost:3100` (đăng nhập, quên mật khẩu) nếu đang chạy, còn `bai.html` / `phieu-luu.html` dựng từ file trong repo (CSS thật,
không chạy script, nội dung điền tĩnh). Mỗi ảnh 1280×720 hoặc 1920×1080 thu về rộng 960, có / không thanh tab trình duyệt,
thanh tác vụ Windows / macOS. Tên `bay-*` là **mẫu bẫy** (editor có chữ minecraft, web học code có tab YouTube / Facebook, bài báo
về Facebook, wiki về Minecraft…): nhãn đúng là học. Tên `kt-*` là **bộ kiểm tra**: viết sau khi đã chỉnh câu mô tả và luật trên các
mẫu còn lại, không chỉnh gì theo nó (số trên bộ này trung thực hơn).

### Kết quả (25/11/2026, đợt sửa thứ hai; Mac mini M4 16 GB, CPU, onnxruntime 1.32.0, 4 luồng; 113 ảnh: 83 phát triển + 30 kiểm tra)

"Cảnh báo chơi" = ảnh được gắn nhãn game / video / mạng xã hội với `doTinCay` ≥ 0,6 (`NguongChoi` của hoc-online), tức là ảnh có thể
góp vào cảnh báo. **Báo oan** = cảnh báo chơi trên ảnh thật ra là học / khác.

| Cấu hình | Đúng 7 nhãn | Đúng nhóm học/chơi/khác | Cảnh báo chơi: precision | recall | Báo oan |
| --- | --- | --- | --- | --- | --- |
| **B/32 + OCR (mặc định)**, cả bộ | 0,735 | 0,850 | **1,00** (23 ảnh) | 0,575 | **0** |
| — chỉ bộ phát triển (83) | 0,783 | 0,843 | 1,00 (18) | 0,600 | 0 |
| — chỉ bộ kiểm tra `kt-*` (30) | 0,600 | 0,867 | 1,00 (5) | **0,50** | 0 |
| B/32 + OCR, **bỏ** chữ giao diện trang lớp online (`--khong-l0-lop`), cả bộ | 0,699 | 0,832 | 1,00 (23) | 0,575 | 0 |
| — chỉ bộ kiểm tra `kt-*` (30) | 0,533 | 0,833 | 1,00 (5) | 0,50 | 0 |
| B/32 không OCR | 0,522 | 0,646 | 0,71 (28) | 0,50 | 8 |
| B/16 + OCR | 0,619 | 0,770 | 1,00 (19) | 0,475 | 0 |
| Đợt trước (102 ảnh, L2 cũ cho qua khi CLIP là `khac`, OCR sai thứ tự kênh) | 0,765 | 0,853 | 1,00 (27) | 0,675 | 0 |

Đợt sửa này (sau một lượt soát lỗi):
- **L2 cũ có đường báo oan mà bộ mẫu không thử**: một từ khoá (kể cả "liên quan", "STEAM", "Nhập tin nhắn") trên màn hình CLIP gọi là
  `khac` → nhãn chơi 0,9. Thêm 4 bẫy vào bộ phát triển (màn hình nền có biểu tượng Zalo / Roblox / Garena / Liên Quân, bài báo có
  "Bài viết liên quan", kết quả Google có "Tìm kiếm liên quan", trang khoá học STEAM) và 1 bẫy vào bộ kiểm tra (màn hình nền Mac có biểu
  tượng Minecraft / Roblox / Discord); cả 5 không thành cảnh báo. Cái giá: recall giảm (0,675 → 0,575): Facebook, Instagram, FPT Play
  vẫn đúng nhãn nhưng chỉ 0,5 vì CLIP không thấy chơi; Zalo, YouTube dạng lưới (CLIP gọi là `khac`) bị bỏ sót.
- **Trang lớp online** trước chỉ có trong bộ kiểm tra. Thêm 3 ảnh vào bộ phát triển (`lop-hoc-vien`, `lop-hoc-vien-hep`,
  `bay-lop-hoc-vien-chat-choi`) và 3 ảnh kiểm tra mới (`kt-lop-hoc-vien-chi-chat`: chỉ khung chat có "Liên Quân Mobile", "Messenger",
  "TikTok"; `kt-lop-hoc-vien-mot-chu`: nút không chữ; `kt-lop-hoc-vien-hep-toan`). Không báo oan, kể cả khi bỏ luật L0 của trang này.
  Bỏ L0 lớp online mà **không** có thay đổi L2 của đợt này thì `kt-bay-lop-online-chat` thành mạng xã hội 0,9 (precision kiểm tra 5/6, theo lượt soát lỗi).
  Luật hạ nhãn chơi khi có 1 chữ của trang lớp được thêm sau khi chạy bộ kiểm tra mới (không OCR thì `kt-lop-hoc-vien-mot-chu` là mạng
  xã hội 0,62); có OCR thì ảnh đó vốn đã không bị báo.
- OCR trước nhận ảnh RGB mà RapidOCR coi là BGR (10/102 ảnh ra từ khoá khác); từ khoá trước được so trên mọi dòng nối liền (ghép được
  "steam" từ "…ms" + "Team…"). Đã sửa cả hai.

Precision từng nhãn chơi (B/32 + OCR, cả bộ, ảnh vượt ngưỡng 0,6): game 0,92 (12/13; 1 khung phim hoạt hình bị gọi là game — vẫn là
"chơi"), video 1,00 (5/5), mạng xã hội 1,00 (5/5) — **đạt mục tiêu ≥ 0,90**. Không ảnh học / tài liệu / web học code / khác nào thành
nhãn chơi vượt ngưỡng.

Ma trận nhầm lẫn (B/32 + OCR, hàng = đúng, cột = AI):

| | code | hoc-code | tai-lieu | game | video | mxh | khac |
| --- | --- | --- | --- | --- | --- | --- | --- |
| code (19) | 15 | 1 | 2 | 0 | 0 | 0 | 1 |
| hoc-code (16) | 0 | 16 | 0 | 0 | 0 | 0 | 0 |
| tai-lieu (25) | 4 | 4 | 15 | 0 | 0 | 2 | 0 |
| game (16) | 1 | 3 | 0 | 12 | 0 | 0 | 0 |
| video (12) | 1 | 1 | 1 | 2 | 6 | 0 | 1 |
| mang-xa-hoi (12) | 1 | 0 | 0 | 0 | 0 | 8 | 3 |
| khac (13) | 2 | 0 | 0 | 0 | 0 | 0 | 11 |

(2 ảnh tài liệu thành mạng xã hội là `hop-video` 0,40 và `lop-hoc-vien-hep` 0,48: dưới ngưỡng, không báo.)

Độ trễ mỗi ảnh (B/32 + OCR): CLIP trung vị 15 ms; OCR trung vị 345 ms, p95 683 ms; tổng trung vị 363 ms, p95 702 ms.
Không OCR: 18 ms. Máy chủ (1 bộ OCR, 2 yêu cầu song song): ≈ 2 ảnh/s — lớp 30 học sinh × 1 ảnh / 30 s = 1 ảnh/s.

Đọc số này thế nào (thật thà):
- Bộ ảnh là **màn hình giả** dựng bằng HTML / canvas, không phải màn hình học sinh thật; ít mẫu (12–25 mỗi nhãn). Số thật sẽ khác.
  Giai đoạn 2 dùng ảnh người dạy bấm Đúng / Sai (`du-lieu/nhan-dien/nhan/`) để đo lại và huấn luyện.
- Câu mô tả và luật đã chỉnh trên bộ phát triển, nên số của bộ đó lạc quan; luật L0 của trang lớp online rút ra từ bộ kiểm tra (xem trên).
  Bộ kiểm tra 30 ảnh: không báo oan nhưng **recall chỉ 0,5** (bỏ sót video có phụ đề → game dưới ngưỡng, Twitch → code, Twitter /
  WhatsApp → khác).
- Hệ thống ưu tiên **không báo oan**: CLIP một mình (không OCR) báo oan 8/28; chữ OCR (từ khoá + chữ giao diện) là thứ chặn báo oan,
  và từ khoá chỉ xác nhận khi CLIP cũng thấy chơi. Yếu nhất: trang mạng xã hội / video ít chữ đặc trưng, trang tài liệu (hay bị gọi là
  code / web học code — vẫn là "học"). Trò chơi trên trình duyệt ít hình (cờ vua, xếp hình) dễ bị gọi là web học code (bỏ sót, không báo oan).

Thử tay với lớp thật (học sinh mở game / YouTube toàn màn hình ~1 phút) **chưa làm**; bản 6 làm trên trình duyệt (mục 50).

## Thử

```bash
python3 -I test_phan_loai.py -v                       # luật L0–L4 + chuẩn hoá chữ (không cần mô hình)
node --test ../nhan-dien-web/test/*.test.mjs          # bản JS chạy thật khớp Python (600 ca) + phần trình duyệt
```
