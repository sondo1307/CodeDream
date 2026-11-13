import sys, random, json
random.seed(338)
R=random.randint
def mat(m,n,lo=-10**9,hi=10**9,mode='r'):
    if mode=='eq': v=R(lo,hi); return [[v]*n for _ in range(m)]
    return [[R(lo,hi) for _ in range(n)] for _ in range(m)]
def ms(g): return '\n'.join(' '.join(map(str,r)) for r in g)+'\n'
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
def ls(a): return ' '.join(map(str,a))+'\n'
T=[]
for k,n in enumerate([1,2,2,3,5,10,10,20,50,100,100,100,100,7,99]):
    a=arr(n,1,3) if k%3 else arr(n)
    if k==2: a=[5,5]
    if k==10: a=[7]*n
    if k==11: h=arr(50);a=h+h[::-1]
    if k==14: h=arr(49,-2,2);a=h+[1000000000]+h[::-1]
    if k==12: a=list(range(n))
    T.append("%d\n"%n+ls(a))
print(json.dumps(T))
