import random,json,string
random.seed(169);T=[]
def t(D,g): T.append('%d %d\n%s'%(len(g),D,''.join('%d\n%s\n'%x for x in g)))
def nm(): return ''.join(random.choice(string.ascii_uppercase) for _ in range(random.randint(1,10)))
t(1,[(5,'A')]);t(1,[(1,'A'),(3,'B')]);t(10**9,[(1,'A'),(10**9,'B'),(5,'A')]);t(2,[(1,'X'),(2,'X'),(3,'X')])
for _ in range(6):
    names=[nm() for _ in range(random.randint(1,5))];n=random.randint(1,15)
    t(random.randint(1,10),[(x,random.choice(names)) for x in random.sample(range(1,30),n)])
names=[nm() for _ in range(1000)]
t(10**6,[(x,random.choice(names)) for x in random.sample(range(1,10**9+1),18000)])
t(1,[(x,random.choice(names)) for x in random.sample(range(1,10**9+1),18000)])
names2=list({nm() for _ in range(120000)})[:18000]
t(10**9,list(zip(random.sample(range(1,10**9+1),18000),names2)))
t(5000,[(x,random.choice(names[:30])) for x in random.sample(range(1,200001),25000)])
t(500,[(x,nm()[:3]) for x in random.sample(range(1,300001),30000)])
print(json.dumps(T))
