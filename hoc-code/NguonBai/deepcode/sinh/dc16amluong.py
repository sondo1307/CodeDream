import json, random
random.seed(1602)
vals = [0, 100, -1, 101, -1000, 1000, 1, 99, 50, 5, 10, -50, 7, 63, 200, 999, -999]
while len(vals) < 19:
    v = random.randint(-1000, 1000)
    if v not in vals and v not in (35, 150):
        vals.append(v)
print(json.dumps([f"{v}\n" for v in vals]))
