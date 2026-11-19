import json, random
random.seed(1503)

PUB = {"0 0 10 10\n5 5 10 10\n", "0 0 10 10\n10 0 10 10\n"}
cap = [
    ((0, 0, 1, 1), (0, 0, 1, 1)),          # trung nhau
    ((0, 0, 1, 1), (1, 1, 1, 1)),          # cham goc
    ((0, 0, 10, 10), (0, 10, 10, 10)),     # cham mep duoi
    ((0, 0, 10, 10), (-10, 0, 10, 10)),    # cham mep trai
    ((0, 0, 10, 10), (9, 9, 10, 10)),      # giao 1x1
    ((0, 0, 100, 100), (20, 30, 5, 5)),    # B nam trong A
    ((20, 30, 5, 5), (0, 0, 100, 100)),    # A nam trong B
    ((0, 0, 100, 10), (40, -50, 10, 200)), # hinh chu thap
    ((0, 0, 10, 10), (5, 20, 10, 10)),     # chong theo x, khong theo y
    ((0, 0, 10, 10), (20, 5, 10, 10)),     # chong theo y, khong theo x
    ((-10000, -10000, 10000, 10000), (0, 0, 10000, 10000)),  # cham goc, max
    ((-10000, -10000, 10000, 10000), (-1, -1, 10000, 10000)),
    ((10000, 10000, 10000, 10000), (-10000, -10000, 1, 1)),
    ((-5, -5, 3, 3), (-4, -4, 3, 3)),
]
out, seen = [], set()
def add(a, b):
    s = "%d %d %d %d\n" % a + "%d %d %d %d\n" % b
    if s not in seen and s not in PUB:
        seen.add(s); out.append(s)
for a, b in cap:
    add(a, b)
while len(out) < 20:
    a = (random.randint(-200, 200), random.randint(-200, 200), random.randint(1, 200), random.randint(1, 200))
    b = (random.randint(-200, 200), random.randint(-200, 200), random.randint(1, 200), random.randint(1, 200))
    add(a, b)
print(json.dumps(out))
