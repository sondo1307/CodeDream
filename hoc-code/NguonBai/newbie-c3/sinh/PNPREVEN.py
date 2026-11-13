import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[2,3,100,99,4]
print(fix[i] if i<len(fix) else r.randint(2,100))
