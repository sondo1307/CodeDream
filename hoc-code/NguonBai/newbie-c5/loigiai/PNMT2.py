import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1]);a=d[2:2+m*n];x,y=int(d[2+m*n]),int(d[3+m*n])
print(" ".join(v.decode() for v in a[(x-1)*n:x*n]))
print(" ".join(a[i*n+y-1].decode() for i in range(m)))
