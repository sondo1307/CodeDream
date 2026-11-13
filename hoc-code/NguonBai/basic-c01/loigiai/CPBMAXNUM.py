import sys
N, P = map(int, sys.stdin.read().split()[:2])
best = None
p = P; q = 2
fac = []
while q * q <= p:
    if p % q == 0:
        e = 0
        while p % q == 0: p //= q; e += 1
        fac.append((q, e))
    q += 1
if p > 1: fac.append((p, 1))
for q, e in fac:
    c = 0; m = N
    while m: m //= q; c += m
    v = c // e
    best = v if best is None else min(best, v)
print(best)
