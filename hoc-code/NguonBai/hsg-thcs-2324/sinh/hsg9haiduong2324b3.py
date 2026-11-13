import sys,random
i=int(sys.argv[1]);random.seed(16000+i)
fix=[1,2,3,4,1000,997,1000000000,999999937,999999938,370261,1001]
print(fix[i] if i<len(fix) else (random.randint(1,1000) if i<13 else random.randint(1001,10**9)))
