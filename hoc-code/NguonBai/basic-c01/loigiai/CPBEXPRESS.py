import sys
data=sys.stdin.buffer.read().split()
n=int(data[0]); a=list(map(int,data[1:1+n]))
s=sum(a)
best=max(a[i]*a[i+1]*a[i+2]-a[i]-a[i+1]-a[i+2] for i in range(n-2))
g=[a[i]*a[i+1]-a[i]-a[i+1] for i in range(n-1)]
pm=None
for j in range(2,n-1):
    pm=g[j-2] if pm is None else max(pm,g[j-2])
    best=max(best,pm+g[j])
print(s+best)
