import random,json
R=random.Random(264);T=[]
def t(g,K): T.append('%d %d %d\n%s\n'%(len(g),len(g[0]),K,'\n'.join(' '.join(map(str,r)) for r in g)))
def rnd(m,n,lo,hi): return [[R.randint(lo,hi) for _ in range(n)] for _ in range(m)]
t([[1,2]],0);t([[5],[5]],0);t([[10**9,0],[0,10**9]],10**9);t([[10**9,0,10**9]],0);t([[7]*4 for _ in range(3)],0)
t(rnd(1,10,0,5),2);t(rnd(4,4,0,3),1);t(rnd(8,6,0,9),3);t(rnd(20,20,-10**9,10**9),10**9)
t(rnd(40,30,0,10**9),3*10**8)
t(rnd(300,300,0,99),30)
t([[j//2 for j in range(300)] for i in range(300)],60)
t([[(i+j)//3+R.randint(0,3) for j in range(280)] for i in range(300)],40)
t(rnd(300,300,0,3),2)
t(rnd(300,1,0,99),20)
print(json.dumps(T))
