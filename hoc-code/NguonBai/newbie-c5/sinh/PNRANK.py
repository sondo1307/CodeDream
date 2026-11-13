import sys, random, json
random.seed(313)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
def d(n,lo=-10**9,hi=10**9): return random.sample(range(lo,hi+1),n)
T.append('1\n-1000000000\n-1000000000\n'); T.append('2\n5 -5\n5\n'); T.append('2\n5 -5\n-5\n'); T.append('5\n1 2 3 4 5\n5\n'); T.append('5\n5 4 3 2 1\n5\n')
for n in [3,7,10,50,100,1000,5000]:
    a=d(n,-100000,100000); T.append('%d\n%s\n%d\n'%(n,J(a),random.choice(a)))
a=d(25000); T.append('25000\n%s\n%d\n'%(J(a),random.choice(a))); a=d(25000); T.append('25000\n%s\n%d\n'%(J(a),max(a)))
T.append('3\n1000000000 -1000000000 0\n0\n')
print(json.dumps(T))
