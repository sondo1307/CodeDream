import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);t=list(map(int,d[1:1+n]))
smx=[0]*n;smn=[0]*n;smx[-1]=smn[-1]=t[-1]
for i in range(n-2,-1,-1):smx[i]=max(smx[i+1],t[i]);smn[i]=min(smn[i+1],t[i])
pmx=pmn=t[0];best=None
for j in range(1,n-1):
    y=t[j]
    for x in (pmx,pmn):
        for z in (smx[j+1],smn[j+1]):
            v=(x-y)*(y-z)
            if best is None or v>best:best=v
    if y>pmx:pmx=y
    if y<pmn:pmn=y
print(best)
