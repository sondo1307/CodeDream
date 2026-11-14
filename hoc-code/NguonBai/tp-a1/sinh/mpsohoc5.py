import random, sys
# Sinh test: n, x, t (1 <= n, x, t <= 10000), t <= n*x de con lai khong am
i = int(sys.argv[1]); random.seed(i)
fixed = [(1,1,1),(10000,10000,10000),(10000,10000,1),(1,10000,10000),(10,6,50),(5,2,10),(100,100,9999),(3,4,5)]
if i < len(fixed): v = fixed[i]
else:
    n = random.randint(1, 10000); x = random.randint(1, 10000); t = random.randint(1, min(10000, n*x)); v = (n, x, t)
for y in v: print(y)
