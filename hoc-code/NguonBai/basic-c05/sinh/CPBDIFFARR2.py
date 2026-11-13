import random,json
random.seed(128);T=[]
R=random.randint
def t(n,m,b=None):
    a=[R(1,10**6) for _ in range(n)];b=b or [R(1,n) for _ in range(m)]
    T.append('%d %d\n%s\n%s\n'%(n,len(b),' '.join(map(str,a)),'\n'.join(map(str,b))))
t(1,1);t(1,5);t(2,1);t(3,3,[1,2,3]);t(5,4,[2,2,2,2]);t(10,20);t(100,50);t(1000,1000)
t(20000,1);t(1,20000);t(20000,20000);t(20000,30000,[1]*30000);t(20000,25000);t(5,30000);t(30000,5)
print(json.dumps(T))
