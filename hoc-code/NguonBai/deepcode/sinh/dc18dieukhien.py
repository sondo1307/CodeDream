import json, random
random.seed(1803)
PUB = {"800 600 50 35\n370 500 5\nLLLUU\n"}
def s(W, H, w, h, x, y, sp, k):
    return f"{W} {H} {w} {h}\n{x} {y} {sp}\n{k}\n"
out = [
    s(1, 1, 1, 1, 0, 0, 1, "L"),
    s(1, 1, 1, 1, 0, 0, 100, "RDUL"),
    s(2000, 2000, 2000, 2000, 0, 0, 100, "RRDDLU"),
    s(800, 600, 50, 35, 0, 0, 5, "LLLUUU"),
    s(800, 600, 50, 35, 750, 565, 5, "RRRDDD"),
    s(800, 600, 50, 35, 748, 563, 5, "RD"),
    s(800, 600, 50, 35, 3, 2, 5, "LUR"),
    s(100, 100, 10, 10, 45, 45, 7, "RRRRRRRRRRLLLL"),
    s(2000, 2000, 1, 1, 1000, 1000, 100, "U" * 1000),
    s(2000, 2000, 1, 1, 0, 0, 1, "R" * 1000),
    s(500, 400, 20, 20, 240, 190, 3, "UDUDLRLR"),
    s(300, 200, 300, 10, 0, 50, 10, "LRLRUUUUUUUD"),
]
while len(out) < 18:
    W = random.randint(1, 2000); H = random.randint(1, 2000)
    w = random.randint(1, W); h = random.randint(1, H)
    x = random.randint(0, W - w); y = random.randint(0, H - h)
    sp = random.randint(1, 100)
    n = random.choice([random.randint(1, 50), random.randint(500, 1000)])
    k = "".join(random.choice("LRUD") for _ in range(n))
    t = s(W, H, w, h, x, y, sp, k)
    if t not in out and t not in PUB:
        out.append(t)
print(json.dumps(out))
