import random,json
random.seed(127);T=[]
R=random.randint
def t(n,q):
    Q=[]
    for _ in range(q):
        l=R(1,n);r=R(l,n);Q.append('%d %d %d %d'%(R(1,2),l,r,R(1,1000)))
    T.append('%d %d\n%s\n'%(n,q,'\n'.join(Q)))
T.append('1 1\n1 1 1 1000\n');T.append('1 1\n2 1 1 1000\n');T.append('3 2\n1 1 3 5\n2 1 3 5\n')
t(2,3);t(5,5);t(10,10);t(50,40);t(100,1000);t(1000,100)
t(100000,14000);t(1,20000);t(20000,15000)
Q='\n'.join('1 1 100000 1000' for _ in range(15000));T.append('100000 15000\n%s\n'%Q)
Q='\n'.join('2 1 %d 1000'%(R(1,5)) for _ in range(15000));T.append('5 15000\n%s\n'%Q)
t(7,1)
print(json.dumps(T))
