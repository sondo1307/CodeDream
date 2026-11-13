import sys, random, json
random.seed(312)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n5\n5\n'); T.append('1\n-1000000000\n1000000000\n'); T.append('1\n1000000000\n-1000000000\n'); T.append('4\n0 0 0 0\n0\n'); T.append('5\n1 2 3 4 5\n3\n')
for n in [3,7,10,50,100,1000]:
    T.append('%d\n%s\n%d\n'%(n,J(arr(n,-20,20) if n<20 else arr(n)),R(-20,20)))
T.append('25000\n%s\n%d\n'%(J(arr(25000)),R(-10**9,10**9))); T.append('25000\n%s\n%d\n'%(J(sorted(arr(25000))),10**9))
T.append('6\n6 5 4 3 2 1\n-1\n'); T.append('3\n-1 -2 -3\n-2\n')
print(json.dumps(T))
