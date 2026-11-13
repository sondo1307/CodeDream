import sys, random
t = int(sys.argv[1]); random.seed(22900 + t)
P = [(1,1),(1,10),(10,1),(2,2),(3,5),(5,7),(10,10),(50,40),(100,100),(300,300),(1,1000),(1000,1),(200,450),(450,200),(4,6)]
m, n = P[t-1]
print(m, n)
for i in range(m):
    if t == 4: row = [-100]*n
    elif t == 15: row = [random.randint(-100, -1) for _ in range(n)]
    elif t == 7: row = [0]*n
    else: row = [random.randint(-100, 100) for _ in range(n)]
    print(*row)
