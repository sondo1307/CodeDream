import random
random.seed(103)
cases = [(20, 5, 7), (10, 0, 0), (11, 0, 0), (21, 5, 7), (100, 3, 0), (1, 0, 1), (1000, 1, 1), (999, 10, 20), (50, 0, 50)]
while len(cases) < 15:
    s = random.randint(1, 1000)
    d = random.randint(0, s // 2)
    t = random.randint(0, s - d)
    cases.append((s, d, t))
for c in cases:
    print("\n".join(map(str, c)) + "\n", end="\0")
