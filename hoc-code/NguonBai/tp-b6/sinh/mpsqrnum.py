# Sinh test cho mpsqrnum: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(205)
def L(a): return " ".join(map(str, a))
T = []
T.append("1 9 3 5 4")
T.append("0")
T.append("2")
T.append("-4 -1 -9")
T.append("1 4 9 16 25 36 49 64 81 100")
T.append("2 3 5 6 7 8 10 99 101")
T.append("1000000000 999950884 999950883")
T.append("15 16 17 24 25 26")
T.append("10000 9999 10001 0 -16")
for k in [20, 50, 100, 300, 1000, 1000]:
    a = []
    for _ in range(k):
        if random.random() < 0.4:
            a.append(random.randint(0, 3000) ** 2)
        else:
            a.append(random.randint(-1000, 10**6))
    T.append(L(a))
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
