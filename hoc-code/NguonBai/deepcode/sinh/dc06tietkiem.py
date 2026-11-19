import json, random
random.seed(606)
tests = [
    ["thoat"],
    ["xem", "thoat"],
    ["rut 1", "thoat"],
    ["nap 1000000", "rut 1000000", "xem", "thoat"],
    ["nap 1", "rut 2", "rut 1", "rut 1", "thoat"],
    ["hello", "an kem", "choi game", "thoat"],
    ["nap 500", "nap 500", "rut 999", "xem", "rut 1", "xem", "thoat"],
    ["nap 1000000"] * 99 + ["thoat"],
    ["nap 100000", "rut 100001", "rut 100000", "rut 1", "xem", "thoat"],
]
invalid = ["an kem", "hello", "mua keo", "di choi", "ngu"]
for n, seed_inv in [(99, True), (99, False), (60, True), (30, True), (15, True), (8, False)]:
    t = []
    bal = 0
    for _ in range(n):
        r = random.random()
        if r < 0.35:
            x = random.randint(1, 1000000)
            t.append("nap %d" % x)
        elif r < 0.7:
            if bal > 0 and random.random() < 0.6:
                x = random.randint(1, min(bal, 1000000))
            else:
                x = random.randint(1, 1000000)
            t.append("rut %d" % x)
        elif r < 0.85 or not seed_inv:
            t.append("xem")
        else:
            t.append(random.choice(invalid))
        p = t[-1].split()
        if p[0] == "nap":
            bal += int(p[1])
        elif p[0] == "rut" and int(p[1]) <= bal:
            bal -= int(p[1])
    t.append("thoat")
    tests.append(t)
out = []
for t in tests:
    assert len(t) <= 100 and t[-1] == "thoat" and "thoat" not in t[:-1]
    for c in t:
        p = c.split()
        if p[0] in ("nap", "rut"):
            assert len(p) == 2 and 0 < int(p[1]) <= 10**6, c
    s = "\n".join(t) + "\n"
    assert s not in out
    out.append(s)
print(json.dumps(out))
