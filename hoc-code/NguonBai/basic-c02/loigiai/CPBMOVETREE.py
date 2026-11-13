import sys
d=sys.stdin.buffer.read().split()
m,n,t=int(d[0]),int(d[1]),int(d[2])
g=[list(map(int,d[3+i*n:3+(i+1)*n])) for i in range(m)]
keep=[[False]*n for _ in range(m)]
for i in range(m):
    j=0
    while j<n:
        k=j
        while k<n and g[i][k]==g[i][j]: k+=1
        if g[i][j] and k-j>=t:
            for c in range(j,k): keep[i][c]=True
        j=k
for j in range(n):
    i=0
    while i<m:
        k=i
        while k<m and g[k][j]==g[i][j]: k+=1
        if g[i][j] and k-i>=t:
            for r in range(i,k): keep[r][j]=True
        i=k
print(sum(1 for i in range(m) for j in range(n) if g[i][j] and not keep[i][j]))
