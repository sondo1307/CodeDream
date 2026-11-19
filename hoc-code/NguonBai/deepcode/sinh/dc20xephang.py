import json, random
random.seed(2003)
TEN = ["An", "Binh", "Chi", "Dung", "Giang", "Ha", "Hai", "Hoa", "Hung", "Khanh", "Khoa",
       "Lan", "Linh", "Long", "Mai", "Minh", "Nam", "Nga", "Ngoc", "Nhung", "Phuc", "Phuong",
       "Quang", "Quan", "Son", "Tam", "Thao", "Thu", "Trang", "Tuan", "Uyen", "Viet", "Vy", "Yen"]
AM = ["B", "C", "D", "G", "H", "K", "L", "M", "N", "Ph", "S", "T", "Th", "Tr", "V", "X", "Kh", "Ng", "Nh", "Ch"]
VAN = ["a", "an", "anh", "ao", "at", "inh", "oan", "ong", "u", "uan", "uong", "uyen", "y", "iet", "ai", "am", "ang", "ien", "uc", "ung"]
def nhieu_ten(n):
    s = list(TEN)
    while len(s) < n:
        t = random.choice(AM) + random.choice(VAN)
        if t not in s:
            s.append(t)
    random.shuffle(s)
    return s[:n]
def bo(ds):
    return f"{len(ds)}\n" + "".join(f"{t} {d}\n" for t, d in ds)
tests = [bo([("An", 0)]), bo([("Binh", 100)]),
         bo([("Minh", 50), ("Lan", 50)]),
         bo([("Bao", 70), ("An", 70), ("Anh", 70), ("Ba", 70)]),
         bo([("Hoa", 10), ("Lan", 20), ("Mai", 30), ("Nam", 40), ("Tuan", 50)]),
         bo([("Yen", 100), ("Vy", 90), ("Tam", 80)]),
         bo([("Ha", 0), ("Hai", 100), ("Hanh", 0), ("Han", 100)])]
for n, lo, hi in [(8, 0, 100), (12, 60, 70), (20, 0, 100), (35, 90, 100), (60, 0, 100),
                  (100, 0, 100), (100, 40, 45), (100, 0, 100), (50, 100, 100), (15, 0, 5)]:
    ten = nhieu_ten(n)
    tests.append(bo([(t, random.randint(lo, hi)) for t in ten]))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
