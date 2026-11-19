import json, random
random.seed(1606)
def mk(k, d, fs):
    return f"{k} {d}\n{len(fs)}\n" + "".join(f"{f}\n" for f in fs)
cases = [
    mk(1, 1, [0]),
    mk(16, 1000, [10**6]),
    mk(1, 1, [0, 0]),                   # cung frame, 1 kenh
    mk(1, 1, [0, 1, 2, 3]),             # d=1: kenh ranh ngay frame sau
    mk(1, 5, [0, 4, 5, 9, 10]),         # ranh dung tai t+d
    mk(3, 10, [7] * 5),                 # nhieu lan goi cung frame
    mk(16, 1000, [0] * 1000),
    mk(1, 1000, list(range(1000))),
    mk(16, 1, [0] * 1000),
    mk(2, 3, [0, 0, 0, 3, 3, 3, 6]),
    mk(4, 100, [0, 50, 99, 100, 150, 199, 200, 1000000]),
    mk(16, 2, sorted(random.randint(0, 50) for _ in range(1000))),
]
while len(cases) < 18:
    k = random.randint(1, 16)
    d = random.randint(1, 1000)
    n = random.choice([10, 100, 1000])
    hi = random.choice([100, 5000, 10**6])
    cases.append(mk(k, d, sorted(random.randint(0, hi) for _ in range(n))))
print(json.dumps(cases))
