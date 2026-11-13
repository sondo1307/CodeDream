import sys
def solve(a):
    n = len(a)
    # f[i] = best for first i, with choice tracking
    f = [0] * (n + 1); ch = [0] * (n + 1)  # ch: 0 skip i, 1 take i (skip i-1), 2 take i,i-1 (skip i-2)
    for i in range(1, n + 1):
        best = f[i-1]; c = 0
        v = (f[i-2] if i >= 2 else 0) + a[i-1]
        if v > best: best = v; c = 1
        if i >= 2:
            v = (f[i-3] if i >= 3 else 0) + a[i-1] + a[i-2]
            if v > best: best = v; c = 2
        f[i] = best; ch[i] = c
    res = []; i = n
    while i > 0:
        if ch[i] == 0: i -= 1
        elif ch[i] == 1: res.append(i); i -= 2
        else: res.append(i); res.append(i-1); i -= 3
    res.reverse()
    return f[n], res
d = sys.stdin.buffer.read().split()
n = int(d[0]); a = list(map(int, d[1:1+n]))
s, res = solve(a)
print('\n'.join([f"{len(res)} {s}"] + list(map(str, res))))
