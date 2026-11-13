import random,json
from collections import Counter
random.seed(124);T=[]
def unique(N,p):
    c=Counter(p)
    def cost(x):
        t=0
        for q,m in c.items():
            z=abs(x-q);t+=m*min(z,N-z)
        return t
    cs=sorted((cost(q),q) for q in c)
    if len(cs)>1 and cs[0][0]==cs[1][0]:return False
    b,q=cs[0]
    for y in ((q-2)%N+1,q%N+1):
        if y not in c and cost(y)<=b:return False
    return True
def t(N,p):
    if not unique(N,p):return False
    T.append('%d %d\n%s\n'%(N,len(p),' '.join(map(str,p))));return True
def gen(N,K,lo=1,hi=None):
    hi=hi or N
    while True:
        if t(N,[random.randint(lo,hi) for _ in range(K)]):return
t(1,[1]);t(1,[1,1,1]);t(5,[3]);t(2,[2,2,1]);t(10,[1,1,10,2,9]);t(10**6,[10**6,1,10**6])
gen(7,3);gen(12,6);gen(100,10);gen(1000,50);gen(10**6,100)
gen(10**6,1000);gen(999999,1000);gen(10**6,1000,1,1000);gen(10**6,1000,500000,500100)
print(json.dumps(T))
