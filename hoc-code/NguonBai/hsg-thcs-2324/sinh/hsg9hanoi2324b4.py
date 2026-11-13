import random,json
random.seed(314);T=[]
def t(A,k,qs): T.append(f"{len(A)} {len(A[0])} {len(qs)} {k}\n"+"".join(" ".join(map(str,r))+"\n" for r in A)+"".join(f"{x}\n" for x in qs))
def R(n,m,hi): return [[random.randint(1,hi) for _ in range(m)] for _ in range(n)]
t([[5]],1,[0]);t([[5]],3,[0,1,2]);t([[1,2,3,4,5,6]],2,[0,1])
t(R(1,50,20),5,[random.randint(0,4) for _ in range(10)])
t(R(2,30,20),4,[random.randint(0,3) for _ in range(20)])
t([[7]*10 for _ in range(10)],7,[0,1,6])
t(R(8,8,10**9),10**6,[random.randint(0,10**6-1) for _ in range(5)]+[R(1,1,1)[0][0]])
A=R(20,20,30);t(A,6,list(range(6)))
A=R(50,40,1000);t(A,10,[random.randint(0,9) for _ in range(50)])
A=R(150,150,10**9);t(A,300,[random.randint(0,299) for _ in range(300)])
A=R(1,1000,10**9);t(A,1000,[random.randint(0,999) for _ in range(1000)])
A=R(2,1000,10**9);t(A,3,[random.randint(0,2) for _ in range(1000)])
A=R(150,150,10**9);k=10**6;t(A,k,[A[random.randrange(150)][random.randrange(150)]%k for _ in range(1000)]+[random.randint(0,k-1) for _ in range(1000)])
A=R(100,100,4);t(A,2,[0,1]*500)
A=R(300,300,9);t(A,500,[random.randint(0,9) for _ in range(20000)])
print(json.dumps(T))
