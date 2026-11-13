// Gợi ý hàm có sẵn cho trình soạn Monaco, giải thích bằng tiếng Việt.
// Mỗi mục: [tên, cú pháp hiển thị, giải thích, nội dung chèn (snippet Monaco, bỏ trống = chèn tên)].
// "goc": gợi ý khi gõ bình thường; "sau": gợi ý sau dấu chấm, theo tên đứng trước (khoá "*" = mọi đối tượng khác).

const PY = {
  tuKhoa: "False None True and as break class continue def del elif else for from global if import in is lambda not or pass return try except finally while with yield",
  goc: [
    ["print", "print(*giá_trị, sep=' ', end='\\n')", "In ra màn hình. Nhiều giá trị cách nhau bởi sep, cuối dòng in end.", "print($0)"],
    ["input", "input() -> str", "Đọc một dòng từ bàn phím (luôn là chuỗi). Muốn số thì bọc int(...) hoặc float(...).", "input()"],
    ["int", "int(x) -> int", "Đổi x sang số nguyên. Ví dụ int('12') = 12, int(3.9) = 3.", "int($0)"],
    ["float", "float(x) -> float", "Đổi x sang số thực.", "float($0)"],
    ["str", "str(x) -> str", "Đổi x sang chuỗi.", "str($0)"],
    ["bool", "bool(x) -> bool", "Đổi x sang True/False.", "bool($0)"],
    ["len", "len(dãy) -> int", "Số phần tử của chuỗi, danh sách, tập hợp...", "len($0)"],
    ["range", "range(đầu, cuối, bước)", "Dãy số từ đầu đến cuối − 1. range(5) = 0..4; range(1, 6) = 1..5.", "range($0)"],
    ["abs", "abs(x)", "Giá trị tuyệt đối.", "abs($0)"],
    ["max", "max(a, b, ...) / max(dãy)", "Giá trị lớn nhất.", "max($0)"],
    ["min", "min(a, b, ...) / min(dãy)", "Giá trị nhỏ nhất.", "min($0)"],
    ["sum", "sum(dãy)", "Tổng các phần tử.", "sum($0)"],
    ["round", "round(x, số_chữ_số)", "Làm tròn. Lưu ý: round(2.5) = 2 (làm tròn về số chẵn).", "round($0)"],
    ["pow", "pow(a, b, m)", "a mũ b; có m thì lấy dư cho m (rất nhanh).", "pow($0)"],
    ["divmod", "divmod(a, b) -> (thương, dư)", "Trả về cả phần nguyên và phần dư của a chia b.", "divmod($0)"],
    ["sorted", "sorted(dãy, reverse=False)", "Trả về danh sách mới đã sắp xếp tăng dần.", "sorted($0)"],
    ["reversed", "reversed(dãy)", "Duyệt dãy theo thứ tự ngược.", "reversed($0)"],
    ["list", "list(x)", "Tạo danh sách (mảng).", "list($0)"],
    ["set", "set(x)", "Tập hợp: không có phần tử trùng.", "set($0)"],
    ["dict", "dict()", "Từ điển: ánh xạ khoá → giá trị.", "dict($0)"],
    ["tuple", "tuple(x)", "Bộ giá trị không đổi được.", "tuple($0)"],
    ["map", "map(hàm, dãy)", "Áp hàm cho từng phần tử. Hay dùng: list(map(int, input().split())).", "map($0)"],
    ["filter", "filter(hàm, dãy)", "Giữ các phần tử làm hàm trả về True.", "filter($0)"],
    ["enumerate", "enumerate(dãy, bắt_đầu=0)", "Duyệt kèm chỉ số: for i, x in enumerate(a).", "enumerate($0)"],
    ["zip", "zip(a, b)", "Ghép từng cặp phần tử của nhiều dãy.", "zip($0)"],
    ["ord", "ord(kí_tự) -> int", "Mã số của kí tự. ord('a') = 97.", "ord($0)"],
    ["chr", "chr(số) -> str", "Kí tự có mã số đó. chr(65) = 'A'.", "chr($0)"],
    ["any", "any(dãy)", "True nếu có ít nhất một phần tử đúng.", "any($0)"],
    ["all", "all(dãy)", "True nếu mọi phần tử đều đúng.", "all($0)"],
    ["bin", "bin(x) -> str", "Dạng nhị phân: bin(5) = '0b101'.", "bin($0)"],
    ["hex", "hex(x) -> str", "Dạng thập lục phân.", "hex($0)"],
    ["isinstance", "isinstance(x, kiểu)", "Kiểm tra x có thuộc kiểu đó không.", "isinstance($0)"],
    ["math", "import math", "Thư viện toán: sqrt, gcd, floor, ceil, pi...", "math"],
    ["sys", "import sys", "Đọc nhanh: sys.stdin.readline().", "sys"],
    ["nhapnhieuso", "a, b = map(int, input().split())", "Mẫu: đọc nhiều số nguyên trên một dòng.", "${1:a}, ${2:b} = map(int, input().split())"],
    ["nhapday", "a = list(map(int, input().split()))", "Mẫu: đọc một dãy số trên một dòng.", "${1:a} = list(map(int, input().split()))"],
    ["for", "for i in range(n):", "Mẫu vòng lặp for.", "for ${1:i} in range(${2:n}):\n\t$0"],
    ["forin", "for x in dãy:", "Mẫu duyệt từng phần tử.", "for ${1:x} in ${2:a}:\n\t$0"],
    ["while", "while điều_kiện:", "Mẫu vòng lặp while.", "while ${1:dieu_kien}:\n\t$0"],
    ["if", "if điều_kiện:", "Mẫu rẽ nhánh.", "if ${1:dieu_kien}:\n\t$0"],
    ["ifelse", "if ... else ...", "Mẫu rẽ nhánh hai trường hợp.", "if ${1:dieu_kien}:\n\t$2\nelse:\n\t$0"],
    ["def", "def tên(tham số):", "Mẫu tự viết hàm.", "def ${1:ten_ham}(${2}):\n\t$0"],
  ],
  sau: {
    math: [
      ["sqrt", "math.sqrt(x) -> float", "Căn bậc hai (số thực).", "sqrt($0)"],
      ["isqrt", "math.isqrt(n) -> int", "Căn bậc hai lấy phần nguyên, chính xác với số lớn.", "isqrt($0)"],
      ["gcd", "math.gcd(a, b)", "Ước chung lớn nhất.", "gcd($0)"],
      ["lcm", "math.lcm(a, b)", "Bội chung nhỏ nhất.", "lcm($0)"],
      ["floor", "math.floor(x)", "Làm tròn xuống.", "floor($0)"],
      ["ceil", "math.ceil(x)", "Làm tròn lên.", "ceil($0)"],
      ["factorial", "math.factorial(n)", "n giai thừa.", "factorial($0)"],
      ["comb", "math.comb(n, k)", "Tổ hợp chập k của n.", "comb($0)"],
      ["pow", "math.pow(a, b) -> float", "a mũ b (số thực).", "pow($0)"],
      ["log", "math.log(x, cơ_số)", "Logarit.", "log($0)"],
      ["log2", "math.log2(x)", "Logarit cơ số 2.", "log2($0)"],
      ["log10", "math.log10(x)", "Logarit cơ số 10.", "log10($0)"],
      ["pi", "math.pi", "Số pi ≈ 3.14159.", "pi"],
      ["inf", "math.inf", "Vô cùng.", "inf"],
      ["fabs", "math.fabs(x)", "Giá trị tuyệt đối (số thực).", "fabs($0)"],
    ],
    sys: [
      ["stdin", "sys.stdin", "Luồng vào. Đọc nhanh: sys.stdin.readline().", "stdin"],
      ["stdout", "sys.stdout", "Luồng ra. In nhanh: sys.stdout.write(chuỗi).", "stdout"],
      ["setrecursionlimit", "sys.setrecursionlimit(n)", "Tăng giới hạn đệ quy.", "setrecursionlimit($0)"],
    ],
    stdin: [
      ["readline", "sys.stdin.readline()", "Đọc một dòng (nhanh hơn input, còn ký tự xuống dòng).", "readline()"],
      ["read", "sys.stdin.read()", "Đọc toàn bộ dữ liệu vào.", "read()"],
    ],
    stdout: [["write", "sys.stdout.write(s)", "In chuỗi s, không tự xuống dòng.", "write($0)"]],
    "*": [
      ["split", "chuỗi.split(dấu_tách)", "Tách chuỗi thành danh sách. Không ghi dấu tách thì tách theo khoảng trắng.", "split($0)"],
      ["strip", "chuỗi.strip()", "Bỏ khoảng trắng hai đầu.", "strip()"],
      ["join", "dấu_nối.join(dãy)", "Nối các chuỗi trong dãy. ' '.join(map(str, a)).", "join($0)"],
      ["upper", "chuỗi.upper()", "Viết hoa toàn bộ.", "upper()"],
      ["lower", "chuỗi.lower()", "Viết thường toàn bộ.", "lower()"],
      ["replace", "chuỗi.replace(cũ, mới)", "Thay chuỗi con.", "replace($0)"],
      ["find", "chuỗi.find(con) -> int", "Vị trí xuất hiện đầu tiên, không có thì −1.", "find($0)"],
      ["count", "x.count(giá_trị)", "Đếm số lần xuất hiện.", "count($0)"],
      ["startswith", "chuỗi.startswith(đầu)", "Có bắt đầu bằng ... không.", "startswith($0)"],
      ["endswith", "chuỗi.endswith(cuối)", "Có kết thúc bằng ... không.", "endswith($0)"],
      ["isdigit", "chuỗi.isdigit()", "Toàn chữ số?", "isdigit()"],
      ["isalpha", "chuỗi.isalpha()", "Toàn chữ cái?", "isalpha()"],
      ["isupper", "chuỗi.isupper()", "Toàn chữ hoa?", "isupper()"],
      ["islower", "chuỗi.islower()", "Toàn chữ thường?", "islower()"],
      ["append", "ds.append(x)", "Thêm x vào cuối danh sách.", "append($0)"],
      ["pop", "ds.pop(vị_trí)", "Lấy ra và xoá phần tử (mặc định phần tử cuối).", "pop($0)"],
      ["insert", "ds.insert(vị_trí, x)", "Chèn x vào vị trí.", "insert($0)"],
      ["remove", "ds.remove(x)", "Xoá phần tử x đầu tiên.", "remove($0)"],
      ["extend", "ds.extend(dãy)", "Nối thêm cả dãy vào cuối.", "extend($0)"],
      ["sort", "ds.sort(reverse=False)", "Sắp xếp ngay trong danh sách.", "sort($0)"],
      ["reverse", "ds.reverse()", "Đảo ngược danh sách.", "reverse()"],
      ["index", "x.index(giá_trị)", "Vị trí đầu tiên của giá trị.", "index($0)"],
      ["add", "tập.add(x)", "Thêm x vào tập hợp.", "add($0)"],
      ["get", "từ_điển.get(khoá, mặc_định)", "Lấy giá trị theo khoá, không có thì trả mặc định.", "get($0)"],
      ["keys", "từ_điển.keys()", "Các khoá.", "keys()"],
      ["values", "từ_điển.values()", "Các giá trị.", "values()"],
      ["items", "từ_điển.items()", "Các cặp (khoá, giá trị).", "items()"],
      ["format", "'{}'.format(x)", "Định dạng chuỗi. Ví dụ '{:.2f}'.format(x) để in 2 chữ số thập phân.", "format($0)"],
    ],
  },
};

