import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=d[1:1+n];m=int(d[1+n]);INF=10**18
best=[INF]*1002;p=2+n
for _ in range(m):
    b,c=int(d[p]),int(d[p+1]);p+=2
    if c<best[b]:best[b]=c
for v in range(1000,0,-1):
    if best[v+1]<best[v]:best[v]=best[v+1]
print(sum(best[int(v)] for v in a))
