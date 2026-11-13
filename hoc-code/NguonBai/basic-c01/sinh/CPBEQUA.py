import sys, random, json
random.seed(168)
T=['1 1 1\n','1 1 2\n','1 1 99999\n','1 1 99990\n','2 2 10\n','3 5 8\n','99999 99999 99999\n','1 99999 99999\n','1 2 99999\n','7 11 99997\n','6 4 99998\n']
while len(T)<15:
    T.append('%d %d %d\n'%(random.randint(1,50),random.randint(1,50),random.randint(1,99999)))
print(json.dumps(T))