const CPP = {
  tuKhoa: "auto bool break case char const continue default do double else false float for if int long namespace return short signed sizeof static struct switch true typedef unsigned using void while include std string vector",
  goc: [
    ["cin", "cin >> x;", "Đọc dữ liệu từ bàn phím.", "cin >> $0;"],
    ["cout", "cout << x;", "In ra màn hình.", "cout << $0;"],
    ["endl", "endl", "Xuống dòng (và đẩy dữ liệu ra ngay).", "endl"],
    ["printf", "printf(\"%d\", x);", "In có định dạng: %d số nguyên, %lld long long, %.2f số thực 2 chữ số.", "printf(\"$1\", $0);"],
    ["scanf", "scanf(\"%d\", &x);", "Đọc có định dạng (nhanh).", "scanf(\"$1\", &$0);"],
    ["getline", "getline(cin, s);", "Đọc cả dòng (kể cả dấu cách) vào chuỗi s.", "getline(cin, $0);"],
    ["sort", "sort(đầu, cuối);", "Sắp xếp tăng dần. sort(a.begin(), a.end()).", "sort($0);"],
    ["reverse", "reverse(đầu, cuối);", "Đảo ngược đoạn.", "reverse($0);"],
    ["max", "max(a, b)", "Giá trị lớn hơn (hai số cùng kiểu).", "max($0)"],
    ["min", "min(a, b)", "Giá trị nhỏ hơn.", "min($0)"],
    ["swap", "swap(a, b);", "Đổi chỗ hai biến.", "swap($0);"],
    ["abs", "abs(x)", "Giá trị tuyệt đối.", "abs($0)"],
    ["sqrt", "sqrt(x)", "Căn bậc hai (số thực).", "sqrt($0)"],
    ["pow", "pow(a, b)", "a mũ b (số thực, có thể sai số với số lớn).", "pow($0)"],
    ["__gcd", "__gcd(a, b)", "Ước chung lớn nhất.", "__gcd($0)"],
    ["to_string", "to_string(x)", "Đổi số sang chuỗi.", "to_string($0)"],
    ["stoi", "stoi(s)", "Đổi chuỗi sang int.", "stoi($0)"],
    ["stoll", "stoll(s)", "Đổi chuỗi sang long long.", "stoll($0)"],
    ["memset", "memset(a, 0, sizeof(a));", "Gán cả mảng về 0 (hoặc −1).", "memset($1, ${2:0}, sizeof($1));"],
    ["lower_bound", "lower_bound(đầu, cuối, x)", "Vị trí đầu tiên ≥ x trong đoạn đã sắp xếp.", "lower_bound($0)"],
    ["upper_bound", "upper_bound(đầu, cuối, x)", "Vị trí đầu tiên > x trong đoạn đã sắp xếp.", "upper_bound($0)"],
    ["max_element", "*max_element(đầu, cuối)", "Phần tử lớn nhất của đoạn.", "max_element($0)"],
    ["min_element", "*min_element(đầu, cuối)", "Phần tử nhỏ nhất của đoạn.", "min_element($0)"],
    ["accumulate", "accumulate(đầu, cuối, 0LL)", "Tổng các phần tử (ghi 0LL để không tràn số).", "accumulate($0)"],
    ["vector", "vector<int> a(n);", "Mảng động.", "vector<${1:int}> ${2:a}"],
    ["setprecision", "cout << fixed << setprecision(2) << x;", "In số thực với số chữ số sau dấu phẩy cố định.", "fixed << setprecision(${1:2})"],
    ["long long", "long long", "Số nguyên 64 bit (tới khoảng 9·10^18).", "long long"],
    ["include", "#include <bits/stdc++.h>", "Gọi toàn bộ thư viện chuẩn.", "#include <bits/stdc++.h>"],
    ["main", "int main() { ... }", "Mẫu chương trình C++.", "#include <bits/stdc++.h>\nusing namespace std;\n\nint main() {\n\tios::sync_with_stdio(false);\n\tcin.tie(nullptr);\n\t$0\n\treturn 0;\n}"],
    ["fastio", "ios::sync_with_stdio(false); cin.tie(nullptr);", "Đọc/in nhanh với cin/cout.", "ios::sync_with_stdio(false);\ncin.tie(nullptr);"],
    ["for", "for (int i = 0; i < n; i++)", "Mẫu vòng lặp for.", "for (int ${1:i} = 0; $1 < ${2:n}; $1++) {\n\t$0\n}"],
    ["while", "while (điều kiện)", "Mẫu vòng lặp while.", "while (${1:dieu_kien}) {\n\t$0\n}"],
    ["if", "if (điều kiện)", "Mẫu rẽ nhánh.", "if (${1:dieu_kien}) {\n\t$0\n}"],
  ],
  sau: {
    "*": [
      ["push_back", "a.push_back(x)", "Thêm x vào cuối vector.", "push_back($0)"],
      ["pop_back", "a.pop_back()", "Xoá phần tử cuối.", "pop_back()"],
      ["size", "a.size()", "Số phần tử (kiểu không dấu, cẩn thận khi trừ).", "size()"],
      ["length", "s.length()", "Độ dài chuỗi.", "length()"],
      ["empty", "a.empty()", "Rỗng hay không.", "empty()"],
      ["begin", "a.begin()", "Vị trí đầu.", "begin()"],
      ["end", "a.end()", "Vị trí sau phần tử cuối.", "end()"],
      ["front", "a.front()", "Phần tử đầu.", "front()"],
      ["back", "a.back()", "Phần tử cuối.", "back()"],
      ["clear", "a.clear()", "Xoá hết.", "clear()"],
      ["insert", "a.insert(vị_trí, x)", "Chèn phần tử.", "insert($0)"],
      ["erase", "a.erase(vị_trí)", "Xoá phần tử hoặc đoạn.", "erase($0)"],
      ["resize", "a.resize(n)", "Đổi số phần tử.", "resize($0)"],
      ["substr", "s.substr(vị_trí, độ_dài)", "Lấy chuỗi con.", "substr($0)"],
      ["find", "s.find(con)", "Vị trí chuỗi con, không có thì string::npos.", "find($0)"],
      ["count", "st.count(x)", "Đếm x trong set/map.", "count($0)"],
      ["first", "p.first", "Phần tử thứ nhất của pair.", "first"],
      ["second", "p.second", "Phần tử thứ hai của pair.", "second"],
    ],
  },
};

