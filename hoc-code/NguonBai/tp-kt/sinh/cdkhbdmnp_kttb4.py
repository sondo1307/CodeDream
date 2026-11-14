import random
from fractions import Fraction
random.seed(104)


def ok(a, b, h):
    if a == b:
        return False
    k = Fraction(a, b)
    s2 = Fraction(h) / abs(k - 1)
    for v in (s2, k * s2):
        if (v * 10 - (v * 10).numerator // (v * 10).denominator) == Fraction(1, 2):
            return False
    return True


cand = [(1, 4, 18), (3, 1, 10), (2, 3, 7), (5, 2, 1), (1, 2, 1), (2, 8, 30), (7, 3, 100), (4, 5, 1000), (1, 3, 1)]
cases = [c for c in cand if ok(*c)]
while len(cases) < 15:
    c = (random.randint(1, 20), random.randint(1, 20), random.randint(1, 1000))
    if ok(*c):
        cases.append(c)
for c in cases:
    print("\n".join(map(str, c)) + "\n", end="\0")
