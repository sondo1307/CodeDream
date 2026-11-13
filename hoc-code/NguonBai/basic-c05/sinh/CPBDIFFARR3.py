import random,json
random.seed(129);T=[]
R=random.randint;M=10**9
def t(n,q1,q2,xl=-M,xh=M):
    A=[];B=[]
    for _ in range(q1):
        l=R(1,n);r=R(l,n);A.append('%d %d %d %d'%(R(1,2),l,r,R(xl,xh)))
    for _ in range(q2):
        l=R(1,n);r=R(l,n);B.append('%d %d'%(l,r))
    if q2:B[0]='1 %d'%n
    T.append('%d %d %d\n%s\n'%(n,q1,q2,'\n'.join(A+B)))
T.append('1 1 1\n1 1 1 5\n1 1\n');T.append('1 1 1\n2 1 1 5\n1 1\n');T.append('2 2 3\n1 1 1 7\n2 2 2 7\n1 1\n2 2\n1 2\n')
t(5,3,4,-5,5);t(10,10,10);t(37,20,20,-10,10);t(100,100,100);t(1000,500,500)
t(100000,6000,6000);t(20000,7000,7000);t(3,10000,10000);t(50000,7000,7000,M,M);t(50000,7000,7000,-M,-M);t(9,5,5);t(2,4,4)
print(json.dumps(T))