const C = {
  tuKhoa: "auto break case char const continue default do double else float for if int long return short signed sizeof static struct switch typedef unsigned void while include",
  goc: [
    ["printf", "printf(\"%d\\n\", x);", "In có định dạng: %d int, %lld long long, %.2f số thực, %s chuỗi, %c kí tự.", "printf(\"$1\", $0);"],
    ["scanf", "scanf(\"%d\", &x);", "Đọc có định dạng. Nhớ dấu & trước tên biến (trừ chuỗi).", "scanf(\"$1\", &$0);"],
    ["strlen", "strlen(s)", "Độ dài chuỗi.", "strlen($0)"],
    ["strcmp", "strcmp(a, b)", "So sánh hai chuỗi: 0 là bằng nhau.", "strcmp($0)"],
    ["strcpy", "strcpy(đích, nguồn)", "Chép chuỗi.", "strcpy($0)"],
    ["abs", "abs(x)", "Giá trị tuyệt đối số nguyên.", "abs($0)"],
    ["sqrt", "sqrt(x)", "Căn bậc hai.", "sqrt($0)"],
    ["pow", "pow(a, b)", "a mũ b (số thực).", "pow($0)"],
    ["memset", "memset(a, 0, sizeof(a));", "Gán cả mảng về 0.", "memset($1, ${2:0}, sizeof($1));"],
    ["qsort", "qsort(a, n, sizeof(a[0]), so_sanh);", "Sắp xếp mảng (cần tự viết hàm so sánh).", "qsort($0);"],
    ["main", "int main() { ... }", "Mẫu chương trình C.", "#include <stdio.h>\n\nint main() {\n\t$0\n\treturn 0;\n}"],
    ["for", "for (int i = 0; i < n; i++)", "Mẫu vòng lặp for.", "for (int ${1:i} = 0; $1 < ${2:n}; $1++) {\n\t$0\n}"],
    ["if", "if (điều kiện)", "Mẫu rẽ nhánh.", "if (${1:dieu_kien}) {\n\t$0\n}"],
  ],
  sau: {},
};

