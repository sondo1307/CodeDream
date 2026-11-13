import random,sys
i=int(sys.argv[1]);r=random.Random(i)
fix=[5,6,100,99,9]
print(fix[i] if i<len(fix) else r.randint(5,100))
