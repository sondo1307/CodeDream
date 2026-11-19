import json, random
random.seed(1004)
TEN = ["An", "Anh", "Binh", "Bao", "Chi", "Cuong", "Dung", "Duc", "Em", "Giang", "Ha", "Hai",
       "Hoa", "Huy", "Khanh", "Lan", "Linh", "Long", "Mai", "Minh", "Nam", "Ngoc", "Phuc",
       "Quan", "Son", "Tam", "Thao", "Trang", "Tuan", "Vy", "Xuan", "Yen"]


def t(rows):
    return f"{len(rows)}\n" + "".join(f"{a},{b}\n" for a, b in rows)


tests = [
    t([("An", 0)]),
    t([("Binh", 10000)]),
    t([("An", 5), ("An", 5), ("An", 5)]),
    t([("Chi", 10), ("Binh", 20), ("An", 30)]),
    t([("An", 0), ("Anh", 0), ("Binh", 0)]),
    t([("Minh", 300), ("Minh", 100), ("Minh", 200), ("Lan", 0)]),
    t([("Zung", 1), ("Yen", 2), ("Xuan", 3), ("An", 4)]),
    t([("Hoa", 9999), ("Hoa", 10000), ("Huy", 10000), ("Hoa", 0)]),
    t([("Nam", 0), ("Nam", 0), ("Nam", 1)]),
]
r = random.Random(17)
for n, k, hi in ((8, 3, 100), (20, 5, 1000), (50, 10, 10000), (200, 32, 10000),
                 (500, 2, 10000), (1000, 32, 10000), (1000, 1, 10000), (1000, 32, 50),
                 (999, 20, 10000)):
    names = r.sample(TEN, k)
    rows = [(r.choice(names), r.randint(0, hi)) for _ in range(n)]
    tests.append(t(rows))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
