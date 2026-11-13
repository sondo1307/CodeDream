import sys, random, json
random.seed(343)
T = []
def arr(a): return " ".join(map(str,a))
for a in [[5],[-10**6],[7,7,7,7],[1,2,3,4,5],[1,1,2,2,3,3],[10**6,-10**6,0,10**6,-10**6,0]]: T.append("%d\n%s\n"%(len(a),arr(a)))
for n,V in [(10,5),(30,10**6),(100,20),(1000,10**6),(5000,100),(30000,10**6),(35000,10**4),(35000,1)]:
    T.append("%d\n%s\n"%(n,arr(random.randint(-V,V) for _ in range(n))))
T.append("2\n0 0\n")
print(json.dumps(T))
