import random,json
random.seed(209);T=[]
def t(M,it): T.append('%d %d\n'%(len(it),M)+''.join('%d %d\n'%x for x in it))
t(1,[(1,5)]);t(1,[(2,5)]);t(10**9,[(10**8,10**8)]*10);t(5,[(5,10),(2,4),(3,7)]);t(10,[(3,3)]*5)
t(15,[(random.randint(1,10),random.randint(1,10)) for _ in range(8)])
t(100,[(random.randint(1,50),random.randint(1,100)) for _ in range(15)])
t(10**9,[(10**8,1)]*40)
for n in (20,30,40,40,40):
    it=[(random.randint(1,10**8),random.randint(1,10**8)) for _ in range(n)]
    t(random.randint(1,sum(w for w,v in it)),it)
it=[(random.randint(1,10**8),random.randint(1,10**8)) for _ in range(40)]; t(10**9,it)
it=[(random.randint(1,1000),random.randint(1,1000)) for _ in range(40)]; t(1,it)
print(json.dumps(T))
