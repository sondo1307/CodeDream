import random
random.seed(109)
cases = [(4, 15000, 200000), (2, 1, 1), (2, 10000, 100000), (100, 20000, 150000), (1000, 1000000, 1000000), (6, 1, 5)]
while len(cases) < 15:
    cases.append((2 * random.randint(1, 50), random.randint(1, 100) * 1000, random.randint(1, 500) * 1000))
for c in cases:
    print("\n".join(map(str, c)) + "\n", end="\0")
