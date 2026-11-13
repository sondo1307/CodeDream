import random,json
R=random.Random(268);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([1]);t([40,40]);t([1,10**6]);t([3,3,3,3,3]);t(list(range(1,11)));t(list(range(10,0,-1)))
for n,hi in ((8,5),(15,10),(40,100),(300,10**6)):
    t([R.randint(1,hi) for _ in range(n)])
t([R.randint(1,10**6) for _ in range(35000)])
t([R.randint(1,9) for _ in range(140000)])
t([10**6]*35000)
t([R.randint(1,10**6) for _ in range(30000)]+list(range(1,5001)))
t([1 if i%2 else 10**6 for i in range(35000)])
print(json.dumps(T))
