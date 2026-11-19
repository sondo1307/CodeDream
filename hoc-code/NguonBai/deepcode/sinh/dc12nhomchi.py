import json, random
random.seed(1205)
ND = ["Mua but", "Mua nuoc", "In anh", "Mua hoa", "Thue xe", "Mua vo", "Mua phan",
      "Sua quat", "Mua banh keo", "Photo de cuong", "Trang tri lop", "Mua bong"]
def mk(g):
    return f"{len(g)}\n" + "".join(f"{nd}|{t}\n" for nd, t in g)
tests = []
tests.append(mk([("Mua but", 1)]))
tests.append(mk([("In anh", 1000000)]))
tests.append(mk([("Mua nuoc", 10000), ("Mua nuoc", 10000), ("Mua nuoc", 10000)]))
tests.append(mk([("Mua vo", 5000), ("Mua but", 3000), ("Mua phan", 2000)]))       # tat ca khac nhau
tests.append(mk([("Mua hoa", 1000), ("Thue xe", 2000), ("Mua hoa", 3000), ("Thue xe", 4000), ("Mua hoa", 5000)]))
tests.append(mk([("Mua bong", 7000), ("In anh", 8000), ("In anh", 9000), ("Mua bong", 1000), ("Sua quat", 50000)]))
tests.append(mk([("Mua but", 1000000)] * 100))
tests.append(mk([(f"Khoan {i}", i * 1000) for i in range(1, 101)]))
tests.append(mk([(random.choice(ND), random.randint(1, 1000) * 1000) for _ in range(100)]))
tests.append(mk([(ND[i % 2], random.randint(1, 100) * 500) for i in range(100)]))
for k in range(8):
    n = random.choice([random.randint(2, 10), random.randint(20, 100)])
    pool = random.sample(ND, random.randint(2, len(ND)))
    tests.append(mk([(random.choice(pool), random.randint(1, 200) * 1000) for _ in range(n)]))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
