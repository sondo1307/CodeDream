import json, random
random.seed(903)
TEN = ["An", "Binh", "Chi", "Dung", "Giang", "Hoa", "Huy", "Khanh", "Lan", "Linh", "Long",
       "Mai", "Minh", "Nam", "Ngoc", "Phuc", "Quan", "Son", "Tam", "Thao", "Trang", "Tu",
       "Uyen", "Viet", "Yen", "Bao", "Duc", "Hai", "Kien", "Nhi"]

def fmt(x):
    # x là số nguyên lần 0.01 (đơn vị: phần trăm điểm)
    if x % 100 == 0:
        return str(x // 100)
    if x % 10 == 0:
        return f"{x // 100}.{(x // 10) % 10}"
    return f"{x // 100}.{x % 100:02d}"

def test(ds):
    return f"{len(ds)}\n" + "".join(f"{t} {fmt(d)}\n" for t, d in ds)

def ngau(n, buoc=10):
    ds = []
    for i in range(n):
        ds.append((random.choice(TEN), random.randint(0, 1000 // buoc) * buoc))
    return ds

tests = [
    test([("An", 1000)]),
    test([("Binh", 0)]),
    test([("Chi", 800)]),
    test([("Dung", 650)]),
    test([("Giang", 500)]),
    test([("Hoa", 799), ("Huy", 649), ("Khanh", 499), ("Lan", 801), ("Linh", 651), ("Long", 501)]),
    test([("Mai", 790), ("Minh", 640), ("Nam", 490), ("Ngoc", 810), ("Phuc", 660), ("Quan", 510)]),
    test([("Son", 0), ("Tam", 500), ("Thao", 650), ("Trang", 800), ("Tu", 1000)]),
    test([("Uyen", 750), ("Viet", 825), ("Yen", 575), ("Bao", 325)]),
    test([("Duc", 900), ("Hai", 950), ("Kien", 850)]),
    test([("Nhi", 300), ("An", 100), ("Binh", 450)]),
    test([(TEN[i % len(TEN)], [1000, 800, 799, 650, 649, 500, 499, 0][i % 8]) for i in range(50)]),
]
for n, b in [(2, 10), (5, 10), (8, 1), (10, 50), (20, 10), (35, 1), (50, 10), (50, 1)]:
    tests.append(test(ngau(n, b)))
print(json.dumps(tests))
