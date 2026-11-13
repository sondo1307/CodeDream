import random,json
random.seed(97);T=[]
def t(T_,sh):
    T.append('%d %d\n'%(len(sh),T_)+''.join('%d %d\n'%p for p in sh))
def mk(n,X,A):
    xs=sorted(random.sample(range(1,X+1),n)); return [(x,random.randint(1,A)) for x in xs]
t(1,[(1,1)]);t(5,[(10,1)]);t(3,[(1,2)]);t(2,[(1,2)]);t(100,[(1,5),(2,1),(3,3),(4,2),(50,1),(60,100)])
t(10**18-1,mk(10,10**9,10**9-1))
for _ in range(6):
    n=random.randint(3,25); t(random.randint(1,200),mk(n,100,30))
t(10**12,mk(15000,10**9,10**9-1))
t(5*10**9,mk(17000,10**9,10**5))
t(2*10**9,mk(15000,10**9,10**9-1))
print(json.dumps(T))
