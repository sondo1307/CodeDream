import random,json
R=random.Random(262);T=[]
def t(g): T.append('%d %d\n%s\n'%(len(g),len(g[0]),'\n'.join(''.join(map(str,r)) for r in g)))
def rnd(m,n,p): return [[1 if R.random()<p else 0 for _ in range(n)] for _ in range(m)]
t([[0]]);t([[1]]);t([[0]*5 for _ in range(4)]);t([[1]*6 for _ in range(5)]);t([[1,1,0,1,1,1]]);t([[1],[1],[0],[1]])
t(rnd(5,5,0.6));t(rnd(8,12,0.75));t(rnd(20,20,0.85));t(rnd(60,50,0.9))
t(rnd(530,530,0.5));t(rnd(530,530,0.97));t([[1]*530 for _ in range(530)])
t(rnd(1,1000,0.95));t(rnd(1000,1,0.95))
print(json.dumps(T))
