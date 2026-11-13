import random,json
random.seed(249);T=[]
def anyo(a):
    v=sorted(x for x in a[1:-1] if a[0]<=x<=a[-1]);v=[a[0]]+v+[a[-1]]
    return max(v[i+1]-v[i] for i in range(len(v)-1))
def inc(a):
    n=len(a);INF=10**18;dp=[INF]*n;dp[0]=0
    for i in range(1,n):
        for j in range(i):
            if a[j]<a[i]: dp[i]=min(dp[i],max(dp[j],a[i]-a[j]))
    return dp[-1]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
def rnd(n,lo,hi,check=True):
    while True:
        a=[random.randint(lo,hi) for _ in range(n)]
        if a[0]>=a[-1]: continue
        if not check or anyo(a)==inc(a): return a
t([16,21,22,28,18,2,14,19]);t([1,2]);t([-5,100]);t([0,5,10]);t([0,10,5]);t([1,1,1,2])
for n in (5,8,12,20,50,200): t(rnd(n,-30,30))
# large: increasing-ish random walks so interpretations agree
a=sorted(random.randint(-10**6,10**6) for _ in range(10000));t(a)
a=[i*3+random.randint(-1,1) for i in range(10000)];a[0]=-10;a[-1]=40000;t(a)
import numpy as np
def incnp(a):
    a=np.array(a,dtype=np.int64);n=len(a);INF=np.int64(1<<60);dp=np.full(n,INF);dp[0]=0
    for i in range(1,n):
        ok=a[:i]<a[i]
        if ok.any():
            v=np.maximum(dp[:i],a[i]-a[:i]);v[~ok]=INF;dp[i]=v.min()
    return int(dp[-1])
while True:
    a=[0]
    for _ in range(9999): a.append(a[-1]+random.randint(-10**5,3*10**5))
    a=[x-5*10**8 for x in a];a[0]=-10**9;a[-1]=max(a)+12345
    if anyo(a)==incnp(a): t(a);break
print(json.dumps(T))
