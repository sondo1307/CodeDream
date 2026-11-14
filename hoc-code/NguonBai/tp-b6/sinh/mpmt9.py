import json, random
random.seed(219)
V = 10**9
def mat(m, n, lo=-V, hi=V, kind="rand"):
    rows = []
    for i in range(m):
        if kind == "same":
            r = [lo] * n
        else:
            r = [random.randint(lo, hi) for _ in range(n)]
        rows.append(" ".join(map(str, r)))
    return "\n".join(rows) + "\n"
SIZES = [(1, 1), (1, 7), (7, 1), (2, 2), (3, 5), (5, 3), (4, 4), (6, 9), (10, 10), (1, 1000), (1000, 1), (40, 40), (25, 60), (3, 3), (8, 2)]
T = []
for idx, (m, n) in enumerate(SIZES):
    lo, hi = (-V, V) if idx % 2 else (-50, 50)
    if idx in (0, 9, 10, 11):
        r = (1, 1, m, n)                       # ca danh sach
    elif idx == 3:
        r = (2, 2, 2, 2)                       # mot o
    elif idx == 13:
        r = (1, 3, 3, 3)                       # mot cot
    elif idx == 14:
        r = (5, 1, 5, 2)                       # mot hang
    else:
        x1 = random.randint(1, m); x2 = random.randint(x1, m)
        y1 = random.randint(1, n); y2 = random.randint(y1, n)
        r = (x1, y1, x2, y2)
    T.append(f"{m} {n}\n" + mat(m, n, lo, hi) + " ".join(map(str, r)) + "\n")
print(json.dumps(T))
