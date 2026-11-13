import random,json
random.seed(102);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),''.join('%d\n'%x for x in a)))
t([0]);t([100000]);t([0,100000]);t([1,2]);t([5]*6);t(list(range(10)));t(list(range(10,0,-1)))
for _ in range(5):
    n=random.randint(3,20); t([random.randint(0,30) for _ in range(n)])
t([random.randint(0,10**5) for _ in range(50000)])
t(list(range(0,100000,2)))
t([random.choice([0,10**5,random.randint(0,10**5)]) for _ in range(50000)])
print(json.dumps(T))
