import random,json
random.seed(31)
T=['2 3\n','1 1\n','30000 1\n','1 2\n','1 3\n','7 6\n','1 7\n','22 7\n','1 29989\n','29999 29989\n','1 16384\n','3 12\n','30000 30000\n','1 81\n','%d %d\n'%(random.randint(1,30000),random.randint(1,30000))]
print(json.dumps(T))
