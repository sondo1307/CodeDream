import sys
sys.set_int_max_str_digits(0)
from math import gcd
d = sys.stdin.buffer.read().split()
n = int(d[0]); a = list(map(int, d[1:1 + n]))
g = 0; l = 1
for x in a:
    g = gcd(g, x); l = l * x // gcd(l, x)
print(g); print(l)
