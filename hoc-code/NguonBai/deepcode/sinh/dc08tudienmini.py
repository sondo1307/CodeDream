import json, random

random.seed(8080)
DICT = [("cat", "con meo"), ("dog", "con cho"), ("bird", "con chim"), ("fish", "con ca"),
        ("apple", "qua tao"), ("banana", "qua chuoi"), ("book", "quyen sach"), ("pen", "cai but"),
        ("school", "truong hoc"), ("teacher", "giao vien"), ("student", "hoc sinh"),
        ("red", "mau do"), ("blue", "mau xanh duong"), ("green", "mau xanh la"),
        ("sun", "mat troi"), ("moon", "mat trang"), ("water", "nuoc"), ("rice", "com"),
        ("house", "ngoi nha"), ("friend", "ban be"), ("happy", "vui ve"), ("run", "chay"),
        ("computer", "may tinh"), ("table", "cai ban"), ("chair", "cai ghe"), ("tree", "cay"),
        ("flower", "bong hoa"), ("rain", "mua"), ("star", "ngoi sao"), ("milk", "sua")]
EXTRA = ["zebra", "lion", "car", "bus", "phone", "egg", "cake", "door", "window", "sky"]


def rcase(w):
    r = random.random()
    if r < 0.4:
        return w
    if r < 0.6:
        return w.upper()
    if r < 0.8:
        return w.capitalize()
    return "".join(c.upper() if random.random() < 0.5 else c for c in w)


def mk(pairs, qs):
    s = str(len(pairs)) + "\n" + "".join(a + "=" + b + "\n" for a, b in pairs)
    return s + str(len(qs)) + "\n" + "".join(q + "\n" for q in qs)


tests = []
tests.append(mk([("hello", "xin chao")], ["hello"]))
tests.append(mk([("hello", "xin chao")], ["bye"]))
tests.append(mk([("hello", "xin chao")], ["HELLO"]))
tests.append(mk([("a", "mot")], ["A", "a", "b"]))
tests.append(mk([("cat", "con meo"), ("cat", "meo")], ["cat", "Cat"]))
tests.append(mk([("dog", "cho"), ("dog", "con cho"), ("dog", "cho con")], ["DOG", "dOg", "cat"]))
tests.append(mk([("book", "quyen sach"), ("pen", "but")], ["boo", "books", "Pen", "pen"]))
tests.append(mk([("icecream", "kem que lanh")], ["IceCream"]))
for n, m in [(5, 5), (10, 8), (20, 15), (30, 30), (50, 40), (100, 100), (100, 100), (70, 100), (100, 1)]:
    pairs = [random.choice(DICT) for _ in range(n)]
    # vai lan ghi de nghia
    for i in range(n):
        if random.random() < 0.15:
            w = pairs[i][0]
            pairs[i] = (w, random.choice(["nghia moi", "tu " + w, "nghia khac cua " + w]))
    keys = [p[0] for p in pairs]
    qs = [rcase(random.choice(keys)) if random.random() < 0.7 else rcase(random.choice(EXTRA + [d[0] for d in DICT])) for _ in range(m)]
    tests.append(mk(pairs, qs))
print(json.dumps(tests))
