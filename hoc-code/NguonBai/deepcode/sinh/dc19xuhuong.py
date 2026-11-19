import json, random
random.seed(1905)

cap = [[1, 2], [2, 1], [5, 5], [7, 7, 7, 7], list(range(1, 31)), list(range(30, 0, -1)),
       [10] * 30, [1, 3, 2, 4, 3, 5, 4, 6], [-3, -1, -1, -5, 0, 0, 2],
       [0, 100, 0, 100, 0], [20, 22, 22, 25, 24, 24, 24, 30]]
seen = {"3 5 5 4 6\n"}
out = []
for a in cap:
    s = " ".join(map(str, a)) + "\n"
    if s not in seen:
        seen.add(s); out.append(s)
while len(out) < 18:
    n = random.choice([30, random.randint(2, 30)])
    a = [random.randint(15, 25) for _ in range(n)]
    s = " ".join(map(str, a)) + "\n"
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
