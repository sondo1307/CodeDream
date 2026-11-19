import json, random
random.seed(1104)

TEN = ["An", "Binh", "Chi", "Dung", "Giang", "Ha", "Hai", "Hoa", "Huy", "Khanh", "Khoa", "Lan",
       "Linh", "Long", "Mai", "Minh", "My", "Nam", "Ngoc", "Nhi", "Phong", "Phuc", "Quan", "Quynh",
       "Son", "Tam", "Thao", "Thu", "Trang", "Tuan", "Uyen", "Viet", "Vy", "Xuan", "Yen", "Bao",
       "Duc", "Hieu", "Kien", "Loan", "Ngan", "Oanh", "Phat", "Sang", "Tai", "Thinh", "Tien", "Trung",
       "Vinh", "Hung"]
SAI = ["ba", "mot", "2.5", "abc", "hang1", "x", "nhat", "1.0", "?", "hai muoi"]

def make(n, q, qs=None):
    ds = random.sample(TEN, n)
    if qs is None:
        qs = []
        for _ in range(q):
            r = random.random()
            if r < 0.6:
                qs.append(str(random.randint(1, n)))
            elif r < 0.8:
                qs.append(str(random.choice([0, -1, n + 1, n + random.randint(1, 100), -random.randint(2, 50)])))
            else:
                qs.append(random.choice(SAI))
    return " ".join(ds) + "\n" + str(len(qs)) + "\n" + "".join(x + "\n" for x in qs)

cases = [
    make(1, 0, ["1"]),
    make(1, 0, ["2", "0", "1", "mot"]),
    make(50, 0, ["1", "50", "51", "0", "-1", "25"]),
    make(3, 0, ["abc"]),
    make(5, 0, ["6"]),
    make(4, 0, ["-4", "4", "3", "2", "1"]),
    make(2, 0, ["x", "1.0", "?", "2"]),
]
for n, q in [(50, 50), (50, 50), (10, 50), (1, 50), (7, 12), (20, 30), (30, 8),
             (15, 20), (3, 10), (40, 45), (6, 6)]:
    cases.append(make(n, q))
print(json.dumps(cases))
