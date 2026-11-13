import random,json
random.seed(240);T=[]
def t(g): T.append('%d\n'%len(g)+''.join('%d %d %d\n'%x for x in g))
t([(2,1,3),(3,2,4),(1,3,10)]);t([(1,1,5)]);t([(1,2,5)]);t([(5,5,1),(5,5,2),(5,4,100)]);t([(2*10**9,10**9,10**6)])
for n,tm,sm in [(5,10,5),(10,20,10),(30,50,20),(50,100,50),(100,1000,300)]:
    t([(random.randint(1,tm),random.randint(1,sm),random.randint(1,1000)) for _ in range(n)])
t([(random.randint(1,2*10**9),random.randint(1,10**9),random.randint(1,10**6)) for _ in range(200)])
t([(random.randint(1,300),random.randint(1,50),random.randint(1,10**6)) for _ in range(200)])
t([(i+1,i+1,1000) for i in range(200)])
t([(random.randint(1,40),random.randint(1,40),random.randint(1,100)) for _ in range(200)])
t([(10**9,random.randint(1,3),random.randint(1,10**6)) for _ in range(200)])
print(json.dumps(T))
