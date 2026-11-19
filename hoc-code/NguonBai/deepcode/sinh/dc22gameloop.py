import json, random
random.seed(2206)

def fmt(W, b, apples, keys):
    return f"{W} {b} {len(apples)}\n" + "".join(f"{x} {t}\n" for x, t in apples) + keys + "\n"

out = [
    fmt(3, 2, [], "S"),                                   # không có táo
    fmt(3, 2, [(1, 1), (2, 1), (3, 1)], "L"),             # W nhỏ nhất, giỏ phủ hết màn
    fmt(10, 5, [(5, 2)], "S"),                            # t > T: không tính
    fmt(10, 5, [(8, 1)], "R"),                            # di chuyển trước rồi mới hứng
    fmt(10, 5, [(4, 1)], "R"),                            # trượt vì giỏ vừa sang phải
    fmt(10, 2, [(1, 1), (1, 2)], "LL"),                   # kẹt ở mép trái
    fmt(10, 9, [(10, 3)], "RRR"),                         # kẹt ở mép phải
    fmt(10, 5, [(5, 1), (6, 1), (7, 1), (1, 1)], "S"),    # nhiều táo cùng khung hình
    fmt(100, 50, [(1, 1000), (100, 1000)], "L" * 1000),   # T lớn nhất
    fmt(20, 10, [(10, 1000)], "S" * 999),                 # t = T + 1
    fmt(100, 2, [(x, x) for x in range(1, 101)], "R" * 1000),
]
seen = set(out) | {"10 5 4\n2 2\n8 4\n5 4\n9 9\nLLSRR\n", "5 3 3\n1 1\n5 3\n3 4\nLRRL\n"}
while len(out) < 19:
    W = random.choice([random.randint(3, 15), random.randint(16, 100), 100])
    b = random.randint(2, W - 1)
    T = random.choice([random.randint(1, 30), random.randint(100, 1000), 1000])
    n = random.choice([random.randint(0, 10), random.randint(30, 100), 100])
    tmax = random.choice([T, min(1000, T + 20), 1000])
    apples = [(random.randint(1, W), random.randint(1, tmax)) for _ in range(n)]
    keys = "".join(random.choice("LRS") for _ in range(T))
    s = fmt(W, b, apples, keys)
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
