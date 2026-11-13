import sys, random
i = int(sys.argv[1]); random.seed(19000 + i)
fixed = [(1,1),(1,2),(2,1),(2,4),(3,5),(20,1),(20,1<<20),(20,524288),(5,17),(10,1000)]
if i < len(fixed): n, m = fixed[i]
else:
    n = random.randint(1, 20); m = random.randint(1, 1 << n)
print(n, m)
