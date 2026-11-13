import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[1,2,100000,65536,99999]
print(fix[i] if i<len(fix) else r.randint(1,1000 if i<12 else 100000))
