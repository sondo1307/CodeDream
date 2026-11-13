import sys, random, json
random.seed(307)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('1\n7\n'); T.append('2\n3 3\n'); T.append('2\n3 -3\n'); T.append('4\n1 2 2 1\n'); T.append('4\n1 2 3 1\n'); T.append('3\n0 0 0\n')
def pal(n,lo,hi):
    h=arr((n+1)//2,lo,hi); return h+h[:n//2][::-1]
for n in [5,6,11,100,1000]: T.append('%d\n%s\n'%(n,J(pal(n,-10**9,10**9))))
a=pal(1001,-10,10); a[R(0,499)]+=1; T.append('1001\n%s\n'%J(a))
a=pal(25000,-10**9,10**9); T.append('25000\n%s\n'%J(a))
a=pal(25000,-10**9,10**9); a[12499]=a[12500]+1; T.append('25000\n%s\n'%J(a))
T.append('6\n1 2 3 1 2 3\n')
print(json.dumps(T))
