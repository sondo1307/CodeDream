import sys, random, json
random.seed(331)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,(n,q) in enumerate([(1,1),(1,3),(2,3),(3,6),(5,10),(10,10),(10,1),(50,100),(100,1000),(1000,1000),(1000,1000),(500,700),(7,20),(30,30),(1000,1)]):
    a=arr(n) if k!=10 else [10**9]*n
    qs=[sorted((R(1,n),R(1,n))) for _ in range(q)]
    if k==14: qs=[[1,n]]
    T.append("%d %d\n"%(n,q)+ls(a)+"".join("%d %d\n"%tuple(p) for p in qs))
print(json.dumps(T))
