import json, random
random.seed(701)
cap = [[7], [1], [1000000], [5, 5], [3, 9], [9, 3], [1, 2, 3, 4, 5], [100] * 100,
       list(range(1, 101)), list(range(100, 0, -1)), [42, 17, 42]]
while len(cap) < 18:
    n = random.choice([random.randint(2, 15), random.randint(50, 100)])
    cap.append([random.randint(1, 999) for _ in range(n)])
out, seen = [], {"12 5 33 8\n"}
for c in cap:
    s = " ".join(map(str, c)) + "\n"
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
