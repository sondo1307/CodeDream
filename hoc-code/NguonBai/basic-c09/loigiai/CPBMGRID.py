import sys
d=list(map(int,sys.stdin.buffer.read().split()));M,N=d[0],d[1];ti,tj=d[2],d[3]
rows=[d[4+r*N:4+r*N+N] for r in range(M)]
g=rows[::-1]  # g[0] = bottom row
NEG=-1
f=[[NEG]*N for _ in range(M)]
if g[0][0]==1:f[0][0]=0
for i in range(M):
    gi=g[i];fi=f[i];fp=f[i-1] if i else None
    for j in range(N):
        if (i==0 and j==0) or gi[j]!=1:continue
        b=NEG
        if j and fi[j-1]>b:b=fi[j-1]
        if fp is not None:
            if fp[j]>b:b=fp[j]
            if j and fp[j-1]>=0 and fp[j-1]+1>b:b=fp[j-1]+1
        fi[j]=b
r=f[ti][tj]
if r<0:print(0)
else:print(ti+tj-r,r)
