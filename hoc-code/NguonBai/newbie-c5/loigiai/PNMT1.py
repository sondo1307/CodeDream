import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1]);x,y=int(d[2+m*n]),int(d[3+m*n])
print(d[2+(x-1)*n+y-1].decode())
