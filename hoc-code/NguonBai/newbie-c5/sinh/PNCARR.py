import sys, random, json
random.seed(339)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,n in enumerate([1,1,2,3,5,10,10,20,50,100,100,100,100,7,4]):
    a=arr(n);b=arr(n)
    if k%2: a=arr(n,-10,10);b=arr(n,-10,10)
    if k==10: a=[-10**9]*n;b=[-10**9]*n
    if k==11: a=sorted(a);b=sorted(b)
    if k==12: a=sorted(a,reverse=True);b=sorted(b,reverse=True)
    T.append("%d\n"%n+ls(a)+ls(b))
print(json.dumps(T))
