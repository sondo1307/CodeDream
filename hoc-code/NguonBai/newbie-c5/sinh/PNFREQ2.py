import sys, random, json
random.seed(309)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n0\n1\n'); T.append('1\n7\n1000000000\n'); T.append('3\n1000000000 -1000000000 999999999\n1000000000\n'); T.append('5\n-6 -4 -3 3 9\n3\n'); T.append('4\n1 2 3 4\n1\n')
for n,k in [(10,2),(20,5),(100,7),(1000,3),(5000,13)]:
    T.append('%d\n%s\n%d\n'%(n,J(arr(n,-100,100)),k))
T.append('25000\n%s\n%d\n'%(J(arr(25000)),R(1,10**9))); T.append('25000\n%s\n%d\n'%(J(arr(25000)),2))
T.append('25000\n%s\n%d\n'%(J(arr(25000,-1000,1000)),17)); T.append('6\n0 0 0 1 -1 2\n2\n'); T.append('3\n5 10 15\n5\n')
print(json.dumps(T))
