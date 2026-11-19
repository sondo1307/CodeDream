import sys
from fractions import Fraction
lines = sys.stdin.read().split('\n')
m, k = map(int, lines[0].split())
best = None
bestv = None
idx = 1
cnt = 0
while cnt < m:
    p = lines[idx].split(); idx += 1
    if not p:
        continue
    cnt += 1
    ten = p[0]
    a = list(map(int, p[1:1 + k]))
    v = Fraction(a[-1]) + Fraction(a[-1] - a[0], k - 1)
    print(f"{ten}: du doan {a[-1] + (a[-1] - a[0]) / (k - 1):.1f}")
    if bestv is None or v > bestv:
        bestv, best = v, ten
print(f"Du doan dan dau: {best}")
