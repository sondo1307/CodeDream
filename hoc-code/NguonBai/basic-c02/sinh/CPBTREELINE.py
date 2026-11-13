import random,json
random.seed(48);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([1,2,3]);t([3,2,1]);t([4,4,4,4]);t([10**9,1,10**9])
for _ in range(5):
    n=random.randint(5,30); t([random.randint(1,10) for _ in range(n)])
t([random.randint(1,10**9) for _ in range(1000)])
t(list(range(1000,0,-1)))
t([1000]+list(range(1,1000)))
t([random.randint(1,5) for _ in range(1000)])
t([10**9]*1000)
print(json.dumps(T))
