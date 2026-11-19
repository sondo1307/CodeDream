import json, random
random.seed(1706)
PUB = ['6\nMinh 90\nAn 120\nBinh 90\nChi 150\nDung 60\nHoa 40\n', '2\nTuan 10\nLan 10\n']
POOL = ["An", "Anh", "Bao", "Binh", "Chi", "Cuong", "Dung", "Duc", "Giang", "Ha", "Hai", "Hanh",
        "Hieu", "Hoa", "Hung", "Huy", "Khanh", "Khoa", "Lan", "Linh", "Long", "Mai", "Minh", "My",
        "Nam", "Nga", "Ngoc", "Nhi", "Phong", "Phuc", "Quan", "Quang", "Son", "Tam", "Thao", "Thu",
        "Trang", "Trung", "Tuan", "Tu", "Uyen", "Viet", "Vy", "Yen", "Xuan", "Hoang", "Thanh", "Dat"]
tests = []
def add(rows):
    assert 1 <= len(rows) <= 100
    names = [r[0] for r in rows]
    assert len(set(names)) == len(names)
    for nm, sc in rows:
        assert nm.isalpha() and nm.isascii() and nm[0].isupper() and nm[1:].islower() and sc >= 0
    s = f"{len(rows)}\n" + "".join(f"{a} {b}\n" for a, b in rows)
    if s not in tests and s not in PUB:
        tests.append(s)
def names(k):
    out = list(POOL)
    while len(out) < k:  # tạo thêm tên dạng Viết hoa chữ đầu
        t = random.choice(POOL) + random.choice(POOL).lower()
        if t not in out:
            out.append(t)
    return random.sample(out, k)
add([("Nam", 0)])
add([("Minh", 100), ("An", 50)])
add([("Binh", 5), ("An", 5), ("Chi", 5)])
add([("Hoa", 70), ("Lan", 80), ("Mai", 90), ("Nga", 100), ("Yen", 60)])
add([("Tu", 10), ("Tuan", 10), ("Tam", 10), ("Thu", 10), ("Thao", 10), ("Trang", 10), ("Trung", 10)])
add([("An", 1), ("Anh", 1), ("Bao", 2), ("Binh", 2), ("Chi", 3), ("Cuong", 3)])
add([("Viet", 0), ("Vy", 0), ("Uyen", 0), ("Yen", 0), ("Xuan", 0), ("An", 0)])
add([("Khoa", 1000000), ("Khanh", 999999), ("Long", 1000000), ("Linh", 0), ("Hung", 999999), ("Huy", 5)])
add([("Dung", 40), ("Dat", 40), ("Duc", 40), ("Giang", 50), ("Ha", 30), ("Hai", 40)])
while len(tests) < 14:
    k = random.randint(3, 20)
    add(list(zip(names(k), [random.randint(0, 30) for _ in range(k)])))
for hi in (5, 1000, 10**6):
    add(list(zip(names(100), [random.randint(0, hi) for _ in range(100)])))
add(list(zip(names(100), [7] * 100)))
print(json.dumps(tests))
