import random,json
random.seed(177);T=[]
def t(cases): T.append('%d\n'%len(cases)+''.join('%d %d\n%s\n'%(len(a),x,' '.join(map(str,a))) for a,x in cases))
t([([1],1)]);t([([10**9],10**9)]);t([([10**9]*5,1)]);t([([1]*5,1)]);t([([1,10**9],10**9)])
for _ in range(5):
    t([([random.randint(1,20) for _ in range(random.randint(1,10))],random.randint(1,50)) for _ in range(random.randint(1,10))])
t([([random.randint(1,10**9) for _ in range(random.randint(1,4))],random.randint(1,10**9)) for _ in range(5000)])
t([([random.randint(1,10**9) for _ in range(27000)],random.randint(1,10**9))])
t([([random.randint(1,10**3) for _ in range(70000)],10**9)])
t([([random.randint(1,10) for _ in range(2)],random.randint(1,10**9)) for _ in range(10000)])
t([([i+1 for i in range(100)],x) for x in [1,50,4950,10**9]])
print(json.dumps(T))
