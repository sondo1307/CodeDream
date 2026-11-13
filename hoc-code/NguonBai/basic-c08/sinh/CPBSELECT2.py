import sys, random
i = int(sys.argv[1]); random.seed(19900 + i)
if i == 0: n, k, a = 1, 1, [[-3]]
elif i == 1: n, k, a = 2, 1, [[5, 5], [5, 5]]
elif i == 2: n, k = 10, 10; a = [[1] * 10 for _ in range(10)]
elif i == 3: n, k = 10, 5; a = [[0] * 10 for _ in range(10)]
elif i == 4: n, k = 4, 2; a = [[-1, -2, -3, -4], [-5, -6, -7, -8], [-1, -1, -1, -1], [-9, -9, -9, -9]]
else:
    n = 10 if i >= 11 else random.randint(2, 9)
    k = random.randint(1, n)
    lim = [3, 10, 1000, 10**6][i % 4]
    lo = 0 if i % 2 else -lim
    a = [[random.randint(lo, lim) for _ in range(n)] for _ in range(n)]
print(n, k)
for r in a: print(*r)
