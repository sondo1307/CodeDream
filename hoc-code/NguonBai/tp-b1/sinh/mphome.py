import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[1,2,4,5,6,10,11,999999,10**6,999996]
n=c[i] if i<len(c) else random.randint(1,10**6)
print(n)
