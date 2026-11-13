import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1])
print(sum(v for v in map(int,d[2:2+m*n]) if v<0))