const JAVA = {
  tuKhoa: "boolean break byte case char class continue default do double else extends final float for if import int long new null private public return short static String super switch this true false void while",
  goc: [
    ["System", "System", "Lớp hệ thống: System.out.println(...) để in.", "System"],
    ["sout", "System.out.println(x);", "In ra màn hình rồi xuống dòng.", "System.out.println($0);"],
    ["Scanner", "Scanner sc = new Scanner(System.in);", "Tạo bộ đọc dữ liệu từ bàn phím.", "Scanner ${1:sc} = new Scanner(System.in);"],
    ["Math", "Math", "Thư viện toán: Math.max, Math.sqrt, Math.abs...", "Math"],
    ["Arrays", "Arrays", "Tiện ích mảng: Arrays.sort(a).", "Arrays"],
    ["Integer", "Integer", "Integer.parseInt(s), Integer.MAX_VALUE.", "Integer"],
    ["Long", "Long", "Long.parseLong(s).", "Long"],
    ["ArrayList", "ArrayList<Integer> ds = new ArrayList<>();", "Danh sách động.", "ArrayList<${1:Integer}> ${2:ds} = new ArrayList<>();"],
    ["for", "for (int i = 0; i < n; i++)", "Mẫu vòng lặp for.", "for (int ${1:i} = 0; $1 < ${2:n}; $1++) {\n\t$0\n}"],
    ["if", "if (điều kiện)", "Mẫu rẽ nhánh.", "if (${1:dieu_kien}) {\n\t$0\n}"],
  ],
  sau: {
    out: [
      ["println", "System.out.println(x)", "In rồi xuống dòng.", "println($0)"],
      ["print", "System.out.print(x)", "In, không xuống dòng.", "print($0)"],
      ["printf", "System.out.printf(\"%.2f%n\", x)", "In có định dạng.", "printf($0)"],
    ],
    System: [["out", "System.out", "Luồng in ra màn hình.", "out"], ["in", "System.in", "Luồng đọc từ bàn phím.", "in"]],
    Math: [
      ["max", "Math.max(a, b)", "Lớn hơn.", "max($0)"], ["min", "Math.min(a, b)", "Nhỏ hơn.", "min($0)"],
      ["abs", "Math.abs(x)", "Giá trị tuyệt đối.", "abs($0)"], ["sqrt", "Math.sqrt(x)", "Căn bậc hai.", "sqrt($0)"],
      ["pow", "Math.pow(a, b)", "a mũ b (double).", "pow($0)"], ["floor", "Math.floor(x)", "Làm tròn xuống.", "floor($0)"],
      ["ceil", "Math.ceil(x)", "Làm tròn lên.", "ceil($0)"], ["round", "Math.round(x)", "Làm tròn.", "round($0)"],
      ["PI", "Math.PI", "Số pi.", "PI"],
    ],
    Arrays: [["sort", "Arrays.sort(a)", "Sắp xếp mảng tăng dần.", "sort($0)"], ["fill", "Arrays.fill(a, x)", "Gán mọi phần tử bằng x.", "fill($0)"], ["toString", "Arrays.toString(a)", "Mảng → chuỗi để in.", "toString($0)"]],
    Integer: [["parseInt", "Integer.parseInt(s)", "Chuỗi → int.", "parseInt($0)"], ["MAX_VALUE", "Integer.MAX_VALUE", "Số int lớn nhất (≈ 2.1·10^9).", "MAX_VALUE"], ["MIN_VALUE", "Integer.MIN_VALUE", "Số int nhỏ nhất.", "MIN_VALUE"]],
    Long: [["parseLong", "Long.parseLong(s)", "Chuỗi → long.", "parseLong($0)"], ["MAX_VALUE", "Long.MAX_VALUE", "Số long lớn nhất.", "MAX_VALUE"]],
    "*": [
      ["nextInt", "sc.nextInt()", "Đọc một số int.", "nextInt()"], ["nextLong", "sc.nextLong()", "Đọc một số long.", "nextLong()"],
      ["nextDouble", "sc.nextDouble()", "Đọc một số thực.", "nextDouble()"], ["next", "sc.next()", "Đọc một từ.", "next()"],
      ["nextLine", "sc.nextLine()", "Đọc cả dòng.", "nextLine()"], ["hasNextInt", "sc.hasNextInt()", "Còn số để đọc không.", "hasNextInt()"],
      ["length", "s.length()", "Độ dài chuỗi (mảng thì a.length không có ngoặc).", "length()"],
      ["charAt", "s.charAt(i)", "Kí tự ở vị trí i.", "charAt($0)"], ["substring", "s.substring(đầu, cuối)", "Chuỗi con [đầu, cuối).", "substring($0)"],
      ["split", "s.split(\" \")", "Tách chuỗi.", "split($0)"], ["equals", "s.equals(t)", "So sánh chuỗi (đừng dùng ==).", "equals($0)"],
      ["toUpperCase", "s.toUpperCase()", "Viết hoa.", "toUpperCase()"], ["toLowerCase", "s.toLowerCase()", "Viết thường.", "toLowerCase()"],
      ["add", "ds.add(x)", "Thêm vào danh sách.", "add($0)"], ["get", "ds.get(i)", "Lấy phần tử i.", "get($0)"],
      ["size", "ds.size()", "Số phần tử.", "size()"], ["contains", "x.contains(y)", "Có chứa y không.", "contains($0)"],
    ],
  },
};

