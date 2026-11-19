import json, random
random.seed(1902)

cap = [[1, 2, 3, 4, 5, 6], [30, 29, 28, 27, 26, 25], [20, 20, 20, 20, 20, 20],
       [15, 25, 25, 20, 18, 25], [10, 12, 35, 30, 35, 20], [-5, -3, -8, -1, -1, -4],
       [0, 0, 0, 0, 0, 1], [16, 18, 22, 27, 29, 29], [5, 40, 3, 2, 1, 0],
       [18, 17, 21, 24, 28, 31], [-10, 0, 5, 12, 20, 25]]
seen = {"17 19 22 26 30 31\n"}
out = []
for a in cap:
    s = " ".join(map(str, a)) + "\n"
    if s not in seen:
        seen.add(s); out.append(s)
while len(out) < 17:
    a = [random.randint(10, 38) for _ in range(6)]
    s = " ".join(map(str, a)) + "\n"
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
