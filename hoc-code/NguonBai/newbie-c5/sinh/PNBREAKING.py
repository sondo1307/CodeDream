import sys, random, json
random.seed(319)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('2\n0 0\n0\n'); T.append('2\n5 3\n4\n'); T.append('3\n1000000000 0 1000000000\n500000000\n'); T.append('5\n1 2 3 4 5\n0\n'); T.append('5\n5 4 3 2 1\n6\n'); T.append('4\n7 7 7 7\n7\n')
for n in [6,10,20,100,1000]: T.append('%d\n%s\n%d\n'%(n,J(arr(n,0,100)),R(0,100)))
T.append('25000\n%s\n%d\n'%(J(arr(25000,0,10**9)),R(0,10**9)))
a=[]; lo=5*10**8; hi=lo
for i in range(25000):
    if i%2: hi+=R(1,10000); a.append(hi)
    else: lo-=R(1,10000); a.append(lo)
T.append('25000\n%s\n%d\n'%(J(a),5*10**8)); T.append('25000\n%s\n%d\n'%(J(list(range(1,25001))),0)); T.append('3\n5 1000000000 0\n5\n')
print(json.dumps(T))
