import random,json
random.seed(184);T=[]
def case(n,PM,kmax):
    p=[100*random.randint(1,PM) for _ in range(n)]
    x=random.randint(1,99);y=random.randint(1,100-x)
    if random.random()<0.5: x,y=y,x
    a=random.randint(1,n);b=random.randint(1,n)
    q=sorted(p,reverse=True);xx,aa,yy,bb=(x,a,y,b) if x>=y else (y,b,x,a)
    from math import gcd
    l=a*b//gcd(a,b);c=n//l;c1=n//aa-c;c2=n//bb-c
    ach=(sum(q[:c])*(x+y)+sum(q[c:c+c1])*xx+sum(q[c+c1:c+c1+c2])*yy)//100
    k=random.randint(1,min(10**14,max(1,ach*(10+kmax)//10)))
    return (p,x,a,y,b,k)
def t(cases): T.append('%d\n'%len(cases)+''.join('%d\n%s\n%d %d\n%d %d\n%d\n'%(len(p),' '.join(map(str,p)),x,a,y,b,k) for p,x,a,y,b,k in cases))
t([([100],1,1,1,1,1)]);t([([100],50,1,50,1,100)]);t([([100],50,1,49,1,99)]);t([([10**9],99,1,1,1,10**14)])
t([([100]*5,10,2,20,3,1)])
for _ in range(4): t([case(random.randint(1,10),10,1) for _ in range(20)])
t([case(random.randint(1,50),10**7,1) for _ in range(100)])
t([case(27000,10**7,1)])
t([case(250,10**7,1) for _ in range(100)])
p=[10**9]*27000;t([(p,50,1,50,1,10**14)])
t([([100*random.randint(1,10**7) for _ in range(20000)],1,20000,1,19999,10**14),([100]*30000,30,2,40,3,12345)])
t([case(random.randint(1,30),100,2) for _ in range(100)])
print(json.dumps(T))
