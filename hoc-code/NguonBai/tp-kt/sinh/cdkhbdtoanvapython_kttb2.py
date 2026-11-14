import random
random.seed(102)
cases = [(1, 1), (5, 5), (7, 3), (13, 1), (100, 4), (10**9, 7), (10**9, 10**9), (99, 50), (2, 1), (12, 5)]
while len(cases) < 15:
    n = random.randint(1, 10**6)
    cases.append((n, random.randint(1, n)))
for n, x in cases:
    print(f"{n}\n{x}\n", end="\0")
