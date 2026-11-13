import sys
d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
v=list(map(int,d[2:2+m*n]));ok=[True]*n
for i in range(1,m):
    p=v[(i-1)*n:i*n];c=v[i*n:(i+1)*n]
    for j in range(n):
        if c[j]<p[j]: ok[j]=False
print(sum(ok))
