import sys, random
t = int(sys.argv[1]); random.seed(23400 + t)
P = [(1,30000),(2,10),(3,10),(3,1),(4,100),(8,20),(10,30000),(50,30000),(200,5),(500,30000),
     (1000,30000),(1000,30000),(1000,1),(999,100),(7,10)]
n, mx = P[t-1]
a = [random.randint(1, mx) for _ in range(n)]
if t == 4: a = [1,100,1]
if t == 12: a = [30000]*n
if t == 15: a = [1,10,1,1,10,1,10]
print(n)
for x in a: print(x)
