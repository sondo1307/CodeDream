import json, random
random.seed(1505)

PUB = {"3 2 10\n", "4 1 6\n"}
cap = [(1, 1, 1), (1, 60, 200), (20, 60, 200), (20, 1, 200), (1, 1, 200), (2, 1, 7),
       (5, 3, 1), (3, 5, 15), (3, 5, 16), (20, 10, 200), (7, 60, 61), (4, 4, 32), (2, 60, 120)]
out, seen = [], set()
def add(c):
    s = "%d %d %d\n" % c
    if s not in seen and s not in PUB:
        seen.add(s); out.append(s)
for c in cap:
    add(c)
while len(out) < 18:
    add((random.randint(1, 20), random.randint(1, 60), random.randint(1, 200)))
print(json.dumps(out))
