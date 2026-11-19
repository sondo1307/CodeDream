import json, random
random.seed(1106)

OPS = ["+", "-", "*", "/", "//", "%"]
BAD_OPS = ["^", "x", "**", ":", "plus", "=", "&"]
BAD_NUM = ["abc", "3.5", "x", "1.0", "mot", "2a", "?"]

def ok_div(a, b):
    # bỏ trường hợp làm tròn mơ hồ (đúng ...5 ở chữ số thứ 3) và kết quả "-0.00"
    if b == 0:
        return True
    if (200 * abs(a)) % (2 * abs(b)) == abs(b):
        return False
    if a * b < 0 and abs(a) * 200 < abs(b):
        return False
    return True

def num(lo=-1000, hi=1000):
    return random.randint(lo, hi)

def rand_line():
    r = random.random()
    if r < 0.55:
        op = random.choice(OPS)
        while True:
            a = num() if random.random() < 0.8 else num(-10**9, 10**9)
            b = num(-50, 50) if random.random() < 0.7 else num(-10**9, 10**9)
            if op in ("/", "//", "%") and random.random() < 0.15:
                b = 0
            if op != "/" or ok_div(a, b):
                return f"{a} {op} {b}"
    if r < 0.65:
        return f"{num()} {random.choice(BAD_OPS)} {num(-10, 10)}"
    if r < 0.8:
        a, b = str(num()), str(num())
        if random.random() < 0.5:
            a = random.choice(BAD_NUM)
        else:
            b = random.choice(BAD_NUM)
        return f"{a} {random.choice(OPS + BAD_OPS)} {b}"
    k = random.choice([1, 2, 4, 5])
    parts = [random.choice([str(num(0, 99)), random.choice(OPS)]) for _ in range(k)]
    return " ".join(parts)

def wrap(lines):
    return f"{len(lines)}\n" + "".join(l + "\n" for l in lines)

cases = [
    wrap(["1 + 1"]),
    wrap(["0 / 0"]),
    wrap(["5 % 0", "5 // 0", "5 / 0", "0 % 5", "0 // 5", "0 / 5"]),
    wrap(["7 // 2", "-7 // 2", "7 // -2", "-7 // -2", "7 % -3", "-7 % -3"]),
    wrap(["10 / 4", "1 / 3", "-1 / 3", "2 / -3", "-9 / -4", "100 / 8"]),
    wrap(["abc / 0", "5 ^ 0", "x ^ y", "1 + 2 + 3", "5", "+ 5"]),
    wrap(["3.5 + 1", "2 * 1.5", "1 2 3", "4 plus 5", "8 ** 2"]),
    wrap(["1000000000 * 1000000000", "-1000000000 * 1000000000", "1000000000 - -1000000000",
          "999999999 + 1"]),
    wrap(["0 - 0", "0 * 12345", "-5 + 5", "12 - 30"]),
    wrap(["1 / 7", "22 / 7", "1000000000 / 3", "-1000000000 / 7"]),
]
seen = set(cases)
for n in [100, 100, 100, 50, 30, 20, 10, 5]:
    c = wrap([rand_line() for _ in range(n)])
    if c not in seen:
        seen.add(c); cases.append(c)
print(json.dumps(cases))
