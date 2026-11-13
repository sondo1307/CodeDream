import sys
d = sys.stdin.buffer.read().split()
n, K = int(d[0]), int(d[1])
a = list(map(int, d[2:2+n]))
B = 10001
S = 1 << (B + a[0])
for x in a[1:]:
    S = (S << x) | (S >> x)
print(1 if (S >> (B + K)) & 1 else 0)
