import random,json
random.seed(131);T=[]
R=random.randint;M=10**9
def t(n,q,xl=-M,xh=M):
    A=[]
    for _ in range(q):
        l=R(1,n);r=R(l,n);A.append('%d %d %d %d'%(l,r,R(1,3),R(xl,xh)))
    T.append('%d %d\n%s\n'%(n,q,'\n'.join(A)))
T.append('1 1\n1 1 1 5\n');T.append('1 2\n1 1 2 5\n1 1 3 -5\n');T.append('3 3\n1 3 1 1\n1 3 2 10\n1 3 3 100\n');T.append('6 3\n4 5 3 7\n5 5 2 -1\n1 1 2 9\n')
t(10,10,-10,10);t(20,30);t(100,100);t(1000,1000)
t(50000,10000);t(11000,11000,M,M);t(11000,11000,-M,-M);t(200000,1);t(1,11000);t(7,8);t(30000,10000)
print(json.dumps(T))
