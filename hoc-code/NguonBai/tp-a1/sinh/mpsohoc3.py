import random, sys
# Sinh test: d, a, b voi 1 <= d, a, b <= 10000 va d - a - 3b >= 0
i = int(sys.argv[1]); random.seed(i)
fixed = [(4,1,1),(10000,1,1),(10000,9997,1),(10000,1,3333),(40,2,10),(7,1,2),(10000,4,3332),(100,100-3*5,5)]
if i < len(fixed): d,a,b = fixed[i]
else:
    b = random.randint(1, 3000); a = random.randint(1, 10000 - 3*b); d = random.randint(a + 3*b, 10000)
    if i == 14: d = a + 3*b
print(d); print(a); print(b)
