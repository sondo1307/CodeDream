import random,json
random.seed(69);T=[]
def t(it): T.append('%d\n'%len(it)+''.join('%d %d\n'%p for p in it))
t([(1,1)]);t([(30000,30000)]);t([(5,1),(1,5)]);t([(3,3)]*4);t([(1,10),(2,9),(3,8)]);t([(10,1),(9,2),(8,3)])
for _ in range(6):
    n=random.randint(2,12); t([(random.randint(1,20),random.randint(1,20)) for _ in range(n)])
t([(random.randint(1,30000),random.randint(1,30000)) for _ in range(1000)])
t([(random.randint(1,100),random.randint(1,30000)) for _ in range(1000)])
t([(random.randint(1,30000),random.randint(1,100)) for _ in range(1000)])
print(json.dumps(T))
