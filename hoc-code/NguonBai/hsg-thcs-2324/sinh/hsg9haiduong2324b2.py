import sys,random
i=int(sys.argv[1]);random.seed(15000+i)
fix=[1,9,10,9999,1000000000,999999999,10000,193]
print(fix[i] if i<len(fix) else (random.randint(1,9999) if i<11 else random.randint(10000,10**9)))
