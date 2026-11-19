import json, random
random.seed(1501)

PUB = {"10\n20\n30\n40\n"}
cap = [(0, 0, 1, 1), (-1000, -1000, 1, 1), (1000, 1000, 1000, 1000), (-1000, -1000, 1000, 1000),
       (1000, -1000, 1, 1000), (-1000, 1000, 1000, 1), (0, 0, 7, 9), (-5, -3, 3, 5),
       (-1, -1, 1, 1), (100, 200, 640, 480), (-37, 12, 64, 64), (5, -8, 999, 1)]
out, seen = [], set()
def add(c):
    s = "".join(f"{v}\n" for v in c)
    if s not in seen and s not in PUB:
        seen.add(s); out.append(s)
for c in cap:
    add(c)
while len(out) < 18:
    add((random.randint(-1000, 1000), random.randint(-1000, 1000),
         random.randint(1, 1000), random.randint(1, 1000)))
print(json.dumps(out))