const CSHARP = {
  tuKhoa: "bool break case char class const continue default do double else false float for foreach if in int long new null public return static string switch true using var void while",
  goc: [
    ["Console", "Console", "Đọc/in: Console.ReadLine(), Console.WriteLine(...).", "Console"],
    ["cw", "Console.WriteLine(x);", "In rồi xuống dòng.", "Console.WriteLine($0);"],
    ["Math", "Math", "Thư viện toán: Math.Max, Math.Sqrt...", "Math"],
    ["Array", "Array", "Array.Sort(a).", "Array"],
    ["int", "int", "Số nguyên 32 bit. int.Parse(s) đổi chuỗi sang số.", "int"],
    ["long", "long", "Số nguyên 64 bit. long.Parse(s).", "long"],
    ["List", "List<int> ds = new List<int>();", "Danh sách động.", "List<${1:int}> ${2:ds} = new List<$1>();"],
    ["docso", "var a = Console.ReadLine().Split().Select(int.Parse).ToArray();", "Mẫu: đọc một dòng nhiều số (cần using System.Linq).", "var ${1:a} = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();"],
    ["for", "for (int i = 0; i < n; i++)", "Mẫu vòng lặp for.", "for (int ${1:i} = 0; $1 < ${2:n}; $1++)\n{\n\t$0\n}"],
    ["foreach", "foreach (var x in a)", "Duyệt từng phần tử.", "foreach (var ${1:x} in ${2:a})\n{\n\t$0\n}"],
    ["if", "if (điều kiện)", "Mẫu rẽ nhánh.", "if (${1:dieu_kien})\n{\n\t$0\n}"],
  ],
  sau: {
    Console: [["WriteLine", "Console.WriteLine(x)", "In rồi xuống dòng.", "WriteLine($0)"], ["Write", "Console.Write(x)", "In, không xuống dòng.", "Write($0)"], ["ReadLine", "Console.ReadLine()", "Đọc một dòng (chuỗi).", "ReadLine()"]],
    Math: [["Max", "Math.Max(a, b)", "Lớn hơn.", "Max($0)"], ["Min", "Math.Min(a, b)", "Nhỏ hơn.", "Min($0)"], ["Abs", "Math.Abs(x)", "Giá trị tuyệt đối.", "Abs($0)"], ["Sqrt", "Math.Sqrt(x)", "Căn bậc hai.", "Sqrt($0)"], ["Pow", "Math.Pow(a, b)", "a mũ b (double).", "Pow($0)"], ["Round", "Math.Round(x, 2)", "Làm tròn.", "Round($0)"], ["Floor", "Math.Floor(x)", "Làm tròn xuống.", "Floor($0)"], ["Ceiling", "Math.Ceiling(x)", "Làm tròn lên.", "Ceiling($0)"], ["PI", "Math.PI", "Số pi.", "PI"]],
    Array: [["Sort", "Array.Sort(a)", "Sắp xếp mảng.", "Sort($0)"], ["Reverse", "Array.Reverse(a)", "Đảo ngược mảng.", "Reverse($0)"]],
    int: [["Parse", "int.Parse(s)", "Chuỗi → int.", "Parse($0)"], ["MaxValue", "int.MaxValue", "Số int lớn nhất.", "MaxValue"]],
    long: [["Parse", "long.Parse(s)", "Chuỗi → long.", "Parse($0)"], ["MaxValue", "long.MaxValue", "Số long lớn nhất.", "MaxValue"]],
    double: [["Parse", "double.Parse(s)", "Chuỗi → số thực.", "Parse($0)"]],
    string: [["Join", "string.Join(\" \", a)", "Nối các phần tử thành chuỗi.", "Join($0)"]],
    "*": [
      ["Split", "s.Split()", "Tách chuỗi.", "Split($0)"], ["Trim", "s.Trim()", "Bỏ khoảng trắng hai đầu.", "Trim()"],
      ["Length", "s.Length", "Độ dài chuỗi/mảng.", "Length"], ["Count", "ds.Count", "Số phần tử của List.", "Count"],
      ["Add", "ds.Add(x)", "Thêm vào List.", "Add($0)"], ["Contains", "x.Contains(y)", "Có chứa y không.", "Contains($0)"],
      ["Substring", "s.Substring(đầu, độ_dài)", "Chuỗi con.", "Substring($0)"], ["ToUpper", "s.ToUpper()", "Viết hoa.", "ToUpper()"],
      ["ToLower", "s.ToLower()", "Viết thường.", "ToLower()"], ["ToString", "x.ToString()", "Đổi sang chuỗi.", "ToString()"],
      ["Select", "a.Select(...)", "Biến đổi từng phần tử (LINQ).", "Select($0)"], ["ToArray", "x.ToArray()", "Đổi sang mảng.", "ToArray()"],
      ["Sum", "a.Sum()", "Tổng (LINQ).", "Sum()"], ["Max", "a.Max()", "Lớn nhất (LINQ).", "Max()"], ["Min", "a.Min()", "Nhỏ nhất (LINQ).", "Min()"],
    ],
  },
};

