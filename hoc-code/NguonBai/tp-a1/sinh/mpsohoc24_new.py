import random, sys
i = int(sys.argv[1]); random.seed(i)
fixed = [(2,1,2),(10000,1,2),(10000,5000,10000),(10000,1,9998),(10000,5000,2),(250,20,50),(100,20,2),(9998,5000,4000),(7,5,3)]
def good(n,x,y):
    # kho 1 ban dau = (n+y)/2 - x >= 0; kho 2 sau khi chuyen = (n-y)/2 >= 0
    return 1<=x<=n and 1<=y<=n and (n+y)%2==0 and (n+y)//2 - x >= 0
if i < len(fixed): v = fixed[i]
else:
    while True:
        M = 300 if i < 12 else 10000
        n = random.randint(1,M); x = random.randint(1,n); y = random.randint(1,n)
        if good(n,x,y): break
    v = (n,x,y)
assert good(*v)
for t in v: print(t)
