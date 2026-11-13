import random,json
random.seed(134);T=[]
R=random.randint;M=10**5
def both(h):
    n=len(h);m=max(h)+2
    # A: half-integer heights; B: integer heights counted per visit
    D=[0]*(m+1)
    for i in range(n-1):
        a,b=sorted((h[i],h[i+1]));D[a]+=1;D[b]-=1
    s=0;A=0
    for v in range(m):s+=D[v];A=max(A,s)
    E=[0]*(m+2)
    for i in range(n-1):
        a,b=h[i],h[i+1]
        lo,hi=(a+1,b) if a<b else (b,a-1)
        if i==0:lo,hi=min(a,b),max(a,b)
        E[lo]+=1;E[hi+1]-=1
    s=0;B=0
    for v in range(m+1):s+=E[v];B=max(B,s)
    return A,B
def t(h):
    A,B=both(h)
    if A!=B:return False
    T.append('%d\n%s\n'%(len(h),' '.join(map(str,h))));return True
def gen(n,lo,hi):
    while True:
        h=[R(lo,hi)]
        while len(h)<n:
            x=R(lo,hi)
            if x!=h[-1]:h.append(x)
        if t(h):return
t([1,2]);t([M,1]);t([1,M,1,M]);t([5,3,5,3,5,3]);t([1,3,2,4,3,5])
gen(5,1,5);gen(10,1,10);gen(100,1,50);gen(1000,1,1000);gen(1000,1,3)
gen(30000,1,M);gen(30000,1,1000);gen(30000,1,20);gen(30000,99990,M)
h=[1 if i%2==0 else M for i in range(30000)];t(h) or t(h[:-1])
print(json.dumps(T))
