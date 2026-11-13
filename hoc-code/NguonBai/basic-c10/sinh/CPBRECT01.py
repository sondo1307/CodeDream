import random,json
R=random.Random(260);T=[]
def t(g): T.append('%d %d\n%s\n'%(len(g),len(g[0]),'\n'.join(' '.join(map(str,r)) for r in g)))
def rnd(m,n,p): return [[1 if R.random()<p else 0 for _ in range(n)] for _ in range(m)]
t([[0]]);t([[1]]);t([[0]*5 for _ in range(4)]);t([[1]*6 for _ in range(5)]);t([[1,0,1,1,1,0,1]]);t([[1],[1],[0],[1],[1],[1]])
t(rnd(5,5,0.6));t(rnd(8,12,0.75));t(rnd(20,20,0.85));t(rnd(50,40,0.9))
t(rnd(380,380,0.5));t(rnd(380,380,0.97));t([[1]*380 for _ in range(380)])
g=[[1]*380 for _ in range(380)]
for _ in range(30): g[R.randrange(380)][R.randrange(380)]=0
t(g)
t(rnd(1,1000,0.95))
print(json.dumps(T))
