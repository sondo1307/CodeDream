import random,json
random.seed(121);T=[]
def t(a):T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
R=random.randint;M=10**9
t([5]);t([-7]);t([-3,-1,-2]);t([-5,100,-5]);t([2,-9,2]);t([0,0]);t([M]*6);t([-M]*6)
t([R(-5,5) for _ in range(10)]);t([R(-10,10) for _ in range(40)]);t([R(-3,3) for _ in range(200)])
t([R(-M,M) for _ in range(25000)])
t([R(-M,M) for _ in range(25000)])
t([random.choice([-M,M,-1,1,0]) for _ in range(25000)])
t([random.choice([R(-M,M),R(-20,20)]) for _ in range(25000)])
print(json.dumps(T))
