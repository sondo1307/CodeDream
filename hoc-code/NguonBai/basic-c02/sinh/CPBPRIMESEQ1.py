import random,json
random.seed(36);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
P=[999999937,999999929,1000000007-8,2,3,5,7,998244353,1000000007]
P=[p for p in P if p<=10**9]
t([2]);t([2,3,5,7]);t([4,6,2,-3,-2]);t([2,9,3,1,5]);t([999999937,999999929,2,1000000000,998244353])
t([-7,-5,2,3,0,1,5,7]);t([25,49,121,169,999999937*0+999962000,7])
for _ in range(5):
    n=random.randint(5,40); t([random.choice([random.randint(-30,60),random.choice(P)]) for _ in range(n)])
t([random.choice(P) if random.random()<0.9 else random.randint(-10**9,10**9) for _ in range(10000)])
t([random.choice(P) for _ in range(10000)])
t([random.randint(1,10**9) for _ in range(9999)]+[999999937])
print(json.dumps(T))
