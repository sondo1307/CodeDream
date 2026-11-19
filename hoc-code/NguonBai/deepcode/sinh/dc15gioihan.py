import json, random
random.seed(1504)

PUB = {"800 64 368 100\nLLLLR\n", "800 64 700 10\nRRRRRRRRRR\n"}
def rnd(n, p=0.5):
    return "".join("R" if random.random() < p else "L" for _ in range(n))
cap = [
    (1, 1, 0, 1, "L"),                    # W = w: luon o 0
    (1, 1, 0, 100, "RLRLR"),
    (2000, 2000, 0, 100, "R" * 1000),
    (10, 3, 0, 1, "L"),                   # bien trai
    (10, 3, 7, 1, "R"),                   # bien phai
    (10, 3, 6, 1, "R"),                   # cham dung bien phai
    (10, 3, 1, 1, "L"),                   # cham dung bien trai
    (100, 10, 50, 100, "R"),              # buoc lon hon man hinh
    (100, 10, 50, 100, "L"),
    (800, 64, 0, 7, "R" * 200 + "L" * 3), # dap bien roi lui
    (800, 64, 736, 7, "L" * 200 + "R" * 3),
    (2000, 1, 1000, 1, "RL" * 500),
    (2000, 50, 975, 3, "L" * 1000),
    (500, 37, 123, 13, "RRLRLLLRRR"),
]
out, seen = [], set()
def add(c):
    s = "%d %d %d %d\n%s\n" % c
    if s not in seen and s not in PUB:
        seen.add(s); out.append(s)
for c in cap:
    add(c)
while len(out) < 20:
    W = random.randint(1, 2000); w = random.randint(1, W)
    x = random.randint(0, W - w); s = random.randint(1, 100)
    n = random.choice([random.randint(1, 30), random.randint(500, 1000)])
    add((W, w, x, s, rnd(n, random.choice([0.3, 0.5, 0.7]))))
print(json.dumps(out))
