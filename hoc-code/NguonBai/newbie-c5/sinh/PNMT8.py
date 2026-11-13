import sys, random, json
random.seed(328)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,n in enumerate([1,2,3,4,5,6,7,10,11,50,51,100,150,149,9]):
    v=10**9 if k!=6 else 0
    g=mat(n,n,-v,v) if k!=12 else mat(n,n,-10**9,-10**9,'eq')
    T.append("%d\n"%n+ms(g))
print(json.dumps(T))