const GO = {
  tuKhoa: "break case const continue default else fallthrough for func go if import package range return struct switch type var int int64 float64 string bool true false nil",
  goc: [
    ["fmt", "fmt", "Đọc/in: fmt.Scan, fmt.Println...", "fmt"],
    ["len", "len(x)", "Độ dài chuỗi/mảng/slice.", "len($0)"],
    ["append", "append(s, x)", "Thêm x vào cuối slice: s = append(s, x).", "append($0)"],
    ["make", "make([]int, n)", "Tạo slice có n phần tử.", "make($0)"],
    ["strings", "strings", "Xử lý chuỗi: strings.Split, strings.ToUpper...", "strings"],
    ["strconv", "strconv", "Đổi kiểu: strconv.Atoi, strconv.Itoa.", "strconv"],
    ["sort", "sort", "Sắp xếp: sort.Ints(a).", "sort"],
    ["math", "math", "Toán: math.Sqrt, math.Max...", "math"],
    ["bufio", "bufio", "Đọc/in nhanh: bufio.NewReader(os.Stdin).", "bufio"],
    ["main", "func main() { ... }", "Mẫu chương trình Go.", "package main\n\nimport \"fmt\"\n\nfunc main() {\n\t$0\n}"],
    ["for", "for i := 0; i < n; i++", "Mẫu vòng lặp for.", "for ${1:i} := 0; $1 < ${2:n}; $1++ {\n\t$0\n}"],
    ["if", "if điều kiện", "Mẫu rẽ nhánh.", "if ${1:dieu_kien} {\n\t$0\n}"],
  ],
  sau: {
    fmt: [["Println", "fmt.Println(a, b)", "In, cách nhau dấu cách, rồi xuống dòng.", "Println($0)"], ["Print", "fmt.Print(x)", "In, không xuống dòng.", "Print($0)"], ["Printf", "fmt.Printf(\"%d\\n\", x)", "In có định dạng.", "Printf($0)"], ["Scan", "fmt.Scan(&a, &b)", "Đọc dữ liệu (nhớ dấu &).", "Scan($0)"], ["Sprintf", "fmt.Sprintf(...)", "Định dạng thành chuỗi.", "Sprintf($0)"]],
    strings: [["Split", "strings.Split(s, \" \")", "Tách chuỗi.", "Split($0)"], ["Fields", "strings.Fields(s)", "Tách theo khoảng trắng.", "Fields($0)"], ["ToUpper", "strings.ToUpper(s)", "Viết hoa.", "ToUpper($0)"], ["ToLower", "strings.ToLower(s)", "Viết thường.", "ToLower($0)"], ["Contains", "strings.Contains(s, con)", "Có chứa không.", "Contains($0)"], ["Join", "strings.Join(a, \" \")", "Nối chuỗi.", "Join($0)"], ["TrimSpace", "strings.TrimSpace(s)", "Bỏ khoảng trắng hai đầu.", "TrimSpace($0)"], ["Repeat", "strings.Repeat(s, n)", "Lặp chuỗi n lần.", "Repeat($0)"]],
    strconv: [["Atoi", "strconv.Atoi(s)", "Chuỗi → int (trả 2 giá trị: số, lỗi).", "Atoi($0)"], ["Itoa", "strconv.Itoa(n)", "Số → chuỗi.", "Itoa($0)"]],
    sort: [["Ints", "sort.Ints(a)", "Sắp xếp slice số nguyên.", "Ints($0)"], ["Strings", "sort.Strings(a)", "Sắp xếp slice chuỗi.", "Strings($0)"], ["Slice", "sort.Slice(a, func(i, j int) bool { ... })", "Sắp xếp theo cách tự định nghĩa.", "Slice($0)"]],
    math: [["Sqrt", "math.Sqrt(x)", "Căn bậc hai.", "Sqrt($0)"], ["Max", "math.Max(a, b)", "Lớn hơn (float64).", "Max($0)"], ["Min", "math.Min(a, b)", "Nhỏ hơn (float64).", "Min($0)"], ["Abs", "math.Abs(x)", "Giá trị tuyệt đối (float64).", "Abs($0)"], ["Pow", "math.Pow(a, b)", "a mũ b.", "Pow($0)"], ["Pi", "math.Pi", "Số pi.", "Pi"]],
    bufio: [["NewReader", "bufio.NewReader(os.Stdin)", "Bộ đọc nhanh.", "NewReader($0)"], ["NewWriter", "bufio.NewWriter(os.Stdout)", "Bộ in nhanh (nhớ Flush).", "NewWriter($0)"]],
  },
};

