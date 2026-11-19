import json, random

random.seed(808)
NAMES = ["An", "Anh", "Binh", "Chi", "Dung", "Giang", "Hoa", "Huy", "Khanh", "Lan",
         "Linh", "Mai", "Minh", "Nam", "Phuong", "Quang", "Son", "Tam", "Tuan", "Vy"]


def mk(names):
    return str(len(names)) + "\n" + "".join(x + "\n" for x in names)


tests = []
tests.append(mk(["Hoa"]))
tests.append(mk(["Nam", "An"]))  # hoa 1-1, chon An
tests.append(mk(["Tuan", "Tuan"]))
tests.append(mk(["Vy", "Son", "Mai", "Lan"]))  # tat ca 1 phieu
tests.append(mk(["Minh", "Lan", "Minh", "Lan", "Hoa"]))
tests.append(mk(["Anh", "An", "Anh", "An"]))  # An < Anh
tests.append(mk(["Binh", "Chi", "Chi", "Binh", "Chi"]))
tests.append(mk(["Quang"] * 100))
v = ["Tuan"] * 50 + ["Linh"] * 50
random.shuffle(v)
tests.append(mk(v))  # hoa 50-50
v = [NAMES[i % 20] for i in range(100)]
random.shuffle(v)
tests.append(mk(v))  # 20 nguoi moi nguoi 5 phieu
for n, k in [(10, 3), (25, 4), (50, 6), (80, 10), (100, 20), (100, 5), (67, 8)]:
    pool = random.sample(NAMES, k)
    tests.append(mk([random.choice(pool) for _ in range(n)]))
v = ["Mai"] * 34 + ["Khanh"] * 33 + ["Huy"] * 33
random.shuffle(v)
tests.append(mk(v))
print(json.dumps(tests))
