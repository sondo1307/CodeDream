import random,json
random.seed(151);T=[]
G=10**9
def t(a,b): T.append('%d\n%s\n%s\n'%(len(a),' '.join(map(str,a)),' '.join(map(str,b))))
t([1,1],[1,1]);t([2,1],[1,1]);t([1,1],[2,2]);t([5,5,5],[1,1,1]);t([G,1],[1,G]);t([G,G],[1,G]);t([3,1,4,1,5],[3,1,4,1,5])
for _ in range(5):
    n=random.randint(2,30);t([random.randint(1,10) for _ in range(n)],[random.randint(1,10) for _ in range(n)])
n=14000;t([random.randint(1,G) for _ in range(n)],[random.randint(1,G) for _ in range(n)])
t([G]*20000,[1]*20000)
n=50000;t([random.randint(1,100) for _ in range(n)],[random.randint(1,100) for _ in range(n)])
print(json.dumps(T))
