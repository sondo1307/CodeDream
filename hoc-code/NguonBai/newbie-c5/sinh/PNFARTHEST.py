import sys, random, json
random.seed(341)
T = []
def arr(a): return " ".join(map(str,a))
for a in [[5],[-7],[3,3,3,3],[1,2,3,4,5],[5,4,3,2,1],[10**9,-10**9,10**9,-10**9]]: T.append("%d\n%s\n"%(len(a),arr(a)))
for n,V in [(10,5),(20,3),(50,10**9),(100,10),(500,10**9),(1000,10**9),(1000,2),(999,1000)]:
    T.append("%d\n%s\n"%(n,arr(random.randint(-V,V) for _ in range(n))))
T.append("1000\n%s\n"%arr(sorted((random.randint(-10**9,10**9) for _ in range(1000)),reverse=True)))
print(json.dumps(T))
