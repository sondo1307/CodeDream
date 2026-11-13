import sys
d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
v=list(map(int,d[2:2+m*n]));rows=[v[i*n:(i+1)*n] for i in range(m)]
rmin=[min(r) for r in rows];cmax=[max(c) for c in zip(*rows)]
print(sum(1 for i in range(m) for j in range(n) if rows[i][j]==rmin[i] and rows[i][j]==cmax[j]))
