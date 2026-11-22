# Robo phiêu lưu

Học sinh viết code điều khiển Robo trên bản đồ ô vuông, kiểu CodeCombat. Như trang bài code, em chọn ngôn ngữ ngay trên trang chơi: **Python, C++, C, Java, JavaScript, C#, Go** (mỗi màn chơi được bằng mọi ngôn ngữ; MySQL không điều khiển Robo được nên không có). Màn game được chèn vào danh sách bài của khoá **Toán và Python**: cứ khoảng 7–10 bài code lại có một màn game. Màn game **khoá** cho tới khi học sinh làm đúng hết các bài phía trên trong chương, để các em không chơi quá mức. Một chỗ có thể có nhiều màn liên tiếp: màn sau mở khi qua màn trước.

| File | Làm gì |
| --- | --- |
| `luat_choi.py` | Luật chơi. Cùng một file chạy trong trình duyệt (Pyodide, `wwwroot/phieu-luu-worker.js`) và trên máy chủ (`python3 -I luat_choi.py`, yêu cầu JSON qua stdin; khi Nộp, máy chủ chạy lại trong hộp cách ly để ghi tiến độ) |
| `man/*.json` | Mỗi màn một file. Trình duyệt nhận mọi thứ trừ `loiGiaiMau` |
| `kiem_man.py` | Kiểm màn: `python3 PhieuLuu/kiem_man.py [file…]` (chạy trong `src/CodeDream.HocCode`); `--ngon-ngu cpp,java` chỉ kiểm phần các ngôn ngữ đó |
| `chay_thu.py` | Chạy/chấm thử code một ngôn ngữ trên máy này: `python3 PhieuLuu/chay_thu.py cpp PhieuLuu/man/a1-2.json bai.cpp` |
| `thu-vien/` | Thư viện `robo` của từng ngôn ngữ (`robo.h`, `robo_c.h`, `Robo.java`, `robo.js`, `Robo.cs`, `robo.go`), `ngon-ngu.json` (lệnh biên dịch, chạy, thời gian), `huong-dan/<ngôn ngữ>.json` (khung code, ví dụ lệnh, cách đọc bảng cho trang chơi) |
| `../Data/phieu-luu.json` | Lộ trình của thương hiệu: chương nào, sau bài nào, chèn màn nào (DeepCode chưa có, nên học sinh DeepCode chưa thấy game) |
| `LoTrinhPhieuLuu.cs` | Tính màn nào khoá, mở, đã xong cho từng học sinh |
| `TienDoPhieuLuuStore.cs` | Ghi sao từng màn của từng tài khoản (`du-lieu/phieu-luu/<userId>.json`) |
| `PhieuLuuEndpoints.cs` | `/api/phieu-luu/man`, `/man/{id}` (khoá thì 403), `/nop` (chấm lại ở máy chủ, ghi sao), `/luat-choi.py` |
| `wwwroot/phieu-luu.html`, `.js`, `.css` | Trang chơi. Trang chủ (`index.html`) chèn dòng game vào bảng bài của chương |

## Nhiều ngôn ngữ

