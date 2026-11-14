# Sinh test cho mpmima2: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(207)
def L(a): return " ".join(map(str, a))
T = []
T.append("1 5 10 7 1 10 3 8 9 1")
T.append("5")
T.append("3 3 3 3")
T.append("1 2")
T.append("2 1")
T.append("-1000000000 1000000000 -1000000000 1000000000")
T.append("9 1 9 1 9")
T.append("0 -1 0 -1 0")
for k in [10, 30, 100, 300, 600, 1000, 1000]:
    T.append(L(random.randint(-20, 20) for _ in range(k)))
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
