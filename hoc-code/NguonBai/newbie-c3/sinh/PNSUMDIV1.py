import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[1,2,1000000,999983,720720,28,496,999999,65536,810000]
print(fix[i] if i<len(fix) else r.randint(1,1000000))
