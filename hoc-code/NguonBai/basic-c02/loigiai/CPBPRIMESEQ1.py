import sys
def isp(n):
    if n<2: return False
    for p in (2,3,5,7,11,13,17,19,23,29,31,37):
        if n%p==0: return n==p
    d=n-1;s=0
    while d%2==0: d//=2;s+=1
    for a in (2,3,5,7,11):
        x=pow(a,d,n)
        if x==1 or x==n-1: continue
        for _ in range(s-1):
            x=x*x%n
            if x==n-1: break
        else: return False
    return True
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=list(map(int,d[1:1+n]))
best=0;cnt=0;cur=0
for x in a:
    cur=cur+1 if isp(x) else 0
    if cur>best: best=cur;cnt=1
    elif cur==best and cur>0: cnt+=1
print(cnt,best)
