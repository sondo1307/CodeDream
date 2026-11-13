import random,json
random.seed(34);T=[]
tri=[k*(k+1)//2 for k in range(1,14143) if k*(k+1)//2<=10**8]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([2]);t([1]);t([2,4,5,7]);t([1,3,6,10,15]);t([15,10,6,3,1]);t([6,6,6,6]);t([tri[-1],tri[-1],2,tri[-1]])
for _ in range(5):
    n=random.randint(5,30); small=tri[:8]
    t([random.choice(small) if random.random()<0.7 else random.randint(1,50) for _ in range(n)])
a=sorted(random.choice(tri[:3000]) for _ in range(38000)); a[19000]=2; t(a)
t([random.choice(tri[:30]) if random.random()<0.8 else random.randint(1,10**8) for _ in range(30000)])
t([random.randint(1,10**8) for _ in range(30000)])
print(json.dumps(T))
