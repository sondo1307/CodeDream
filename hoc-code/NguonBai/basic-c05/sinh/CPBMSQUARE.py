import random,json
random.seed(116)
def mk(K,g):return '%d %d\n%s\n'%(len(g),K,'\n'.join(' '.join(map(str,r)) for r in g))
def rg(n,lo=-1000,hi=1000):return [[random.randint(lo,hi) for _ in range(n)] for _ in range(n)]
T=[mk(1,[[5]]),mk(1,[[-1000]]),mk(2,rg(2)),mk(1,rg(5)),mk(3,[[-1000]*3]*3),mk(2,[[1000]*4]*4),mk(5,rg(5)),mk(2,rg(6,-1000,-1))]
T.append(mk(30,rg(100)));T.append(mk(1,rg(100)));T.append(mk(99,rg(100)))
while len(T)<15:
    n=random.randint(1,25);T.append(mk(random.randint(1,n),rg(n)))
print(json.dumps(T))
