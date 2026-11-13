import sys
d=list(map(int,sys.stdin.buffer.read().split()));m,n=d[0],d[1]
a=[d[2+i*n:2+i*n+n] for i in range(m)]
NEG=-10**18
f=[a[0][:]]
for i in range(1,m):
    g=[NEG]*n;p1=f[i-1];p2=f[i-2] if i>=2 else None;r=a[i]
    for j in range(n):
        b=NEG
        if j>=2 and p1[j-2]>b:b=p1[j-2]
        if j+2<n and p1[j+2]>b:b=p1[j+2]
        if p2 is not None:
            if j>=1 and p2[j-1]>b:b=p2[j-1]
            if j+1<n and p2[j+1]>b:b=p2[j+1]
        if b>NEG//2:g[j]=b+r[j]
    f.append(g)
print(max(f[m-1]))
