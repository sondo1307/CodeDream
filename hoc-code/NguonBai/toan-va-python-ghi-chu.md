# Toán và Python: ghi chú đính chính cho giáo viên

Sách "Toán và Python" đã được đưa vào web học code với đủ 254 bài (10 chương `tp-a1` … `tp-kt`). Lời giải mẫu của cả 254 bài đều qua hết test của hệ thống chấm cũ (OJ) và bộ chấm của web.

Nếu sách tự mâu thuẫn hoặc khác với OJ, đề trên web làm theo OJ. Những chỗ chúng tôi tự bổ sung vào đề được ghi trong mục **Lưu ý** của bài. Danh sách dưới đây chỉ gồm những bài có vấn đề thật; những bài khớp với sách thì không liệt kê.

Cách đọc: **Sách/OJ** là chỗ sai hoặc thiếu, **Web** là cách đề trên web đang xử lý. Mục có dấu ⚠ là chỗ giáo viên nên xác nhận lại.

## Phần A · Chương 1. Số học (`tp-a1`)

- **Coding 1. In sách** (`mpsohoc1`)
  - OJ: mọi test đều có thêm một dòng thứ ba thừa; đáp án vẫn là a × b. → Web: thêm Lưu ý dặn bỏ qua dòng này, và test của web cũng có dòng thừa.
- **Coding 4. Trồng cây** (`mpsohoc4`)
  - Sách: viết "nhóm ba trồng gấp x lần nhóm thứ nhất", nhưng ví dụ 30 5 3 → 170 lại tính gấp x lần nhóm thứ hai. → Web: đề sửa thành "nhóm thứ hai" cho khớp với ví dụ.
- **Coding 13. Bơm nước #2** (`mpsohoc13`)
  - Sách: không nói bồn được tính là đầy vào lúc nào, cũng không bảo đảm bồn luôn đầy được. → Web: thêm Lưu ý: bồn đầy khi đạt n lít vào cuối ban ngày; dữ liệu bảo đảm a ≥ n hoặc a > b.
- **Coding 16. Nhiệt độ** (`mpsohoc16_new`)
  - Sách: ràng buộc 1 ≤ x, nhưng ví dụ có x = −28. → Web: đổi thành −100 ≤ x ≤ 100.
- **Coding 18. Quỹ câu lạc bộ** (`mpsohoc18_new`)
  - Sách: ví dụ a = −200 vượt ràng buộc −100 ≤ a ≤ 100 của chính sách. → Web: giữ nguyên ví dụ và ràng buộc như sách.
- **Coding 20. Trạm cứu hộ** (`mpsohoc20_new`)
  - Sách: ví dụ a = 1200 vượt ràng buộc 0 ≤ a ≤ 100. → Web: giữ nguyên như sách, thêm Lưu ý rằng kết quả có thể có phần .5.
- **Coding 21. Điểm phạt** (`mpsohoc21_new`) ⚠
  - Sách: phần INPUT chỉ có s, x, y, trong khi ví dụ có 4 số; phần OUTPUT ghi "tổng số tiền cần trả" (lỗi gõ). → Web: đầu vào là s, x, y, n (thứ tự suy từ ví dụ); ràng buộc của n do chúng tôi đặt; đầu ra viết lại là "số điểm còn lại".
- **Coding 23. Tính tuổi** (`mpsohoc23`)
  - OJ: nhiều test có a − 2k + b lẻ. Đáp án OJ lấy Green = (a − 2k + b) // 2 và Pink = Green − b. → Web: Lưu ý ghi rõ công thức này.
- **Coding 24. Hai kho hàng** (`mpsohoc24_new`)
  - Sách: ví dụ 250 20 50 → 140 110 sai. Đáp án đúng là 130 120, và OJ cũng tính theo đúng đề. → Web: sửa ví dụ thành 130 120.

## Phần A · Chương 2. Dãy số (`tp-a2`)

