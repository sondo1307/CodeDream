import random,json
random.seed(66);T=[]
def t(n,f): T.append('%d %d\n'%(n,len(f))+''.join('%d %d\n'%p for p in f))
t(0,[]);t(0,[(5,10)]);t(10,[(3,10)]);t(10,[(0,5),(7,20)]);t(2*10**6,[(1000,2*10**6)]);t(5,[(4,0),(2,3),(2,3)])
for _ in range(6):
    m=random.randint(1,15); f=[(random.randint(0,20),random.randint(0,30)) for _ in range(m)]
    t(random.randint(0,sum(a for _,a in f)),f)
m=5000; f=[(random.randint(0,1000),random.randint(0,2*10**6)) for _ in range(m)]; t(2*10**6,f)
f=[(random.randint(0,1000),random.randint(0,800)) for _ in range(m)]; t(min(2*10**6,sum(a for _,a in f)),f)
f=[(1000,400)]*m; t(2*10**6,f)
print(json.dumps(T))
