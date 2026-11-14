# Sinh test cho mplist3: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(183)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
T += [col([7]), col([8]), col([0]), col([2,4,6]), col([1,3,5,-7]), col([-1,-2,-3]), col([10**9-1]*300), col([10**9]*300)]
for n in [5,20,100,500,800,1000,1000]: T.append(col([random.randint(-1000,1000) for _ in range(n)]))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
