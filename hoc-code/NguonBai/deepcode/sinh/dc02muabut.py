import json, random
random.seed(201)
cap = [(1, 1000), (100, 50000), (1, 50000), (100, 1000), (1, 2500), (10, 3000),
       (2, 12000), (99, 49999), (50, 1001), (7, 7000), (12, 4500)]
while len(cap) < 18:
    c = (random.randint(1, 100), random.randint(1000, 50000))
    if c not in cap and c != (3, 5000):
        cap.append(c)
print(json.dumps([f"{n}\n{p}\n" for n, p in cap]))
