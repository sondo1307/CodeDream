import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:n]))
INF=10**18
if n==1:print(0);sys.exit()
f=[INF]*(n+1);f[0]=0
for i in range(2,n+1):f[i]=min(f[i-1],f[i-2])+a[i-2]
print(f[n])
