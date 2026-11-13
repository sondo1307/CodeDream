import sys, random, json
random.seed(351)
T = []
def arr(a): return " ".join(map(str,a))
for m,n in [(1,1),(1,7),(7,1),(2,2),(4,5),(5,4),(3,3),(2,9),(9,2),(6,6),(10,13),(13,10),(50,30),(100,100),(150,200)]: T.append("%d %d\n"%(m,n))
print(json.dumps(T))