- **Coding 44. Dãy số #6** (`mpdayso12`) ⚠
  - Sách: trong ví dụ duy nhất, số hạng thứ k nằm đúng giữa dãy (n + 1 = 2k), nên không suy ra được công sai. → Web: giữ ví dụ 2 / 7 / 15; test của web không có trường hợp này. Chưa rõ OJ xử lý ra sao.

## Phần A · Chương 3. Hình học (`tp-a3`)

- **Coding 48. Hình thoi** (`mphinhhoc4`)
  - Sách: ví dụ 8, 6.1 → 24.8 sai (8 × 6.1 / 2 = 24.4). → Web: sửa ví dụ thành 24.4.
- **Coding 49. Hình thang** (`mphinhhoc5`)
  - Sách: ví dụ 2.1, 5, 4 → 21.0 sai; INPUT ghi "2 dòng" nhưng có 3 giá trị. → Web: ví dụ ra 14.2; đầu vào ghi "3 dòng".
- **Coding 53. Đường kính hình tròn** (`mphinhhoc9`)
  - Sách: đề yêu cầu 3 chữ số thập phân, nhưng ví dụ in 4.24; đề cũng không nói lấy π bằng bao nhiêu. → Web: ví dụ in 4.240, chấm theo kiểu số thực; thêm Lưu ý lấy π = 3.14.
- **Coding 54. Đường chéo hình thoi** (`mphinhhoc10`) và **Coding 55. Khu vườn #1** (`mphinhhoc11`)
  - Sách: không bảo đảm b < a. → Web: thêm vào đầu vào "Dữ liệu đảm bảo b < a".
- **Coding 58. Sân vận động** (`mphinhhoc14`)
  - Sách: ràng buộc in nhầm thành "0 < c, a, b". → Web: sửa thành 0 < x, a, b.
- **Coding 62. Trồng bắp cải** (`mphinhhoc18`)
  - Sách: đề hiểu theo chữ thì chiều cao = a / k, nhưng ví dụ 16200 lại cần chiều cao = a × k. → Web: làm theo ví dụ, có Lưu ý.
- **Coding 63. Lát nền** (`mphinhhoc19`)
  - Sách: không nói cách làm tròn; ví dụ cho 5987.52 → 5988. → Web: đầu ra ghi "làm tròn đến số nguyên gần nhất".

## Phần B · Chương 1. Nhập xuất (`tp-b1`)

- **Coding 72. Tối giản** (`mpsimplify`)
  - Sách: ràng buộc 1 ≤ a, 0 ≤ b mâu thuẫn với ví dụ a = 0, b = 10. → Web: đổi thành 0 ≤ a, 1 ≤ b; thêm Lưu ý: a = 0 thì in `0 / 1`.

## Phần B · Chương 2. Rẽ nhánh (`tp-b2`)

- **Coding 97. Kiểm tra loại ký tự** (`mptypech`)
  - Sách: câu đề bị lỗi ("chữ cái, chữ thường, hay ký tự đặc biệt"). → Web: sửa thành "chữ cái, chữ số hay ký tự đặc biệt", khớp với phần OUTPUT.
- **Coding 98. Mua bánh** (`mpcake`)
  - Sách: ví dụ 13 → 1205000 tính giá lũy tiến theo từng bậc, còn OJ chọn một mức giá theo n rồi áp cho cả n cái (13 × 85000 = 1105000). Bảng giá còn có hai dòng chồng nhau ("51-100" và "100 cái trở lên"). → Web: thêm Lưu ý, sửa ví dụ thành 1105000, đổi dòng cuối bảng thành "Trên 100 cái".
- **Coding 107. Xếp bóng #3** (`mpball3`)
  - Sách: OUTPUT ghi "màu của quả bóng", chép nhầm từ bài #2. → Web: sửa thành "chữ cái trên quả bóng thứ n".

## Phần B · Chương 3. Lặp (`tp-b3`)

