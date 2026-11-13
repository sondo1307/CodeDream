import sys
d=list(map(int,sys.stdin.buffer.read().split()))
L=d[0:3];C=d[3:6];n=d[6];s,t=d[7],d[8]
p=[0]+d[9:9+n-1]
if s>t:s,t=t,s
s-=1;t-=1
INF=float('inf');f=[INF]*n;f[s]=0
ptr=[s,s,s]
for j in range(s+1,t+1):
    best=INF
    for q in range(3):
        while p[j]-p[ptr[q]]>L[q]:ptr[q]+=1
        if ptr[q]<j:best=min(best,f[ptr[q]]+C[q])
    f[j]=best
print(f[t])
