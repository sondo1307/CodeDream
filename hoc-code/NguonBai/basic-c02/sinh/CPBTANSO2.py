import random,json
random.seed(41);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([0]);t([10**6]);t([5,5,5]);t([3,1,2]);t([10**6,0,10**6,0]);t([9,8,7,6,5,4,3,2,1,0]);t([7,7,3,3,3,7])
for _ in range(5):
    n=random.randint(5,40); t([random.randint(0,10) for _ in range(n)])
t([random.randint(0,10**6) for _ in range(38000)])
t([random.randint(0,100) for _ in range(100000)])
t([random.randint(999000,10**6) for _ in range(40000)])
print(json.dumps(T))
