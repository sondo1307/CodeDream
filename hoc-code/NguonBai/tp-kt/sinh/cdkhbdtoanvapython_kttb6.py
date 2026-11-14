import random
random.seed(106)


def ok(r, a):
    if not 0 < a < r:
        return False
    if (628 * r) % (100 * a) == 0:      # tránh trường hợp chia hết (dễ sai số thực)
        return False
    return int(2 * 3.14 * r / a) == (628 * r) // (100 * a)


cand = [(7, 2), (2, 1), (3, 2), (10, 9), (1000, 999), (1000, 1), (100, 3), (15, 7), (5, 4)]
cases = [c for c in cand if ok(*c)]
while len(cases) < 15:
    r = random.randint(2, 1000)
    c = (r, random.randint(1, r - 1))
    if ok(*c):
        cases.append(c)
for r, a in cases:
    print(f"{r}\n{a}\n", end="\0")
