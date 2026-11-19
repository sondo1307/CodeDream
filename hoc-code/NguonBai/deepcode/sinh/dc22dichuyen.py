import json, random
random.seed(2202)

def fmt(W, P, x, v, keys):
    return f"{W} {P} {x} {v}\n{keys}\n"

out = [
    fmt(1, 1, 0, 1, "L"),                      # màn hình = giỏ, không thể di chuyển
    fmt(1, 1, 0, 100, "RRLLS"),
    fmt(2000, 1, 0, 100, "R" * 1000),          # chạm mép phải
    fmt(2000, 2000, 0, 100, "LRS" * 333 + "R"),
    fmt(800, 100, 700, 10, "RRR"),             # đang ở mép phải
    fmt(800, 100, 0, 10, "S"),
    fmt(800, 100, 350, 10, "SSSSS"),
    fmt(800, 100, 695, 10, "R"),               # bị kẹp lại 700
    fmt(800, 100, 5, 10, "LR"),                # kẹp 0 rồi sang phải 10
    fmt(100, 30, 35, 100, "RL"),               # v lớn hơn khoảng trống
    fmt(2000, 50, 975, 1, "L" * 500 + "R" * 500),
    fmt(500, 100, 200, 7, "RRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRLLL"),
]
seen = set(out) | {"800 100 350 10\nLLLRS\n", "800 100 20 15\nLLLL\n"}
while len(out) < 19:
    W = random.randint(1, 2000)
    P = random.randint(1, W)
    x = random.randint(0, W - P)
    v = random.randint(1, 100)
    L = random.choice([random.randint(1, 30), random.randint(100, 1000), 1000])
    keys = "".join(random.choice("LRS") for _ in range(L))
    s = fmt(W, P, x, v, keys)
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
