import sys
d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
v=list(map(int,d[2:2+m*n]));rows=[v[i*n:(i+1)*n] for i in range(m)]
cols=[sorted(c,reverse=True) for c in zip(*rows)]
print('\n'.join(' '.join(map(str,r)) for r in zip(*cols)))