const DU_LIEU = { python: PY, cpp: CPP, c: C, java: JAVA, csharp: CSHARP, go: GO };

// ---------- Jedi cho Python (worker riêng, tải khi cần) ----------
let jw = null, jedSan = false, jId = 0;
const choJedi = new Map();
/** Bắt đầu tải Jedi sớm (gọi khi mở trình soạn Python) để lúc em gõ là đã sẵn sàng. */
export function khoiDongJedi() {
  if (jw) return;
  try { jw = new Worker("/goi-y-python-worker.js"); } catch { return; }
  jw.onmessage = e => {
    if (e.data.loai === "san-sang") { jedSan = true; return; }
    const f = choJedi.get(e.data.id);
    if (f) { choJedi.delete(e.data.id); f(e.data); }
  };
}
function hoiJedi(viec, code, dong, cot, ten) {
  khoiDongJedi();
  if (!jw) return Promise.resolve(null);
  return new Promise(xong => {
    const id = ++jId;
    // Jedi chưa tải xong thì không bắt em chờ: trả danh sách có sẵn trước, gõ tiếp sẽ có thêm.
    const t = setTimeout(() => { choJedi.delete(id); xong(null); }, jedSan ? 2000 : 150);
    choJedi.set(id, d => { clearTimeout(t); xong(d.loi ? null : d.kq); });
    jw.postMessage({ id, viec, code, dong, cot, ten });
  });
}

