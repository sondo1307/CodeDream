import random,json
R=random.Random(261);T=[]
def t(h,qs): T.append('%d %d\n%s\n%s\n'%(len(h),len(qs),' '.join(map(str,h)),'\n'.join(map(str,qs))))
def allq(n): return list(range(1,n+1))
t([5],[1]);t([3,3,3,3],allq(4));t(list(range(1,11)),allq(10));t(list(range(10,0,-1)),allq(10));t([1,10**9,1,10**9],[1,1,3,4])
for n,hi in ((8,5),(15,10),(40,100),(200,10**9)):
    h=[R.randint(1,hi) for _ in range(n)];t(h,[R.randint(1,n) for _ in range(n)])
h=[R.randint(1,10**9) for _ in range(15000)];t(h,[R.randint(1,15000) for _ in range(15000)])
h=list(range(1,25001));t(h,[R.randint(1,25000) for _ in range(20000)])
h=[R.randint(1,10**9) for _ in range(5000)];t(h,[R.randint(1,5000) for _ in range(30000)])
h=[(i%1000)+1 for i in range(30000)];t(h,[R.randint(1,30000) for _ in range(20000)])
t([7]*10**5,[1,10**5,50000])
h=[R.randint(1,10**9) for _ in range(2000)];t(h,[1]*5)
print(json.dumps(T))
