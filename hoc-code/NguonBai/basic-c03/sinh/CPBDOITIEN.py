import random,json
random.seed(63);T=[]
def t(s,a): T.append('%d %d\n%s\n'%(len(a),s,' '.join(map(str,a))))
t(1,[1]);t(10**9,[1]);t(10**9,[100,1]);t(99,[1,100]);t(7,[1,5,2,10]);t(1000,[1,2,5,10,20,50,100]);t(37,[3,3,1,7])
for _ in range(6):
    n=random.randint(2,10); a=[random.randint(1,100) for _ in range(n-1)]+[1]; random.shuffle(a); t(random.randint(1,10**4),a)
a=[1]+random.sample(range(2,101),99); random.shuffle(a); t(10**9,a)
a=[random.randint(1,100) for _ in range(99)]+[1]; random.shuffle(a); t(random.randint(1,10**9),a)
print(json.dumps(T))
