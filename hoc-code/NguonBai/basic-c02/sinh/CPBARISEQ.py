import random,json
random.seed(39);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([1,2]);t([1,2,3]);t([3,2,1]);t([5,5,5,5]);t([1,2,7]);t([-10**9,0,10**9]);t([1,3,5,2,4,6])
for _ in range(4):
    n=random.randint(6,30); t([random.randint(-20,20) for _ in range(n)])
t([random.randint(-10**9,10**9) for _ in range(500)])
t([random.randint(-50,50) for _ in range(500)])
t([i*7-1000 if random.random()<0.7 else random.randint(-10**9,10**9) for i in range(500)])
print(json.dumps(T))
