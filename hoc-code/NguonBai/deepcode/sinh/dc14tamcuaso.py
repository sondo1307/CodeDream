import json, random
random.seed(1401)
cap = [(1, 1), (4000, 4000), (1, 4000), (4000, 1), (2, 3), (3, 2), (799, 601),
       (1920, 1080), (1366, 768), (640, 480), (1001, 999), (5, 7), (1024, 768)]
while len(cap) < 18:
    c = (random.randint(1, 4000), random.randint(1, 4000))
    if c not in cap and c != (800, 600):
        cap.append(c)
print(json.dumps([f"{w}\n{h}\n" for w, h in cap]))
