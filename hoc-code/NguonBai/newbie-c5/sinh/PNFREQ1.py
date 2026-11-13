import sys, random, json
random.seed(308)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n5\n5\n'); T.append('1\n5\n-5\n'); T.append('4\n0 0 0 0\n0\n'); T.append('3\n1000000000 -1000000000 1000000000\n1000000000\n')
for n in [5,10,20,100,1000,5000]:
    a=arr(n,-5,5); T.append('%d\n%s\n%d\n'%(n,J(a),R(-6,6)))
a=arr(25000); T.append('25000\n%s\n%d\n'%(J(a),a[7])); a=arr(25000,-3,3); T.append('25000\n%s\n%d\n'%(J(a),-3))
T.append('25000\n%s\n%d\n'%(J([-10**9]*25000),-10**9)); T.append('6\n1 2 3 4 5 6\n7\n'); T.append('2\n-1 1\n-1\n')
print(json.dumps(T))
