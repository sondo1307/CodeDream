import sys, random, json
random.seed(175)
T=['1 1\n','2 2\n','1 2\n','4 4\n','8 10\n','24 28\n','1 100\n','9999991 10000000\n','10000000 10000000\n','9000000 10000000\n','97 97\n','1 1000\n']
while len(T)<15:
    l=random.randint(1,10**7-10**5); T.append('%d %d\n'%(l,l+random.randint(0,10**5)))
print(json.dumps(T))
