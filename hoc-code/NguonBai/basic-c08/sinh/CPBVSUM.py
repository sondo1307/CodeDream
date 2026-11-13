import random,json
random.seed(207);T=[]
def t(U,V,vs): T.append('%d %d %d\n'%(len(vs),U,V)+''.join('%d %d\n'%v for v in vs))
t(1,1,[]);t(3,4,[(3,4)]);t(3,4,[(4,3)]);t(0,1,[(0,0),(0,0),(0,1)]);t(5,5,[(1,1)]*10)
t(10**9,-10**9,[(100000,-100000)]*30)
t(-200000,300000,[(-100000,100000),(-100000,200000),(0,100000),(-100000,100000)])
for n in (8,12,16):
    vs=[(random.randint(-3,3),random.randint(-3,3)) for _ in range(n)]
    s=random.sample(vs,n//2); t(sum(a for a,b in s),sum(b for a,b in s),vs)
vs=[(random.randint(-2,2),random.randint(-2,2)) for _ in range(30)]; t(1,-2,vs)
vs=[(random.randint(-1,1),random.randint(-1,1)) for _ in range(30)]; t(3,0,vs)
vs=[(random.randint(-10**5,10**5),random.randint(-10**5,10**5)) for _ in range(30)]; s=random.sample(vs,11); t(sum(a for a,b in s),sum(b for a,b in s),vs)
vs=[(random.choice([1,2,3]),random.choice([1,2])) for _ in range(30)]; t(30,20,vs)
vs=[(random.randint(-10,10),random.randint(-10,10)) for _ in range(29)]; t(7,-3,vs)
print(json.dumps(T))
