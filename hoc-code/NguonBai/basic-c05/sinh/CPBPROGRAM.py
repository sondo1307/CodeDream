import random,json
random.seed(135);T=[]
TT=8640000;R=random.randint
def merged(iv):
    U=[]
    for a,b in sorted(iv):
        if U and a<=U[-1][1]+1:U[-1][1]=max(U[-1][1],b)
        else:U.append([a,b])
    G=[];prev=-1
    for a,b in U:
        if a>prev+1:G.append((prev+1,a-1))
        prev=b
    if prev<TT:G.append((prev+1,TT))
    return U,G
def uniq(L):
    if not L:return False
    ls=sorted((x[1]-x[0] for x in L),reverse=True)
    return len(ls)==1 or ls[0]>ls[1]
def t(iv,mode=None):
    U,G=merged(iv)
    if not(uniq(U) and uniq(G)):return False
    c=random.random()
    u=random.choice(U);g=random.choice(G)
    if c<0.5:
        a=R(u[0],u[1]);b=R(a,u[1]);P=(a,b)
    else:
        a=R(0,TT);b=min(TT,a+R(0,500000));P=(a,b)
    if random.random()<0.5:
        a=R(g[0],g[1]);b=R(a,g[1]);S=(a,b)
    else:
        a=R(0,TT);b=min(TT,a+R(0,500000));S=(a,b)
    T.append('%d\n%s\n%d %d\n%d %d\n'%(len(iv),'\n'.join('%d %d'%x for x in iv),P[0],P[1],S[0],S[1]));return True
def gen(n,w):
    while True:
        iv=[]
        for _ in range(n):
            a=R(0,TT);b=min(TT,a+R(0,w));iv.append((a,b))
        if t(iv):return
random.seed(1350)
t([(0,0)]);t([(5,TT)]);t([(0,100),(101,200),(300,400)]);t([(0,TT-1)]);t([(10,20),(15,30),(31,31)])
gen(3,1000000);gen(10,500000);gen(20,100000);gen(50,200000);gen(100,50000);gen(200,30000);gen(200,1000);gen(200,8000);gen(150,100000);gen(200,2000000)
print(json.dumps(T))
