import sys, random, json
random.seed(329)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for n,q in [(1,1),(1,5),(2,3),(3,3),(5,10),(10,10),(7,1),(50,100),(100,1000),(1000,1000),(20000,20000),(20000,15000),(3,100),(8,8),(15,30)]:
    a=arr(n); T.append("%d %d\n"%(n,q)+ls(a)+"".join("%d\n"%R(1,n) for _ in range(q)))
print(json.dumps(T))
