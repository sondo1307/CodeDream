import random,json
random.seed(132);T=[]
R=random.randint
def t(n,q,s=None):
    s=s or ''.join(random.choice('01') for _ in range(n))
    Q=[]
    for _ in range(q):
        l=R(1,n);r=R(l,n);Q.append('%d %d'%(l,r))
    T.append('%s\n%d\n%s\n'%(s,q,'\n'.join(Q)))
t(1,1,'0');t(1,2,'1');t(1,3,'0');t(5,1,'00000');t(5,5,'11111');t(8,6);t(20,20);t(100,100);t(1000,1000)
t(100000,12000);t(100000,1,'0'*100000);t(50,20000);t(100000,12000,'1'*100000);t(2,20000);t(77777,10000)
print(json.dumps(T))
