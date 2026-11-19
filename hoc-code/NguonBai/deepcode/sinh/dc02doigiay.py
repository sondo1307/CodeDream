import json, random
random.seed(204)
ds = [0, 1, 59, 60, 61, 3599, 3600, 3601, 86399, 86340, 43200, 7200, 36000, 3660, 82800]
while len(ds) < 19:
    x = random.randint(0, 86399)
    if x not in ds and x != 3725:
        ds.append(x)
print(json.dumps([f"{x}\n" for x in ds]))
