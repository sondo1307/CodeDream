import sys, random, json
random.seed(167)
T=['2 0 1\n','2 0 9\n','7 1 9\n','2 10 5\n','5 3 9\n','1 1000000 9\n','999999999 1000000 9\n','123456789 999999 9\n','10 9 9\n','10 8 9\n','2 1000000 1\n','3 1000000 7\n']
while len(T)<15:
    T.append('%d %d %d\n'%(random.randint(1,10**9),random.randint(0,10**6),random.randint(1,9)))
print(json.dumps(T))
