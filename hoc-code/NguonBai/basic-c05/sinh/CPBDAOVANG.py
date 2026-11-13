import random,json
random.seed(118);T=[]
def t(m,n,p,q):
    g=[[1 if random.random()<p else 0 for _ in range(n)] for _ in range(m)]
    Q=[]
    for _ in range(q):
        x1=random.randint(1,m);x2=random.randint(x1,m);y1=random.randint(1,n);y2=random.randint(y1,n);Q.append((x1,x2,y1,y2))
    if q>=2:Q[0]=(1,m,1,n);Q[1]=(m,m,n,n)
    T.append('%d %d\n%s\n%d\n%s\n'%(m,n,'\n'.join(' '.join(map(str,r)) for r in g),len(Q),'\n'.join('%d %d %d %d'%x for x in Q)))
t(1,1,1,1);t(1,1,0,1);t(1,5,.5,4);t(5,1,.5,4);t(3,3,1,5);t(3,3,0,5);t(4,6,.5,10);t(6,4,.3,10)
t(10,10,.5,20);t(20,30,.5,50);t(50,50,.2,200);t(100,80,.7,1000);t(200,250,.5,3000);t(250,200,.5,5000);t(30,30,.5,15000)
print(json.dumps(T))
