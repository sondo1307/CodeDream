# Sinh test cho mplist6: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(186)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
T += [col([5]), col([-5]), col([0]), col([-1,-2,-3]), col([0,0,-1]), col([1,2]), col([1,1,2]), col([10**9]*300), col([-3,7,-1,4,9,-8])]
for n in [10,100,1000,1500,2000,500]: T.append(col([random.randint(-1000,1000) for _ in range(n)]))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
