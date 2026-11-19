import json, random
random.seed(1201)
tests = []
def mk(gd):
    return f"{len(gd)}\n" + "".join(f"{l} {t}\n" for l, t in gd)
tests.append(mk([("THU", 1)]))
tests.append(mk([("CHI", 1)]))
tests.append(mk([("THU", 10**9)]))
tests.append(mk([("CHI", 10**9)]))
tests.append(mk([("THU", 100000), ("CHI", 100000)]))          # so du 0
tests.append(mk([("THU", 5000), ("THU", 7000), ("THU", 3000)]))  # chi = 0
tests.append(mk([("CHI", 20000), ("CHI", 15000)]))             # thu = 0
tests.append(mk([("THU", 10**9)] * 100))
tests.append(mk([("CHI", 10**9)] * 100))
tests.append(mk([("THU" if i % 2 == 0 else "CHI", 10**9) for i in range(100)]))
tests.append(mk([("CHI", 30000), ("THU", 200000), ("CHI", 45000), ("THU", 50000), ("CHI", 12000)]))
for k in range(7):
    n = random.choice([random.randint(2, 15), random.randint(50, 100)])
    big = k % 2 == 0
    gd = [(random.choice(["THU", "CHI"]),
           random.randint(1, 10**9) if big else random.randint(1, 500) * 1000) for _ in range(n)]
    tests.append(mk(gd))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
