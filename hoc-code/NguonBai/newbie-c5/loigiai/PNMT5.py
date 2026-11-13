import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1]);a=d[2:2+m*n]
g=lambda i,j:a[i*n+j].decode()
if m==1: r=[g(0,j) for j in range(n)]
elif n==1: r=[g(i,0) for i in range(m)]
else:
    r=[g(0,j) for j in range(n)]+[g(i,n-1) for i in range(1,m)]+[g(m-1,j) for j in range(n-2,-1,-1)]+[g(i,0) for i in range(m-2,0,-1)]
print(" ".join(r))
