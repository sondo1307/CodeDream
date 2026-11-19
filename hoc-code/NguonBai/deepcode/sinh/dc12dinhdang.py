import json, random
random.seed(1203)
vals = [0, 1, 9, 12, 100, 1000, 9999, 10000, 100000, 999999, 1000000, 10**12,
        10**12 - 1, 123456789, 50000, 1001001]
while len(vals) < 20:
    d = random.randint(4, 12)
    v = random.randint(10**(d - 1), 10**d - 1)
    if v not in vals and v not in (1250000, 999):
        vals.append(v)
print(json.dumps([f"{v}\n" for v in vals]))
