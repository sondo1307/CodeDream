import sys,random
i=int(sys.argv[1]);random.seed(14000+i)
fix=[(1,2),(2,1),(1,1000),(1000,999),(999,1000),(10,5),(3,5)]
if i<len(fix): a,b=fix[i]
else:
    a=random.randint(1,1000);b=random.randint(1,1000)
    while b==a: b=random.randint(1,1000)
print(a);print(b)
