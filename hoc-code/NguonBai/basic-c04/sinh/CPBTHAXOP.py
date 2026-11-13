import random,json
random.seed(96);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([1,1]);t([100,1]);t([1,100]);t([7]*10);t(list(range(1,21)));t(list(range(20,0,-1)));t([100]*50)
for _ in range(5):
    n=random.randint(3,30); t([random.randint(1,100) for _ in range(n)])
t([random.randint(1,100) for _ in range(90000)])
t([100]*45000+[1]*45000)
print(json.dumps(T))
