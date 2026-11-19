import json, random
random.seed(703)
cap = [[1, 2, 3], [3, 2, 1], [5, 5, 5], [0, 0, 0], [7, 7, 7, 7], [10, 9, 10, 9],
       [4, 8, 8, 8, 2], [0, 100, 50], [1, 1, 2], [30, 1, 30, 1, 1],
       list(range(1, 101)), [100] * 100, [9, 9] + [1] * 98]
while len(cap) < 19:
    n = random.choice([random.randint(3, 12), random.randint(60, 100)])
    hi = random.choice([10, 30, 100, 1000])
    cap.append([random.randint(0, hi) for _ in range(n)])
out, seen = [], {"15 30 22 8 30 19\n"}
for c in cap:
    s = " ".join(map(str, c)) + "\n"
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
