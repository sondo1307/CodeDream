import random,json
random.seed(103);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([7]);t([1,1]);t([50000,50000]);t([1,1,1,1]);t([1,2,3,4,5,6,7,8]);t([50000]*7)
for _ in range(5):
    n=random.randint(2,20); t([random.randint(1,100) for _ in range(n)])
t([random.randint(1,50000) for _ in range(20000)])
t([50000]*20000)
t([1]*20000)
t([random.choice([1,50000]) for _ in range(20000)])
print(json.dumps(T))
