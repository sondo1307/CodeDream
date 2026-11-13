import random,json
random.seed(62);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([1]);t([1000]);t([1,1]);t([1]*100);t([1000]*100);t(list(range(1,101)));t(list(range(100,0,-1)));t([5,1,3])
for _ in range(5):
    n=random.randint(2,20); t([random.randint(1,30) for _ in range(n)])
t([random.randint(1,1000) for _ in range(100)]);t([random.randint(1,120) for _ in range(100)])
print(json.dumps(T))
