import json, random
random.seed(1805)
PUB = {"5\nAn 120\nBinh 300\nChi 120\nDung 90\nEm 300\n"}
TEN = ["An", "Anh", "Bao", "Binh", "Chi", "Cuong", "Dung", "Dat", "Em", "Giang", "Ha", "Hai", "Hoa",
       "Hung", "Huy", "Khanh", "Khoa", "Lan", "Linh", "Long", "Mai", "Minh", "My", "Nam", "Nga",
       "Ngoc", "Nhi", "Phong", "Phuc", "Quan", "Quang", "Son", "Tam", "Thao", "Thu", "Trang", "Tuan",
       "Uyen", "Viet", "Vy", "Xuan", "Yen"]
def ten_ds(k):
    # ten khac nhau; tao them bang cach ghep neu can
    ds = list(TEN)
    for a in TEN:
        for b in TEN:
            ds.append(a + b.lower())
    random.shuffle(ds)
    return ds[:k]
def s(rows):
    return f"{len(rows)}\n" + "".join(f"{t} {d}\n" for t, d in rows)
out = [
    s([("Minh", 0)]),
    s([("Lan", 100000), ("Hoa", 5)]),
    s([("Hoa", 7), ("Lan", 7)]),                      # 2 ban bang diem
    s([("Tuan", 50), ("Son", 50), ("An", 50)]),        # 3 ban bang diem
    s([("Vy", 10), ("An", 20), ("Khoa", 30)]),
    s([("Anh", 90), ("An", 90), ("Ha", 90), ("Bao", 90)]),   # An < Anh
    s([("Dat", 1), ("Dung", 99999), ("Em", 100000), ("Giang", 0), ("Ha", 100000)]),
    s([("Yen", 0), ("Xuan", 0), ("Mai", 0), ("Long", 0)]),
    s([("Quan", 300), ("Quang", 200), ("Phuc", 200), ("Phong", 100), ("Nam", 200)]),  # hang 2-4 bang diem
]
names = ten_ds(100)
out.append(s([(names[i], random.randint(0, 100000)) for i in range(100)]))
names = ten_ds(100)
out.append(s([(names[i], random.choice([500, 1000, 1000])) for i in range(100)]))
names = ten_ds(100)
out.append(s([(names[i], 0) for i in range(100)]))
while len(out) < 18:
    n = random.randint(1, 30)
    names = ten_ds(n)
    hi = random.choice([10, 1000, 100000])
    x = s([(names[i], random.randint(0, hi)) for i in range(n)])
    if x not in out and x not in PUB:
        out.append(x)
print(json.dumps(out))
