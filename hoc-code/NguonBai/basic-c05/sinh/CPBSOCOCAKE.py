import random,json
random.seed(119);T=[]
def opts(g):
    n=len(g);P=[[0]*(n+1) for _ in range(n+1)]
    for i in range(1,n+1):
        s=0
        for j in range(1,n+1):s+=g[i-1][j-1]=='#';P[i][j]=P[i-1][j]+s
    tot=P[n][n];best=-1;c=0
    for u in range(1,n):
        for v in range(1,n):
            a=P[u][v];b=P[u][n]-a;cc=P[n][v]-a;e=tot-a-b-cc;m=min(a,b,cc,e)
            if m>best:best=m;c=1
            elif m==best:c+=1
    return c
def t(g):
    if opts(g)!=1:return False
    T.append('%d\n%s\n'%(len(g),'\n'.join(g)));return True
def gen(n,p,other='.'):
    while True:
        g=[''.join('#' if random.random()<p else random.choice(other) for _ in range(n)) for _ in range(n)]
        if t(g):return
t(['#.','.#'])
t(['##','##']);t(['#.','..']);t(['###','###','###'])
gen(3,.5);gen(4,.5);gen(5,.4,'.ab');gen(8,.3);gen(10,.5);gen(15,.2,'.*o')
gen(30,.5);gen(60,.4);gen(120,.5);gen(200,.3);gen(250,.5)
gen(250,.05)
print(json.dumps(T))
