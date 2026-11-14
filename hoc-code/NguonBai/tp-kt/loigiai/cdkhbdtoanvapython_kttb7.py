import sys
from fractions import Fraction
n, s, i, j, h = map(int, sys.stdin.read().split()[:5])
d = Fraction(h, j - i)
u1 = (Fraction(s) - Fraction(n * (n - 1), 2) * d) / n


def in_so(v):
    return str(v.numerator) if v.denominator == 1 else str(float(v))


print(in_so(u1))
print(in_so(d))
