import json, random
random.seed(1204)
ND_CHI = ["Mua but", "Mua vo", "Mua nuoc", "In anh", "Thue xe", "Mua hoa", "Mua bang ron",
          "Sua quat", "Mua phan", "Mua banh keo", "Trang tri lop", "Photo de cuong"]
ND_THU = ["Thu quy lop", "Nha truong ho tro", "Ban giay vun", "Phu huynh ung ho"]
def mk(gd):
    return f"{len(gd)}\n" + "".join(f"{i}|{l}|{nd}|{t}\n" for i, (l, nd, t) in enumerate(gd, 1))
tests = []
tests.append(mk([("CHI", "Mua but", 5000)]))
tests.append(mk([("THU", "Thu quy lop", 300000)]))
tests.append(mk([("CHI", "Mua vo", 40000), ("CHI", "Mua nuoc", 40000)]))   # bang nhau -> truoc
tests.append(mk([("CHI", "Mua hoa", 10000), ("CHI", "In anh", 90000), ("CHI", "Thue xe", 90000)]))
tests.append(mk([("THU", "Thu quy lop", 900000), ("CHI", "Mua phan", 20000)]))  # THU lon hon khong tinh
tests.append(mk([("THU", "Ban giay vun", 50000), ("CHI", "Sua quat", 150000), ("THU", "Phu huynh ung ho", 1000000)]))
tests.append(mk([("CHI", "Mua banh keo", 1)]))
tests.append(mk([("THU", random.choice(ND_THU), random.randint(1, 1000) * 1000) for _ in range(100)]))
tests.append(mk([("CHI", "Mua nuoc", 25000)] * 100))
g = [("CHI", random.choice(ND_CHI), random.randint(1, 500) * 1000) for _ in range(99)] + [("CHI", "Thue xe", 999000)]
tests.append(mk(g))
g = [("CHI", "Thue xe", 999000)] + [("CHI", random.choice(ND_CHI), random.randint(1, 999) * 1000) for _ in range(99)]
tests.append(mk(g))
for k in range(7):
    n = random.choice([random.randint(2, 12), random.randint(40, 100)])
    g = []
    for _ in range(n):
        if random.random() < 0.35:
            g.append(("THU", random.choice(ND_THU), random.randint(10, 2000) * 1000))
        else:
            g.append(("CHI", random.choice(ND_CHI), random.randint(1, 600) * 1000))
    tests.append(mk(g))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
