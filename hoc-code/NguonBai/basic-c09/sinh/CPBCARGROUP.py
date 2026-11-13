import random,json
random.seed(237);T=[]
def t(P,L,c): T.append('%d %d %d\n'%(len(c),P,L)+''.join('%d %d\n'%x for x in c))
t(2,1,[(1,1)]);t(1000,1000,[(100,100)]);t(101,1000,[(100,1)]*5);t(1000,7,[(1,3)]*10)
t(100,100,[(40,25),(50,20),(50,20),(70,10),(12,50),(9,70),(49,30),(38,25),(27,50),(19,70)][::-1])
for n,P in [(8,50),(20,150),(50,300),(100,1000)]:
    c=[(random.randint(1,min(100,P-1)),random.randint(1,100)) for _ in range(n)];t(P,random.randint(1,1000),c)
t(101,999,[(random.randint(1,100),random.randint(1,100)) for _ in range(1000)])
t(1000,1000,[(random.randint(1,100),random.randint(1,100)) for _ in range(1000)])
t(1000,1000,[(1,random.randint(1,100)) for _ in range(1000)])
t(500,13,[(random.randint(1,100),random.choice([3,7,9,11])) for _ in range(1000)])
t(1000,1,[(100,i%100+1) for i in range(1000)])
t(150,999,[(random.randint(30,100),random.randint(90,100)) for _ in range(300)])
print(json.dumps(T))
