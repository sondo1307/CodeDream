import sys
d = sys.stdin.buffer.read().split()
n = int(d[0])
t = [0] + list(map(int, d[1:1+n]))
r = [0] + list(map(int, d[1+n:1+n+n-1]))
INF = float('inf')
f = [0] * (n + 1); ch = [0] * (n + 1)
f[1] = t[1]
for i in range(2, n + 1):
    x = f[i-1] + t[i]; y = f[i-2] + r[i-1]
    if y < x: f[i] = y; ch[i] = 1
    else: f[i] = x
res = []
i = n
while i >= 1:
    if ch[i]: res.append(i); i -= 2
    else: i -= 1
res.reverse()
print(f[n]); print(' '.join(map(str, res)) if res else 0)
