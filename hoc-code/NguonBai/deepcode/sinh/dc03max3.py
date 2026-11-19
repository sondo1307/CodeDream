import json, random
random.seed(304)
cases = [(0,0,0),(1000,1000,1000),(1000,0,0),(0,1000,0),(0,0,1000),(5,5,9),(9,5,5),(5,9,9),(9,9,5),
         (3,2,1),(1,2,3),(2,3,1),(1,3,2),(0,1,0),(999,1000,998)]
seen = set(cases) | {(7,15,9),(20,20,3)}
while len(cases) < 19:
    t = tuple(random.randint(0, 1000) for _ in range(3))
    if t not in seen:
        seen.add(t); cases.append(t)
print(json.dumps(['%d\n%d\n%d\n' % t for t in cases]))
