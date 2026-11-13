import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1]);a=d[2:2+m*n];x=int(d[2+m*n])
r=[v.decode() for v in a[(x-1)*n:x*n]]
if x%2==0:r.reverse()
print(" ".join(r))
