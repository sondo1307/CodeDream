import sys
d = sys.stdin.buffer.read().split()
n, k = int(d[0]), int(d[1])
a = sorted(map(int, d[2:2+n]))
need = n; tot = 0
for x in a:
    t = min(k, need); tot += t * x; need -= t
    if need == 0: break
print(tot)
