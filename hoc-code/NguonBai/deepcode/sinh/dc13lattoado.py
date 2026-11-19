import json, random
random.seed(1304)
cases = [(2, 2, 0, 0), (4000, 4000, 0, 0), (4000, 4000, 2000, 2000), (4000, 4000, -2000, -2000),
         (2, 2, -2000, 2000), (2, 2, 2000, -2000), (801, 601, 1, -1), (3, 5, 0, 0),
         (800, 600, 400, 300), (800, 600, -400, -300), (1920, 1080, 960, -540), (640, 480, 0, 240)]
seen = set(cases) | {(800, 600, 100, 50), (800, 600, -200, -100)}
while len(cases) < 18:
    c = (random.randint(2, 4000), random.randint(2, 4000), random.randint(-2000, 2000), random.randint(-2000, 2000))
    if c not in seen:
        seen.add(c); cases.append(c)
print(json.dumps([f"{w} {h}\n{x} {y}\n" for w, h, x, y in cases]))
