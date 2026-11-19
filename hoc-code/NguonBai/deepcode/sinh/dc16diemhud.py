import json, random
random.seed(1601)
cases = [(0, 0), (99999, 9), (0, 9), (99999, 0), (5, 1), (42, 2), (100, 3), (999, 5),
         (1000, 4), (9999, 7), (10000, 8), (12345, 6), (7, 0), (50000, 1)]
while len(cases) < 18:
    c = (random.randint(0, 99999), random.randint(0, 9))
    if c not in cases and c != (120, 3):
        cases.append(c)
print(json.dumps([f"{s}\n{l}\n" for s, l in cases]))
