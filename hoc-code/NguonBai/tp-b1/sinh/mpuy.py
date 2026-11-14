import random, sys
i = int(sys.argv[1]); random.seed(i)
c=[('0.01',1),('100000',10**9),('100000.00',1),('0.01',10**9),('1',1),('99999.99',10**9),('0.5',3),('12.3',7),('2.99',5)]
if i<len(c): x,n=c[i]
else:
    v=random.randint(1,10**7); x='%d.%02d'%(v//100,v%100); n=random.randint(1,10**9)
print(x);print(n)
