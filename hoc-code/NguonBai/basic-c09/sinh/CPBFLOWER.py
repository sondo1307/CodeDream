import random,json
random.seed(235);T=[]
def t(A): T.append('%d %d\n'%(len(A),len(A[0]))+''.join(' '.join(map(str,r))+'\n' for r in A))
R=lambda f,V,lo=-50,hi=50:[[random.randint(lo,hi) for _ in range(V)] for _ in range(f)]
t([[5]]);t([[-50]]);t(R(1,100));t(R(3,3));t([[0]*5 for _ in range(3)]);t(R(5,5,-50,-1));t([[50]*10 for _ in range(4)])
for _ in range(4):
    f=random.randint(2,15);t(R(f,random.randint(f,25)))
t(R(100,100));t(R(60,100));t(R(100,100,-50,-30));t(R(1,1))
print(json.dumps(T))
