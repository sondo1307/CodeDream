import sys, random, json
random.seed(320)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
SIZES=[(1,1,1),(1,7,9),(7,1,9),(2,2,9),(3,3,10**9),(4,5,0),(5,4,10**9),(10,10,100),(20,13,10**9),(1,1000,10**9),(1000,1,10**9),(13,20,5),(100,120,10**9),(300,80,10**9),(6,6,10**9)]
def rect(m,n):
    a,b=sorted((R(1,m),R(1,m)));c,d=sorted((R(1,n),R(1,n)))
    if k==0: a,b,c,d=1,m,1,n
    return "%d %d %d %d\n"%(a,c,b,d)
for k,(m,n,v) in enumerate(SIZES):
    g=mat(m,n,-v,v,'eq' if k==11 else 'r')
    if k==5: g=mat(m,n,-10**9,-1)
    if k==6 and "PNMT1"!="PNMT1": g=mat(m,n,0,10**9)
    T.append("%d %d\n"%(m,n)+ms(g)+"%d %d\n"%(R(1,m),R(1,n)))
print(json.dumps(T))
