import sys, random
t = int(sys.argv[1]); random.seed(22500 + t)
P = [(1,1,1),(1,1,2),(1,5,3),(5,1,3),(5,6,5),(10,10,3),(20,30,10),(100,100,1000),(200,150,5),
     (1000,1000,1000),(1000,1000,3),(1000,1,1000),(1000,1000,1),(500,1000,50),(7,7,7)]
m, n, mx = P[t-1]
a = [random.randint(1, mx) for _ in range(m)]
b = [random.randint(1, mx) for _ in range(n)]
if t == 2: a, b = [1], [2]
if t == 15: a = list(range(1,8)); b = list(range(7,0,-1))
print(m, n); print(*a); print(*b)
