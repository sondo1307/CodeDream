import json, random
random.seed(1802)
PUB = {"800 50 780\n", "800 50 -12\n"}
cases = [(1, 1, 0), (1, 1, 5000), (1, 1, -5000), (2000, 2000, 7), (2000, 1, 1999), (2000, 1, 2000),
         (800, 50, 750), (800, 50, 751), (800, 50, 0), (800, 50, -1), (800, 50, 400),
         (2000, 37, -5000), (2000, 37, 5000), (640, 64, 320), (100, 99, 1)]
out = [f"{a} {b} {c}\n" for a, b, c in cases]
while len(out) < 19:
    W = random.randint(1, 2000); w = random.randint(1, W); x = random.randint(-5000, 5000)
    t = f"{W} {w} {x}\n"
    if t not in out and t not in PUB:
        out.append(t)
print(json.dumps(out))
