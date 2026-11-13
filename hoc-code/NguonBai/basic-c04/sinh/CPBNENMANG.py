import random,json
random.seed(80);T=[]
def t(a):T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([-3,-3,-3]);t([1,2,3,4,5]);t([5,4,3,2,1]);t([10**9,-10**9,0,10**9,-10**9])
for k in range(7):
    n=random.randint(5,40);R=random.choice([3,10,10**9]);t([random.randint(-R,R) for _ in range(n)])
t([random.randint(-10**9,10**9) for _ in range(25000)])
t([random.randint(-1000,1000) for _ in range(55000)])
t(list(range(50000,0,-1)))
print(json.dumps(T))
