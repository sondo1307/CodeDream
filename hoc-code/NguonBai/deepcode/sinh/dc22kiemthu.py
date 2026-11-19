import json, random
random.seed(2205)

LOAI = ["Gioi", "Kha", "TB", "Yeu"]

def fmt(rows):
    return f"{len(rows)}\n" + "".join(f"{d} {k}\n" for d, k in rows) + ""

def dung(d):
    x = float(d)
    return "Gioi" if x >= 8 else "Kha" if x >= 6.5 else "TB" if x >= 5 else "Yeu"

out = [
    fmt([("10", "Gioi")]),
    fmt([("0", "Yeu")]),
    fmt([("0", "Gioi")]),
    fmt([("8", "Kha")]),                                   # mốc 8
    fmt([("6.5", "Kha"), ("5", "TB"), ("8", "Gioi")]),     # đúng các mốc
    fmt([("7.9", "Gioi"), ("6.4", "Kha"), ("4.9", "TB"), ("8.0", "Kha")]),  # sai ở sát mốc
    fmt([("4.99", "Yeu"), ("5.0", "Yeu"), ("6.49", "TB"), ("7.99", "Kha")]),
    fmt([("9.5", "Yeu"), ("3", "Gioi"), ("7", "TB"), ("5.5", "Kha")]),   # sai hết
    fmt([("10", "Gioi"), ("10.0", "Gioi"), ("0.0", "Yeu")]),
]
seen = set(out) | {"4\n9 Gioi\n8 Gioi\n6.5 TB\n4.9 Yeu\n"}
def diem():
    r = random.random()
    if r < 0.3:
        return random.choice(["5", "6.5", "8", "4.9", "6.4", "7.9", "5.0", "8.0", "6.50", "10", "0"])
    if r < 0.6:
        return str(random.randint(0, 10))
    return f"{random.randint(0, 100) / 10:g}" if random.random() < 0.5 else f"{random.randint(0, 1000) / 100:.2f}"
while len(out) < 19:
    n = random.choice([random.randint(2, 10), random.randint(20, 50), 50])
    sai = random.choice([0.0, 0.2, 0.5, 1.0])
    rows = []
    for _ in range(n):
        d = diem()
        k = dung(d) if random.random() >= sai else random.choice([x for x in LOAI if x != dung(d)])
        rows.append((d, k))
    s = fmt(rows)
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
