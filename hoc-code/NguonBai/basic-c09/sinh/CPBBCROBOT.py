import random,json
random.seed(245);T=[]
def t(p): T.append('%d\n'%(len(p)-2)+''.join('%d %d\n'%x for x in p))
R=lambda n,hi=2000:[(random.randint(0,hi),random.randint(0,hi)) for _ in range(n)]
t([(100,200),(200,200),(0,200),(100,300)]);t([(0,0),(0,0),(3,4)]);t([(0,0),(2000,2000),(2000,2000)]);t([(5,5)]*12)
t([(0,0),(10,0)]+[(i%2*10,0) for i in range(10)])
for n in [3,5,10,30,100]: t(R(n+2,random.choice([10,100,2000])))
t(R(502));t(R(502,50));t([(0,0),(2000,0)]+[(random.choice([0,2000]),random.randint(0,2000)) for _ in range(500)]);t(R(402))
t([(1000,1000),(1000,1000)]+[(1000+3*i,1000+4*i) for i in range(1,201)])
print(json.dumps(T))
