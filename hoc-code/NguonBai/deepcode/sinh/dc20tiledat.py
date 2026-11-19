import json, random
random.seed(2002)
def ok(k, a):
    p, n = sum(1 for x in a if x >= k), len(a)
    return not ((2000 * p) % n == 0 and (1000 * p) % n != 0)
cases = [(0, [0]), (10, [10]), (10, [9]), (5, [5]), (0, [0, 3, 10]), (10, [9] * 100),
         (10, [10] * 100), (5, [4, 5, 6]), (7, [1, 2, 3]), (1, [0, 0, 1]),
         (6, [i % 11 for i in range(100)]), (8, [8, 7, 9, 2, 10, 8, 1])]
while len(cases) < 18:
    k = random.randint(0, 10)
    n = random.choice([random.randint(2, 20), random.randint(60, 100)])
    a = [random.randint(0, 10) for _ in range(n)]
    if ok(k, a) and (k, a) not in cases:
        cases.append((k, a))
assert all(ok(k, a) for k, a in cases)
print(json.dumps([f"{k}\n" + " ".join(map(str, a)) + "\n" for k, a in cases]))
