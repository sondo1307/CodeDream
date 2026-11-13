import sys
sys.set_int_max_str_digits(0)
from math import gcd
d = sys.stdin.buffer.read().split()
n = int(d[0]); l = 1
for t in d[1:1 + n]:
    x = int(t); l = l * x // gcd(l, x)
print(l)
