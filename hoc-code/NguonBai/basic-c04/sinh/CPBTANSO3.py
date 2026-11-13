import random,json
random.seed(83);T=[]
def t(a):T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([-1,-1,-1]);t([3,2,1]);t([10**9,-10**9,0,10**9,-10**9,0,0])
for k in range(8):
    n=random.randint(5,40);R=random.choice([3,10,10**9]);t([random.randint(-R,R) for _ in range(n)])
t([random.randint(-10**9,10**9) for _ in range(25000)])
t([random.randint(-100,100) for _ in range(70000)])
t([42]*90000)
print(json.dumps(T))
