import sys, random, json
random.seed(333)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,(m,n,q) in enumerate([(1,1,1),(1,1,2),(1,5,3),(5,1,4),(2,2,2),(3,3,5),(4,6,10),(10,10,100),(30,40,1000),(100,100,1000),(150,150,1000),(200,100,999),(5,5,1),(7,3,20),(1,300,7)]):
    g=mat(m,n,0,1) if k!=12 else mat(m,n,1,1,'eq')
    T.append("%d %d %d\n"%(m,n,q)+ms(g)+"".join("%d\n"%R(1,m) for _ in range(q)))
print(json.dumps(T))
