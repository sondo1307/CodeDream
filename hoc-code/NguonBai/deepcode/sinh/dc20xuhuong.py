import json, random
random.seed(2005)
def bo(v):
    return f"{len(v)}\n" + " ".join(map(str, v)) + "\n"
cases = [[0, 1], [1, 0], [5, 5], [0, 1000000], [1000000, 0], [0, 0, 0, 0],
         [10, 20, 30, 40], [40, 30, 20, 10], [10, 20, 15, 10], [10, 5, 20, 10],
         [100, 100, 101], [100, 100, 99], [50, 80, 30, 60], [60, 30, 80, 50],
         list(range(0, 1000000, 10101))[:100], list(range(999999, 0, -9999))[:100]]
cases.append([random.randint(0, 1000000) for _ in range(100)])
v = [random.randint(0, 1000) for _ in range(99)]
cases.append(v + [v[0]])
cases.append([random.randint(0, 10) for _ in range(30)])
assert all(2 <= len(c) <= 100 and all(0 <= x <= 10**6 for x in c) for c in cases)
t = [bo(c) for c in cases]
assert len(set(t)) == len(t)
print(json.dumps(t))
