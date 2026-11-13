import sys, random
i = int(sys.argv[1]); random.seed(19600 + i)
if i == 0: a = [1, 2]
elif i == 1: a = [-1, -2]
elif i == 2: a = [0, 0, 0]
elif i == 3: a = [7] * 22
elif i == 4: a = [-5, 3]
else:
    n = 22 if i >= 11 else random.randint(2, 21)
    lim = [10, 100, 1000, 10**6, 10**9][i % 5]
    a = [random.randint(-lim, lim) for _ in range(n)]
print(len(a)); print(*a)
