import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[1001000,9999999,1110000,2345678,1001100,1200000,9900999,5550123,3141592]
n=c[i] if i<len(c) else random.randint(10**6,10**7-1)
if (n//1000)%10==0: n+=1000
print(n)
