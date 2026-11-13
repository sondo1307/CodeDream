import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=list(map(int,d[1:1+n]))
tot=sum(a)
if tot==0: print(n); sys.exit()
best=1; s=0
for i in range(n):
    s+=a[i]
    if s==0 or tot%s: continue
    k=tot//s
    if k<=best: continue
    cur=0;ok=True
    for x in a:
        cur+=x
        if cur>s: ok=False;break
        if cur==s: cur=0
    if ok: best=k
print(best)
