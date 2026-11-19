import json, random
random.seed(202)
ds = [0, 1, 59, 60, 61, 119, 120, 600, 9999, 10000, 3599, 3600, 45, 1439, 1440]
while len(ds) < 18:
    x = random.randint(0, 10000)
    if x not in ds and x != 135:
        ds.append(x)
print(json.dumps([f"{x}\n" for x in ds]))
