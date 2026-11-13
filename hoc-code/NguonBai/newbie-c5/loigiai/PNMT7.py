import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1]);a=list(map(int,d[2:2+m*n]))
print("\n".join(str(sum(a[i*n:(i+1)*n])) for i in range(m)))
