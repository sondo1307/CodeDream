import random,json
random.seed(46);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([1,2,3,4]);t([4,3,2,1]);t([7,7,7]);t([60000,1,60000,1])
for _ in range(6):
    n=random.randint(5,30); t([random.randint(1,10) for _ in range(n)])
t([random.randint(1,60000) for _ in range(5000)])
t(list(range(5000,0,-1)))
t([random.randint(1,60000) for _ in range(5000)])
t([random.randint(1,50) for _ in range(5000)])
print(json.dumps(T))