let daDangKy = false;
/** Gắn gợi ý vào Monaco (một lần). JavaScript đã có gợi ý đầy đủ sẵn trong Monaco nên không thêm. */
export function dangKyGoiY(monaco) {
  if (daDangKy) return;
  daDangKy = true;
  const K = monaco.languages.CompletionItemKind;
  const SNIP = monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet;
  const laMau = chen => /\$\{?\d/.test(chen);
  const KIEU_JEDI = { module: K.Module, class: K.Class, function: K.Function, instance: K.Variable, statement: K.Variable,
    keyword: K.Keyword, param: K.Variable, property: K.Property, path: K.File };

  for (const [ngonNgu, dl] of Object.entries(DU_LIEU)) {
    const tuKhoa = [...new Set(dl.tuKhoa.split(/\s+/))];
    const tatCa = [...dl.goc, ...Object.values(dl.sau).flat()];

    monaco.languages.registerCompletionItemProvider(ngonNgu, {
      triggerCharacters: [".", " "],
      async provideCompletionItems(model, vt) {
        const tu = model.getWordUntilPosition(vt);
        const vung = { startLineNumber: vt.lineNumber, endLineNumber: vt.lineNumber, startColumn: tu.startColumn, endColumn: tu.endColumn };
        const dongTruoc = model.getLineContent(vt.lineNumber).slice(0, vt.column - 1);
        const truoc = dongTruoc.slice(0, tu.startColumn - 1);
        // Sau dấu chấm: trước dấu chấm là tên (math.), lời gọi hàm (input().), chỉ số (a[0].) hoặc chuỗi (' '.)
        const cham = /([A-Za-z_]\w*|[)\]'"])\s*\.\s*$/.exec(truoc);
        const trongImport = ngonNgu === "python" && /^\s*(from\s+[\w.]*(\s+import\s+[\w\s,]*)?|import\s+[\w.,\s]*)$/.test(dongTruoc);
        // Dấu cách chỉ mở gợi ý trong câu import (import ␣, from x import ␣), còn lại gõ cách bình thường.
        if (/\s$/.test(dongTruoc) && !trongImport && !tu.word) return { suggestions: [] };
        const muc = (m, loai) => {
          const [ten, cuPhap, giaiThich, chen] = m;
          const noiDung = chen ?? ten;
          return {
            label: { label: ten, description: cuPhap }, kind: loai ?? (laMau(noiDung) && noiDung.includes("\n") ? K.Snippet : noiDung.endsWith("($0)") || noiDung.endsWith("()") ? K.Function : K.Module),
            detail: cuPhap, documentation: { value: giaiThich + "\n\n```\n" + cuPhap + "\n```" },
            insertText: noiDung, insertTextRules: laMau(noiDung) ? SNIP : undefined,
            range: vung, sortText: (loai === K.Keyword ? "2" : "1") + ten,
          };
        };
        const coSan = trongImport ? [] : cham
          ? (dl.sau[/^\w+$/.test(cham[1]) ? cham[1] : "*"] ?? dl.sau["*"] ?? []).map(m => muc(m))
          : [...dl.goc.map(m => muc(m)), ...tuKhoa.map(t => muc([t, "từ khoá", "Từ khoá của ngôn ngữ."], K.Keyword))];
        if (ngonNgu !== "python") return { suggestions: coSan };

        // Python: thêm gợi ý đầy đủ của Jedi (mọi thư viện chuẩn, mọi phương thức, import...).
        const jedi = await hoiJedi("goi-y", model.getValue(), vt.lineNumber, vt.column - 1);
        if (!jedi) return { suggestions: coSan, incomplete: !jedSan };
        const theoTen = new Map(coSan.map(x => [x.label.label, x]));
        const ketQua = cham && jedi.length ? [] : [...coSan];   // sau dấu chấm: tin Jedi (biết đúng kiểu), mục có sẵn chỉ để lấy lời giải thích
        for (const [ten, kieu, moTa, taiLieu] of jedi) {
          const vn = theoTen.get(ten);
          if (vn) { if (cham) ketQua.push(vn); continue; }
          const laHam = (kieu === "function" || kieu === "class") && !trongImport;
          ketQua.push({
            label: { label: ten, description: moTa }, kind: KIEU_JEDI[kieu] ?? K.Text, detail: moTa,
            documentation: taiLieu ? { value: "```\n" + taiLieu + "\n```" } : undefined,
            insertText: laHam ? `${ten}($0)` : ten, insertTextRules: laHam ? SNIP : undefined,
            range: vung, sortText: (ten.startsWith("_") ? "3" : "1") + ten,
            jedi: { code: model.getValue(), dong: vt.lineNumber, cot: vt.column - 1 },
          });
        }
        return { suggestions: ketQua };
      },
      // Mục của Jedi chưa có tài liệu: lấy khi em chọn tới mục đó.
      async resolveCompletionItem(item) {
        if (item.documentation || !item.jedi) return item;
        const doc = await hoiJedi("tai-lieu", item.jedi.code, item.jedi.dong, item.jedi.cot, item.label.label);
        if (doc) item.documentation = { value: "```\n" + doc + "\n```" };
        return item;
      },
    });

    // Gợi ý tham số: gõ "print(" thì hiện cú pháp và giải thích. Python: hàm không có trong danh sách thì hỏi Jedi.
    monaco.languages.registerSignatureHelpProvider(ngonNgu, {
      signatureHelpTriggerCharacters: ["(", ","], signatureHelpRetriggerCharacters: [","],
      async provideSignatureHelp(model, vt) {
        const dong = model.getLineContent(vt.lineNumber).slice(0, vt.column - 1);
        let sau = 0, mo = -1, phay = 0;
        for (let i = dong.length - 1; i >= 0; i--) {
          const c = dong[i];
          if (c === ")") sau++;
          else if (c === "(") { if (sau === 0) { mo = i; break; } sau--; }
          else if (c === "," && sau === 0) phay++;
        }
        if (mo < 0) return null;
        const ten = /([A-Za-z_][\w]*)\s*$/.exec(dong.slice(0, mo))?.[1];
        const m = ten && tatCa.find(x => x[0] === ten && x[1].includes("("));
        if (m) {
          const thamSo = (/\(([^)]*)\)/.exec(m[1])?.[1] ?? "").split(",").map(s => s.trim()).filter(Boolean);
          return {
            value: { signatures: [{ label: m[1], documentation: m[2], parameters: thamSo.map(t => ({ label: t })) }],
              activeSignature: 0, activeParameter: Math.min(phay, Math.max(0, thamSo.length - 1)) },
            dispose() { },
          };
        }
        if (ngonNgu !== "python") return null;
        const ck = await hoiJedi("chu-ky", model.getValue(), vt.lineNumber, vt.column - 1);
        if (!ck) return null;
        const [nhan, thamSo, viTri, doc] = ck;
        return {
          value: { signatures: [{ label: nhan, documentation: doc || undefined, parameters: thamSo.filter(t => nhan.includes(t)).map(t => ({ label: t })) }],
            activeSignature: 0, activeParameter: viTri },
          dispose() { },
        };
      },
    });
  }
}
