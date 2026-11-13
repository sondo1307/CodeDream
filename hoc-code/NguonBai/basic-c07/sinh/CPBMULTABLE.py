import random,json
random.seed(179);T=[]
def t(m,n,k): T.append('%d %d %d\n'%(m,n,k))
t(1,1,1);t(5,1,3);t(3,3,9);t(3,3,5);t(10,10,50);t(7,13,1);t(7,13,91)
for _ in range(4):
    m=random.randint(1,1000);n=random.randint(1,1000);t(m,n,random.randint(1,m*n))
N=5*10**5
t(N,N,N*N);t(N,N,random.randint(1,N*N));t(N,3,random.randint(1,3*N));t(123456,N,random.randint(1,123456*N))
print(json.dumps(T))
