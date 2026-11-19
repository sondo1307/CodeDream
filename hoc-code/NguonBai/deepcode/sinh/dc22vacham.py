import json, random
random.seed(2203)

def fmt(a, b):
    return " ".join(map(str, a)) + "\n" + " ".join(map(str, b)) + "\n"

out = [
    fmt((0, 0, 10, 10), (10, 0, 10, 10)),      # chạm mép phải
    fmt((0, 0, 10, 10), (0, 10, 10, 10)),      # chạm mép dưới
    fmt((0, 0, 10, 10), (10, 10, 5, 5)),       # chạm góc
    fmt((0, 0, 10, 10), (9, 9, 5, 5)),         # chồng 1x1
    fmt((0, 0, 10, 10), (2, 2, 3, 3)),         # nằm hẳn bên trong
    fmt((5, 5, 1, 1), (5, 5, 1, 1)),           # trùng nhau
    fmt((0, 0, 10, 10), (-10, 0, 10, 10)),     # chạm mép trái
    fmt((0, 0, 10, 10), (0, -10, 10, 10)),     # chạm mép trên
    fmt((0, 0, 10, 10), (-5, 3, 30, 2)),       # hình chữ thập
    fmt((-10000, -10000, 10000, 10000), (10000, 10000, 10000, 10000)),
    fmt((-10000, -10000, 10000, 10000), (-1, -1, 10000, 10000)),
    fmt((-10000, -10000, 1, 1), (10000, 10000, 1, 1)),
    fmt((100, 100, 50, 50), (300, 100, 50, 50)),  # cách xa theo x, trùng y
    fmt((100, 100, 50, 50), (100, 300, 50, 50)),  # cách xa theo y, trùng x
    fmt((0, 0, 10000, 1), (5000, -5000, 1, 10000)),
]
seen = set(out) | {"300 500 100 20\n350 490 20 20\n", "300 500 100 20\n400 500 20 20\n"}
while len(out) < 20:
    a = (random.randint(-200, 200), random.randint(-200, 200), random.randint(1, 150), random.randint(1, 150))
    b = (random.randint(-200, 200), random.randint(-200, 200), random.randint(1, 150), random.randint(1, 150))
    s = fmt(a, b)
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
