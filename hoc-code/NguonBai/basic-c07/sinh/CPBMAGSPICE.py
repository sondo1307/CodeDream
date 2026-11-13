import random,json
random.seed(175);T=[]
def t(a,b,k): T.append('%d %d\n%s\n%s\n'%(len(a),k,' '.join(map(str,a)),' '.join(map(str,b))))
t([1],[1],0);t([10**9],[1],0);t([10**9],[1],10**9);t([1],[10**9],10**9);t([5,5],[5,5],0);t([2,3],[1,1],10)
for n in [3,5,10,50,1000]:
    a=[random.randint(1,10) for _ in range(n)];b=[random.randint(1,100) for _ in range(n)];t(a,b,random.randint(0,100))
t([random.randint(1,10**9) for _ in range(12000)],[random.randint(1,10**9) for _ in range(12000)],10**9)
t([1]*22000,[10**9]*22000,10**9)
t([random.randint(1,1000) for _ in range(25000)],[random.randint(1,10**6) for _ in range(25000)],random.randint(0,10**9))
t([10**9]*13000,[10**9]*13000,10**9)
print(json.dumps(T))
