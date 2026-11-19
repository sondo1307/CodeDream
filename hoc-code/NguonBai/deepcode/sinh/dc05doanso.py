import json, random
random.seed(509)

def lam(s, gs):
    assert 1 <= s <= 100 and gs[-1] == s and s not in gs[:-1]
    assert all(-1000 <= g <= 1000 for g in gs)
    return f"{s}\n" + "".join(f"{g}\n" for g in gs)

def nhi_phan(s):
    lo, hi, gs = 1, 100, []
    while True:
        m = (lo + hi) // 2
        gs.append(m)
        if m == s:
            return gs
        if m < s:
            lo = m + 1
        else:
            hi = m - 1

tests = [
    (1, [1]),
    (50, [50]),
    (1, [100, 50, 2, 1]),
    (100, [1, 50, 99, 100]),
    (42, [0, -1000, 1000, 101, -1, 42]),
    (7, [1000, -1000, 0, 101, 7]),
    (73, nhi_phan(73)),
    (1, nhi_phan(1)),
    (100, nhi_phan(100)),
    (30, [20, 20, 40, 40, 30]),
    (55, [60, 0, 50, 200, 54, 56, -5, 55]),
    (2, [1, 3, 1, 3, 2]),
    (99, [100, 98, 100, 101, 99]),
]
# random play with invalid guesses mixed in
for s, n in [(17, 30), (88, 200), (64, 900), (5, 15)]:
    gs = []
    for _ in range(n):
        if random.random() < 0.25:
            g = random.choice([random.randint(-1000, 0), random.randint(101, 1000)])
        else:
            g = random.randint(1, 100)
            while g == s:
                g = random.randint(1, 100)
        gs.append(g)
    tests.append((s, gs + [s]))
# all 99 wrong values once each, then correct
s = 61
gs = [g for g in range(1, 101) if g != s]
random.shuffle(gs)
tests.append((s, gs + [s]))
out = [lam(s, gs) for s, gs in tests]
assert len(set(out)) == len(out)
print(json.dumps(out))
