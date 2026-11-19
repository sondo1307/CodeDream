import json, random
random.seed(1804)
PUB = {"600 10\n3\n0 5\n550 6\n-40 70\n"}
def s(H, t, ds):
    return f"{H} {t}\n{len(ds)}\n" + "".join(f"{y} {v}\n" for y, v in ds)
out = [
    s(1, 0, [(0, 1)]),                       # t = 0, con lai
    s(1, 1, [(0, 1)]),                       # vua cham H -> roi
    s(600, 0, [(-1000, 50), (599, 1)]),
    s(600, 1, [(599, 1), (598, 1), (-1000, 50)]),   # bien y + v = H
    s(100, 10, [(0, 10), (0, 9), (-10, 11)]),       # 100 roi, 90 con, 100 roi
    s(2000, 10000, [(-1000, 1)]),            # t lon: -1000+10000 >= 2000 -> roi
    s(2000, 2999, [(-1000, 1)]),             # -1000+2999 = 1999 con
    s(2000, 3000, [(-1000, 1)]),             # = 2000 roi
    s(2000, 10000, [(-1000, 1), (1999, 50), (0, 1), (-1, 1)]),
    s(50, 3, [(-200, 5)] * 5),               # tat ca con lai
    s(50, 100, [(0, 1)] * 6),                # tat ca roi
]
# n lon, t nho
ds = [(random.randint(-1000, 1999), random.randint(1, 50)) for _ in range(1000)]
out.append(s(2000, 20, ds))
ds = [(random.randint(-1000, 599), random.randint(1, 50)) for _ in range(1000)]
out.append(s(600, 30, ds))
# t lon, n nho
ds = [(random.randint(-1000, 1999), random.randint(1, 50)) for _ in range(20)]
out.append(s(2000, 10000, [(y, 1) for y, _ in ds]))
while len(out) < 18:
    H = random.randint(1, 2000); t = random.randint(0, 100); n = random.randint(1, 60)
    ds = [(random.randint(-1000, H - 1), random.randint(1, 50)) for _ in range(n)]
    x = s(H, t, ds)
    if x not in out and x not in PUB:
        out.append(x)
print(json.dumps(out))
