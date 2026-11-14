# Sinh test cho mplist10: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(190)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
def r(n): return " ".join(str(random.randint(-1000,1000)) for _ in range(n))
T += ["5", "-7", "0", "3 8", "8 3", "4 4 4", "-1000000000 0 1000000000"]
for n in [2,5,10,100,500,999,1000,1000]: T.append(r(n))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
