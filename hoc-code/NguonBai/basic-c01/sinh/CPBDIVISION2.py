import sys, random, json
random.seed(172)
T=['1\n','2\n','10\n','11\n','210\n','211\n','1000000000000000000\n','999999999999999999\n','209\n','100\n']
while len(T)<15:
    T.append('%d\n'%random.randint(1,10**random.randint(3,18)))
print(json.dumps(T))
