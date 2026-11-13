import sys, random, json
random.seed(300)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n-1000000000\n1\n')
for n in [2,5,10,50,100,1000,7,7,3,20]:
    a=arr(n); T.append('%d\n%s\n%d\n'%(n,J(a),R(1,n)))
T.append('5\n1 2 3 4 5\n5\n'); T.append('4\n0 0 0 0\n1\n')
n=25000; T.append('%d\n%s\n%d\n'%(n,J(arr(n)),n)); T.append('%d\n%s\n%d\n'%(n,J(arr(n)),R(1,n)))
print(json.dumps(T))
