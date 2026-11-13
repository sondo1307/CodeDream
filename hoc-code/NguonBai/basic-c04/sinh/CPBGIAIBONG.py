import random,json
random.seed(100);T=[]
def t(n,a): T.append('%d %d\n%s\n'%(len(a),n,' '.join(map(str,a))))
t(1,[1]);t(1,[10**6]);t(10**6,[10**6]);t(3,[0,0,3]);t(5,[2,2,2]);t(4,[1,2,4])
for _ in range(5):
    m=random.randint(1,10); a=[random.randint(0,10) for _ in range(m)]
    if sum(a)==0: a[0]=1
    t(random.randint(1,sum(a)),a)
a=[random.randint(0,10**6) for _ in range(35000)]; t(10**6,a)
a=[10**6]*35000; t(10**6,a)
a=[random.randint(0,30) for _ in range(100000)]; t(min(10**6,sum(a)),a)
a=[random.randint(0,10**6) for _ in range(35000)]; t(1,a)
print(json.dumps(T))
