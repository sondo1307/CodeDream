import sys, random, json
random.seed(347)
T = []
def arr(a): return " ".join(map(str,a))
for a in [[5],[0,0],[0,1],[7,7,7,7],[1,2,3,4,5],[10**6,10**6,0,0,10**6]]: T.append("%d\n%s\n"%(len(a),arr(a)))
for n,V in [(10,5),(30,10**6),(100,20),(1000,10**6),(5000,100),(35000,10**6),(35000,10**3),(40000,1)]:
    T.append("%d\n%s\n"%(n,arr(random.randint(0,V) for _ in range(n))))
T.append("50000\n%s\n"%arr([7]*50000))
print(json.dumps(T))
