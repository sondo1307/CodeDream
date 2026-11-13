import random,json
random.seed(27)
T=['1 1\n','2 20\n','1 10\n','2 2\n','7 7\n','10000000 10000000\n','1 10000000\n','9999999 10000000\n','12 12\n','1 1000\n','5000000 10000000\n']
while len(T)<15:
    a=random.randint(1,10**7);b=random.randint(a,10**7);T.append('%d %d\n'%(a,b))
print(json.dumps(T))
