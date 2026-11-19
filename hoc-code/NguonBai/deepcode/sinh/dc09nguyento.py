import json, random
random.seed(904)
cap = [(1, 1), (1, 2), (2, 2), (1, 2000), (1999, 1999), (2000, 2000), (1990, 2000),
       (1, 10), (4, 4), (90, 96), (114, 126), (1327, 1361), (97, 97), (8, 10), (1500, 2000),
       (2, 3)]
pub = {(10, 30), (24, 28)}
while len(cap) < 20:
    a = random.randint(1, 2000); b = random.randint(a, min(2000, a + random.choice([5, 50, 300])))
    if (a, b) not in cap and (a, b) not in pub:
        cap.append((a, b))
print(json.dumps([f"{a}\n{b}\n" for a, b in cap]))
