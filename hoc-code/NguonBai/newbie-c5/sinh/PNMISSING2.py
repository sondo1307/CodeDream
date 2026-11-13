import sys, random, json
random.seed(314)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
def mk(n,m=None):
    a=list(range(1,n+1)); m=m or R(1,n); a.remove(m); random.shuffle(a); return '%d\n%s\n'%(n,J(a))
T.append('1\n\n'); T.append(mk(2,1)); T.append(mk(2,2)); T.append(mk(5,5)); T.append(mk(5,1)); T.append(mk(3))
for n in [10,20,100,1000,5000,10000]: T.append(mk(n))
T.append(mk(40000)); T.append(mk(40000,40000)); T.append(mk(40000,1))
print(json.dumps(T))
