import json, random
random.seed(1306)
THUONG = ["KEYDOWN", "KEYUP", "MOUSEMOTION"]
def dong(*ev):
    return " ".join(ev) if ev else "NONE"
def ngau(n, p_none=0.3, p_quit=0.0, max_ev=4):
    out = []
    for _ in range(n):
        if random.random() < p_none:
            out.append("NONE"); continue
        ev = [random.choice(THUONG) for _ in range(random.randint(1, max_ev))]
        if random.random() < p_quit:
            ev.insert(random.randrange(len(ev) + 1), random.choice(["QUIT", "ESC"]))
        out.append(" ".join(ev))
    return out
tests = [
    ["NONE"], ["QUIT"], ["ESC"], ["KEYDOWN"],
    ["ESC KEYUP KEYUP", "KEYDOWN"],
    ["NONE", "NONE", "NONE"],
    ["KEYDOWN QUIT ESC MOUSEMOTION", "KEYDOWN", "QUIT"],
    ["MOUSEMOTION", "KEYDOWN KEYUP", "NONE", "KEYDOWN KEYUP ESC"],
    ["QUIT", "NONE", "KEYDOWN"],
    ["KEYDOWN KEYDOWN KEYDOWN KEYDOWN KEYDOWN"] * 3 + ["KEYUP ESC"],
    ngau(1000, p_none=0.0, max_ev=10),
    ["NONE"] * 1000,
    ngau(999, p_none=0.4) + ["QUIT"],
    ngau(500) + ["MOUSEMOTION QUIT KEYUP"] + ngau(499),
    ngau(30), ngau(50),
]
r = ngau(200); r[120] = "ESC"; tests.append(r)
r = ngau(80); r[40] = "KEYDOWN QUIT"; r[60] = "ESC"; tests.append(r)
print(json.dumps([f"{len(t)}\n" + "\n".join(t) + "\n" for t in tests]))
