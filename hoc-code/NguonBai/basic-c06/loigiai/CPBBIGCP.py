import sys
sys.set_int_max_str_digits(0)
from math import isqrt
d = sys.stdin.buffer.read().split()
n = int(d[0])
r = []
for t in d[1:1 + n]:
    x = int(t); s = isqrt(x)
    if s * s == x: r.append(t.decode())
if r: print(' '.join(r))
