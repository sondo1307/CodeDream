import sys, random, json
random.seed(306)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n-1000000000\n'); T.append('3\n0 0 0\n'); T.append('4\n1000000000 1000000000 1000000000 1000000000\n'); T.append('5\n-1 2 -3 4 -5\n')
for n in [2,6,10,30,100,1000,5000]:
    T.append('%d\n%s\n'%(n,J(arr(n,-20,20) if n<50 else arr(n))))
T.append('%d\n%s\n'%(25000,J(arr(25000)))); T.append('%d\n%s\n'%(25000,J([10**9]*25000))); T.append('%d\n%s\n'%(25000,J([-10**9]*25000)))
T.append('%d\n%s\n'%(60000,J(arr(60000,1,9))))
print(json.dumps(T))
