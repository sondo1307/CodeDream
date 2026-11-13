import random,json
random.seed(99);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
def r(m): return random.choice([-1,1])*random.randint(1,m)
t([5]);t([-5]);t([-1,-2,-3]);t([10**12,-10**12,-1]);t([3,-1,-1,-1,-1]);t([1,2,3,4])
for _ in range(5):
    n=random.randint(3,15); t([r(10) for _ in range(n)])
t([r(10**12) for _ in range(20000)])
t([random.randint(1,10**12) if random.random()<0.4 else -random.randint(1,10**12) for _ in range(20000)])
t([r(100) for _ in range(50000)])
t([random.randint(1,10**6) if i%3==0 else -random.randint(1,10**6) for i in range(30000)])
print(json.dumps(T))
