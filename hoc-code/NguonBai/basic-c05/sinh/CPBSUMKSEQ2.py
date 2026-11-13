import random,json
random.seed(123);T=[]
def t(k,a):T.append('%d %d\n%s\n'%(len(a),k,' '.join(map(str,a))))
R=random.randint;M=10**9
t(1,[3,4]);t(2,[1,1]);t(-5,[3,1,2,7,4]);t(3,[0,0,0]);t(10**18,[M,-M,M]);t(-7,[R(-20,20) for _ in range(15)])
t(4,[R(-10,10) for _ in range(100)]);t(1000,[R(-M,M) for _ in range(1000)])
t(2,[R(-M,M) for _ in range(25000)])
t(1,[R(-M,M) for _ in range(25000)])
t(10**18,[R(-M,M) for _ in range(25000)])
t(-999983,[R(-M,M) for _ in range(25000)])
t(7,[R(0,6) for _ in range(100000)])
t(M,[M]*25000)
t(3,[-M]*25000)
print(json.dumps(T))
