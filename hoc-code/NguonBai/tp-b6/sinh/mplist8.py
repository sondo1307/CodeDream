# Sinh test cho mplist8: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(188)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
T += [col([1]), col([6]), col([36]), col([11]), col([2,3,4,5]), col([0]), col([31,61,1,66,96]), col([10**9+1, 999999996])]
for n in [10,100,1000,1000,2000]: T.append(col([random.randint(0,1000) for _ in range(n)]))
T.append(col([random.randint(0,200)*30+random.choice([1,6,11,16,21,26]) for _ in range(500)]))
T.append(col([30*i+1 for i in range(1000)]))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
