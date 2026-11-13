import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[1,2,100,99,3]
print(fix[i] if i<len(fix) else r.randint(1,100))
