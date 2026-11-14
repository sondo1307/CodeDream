import random
from fractions import Fraction
random.seed(105)


def ok(s, a, b, h):
    k = Fraction(a, b)
    s1 = Fraction(s + h) / (k + 1)
    s2 = s - s1
    if s2 < 0:
        return False
    for v in (s1, s2):
        if (v * 10 - (v * 10).numerator // (v * 10).denominator) == Fraction(1, 2):
            return False
    return True


cand = [(50, 1, 2, 10), (10, 1, 1, 0), (100, 3, 1, 20), (7, 2, 3, 1), (1000, 1, 4, 0), (20, 1, 1, 4), (9, 2, 5, 2), (1, 1, 1, 1)]
cases = [c for c in cand if ok(*c)]
while len(cases) < 15:
    s = random.randint(1, 1000)
    c = (s, random.randint(1, 10), random.randint(1, 10), random.randint(0, s))
    if ok(*c):
        cases.append(c)
for c in cases:
    print("\n".join(map(str, c)) + "\n", end="\0")
