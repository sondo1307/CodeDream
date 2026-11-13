import sys, random, json
random.seed(173)
T=['1\n','9\n','10\n','11\n','100\n','1000000\n','999999\n','12345\n','500000\n']
while len(T)<15:
    T.append('%d\n'%random.randint(1,10**random.randint(2,6)))
print(json.dumps(T))
