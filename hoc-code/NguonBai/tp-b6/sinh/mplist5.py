# Sinh test cho mplist5: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(185)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
T += [col([7]), col([-7]), col([3,8]), col([5,5,5]), col([0,0]), col([10**9,-10**9]*150), col([-10**9,10**9]*150)]
for n in [4,9,30,200,555,999,1000,1000]: T.append(col([random.randint(-1000,1000) for _ in range(n)]))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
