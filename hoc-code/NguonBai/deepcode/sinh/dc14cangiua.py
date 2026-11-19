import json, random
random.seed(1402)
cap = [(1, 1, 1, 1), (4000, 4000, 4000, 4000), (4000, 4000, 1, 1), (4000, 1, 3999, 1),
       (10, 10, 10, 10), (11, 9, 4, 2), (7, 5, 2, 3), (1920, 1080, 301, 77),
       (2, 2, 1, 1), (3, 3, 2, 2), (999, 777, 998, 776), (640, 480, 640, 1),
       (1, 4000, 1, 2001)]
while len(cap) < 18:
    W, H = random.randint(1, 4000), random.randint(1, 4000)
    c = (W, H, random.randint(1, W), random.randint(1, H))
    if c not in cap and c != (800, 600, 200, 100):
        cap.append(c)
print(json.dumps([f"{a} {b}\n{c} {d}\n" for a, b, c, d in cap]))
