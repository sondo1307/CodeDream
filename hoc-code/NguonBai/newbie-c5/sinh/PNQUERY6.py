import sys, random, json
random.seed(334)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
def rc(m,n):
    a,b=sorted((R(1,m),R(1,m)));c,d=sorted((R(1,n),R(1,n)));return a,c,b,d
for k,(m,n,q) in enumerate([(1,1,1),(1,1,5),(1,5,6),(5,1,6),(2,2,8),(3,3,10),(4,6,20),(10,10,50),(20,30,100),(100,100,100),(100,100,100),(50,100,100),(5,5,1),(7,3,30),(100,1,100)]):
    v=10**9 if k!=7 else 5
    g=mat(m,n,-v,v) if k!=10 else mat(m,n,-10**9,-10**9,'eq')
    s="%d %d %d\n"%(m,n,q)+ms(g); has=False
    for i in range(q):
        t=2 if (i==q-1 and not has) else R(1,2)
        a,c,b,d=rc(m,n)
        if R(1,8)==1: a,c,b,d=1,1,m,n
        if t==1: s+="1 %d %d %d %d %d\n"%(a,c,b,d,R(-10**9,10**9) if k!=7 else R(-5,5))
        else: s+="2 %d %d %d %d\n"%(a,c,b,d); has=True
    T.append(s)
print(json.dumps(T))
