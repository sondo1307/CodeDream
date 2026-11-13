import sys, random, json
random.seed(310)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n5\n5 5\n'); T.append('1\n5\n6 7\n'); T.append('3\n-1000000000 0 1000000000\n-1000000000 1000000000\n'); T.append('4\n1 2 3 4\n-1000000000 0\n'); T.append('5\n3 3 3 3 3\n3 3\n')
for n in [10,20,100,1000,5000]:
    x=R(-50,50); y=R(x,60); T.append('%d\n%s\n%d %d\n'%(n,J(arr(n,-60,60)),x,y))
x=R(-10**9,0); y=R(0,10**9); T.append('25000\n%s\n%d %d\n'%(J(arr(25000)),x,y))
T.append('25000\n%s\n%d %d\n'%(J(arr(25000,-5,5)),-2,2)); T.append('25000\n%s\n%d %d\n'%(J(arr(25000)),10**9,10**9))
T.append('4\n-5 -4 -3 -2\n-4 -3\n'); T.append('3\n1 2 3\n4 4\n')
print(json.dumps(T))
