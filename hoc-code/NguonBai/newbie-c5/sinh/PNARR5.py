import sys, random, json
random.seed(304)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n1000000000\n1000000000\n'); T.append('1\n-1000000000\n-1000000000\n'); T.append('3\n0 0 0\n0 0 0\n'); T.append('2\n5 -5\n-5 5\n')
for n in [3,5,8,10,20,100,1000]:
    T.append('%d\n%s\n%s\n'%(n,J(arr(n,-50,50) if n<30 else arr(n)),J(arr(n,-50,50) if n<30 else arr(n))))
n=12000; T.append('%d\n%s\n%s\n'%(n,J(arr(n)),J(arr(n))))
n=12000; T.append('%d\n%s\n%s\n'%(n,J([10**9]*n),J([10**9]*n)))
T.append('2\n3 4\n-3 -4\n')
T.append('4\n-1000000000 1000000000 7 -7\n-1000000000 1000000000 -7 7\n')
print(json.dumps(T))
