import sys, random, json
random.seed(305)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n1000000000\n'); T.append('2\n-5 7\n'); T.append('4\n0 0 0 0\n'); T.append('5\n1 2 3 4 5\n'); T.append('6\n6 5 4 3 2 1\n')
for n in [3,7,10,11,50,100,999]:
    T.append('%d\n%s\n'%(n,J(arr(n,-20,20) if n<20 else arr(n))))
T.append('%d\n%s\n'%(25000,J(arr(25000)))); T.append('%d\n%s\n'%(25001,J(arr(25001,-10**9,-10**9+10))))
T.append('3\n-1000000000 1000000000 -1000000000\n')
print(json.dumps(T))
