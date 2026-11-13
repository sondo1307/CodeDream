import random,json
random.seed(25)
T=['1 1 1\n','1 1 2\n','1 2 3\n','1000000000 1000000000 100000000\n','1000000000 1000000000 99999999\n','5 5 100000000\n','2019 3 8\n','7 1 3\n','999999999 999999999 1\n','1 1 99999989\n']
while len(T)<15:
    T.append('%d %d %d\n'%(random.randint(1,10**9),random.randint(1,10**9),random.randint(1,10**8)))
print(json.dumps(T))
