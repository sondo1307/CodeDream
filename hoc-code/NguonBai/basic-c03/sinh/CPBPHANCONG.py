import random,json
random.seed(70);T=[]
def t(n,it): T.append('%d %d\n'%(len(it),n)+''.join('%d %d\n'%p for p in it))
t(1,[(1,1)]);t(1,[(10**9,1)]);t(10**9,[(10**9,1)]*3);t(2,[(5,10),(3,1)]);t(10**9,[(10**9,10**9)]);t(3,[(7,3),(7,3)])
for _ in range(5):
    m=random.randint(1,10); t(random.randint(1,15),[(random.randint(1,30),random.randint(1,10)) for _ in range(m)])
m=14000; t(random.randint(1,10**9),[(random.randint(1,10**9),random.randint(1,10**9)) for _ in range(m)])
t(random.randint(1,10**5),[(random.randint(1,10**9),random.randint(1,10**9)) for _ in range(m)])
t(10**9,[(random.randint(1,10**9),random.randint(1,1000)) for _ in range(m)])
t(random.randint(10**5,10**7),[(random.randint(1,10**9),random.randint(1,10**6)) for _ in range(m)])
print(json.dumps(T))
