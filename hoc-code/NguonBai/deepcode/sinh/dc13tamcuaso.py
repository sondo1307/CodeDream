import json, random
random.seed(1301)
cases = [(1, 1), (4000, 4000), (1, 4000), (4000, 1), (2, 3), (3, 2), (1920, 1080),
         (1280, 720), (801, 601), (640, 480), (999, 1), (7, 7), (1024, 768)]
while len(cases) < 18:
    c = (random.randint(1, 4000), random.randint(1, 4000))
    if c not in cases and c != (800, 600):
        cases.append(c)
print(json.dumps([f"{w}\n{h}\n" for w, h in cases]))
