import random,json
random.seed(182);T=[]
def t(a,S): T.append('%d %d\n%s\n'%(len(a),S,' '.join(map(str,a))))
t([1],1);t([1],2);t([100000],10**9);t([1,1,1],1);t([1,1,1],12);t([5,4,3,2,1],30)
for n in [5,10,50,1000]:
    a=[random.randint(1,100) for _ in range(n)];t(a,random.randint(1,sum(a)+n*n*n))
t([random.randint(1,10**5) for _ in range(45000)],10**9)
t([1]*10**5,10**9);t([10**5]*45000,10**9)
t([random.randint(1,10**5) for _ in range(45000)],random.randint(1,10**7))
t([random.randint(1,10**5) for _ in range(45000)],1)
print(json.dumps(T))
