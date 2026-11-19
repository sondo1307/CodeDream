import json, random
random.seed(902)
vals = [-50, 100, 0, -1, 1, 36, 38, 30, -20, -18, -17, 99, 10, 5]
pub = {25, 37, -40}
while len(vals) < 18:
    x = random.randint(-50, 100)
    if x not in vals and x not in pub:
        vals.append(x)
print(json.dumps([f"{v}\n" for v in vals]))
