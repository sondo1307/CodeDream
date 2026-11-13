import sys
d=sys.stdin.read().split(); n=int(d[0]); p=int(d[1]); q=int(d[2])
if p>q: p,q=q,p
seg=sorted((min(int(d[3+2*i]),int(d[4+2*i])),max(int(d[3+2*i]),int(d[4+2*i]))) for i in range(n))
cur=p; i=0; k=0; first=True; ans=0
while True:
    best=None
    while i<n and seg[i][0]<=cur:
        if best is None or seg[i][1]>best: best=seg[i][1]
        i+=1
    if best is None or (best<cur if first else best<=cur): break
    k+=1; first=False; cur=best
    if cur>=q: ans=k; break
print(ans)
