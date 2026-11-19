import json, random
random.seed(508)
tests = [[7], [-1000000], [1000000], [3, -3], [-5, -8, -1], [10, 20, 30, 40],
         [1000000] * 999, [-1000000] * 999, [1, -1] * 10, [100, -250, 75, 0][:3]]
for n in [5, 20, 100, 500, 999, 999]:
    tests.append([random.choice([-1, 1]) * random.randint(1, 10**6) for _ in range(n)])
for n in [8, 50]:
    tests.append([random.randint(1, 50000) for _ in range(n)])
out = []
for t in tests:
    assert all(x != 0 for x in t) and len(t) + 1 <= 1000
    s = "".join(f"{x}\n" for x in t) + "0\n"
    if s not in out:
        out.append(s)
print(json.dumps(out))
