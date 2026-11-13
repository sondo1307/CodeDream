import random,json
random.seed(159);T=[]
G=10**9
def t(d,f): T.append('%d %d\n%s\n'%(len(f),d,'\n'.join('%d %d'%p for p in f)))
t(1,[(0,0)]);t(1,[(5,7)]);t(1,[(5,3),(5,4)]);t(1,[(5,3),(6,4)]);t(2,[(5,3),(6,4)]);t(G,[(0,G),(G,G)]);t(G,[(0,G),(G-1,G)])
for _ in range(4):
    t(random.randint(1,10),[(random.randint(0,30),random.randint(0,50)) for _ in range(random.randint(1,25))])
n=14000
t(random.randint(1,10**7),[(random.randint(0,G),random.randint(0,G)) for _ in range(n)])
t(G,[(random.randint(0,G),random.randint(0,G)) for _ in range(n)])
t(1,[(random.randint(0,1000),random.randint(0,G)) for _ in range(20000)])
t(50,[(random.randint(0,10**4),random.randint(0,10**6)) for _ in range(25000)])
print(json.dumps(T))
