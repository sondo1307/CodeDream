import sys, random, json
random.seed(342)
T = []
def arr(a): return " ".join(map(str,a))
for a in [[5],[-10**9],[7,7,7,7],[1,2,3,4,5],[5,4,3,2,1],[10**9,-10**9,0,10**9,-10**9]]: T.append("%d\n%s\n"%(len(a),arr(a)))
for n,V in [(10,5),(30,10**9),(100,20),(1000,10**9),(5000,100),(20000,10**9),(25000,10**4)]:
    T.append("%d\n%s\n"%(n,arr(random.randint(-V,V) for _ in range(n))))
T.append("25000\n%s\n"%arr([random.choice([-10**9,10**9]) for _ in range(25000)]))
T.append("1\n0\n")
print(json.dumps(T))
