import sys
d = sys.stdin.buffer.read().split()
m, n = int(d[0]), int(d[1])
a = d[2:2+m]; b = d[2+m:2+m+n]
f = [[0]*(n+1)]
for i in range(1, m+1):
    p = f[-1]; c = [0]*(n+1); x = a[i-1]
    for j in range(1, n+1):
        if b[j-1] == x: c[j] = p[j-1] + 1
        else:
            u = p[j]; v = c[j-1]
            c[j] = u if u > v else v
    f.append(c)
i, j = m, n; ia = []; ib = []
while i and j:
    if a[i-1] == b[j-1]: ia.append(i); ib.append(j); i -= 1; j -= 1
    elif f[i-1][j] >= f[i][j-1]: i -= 1
    else: j -= 1
ia.reverse(); ib.reverse()
print(len(ia)); print(' '.join(a[k-1].decode() for k in ia)); print(' '.join(map(str, ia))); print(' '.join(map(str, ib)))
