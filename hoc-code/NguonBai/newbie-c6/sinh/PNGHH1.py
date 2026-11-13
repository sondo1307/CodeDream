import sys,random
i=int(sys.argv[1]); random.seed(365000+i)
def sh(t): t=list(t); random.shuffle(t); return t
cases=[]
x=random.randint(1,10**6); y=random.randint(1,min(2*x-1,10**6))
cases=[((1,1,1),(1,1,1)),((10**6,)*3,(10**6,)*3),((5,5,8),(8,5,5)),((5,5,8),(5,5,9)),((3,4,5),(3,4,5)),((4,4,4),(4,4,7)),((6,6,1),(1,6,6)),
       ((10**6,10**6,1999999),(1999999,10**6,10**6)),((10**6,10**6,1),(10**6,1,10**6)),((7,7,7),(7,7,6)),((2,3,3),(3,2,3)),((x,x,y),(y,x,x))]
if i<len(cases): a,b=cases[i]; a=sh(a); b=sh(b)
else:
    x=random.randint(1,10**6); y=random.randint(1,min(2*x-1,10**6)); a=sh((x,x,y)); b=sh((x,x,y))
print(*a,*b)
