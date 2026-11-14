# Sinh test cho mpdivab (tranh a = 0)
import json, random
random.seed(1)

P = [(10, 15), (10, 20), (1, 0), (-1, 1000000000), (7, 0), (-3, 9), (3, -9), (-4, -10), (1000000000, 1000000000), (1000000000, -1000000000), (999999999, 1000000000), (2, 1), (-1000000000, 999999999)]
while len(P) < 15:
    a = random.randint(1, 1000); P.append((a, a * random.randint(-1000, 1000)))
print(json.dumps(['%d\n%d\n' % p for p in P]))
