import json, random, string
random.seed(1105)

TEN = ["An", "Binh", "Chi", "Dung", "Giang", "Ha", "Hai", "Hoa", "Huy", "Khanh", "Khoa", "Lan",
       "Linh", "Long", "Mai", "Minh", "My", "Nam", "Ngoc", "Nhi", "Phong", "Phuc", "Quan", "Quynh",
       "Son", "Tam", "Thao", "Thu", "Trang", "Tuan", "Uyen", "Viet", "Vy", "Xuan", "Yen"]

def ten_moi(dung):
    while True:
        t = random.choice(TEN) + random.choice(["", "", str(random.randint(1, 99))])
        if t not in dung:
            return t

def make(n, q, p_co=0.6, cho=None, hoi=None):
    if cho is None:
        dung = set(); cho = []
        for _ in range(n):
            t = ten_moi(dung); dung.add(t); cho.append((t, random.randint(0, 10)))
    names = [t for t, _ in cho]
    if hoi is None:
        hoi = []
        for _ in range(q):
            if random.random() < p_co:
                hoi.append(random.choice(names))
            else:
                hoi.append(ten_moi(set(names)))
    s = f"{len(cho)}\n" + "".join(f"{t} {d}\n" for t, d in cho)
    return s + f"{len(hoi)}\n" + "".join(h + "\n" for h in hoi)

cases = [
    make(0, 0, cho=[("An", 0)], hoi=["An"]),
    make(0, 0, cho=[("An", 10)], hoi=["Binh"]),
    make(0, 0, cho=[("Lan", 7), ("Minh", 8)], hoi=["Minh", "Minh", "Lan", "Lan"]),
    make(0, 0, cho=[("Hoa", 5), ("Tuan", 0), ("Vy", 10)], hoi=["Khoa", "Nam", "Thu"]),
    make(0, 0, cho=[("Son", 6), ("Son2", 9)], hoi=["Son2", "Son", "Son3"]),
    make(1, 1, p_co=0.0),
    make(100, 100, p_co=1.0),
    make(100, 100, p_co=0.0),
    make(100, 100),
    make(100, 50),
]
for n, q in [(5, 5), (10, 15), (20, 10), (3, 30), (50, 60), (8, 1), (30, 30), (70, 40)]:
    cases.append(make(n, q))
print(json.dumps(cases))
