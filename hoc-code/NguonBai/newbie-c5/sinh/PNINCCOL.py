import sys, random, json
random.seed(360)
T = []
def arr(a): return " ".join(map(str,a))
def mat(m,n,g): return "%d %d\n%s"%(m,n,"".join(arr(r)+"\n" for r in g))
T.append(mat(1,1,[[5]])); T.append(mat(1,4,[[3,-1,2,10**9]])); T.append(mat(4,1,[[1],[2],[2],[3]])); T.append(mat(4,1,[[3],[2],[1],[0]]))
T.append(mat(2,3,[[0,0,0],[0,0,0]])); T.append(mat(2,3,[[-10**9,10**9,0],[10**9,-10**9,0]]))
def rnd(m,n,V,psorted):
    cols=[]
    for j in range(n):
        c=[random.randint(-V,V) for _ in range(m)]
        if random.random()<psorted: c.sort()
        cols.append(c)
    return mat(m,n,[[cols[j][i] for j in range(n)] for i in range(m)])
for m,n,V,p in [(3,4,3,0.5),(5,5,2,0.5),(10,10,10**9,0.5),(20,50,5,0.7),(100,100,10**9,0.5),(2,500,10,0.3),(300,50,10**9,0.5),(150,150,1,0.5),(1000,20,10**9,0.9)]:
    T.append(rnd(m,n,V,p))
print(json.dumps(T))