- **Coding 134. Số hoàn hảo** (`mpperfect`)
  - OJ: có test n tới khoảng 10^9, vượt ràng buộc 10^6 của sách. → Web: ràng buộc nâng lên 1 ≤ n ≤ 10^9; Lưu ý gợi ý duyệt ước đến √n.
- **Coding 141. Tổng F #7** (`mpcalf7`)
  - Sách: số hạng tổng quát in sai; ví dụ n = 5 → 61776 sai; ví dụ n = 1 nằm ngoài ràng buộc 2 ≤ n. OJ có test n = 12345, vượt giới hạn 10^4. → Web: số hạng thứ k là (6k − 3)(6k − 1)(6k + 2); ví dụ n = 5 → 44220; ràng buộc 1 ≤ n ≤ 10^5.

## Phần B · Chương 4. Hàm (`tp-b4`)

- **Coding 143. Hàm số hoàn hảo** (`mpfuncpernum`)
  - Sách: OUTPUT ghi "In ra giá trị của n!", chép nhầm từ Coding 142. → Web: viết lại theo đề và ví dụ; tên hàm `perfectNumer` giữ như sách.

## Phần B · Chương 5. ASCII và chuỗi (`tp-b5`)

- **Coding 151. ASCII #8** (`mpascii8`)
  - Sách: đề nói x "nguyên dương", nhưng INPUT cho 0 ≤ x. → Web: giữ cả hai như sách; test có x = 0.
- **Coding 154. In bảng chữ cái #3** (`mppral3`)
  - Sách: ví dụ thứ hai (ch = z) thiếu chữ 'j'. → Web: đáp án in đủ a..z.
- **Coding 155. In bảng chữ cái #4** (`mppral4`)
  - Sách: in "I ,J" (lỗi gõ). → Web: sửa thành "I, J".
- **Coding 156. In bảng chữ cái #5** (`mppral5`)
  - Sách: đề nói ch là chữ thường, nhưng INPUT và ví dụ dùng chữ in hoa. → Web: đầu vào ghi chữ in hoa, theo ví dụ.
- **Coding 158. Chuỗi ký tự #2** (`mpstr2`)
  - Sách: không cho độ dài tối thiểu của chuỗi. → Web: thêm Lưu ý: chuỗi có ít nhất 7 chữ cái.
- **Coding 162. Xoá đoạn con** (`mpstrerase`) và **Coding 165. Đảo ngược** (`mpuplow`)
  - Sách: không nói vị trí đánh số từ đâu. → Web: thêm Lưu ý: vị trí đánh số từ 1 và i ≤ j (suy từ ví dụ).

## Phần B · Chương 6. Danh sách (`tp-b6`)

- **Coding 191. Danh sách cơ bản #11** (`mplist11`)
  - Sách: dùng n trong "1 ≤ k ≤ n" nhưng không định nghĩa n. → Web: ghi rõ n là số phần tử của a.
- **Coding 196. So sánh dãy** (`mplistcmp`)
  - OJ: dòng đầu là n (độ dài dãy), sách không ghi. → Web: đề, ví dụ và test đều có dòng n.
- **Coding 202. Cắt danh sách #4** (`mpsplit4`)
  - Sách: quy luật a1, an, a2, an−1, … khác với OJ. OJ đảo ngược danh sách thành b, in các phần tử ở vị trí chẵn của b trước, rồi đến các vị trí lẻ. → Web: đề và ví dụ viết theo quy luật của OJ, có Lưu ý.
- **Coding 206. Nhỏ nhất, lớn nhất #1** (`mpmima1`)
  - Sách: INPUT ghi một dòng, nhưng ví dụ có n ở dòng đầu. → Web: làm theo ví dụ (dòng 1 là n, dòng 2 là danh sách).
- **Coding 212. Danh sách hai chiều #4** (`mpmt4`)
  - Sách: ví dụ in theo thứ tự trên, phải, dưới, trái và in cả ô tâm. OJ in theo thứ tự trên, dưới, trái, phải, không in ô tâm, và in dòng trống khi một hướng không có phần tử. → Web: theo OJ, có Lưu ý; ví dụ đã sửa.
