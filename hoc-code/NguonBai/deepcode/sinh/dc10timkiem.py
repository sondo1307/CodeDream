import json, random
random.seed(1005)
TEN = ["An", "Binh", "Chi", "Dung", "Lan", "Minh", "Nam", "Hoa"]
VIEC = ["dang nhap", "thoat game", "dat {} diem", "mua vat pham", "len cap {}", "gui tin nhan",
        "bi mat ket noi", "vao phong choi", "thang tran", "thua tran"]


def dong(r):
    v = r.choice(VIEC)
    if "{}" in v:
        v = v.format(r.randint(1, 100))
    ten = r.choice(TEN)
    if r.random() < 0.2:
        ten = ten.upper()
    elif r.random() < 0.2:
        ten = ten.lower()
    return f"{ten} {v}"


def t(lines, key):
    return f"{len(lines)}\n" + "".join(x + "\n" for x in lines) + key + "\n"


tests = [
    t(["An dang nhap"], "an"),
    t(["An dang nhap"], "Binh"),
    t(["Chi thang tran", "Dung thua tran"], "TRAN"),
    t(["Chi thang tran", "Dung thua tran"], "hoa"),
    t(["Binh dat 50 diem", "binh thoat game", "BINH mua vat pham"], "bInH"),
    t(["Hoa vao phong choi", "Lan len cap 5"], "an"),
    t(["Nam dang nhap", "Nam thoat game", "Minh dang nhap"], "dang nhap"),
    t(["Error 404", "Loi 500", "OK 200"], "0"),
    t(["Minh len cap 10", "Minh len cap 1", "Lan len cap 100"], "cap 10"),
    t(["abc", "ABC", "aBc", "xyz"], "ABC"),
    t(["Server khoi dong", "Server tat"], "server khoi dong lai"),
    t(["An dang nhap", "An dang nhap", "An dang nhap"], "An dang nhap"),
]
r = random.Random(23)
for n, key in ((10, "dang"), (25, "minh"), (50, "TRAN"), (100, "an"), (100, "zz"), (100, "diem"),
               (80, "LEN CAP 1")):
    tests.append(t([dong(r) for _ in range(n)], key))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
