import sys,random
i=int(sys.argv[1]); random.seed(367000+i)
cases=[(1,1,1,1),(1,2,1,1),(2,1,1,2),(3,2,3,1),(1,3,2,3),(10**6,10**6,10**6,10**6),(10**6,500000,500000,10**6),(5,7,3,4),(1,2,3,4),(7,3,3,4),(4,3,7,4),(2,6,6,4),(999999,10**6,10**6,1)]
if i<len(cases): print(*cases[i])
else:
    w=random.randint(2,10**6); h1=random.randint(1,w-1); h2=random.randint(1,10**6)
    if i==13: h2=w-h1
    r1=[w,h1]; r2=[w,h2]; random.shuffle(r1); random.shuffle(r2); print(*r1,*r2)
