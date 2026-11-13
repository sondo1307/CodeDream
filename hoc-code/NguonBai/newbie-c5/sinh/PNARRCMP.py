import sys, random, json
random.seed(315)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
def p(a):
    b=a[:]; random.shuffle(b); return b
T.append('1\n5\n5\n'); T.append('1\n5\n-5\n'); T.append('3\n1 1 2\n1 2 2\n'); T.append('3\n0 0 0\n0 0 0\n'); T.append('4\n-100000 100000 0 1\n1 0 100000 -100000\n')
for n in [5,10,50,100,1000]:
    a=arr(n,-10,10); b=p(a)
    if n%2==0: b[R(0,n-1)]+=1
    T.append('%d\n%s\n%s\n'%(n,J(a),J(b)))
a=arr(22000,-10**5,10**5); T.append('22000\n%s\n%s\n'%(J(a),J(p(a))))
a=arr(22000,-10**5,10**5); b=p(a); b[0]=-b[0] if b[0]!=0 else 1; T.append('22000\n%s\n%s\n'%(J(a),J(b)))
a=arr(22000,-3,3); T.append('22000\n%s\n%s\n'%(J(a),J(p(a))))
T.append('4\n1 2 3 4\n1 2 3 5\n'); T.append('2\n1 2\n2 1\n')
print(json.dumps(T))
