import random,json
random.seed(168);T=[]
def t(A,B,tr): T.append('%d %d %d\n%s'%(len(tr),A,B,''.join('%d %d\n'%x for x in tr)))
def mk(n,mx,p):
    d=random.sample(range(1,mx+1),n);return [(x,1 if random.random()<p else 2) for x in d]
t(1,1,[(5,1),(9,2)]);t(1,1,[(5,1),(9,1)]);t(2,1,[(1,1),(1000000000,2),(3,1)]);t(1,1,[(1,1),(2,2),(3,1),(4,2)])
for _ in range(6):
    n=random.randint(2,15);tr=mk(n,50,0.5);c1=sum(1 for x in tr if x[1]==1)
    A=random.randint(1,max(1,c1));B=random.randint(1,max(1,n-c1));A=min(A,n-1);B=min(B,n-A);t(A,B,tr)
t(300,400,mk(25000,10**9,0.5))
t(1,1,mk(25000,10**9,0.5))
t(12500,12499,mk(25000,10**9,0.5))
t(10,10,mk(25000,10**9,0.999))
t(1000,10,mk(25000,200000,0.7))
print(json.dumps(T))
