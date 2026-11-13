import random,json
random.seed(188);T=[]
def t(a,A,cf,cm,m): T.append('%d %d %d %d %d\n%s\n'%(len(a),A,cf,cm,m,' '.join(map(str,a))))
t([1],1,0,0,0);t([1],10**9,1000,1000,10**15);t([1],5,10,1,3);t([5,5,5],5,7,3,0);t([1,2,3],5,0,1000,4);t([1,2,3],5,1000,0,4)
for n,A in [(5,10),(8,20),(10,100),(50,1000)]:
    t([random.randint(1,A) for _ in range(n)],A,random.randint(0,1000),random.randint(0,1000),random.randint(0,n*A//2))
N=26000
t([random.randint(1,10**9) for _ in range(N)],10**9,random.randint(0,1000),random.randint(0,1000),random.randint(0,10**14))
t([1]*10**5,10**9,1000,1,10**15)
t([random.randint(1,10**9) for _ in range(N)],10**9,1000,1000,random.randint(0,10**12))
t([random.randint(1,1000) for _ in range(60000)],1000,1,1000,random.randint(0,5*10**7))
t([random.randint(1,10**9) for _ in range(N)],10**9,0,0,10**15)
print(json.dumps(T))
