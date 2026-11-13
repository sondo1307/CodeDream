import sys, random, json
random.seed(357)
T = []
def arr(a): return " ".join(map(str,a))
def make(a,b): return "%d\n%s\n%s\n"%(len(a),arr(a),arr(b))
T.append(make([1],[1])); T.append(make([10**9],[-10**9])); T.append(make([3,3,3],[3,3,3])); T.append(make([1,2,3],[4,5,6])); T.append(make([6,5,4],[3,2,1]))
for n,V in [(5,10),(10,10**9),(100,50),(1000,10**9),(5000,1000),(10000,10**9),(12000,10**9)]:
    T.append(make([random.randint(-V,V) for _ in range(n)],[random.randint(-V,V) for _ in range(n)]))
T.append(make(sorted(random.randint(-10**9,10**9) for _ in range(12000)),sorted((random.randint(-10**9,10**9) for _ in range(12000)),reverse=True)))
T.append(make([0]*10,[-1]*10)); T.append(make([2],[1]))
print(json.dumps(T))
