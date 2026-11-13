import random,json,sys
sys.setrecursionlimit(10000)
random.seed(248)
def prep(X,Y,P):
    def below(x,h):
        bj=-1;bh=0
        for j,(a,b,hh) in enumerate(P):
            if hh<h and a<=x<=b and hh>bh: bj=j;bh=hh
        return bj
    nx={(j,s):below(P[j][s],P[j][2]) for j in range(len(P)) for s in (0,1)}
    return nx,below(X,Y)
def solve_all(X,Y,M,P,nx,st):
    INF=float('inf');order=sorted(range(len(P)),key=lambda i:P[i][2]);f={}
    def fromp(x,h,j):
        if j<0: return (0,1) if h<=M else (INF,0)
        a,b,hh=P[j]
        if h-hh>M: return (INF,0)
        r=[(x-a+f[(j,0)][0],f[(j,0)][1]),(b-x+f[(j,1)][0],f[(j,1)][1])]
        m=min(r[0][0],r[1][0]);return (m,sum(k for c,k in r if c==m) if m<INF else 0)
    for i in order:
        for s in (0,1): f[(i,s)]=fromp(P[i][s],P[i][2],nx[(i,s)])
    c,k=fromp(X,Y,st);return Y+c,k
def gen(n,W,H,X=None,Y=None,slack=0.3):
    while True:
        P=[];tries=0
        while len(P)<n and tries<n*50:
            tries+=1
            h=random.randint(1,H);a=random.randint(-W,W-1);b=random.randint(a+1,min(W,a+random.randint(1,max(2,W//3))))
            if any(hh==h and not(b<aa or a>bb) for aa,bb,hh in P): continue
            P.append((a,b,h))
        x=random.randint(-W,W) if X is None else X
        y=min(20000,H+random.randint(1,max(1,H//4))) if Y is None else Y
        if any(hh==y and aa<=x<=bb for aa,bb,hh in P): continue
        nx,st=prep(x,y,P)
        lo,hi=1,y
        while lo<hi:
            m=(lo+hi)//2
            if solve_all(x,y,m,P,nx,st)[0]<float('inf'): hi=m
            else: lo=m+1
        M=lo+random.randint(0,int(lo*slack))
        c,k=solve_all(x,y,M,P,nx,st)
        if k==1: return '%d %d %d %d\n'%(len(P),x,y,M)+''.join('%d %d %d\n'%p for p in P)
T=[]
T.append('3 8 17 20\n0 10 8\n0 10 13\n4 14 3\n')
T.append('1 0 5 10\n-3 4 2\n')
T.append('1 100 50 100\n-3 4 2\n')
T.append('2 0 20000 20000\n-20000 1 1\n-5 20000 19999\n')
T.append(gen(4,10,10))
T.append(gen(5,10,20))
T.append(gen(8,20,30,slack=0))
T.append(gen(10,30,40,slack=1))
T.append(gen(20,50,60))
T.append(gen(50,200,300,slack=0))
T.append(gen(100,1000,1000))
T.append(gen(300,5000,5000))
T.append(gen(1000,20000,19000))
T.append(gen(1000,20000,19000,slack=0))
T.append(gen(1000,3000,19000,slack=2))
print(json.dumps(T))
