import sys, random, json
random.seed(337)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,n in enumerate([1,2,3,3,5,10,10,20,50,100,100,100,100,7,4]):
    a=arr(n,-10,10) if k%2 else arr(n)
    M=R(-30,30) if k%2 else R(-3*10**9,3*10**9)
    if k==3: a=[1,2,3];M=6
    if k==10: a=[10**9]*n;M=3*10**9
    if k==11: a=[-10**9]*n;M=-10**15
    if k==12: M=10**15
    if k==14: a=[-10**9]*n;M=-3*10**9+1
    T.append("%d %d\n"%(n,M)+ls(a))
print(json.dumps(T))
