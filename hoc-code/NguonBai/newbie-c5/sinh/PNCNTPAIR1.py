import sys, random, json
random.seed(335)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,n in enumerate([1,1,2,3,5,10,10,50,100,500,1000,1000,1000,7,20]):
    if k==1: a=[5];b=[6]
    elif k in(6,11): a=[7]*n;b=[7]*n
    elif k==12: a=arr(n);b=arr(n)
    elif k==10: a=arr(n,-3,3);b=arr(n,-3,3)
    else: a=arr(n,-n,n);b=arr(n,-n,n)
    T.append("%d\n"%n+ls(a)+ls(b))
print(json.dumps(T))
