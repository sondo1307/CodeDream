import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=list(map(int,d[1:1+n]))
dp=[dict() for _ in range(n)]
best=0;bd=None
for i in range(n):
    di=dp[i]; ai=a[i]
    for j in range(i):
        dd=ai-a[j]
        v=dp[j].get(dd,1)+1
        if v>di.get(dd,0): di[dd]=v
    for dd,v in di.items():
        if v>best or (v==best and dd<bd): best=v;bd=dd
if best<3: print(0)
else: print(best,bd)
