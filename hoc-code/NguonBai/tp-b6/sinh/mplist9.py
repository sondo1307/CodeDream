# Sinh test cho mplist9: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(189)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
def r(n): return " ".join(str(random.randint(-1000,1000)) for _ in range(n))
T += ["1\n2", "0\n0", "-5\n7", "1 2 3\n4", "4\n1 2 3", "5 5 5\n5 5", "-1000000000 1000000000\n0"]
for p,q in [(10,10),(1,1000),(1000,1),(500,700),(1000,1000),(37,58),(3,3),(100,1)]: T.append(r(p)+"\n"+r(q))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
