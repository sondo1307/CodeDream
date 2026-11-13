import random,json
random.seed(64);T=[]
def t(m,it): T.append('%d %d\n'%(len(it),m)+''.join('%d %d\n'%p for p in it))
t(2,[(1,1)]);t(2,[(2,5)]);t(100000,[(100000,100000)]);t(10,[(3,5),(3,5),(4,6)]);t(7,[(2,4),(4,8),(1,1)]);t(5,[(5,1),(1,1)])
for _ in range(6):
    n=random.randint(2,15); m=random.randint(2,60); t(m,[(random.randint(1,m),random.randint(1,50)) for _ in range(n)])
m=100000; t(m,[(random.randint(1,m),random.randint(1,10**5)) for _ in range(1000)])
t(m,[(random.randint(1,1000),random.randint(1,10**5)) for _ in range(1000)])
t(99991,[(random.randint(1,50),random.randint(1,100)) for _ in range(1000)])
print(json.dumps(T))
