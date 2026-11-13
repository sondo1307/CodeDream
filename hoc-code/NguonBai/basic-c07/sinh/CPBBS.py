import random,json
random.seed(148);T=[]
M=10**9-1
def t(x,a): T.append('%d %d\n%s\n'%(len(a),x,' '.join(map(str,a))))
t(5,[1,2]);t(3,[1,2]);t(-5,[-5,7,7]);t(0,[0,0,0,0]);t(M,[-M,M]);t(10**9,[M,-M,1]);t(-10**9,[-M,5])
t(7,[1,2,3,4,5,6,7]);t(8,[1,2,3,4,5,6,7])
for _ in range(4):
    n=random.randint(3,30);a=[random.randint(-20,20) for _ in range(n)];t(random.randint(-20,20),a)
a=[random.randint(-M,M) for _ in range(28000)];t(a[random.randint(0,27999)],a)
t(123456789,[random.randint(-M,M) for _ in range(28000)])
print(json.dumps(T))
