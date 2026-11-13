import sys,random
i=int(sys.argv[1]); random.seed(366000+i)
def sh(t): t=list(t); random.shuffle(t); return t
def py():
    while True:
        m=random.randint(2,700); n=random.randint(1,m-1); k=random.randint(1,max(1,10**6//(m*m+n*n)))
        a,b,c=k*(m*m-n*n),k*2*m*n,k*(m*m+n*n)
        if c<=10**6: return (a,b,c)
cases=[((3,4,5),(3,4,5)),((5,12,13),(12,13,5)),((3,4,5),(6,8,10)),((1,1,1),(1,1,1)),((3,4,6),(3,4,6)),((600000,800000,10**6),(10**6,600000,800000)),((5,12,13),(5,12,14)),((2,3,4),(4,3,2)),((8,15,17),(17,8,15)),((20,21,29),(20,21,29))]
if i<len(cases): a,b=cases[i]
else:
    t=py(); a=t; b=t
    if i==14: b=(t[0],t[1],t[2]-1)
print(*sh(a),*sh(b))
