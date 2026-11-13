import random,json
random.seed(133);T=[]
R=random.randint;M=10**5
def t(S):T.append('%d\n%s\n'%(len(S),'\n'.join('%d %d'%s for s in S)))
def rnd(n,lo,hi,w):
    S=[]
    for _ in range(n):
        a=R(lo,hi);b=min(hi,a+R(0,w));S.append((a,b))
    return S
t([(0,0)]);t([(-M,M)]);t([(5,5),(5,5)]);t([(1,2),(3,4)]);t([(-M,-M),(M,M)]);t([(1,10),(2,9),(3,8),(4,7)])
t(rnd(5,-10,10,5));t(rnd(20,-20,20,10));t(rnd(100,-1000,1000,300));t(rnd(1000,-M,M,50000))
t(rnd(10000,-M,M,100000));t(rnd(10000,-M,M,10));t(rnd(10000,-100,100,0));t([(-M,M)]*10000)
t([(i,i) for i in range(-5000,5000)])
print(json.dumps(T))
