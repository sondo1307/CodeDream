import json, random
random.seed(1405)
tests = []
# 1: nho nhat, trung tam
tests.append(((0, 0, 1), [(0, 0)]))
tests.append(((0, 0, 1), [(1, 1)]))
tests.append(((2000, 2000, 1000), [(2000, 1000), (1000, 2000), (1293, 1293), (1292, 1292), (0, 0)]))
# bien: tren duong tron (3-4-5)
tests.append(((100, 100, 5), [(103, 104), (104, 103), (97, 96), (105, 100), (100, 95), (104, 104), (106, 100)]))
tests.append(((500, 500, 1000), [(0, 0), (2000, 2000), (1500, 500), (500, 1500), (1210, 1210)]))
tests.append(((1000, 1000, 13), [(1005, 1012), (1012, 1006), (988, 995), (1000, 1013), (1000, 1014)]))
tests.append(((50, 60, 3), [(0, 0)] * 4))  # toan truot
tests.append(((50, 60, 30), [(50, 60)] * 3 + [(70, 80)]))  # toan trung
def ngau(cx, cy, r, n, gan):
    pts = []
    for _ in range(n):
        if gan:
            x = min(2000, max(0, cx + random.randint(-r - 3, r + 3)))
            y = min(2000, max(0, cy + random.randint(-r - 3, r + 3)))
        else:
            x, y = random.randint(0, 2000), random.randint(0, 2000)
        pts.append((x, y))
    return pts
while len(tests) < 18:
    cx, cy, r = random.randint(0, 2000), random.randint(0, 2000), random.randint(1, 1000)
    n = 100 if len(tests) >= 15 else random.randint(2, 30)
    tests.append(((cx, cy, r), ngau(cx, cy, r, n, len(tests) % 2 == 0)))
out = []
for (cx, cy, r), pts in tests:
    out.append(f"{cx} {cy} {r}\n{len(pts)}\n" + "".join(f"{x} {y}\n" for x, y in pts))
print(json.dumps(out))
