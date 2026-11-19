import json, random
random.seed(901)
vals = [1, 2, 3, 10, 100, 999, 1000, 7, 50, 500]
pub = {5, 12}
while len(vals) < 16:
    x = random.randint(1, 1000)
    if x not in vals and x not in pub:
        vals.append(x)
print(json.dumps([f"{v}\n" for v in vals]))
