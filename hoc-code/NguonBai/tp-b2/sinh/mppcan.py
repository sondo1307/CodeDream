# Sinh test cho mppcan
import json, random
random.seed(1)

P = [(12, 5), (12, 4), (1, 1), (1, 1000000000), (1000000000, 1), (1000000000, 1000000000), (999999999, 1000000000), (1000000000, 999999999), (5, 12), (7, 7), (8, 3)]
while len(P) < 15: P.append((random.randint(1, 10**9), random.randint(1, 10**5)))
print(json.dumps(['%d\n%d\n' % p for p in P]))
