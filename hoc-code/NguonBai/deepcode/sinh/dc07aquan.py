import json, random
random.seed(706)
cap = [[5], [0], [10, 10], [7, 7, 7, 7], [100] * 100, [9, 10], [10, 9], [0, 1],
       [10, 10, 10, 9], [3, 8, 8, 3], [5, 5, 5, 4, 4, 4], [1] * 99 + [2],
       [2] + [1] * 99, list(range(1, 101)), [0, 0, 100]]
while len(cap) < 19:
    n = random.choice([random.randint(2, 12), random.randint(50, 100)])
    hi = random.choice([5, 10, 100])
    cap.append([random.randint(0, hi) for _ in range(n)])
out, seen = [], {"7 10 8 10 9\n"}
for c in cap:
    s = " ".join(map(str, c)) + "\n"
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
