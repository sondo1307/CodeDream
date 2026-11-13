import random,json
random.seed(185);T=[]
def t(cases): T.append('%d\n'%len(cases)+''.join('%d %d\n%s\n'%(len(a),h,' '.join(map(str,a))) for a,h in cases))
def arr(n,M): return sorted(random.sample(range(1,M+1),n))
t([([1],1)]);t([([1],10**8)]);t([([10**9],5)]);t([(list(range(1,101)),100),(list(range(1,101)),101)])
t([(arr(100,10**9),10**8)])
for _ in range(5):
    t([(arr(n,M),random.randint(1,10**random.randint(1,8))) for n,M in [(random.randint(1,10),random.randint(10,1000)) for _ in range(20)]])
t([(arr(100,10**9),random.randint(1,10**8)) for _ in range(220)])
t([(arr(random.randint(1,100),random.randint(100,10**4)),random.randint(1,10**8)) for _ in range(1000)])
t([(arr(100,200),random.randint(1,300)) for _ in range(700)])
t([([10**9-i for i in range(99,-1,-1)],10**8)])
t([([1,10**9],10**8),([5],7),([1,3],3)])
print(json.dumps(T))
