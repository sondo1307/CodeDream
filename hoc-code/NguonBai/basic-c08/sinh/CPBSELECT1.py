import sys, random
i = int(sys.argv[1]); random.seed(19800 + i)
if i == 0: n, a = 1, [[-5]]
elif i == 1: n, a = 1, [[10**7]]
elif i == 2: n, a = 2, [[1, 2], [3, 4]]
elif i == 3: n = 10; a = [[-10**7] * 10 for _ in range(10)]
elif i == 4: n = 10; a = [[10**7] * 10 for _ in range(10)]
else:
    n = 10 if i >= 10 else random.randint(2, 9)
    lim = [10, 1000, 10**7][i % 3]
    lo = 0 if i % 2 else -lim
    a = [[random.randint(lo, lim) for _ in range(n)] for _ in range(n)]
print(n)
for r in a: print(*r)
