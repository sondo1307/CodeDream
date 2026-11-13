import sys
d = sys.stdin.read().split()
n, k = int(d[0]), int(d[1]); a = [list(map(int, d[2 + i * n:2 + (i + 1) * n])) for i in range(n)]
dp = {0: (0, 1)}
for r in range(n):
    nd = {}
    def add(m, v, c):
        o = nd.get(m)
        if o is None or v > o[0]: nd[m] = (v, c)
        elif v == o[0]: nd[m] = (v, o[1] + c)
    for m, (v, c) in dp.items():
        add(m, v, c)
        if bin(m).count('1') < k:
            for j in range(n):
                if not m >> j & 1:
                    add(m | 1 << j, v + a[r][j], c)
    dp = nd
best = None; cnt = 0
for m, (v, c) in dp.items():
    if bin(m).count('1') == k:
        if best is None or v > best: best, cnt = v, c
        elif v == best: cnt += c
print(best, cnt)
