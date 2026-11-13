import random,json
R=random.Random(259);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([1]);t([10**9]);t([10**9]*5);t([1]*7);t(list(range(1,11)));t(list(range(10,0,-1)));t([3,3,3,9,9,9,9,1,2])
for n,hi in ((8,6),(20,15),(60,40),(300,200)):
    t([R.randint(1,hi) for _ in range(n)])
t([R.randint(1,10**9) for _ in range(25000)])
t([R.randint(1,30000) for _ in range(40000)])
t([10**9]*25000)
t([i+1 for i in range(40000)])
print(json.dumps(T))
