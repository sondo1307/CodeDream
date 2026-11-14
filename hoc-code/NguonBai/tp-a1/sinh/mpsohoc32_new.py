import random, sys
i = int(sys.argv[1]); random.seed(i)
# so ban dau k >= 1, b = 101k + a <= 10000
fixed = [(10,1),(99,1),(10,98),(99,98),(50,50),(10,10),(99,97),(24,3)]
if i < len(fixed): a, k = fixed[i]
else:
    a = random.randint(10, 99); k = random.randint(1, (10000 - a) // 101)
print(a); print(101*k + a)
