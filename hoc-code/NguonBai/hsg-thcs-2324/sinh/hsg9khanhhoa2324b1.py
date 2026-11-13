import sys,random
i=int(sys.argv[1]);random.seed(19000+i)
E=10**18
fix=[(1,1,1),(1,1,2),(3,10,5),(6,9,5),(1,E,1),(1,E,E),(E,E,7),(1,10**6,3),(5,5,5),(10**6,10**6,10**6+1)]
if i<len(fix): a,b,k=fix[i]
elif i<12:
    a=random.randint(1,10**6);b=random.randint(a,10**6);k=random.randint(1,1000)
else:
    a=random.randint(1,E);b=random.randint(a,E);k=random.randint(1,10**random.randint(1,18))
print(a,b,k)
