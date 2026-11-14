# Sinh test cho mpsplit3: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(201)
def L(a): return " ".join(map(str, a))
T = []
G = 10**9
T.append("6 2 9 -1 0 2 9 1 -11 -20")
T.append("5 7")
T.append("1 2 3")
T.append(L([G, -G, 0, G, -G]))
T.append(L([0]*6))
T.append(L(range(1, 12)))
for k in [2, 3, 4, 7, 10, 20, 50, 200, 1000]:
    T.append(L(random.randint(-G, G) for _ in range(k)))
print(json.dumps([t if t.endswith("\n") else t + "\n" for t in T]))
