import sys
d = sys.stdin.buffer.read().split()
n, K = int(d[0]), int(d[1])
a = list(map(int, d[2:2+n]))
B = 10001
sets = [1 << (B + a[0])]
for x in a[1:]:
    S = sets[-1]
    sets.append((S << x) | (S >> x))
if not (sets[-1] >> (B + K)) & 1:
    print(0)
else:
    ops = []
    v = K
    for i in range(n - 1, 0, -1):
        p = v - a[i]
        if p + B >= 0 and (sets[i-1] >> (p + B)) & 1:
            ops.append('+'); v = p
        else:
            ops.append('-'); v = v + a[i]
    print('1' + ''.join(reversed(ops)))
