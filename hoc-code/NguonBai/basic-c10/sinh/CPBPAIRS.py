import random,json
R=random.Random(257);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([5]);t([3,3]);t([2,2,2,2,2]);t(list(range(1,13)));t(list(range(12,0,-1)));t([5,1,5,1,5,2,2,5])
for n,hi in ((8,3),(15,5),(30,10),(100,20)):
    t([R.randint(1,hi) for _ in range(n)])
t([R.randint(1,10**6) for _ in range(1000)])
t([R.randint(1,10**6) for _ in range(35000)])
t([R.randint(1,5) for _ in range(140000)])
t([7]*140000)
t([abs(i%2000-1000)+1 for i in range(50000)])
print(json.dumps(T))
