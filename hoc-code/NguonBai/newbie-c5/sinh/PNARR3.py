import sys, random, json
random.seed(302)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n42\n1\n')
for n,k in [(2,1),(2,2),(5,1),(5,5),(5,3),(10,6),(11,11),(100,37),(1000,1),(7,4),(9,9),(30,15)]:
    T.append('%d\n%s\n%d\n'%(n,J(arr(n,-100,100) if n<50 else arr(n)),k))
n=25000; T.append('%d\n%s\n%d\n'%(n,J(arr(n)),R(1,n))); T.append('%d\n%s\n%d\n'%(n,J(arr(n)),n))
print(json.dumps(T))
