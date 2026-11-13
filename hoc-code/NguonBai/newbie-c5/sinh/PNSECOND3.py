import sys, random, json
random.seed(316)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
def d(n,lo=-10**5,hi=10**5): return random.sample(range(lo,hi+1),n)
T.append('4\n1 2 3 4\n'); T.append('4\n4 3 2 1\n'); T.append('4\n-100000 100000 0 1\n'); T.append('5\n-1 -2 -3 -4 -5\n')
for n in [4,5,6,10,50,100,1000,10000]: T.append('%d\n%s\n'%(n,J(d(n))))
T.append('40000\n%s\n'%J(d(40000))); T.append('40000\n%s\n'%J(d(40000,-20000,20000))); T.append('6\n100000 99999 -100000 -99999 0 5\n')
print(json.dumps(T))
