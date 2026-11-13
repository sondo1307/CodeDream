import sys,random
i=int(sys.argv[1]);random.seed(25000+i)
fix=[(88,858),(1,2),(1,1000),(858,858+1),(1,10**7),(1001,10**6),(10**6+1,10**7),(1,100),(9999999,10**7),(5000000,5000001)]
if i<len(fix): a,b=fix[i]
else:
    lo,hi=[(1,1000),(1000,10**6),(10**6,10**7)][i%3]
    a=random.randint(lo,hi-1);b=random.randint(a+1,hi)
print(a,b)
