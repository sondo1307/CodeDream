import sys
def isp(x):
    if x<2: return False
    for p in (2,3,5,7,11,13):
        if x%p==0: return x==p
    d=x-1;s=0
    while d%2==0: d//=2;s+=1
    for a in (2,3,5,7):
        y=pow(a,d,x)
        if y==1 or y==x-1: continue
        for _ in range(s-1):
            y=y*y%x
            if y==x-1: break
        else: return False
    return True
cache={}
def ok(x):
    if x in cache: return cache[x]
    r=True
    y=x
    while y>0:
        if not isp(y): r=False;break
        y//=10
    if r: r=any(isp(x*10+d) for d in range(10))
    cache[x]=r; return r
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=d[1:1+n]
pre=[0]*(n+1)
for i in range(n): pre[i+1]=pre[i]+ok(int(a[i]))
m=int(d[1+n]); out=[]
for j in range(m):
    u=int(d[2+n+2*j]); v=int(d[3+n+2*j])
    out.append(pre[v]-pre[u-1])
print('\n'.join(map(str,out)))
