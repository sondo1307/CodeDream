import sys, random
t = int(sys.argv[1]); random.seed(23000 + t)
P = [(1,1),(1,0),(1,100),(3,5),(5,10),(10,20),(20,50),(50,100),(100,100),(100,100),(100,1),(100,100),(100,30),(30,100),(6,15)]
n, M = P[t-1]
print(n, M)
for i in range(n):
    if t == 1: print(1, 2)          # does not fit
    elif t == 2: print(5, 1)
    elif t == 10: print(100, 100)
    elif t == 11: print(random.randint(1,100), random.randint(1,3))
    elif t == 12: print(random.randint(1,100), random.randint(1,10))
    else: print(random.randint(1,100), random.randint(1,100))
