import random,json
random.seed(319);T=[]
def gen(cases): 
    s=f"{len(cases)}\n"
    for a,b in cases: s+=f"{len(a)} {len(b)}\n"+" ".join(map(str,a))+"\n"+" ".join(map(str,b))+"\n"
    T.append(s)
def shuf_eq(n,hi):
    a=[random.randint(1,hi) for _ in range(n)]
    # build b with same product by refactoring
    from math import prod
    fs=[]
    for x in a:
        d=2
        while d*d<=x:
            while x%d==0: fs.append(d);x//=d
            d+=1
        if x>1: fs.append(x)
    random.shuffle(fs);b=[]
    while fs:
        k=random.randint(1,3);v=1
        for f in fs[:k]: v*=f
        if v>=10**7: v=fs[0];k=1
        b.append(v);fs=fs[k:]
    if not b: b=[1]
    b=b[:100] if len(b)<=100 else None
    return a,b
gen([([1],[1])]);gen([([1],[2]),([6],[2,3]),([7],[7,1,1])])
for hi,nm,trials in [(100,10,6),(100,10,6),(10**7-1,50,6),(10**7-1,50,6),(10**7-1,100,6)]:
    cs=[]
    for _ in range(trials):
        a,b=shuf_eq(random.randint(1,nm),hi)
        if b is None or len(b)>100: a,b=[2,3],[6]
        if random.random()<0.4:
            b=list(b);i=random.randrange(len(b));b[i]=b[i]+1 if b[i]+1<10**7 else b[i]-1
        cs.append((a,b))
    gen(cs)
gen([([9999991]*100,[9999991]*100),([9999991]*100,[9999991]*99+[9999990])])
gen([([2]*100,[1024]*10+[1]*90),([2]*100,[1024]*10+[2])])
gen([([10**7-1]*100,[10**7-1]*100)]*10)
gen([([random.randint(1,100) for _ in range(10)],[random.randint(1,100) for _ in range(10)]) for _ in range(10)])
gen([([1]*100,[1]*100),([1]*50,[1,1,2])])
gen([([6,10,15],[30,30]),([4,9],[6,6]),([12],[2,2,3])])
gen([([3,3,3],[9,3]),([5,4,2],[2,3,5])])
gen([([2,5],[10]),([2,5],[11]),([7,1],[1,7])])
print(json.dumps(T))
