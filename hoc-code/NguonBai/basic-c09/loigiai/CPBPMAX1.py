import sys
d=list(map(int,sys.stdin.buffer.read().split()));m,n=d[0],d[1]
a=[d[2+i*n:2+i*n+n] for i in range(m)]
f=[a[i][0] for i in range(m)]
for j in range(1,n):
    g=[0]*m
    for i in range(m):
        b=f[i]
        if i and f[i-1]>b:b=f[i-1]
        if i+1<m and f[i+1]>b:b=f[i+1]
        g[i]=b+a[i][j]
    f=g
print(max(f))
