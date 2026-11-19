import json, random
random.seed(1302)
cases = [
    (800, 600, 0, 0), (800, 600, -1, 0), (800, 600, 0, -1), (800, 600, 799, 599),
    (800, 600, 799, 600), (800, 600, 400, 300), (1, 1, 0, 0), (1, 1, 1, 0), (1, 1, 0, 1),
    (4000, 4000, 3999, 3999), (4000, 4000, 4000, 3999), (4000, 4000, -10000, -10000),
    (4000, 4000, 10000, 10000), (1, 4000, 0, 3999), (640, 480, -5, 500), (640, 480, 639, 0),
]
while len(cases) < 20:
    w, h = random.randint(1, 4000), random.randint(1, 4000)
    c = (w, h, random.randint(0, w - 1), random.randint(0, h - 1)) if len(cases) % 2 else \
        (w, h, random.randint(-10000, 10000), random.randint(-10000, 10000))
    if c not in cases:
        cases.append(c)
print(json.dumps([f"{w} {h}\n{x} {y}\n" for w, h, x, y in cases]))
