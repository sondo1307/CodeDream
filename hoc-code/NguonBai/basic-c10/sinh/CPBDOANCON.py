import random,json
R=random.Random(267);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([0]);t([10**9]);t([5,5,5,5]);t(list(range(1,11)));t(list(range(10,0,-1)));t([0,10**9,0,10**9])
for n,hi in ((8,5),(15,10),(40,100),(300,10**9)):
    t([R.randint(0,hi) for _ in range(n)])
t([R.randint(0,10**9) for _ in range(25000)])
t([R.randint(0,100) for _ in range(70000)])
t([10**9]*25000)
t([abs(i%2000-1000) for i in range(50000)])
t([R.randint(0,1) for _ in range(140000)])
print(json.dumps(T))
