import sys,random
i=int(sys.argv[1]);random.seed(24000+i)
fix=[3,4,5,6,1000,999,10**6,999999,2*10**9,2*10**9-1]
print(fix[i] if i<len(fix) else [random.randint(3,1000),random.randint(1000,10**6),random.randint(10**6,2*10**9)][i%3])
