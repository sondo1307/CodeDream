# Sinh test cho mpsum2list: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(204)
def L(a): return " ".join(map(str, a))
T = []
T.append("6 2 9 -1 0 2 9 1 -11 -20\n-5 8 -3 10 2 22 4 0 12 10")
T.append("1\n2")
T.append("0\n0")
T.append("-5\n5")
T.append("1000000000 -1000000000\n1000000000 -1000000000")
T.append("1 2 3\n-1 -2 -3")
T.append("7 7 7 7\n0 0 0 0")
for k in [5, 10, 20, 50, 100, 300, 700, 1000]:
    a = [random.randint(-10**6, 10**6) for _ in range(k)]
    b = [random.randint(-10**6, 10**6) for _ in range(k)]
    T.append(L(a) + "\n" + L(b))
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
