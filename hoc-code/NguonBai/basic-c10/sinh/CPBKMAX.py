import random,json
R=random.Random(256);T=[]
def uniq(a):
    n=len(a);L=[0]*n;Rr=[0]*n;st=[]
    for i in range(n):
        while st and a[st[-1]]>=a[i]: st.pop()
        L[i]=st[-1]+1 if st else 0;st.append(i)
    st=[]
    for i in range(n-1,-1,-1):
        while st and a[st[-1]]>=a[i]: st.pop()
        Rr[i]=st[-1]-1 if st else n-1;st.append(i)
    w=[a[i]*(Rr[i]-L[i]+1) for i in range(n)];m=max(w)
    return len({(L[i],Rr[i]) for i in range(n) if w[i]==m})==1
def t(a):
    assert uniq(a),a
    T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
def rnd(n,lo,hi):
    while True:
        a=[R.randint(lo,hi) for _ in range(n)]
        if uniq(a): return a
t([1]);t([10**9]);t([4,4,4,4]);t(list(range(1,10)));t(list(range(9,0,-1)));t([10**9]*3+[1]+[5])
for n,hi in ((6,5),(10,10),(20,30),(50,100),(300,10**6)):
    t(rnd(n,1,hi))
t(rnd(2000,1,10**9))
t(rnd(25000,1,10**9))
t([10**9]*25000)
t(rnd(60000,1,99))
print(json.dumps(T))
