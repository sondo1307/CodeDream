import sys,random
i=int(sys.argv[1]);random.seed(17000+i)
pr=[p for p in range(3,1001) if all(p%d for d in range(2,int(p**.5)+1))]
fix=[(3,1),(3,2),(7,20),(997,1000),(3,1000),(997,996),(5,10**6),(997,10**6),(3,10**9),(997,10**9),(991,999999999)]
if i<len(fix): m,n=fix[i]
else:
    m=random.choice(pr); n=random.randint(1,1000) if i<13 else random.randint(1001,10**9)
print(m);print(n)
