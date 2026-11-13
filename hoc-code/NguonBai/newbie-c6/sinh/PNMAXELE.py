import sys,random
i=int(sys.argv[1]); random.seed(369000+i)
if i==0: m,n,V=1,1,5
elif i==1: m,n,V=1,10,3
elif i==2: m,n,V=10,1,3
elif i==3: m,n,V=5,5,0
elif i==4: m,n,V=4,6,-1
elif i==13: m,n,V=1000,25,10
elif i==14: m,n,V=150,180,10**9
else: m=random.randint(1,40); n=random.randint(1,40); V=random.choice([1,5,100,10**9])
out=[f"{m} {n}"]
for r in range(m):
    if V==0: row=[7]*n
    elif V==-1: row=[(r*n+c)*(10**8) - 10**9 for c in range(n)]; row=[max(-10**9,min(10**9,x)) for x in row]
    else: row=[random.randint(-V,V) for _ in range(n)]
    out.append(" ".join(map(str,row)))
print("\n".join(out))
