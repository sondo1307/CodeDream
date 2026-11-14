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


a, b, h = map(int, sys.stdin.read().split()[:3])
k = Fraction(a, b)          # số thứ nhất = k * số thứ hai
so2 = Fraction(h) / abs(k - 1)
so1 = k * so2
print(in1(so1))
print(in1(so2))
