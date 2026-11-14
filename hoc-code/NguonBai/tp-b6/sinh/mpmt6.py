import json, random
random.seed(216)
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
    if idx == 3:
        lo, hi = 0, 50           # khong co so am
    elif idx == 13:
        lo, hi = -V, -V          # toan bo am, nho nhat
    elif idx == 4:
        lo, hi = -1, 1
    elif idx % 2:
        lo, hi = -V, V
    else:
        lo, hi = -50, 50
    T.append(f"{m} {n}\n" + mat(m, n, lo, hi))
print(json.dumps(T))
