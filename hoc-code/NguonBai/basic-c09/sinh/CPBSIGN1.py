import sys, random
t = int(sys.argv[1]); random.seed(22600 + t)
def gen(n, mx, feasible):
    a = [random.randint(1, mx) for _ in range(n)]
    if feasible:
        v = a[0] + sum(x*random.choice((1,-1)) for x in a[1:])
        if v <= 0:
            # adjust: flip signs to reach positive
            v = sum(a)
        K = max(1, min(10000, v))
    else:
        K = random.randint(1, 10000)
    return n, K, a
P = [(1,1,True),(1,5,False),(2,10,True),(4,4,True),(5,10,False),(10,100,True),(10,100,False),(30,100,True),
     (100,100,True),(100,100,False),(100,1,True),(100,2,False),(100,100,True),(50,7,True),(3,3,True)]
n, mx, f = P[t-1]
n, K, a = gen(n, mx, f)
if t == 1: a = [5]; K = 5
if t == 2: a = [5]; K = 3
if t == 11: a = [1]*100; K = 2      # parity makes 2 reachable? sum of 100 ones with signs even -> 2 reachable
if t == 12: a = [2]*100; K = 9999   # odd -> impossible
if t == 13: a = [100]*100; K = 10000
if t == 15: a = [1,2,3]; K = 2      # 1+? => 0,2,4,6 / 1-2+3=2
print(n, K); print(*a)
