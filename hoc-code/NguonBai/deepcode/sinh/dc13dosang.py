import json, random
random.seed(1303)
cases = [(0, 0, 0), (255, 255, 255), (255, 0, 0), (0, 255, 0), (0, 0, 255),
         (128, 128, 128), (127, 127, 127), (128, 128, 127), (0, 218, 0), (0, 217, 0),
         (255, 0, 255), (0, 255, 255), (100, 150, 200)]
seen = set(cases) | {(30, 30, 60), (255, 255, 0)}
while len(cases) < 18:
    c = (random.randint(0, 255), random.randint(0, 255), random.randint(0, 255))
    if c not in seen:
        seen.add(c); cases.append(c)
print(json.dumps([f"{r} {g} {b}\n" for r, g, b in cases]))
