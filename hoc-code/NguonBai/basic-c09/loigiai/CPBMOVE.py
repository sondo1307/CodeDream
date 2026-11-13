import sys
d=list(map(int,sys.stdin.buffer.read().split()));m,n=d[0],d[1]
NEG=-10**18;f=[NEG]*n;f0=None
for i in range(m):
    row=d[2+i*n:2+i*n+n];g=[0]*n
    for j in range(n):
        if i==0 and j==0:g[0]=row[0];continue
        b=f[j]
        if j and g[j-1]>b:b=g[j-1]
        g[j]=b+row[j]
    f=g
print(f[n-1])
