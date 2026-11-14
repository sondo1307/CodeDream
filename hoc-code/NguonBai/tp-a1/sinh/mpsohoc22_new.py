import random, sys
i = int(sys.argv[1]); random.seed(i)
def ok(a,b,x,c,y):
    m = a
    for d in range(1, y+1):
        m -= b
        if m < 0: return False
        if d % x == 0: m += c
    return True
fixed = [(1,1,1,1,1),(10000,1,1,10000,10000),(10000,1,10000,10000,10000),(10000,10000,1,10000,1),(10000,1,10000,1,9999),(5,5,1,5,10000),(100,10,10,1,10),(100,10,11,1,10),(12,3,4,12,10000)]
if i < len(fixed): v = fixed[i]
else:
    while True:
        v = (random.randint(1,10000), random.randint(1,100), random.randint(1,50), random.randint(1,200), random.randint(1,300))
        if ok(*v): break
assert ok(*v)
for t in v: print(t)
