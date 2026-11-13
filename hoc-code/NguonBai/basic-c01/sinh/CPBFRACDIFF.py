import sys, random, json
random.seed(165)
T=['1 1\n1 1\n','1 2\n1 3\n','1 3\n1 2\n','100000 1\n1 100000\n','1 100000\n100000 1\n','100000 99999\n99999 100000\n','2 4\n3 6\n','6 4\n9 6\n','1 1\n100000 1\n','99991 99989\n99989 99991\n']
while len(T)<15:
    T.append('%d %d\n%d %d\n'%tuple(random.randint(1,10**5) for _ in range(4)))
print(json.dumps(T))
