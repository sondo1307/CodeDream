import json, random
random.seed(215)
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
    lo, hi = (-V, V) if idx % 2 else (-20, 99)
    kind = "same" if idx == 13 else "rand"
    T.append(f"{m} {n}\n" + mat(m, n, lo, hi, kind))
print(json.dumps(T))
