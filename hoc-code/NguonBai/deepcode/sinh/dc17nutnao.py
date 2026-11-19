import json, random
random.seed(1705)
PUB = '3\nSTART 300 260 200 58\nBOARD 300 335 200 55\nQUIT 300 410 200 55\n4\n400 280\n400 330\n310 450\n799 599\n'
NAMES = ["START", "BOARD", "QUIT", "OPTIONS", "SHOP", "HELP", "LEVEL", "SOUND", "MUSIC", "EXIT", "PLAY", "BACK"]
tests = []
def on_edge(b, px, py):
    _, x, y, w, h = b
    return (px in (x, x + w) and y <= py <= y + h) or (py in (y, y + h) and x <= px <= x + w)
def overlap(a, b):
    return a[1] < b[1] + b[3] and b[1] < a[1] + a[3] and a[2] < b[2] + b[4] and b[2] < a[2] + a[4]
def add(btns, clicks):
    assert 1 <= len(btns) <= 10 and 1 <= len(clicks) <= 100
    assert len({b[0] for b in btns}) == len(btns)
    for i in range(len(btns)):
        for j in range(i):
            assert not overlap(btns[i], btns[j])
    for px, py in clicks:
        assert not any(on_edge(b, px, py) for b in btns)  # tránh nhấn đúng cạnh (đề không nói rõ)
    s = f"{len(btns)}\n" + "".join(f"{n} {x} {y} {w} {h}\n" for n, x, y, w, h in btns)
    s += f"{len(clicks)}\n" + "".join(f"{a} {b}\n" for a, b in clicks)
    if s not in tests and s != PUB:
        tests.append(s)
def rand_btns(k, W=800, H=600):
    btns = []
    names = random.sample(NAMES, k)
    while len(btns) < k:
        w, h = random.randint(20, 200), random.randint(20, 100)
        b = (names[len(btns)], random.randint(0, W - w), random.randint(0, H - h), w, h)
        if not any(overlap(b, c) for c in btns):
            btns.append(b)
    return btns
def rand_clicks(btns, m, W=800, H=600):
    cl = []
    while len(cl) < m:
        if random.random() < 0.6:
            _, x, y, w, h = random.choice(btns)
            p = (random.randint(x + 1, x + w - 1), random.randint(y + 1, y + h - 1))
        else:
            p = (random.randint(0, W), random.randint(0, H))
        if not any(on_edge(b, *p) for b in btns):
            cl.append(p)
    return cl
menu = [("START", 300, 260, 200, 58), ("BOARD", 300, 335, 200, 55), ("QUIT", 300, 410, 200, 55)]
add([("PLAY", 10, 10, 100, 50)], [(50, 30)])
add([("PLAY", 10, 10, 100, 50)], [(5, 5)])
add([("PLAY", 10, 10, 100, 50)], [(11, 11), (109, 59), (111, 30), (50, 61), (9, 30), (50, 9)])
add(menu, [(301, 261), (499, 317), (400, 325), (400, 400), (450, 464), (0, 0), (800, 600)])
add(menu, [(350, 300)])
add(menu, [(100, 100), (200, 200), (600, 300)])
add([("LEFT", 0, 0, 100, 100), ("RIGHT", 100, 0, 100, 100)], [(50, 50), (150, 50), (250, 50), (99, 99), (101, 1)])
while len(tests) < 12:
    k = random.randint(1, 10)
    b = rand_btns(k)
    add(b, rand_clicks(b, random.randint(1, 15)))
while len(tests) < 16:
    b = rand_btns(10)
    add(b, rand_clicks(b, 100))
b = rand_btns(10)
add(b, rand_clicks(b, 100))
print(json.dumps(tests))
