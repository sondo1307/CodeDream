import json, random
random.seed(220)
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
NS = [2, 2, 4, 4, 6, 8, 10, 12, 20, 30, 40, 50, 2, 6, 14]
for idx, n in enumerate(NS):
    if idx == 12:
        lo, hi = -V, -V
    elif idx == 1:
        lo, hi = 0, 0
    elif idx % 2:
        lo, hi = -V, V
    else:
        lo, hi = -50, 50
    T.append(f"{n} {n}\n" + mat(n, n, lo, hi))
print(json.dumps(T))
