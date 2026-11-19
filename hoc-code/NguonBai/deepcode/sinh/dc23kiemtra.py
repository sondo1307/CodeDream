import json, random
random.seed(2301)
cap = [(0, 0), (10**9, 10**9), (-10**9, -10**9), (10**9, -10**9), (-10**9, 10**9),
       (5, 6), (6, 5), (-3, 3), (0, -7), (100, 100), (-42, -42), (1, 0),
       (999999999, 1000000000), (-1, 1)]
while len(cap) < 18:
    x = random.randint(-10**6, 10**6)
    y = x if random.random() < 0.3 else random.randint(-10**6, 10**6)
    if (x, y) not in cap:
        cap.append((x, y))
cap = [c for c in cap if c != (150000, 150000)]
print(json.dumps([f"{x}\n{y}\n" for x, y in cap]))
