import sys
d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
a=sorted(map(int,d[2:2+m*n]))
print('\n'.join(' '.join(map(str,a[i*n:(i+1)*n])) for i in range(m)))
