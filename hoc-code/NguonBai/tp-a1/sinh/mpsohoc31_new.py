import random, sys
i = int(sys.argv[1]); random.seed(i)
# so ban dau k >= 1, a = 11k + x <= 10000
fixed = [(0,1),(9,1),(0,909),(9,908),(5,100),(1,1),(0,10),(3,500)]
if i < len(fixed): x, k = fixed[i]
else:
    x = random.randint(0, 9); k = random.randint(1, (10000 - x) // 11)
print(x); print(11*k + x)
