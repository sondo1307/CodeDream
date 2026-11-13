import sys, random
t = int(sys.argv[1]); random.seed(23200 + t)
P = [(1,1,1,1),(5,1,1,2),(12,3,6,3),(10,5,10,5),(100,10,20,10),(50,20,50,3),(1000,30,100,100),
     (999,40,1000,100),(10000,1,1,100),(10000,500,10000,100),(10000,500,50,100),(7777,500,300,100),(5000,200,25,5),(10000,500,10,100),(3,4,10,2)]
s, n, cmax, mmax = P[t-1]
print(s, n)
for i in range(n):
    if t == 9: print(100, 100)
    elif t == 15: print(random.randint(4,10), random.randint(1,mmax))
    else: print(random.randint(1, cmax), random.randint(1, mmax))
