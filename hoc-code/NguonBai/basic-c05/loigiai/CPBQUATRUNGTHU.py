import sys
d=sys.stdin.buffer.read().split();n,k=int(d[0]),int(d[1]);a=list(map(int,d[2:2+n]))
p=[0]*(n+1)
for i in range(n):p[i+1]=p[i]+a[i]
w=[p[i+k]-p[i] for i in range(n-k+1)]  # window starting at i
best=0;bl=-1
for j in range(k,n-k+1):
    v=w[j-k]
    if v>bl:bl=v
    if bl+w[j]>best:best=bl+w[j]
print(best)
