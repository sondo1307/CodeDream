import random,json
random.seed(120);T=[]
def t(a):T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
R=random.randint;M=10**9
t([5]);t([-7]);t([-3,-1,-2]);t([0,0,0]);t([M]*5);t([-M]*5);t([1,-1,1,-1,1])
for n in (10,20,50):t([R(-10,10) for _ in range(n)])
t([R(-M,M) for _ in range(1000)])
t([R(-M,M) for _ in range(22000)])
t([R(-M,M//10) for _ in range(22000)])
t([M]*22000)
t([-R(1,M) for _ in range(22000)])
print(json.dumps(T))
