import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[0,59,60,3599,3600,36000,50000,86,43199,7261]
n=c[i] if i<len(c) else random.randint(0,50000)
print(n)
