import sys, random, json
random.seed(348)
T = []
def arr(a): return " ".join(map(str,a))
T.append("1 0\n0\n"); T.append("1 10\n5\n"); T.append("2 10\n5 5\n"); T.append("2 0\n0 0\n"); T.append("2 2000000\n1000000 1000000\n")
T.append("6 6\n3 3 3 3 3 3\n"); T.append("5 7\n1 2 3 4 5\n")
for n,V,x in [(10,10,10),(100,50,50),(1000,1000,1000),(5000,100,100),(30000,10**6,10**6),(30000,1000,1500),(35000,20,20)]:
    T.append("%d %d\n%s\n"%(n,x,arr(random.randint(0,V) for _ in range(n))))
T.append("30000 2000000\n%s\n"%arr(random.choice([10**6,999999,1]) for _ in range(30000)))
print(json.dumps(T))
