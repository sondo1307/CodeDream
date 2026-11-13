import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);h=list(map(int,d[1:1+n]))
M=max(h)+2;D=[0]*(M+1)
# D over unit intervals (v, v+1): index v
for i in range(n-1):
    a,b=h[i],h[i+1]
    if a>b:a,b=b,a
    D[a]+=1;D[b]-=1
s=0;best=0
for v in range(M):
    s+=D[v]
    if s>best:best=s
print(best)
