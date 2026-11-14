# Sinh test cho mpmt1: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(209)
def L(a): return " ".join(map(str, a))
T = []
G = 10**9
def add(m, n, x, y, lo=-100, hi=100, a=None):
    if a is None:
        a = [[random.randint(lo, hi) for _ in range(n)] for _ in range(m)]
    T.append("\n".join([f"{m} {n}"] + [L(r) for r in a] + [f"{x} {y}"]))
add(3, 5, 3, 2, a=[[1, 6, 2, 4, 1], [6, 3, -9, 7, 2], [-6, 5, 0, 1, 4]])
add(1, 1, 1, 1, a=[[-G]])
add(1, 6, 1, 4)
add(6, 1, 5, 1)
add(2, 2, 1, 1)
add(2, 2, 2, 2, a=[[G, -G], [-G, G]])
add(4, 4, 1, 4)
add(4, 4, 4, 1)
add(5, 3, 3, 2, lo=-G, hi=G)
add(10, 10, 10, 10)
add(20, 15, 7, 13, lo=-G, hi=G)
add(30, 30, 1, 1)
add(50, 40, 25, 40)
add(1000, 2, 999, 2)
add(2, 1000, 2, 1000)
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
