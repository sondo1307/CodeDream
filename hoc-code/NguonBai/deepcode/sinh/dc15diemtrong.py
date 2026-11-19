import json, random
random.seed(1502)

PUB = {"300 250 200 60\n350 280\n", "300 250 200 60\n500 280\n"}
cap = [
    (0, 0, 1, 1, 0, 0),          # trung, nho nhat
    (0, 0, 1, 1, 1, 0),          # truot mep phai
    (0, 0, 1, 1, 0, 1),          # truot mep duoi
    (100, 100, 50, 40, 100, 100),  # goc tren-trai: trung
    (100, 100, 50, 40, 149, 139),  # goc duoi-phai trong: trung
    (100, 100, 50, 40, 150, 139),  # x = x+w: truot
    (100, 100, 50, 40, 149, 140),  # y = y+h: truot
    (100, 100, 50, 40, 99, 120),   # ben trai: truot
    (100, 100, 50, 40, 120, 99),   # ben tren: truot
    (2000, 2000, 500, 500, 2499, 2499),  # max: trung
    (2000, 2000, 500, 500, 2500, 2500),  # max: truot
    (2000, 2000, 500, 500, 3000, 3000),
    (2000, 2000, 500, 500, 0, 0),
    (0, 0, 500, 500, 3000, 0),
    (1500, 0, 500, 1, 1999, 0),
]
out, seen = [], set()
def add(c):
    s = "%d %d %d %d\n%d %d\n" % c
    if s not in seen and s not in PUB:
        seen.add(s); out.append(s)
for c in cap:
    add(c)
while len(out) < 19:
    x, y = random.randint(0, 2000), random.randint(0, 2000)
    w, h = random.randint(1, 500), random.randint(1, 500)
    if len(out) % 2:
        px, py = random.randint(x, x + w - 1), random.randint(y, y + h - 1)
    else:
        px, py = random.randint(0, 3000), random.randint(0, 3000)
    add((x, y, w, h, px, py))
print(json.dumps(out))
