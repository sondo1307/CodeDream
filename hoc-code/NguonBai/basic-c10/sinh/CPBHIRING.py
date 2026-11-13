import random,json
R=random.Random(258);T=[]
def t(H,S,D,a): T.append('%d\n%d %d %d\n%s\n'%(len(a),H,S,D,' '.join(map(str,a))))
t(1,1,1,[1]);t(10**6,10**6,10**6,[10**6]);t(5,1,5,[3,1,3,1,3]);t(1,10,1,[3,1,3,1,3]);t(3,3,3,[4,4,4,4,4,4])
t(2,7,3,list(range(1,11)));t(4,2,6,list(range(10,0,-1)))
for n,hi in ((6,5),(12,10),(40,100)):
    t(R.randint(1,20),R.randint(1,20),R.randint(1,20),[R.randint(1,hi) for _ in range(n)])
t(R.randint(1,10**6),R.randint(1,10**6),R.randint(1,10**6),[R.randint(1,10**6) for _ in range(2000)])
t(500000,1000,500000,[R.randint(1,10**6) for _ in range(35000)])
t(10**6,1,10**6,[R.randint(1,10**6) for _ in range(35000)])
t(1,10**6,1,[R.randint(1,10**6) for _ in range(35000)])
t(10**6,10**6,10**6,[10**6]*35000)
print(json.dumps(T))