- **Python** chạy ngay trên trình duyệt (Pyodide) khi bấm Chạy. **Ngôn ngữ khác**: cả Chạy và Nộp đều do máy chủ biên dịch code cùng thư viện `robo` (theo `thu-vien/ngon-ngu.json`) rồi chạy trong hộp cách ly, nên mỗi lần chờ vài giây (C# lâu nhất vì `dotnet build`).
- Thư viện chỉ chuyển lệnh: mỗi `robo.*` gửi một dòng JSON `{"goi", "doi", "dong"}` qua ống dẫn số `$ROBO_RA`, đọc trả lời từ `$ROBO_VAO` (`{"tra": …}` hoặc `{"dung": true}`: Robo đã dừng, chương trình thoát). Luật chơi (`luat_choi.py`, cùng file với Python) chạy chương trình làm tiến trình con, giữ bản đồ, quyết thắng thua.
- Khoá cú pháp và sao Gọn của ngôn ngữ khác do `phan_tich()` trong `luat_choi.py` (tách từ, bỏ chú thích và chuỗi): `if`, `switch`, `&&`, `||`, `? :` tính là if; `for`, `foreach` và hàm lặp (`forEach`, `map`, `for_each`…) là for; `while`, `do`, `goto` là while; hàm tự viết ngoài `main`, lambda là def. Đếm câu lệnh như Python: `#include`, `import`, `class Main`, `main()`, `return 0;`, dòng tạo `robo` không tính.
- Phần riêng từng ngôn ngữ của màn nằm trong `"theoNgonNgu": {"cpp": {"codeMau", "loiGiaiMau", "goiY", "moTa"?, "gon"}, …}`. `gon` = số câu lệnh lời giải mẫu của ngôn ngữ đó (mỗi ngôn ngữ một ngưỡng). `moTa` chỉ có khi mô tả Python có đoạn code riêng của Python. Màn chưa có phần của một ngôn ngữ thì vẫn chơi được bằng khung code trống, ngưỡng Gọn lấy theo Python.

## Khoá màn

Màn ở chỗ `{ "sau": "<id bài>", "man": [...] }` của chương C **mở** khi:

1. học sinh đã làm đúng (AC) mọi bài của chương C từ đầu tới bài `sau`, và
2. đã qua (sao "Qua màn") mọi màn game đứng trước nó trong chương C, kể cả màn trước trong cùng chỗ.

Thầy cô, quản trị thấy mọi màn. Màn không nằm trong lộ trình thì chỉ thầy cô thấy. Chương học sinh chưa được học (quyền khoá học từ QLĐT) thì không hiện game.

## Ô bản đồ và lệnh

| Ô | Nghĩa |
| --- | --- |
| `#` | tường |
| `.` | nền |
| `R` | Robo lúc đầu |
| `C` | cờ |
| `*` | đá quý |
| `^` | bẫy (giẫm vào là thua) |
| `B` | bảng số: giá trị ở `"bang": {"hàng,cột": giá trị}` của bản đồ (số hoặc chuỗi) |
| `D` | cửa khoá: mã ở `"maCua"` của bản đồ (một giá trị, hoặc `{"hàng,cột": giá trị}` mỗi cửa một mã) |
| `G` | đất trồng (nông trại); `"dat": {"hàng,cột": k}` cây có sẵn còn phải tưới k lần (0 = chín) |

| Lệnh | Trang bị | Ghi chú |
| --- | --- | --- |
| `di_len/di_xuong/di_trai/di_phai(so_o=1)` | | mỗi ô 1 bước |
| `nhat()` | | 1 bước; ô không có đá thì nhặt hụt (tốn bước, không thua) |
| `doc_bang()` | Bộ giải mã | trả giá trị bảng ở ô Robo đứng; không tốn bước |
| `mo_cua(ma)` | Bộ giải mã | đứng sát cửa; 1 bước; sai mã là thua (không đoán mò được) |
| `co_tuong(h)`, `co_bay(h)`, `thay_da_quy()`, `den_dich()` | Kính dò đường | cảm biến, không tốn bước; hướng `"len" "xuong" "trai" "phai"` |
| `nhay(h)` | Giày lò xo | qua 1 ô (qua bẫy, không qua tường/cửa); 2 bước |

| `to_mau(mau)`, `mau_o()` | Cọ vẽ | tô ô đang đứng (1 bước); màu `"do" "cam" "vang" "xanh" "lam" "tim" "hong" "nau" "den" "trang"` (có dấu cũng được); `mau_o()` trả màu ô ("" nếu chưa tô) |
| `nhac_hop()`, `dat_hop()`, `xem_hop()`, `so_hop()`, `dang_cam()` | Tay nâng | nhấc/đặt hộp trên cùng của chồng ở ô đang đứng (1 bước, cầm 1 hộp); cảm biến trả số hộp trên cùng, số hộp trong chồng, số hộp đang cầm (0 nếu không có) |
| `doi()` | Đồng hồ cát | đứng chờ 1 bước (để quái đi qua) |
| `co_quai(h)` | Kính dò đường | có quái ở ô kề theo hướng h |
| `gieo()`, `tuoi()`, `thu_hoach()`, `xem_dat()` | Bộ làm vườn | trên ô G: gieo (cây cần tưới `soLanTuoi` lần), tưới, hái cây chín (hái non là thua); `xem_dat()` -2 không phải đất, -1 đất trống, k số lần còn phải tưới |

Lệnh kiểu chơi (vẽ tranh, kho hộp, quái, nông trại) màn nào cần thì thêm vào `"lenh"`; 12 lệnh cơ bản theo chương như bảng dưới.

Thắng khi **code chạy xong** mà đạt mọi mục tiêu của màn (`mucTieu`): `denDich` (đứng trên cờ; đi lố qua cờ là đâm tường), `nhatHet` (nhặt hết đá), `veTranh` (ô đã tô đúng bằng `"tranh": {"hàng,cột": màu}` của bản đồ, tô thừa/sai là chưa xong), `xepHop` (mọi chồng trong `"dichHop"` đúng, tay không cầm; `"haNoi": true` = luật tháp Hà Nội, đặt hộp to lên hộp nhỏ là thua), `thuHoach` (hái đủ `"canThu"` cây).

**Quái tuần tra** (`"quai": [{"o": [hàng, cột], "huong": "phai"}]`): sau mỗi bước của Robo (đi 1 ô, nhặt, mở cửa, tô, chờ...), mỗi quái đi 1 ô theo hướng, gặp tường/cửa thì quay đầu. Robo đi vào ô có quái, quái đi vào ô Robo hay hai bên đi xuyên qua nhau là thua. Mỗi sự kiện tốn bước mang `"quai"` = vị trí quái sau bước đó để trang vẽ.

## Bộ lệnh, cú pháp theo chương (khoá Toán và Python)

| Chương | `cuPhap` | `lenh` |
| --- | --- | --- |
| A1–A3, B1 (chưa học `if`, vòng lặp) | `[]` | 7 lệnh cơ bản: `di_*`, `nhat`, `doc_bang`, `mo_cua` |
| B2 Rẽ nhánh | `["if"]` | đủ 12 lệnh (thêm Kính dò đường, Giày lò xo) |
| B3 Lặp | `["if","for","while"]` | đủ 12 lệnh |
| B4 Hàm, B5 Chuỗi, B6 List | `["if","for","while","def"]` | đủ 12 lệnh |

Màn đầu tiên (`ve-dich`) chỉ có 4 lệnh đi. Chương chưa học `if`/vòng lặp thì code là các lệnh tuần tự: muốn bản đồ ẩn khác nhau, cho **số trên bảng** đổi (đi số ô theo bảng, tính mã cửa từ bảng bằng phép toán của chương).

## Soạn một màn

```json
{
  "id": "a1-2", "thuTu": 2, "ten": "Cửa số bí mật", "khaiNiem": "Phép toán",
  "moTa": "Markdown: câu chuyện + khái niệm mới",
  "mucTieu": { "denDich": true, "nhatHet": false },
  "lenh": ["di_len", "di_xuong", "di_trai", "di_phai", "nhat", "doc_bang", "mo_cua"],
  "cuPhap": [],
  "sao": { "gon": 5 },
  "banDo": [
    { "o": ["#######", "#RB.DC#", "#######"], "bang": { "1,2": 7 }, "maCua": 14, "buocToiDa": 5 },
    { "o": ["#######", "#RB.DC#", "#######"], "bang": { "1,2": 9 }, "maCua": 18, "buocToiDa": 5 },
    { "o": ["#######", "#RB.DC#", "#######"], "bang": { "1,2": 4 }, "maCua": 8, "buocToiDa": 5 }
  ],
  "codeMau": "code có sẵn khi mở màn (chưa qua màn)",
  "goiY": ["gợi ý 1, chưa lộ lời giải", "gợi ý 2, rõ hơn"],
  "loiGiaiMau": "robo.di_phai()\nx = robo.doc_bang()\nrobo.di_phai()\nrobo.mo_cua(x * 2)\nrobo.di_phai(2)\n"
}
```

- **Bản đồ 1 là bản đồ mẫu** (nút Chạy). Nút Nộp chạy mọi bản đồ. Cần ít nhất 3 bản đồ, khác nhau đủ để chép cứng đường đi của bản đồ mẫu thì trượt.
- **Ba sao:** Qua màn (thắng mọi bản đồ), Gọn (`sao.gon` = số **câu lệnh** của lời giải mẫu: `for`/`if`/`while`/`def` tính 1 cộng các lệnh bên trong, nên gộp lệnh bằng `;` không ăn gian được), Nhanh (`buocToiDa` = số bước lời giải mẫu trên từng bản đồ).
- **Gợi ý** không chép gần hết lời giải. Văn bản tiếng Việt có dấu, hợp học sinh cấp 2.

Thêm màn: tạo file (cả phần `theoNgonNgu` của 6 ngôn ngữ), thêm id vào `Data/phieu-luu.json`, chạy `python3 PhieuLuu/kiem_man.py` (cần g++, gcc, javac, node, go, dotnet trên máy), rồi `dotnet test tests/CodeDream.HocCode.Tests --filter PhieuLuu` (trong `hoc-code/`; máy chủ đang chạy từ chính thư mục này thì thêm `--artifacts-path bin/thu-test` để không ghi đè file nó đang dùng).

## Chấm và chống gian lận

- **Chạy** (bản đồ mẫu) chạy ngay trên trình duyệt. **Nộp** chỉ chấm ở máy chủ, trong hộp cách ly Docker: code học sinh chạy ở **tiến trình con riêng**, chỉ gửi từng lệnh `robo.*` qua ống dẫn; tiến trình luật chơi giữ bản đồ và tự quyết thắng thua, rồi in kết quả trên dòng bắt đầu bằng một mã bí mật (nonce) do máy chủ cấp. Code học sinh không sửa được trạng thái, không in kết quả giả được.
- Trình duyệt chỉ nhận bản đồ mẫu; bản đồ ẩn (hình, số trên bảng) chỉ gửi về sau khi chấm, mã cửa không bao giờ gửi.
- Code học sinh không có `exec`, `eval`, `compile`, `open`; `match` và `and`/`or` tính là `if` khi khoá cú pháp.
- Ngôn ngữ khác: chương trình học sinh chạy ở tiến trình con của luật chơi, chỉ thấy hai ống dẫn lệnh; yêu cầu chấm (có nonce, bản đồ ẩn) chỉ luật chơi đọc, và luật chơi tự đặt không cho tiến trình khác đọc bộ nhớ của mình (PR_SET_DUMPABLE). Lỗi biên dịch không tính là một lần nộp.
- `luat_choi.py` chỉ được ghi vào thư mục bài **sau khi biên dịch xong** (bước biên dịch có quyền ghi thư mục đó). Trước khi biên dịch, máy chủ từ chối chỉ thị có thể chạy lệnh hay đọc file lúc biên dịch: `#:`/`#!` của C# (file-based app: `#:property PreBuildEvent=…`), mọi chỉ thị C/C++ trừ `#include` thư viện chuẩn, cgo và `//go:` của Go (`PhieuLuuEndpoints.KiemTruocBienDich`).
- `phan_tich()` còn chặn những thứ chạy được code ẩn (khoá cú pháp, sao Gọn mất nghĩa): `eval`, `require`, `Function`… của JS (node chạy với `--disallow-code-generation-from-strings`), `system`, `fork`, `exec*` của C/C++, `Runtime`, `ProcessBuilder`, reflection của Java, `Process`, `Assembly`, reflection của C#, gói `os/exec`, `syscall`, `unsafe`, `reflect` của Go. Code trong chuỗi nội suy (`${…}`, `$"{…}"`) vẫn được kiểm.
- Hết mỗi bản đồ, luật chơi dừng cả nhóm tiến trình của chương trình; trước khi in kết quả, dừng mọi tiến trình còn sót trong hộp chạy, để không gì ghi chen vào dòng kết quả.

## Giới hạn

- Trợ giảng Robo (AI) chưa đọc được bản đồ; gợi ý của màn là gợi ý soạn sẵn.
- Trang tiến độ của thầy cô chưa hiện màn game.
