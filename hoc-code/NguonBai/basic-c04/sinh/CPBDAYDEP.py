import random,json
random.seed(98);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([1]);t([2]);t([1,3,5]);t([2**29,2**29]);t([536870912,1]);t([10**9]*5);t([2,4,8,16,32])
for _ in range(5):
    n=random.randint(3,20); t([random.choice([random.randint(1,100),random.randint(1,64)*2**random.randint(0,10)]) for _ in range(n)])
t([random.randint(1,10**9) for _ in range(30000)])
t([random.randint(1,2**14)*2**random.randint(0,16) for _ in range(30000)])
t([2**random.randint(0,29) for _ in range(30000)])
print(json.dumps(T))
