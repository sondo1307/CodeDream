import sys, random
i = int(sys.argv[1]); random.seed(18900 + i)
fixed = [(1,1),(2,1),(3,1),(5,3),(6,2),(1000000000,1),(1000000000,1000),(999999999,1),(1000,1000),(1002,1000),(536870912,2),(123456789,999)]
if i < len(fixed): n, k = fixed[i]
else: n, k = random.randint(1, 10**9), random.randint(1, 50)
print(n, k)
