import random,json
random.seed(126);T=[]
def t(a):T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
R=random.randint;M=10000
t([5]);t([0]);t([-3]);t([1,-1]);t([2,-1]);t([M]*5);t([-M]*5);t([3,-1,3,-1])
t([R(-10,12) for _ in range(20)]);t([R(-100,110) for _ in range(1000)])
t([R(-M,M) for _ in range(45000)])
t([R(-M+50,M) for _ in range(45000)])
t([R(-5,6) for _ in range(45000)])
a=[R(1,M) for _ in range(45000)];a[500]=-sum(a)+1;a[500]=max(a[500],-M);t(a)
t([1,-1]*22000)
print(json.dumps(T))
