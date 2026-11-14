import random, sys
i = int(sys.argv[1]); random.seed(1000 + i)
fixed = {0: (45, 5, 5, 8), 1: (1, 1, 1, 1), 2: (100, 100, 10000, 10000), 3: (10, 1, 4, 3), 4: (20, 2, 8, 1), 5: (1, 10, 5, 10)}
while True:
    if i in fixed: a, k, x, y = fixed[i]
    else:
        a = random.randint(1, 50 if i < 9 else 300); k = random.randint(1, 10 if i < 9 else 100)
        x = random.randint(1, 20); y = random.randint(1, 20 if i < 9 else 1000)
    if (a * a * k * y) % x == 0: break
print(a); print(k); print(x); print(y)
