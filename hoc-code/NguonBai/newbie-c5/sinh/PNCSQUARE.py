import sys, random, json
random.seed(356)
T = []
def arr(a): return " ".join(map(str,a))
for n,V in [(1,1000),(1,0),(2,1000),(3,5),(4,5),(5,1000),(6,1000),(7,0),(10,1000),(11,1000),(30,1000),(51,1000),(100,1000),(150,1000),(151,1000)]:
    if V==0: g=[[-1000]*n for _ in range(n)]
    else: g=[[random.randint(-V,V) for _ in range(n)] for _ in range(n)]
    T.append("%d\n%s"%(n,"".join(arr(r)+"\n" for r in g)))
print(json.dumps(T))
