import json, random
random.seed(1406)
cap = [
    (10, 10, 1, 5, 5, 0, 0, 1),            # dung yen
    (10, 10, 4, 4, 4, -20, -20, 1),        # khung nho, van toc lon
    (10, 10, 4, 6, 6, 20, 20, 10000),
    (100, 80, 5, 5, 5, -1, -1, 1),         # nay ngay goc
    (100, 80, 5, 95, 75, 3, 2, 5),
    (100, 80, 5, 90, 40, 5, 0, 1),         # cham dung mep, chua vuot -> khong nay
    (100, 80, 5, 90, 40, 6, 0, 1),
    (2000, 2000, 999, 1000, 1000, 7, -3, 10000),
    (2000, 2000, 1, 1000, 1000, 20, 13, 10000),
    (2000, 1500, 50, 300, 700, -17, 0, 10000),
    (300, 200, 10, 150, 100, 0, -9, 50),
    (640, 480, 15, 320, 240, 7, 5, 1000),
    (50, 1000, 20, 25, 500, 1, 20, 777),
]
while len(cap) < 18:
    W, H = random.randint(10, 2000), random.randint(10, 2000)
    r = random.randint(1, (min(W, H) - 1) // 2)
    x, y = random.randint(r, W - r), random.randint(r, H - r)
    cap.append((W, H, r, x, y, random.randint(-20, 20), random.randint(-20, 20), random.randint(1, 10000)))
print(json.dumps([f"{W} {H} {r}\n{x} {y} {dx} {dy}\n{n}\n" for W, H, r, x, y, dx, dy, n in cap]))
