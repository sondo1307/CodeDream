import random,json
random.seed(61);T=[]
def t(s,pr): T.append('%d %d\n'%(len(pr),s)+''.join('%d %d\n'%p for p in pr))
t(1,[(1,1)]);t(1,[(2,1)]);t(10**6,[(10**6,10**6)]);t(5,[(5,1),(6,1),(7,1),(9,1)])
t(3,[(3,3)]*5);t(1,[(1,1),(3,1),(2,1)])
for _ in range(5):
    n=random.randint(5,20); t(random.randint(1,10),[(random.randint(1,30),random.randint(1,5)) for _ in range(n)])
n=20000; t(random.randint(1,100),[(random.randint(1,10**6),random.randint(1,30)) for _ in range(n)])
t(1,[(i+1,1) for i in range(n)][::-1])
t(10**6,[(random.randint(1,10**6),random.randint(1,10**6)) for _ in range(n)])
t(1,[(random.randint(2,10**6),random.randint(1,10**6)) for _ in range(n)])
print(json.dumps(T))
