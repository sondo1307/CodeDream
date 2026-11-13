import random,json
random.seed(37);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
P=[2,3,5,7,999983,999979,1009,7919]
t([2]);t([2,3,5,7]);t([4,6,2,-3,-2]);t([2,9,3,1,5]);t([999983,10**6,999979,-999983,0,1,2])
t([-7,-5,2,3,0,1,5,7]);t([1,1,1,4,2])
for _ in range(5):
    n=random.randint(5,40); t([random.choice([random.randint(-30,60),random.choice(P)]) for _ in range(n)])
t([random.choice(P) if random.random()<0.9 else random.randint(-10**6,10**6) for _ in range(40000)])
t([random.randint(-10**6,10**6) for _ in range(40000)])
t([random.choice(P) for _ in range(40000)])
print(json.dumps(T))
