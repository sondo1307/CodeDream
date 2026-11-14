# Sinh test cho mpspec2: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(208)
def L(a): return " ".join(map(str, a))
T = []
T.append("1 3 21 -12 5")
T.append("0")
T.append("-1 -2 -3")
T.append("1 2 3 4 5 6 7 8 9")
T.append("10 11 12 13 18 19 20")
T.append("1000000000 999999999 111111111")
T.append("100 101 102 110 111 112")
T.append("0 0 -18 18")
for k in [20, 50, 100, 300, 600, 1000, 1000]:
    T.append(L(random.randint(-1000, 100000) for _ in range(k)))
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