- **Coding 214. Danh sách hai chiều #6** (`mpmt6`)
  - Sách: không nói in gì khi không có số âm. → Web: in 0.
- **Coding 216. Danh sách hai chiều #8** (`mpmt8`)
  - Sách: INPUT nói dòng đầu chỉ có n, nhưng ví dụ ghi "6 6". → Web: ghi n hai lần như ví dụ. Với n lẻ, ô giữa chỉ tính một lần (đây là giả định của chúng tôi).
- **Coding 218. Danh sách hai chiều #10** (`mpmt10`)
  - Sách: OUTPUT "In ra tổng hình chữ nhật tìm được" là chép nhầm; đề dùng m, n. → Web: viết rõ tổng a[i][i] × a[i][n − i + 1] và m = n.

## Đề kiểm tra (`tp-kt`)

- **Cuối khoá 1 (đề 1): Điểm trung bình môn** (`cdkhbdtoanvapython_kttb1`)
  - OJ: dòng đầu vào chỉ nêu Toán, Văn, Anh, nhưng dữ liệu có 4 số. → Web: thêm môn Tin.
- **Cuối khoá 1 (đề 1): Xây hàng rào** (`cdkhbdtoanvapython_kttb6`)
  - OJ: đề mơ hồ. Đáp án theo công thức ⌊2·3.14·r / a⌋ − 1, suy từ ví dụ 7 2 → 20; hiểu theo chữ thì ra 21. → Web: giữ đề, có Lưu ý π = 3.14.
- **Cuối khoá 1 (đề 1): Dãy số** (`cdkhbdtoanvapython_kttb7`)
  - OJ: không nói rõ h là hiệu nào. → Web: ghi rõ h = u_j − u_i, đã đối chiếu với ví dụ.
- **Cuối khoá 1 (đề 1): Diện tích vườn** (`cdkhbdmnp_kttb8`) ⚠
  - OJ: đề chỉ ghi "như hình vẽ", nhưng không có hình. → Web: đáy lớn = 1,5 × đáy bé (diện tích vườn = 1,25·x·h − a²). Công thức này suy ngược từ đáp án OJ; giáo viên cần đối chiếu với hình gốc.
- **Cuối khoá 1 (đề 2): Diện tích** (`cdkhbdtoanvapython_kttb8_2`) ⚠
  - OJ: thiếu hình; đáp án dùng π chính xác. → Web: mô tả hình là hình vuông cạnh a ghép với nửa hình tròn đường kính a (đoán từ ví dụ và đáp án). Thêm Lưu ý dùng `math.pi` và ràng buộc a ≤ 10^6.
- **Cuối khoá 2 (đề 1): Tìm kho báu** (`cdkhbdtoanvapython_ktckb5`)
  - OJ: đề không nói rõ cách tính "lân cận" và "gần nhất". Đáp án OJ:
    - Lân cận là vùng 3×3, tính cả ô (x, y).
    - Nếu ô (x, y) có kho báu thì đó là kho báu gần nhất.
    - Khoảng cách tính theo Euclid √((i−x)² + (j−y)²); nếu bằng nhau thì chọn hàng nhỏ hơn, rồi đến cột nhỏ hơn.
  - Web: ghi đúng như trên, có Lưu ý.
- **Cuối khoá 2 (đề 2): Tổng các số chính phương** (`cdkhbdtoanvapython_ktckb3_2`)
  - OJ: tiêu đề là "Tổng các số nguyên tố", trong khi đề và ví dụ (20 → 30) nói về số chính phương. → Web: đổi tiêu đề.
- **Kiểm tra chương 1–3 (đề 2): Dãy tăng dần** (`cdkhbdtoanvapython_ktgkb2_2`)
  - OJ: "tăng dần" chưa rõ có tính bằng nhau hay không. → Web: hiểu là tăng ngặt a < b < c; các test có số bằng nhau cho kết quả NO.
