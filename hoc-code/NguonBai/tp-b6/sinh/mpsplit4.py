# Sinh test cho mpsplit4: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(202)
def L(a): return " ".join(map(str, a))
T = []
T.append("1 2 3 4 5 6 7 8 9 10")
T.append("42")
T.append("3 -3")
T.append("1 2 3")
T.append("5 5 5 5 5")
T.append(L(range(1, 12)))
T.append("0 -1 -2 -3")
for k in [6, 9, 15, 30, 101, 500, 999, 1000]:
    T.append(L(random.randint(-10**6, 10**6) for _ in range(k)))
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
