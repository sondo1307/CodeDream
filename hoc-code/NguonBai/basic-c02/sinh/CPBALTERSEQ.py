import random,json
random.seed(35);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([-7]);t([1,-1]);t([1,1,1]);t([1,-1,1,-1,1]);t([0,3,0,-3,0]);t([10**9,-10**9,10**9,0,-10**9,10**9,-10**9])
for _ in range(5):
    n=random.randint(5,30); t([random.choice([-1,1])*random.randint(0,9) or 1 for _ in range(n)])
t([random.choice([-1,1])*random.randint(0,10**9) for _ in range(25000)])
t([(1 if i%2 else -1)*random.randint(1,10**9) for i in range(25000)])
a=[(1 if i%2 else -1)*random.randint(1,10**9) for i in range(25000)]
for _ in range(50): a[random.randrange(25000)]=0
t(a)
print(json.dumps(T))
