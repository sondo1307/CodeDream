import sys, random, json
random.seed(361)
T = []
def arr(a): return " ".join(map(str,a))
def mat(m,n,g): return "%d %d\n%s"%(m,n,"".join(arr(r)+"\n" for r in g))
T.append(mat(1,1,[[5]])); T.append(mat(1,4,[[3,-1,2,-1]])); T.append(mat(4,1,[[1],[2],[2],[3]])); T.append(mat(3,3,[[7]*3]*3)); T.append(mat(2,2,[[1,2],[3,4]]))
T.append(mat(2,2,[[1,4],[3,2]]))
for m,n,V in [(3,4,3),(5,5,2),(10,10,1000),(20,50,5),(100,100,1000),(150,150,1),(300,60,1000),(60,300,2),(200,150,0)]:
    T.append(mat(m,n,[[random.randint(-V,V) for _ in range(n)] for _ in range(m)]))
print(json.dumps(T))
