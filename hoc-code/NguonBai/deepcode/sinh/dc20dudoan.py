import json, random
from fractions import Fraction as F
random.seed(2006)
def du(p):
    return p[-1] + F(p[-1] - p[0], len(p) - 1)
def ok(rows):
    g = [du(p) for _, p in rows]
    for x in g:
        t = x * 10
        if t.denominator == 2:          # đúng giữa hai giá trị làm tròn
            return False
        if -F(1, 20) < x < 0:           # tránh in -0.0
            return False
    mx = max(g)
    best = [x for x in g if x == mx]
    if len(best) > 1:                   # hòa chỉ chấp nhận khi là số nguyên (float chính xác)
        return mx.denominator == 1
    # khoảng cách tới hạng 2 đủ lớn để float không đảo thứ tự
    rest = [x for x in g if x != mx]
    return not rest or mx - max(rest) > F(1, 10**6)
def bo(k, rows):
    return f"{len(rows)} {k}\n" + "".join(f"{t} " + " ".join(map(str, p)) + "\n" for t, p in rows)
fixed = [
    (2, [("To1", [0, 0])]),
    (2, [("To1", [1000, 0])]),                         # âm -1000.0
    (2, [("A", [5, 9]), ("B", [9, 5])]),
    (3, [("To1", [10, 20, 30]), ("To2", [30, 30, 40])]),  # hòa 45 -> To1
    (4, [("To1", [100, 90, 80, 70]), ("To2", [50, 50, 50, 50]), ("To3", [0, 0, 0, 10])]),
    (2, [("To2", [1000, 1000]), ("To1", [1000, 1000])]),   # hòa -> nhập trước
    (5, [("Xanh", [3, 1, 4, 1, 5]), ("Do", [9, 2, 6, 5, 3]), ("Vang", [5, 8, 9, 7, 9])]),
    (52, [("To1", list(range(0, 1000, 19))[:52]), ("To2", list(range(1000, 0, -19))[:52])]),
    (3, [("To1", [0, 10, 1])]),                         # 1 + 0.5 = 1.5
]
tests = [bo(k, r) for k, r in fixed]
assert all(ok(r) for _, r in fixed)
for m, k in [(3, 4), (5, 6), (8, 7), (10, 12), (20, 52), (20, 30), (15, 9), (20, 52), (1, 52), (6, 3)]:
    while True:
        names = random.sample([f"To{i}" for i in range(1, 21)] + ["Hoa", "Mai", "Lan", "Cuc", "Sen"], m)
        rows = [(nm, [random.randint(0, 1000) for _ in range(k)]) for nm in names]
        if ok(rows):
            break
    tests.append(bo(k, rows))
assert len(set(tests)) == len(tests)
print(json.dumps(tests))
