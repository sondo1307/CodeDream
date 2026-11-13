import sys, random, json
random.seed(318)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n7\n'); T.append('3\n5 5 5\n'); T.append('2\n-1000000000 1000000000\n'); T.append('5\n1 2 3 4 5\n'); T.append('6\n6 1 6 1 6 1\n')
for n in [7,10,20,100,1000]: T.append('%d\n%s\n'%(n,J(arr(n,-5,5))))
T.append('25000\n%s\n'%J(arr(25000))); T.append('25000\n%s\n'%J(arr(25000,-3,3))); T.append('25000\n%s\n'%J([10**9]*25000))
T.append('4\n-1000000000 0 -1000000000 1000000000\n'); T.append('5\n2 1 2 1 2\n')
print(json.dumps(T))
