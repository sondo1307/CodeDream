import random,json
random.seed(67);T=[]
def t(it): T.append('%d\n'%len(it)+''.join('%d %d\n'%p for p in it))
t([(1,1),(1,1)]);t([(10**9,10**9)]*2);t([(1,10**9),(10**9,1)]);t([(5,1),(1,5),(3,3)]);t([(7,7)]*6)
for _ in range(5):
    n=random.randint(2,12); t([(random.randint(1,20),random.randint(1,20)) for _ in range(n)])
t([(random.randint(1,10**9),random.randint(1,10**9)) for _ in range(1000)])
n=14000; t([(random.randint(1,10**9),random.randint(1,10**9)) for _ in range(n)])
x=random.randint(1,10**9); t([(x,x)]*n)
t([(random.randint(1,10**9),random.randint(1,1000)) for _ in range(n)])
t([(random.randint(1,100),random.randint(1,10**9)) for _ in range(n)])
print(json.dumps(T))
