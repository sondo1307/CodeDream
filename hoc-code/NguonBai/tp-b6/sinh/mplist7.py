# Sinh test cho mplist7: in danh sach input (moi phan tu la mot input)
import json, random
random.seed(187)
def col(a): return "\n".join([str(len(a))] + [str(x) for x in a])
T = []
def col2(k,a): return "\n".join([str(len(a))+" "+str(k)] + [str(x) for x in a])
T += [col2(1,[5]), col2(2,[5]), col2(3,[3]), col2(7,[1,2,3]), col2(3,[0]), col2(4,[-4,-8,5]), col2(100000,[100000,200000,99999]), col2(3,[1,2,4,6,9])]
T += [col2(3,[1,2,7,10]), col2(2,[2,4,5])]
for n,k in [(50,3),(1000,7),(1500,2),(1000,1000),(800,13)]: T.append(col2(k,[random.randint(-1000,1000) for _ in range(n)]))
assert len(T) == 15, len(T)
print(json.dumps([t + "\n" for t in T]))
