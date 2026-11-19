import json, random
random.seed(1006)
TEN = ["An", "Anh", "Binh", "Bao", "Chi", "Cuong", "Dung", "Duc", "Em", "Giang", "Ha", "Hai",
       "Hoa", "Huy", "Khanh", "Lan", "Linh", "Long", "Mai", "Minh", "Nam", "Ngoc", "Phuc",
       "Quan", "Son", "Tam", "Thao", "Trang", "Tuan", "Vy", "Xuan", "Yen"]
TEN += [a + b for a in ("Bao", "Gia", "Kim", "Minh", "Thanh") for b in ("An", "Chau", "Khoa", "Ngan", "Phuong", "Thu", "Vinh", "Huong", "Tri", "Quang", "Hien", "Long", "Tam", "Son")]
assert len(set(TEN)) >= 100


def t(rows):
    return f"{len(rows)}\n" + "".join(f"{a},{b}\n" for a, b in rows)


tests = [
    t([("An", 0)]),
    t([("Binh", 1000)]),
    t([("Binh", 50), ("An", 50)]),
    t([("An", 10), ("Binh", 20)]),
    t([("Chi", 70), ("An", 80), ("Binh", 90)]),
    t([("Chi", 5), ("Binh", 5), ("An", 5)]),
    t([("Dung", 0), ("Chi", 0), ("Binh", 0), ("An", 0)]),
    t([("Em", 1000), ("Dung", 999), ("Chi", 1000), ("Binh", 1), ("An", 999)]),
    t([("Anh", 60), ("An", 60), ("Bao", 60), ("Binh", 100)]),
    t([("Lan", 9), ("Minh", 10), ("Nam", 100), ("Hoa", 80)]),
    t([("Son", 40), ("Tam", 30), ("Vy", 20), ("Yen", 50), ("Xuan", 50)]),
]
r = random.Random(29)
for n, hi in ((7, 1000), (15, 20), (30, 1000), (60, 5), (100, 1000), (100, 3), (100, 1000)):
    names = r.sample(TEN, n)
    tests.append(t([(x, r.randint(0, hi)) for x in names]))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
