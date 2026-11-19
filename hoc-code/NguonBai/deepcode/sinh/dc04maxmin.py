import json, random
random.seed(404)

def de(ds):
    return f"{len(ds)}\n" + "".join(f"{x}\n" for x in ds)

tests = [
    [0],
    [100],
    [57],
    [3, 9],
    [9, 3],
    [80, 80, 80, 80],
    [0, 100],
    [100, 0, 50],
    [100, 20, 30, 40, 0],
    [0, 0, 100, 100, 50, 50],
    [45, 72, 72, 13, 13, 60, 31],
    [0] * 50,
    [100] * 50,
]
for n in (10, 25, 50, 50, 50):
    tests.append([random.randint(0, 100) for _ in range(n)])
tests.append([random.randint(40, 60) for _ in range(49)])
print(json.dumps([de(t) for t in tests]))
