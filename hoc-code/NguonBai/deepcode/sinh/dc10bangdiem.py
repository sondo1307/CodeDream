import json, random
random.seed(1003)
TEN = ["An", "Binh", "Chi", "Dung", "Em", "Giang", "Hoa", "Huy", "Khanh", "Lan", "Long",
       "Minh", "Nam", "Ngoc", "Phuc", "Quan", "Son", "Tam", "Thao", "Trang", "Tuan", "Vy"]


def t(rows):
    return f"{len(rows)}\n" + "".join(f"{a},{b}\n" for a, b in rows)


tests = [
    t([("An", 85)]),
    t([("Binh", 0)]),
    t([("Chi", 100)]),
    t([("An", 0), ("Binh", 0), ("Chi", 0)]),
    t([("An", 100), ("Binh", 100)]),
    t([("An", 50), ("Binh", 70), ("Chi", 70), ("Dung", 60)]),
    t([("Minh", 10), ("Lan", 20), ("Nam", 30)]),
    t([("Hoa", 99), ("Huy", 98), ("Vy", 100)]),
    t([("Son", 33), ("Tam", 33), ("Lan", 34)]),
    t([("An", 1), ("Binh", 2), ("Chi", 2), ("Dung", 2), ("Em", 2), ("Giang", 2), ("Hoa", 2), ("Huy", 2)]),
    t([("Long", 7), ("Ngoc", 0), ("Quan", 7)]),
]
r = random.Random(13)
for n in (5, 12, 25, 40, 60, 100, 100, 100):
    rows = [(r.choice(TEN), r.randint(0, 100)) for _ in range(n)]
    tests.append(t(rows))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
