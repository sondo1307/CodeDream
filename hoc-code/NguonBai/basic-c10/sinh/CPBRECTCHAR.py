import random,json
R=random.Random(263);T=[]
def t(g): T.append('%d %d\n%s\n'%(len(g),len(g[0]),'\n'.join(g)))
def rnd(m,n,L): return [''.join(R.choice(L) for _ in range(n)) for _ in range(m)]
t(['A']);t(['ABC']);t(['A','B','C']);t(['AAAA','AAAA']);t(['AB','BA']);t(['ABCDE'])
t(rnd(4,5,'ABC'));t(rnd(6,6,'ABCDE'));t(rnd(10,12,'ABCD'));t(rnd(30,25,'AAAABBC'))
t(rnd(400,400,'ABCDE'));t(rnd(400,400,'AAAAAAAAAAAAAAABCD'));t(rnd(400,400,'ABC'))
g=['A'*400 for _ in range(400)];g[100]='A'*200+'B'+'A'*199;g[300]='A'*50+'C'+'A'*349;t(g)
t(rnd(1,400,'ABCDE'))
print(json.dumps(T))
