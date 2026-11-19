import json, random
random.seed(301)
vals = [1, -1, 10**9, -10**9, 999999999, -999999999, 2, -2, 100, -100, 5, -15]
while len(vals) < 18:
    v = random.randint(-10**9, 10**9)
    if v not in vals and v not in (15, 0):
        vals.append(v)
out = ['%d\n' % v for v in vals]
print(json.dumps(out))
