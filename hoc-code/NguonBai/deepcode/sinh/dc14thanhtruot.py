import json, random
random.seed(1404)
def rlog(n, p="WS-"):
    return "".join(random.choice(p) for _ in range(n))
cap = [
    (2, 1, 0, 1, "-"), (2, 1, 1, 1, "W"), (2, 1, 0, 50, "S"),
    (600, 100, 250, 5, "-----"), (600, 100, 0, 6, "WWWW"), (600, 100, 500, 6, "SSSS"),
    (100, 50, 25, 50, "SWSWSW"), (2000, 1, 1000, 50, "S" * 1000), (2000, 1999, 0, 1, rlog(1000)),
    (2000, 100, 950, 1, rlog(1000)), (500, 80, 210, 7, "S" * 40 + "W" * 70 + "-" * 10),
    (300, 60, 12, 6, "WW--SS"), (1000, 200, 400, 3, rlog(50)), (800, 150, 325, 10, rlog(200, "WS")),
]
while len(cap) < 18:
    H = random.randint(2, 2000); h = random.randint(1, H - 1)
    cap.append((H, h, random.randint(0, H - h), random.randint(1, 50), rlog(random.randint(1, 1000))))
print(json.dumps([f"{H} {h} {y} {s}\n{l}\n" for H, h, y, s, l in cap]))
