import random,json
random.seed(122);T=[]
def t(k,a):T.append('%d %d\n%s\n'%(len(a),k,' '.join(map(str,a))))
R=random.randint;M=10**9
t(0,[0,0]);t(5,[2,3]);t(-1,[-1,1,-1,1]);t(0,[1,-1,1,-1,1,-1]);t(10**18,[M,M]);t(2*M,[M,M,M]);t(-3*M,[-M,-M,-M,-M])
t(3,[R(-3,3) for _ in range(20)]);t(0,[R(-2,2) for _ in range(100)]);t(7,[R(0,5) for _ in range(500)])
t(0,[0]*10000)
t(10,[R(-10,10) for _ in range(10000)])
t(R(-M,M),[R(-M,M) for _ in range(10000)])
a=[R(-M,M) for _ in range(10000)];t(sum(a[100:900]),a)
t(-(10**18),[R(-M,M) for _ in range(10000)])
print(json.dumps(T))
