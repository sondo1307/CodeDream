import sys, random, json
random.seed(355)
T = []
def arr(a): return " ".join(map(str,a))
for m,n,V in [(1,1,1000),(1,6,1000),(6,1,1000),(2,2,0),(3,4,10),(4,3,1000),(5,5,3),(2,9,1000),(9,2,1000),(7,7,1000),(10,13,1000),(30,20,1000),(100,100,1000),(150,200,1000),(200,150,5)]:
    T.append("%d %d\n%s"%(m,n,"".join(arr(random.randint(-V,V) for _ in range(n))+"\n" for _ in range(m))))
print(json.dumps(T))
