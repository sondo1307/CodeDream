import random,json
R=random.Random(255);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([7]);t([5,5,5,5,5]);t(list(range(1,11)));t(list(range(12,0,-1)));t([10**9,1,10**9,1,10**9])
t([-3,5,-3,0,-10**9,10**9,2,-1])
for n in (8,15,30,60):
    t([R.randint(1,6) for _ in range(n)])
t([R.randint(1,10**9) for _ in range(200)])
t([R.randint(-10**9,10**9) for _ in range(1000)])
t([R.randint(1,10**9) for _ in range(25000)])
t([R.randint(1,100) for _ in range(60000)])
t([i//3+R.randint(0,2) for i in range(40000)])
print(json.dumps(T))
