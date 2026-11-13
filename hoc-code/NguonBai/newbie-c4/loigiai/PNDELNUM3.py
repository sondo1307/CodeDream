import sys
data=sys.stdin.read().split()
k=int(data[0]); s=data[1]; n=len(s); L=n-k
res=[];st=0
for i in range(L):
    end=n-(L-i)
    best=None;bp=-1
    for p in range(st,end+1):
        c=s[p]
        if i==0 and c=='0': continue
        if best is None or c<best: best=c;bp=p
    res.append(best);st=bp+1
print(''.join(res))
