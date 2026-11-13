import random,json
random.seed(183);T=[]
def t(a,k): T.append('%d %d\n%s\n'%(len(a),k,' '.join(map(str,a))))
t([1],1);t([10**9],10**9);t([5,5,5],1);t([1,1,10**9],10**9);t([3,2,1],1)
for n in [5,7,11,51,1001]:
    t([random.randint(1,20) for _ in range(n)],random.randint(1,100))
N=25001
t([random.randint(1,10**9) for _ in range(N)],10**9)
t([1]*99999,10**9);t([10**9]*N,10**9)
t(list(range(1,N+1)),random.randint(1,10**9))
t([random.randint(1,10**6) for _ in range(N)],random.randint(1,10**4))
print(json.dumps(T))
