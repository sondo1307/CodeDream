import json, random
random.seed(213)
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
    kind = "same" if idx == 13 else "rand"
    lo = -V if idx % 3 else -9
    hi = V if idx % 3 else 99
    x = [1, 1, 7, 2, 2, 5, 3, 6, 10, 1, 1000, 40, 24, 3, 7][idx]
    x = min(x, m)
    T.append(f"{m} {n}\n" + mat(m, n, lo, hi, kind) + f"{x}\n")
print(json.dumps(T))
