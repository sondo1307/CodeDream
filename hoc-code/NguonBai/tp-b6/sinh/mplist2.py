# Sinh test cho mplist2: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(182)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
T += [col([7]), col([-5]), col([0]), col([1,1,1]), col([-1000000000, 1000000000]), col([10**9]*300), col([-10**9]*300)]
for n in [2,5,10,50,300,700,1000,1000]: T.append(col([random.randint(-1000,1000) for _ in range(n)]))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
