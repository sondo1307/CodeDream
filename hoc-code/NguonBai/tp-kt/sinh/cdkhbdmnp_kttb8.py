import random
random.seed(108)
cases = [(4, 3, 2), (2, 2, 1), (3, 2, 1), (100, 100, 99), (1000, 1000, 1), (5, 10, 4), (10, 5, 4), (7, 3, 2), (1000, 500, 300)]
while len(cases) < 15:
    a = random.randint(1, 100)
    cases.append((random.randint(a + 1, 200), random.randint(a + 1, 200), a))
for c in cases:
    print("\n".join(map(str, c)) + "\n", end="\0")
