import random,json
random.seed(170);T=[]
def t(a,k): T.append('%d %d\n%s\n%s\n'%(len(a),len(k),' '.join(map(str,a)),' '.join(map(str,k))))
t([1],[1]);t([1],[2]);t([1,2,1],[2,1]);t([2,2,1,1],[1,2]);t([1,1,1],[3])
for _ in range(5):
    n=random.randint(6,25);m=random.randint(2,min(n,4));a=[random.randint(1,m) for _ in range(n)]
    t(a,[random.randint(1,2) for _ in range(m)])
n=100000;m=100;a=[random.randint(1,m) for _ in range(n)];t(a,[random.randint(1,20) for _ in range(m)])
m=22000;t(random.sample(range(1,m+1),m),[1]*m)
n=75000;m=1000;a=[random.randint(1,m) for _ in range(n)];t(a,[random.randint(1,2) for _ in range(m)])
n=150000;m=5;a=[random.randint(1,m) for _ in range(n)];t(a,[29000]*m)
n=50000;m=15000;a=[random.randint(1,m) for _ in range(n)];k=[1]*m;k[0]=20;t(a,k)
print(json.dumps(T))
