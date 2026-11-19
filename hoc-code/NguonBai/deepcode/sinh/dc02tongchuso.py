import json, random
random.seed(203)
ds = [100, 999, 101, 109, 190, 910, 555, 123, 900, 990, 809, 111, 789]
while len(ds) < 18:
    x = random.randint(100, 999)
    if x not in ds and x != 472:
        ds.append(x)
print(json.dumps([f"{x}\n" for x in ds]))
