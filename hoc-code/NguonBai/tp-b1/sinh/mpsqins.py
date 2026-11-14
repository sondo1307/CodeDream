import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[1,2,3,10,10**9,999999999,123456789,100000]
n=c[i] if i<len(c) else random.randint(1,10**random.randint(1,9))
print(n)
