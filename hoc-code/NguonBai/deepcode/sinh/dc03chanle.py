import json, random
random.seed(302)
vals = [0, 1, 2, 10**9, 10**9 - 1, 3, 100, 99, 1000001, 123456788, 987654321]
while len(vals) < 18:
    v = random.randint(0, 10**9)
    if v not in vals and v not in (24, 7):
        vals.append(v)
print(json.dumps(['%d\n' % v for v in vals]))
