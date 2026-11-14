import json, random
random.seed(218)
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
NS = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 20, 31, 50, 3]
for idx, n in enumerate(NS):
    if idx == 14:
        lo, hi = -V, -V
    elif idx % 2:
        lo, hi = -V, V
    else:
        lo, hi = -50, 50
    T.append(f"{n} {n}\n" + mat(n, n, lo, hi))
print(json.dumps(T))
