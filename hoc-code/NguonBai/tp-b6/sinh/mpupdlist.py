# Sinh test cho mpupdlist: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(203)
def L(a): return " ".join(map(str, a))
T = []
T.append("-7 0 6 -2 0 10 3")
T.append("0")
T.append("5")
T.append("-5")
T.append("0 0 0 0")
T.append("1 -1 1 -1")
T.append("1000000000 -1000000000 0")
T.append("2 3 4 5 6")
T.append("-2 -3 -4 -5")
for k in [10, 30, 100, 500, 1000, 1000]:
    T.append(L(random.randint(-100, 100) for _ in range(k)))
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
