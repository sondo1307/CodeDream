import random,json
random.seed(186);T=[]
def t(x,v): T.append('%d\n%s\n%s\n'%(len(x),' '.join(map(str,x)),' '.join(map(str,v))))
t([1,1],[1,1]);t([1,10**9],[1,1]);t([1,10**9],[10**9,10**9]);t([5,5,5],[1,2,3]);t([1,10],[1,10**9]);t([3,1,2],[7,7,7])
for n in [3,5,10,100,1000]:
    t([random.randint(1,100) for _ in range(n)],[random.randint(1,10) for _ in range(n)])
t([random.randint(1,10**9) for _ in range(14000)],[random.randint(1,10**9) for _ in range(14000)])
t([random.randint(1,10**9) for _ in range(25000)],[random.randint(1,10) for _ in range(25000)])
t([random.randint(1,10**9) for _ in range(25000)],[1]*25000)
t([1]*15000+[10**9]*15000,[random.randint(1,9) for _ in range(30000)])
print(json.dumps(T))
