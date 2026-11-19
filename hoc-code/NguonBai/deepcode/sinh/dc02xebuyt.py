import json, random
random.seed(205)
cap = [(1, 1), (1, 100), (10000, 1), (10000, 100), (9999, 100), (10000, 3),
       (100, 100), (101, 100), (99, 100), (5, 5), (5, 6), (6, 5), (48, 16), (49, 16), (37, 45)]
while len(cap) < 19:
    c = (random.randint(1, 10000), random.randint(1, 100))
    if c not in cap and c != (45, 16):
        cap.append(c)
print(json.dumps([f"{n}\n{k}\n" for n, k in cap]))
