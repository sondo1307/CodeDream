import random,json
random.seed(313);T=[]
def t(m,sk): T.append(f"{len(sk)} {m}\n"+"".join(f"{a} {b}\n" for a,b in sk))
t(1,[(1,1)]);t(2,[(5,1)]);t(10**9,[(10**6,10**6)]);t(2,[(3,4),(1,9),(10,1)]);t(1,[(5,5),(9,2),(1,8)])
t(5,[(7,7)]*4);t(100,[(1,100),(50,2),(60,1),(99,3)])
for _ in range(2): n=random.randint(2,10);t(2,[(random.randint(1,20),random.randint(1,20)) for _ in range(n)])
for _ in range(2): n=random.randint(5,50);t(random.randint(1,100),[(random.randint(1,100),random.randint(1,100)) for _ in range(n)])
t(3,[(random.randint(1,10**6),random.randint(1,10**6)) for _ in range(1000)])
n=18000;t(10**9,[(random.randint(1,10**6),random.randint(1,10**6)) for _ in range(n)])
t(50000,[(random.randint(1,10**6),random.randint(1,1000)) for _ in range(n)])
t(10**9,[(10**6,10**6)]*n)
print(json.dumps(T))
