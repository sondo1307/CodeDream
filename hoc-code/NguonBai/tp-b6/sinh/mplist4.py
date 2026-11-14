# Sinh test cho mplist4: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(184)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
T += [col([7]), col([1,2]), col([1,2,3]), col([5,5,-5,6]), col([0,0,0,0,0,0]), col([1,2,10**9,4,5,-10**9]), col([10**9]*300)]
for n in [8,9,10,50,300,999,1000,1000]: T.append(col([random.randint(-1000,1000) for _ in range(n)]))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
