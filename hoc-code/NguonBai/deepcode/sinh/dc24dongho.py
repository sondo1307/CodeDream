import json, random
random.seed(2401)
ds = [0, 1, 5999, 60, 600, 3599, 3600, 5940, 5959, 119, 61, 1234, 4321, 10]
while len(ds) < 18:
    n = random.randint(0, 5999)
    if n not in ds and n not in (425, 59):
        ds.append(n)
print(json.dumps([f"{n}\n" for n in ds]))
