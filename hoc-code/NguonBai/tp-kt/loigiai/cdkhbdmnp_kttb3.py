import sys
from fractions import Fraction


def in1(v):
    # làm tròn đến 1 chữ số thập phân; bỏ ".0" nếu là số nguyên
    t = v * 10
    q = (abs(t.numerator) * 2 + t.denominator) // (2 * t.denominator)
    if t < 0:
        q = -q
    if q % 10 == 0:
        return str(q // 10)
    return ("-" if q < 0 else "") + str(abs(q) // 10) + "." + str(abs(q) % 10)


s, d, t = map(int, sys.stdin.read().split()[:3])
lon = Fraction(s + d + t, 2)
be = Fraction(s - d - t, 2)
print(in1(lon))
print(in1(be))
