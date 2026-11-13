import random,json
R=random.Random(266);T=[]
def t(a,k): T.append('%d %d\n%s\n'%(len(a),k,' '.join(map(str,a))))
t([1,2],0);t([0,10**9],10**9);t([4,4,4,4,4],0);t(list(range(10)),0);t(list(range(10)),3);t([0,10**9,0,10**9,0],5)
for n,hi in ((8,6),(15,10),(40,50),(300,10**9)):
    t([R.randint(0,hi) for _ in range(n)],R.randint(0,hi//2))
t([R.randint(0,10**9) for _ in range(25000)],10**8)
t([R.randint(0,1000) for _ in range(50000)],100)
t([i//5 for i in range(50000)],0)
t([R.randint(0,10**9) for _ in range(25000)],10**9)
t([abs(i%400-200) for i in range(60000)],30)
print(json.dumps(T))
