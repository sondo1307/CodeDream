import sys, random, json
random.seed(336)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,n in enumerate([1,2,2,3,5,10,10,50,100,500,1000,1000,1000,1000,7]):
    a=arr(n,-5,5) if k%2 else arr(n)
    if k==2: a=[3,3]
    if k==11: a=sorted(arr(n))
    if k==12: a=sorted(arr(n),reverse=True)
    if k==13: a=[4]*n
    T.append("%d\n"%n+ls(a))
print(json.dumps(T))
