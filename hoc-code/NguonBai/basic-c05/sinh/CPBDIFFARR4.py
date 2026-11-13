import random,json
random.seed(130);T=[]
R=random.randint;M=10**9
def t(n,q,xl=-M,xh=M):
    A=['%d %d %d'%(R(1,n),R(1,3),R(xl,xh)) for _ in range(q)]
    T.append('%d %d\n%s\n'%(n,q,'\n'.join(A)))
T.append('1 1\n1 1 5\n');T.append('1 2\n1 2 5\n1 3 -5\n');T.append('3 3\n1 1 1\n1 2 10\n1 3 100\n');T.append('6 2\n4 3 7\n5 2 -1\n')
t(10,10,-10,10);t(20,30);t(100,100);t(1000,1000)
t(50000,12000);t(12000,14000,M,M);t(12000,14000,-M,-M);t(140000,1);t(1,14000);t(7,8);t(30000,12000)
print(json.dumps(T))
